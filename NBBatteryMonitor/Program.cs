using Microsoft.Extensions.Configuration;
using NBBatteryMonitor.Models.Settings;
using System.Media;
using static NBBatteryMonitor.Models.Settings.BatteryRuleSettings;

namespace NBBatteryMonitor
{
    internal class Program
    {
        /// <summary>
        /// 設定檔
        /// </summary>
        static BatteryMonitorSettings settings = new();

        /// <summary>
        /// 低電量音效位置
        /// </summary>
        static readonly string LowSoundPath = "low.wav";

        /// <summary>
        /// 充飽電音效位置
        /// </summary>
        static readonly string CompleteSoundPath = "complete.wav";


        // LowBattery 狀態
        static bool lowBatteryNotified = false;
        static DateTime lowBatteryLastNotifyTime = DateTime.MinValue;

        // ChargeComplete 狀態
        static bool chargeCompleteNotified = false;
        static DateTime chargeCompleteLastNotifyTime = DateTime.MinValue;

        // =================

        [STAThread]
        static async Task Main()
        {
            // 讀取設定
            LoadConfig();

            Console.WriteLine($"輪尋秒數: {settings.IntervalSeconds}");
            Console.WriteLine($"電量不足設定 臨界值: {settings.LowBattery.Threshold}, 執行模式: {settings.LowBattery.Mode}");
            Console.WriteLine($"充飽設定 臨界值: {settings.ChargeComplete.Threshold}, 執行模式: {settings.ChargeComplete.Mode}");
            Console.WriteLine("電池監控啟動...");

            while (true)
            {
                var power = SystemInformation.PowerStatus;

                int percent = (int)(power.BatteryLifePercent * 100);
                bool plugged = power.PowerLineStatus == PowerLineStatus.Online;

                Console.WriteLine($"[{DateTime.Now}] 電量: {percent}% / 插電: {plugged}");

                HandleLowBattery(percent, plugged);
                HandleChargeComplete(percent, plugged);

                await Task.Delay(TimeSpan.FromSeconds(settings.IntervalSeconds));
            }
        }

        static void HandleLowBattery(int percent, bool plugged)
        {
            if (!settings.LowBattery.Enabled)
            {
                ResetLowBatteryState();
                return;
            }

            // 條件：沒插電 + 低於門檻
            if (!plugged && percent <= settings.LowBattery.Threshold)
            {
                TriggerReminder(
                    settings.LowBattery,
                    percent,
                    "低電量提醒",
                    LowSoundPath,
                    ref lowBatteryNotified,
                    ref lowBatteryLastNotifyTime);
            }
            else
            {
                ResetLowBatteryState();
            }
        }

        static void HandleChargeComplete(int percent, bool plugged)
        {
            if (!settings.ChargeComplete.Enabled)
            {
                ResetChargeCompleteState();
                return;
            }

            // 條件：插電中 + 充到門檻以上
            if (plugged && percent >= settings.ChargeComplete.Threshold)
            {
                TriggerReminder(
                    settings.ChargeComplete,
                    percent,
                    "充電完成提醒",
                    CompleteSoundPath,
                    ref chargeCompleteNotified,
                    ref chargeCompleteLastNotifyTime);
            }
            else
            {
                ResetChargeCompleteState();
            }
        }

        static void TriggerReminder(
            BatteryRuleSettings rule,
            int percent,
            string title,
            string soundPath,
            ref bool notified,
            ref DateTime lastNotifyTime)
        {
            switch (rule.Mode)
            {
                case ReminderMode.Alarm:
                    Console.WriteLine($"{title}：目前電量 {percent}%");
                    PlaySound(soundPath);
                    break;

                case ReminderMode.Once:
                    if (!notified)
                    {
                        Console.WriteLine($"{title}：目前電量 {percent}%");
                        PlaySound(soundPath);
                        notified = true;
                    }
                    break;

                case ReminderMode.Interval:
                    if (lastNotifyTime == DateTime.MinValue ||
                        (DateTime.Now - lastNotifyTime).TotalMinutes >= rule.ReminderIntervalMinutes)
                    {
                        Console.WriteLine($"{title}：目前電量 {percent}%");
                        PlaySound(soundPath);
                        lastNotifyTime = DateTime.Now;
                    }
                    break;
            }
        }

        static void ResetLowBatteryState()
        {
            lowBatteryNotified = false;
            lowBatteryLastNotifyTime = DateTime.MinValue;
        }

        static void ResetChargeCompleteState()
        {
            chargeCompleteNotified = false;
            chargeCompleteLastNotifyTime = DateTime.MinValue;
        }

        static void LoadConfig()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            settings = config.GetSection("BatteryMonitor").Get<BatteryMonitorSettings>()!;
        }

        static void PlaySound(string soundPath)
        {
            try
            {
                if (File.Exists(soundPath))
                {
                    using var player = new SoundPlayer(soundPath);
                    player.Play(); // 非同步播放
                }
                else
                {
                    // fallback：系統 beep
                    Console.Beep(1000, 1000); // 頻率, 毫秒
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"播放音效失敗: {ex.Message}");
            }
        }
    }
}