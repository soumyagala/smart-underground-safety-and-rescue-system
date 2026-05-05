#include <Arduino.h>

// ==========================================
// Chafon MU910-M UHF RFID Reader with ESP32
// ==========================================
//
// Wiring:
// Chafon TX  -> ESP32 GPIO 16 (RX)
// Chafon RX  -> ESP32 GPIO 17 (TX)
// Chafon VCC -> 5V (External Power Supply recommended)
// Chafon GND -> GND (Common Ground with ESP32)
//
// Protocol: Standard Chafon (CF) Protocol (EPC Gen2)
// Default Baud Rate: 57600

#define RX_PIN 16
#define TX_PIN 17
#define BAUDRATE 115200

// Commands
// Checksum calculation: 0x100 - (Sum of all bytes including Header) & 0xFF
const byte CMD_GET_FIRMWARE[] = {0xA0, 0x03, 0x01, 0x72, 0xEA};
const byte CMD_INVENTORY[]    = {0xA0, 0x04, 0x01, 0x89, 0x01, 0xD1}; // Real-time inventory

void setup() {
  // Debug Serial (USB)
  Serial.begin(115200);
  while (!Serial) { delay(10); }
  
  Serial.println("\n=============================================");
  Serial.println("Chafon UHF RFID Reader - ESP32 Interface");
  Serial.println("=============================================");

  // Reader Serial
  Serial1.begin(BAUDRATE, SERIAL_8N1, RX_PIN, TX_PIN);
  
  delay(1000);
  
  Serial.println("Checking Reader Connection...");
  sendPacket(CMD_GET_FIRMWARE, sizeof(CMD_GET_FIRMWARE));
}

void loop() {
  // Send Inventory Command periodically
  sendPacket(CMD_INVENTORY, sizeof(CMD_INVENTORY));
  
  // Read and Parse Response
  readResponse();
  
  delay(100); // Scan interval (faster for real-time)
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
        // Total frame size = lenByte + 2 (Header + LenByte)
        // Note: In some Chafon docs, Len byte is length of data. 
        // But based on checksum calc (Head+Len+...), it seems consistent that 
        // the packet ends when we have received 'lenByte' more bytes?
        // Actually, usually Total Length = LenByte + 2.
        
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
    // 0x89 Response: Head(A0) Len Addr Cmd Ant(1) TagCount(1) ... ?
    // Or: Head(A0) Len Addr Cmd Ant(1) EPC... RSSI(1) Check
    
    // If Len is small (e.g. 4), it means no tag found or error
    // A0 04 01 89 00 ?? -> Error/No Tag
    
    if (lenByte < 6) {
      // No tag or error
      return;
    }
    
    // Data starts at index 4 (Head, Len, Addr, Cmd)
    // Data ends at len-2 (Check is at len-1)
    // Structure typically: Ant(1) + EPC + RSSI(1)
    
    int dataStart = 4;
    int dataEnd = len - 2;
    int rssiIndex = dataEnd; 
    
    // RSSI is usually the last byte of data
    byte rssi = buf[rssiIndex];
    
    Serial.print("Tag Found! EPC: ");
    // EPC is from dataStart+1 to dataEnd-1 (skipping Ant and RSSI)
    // Actually, let's just print the raw data excluding Ant and RSSI for now to be safe
    // Usually Ant is buf[4].
    
    for (int i = 5; i < rssiIndex; i++) {
      if (buf[i] < 0x10) Serial.print("0");
      Serial.print(buf[i], HEX);
    }
    Serial.print(" | RSSI: ");
    Serial.println(rssi, HEX);
  }
}
