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
    /// **参数解释**： 告警规则的通知是否继承资源分组的通知配置。 **约束限制**： 不涉及 **取值范围**： - inherit: 继承。关联创建的告警规则会继承资源分组的通知配置。 - no_inherit: 不继承。关联创建的告警规则不会继承资源分组的通知配置。 **默认取值**： 不涉及 
    /// </summary>
    /// <value>**参数解释**： 告警规则的通知是否继承资源分组的通知配置。 **约束限制**： 不涉及 **取值范围**： - inherit: 继承。关联创建的告警规则会继承资源分组的通知配置。 - no_inherit: 不继承。关联创建的告警规则不会继承资源分组的通知配置。 **默认取值**： 不涉及 </value>
    
    [JsonConverter(typeof(StringEnumConverter))]
    
    public enum InheritNotification
    {
        /// <summary>
        /// Enum INHERIT for value: inherit
        /// </summary>
        [EnumMember(Value = "inherit")]
        INHERIT = 1,

        /// <summary>
        /// Enum NO_INHERIT for value: no_inherit
        /// </summary>
        [EnumMember(Value = "no_inherit")]
        NO_INHERIT = 2

    }

}
