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
    /// 修改资源分组与告警模板关联关系请求体
    /// </summary>
    public class UpdateResourceGroupTemplateRelationsRequestBody 
    {

        /// <summary>
        /// **参数解释**： 告警模板ID列表。 **约束限制**： 告警模板ID不超过100个。 &gt; 当告警模板ID列表为空或不传时，会解除资源分组关联的全部告警模板。 
        /// </summary>
        [JsonProperty("template_ids", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> TemplateIds { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("inherit_notification", NullValueHandling = NullValueHandling.Ignore)]
        public InheritNotification? InheritNotification { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class UpdateResourceGroupTemplateRelationsRequestBody {\n");
            sb.Append("  templateIds: ").Append(TemplateIds).Append("\n");
            sb.Append("  inheritNotification: ").Append(InheritNotification).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as UpdateResourceGroupTemplateRelationsRequestBody);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(UpdateResourceGroupTemplateRelationsRequestBody input)
        {
            if (input == null) return false;
            if (this.TemplateIds != input.TemplateIds || (this.TemplateIds != null && input.TemplateIds != null && !this.TemplateIds.SequenceEqual(input.TemplateIds))) return false;
            if (this.InheritNotification != input.InheritNotification || (this.InheritNotification != null && !this.InheritNotification.Equals(input.InheritNotification))) return false;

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
                if (this.TemplateIds != null) hashCode = hashCode * 59 + this.TemplateIds.GetHashCode();
                if (this.InheritNotification != null) hashCode = hashCode * 59 + this.InheritNotification.GetHashCode();
                return hashCode;
            }
        }
    }
}
