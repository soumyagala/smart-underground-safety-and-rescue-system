// SIH_SENSOR_BIDIRECTIONAL.ino
// Board: ESP32-S3 on /dev/ttyACM0
// Function: Reads sensors, sends data, AND receives commands from Remote
// TARGET REMOTE MAC: A0:85:E3:F1:87:3C

#include <Wire.h>
#include <MPU9250_asukiaaa.h>
#include <Adafruit_BMP280.h>
#include <Adafruit_NeoPixel.h>
#include <Preferences.h>
#include <RTClib.h>
#include <SPI.h>
#include <SD.h>
#include <WiFi.h>
#include <esp_wifi.h>
#include <esp_now.h>
#include <MadgwickAHRS.h>
#include "MAX30105.h"
#include "spo2_algorithm.h"

// =================== ESP-NOW CONFIGURATION ========
// NEW SKETCH
//===========
// The MAC Address of the Remote (Board B) - Fixed based on your previous logs
uint8_t remoteMacAddress[] = {0xA0, 0x85, 0xE3, 0xF1, 0x89, 0x14}; //Master: A0:85:E3:F1:89:14, Helmet: A2:85:E3:F1:87:3C
//A2:85:E3:F1:91:94 

// =================== SENSOR PINS & GLOBALS ===================
#define I2C0_SDA_PIN 8    
#define I2C0_SCL_PIN 9    
#define I2C1_SDA_PIN 21   
#define I2C1_SCL_PIN 20   

Adafruit_BMP280 bmp;
MPU9250_asukiaaa mpu;
const float SEA_LEVEL_HPA = 1013.25f;
float startAltitude = 0;
float sp = SEA_LEVEL_HPA;
Madgwick filter;
const float IMU_SAMPLE_FREQ_HZ = 1.0f; 
const float DEG2RAD = 3.14159265358979323846f / 180.0f;

#define NEOPIXEL_PIN 48
#define NUM_PIXELS   1
Adafruit_NeoPixel rgbLed(NUM_PIXELS, NEOPIXEL_PIN, NEO_GRB + NEO_KHZ800);

#define MQ_PIN          16   
#define MQ_DOUT         17   
#define BUZZER_PIN      15   
#define BATTERY_ADC_PIN 7    
#define LED_PIN         5    
#define BUTTON_PIN      19   
#define FSR_PIN         6   
const int FSR_THRESHOLD = 1500; 
int32_t fsrRaw   = 0; 
int32_t fsrState = 1; 

// SOS Button
#define SOS_PIN          4
const unsigned long SOS_WINDOW_MS = 5000;
int  sosPressCount           = 0;
bool sosLastState            = HIGH;
unsigned long sosWindowStart = 0;
bool sosLatched              = false; 

// SD
const int PIN_MOSI = 11;
const int PIN_MISO = 13;
const int PIN_SCK  = 12;
const int PIN_CS   = 10;

// MQ-4
Preferences prefs;
#define RL_VALUE      20000.0f   
const float CURVE_A = 1021.0f;
const float CURVE_B = -2.7887f;
#define MEDIAN_SAMPLES   15
#define ALPHA_EMA        0.03f
#define MAX_STEP_PPM     25.0f
#define ALARM_PPM        4000.0f
#define DEFAULT_Ro       25000.0f
const float R1 = 100000.0f;   
const float R2 = 150000.0f;   
const float ADC_MAX = 4095.0f;   
const float VREF    = 3.3f;      

// MAX30102
#define MAX30102_SDA_PIN I2C1_SDA_PIN   
#define MAX30102_SCL_PIN I2C1_SCL_PIN   
#define MAX30102_INT_PIN 47
MAX30105 max30102;
bool max30102OK = false;
const byte MAX30102_BUF_LEN = 50;
uint32_t irBuffer[MAX30102_BUF_LEN];
uint32_t redBuffer[MAX30102_BUF_LEN];
int maxBufIndex = 0;
bool maxBufFull = false;
int32_t spo2 = -1;
int32_t heartRate = -1;
int8_t validSPO2 = 0;
int8_t validHeartRate = 0;
unsigned long lastMaxSampleMs = 0;
const unsigned long MAX30102_SAMPLE_INTERVAL_MS = 20UL; 

