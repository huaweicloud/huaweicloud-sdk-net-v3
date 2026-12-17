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
    /// 修改告警模板与资源分组关联关系请求体
    /// </summary>
    public class UpdateTemplateResourceGroupRelationsRequestBody 
    {

        /// <summary>
        /// **参数解释**： 资源分组ID列表。 **约束限制**： 资源分组ID最少为1个，不超过100个。 
        /// </summary>
        [JsonProperty("resource_group_ids", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> ResourceGroupIds { get; set; }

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
            sb.Append("class UpdateTemplateResourceGroupRelationsRequestBody {\n");
            sb.Append("  resourceGroupIds: ").Append(ResourceGroupIds).Append("\n");
            sb.Append("  inheritNotification: ").Append(InheritNotification).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as UpdateTemplateResourceGroupRelationsRequestBody);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(UpdateTemplateResourceGroupRelationsRequestBody input)
        {
            if (input == null) return false;
            if (this.ResourceGroupIds != input.ResourceGroupIds || (this.ResourceGroupIds != null && input.ResourceGroupIds != null && !this.ResourceGroupIds.SequenceEqual(input.ResourceGroupIds))) return false;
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
                if (this.ResourceGroupIds != null) hashCode = hashCode * 59 + this.ResourceGroupIds.GetHashCode();
                if (this.InheritNotification != null) hashCode = hashCode * 59 + this.InheritNotification.GetHashCode();
                return hashCode;
            }
        }
    }
}
