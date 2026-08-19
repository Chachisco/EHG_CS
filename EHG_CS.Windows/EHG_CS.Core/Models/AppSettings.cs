using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace EHG_CS.Core.Models
{
    public class AppSettings
    {
        [JsonPropertyName("weekly_limit_hours")]
        public double WeeklyLimitHours { get; set; } = 40.0;

        [JsonPropertyName("safety_margin_dba")]
        public double SafetyMarginDba { get; set; } = 3.0;

        [JsonPropertyName("default_device_id")]
        public string DefaultDeviceId { get; set; } = string.Empty;

        [JsonPropertyName("devices")]
        public List<DeviceProfile> Devices { get; set; } = new List<DeviceProfile>();
    }
}