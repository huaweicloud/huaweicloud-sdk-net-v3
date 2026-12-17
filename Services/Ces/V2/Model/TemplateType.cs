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
    /// **参数解释**： 模板类型。 **取值范围**： - system：默认指标模板。 - custom： 自定义指标模板。    - system_event： 默认事件模板。 - custom_event： 自定义事件模板。    - system_custom_event： 全部事件模板。 
    /// </summary>
    /// <value>**参数解释**： 模板类型。 **取值范围**： - system：默认指标模板。 - custom： 自定义指标模板。    - system_event： 默认事件模板。 - custom_event： 自定义事件模板。    - system_custom_event： 全部事件模板。 </value>
    
    [JsonConverter(typeof(StringEnumConverter))]
    
    public enum TemplateType
    {
        /// <summary>
        /// Enum SYSTEM for value: system
        /// </summary>
        [EnumMember(Value = "system")]
        SYSTEM = 1,

        /// <summary>
        /// Enum CUSTOM for value: custom
        /// </summary>
        [EnumMember(Value = "custom")]
        CUSTOM = 2

    }

}