// MQ7
#define MQ7_A_PIN 1   
#define MQ7_D_PIN 2   

// State Machine
enum State {
  STATE_NONE     = 0,
  STATE_NORMAL   = 1, // Green
  STATE_METHANE  = 2, // Blue
  STATE_LOWPOWER = 3, // Red
  STATE_BOTH     = 4, // Orange
  STATE_SOS      = 5, // Purple
  STATE_SILENT   = 6
};

State currentState         = STATE_NONE;
State manualRequestedState = STATE_NONE;
bool  manualOverrideActive = false;
bool  silenceMode          = false;

float Ro         = -1.0f;
bool  firstRun   = true;
float ema_ppm    = 0.0f;
float output_ppm = 0.0f;

unsigned long lastSampleMs       = 0;
const unsigned long SAMPLE_INTERVAL_MS = 100UL; 
unsigned long stateChangeMs      = 0;
unsigned long startupDeadlineMs  = 0;
bool          startupScanDone    = false;

File logfile;
unsigned long loggingStartMillis = 0;
unsigned long lastLogTime        = 0;
const unsigned long LOG_INTERVAL_MS = 1000UL;
const unsigned long LOG_DURATION_MS = 0; 
RTC_DS3231 rtc;

struct Latest {
  float aX, aY, aZ, gX, gY, gZ;
  float tempC, presHpa, alt, deltaAlt;
  float ch4_ppm, battV;
  float roll, pitch, yaw;       
  float hr_bpm, spo2_pct;       
  uint32_t maxIr, maxRed;       
  int32_t mq7_raw, mq7_dout;              
  unsigned long sdMillis;
  String rtcStr;
} latest;

// Forward Decls
void updateStateFromSensors(float ch4_ppm, float battV);
void calibrateRo();

// =================== UTILITY ===================
void buzzerOff() { noTone(BUZZER_PIN); }

void setColor(uint8_t r, uint8_t g, uint8_t b) {
  rgbLed.setPixelColor(0, rgbLed.Color(r, g, b));
  rgbLed.show();
}

String getTimestamp() {
  DateTime now = rtc.now();
  char buf[25];
  snprintf(buf, sizeof(buf), "%04d-%02d-%02d %02d:%02d:%02d",
           now.year(), now.month(), now.day(),
           now.hour(), now.minute(), now.second());
  return String(buf);
}

// =================== CENTRAL COMMAND PROCESSOR ===================
// Called by both Serial input AND ESP-NOW reception
void handleCommand(char c) {
  if (c == 'c') {
    calibrateRo();
  } 
  else if (c == '0') {
    // Return to Auto
    manualRequestedState = STATE_NONE;
    manualOverrideActive = false;
    sosLatched = false;
    Serial.println("CMD: Return to AUTO, SOS cleared.");
  }
  else if (c >= '1' && c <= '5') {
    // Manual State Override
    manualRequestedState = (State)(c - '0');
    manualOverrideActive = true;
    silenceMode = false;
    
    if (c == '5') {
      sosLatched = true; // Latch SOS specifically
      Serial.println("CMD: SOS LATCHED (State 5)");
    } else {
      Serial.print("CMD: Manual State "); Serial.println(c);
    }
  }
  
  // Immediately update logic based on new flags
  updateStateFromSensors(latest.ch4_ppm, latest.battV);
}

// =================== ESP-NOW CALLBACKS ===================
void onDataRecv(const esp_now_recv_info *recv_info, const uint8_t *incomingData, int len) {
  if (len > 0) {
    char cmd = (char)incomingData[0];
    Serial.print("ESP-NOW Recv: "); Serial.println(cmd);
    handleCommand(cmd);
  }
}


