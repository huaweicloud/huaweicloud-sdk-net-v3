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
    /// **参数解释**： 资源层级。 **取值范围**： - product：云产品。 - dimension：子维度。 
    /// </summary>
    /// <value>**参数解释**： 资源层级。 **取值范围**： - product：云产品。 - dimension：子维度。 </value>
    
    [JsonConverter(typeof(StringEnumConverter))]
    
    public enum ResourceLevelResp
    {
        /// <summary>
        /// Enum PRODUCT for value: product
        /// </summary>
        [EnumMember(Value = "product")]
        PRODUCT = 1,

        /// <summary>
        /// Enum DIMENSION for value: dimension
        /// </summary>
        [EnumMember(Value = "dimension")]
        DIMENSION = 2

    }

}
