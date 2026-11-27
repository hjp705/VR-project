# VR HW3

在 Windows 的 Unity 6.0.80f1 開啟 `Assets/Scenes/SampleScene.unity`。Arduino UNO 經 USB 把 HW-504 的輸入送給 Unity。Unity 計算 Cube 的物理並把 LED 指令送回 Arduino。Wi-Fi 同步留待 Windows 實機驗收後再整合。Quest Android 不會載入 Windows 的 SerialPort 程式。

## 接線

| HW-504／LED | Arduino UNO |
| --- | --- |
| VCC | 5V |
| GND | GND |
| VRx | A0 |
| VRy | A1 |
| SW | 未接 |
| LED 正極，串聯 220 Ω 電阻 | D4 |
| LED 負極 | GND |

保留既有 Arduino sketch。使用 115200 baud，每筆訊息以 LF 結尾。Arduino 傳送 `JOY:512,512`，Unity 傳送 `LED:1` 或 `LED:0`。LED 沒有回傳確認，Unity 只能記錄成功寫到序列埠的指令。

## 操作

1. 將 Arduino 接到 Windows，關閉 Arduino Serial Monitor 等可能占用 COM 的工具。在 `ArduinoManager` 填入實際 COM Port，場景預設保留 COM8。
2. 進入 Play Mode。用搖桿沿 X、Z 移動，放開會停止水平移動。可在 Inspector 調整中心值、Dead Zone、Move Speed 和反向選項。
3. 將 Cube 推出平台。Cube 低於 Y = −1 時會停止接收搖桿並送出 `LED:1`。點擊 RESET 回到起始位置並送出 `LED:0`。LED ON／OFF 按鈕供除錯。
4. 沒有 Arduino 時，在進入 Play Mode 前勾選 `ArduinoManager > Simulate Input`。在 Game 視窗使用 WASD，滑鼠可點擊 RESET。Console 顯示模擬 LED 指令。
5. 使用支援的 OpenXR 裝置時，以控制器指向按鈕並按下扳機。Quest 3S 要獨立接收 PC 的遊戲資料仍需 Wi-Fi 同步。

## 原因

舊場景的 Ground 是世界原點上的 10 × 10 Plane，有啟用的非 Trigger Mesh Collider，Cube 與 Ground 在同一個可碰撞的 Default layer。Cube 自身缺少 Collider，造成 Rigidbody 受到重力後無法與 Ground 接觸。現在使用 4 × 0.2 × 4 的實心平台，Cube 和 Ground 各有 Box Collider。

## 驗收結果

- Unity 6000.0.80f1 批次編譯與驗收成功。驗收在專案副本使用原版本套件，正式專案的 Packages 設定未改動。
- 模擬輸入通過中心出生、平台支撐、死區、四向移動、放開停止、無效 JOY 資料和 0.3 秒逾時測試。連續兩次推出平台，兩次都自然落下並產生模擬 LED:1。序列化的 RESET 按鈕事件均回復位置與速度並產生模擬 LED:0。
- 實體 Arduino 在 COM8 傳回 JOY。Unity 成功寫入 LED:1 與 LED:0，停用元件後重新開啟同一 COM Port 成功。這項測試直接觸發元件的生命週期，實際退出互動式 Play Mode 和肉眼觀察 LED 尚待確認。
- RESET、LED ON、LED OFF 已儲存 On Click 綁定。沿用 XR Origin 的左右手 Near-Far Interactor 遠距射線與 UI Press 動作，Android 啟用 Touch Plus 控制器設定檔。Quest 3S 的實際扳機點擊尚待驗證。
