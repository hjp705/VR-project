# Arduino VR Platform Game

## Project Overview｜專案介紹

本專案結合 Arduino、Unity 與 Meta Quest 3S，實現實體硬體與 VR 環境之間的雙向通訊（Bidirectional Communication）。

- 使用 HW-504 搖桿控制 VR 中的方塊移動。
- 當方塊掉下平台時，實體 LED 亮起。
- 按下 VR 中的 RESET Button，方塊復位且 LED 熄滅。
- 透過 Wi-Fi 即時同步電腦與 VR 畫面，無須使用 Meta Horizon Link。

## System Architecture｜系統架構

**Arduino ⇄ USB Serial ⇄ PC Unity (Host) ⇄ Wi-Fi ⇄ Meta Quest 3S (Client)**

電腦負責接收搖桿數據、物理運算及 LED 控制；Quest 負責 VR 畫面渲染與使用者互動。

## Hardware Setup｜硬體接線

使用 Arduino UNO、HW-504 搖桿、LED 及 220 Ω 電阻。

| Component | Arduino Pin |
|---|---|
| HW-504 VCC | 5V |
| HW-504 GND | GND |
| HW-504 VRx | A0 |
| HW-504 VRy | A1 |
| LED (+) 串聯電阻 | D4 |
| LED (-) | GND |

## Communication｜通訊方式

- **USB Serial:** 115200 baud rate
- **LAN:** Netcode for GameObjects + Unity Transport
- **Network Port:** UDP 7777
- **Authority:** Server Authority

| Direction | Command |
|---|---|
| Arduino → Unity | `JOY:X,Y` |
| Unity → Arduino（LED ON） | `LED:1` |
| Unity → Arduino（LED OFF） | `LED:0` |

## Main Scripts｜主要程式

| Script | Function |
|---|---|
| ArduinoSerial.cs | Arduino 雙向通訊及數據處理 |
| JoystickCubeController.cs | 方塊移動、掉落偵測及復位 |
| LanConnection.cs | PC 與 Quest 網路連線 |

## How to Run｜執行方式

1. 完成 Arduino 接線並上傳 Arduino 程式。
2. 使用 Unity Hub 開啟專案。
3. 在 ArduinoManager 設定正確的 COM Port。
4. 將電腦與 Quest 連接至同一個 Wi-Fi。
5. 使用 `ipconfig` 取得電腦 IP，並設定 LanConnection 的 Host IP。
6. Build And Run，將 APK 安裝至 Quest。
7. 電腦 Unity 按下 Play，啟動 Host。
8. 開啟 Quest 中的 App，自動連線並開始操作。

未連接 Arduino 時，也可啟用 Simulate Input，使用 WASD 進行測試。

## Development Environment｜開發環境

- Unity 6
- Arduino IDE
- Meta Quest 3S
- OpenXR
- XR Interaction Toolkit
- Netcode for GameObjects
- Unity Transport

## References｜參考資料

- [Arduino Documentation](https://docs.arduino.cc/)
- [Unity Documentation](https://docs.unity3d.com/)
- [Unity Netcode for GameObjects](https://docs-multiplayer.unity3d.com/netcode/current/about/)

## AI Usage｜AI 使用說明

本專案使用 ChatGPT 與 Codex 輔助系統架構設計、程式撰寫及除錯，並由開發者完成硬體接線、系統整合與實際功能測試。