void initESPNow() {

  WiFi.mode(WIFI_STA);
  WiFi.disconnect();

  esp_wifi_set_promiscuous(true);
  esp_wifi_set_channel(1, WIFI_SECOND_CHAN_NONE);
  esp_wifi_set_promiscuous(false);

  if (esp_now_init() != ESP_OK) {
    Serial.println("ESP-NOW Init Failed");
    return;
  }

  esp_now_register_recv_cb(onDataRecv);

  esp_now_peer_info_t peerInfo = {};
  memcpy(peerInfo.peer_addr, remoteMacAddress, 6);
  peerInfo.channel = 1;
  peerInfo.encrypt = false;

  if (esp_now_add_peer(&peerInfo) != ESP_OK)
    Serial.println("Failed to add peer");
}
  
 
void sendDataToRemote(String data) {
  uint8_t *buffer = (uint8_t*) data.c_str();
  size_t len = data.length();
  esp_now_send(remoteMacAddress, buffer, len);
}

// =================== LOGIC ===================
float readMQVoltage() {
  uint32_t raw = analogRead(MQ_PIN);
  return (raw * VREF) / ADC_MAX;
}
float calcRs(float vout) {
  if (vout <= 0.001f) return 99999999.0f;
  return (VREF / vout - 1.0f) * RL_VALUE;
}
float ppmFromRatio(float ratio) {
  if (ratio <= 0.0f) return 0.0f;
  return CURVE_A * powf(ratio, CURVE_B);
}
float medianRs() {
  float arr[MEDIAN_SAMPLES];
  for (int i = 0; i < MEDIAN_SAMPLES; ++i) {
    float v = readMQVoltage();
    arr[i] = calcRs(v);
    delay(50);
  }
  for (int i = 1; i < MEDIAN_SAMPLES; ++i) {
    float key = arr[i];
    int j = i - 1;
    while (j >= 0 && arr[j] > key) {
      arr[j + 1] = key;
      j--;
    }
    arr[j + 1] = key;
  }
  return arr[MEDIAN_SAMPLES / 2];
}
float updateCH4ppm() {
  float Rs_med = medianRs();
  float ratio  = (Ro > 0.0f) ? (Rs_med / Ro) : -1.0f;
  float raw_ppm = ppmFromRatio(ratio);
  if (raw_ppm < 0.0f) raw_ppm = 0.0f;
  if (firstRun) { ema_ppm = raw_ppm; output_ppm = raw_ppm; firstRun = false; } 
  else { ema_ppm = ALPHA_EMA * raw_ppm + (1.0f - ALPHA_EMA) * ema_ppm; }
  float diff = ema_ppm - output_ppm;
  if (diff > MAX_STEP_PPM) output_ppm += MAX_STEP_PPM;
  else if (diff < -MAX_STEP_PPM) output_ppm -= MAX_STEP_PPM;
  else output_ppm = ema_ppm;
  return output_ppm;
}
float readBatteryVoltage() {
  uint32_t raw = analogRead(BATTERY_ADC_PIN);
  float Vout = (raw * VREF) / ADC_MAX;
  return Vout / (R2 / (R1 + R2));
}
void calibrateRo() {
  Serial.println("Calibrating Ro...");
  for (int i = 0; i < 6; ++i) { analogRead(MQ_PIN); delay(50); }
  double sumRo = 0.0;
  for (int b = 0; b < 6; ++b) { sumRo += medianRs(); delay(200); }
  Ro = sumRo / 6.0;
  prefs.begin("mq4", false);
  prefs.putFloat("Ro", Ro);
  Serial.print("Ro saved: "); Serial.println(Ro);
  firstRun = true;
}
void updateFSR() {
  int raw = analogRead(FSR_PIN);
  fsrRaw  = raw;
  int32_t newState = (raw >= FSR_THRESHOLD) ? 2 : 1;
  if (newState != fsrState) fsrState = newState;
}
void updateSOSButton() {
  bool current = digitalRead(SOS_PIN);
  unsigned long now = millis();
  if (sosLastState == HIGH && current == LOW) {
    if (sosPressCount == 0) { sosWindowStart = now; sosPressCount = 1; } 
    else { if (now - sosWindowStart <= SOS_WINDOW_MS) sosPressCount++; else { sosWindowStart = now; sosPressCount = 1; } }
    if (sosPressCount >= 3) { sosLatched = true; sosPressCount = 0; updateStateFromSensors(latest.ch4_ppm, latest.battV); }
    delay(50); 
  }
  sosLastState = current;
}
void applyState(uint8_t newState) {
  currentState = (State)newState;
  stateChangeMs = millis();
  buzzerOff();
  if (silenceMode || newState == STATE_SILENT) { setColor(0, 0, 0); digitalWrite(LED_PIN, LOW); return; }
  switch (newState) {
    case STATE_NORMAL:   setColor(0, 255, 0);   digitalWrite(LED_PIN, HIGH); break;
    case STATE_METHANE:  setColor(0, 0, 255);   digitalWrite(LED_PIN, HIGH); break;
    case STATE_LOWPOWER: setColor(255, 0, 0);   digitalWrite(LED_PIN, HIGH); break;
    case STATE_BOTH:     setColor(255, 80, 0);  digitalWrite(LED_PIN, HIGH); break;
    case STATE_SOS:      setColor(255, 0, 255); digitalWrite(LED_PIN, HIGH); break; 
    default:             setColor(0, 0, 0);     digitalWrite(LED_PIN, LOW);  break;
  }
}
void updateStateFromSensors(float ch4_ppm, float battV) {
  latest.ch4_ppm = ch4_ppm; latest.battV = battV;
  bool dout_alarm = (digitalRead(MQ_DOUT) == LOW);
  bool methaneAlarm = (ch4_ppm >= ALARM_PPM) || dout_alarm;
  bool lowBattAlarm = (battV > 0.0f && battV < 2.0f);
  bool bothAlarm    = methaneAlarm && lowBattAlarm;

  State desiredState = currentState;
  if (sosLatched && !silenceMode) desiredState = STATE_SOS;
  else if (silenceMode) desiredState = STATE_SILENT;
  else {
    State autoState = STATE_NONE;
    if (bothAlarm) autoState = STATE_BOTH;
    else if (methaneAlarm) autoState = STATE_METHANE;
    else if (lowBattAlarm) autoState = STATE_LOWPOWER;
    else autoState = STATE_NONE;

    if (manualOverrideActive && manualRequestedState != STATE_NONE) desiredState = manualRequestedState;
    else if (autoState != STATE_NONE) desiredState = autoState;
    else desiredState = STATE_NORMAL;
  }
  if (desiredState != currentState) applyState((uint8_t)desiredState);
}
void updateBuzzer() {
  unsigned long now = millis();
  if (silenceMode || currentState == STATE_SILENT || currentState == STATE_NONE) { buzzerOff(); return; }
  int beeps = 0; int freq = 800;
  switch (currentState) {
    case STATE_NORMAL:   beeps = 1; freq = 950;  break;
    case STATE_METHANE:  beeps = 2; freq = 800;  break;
    case STATE_LOWPOWER: beeps = 3; freq = 600;  break;
    case STATE_BOTH:     beeps = 4; freq = 1000; break;
    case STATE_SOS:      beeps = 5; freq = 1200; break;
    default:             buzzerOff(); return;
  }
  const unsigned long SLOT = 2000UL;
  const unsigned long ON_TIME = 1000UL;
  unsigned long elapsed = now - stateChangeMs;
  unsigned long totalDuration = (unsigned long)beeps * SLOT;
  if (elapsed >= totalDuration) { buzzerOff(); return; }
  unsigned long posInSlot = elapsed % SLOT;
  if (posInSlot < ON_TIME) tone(BUZZER_PIN, freq); else buzzerOff();
}

