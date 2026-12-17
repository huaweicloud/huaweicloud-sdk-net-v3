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
    /// **参数解释**： 模板级别 **取值范围**： 枚举值，为空时代表非优选 - PREFERRED：优选 
    /// </summary>
    /// <value>**参数解释**： 模板级别 **取值范围**： 枚举值，为空时代表非优选 - PREFERRED：优选 </value>
    
    [JsonConverter(typeof(StringEnumConverter))]
    
    public enum TemplateLevel
    {
        /// <summary>
        /// Enum PREFERRED for value: PREFERRED
        /// </summary>
        [EnumMember(Value = "PREFERRED")]
        PREFERRED = 1

    }

}
