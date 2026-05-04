#include <WiFi.h>
#include <esp_now.h>
#include <esp_wifi.h>

#define MAX_PEERS 1   // ONLY 1 helmet active

uint8_t peerMacs[MAX_PEERS][6] = {
  {0xA0, 0x85, 0xE3, 0xF1, 0x87, 0x3C}
};

String macToString(const uint8_t *mac) {
  char buffer[18];
  sprintf(buffer, "%02X:%02X:%02X:%02X:%02X:%02X",
          mac[0], mac[1], mac[2],
          mac[3], mac[4], mac[5]);
  return String(buffer);
}

void handleReceive(const esp_now_recv_info_t *info,
                   const uint8_t *data,
                   int len) {

  Serial.print("[");
  Serial.print(macToString(info->src_addr));
  Serial.print("]: ");

  String msg = "";
  for (int i = 0; i < len; i++)
    msg += (char)data[i];

  Serial.println(msg);
}

void handleSendStatus(const wifi_tx_info_t *info,
                      esp_now_send_status_t status) {

  if (status == ESP_NOW_SEND_SUCCESS)
    Serial.println("Data sended: OK");
  else
    Serial.println("Data sended: Fail");
}

void initESPNow() {

  WiFi.mode(WIFI_STA);
  WiFi.disconnect();

  // FORCE SAME CHANNEL
  esp_wifi_set_promiscuous(true);
  esp_wifi_set_channel(1, WIFI_SECOND_CHAN_NONE);
  esp_wifi_set_promiscuous(false);

  if (esp_now_init() != ESP_OK) {
    Serial.println("ESP-NOW Init Failed");
    return;
  }

  esp_now_register_recv_cb(handleReceive);
  esp_now_register_send_cb(handleSendStatus);
}

void addPeers() {

  for (int i = 0; i < MAX_PEERS; i++) {

    esp_now_peer_info_t peerInfo = {};
    memcpy(peerInfo.peer_addr, peerMacs[i], 6);
    peerInfo.channel = 1;   // must match forced channel
    peerInfo.encrypt = false;

    if (esp_now_add_peer(&peerInfo) != ESP_OK)
      Serial.println("Failed to add peer");
    else
      Serial.println("Peer Added");
  }
}

void sendCommandToAll(char cmd) {

  for (int i = 0; i < MAX_PEERS; i++) {

    esp_err_t result = esp_now_send(peerMacs[i],
                                    (uint8_t *)&cmd,
                                    1);

    if (result != ESP_OK)
      Serial.println("Immediate Send Error");
  }

  Serial.print("Data sended: ");
  Serial.println(cmd);
}

void setup() {
  Serial.begin(115200);
  initESPNow();
  addPeers();
  Serial.println("MASTER READY");
}

void loop() {
  if (Serial.available()) {
    char cmd = Serial.read();
    if (cmd >= '0' && cmd <= '5')
      sendCommandToAll(cmd);
  }
}