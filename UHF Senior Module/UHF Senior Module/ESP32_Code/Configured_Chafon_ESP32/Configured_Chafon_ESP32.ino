#include <Arduino.h>

// ==========================================
// Chafon MU910-M UHF RFID Reader with ESP32
// STANDALONE CONFIGURATION VERSION
// ==========================================
//
// Wiring:
// Chafon TX  -> ESP32 GPIO 16 (RX)
// Chafon RX  -> ESP32 GPIO 17 (TX)
// Chafon VCC -> 5V (External Power Supply recommended)
// Chafon GND -> GND (Common Ground with ESP32)
//
// Protocol: Standard Chafon (CF) Protocol (EPC Gen2)
// Default Baud Rate: 115200

#define RX_PIN 16
#define TX_PIN 17
#define BAUDRATE 115200

// =======================================================
// CONFIGURATION COMMANDS
// The last byte (0x00) is a placeholder for the Checksum.
// It will be calculated dynamically before sending.
// =======================================================

// 1. RF Output Power (Gain)
// Controls transmission strength. 0x14 = 20 dBm. 0x1A = 26 dBm.
byte CMD_SET_POWER[]  = {0xA0, 0x04, 0x01, 0xB6, 0x1A, 0x00}; 

// 2. Frequency Region
// 0x01 = FCC (US), 0x02 = ETSI (Europe), 0x03 = CHN, 0x04 = India
byte CMD_SET_REGION[] = {0xA0, 0x04, 0x01, 0x78, 0x04, 0x00}; 

// 3. Work Mode
// 0x00 = Answer/Command Mode (ESP32 controls when to scan)
// 0x01 = Active/Auto Mode (Reader constantly scans and streams data)
byte CMD_SET_MODE[]   = {0xA0, 0x04, 0x01, 0x70, 0x00, 0x00}; 

// 4. Buzzer Control
// Enable/Disable reader beep on tag read. 0x00 = OFF, 0x01 = ON.
byte CMD_SET_BUZZER[] = {0xA0, 0x04, 0x01, 0x7A, 0x00, 0x00}; 

// =======================================================
// STANDARD RUNTIME COMMANDS
// =======================================================
const byte CMD_GET_FIRMWARE[] = {0xA0, 0x03, 0x01, 0x72, 0xEA};
const byte CMD_INVENTORY[]    = {0xA0, 0x04, 0x01, 0x89, 0x01, 0xD1}; // Real-time inventory

// Function Prototypes
byte calculateChecksum(byte* data, int len);
void sendPacket(const byte* cmd, int len);
void readResponse();
void parsePacket(byte* buf, int len);

// Helper function to send config commands with dynamic checksum
void sendConfigCommand(byte* cmd, int len, const char* configName) {
  // Calculate checksum for all bytes except the last one
  byte sum = 0;
  for (int i = 0; i < len - 1; i++) {
    sum += cmd[i];
  }
  cmd[len - 1] = (byte)(0x100 - sum); 
  
  Serial.print("Configuring ");
  Serial.print(configName);
  Serial.print("... ");
  
  // Clear Serial buffer
  while (Serial1.available()) Serial1.read();
  
  // Send command
  Serial1.write(cmd, len);
  
  // Wait for reader to process and acknowledge
  delay(150); 
  
  // Print reader response (usually it responds with a success packet)
  if (Serial1.available()) {
    Serial.print("Response: ");
    while(Serial1.available()) {
      byte b = Serial1.read();
      if(b < 0x10) Serial.print("0");
      Serial.print(b, HEX);
      Serial.print(" ");
    }
    Serial.println();
  } else {
    Serial.println("No response.");
  }
}

void setup() {
  Serial.begin(115200);
  while (!Serial) { delay(10); }
  
  Serial.println("\n=============================================");
  Serial.println("Chafon UHF RFID Reader - STANDALONE CONFIG");
  Serial.println("=============================================");

  // Initialize Reader Serial Communication
  Serial1.begin(BAUDRATE, SERIAL_8N1, RX_PIN, TX_PIN);
  delay(1000); // Give the module time to boot up
  
  // =====================================================
  // APPLY CONFIGURATIONS AT BOOT
  // =====================================================
  sendConfigCommand(CMD_SET_POWER, sizeof(CMD_SET_POWER), "RF Power (Gain)");
  sendConfigCommand(CMD_SET_REGION, sizeof(CMD_SET_REGION), "Frequency Region");
  sendConfigCommand(CMD_SET_MODE, sizeof(CMD_SET_MODE), "Work Mode (Answer Mode)");
  sendConfigCommand(CMD_SET_BUZZER, sizeof(CMD_SET_BUZZER), "Buzzer Control");
  
  delay(500);

  Serial.println("\nChecking Reader Connection & Firmware...");
  sendPacket(CMD_GET_FIRMWARE, sizeof(CMD_GET_FIRMWARE));
}

void loop() {
  // Send Inventory Command periodically to scan for tags
  sendPacket(CMD_INVENTORY, sizeof(CMD_INVENTORY));
  
  // Read and Parse Response
  readResponse();
  
  delay(100); // Scan interval
}

void sendPacket(const byte* cmd, int len) {
  // Clear buffer
  while (Serial1.available()) Serial1.read();
  
  // Send command
  Serial1.write(cmd, len);
}

// Calculate Checksum: 0x100 - (Sum % 256)
byte calculateChecksum(byte* data, int len) {
  byte sum = 0;
  for (int i = 0; i < len; i++) {
    sum += data[i];
  }
  return (byte)(0x100 - sum);
}

void readResponse() {
  unsigned long startTime = millis();
  byte buffer[256];
  int idx = 0;
  
  // Wait for response (timeout 200ms)
  while (millis() - startTime < 200) {
    if (Serial1.available()) {
      byte b = Serial1.read();
      
      // Simple framing check: Header is 0xA0
      if (idx == 0 && b != 0xA0) {
        continue; // Skip until header
      }
      
      buffer[idx++] = b;
      
      // Check if we have enough bytes for Length
      if (idx >= 2) {
        int lenByte = buffer[1];
        if (idx >= lenByte + 2) {
          // Packet Complete
          parsePacket(buffer, idx);
          idx = 0; // Reset for next packet
          startTime = millis(); // Reset timeout
        }
      }
    }
  }
}

void parsePacket(byte* buf, int len) {
  byte cmd = buf[3];
  byte lenByte = buf[1];
  
  // Verify Checksum
  byte sum = 0;
  for (int i = 0; i < len - 1; i++) {
    sum += buf[i];
  }
  byte calcChecksum = (byte)(0x100 - sum);
  
  if (calcChecksum != buf[len - 1]) {
    Serial.print("Checksum Error! Expected: ");
    Serial.print(calcChecksum, HEX);
    Serial.print(" Got: ");
    Serial.println(buf[len - 1], HEX);
    return;
  }
  
  if (cmd == 0x72) {
    Serial.print("Firmware Version: ");
    Serial.print(buf[4]);
    Serial.print(".");
    Serial.println(buf[5]);
  }
  else if (cmd == 0x89 || cmd == 0x80) {
    // Inventory Response
    if (lenByte < 6) return; // No tag or error
    
    int rssiIndex = len - 2; 
    byte rssi = buf[rssiIndex];
    
    Serial.print("Tag Found! EPC: ");
    for (int i = 5; i < rssiIndex; i++) {
      if (buf[i] < 0x10) Serial.print("0");
      Serial.print(buf[i], HEX);
    }
    Serial.print(" | RSSI: ");
    Serial.println(rssi, HEX);
  }
}