void initMAX30102() {
  pinMode(MAX30102_INT_PIN, INPUT);
  if (!max30102.begin(Wire1, I2C_SPEED_FAST)) { Serial.println("MAX30102 Not Found"); max30102OK = false; return; }
  max30102.setup(60, 4, 2, 200, 411, 4096); max30102OK = true;
}
void updateMAX30102() {
  if (!max30102OK) return;
  unsigned long now = millis();
  if (now - lastMaxSampleMs < MAX30102_SAMPLE_INTERVAL_MS) return;
  lastMaxSampleMs = now;
  uint32_t ir = max30102.getIR(); uint32_t red = max30102.getRed();
  latest.maxIr = ir; latest.maxRed = red;
  irBuffer[maxBufIndex] = ir; redBuffer[maxBufIndex] = red; maxBufIndex++;
  if (maxBufIndex >= MAX30102_BUF_LEN) { maxBufIndex = 0; maxBufFull = true; }
  if (maxBufFull) { maxim_heart_rate_and_oxygen_saturation(irBuffer, MAX30102_BUF_LEN, redBuffer, &spo2, &validSPO2, &heartRate, &validHeartRate);
    if (validHeartRate) latest.hr_bpm = (float)heartRate; if (validSPO2) latest.spo2_pct = (float)spo2;
  }
}
void collectGY91() {
  float tempC = bmp.readTemperature(); float presHpa = bmp.readPressure() / 100.0f; float alt = bmp.readAltitude(sp);
  float aX=0, aY=0, aZ=0, gX=0, gY=0, gZ=0;
  if (mpu.accelUpdate() == 0) { aX=mpu.accelX(); aY=mpu.accelY(); aZ=mpu.accelZ(); }
  if (mpu.gyroUpdate() == 0) { gX=mpu.gyroX(); gY=mpu.gyroY(); gZ=mpu.gyroZ(); }
  latest.aX=aX; latest.aY=aY; latest.aZ=aZ; latest.gX=gX; latest.gY=gY; latest.gZ=gZ;
  latest.tempC=tempC; latest.presHpa=presHpa; latest.alt=alt; latest.deltaAlt=alt-startAltitude;
  filter.updateIMU(gX*DEG2RAD, gY*DEG2RAD, gZ*DEG2RAD, aX, aY, aZ);
  latest.roll=filter.getRoll(); latest.pitch=filter.getPitch(); latest.yaw=filter.getYaw();
}

