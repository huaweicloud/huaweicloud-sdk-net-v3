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
    /// **参数解释**： 指标无数据上报时无数据处理方法，是否忽略数据不足状态的告警（废弃字段，请使用新参数no_data_processing_mode）。 **约束限制**： 不涉及 **取值范围**： - true：忽略，不产生无数据告警。 - false：不忽略，产生无数据告警。 **默认取值**： false 
    /// </summary>
    public class IgnoreInsufficientData 
    {



    }
}
