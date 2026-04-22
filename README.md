# 📦 NBBatteryMonitor

一個簡單的 **Windows 筆電電池監控工具**，可依設定：

- 🔋 低電量提醒
- 🔌 充電完成提醒
- 🔔 多種提醒模式（一次 / 間隔 / 警報）
- 🔊 播放不同音效

---

## 🚀 功能特色

- 定期監控電池狀態（輪詢）
- 支援兩種事件：
  - 低電量（Low Battery）
  - 充電完成（Charge Complete）
- 支援三種提醒模式：
  - `Once`：只提醒一次
  - `Interval`：每隔 N 分鐘提醒
  - `Alarm`：每次檢查都提醒
- 不同事件使用不同音效

---

## 🧱 專案需求

- .NET 8（或以上）
- Windows（使用 `System.Windows.Forms` 讀取電池資訊）

---

## 📁 專案結構

```
NBBatteryMonitor/
│
├─ Program.cs
├─ appsettings.json
├─ low.wav
├─ complete.wav
```

---

## ⚙️ 設定檔說明（appsettings.json）

```json
{
  "BatteryMonitor": {
    "IntervalSeconds": 60,

    "LowBattery": {
      "Enabled": true,
      "Threshold": 20,
      "Mode": "Interval",
      "ReminderIntervalMinutes": 5
    },

    "ChargeComplete": {
      "Enabled": true,
      "Threshold": 90,
      "Mode": "Once",
      "ReminderIntervalMinutes": 5
    }
  }
}
```

---

## 🔍 設定說明

### 🕒 IntervalSeconds

每幾秒檢查一次電池狀態

---

### 🔋 LowBattery（低電量）

| 參數                    | 說明            |
| ----------------------- | --------------- |
| Enabled                 | 是否啟用        |
| Threshold               | 低於多少 % 觸發 |
| Mode                    | 提醒模式        |
| ReminderIntervalMinutes | 間隔提醒用      |

---

### 🔌 ChargeComplete（充電完成）

| 參數                    | 說明            |
| ----------------------- | --------------- |
| Enabled                 | 是否啟用        |
| Threshold               | 高於多少 % 觸發 |
| Mode                    | 提醒模式        |
| ReminderIntervalMinutes | 間隔提醒用      |

---

## 🔔 提醒模式（ReminderMode）

| 模式       | 行為               |
| ---------- | ------------------ |
| `Once`     | 進入條件時提醒一次 |
| `Interval` | 每隔 N 分鐘提醒    |
| `Alarm`    | 每次檢查都提醒     |

---

### 預設檔案

| 檔名         | 用途         |
| ------------ | ------------ |
| low.wav      | 低電量提醒   |
| complete.wav | 充電完成提醒 |

---

### ⚠️ 注意

- 只支援 `.wav`（使用 `SoundPlayer`）
- 音效檔需設定：
  - `Copy to Output Directory = Copy if newer`

---

## ▶️ 執行方式

```bash
dotnet run
```

或編譯後直接執行：

```bash
NBBatteryMonitor.exe
```

---

## 🧠 運作邏輯

### 低電量觸發條件

```
未插電 AND 電量 <= Threshold
```

---

### 充電完成觸發條件

```
插電中 AND 電量 >= Threshold
```

---

### 提醒重置條件

- 電量離開門檻區間
- 或插電狀態改變

---

## 🔧 開發說明

### 使用技術

- System.Windows.Forms.SystemInformation.PowerStatus
- Microsoft.Extensions.Configuration
- SoundPlayer

---

## 📌 備註

- 若裝置沒有電池（桌機 / VM），將無法取得資訊
- 某些廠牌可能回傳不完整電池資料
