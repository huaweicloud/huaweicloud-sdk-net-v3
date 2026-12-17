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
    /// **参数解释**： 告警类型。 **取值范围**： 枚举值。 - metric：指标。 - event：事件。 - availability：可用性。 - wan：广域网质量。 - website：站点监控。 
    /// </summary>
    /// <value>**参数解释**： 告警类型。 **取值范围**： 枚举值。 - metric：指标。 - event：事件。 - availability：可用性。 - wan：广域网质量。 - website：站点监控。 </value>
    
    [JsonConverter(typeof(StringEnumConverter))]
    
    public enum RuleTypeResp
    {
        /// <summary>
        /// Enum METRIC for value: metric
        /// </summary>
        [EnumMember(Value = "metric")]
        METRIC = 1,

        /// <summary>
        /// Enum EVENT for value: event
        /// </summary>
        [EnumMember(Value = "event")]
        EVENT = 2,

        /// <summary>
        /// Enum AVAILABILITY for value: availability
        /// </summary>
        [EnumMember(Value = "availability")]
        AVAILABILITY = 3,

        /// <summary>
        /// Enum WAN for value: wan
        /// </summary>
        [EnumMember(Value = "wan")]
        WAN = 4,

        /// <summary>
        /// Enum WEBSITE for value: website
        /// </summary>
        [EnumMember(Value = "website")]
        WEBSITE = 5

    }

}
