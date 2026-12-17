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
    /// **参数解释**： 通知内容模板信息。 **约束限制**： 不涉及。 **取值范围**： 不涉及。 **默认取值**： 不涉及。 
    /// </summary>
    public class NotificationTemplateInfo 
    {

        /// <summary>
        /// **参数解释**： 指标类型通知内容模板信息。 **约束限制**： 列表对象数量为0到8。 
        /// </summary>
        [JsonProperty("metric_template_info", NullValueHandling = NullValueHandling.Ignore)]
        public List<NotificationTemplate> MetricTemplateInfo { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class NotificationTemplateInfo {\n");
            sb.Append("  metricTemplateInfo: ").Append(MetricTemplateInfo).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as NotificationTemplateInfo);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(NotificationTemplateInfo input)
        {
            if (input == null) return false;
            if (this.MetricTemplateInfo != input.MetricTemplateInfo || (this.MetricTemplateInfo != null && input.MetricTemplateInfo != null && !this.MetricTemplateInfo.SequenceEqual(input.MetricTemplateInfo))) return false;

            return true;
        }

        /// <summary>
        /// Get hash code
        /// </summary>
        public override int GetHashCode()
        {
            unchecked // Overflow is fine, just wrap
            {
                var hashCode = 41;
                if (this.MetricTemplateInfo != null) hashCode = hashCode * 59 + this.MetricTemplateInfo.GetHashCode();
                return hashCode;
            }
        }
    }
}
