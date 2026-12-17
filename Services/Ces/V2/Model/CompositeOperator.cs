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
    /// **参数解释**： 复合运算符。 **取值范围**: 当字段为空时，取值为**DEFAULT*** 枚举值： - AND：“与”运算。满足“全部”策略则发送告警。 - DEFAULT：“默认”运算。满足“任意”策略则发送告警。 - OR: 【已废弃】“或”运算。 
    /// </summary>
    /// <value>**参数解释**： 复合运算符。 **取值范围**: 当字段为空时，取值为**DEFAULT*** 枚举值： - AND：“与”运算。满足“全部”策略则发送告警。 - DEFAULT：“默认”运算。满足“任意”策略则发送告警。 - OR: 【已废弃】“或”运算。 </value>
    
    [JsonConverter(typeof(StringEnumConverter))]
    
    public enum CompositeOperator
    {
        /// <summary>
        /// Enum OR for value: OR
        /// </summary>
        [EnumMember(Value = "OR")]
        OR = 1,

        /// <summary>
        /// Enum AND for value: AND
        /// </summary>
        [EnumMember(Value = "AND")]
        AND = 2,

        /// <summary>
        /// Enum DEFAULT for value: DEFAULT
        /// </summary>
        [EnumMember(Value = "DEFAULT")]
        DEFAULT = 3

    }

}