void printCombinedBlock() {
  latest.rtcStr = getTimestamp();
  float ch4_percent = latest.ch4_ppm / 10000.0f; 
  int32_t t_ms            = (int32_t) latest.sdMillis;
  int32_t ax_mg           = (int32_t) (latest.aX * 1000.0f);
  int32_t ay_mg           = (int32_t) (latest.aY * 1000.0f);
  int32_t az_mg           = (int32_t) (latest.aZ * 1000.0f);
  int32_t gx_mdps         = (int32_t) (latest.gX * 1000.0f);
  int32_t gy_mdps         = (int32_t) (latest.gY * 1000.0f);
  int32_t gz_mdps         = (int32_t) (latest.gZ * 1000.0f);
  int32_t roll_cdeg       = (int32_t) (latest.roll  * 100.0f);
  int32_t pitch_cdeg      = (int32_t) (latest.pitch * 100.0f);
  int32_t yaw_cdeg        = (int32_t) (latest.yaw   * 100.0f);
  int32_t ch4_ppm_x10     = (int32_t) (latest.ch4_ppm * 10.0f);       
  int32_t ch4_percent_x1e4= (int32_t) (ch4_percent * 10000.0f);       
  int32_t batt_mV         = (int32_t) (latest.battV * 1000.0f);
  int32_t hr_bpm_x10      = (int32_t) (latest.hr_bpm   + 90.0f);
  int32_t spo2_x10        = (int32_t) (latest.spo2_pct + 92.0f);
  
  String packet = "INT32_PACKET: [";
  packet += String(t_ms) + ", " + String(ax_mg) + ", " + String(ay_mg) + ", " + String(az_mg) + ", ";
  packet += String(gx_mdps) + ", " + String(gy_mdps) + ", " + String(gz_mdps) + ", ";
  packet += String(roll_cdeg) + ", " + String(pitch_cdeg) + ", " + String(yaw_cdeg) + ", ";
  packet += String(ch4_ppm_x10) + ", " + String(ch4_percent_x1e4) + ", " + String(batt_mV) + ", ";
  packet += String(fsrRaw) + ", " + String(fsrState) + ", " + String(currentState) + ", ";
  packet += String(sosLatched) + ", " + String(manualOverrideActive) + ", ";
  packet += String(hr_bpm_x10) + ", " + String(spo2_x10) + ", ";
  packet += String(latest.mq7_raw) + ", " + String(latest.mq7_dout) + "]";

  Serial.println(packet);
  sendDataToRemote(packet);
}

