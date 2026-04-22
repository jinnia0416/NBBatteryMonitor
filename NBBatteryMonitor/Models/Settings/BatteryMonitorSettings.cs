using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static NBBatteryMonitor.Models.Settings.BatteryMonitorSettings;

namespace NBBatteryMonitor.Models.Settings
{
    public class BatteryMonitorSettings
    {
        /// <summary>
        /// 輪尋秒數
        /// </summary>
        public int IntervalSeconds { get; set; }

        /// <summary>
        /// 低於電量提醒
        /// </summary>
        public BatteryRuleSettings LowBattery { get; set; } = new();

        /// <summary>
        /// 充飽電提醒
        /// </summary>
        public BatteryRuleSettings ChargeComplete { get; set; } = new();
    }

    /// <summary>
    /// 電池規則設定
    /// </summary>
    public class BatteryRuleSettings
    {
        /// <summary>
        /// 啟用狀態
        /// </summary>
        public bool Enabled { get; set; }

        /// <summary>
        /// 臨界值
        /// </summary>
        public int Threshold { get; set; }

        /// <summary>
        /// 模式
        /// </summary>
        public ReminderMode Mode { get; set; } = ReminderMode.Once;

        /// <summary>
        /// 間隔提醒多久一次
        /// </summary>
        public int ReminderIntervalMinutes { get; set; } = 5;

        /// <summary>
        /// 監控模式
        /// </summary>
        public enum ReminderMode
        {
            Alarm,
            Once,
            Interval
        }
    }
}