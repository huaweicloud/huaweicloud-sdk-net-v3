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
    /// **参数解释**： 告警条件判断周期，单位为秒。 **约束限制**： 不涉及。 **取值范围**： - 0：是默认值，事件类告警该字段用0即可。 - 1：代表指标的原始周期，比如RDS监控指标原始周期是60s，表示该RDS指标按60s周期为一个数据点参与告警计算。 - 300：代表指标按5分钟聚合周期为一个数据点参与告警计算。 - 1200：代表指标按20分钟聚合周期为一个数据点参与告警计算。 - 3600：代表指标按1小时聚合周期为一个数据点参与告警计算。 - 14400：代表指标按4小时聚合周期为一个数据点参与告警计算。 - 86400：代表指标按1天聚合周期为一个数据点参与告警计算。 **默认取值**： 不涉及。 
    /// </summary>
    /// <value>**参数解释**： 告警条件判断周期，单位为秒。 **约束限制**： 不涉及。 **取值范围**： - 0：是默认值，事件类告警该字段用0即可。 - 1：代表指标的原始周期，比如RDS监控指标原始周期是60s，表示该RDS指标按60s周期为一个数据点参与告警计算。 - 300：代表指标按5分钟聚合周期为一个数据点参与告警计算。 - 1200：代表指标按20分钟聚合周期为一个数据点参与告警计算。 - 3600：代表指标按1小时聚合周期为一个数据点参与告警计算。 - 14400：代表指标按4小时聚合周期为一个数据点参与告警计算。 - 86400：代表指标按1天聚合周期为一个数据点参与告警计算。 **默认取值**： 不涉及。 </value>
    
    [JsonConverter(typeof(StringEnumConverter))]
    
    public enum Period
    {
        /// <summary>
        /// Enum NUMBER_0 for value: 0
        /// </summary>
        [EnumMember(Value = "0")]
        NUMBER_0 = 1,

        /// <summary>
        /// Enum NUMBER_1 for value: 1
        /// </summary>
        [EnumMember(Value = "1")]
        NUMBER_1 = 2,

        /// <summary>
        /// Enum NUMBER_300 for value: 300
        /// </summary>
        [EnumMember(Value = "300")]
        NUMBER_300 = 3,

        /// <summary>
        /// Enum NUMBER_1200 for value: 1200
        /// </summary>
        [EnumMember(Value = "1200")]
        NUMBER_1200 = 4,

        /// <summary>
        /// Enum NUMBER_3600 for value: 3600
        /// </summary>
        [EnumMember(Value = "3600")]
        NUMBER_3600 = 5,

        /// <summary>
        /// Enum NUMBER_14400 for value: 14400
        /// </summary>
        [EnumMember(Value = "14400")]
        NUMBER_14400 = 6,

        /// <summary>
        /// Enum NUMBER_86400 for value: 86400
        /// </summary>
        [EnumMember(Value = "86400")]
        NUMBER_86400 = 7

    }

}