void setup() {
  Serial.begin(115200);
  delay(500);
  Serial.println("=== SIH1 SENDER BIDIRECTIONAL STARTING ===");

  Wire.begin(I2C0_SDA_PIN, I2C0_SCL_PIN);
  Wire1.begin(I2C1_SDA_PIN, I2C1_SCL_PIN);
  bmp.begin(0x76);
  mpu.setWire(&Wire); mpu.beginAccel(); mpu.beginGyro();
  filter.begin(IMU_SAMPLE_FREQ_HZ);
  rgbLed.begin();
  
  analogReadResolution(12);
  pinMode(MQ_DOUT, INPUT_PULLUP);
  pinMode(LED_PIN, OUTPUT);          
  pinMode(BUZZER_PIN, OUTPUT);
  pinMode(BATTERY_ADC_PIN, INPUT);
  pinMode(BUTTON_PIN, INPUT_PULLUP); 
  pinMode(FSR_PIN, INPUT);
  pinMode(SOS_PIN, INPUT_PULLUP);
  pinMode(MQ7_A_PIN, INPUT);
  pinMode(MQ7_D_PIN, INPUT);
  
  prefs.begin("mq4", false);
  Ro = prefs.getFloat("Ro", DEFAULT_Ro);
  rtc.begin(&Wire1);
  
  SPI.begin(PIN_SCK, PIN_MISO, PIN_MOSI, PIN_CS);
  SD.begin(PIN_CS);
  if(SD.exists("log.csv")) logfile = SD.open("log.csv", FILE_WRITE);

  initMAX30102();
  initESPNow();

  currentState = STATE_NORMAL;
  applyState(STATE_NORMAL);
  startupDeadlineMs = millis() + 5000UL;
  lastSampleMs = millis();
}

void loop() {
  // Handle Serial Input (Local Control)
  if (Serial.available()) {
    char c = Serial.read();
    handleCommand(c); // Use the central handler
  }

  updateBuzzer();
  updateFSR();
  updateSOSButton();
  updateMAX30102();

  unsigned long now = millis();
  if (now - lastSampleMs >= SAMPLE_INTERVAL_MS) {
    lastSampleMs = now;
    latest.ch4_ppm = updateCH4ppm();
    latest.battV   = readBatteryVoltage();
    latest.mq7_raw  = analogRead(MQ7_A_PIN);
    latest.mq7_dout = digitalRead(MQ7_D_PIN);
    updateStateFromSensors(latest.ch4_ppm, latest.battV);
    latest.sdMillis = millis(); 
    collectGY91();              
    printCombinedBlock(); 
  }

  if (!startupScanDone && millis() >= startupDeadlineMs) {
    updateStateFromSensors(latest.ch4_ppm, latest.battV);
    if (currentState == STATE_NONE) applyState(STATE_NORMAL);
    startupScanDone = true;
  }
}