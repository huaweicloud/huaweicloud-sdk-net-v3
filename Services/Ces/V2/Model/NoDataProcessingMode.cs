using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.Ces.V2.Model
{
    /// <summary>
    /// **参数解释**： 指标无数据上报时无数据处理方法（替代原参数ignore_insufficient_data）。 **取值范围**： 枚举值 - NO_ACTION：不产生无数据告警 - SEND_NO_DATA_ALARM：产生无数据告警 - RECOVER_ALARM：视为恢复 
    /// </summary>
    /// <value>**参数解释**： 指标无数据上报时无数据处理方法（替代原参数ignore_insufficient_data）。 **取值范围**： 枚举值 - NO_ACTION：不产生无数据告警 - SEND_NO_DATA_ALARM：产生无数据告警 - RECOVER_ALARM：视为恢复 </value>
    
    [JsonConverter(typeof(StringEnumConverter))]
    
    public enum NoDataProcessingMode
    {
        /// <summary>
        /// Enum NO_ACTION for value: NO_ACTION
        /// </summary>
        [EnumMember(Value = "NO_ACTION")]
        NO_ACTION = 1,

        /// <summary>
        /// Enum SEND_NO_DATA_ALARM for value: SEND_NO_DATA_ALARM
        /// </summary>
        [EnumMember(Value = "SEND_NO_DATA_ALARM")]
        SEND_NO_DATA_ALARM = 2,

        /// <summary>
        /// Enum RECOVER_ALARM for value: RECOVER_ALARM
        /// </summary>
        [EnumMember(Value = "RECOVER_ALARM")]
        RECOVER_ALARM = 3

    }

}
