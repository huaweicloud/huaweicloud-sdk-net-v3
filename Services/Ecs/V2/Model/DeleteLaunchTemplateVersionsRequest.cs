using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.Ecs.V2.Model
{
    /// <summary>
    /// Request Object
    /// </summary>
    public class DeleteLaunchTemplateVersionsRequest 
    {

        /// <summary>
        /// 模板版本ID。
        /// </summary>
        [SDKProperty("template_version_id", IsPath = true)]
        [JsonProperty("template_version_id", NullValueHandling = NullValueHandling.Ignore)]
        public string TemplateVersionId { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class DeleteLaunchTemplateVersionsRequest {\n");
            sb.Append("  templateVersionId: ").Append(TemplateVersionId).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as DeleteLaunchTemplateVersionsRequest);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(DeleteLaunchTemplateVersionsRequest input)
        {
            if (input == null) return false;
            if (this.TemplateVersionId != input.TemplateVersionId || (this.TemplateVersionId != null && !this.TemplateVersionId.Equals(input.TemplateVersionId))) return false;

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
                if (this.TemplateVersionId != null) hashCode = hashCode * 59 + this.TemplateVersionId.GetHashCode();
                return hashCode;
            }
        }
    }
}
