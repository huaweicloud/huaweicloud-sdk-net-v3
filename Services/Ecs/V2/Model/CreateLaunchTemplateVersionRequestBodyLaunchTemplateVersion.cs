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
    /// 
    /// </summary>
    public class CreateLaunchTemplateVersionRequestBodyLaunchTemplateVersion 
    {

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("template_data", NullValueHandling = NullValueHandling.Ignore)]
        public TemplateData TemplateData { get; set; }

        /// <summary>
        /// 版本描述
        /// </summary>
        [JsonProperty("version_description", NullValueHandling = NullValueHandling.Ignore)]
        public string VersionDescription { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CreateLaunchTemplateVersionRequestBodyLaunchTemplateVersion {\n");
            sb.Append("  templateData: ").Append(TemplateData).Append("\n");
            sb.Append("  versionDescription: ").Append(VersionDescription).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as CreateLaunchTemplateVersionRequestBodyLaunchTemplateVersion);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(CreateLaunchTemplateVersionRequestBodyLaunchTemplateVersion input)
        {
            if (input == null) return false;
            if (this.TemplateData != input.TemplateData || (this.TemplateData != null && !this.TemplateData.Equals(input.TemplateData))) return false;
            if (this.VersionDescription != input.VersionDescription || (this.VersionDescription != null && !this.VersionDescription.Equals(input.VersionDescription))) return false;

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
                if (this.TemplateData != null) hashCode = hashCode * 59 + this.TemplateData.GetHashCode();
                if (this.VersionDescription != null) hashCode = hashCode * 59 + this.VersionDescription.GetHashCode();
                return hashCode;
            }
        }
    }
}
