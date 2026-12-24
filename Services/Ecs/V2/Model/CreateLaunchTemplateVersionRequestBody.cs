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
    public class CreateLaunchTemplateVersionRequestBody 
    {

        /// <summary>
        /// 启动模板id
        /// </summary>
        [JsonProperty("launch_template_id", NullValueHandling = NullValueHandling.Ignore)]
        public string LaunchTemplateId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("launch_template_version", NullValueHandling = NullValueHandling.Ignore)]
        public CreateLaunchTemplateVersionRequestBodyLaunchTemplateVersion LaunchTemplateVersion { get; set; }

        /// <summary>
        /// 预检，只校验权限等初级信息。
        /// </summary>
        [JsonProperty("dry_run", NullValueHandling = NullValueHandling.Ignore)]
        public bool? DryRun { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CreateLaunchTemplateVersionRequestBody {\n");
            sb.Append("  launchTemplateId: ").Append(LaunchTemplateId).Append("\n");
            sb.Append("  launchTemplateVersion: ").Append(LaunchTemplateVersion).Append("\n");
            sb.Append("  dryRun: ").Append(DryRun).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as CreateLaunchTemplateVersionRequestBody);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(CreateLaunchTemplateVersionRequestBody input)
        {
            if (input == null) return false;
            if (this.LaunchTemplateId != input.LaunchTemplateId || (this.LaunchTemplateId != null && !this.LaunchTemplateId.Equals(input.LaunchTemplateId))) return false;
            if (this.LaunchTemplateVersion != input.LaunchTemplateVersion || (this.LaunchTemplateVersion != null && !this.LaunchTemplateVersion.Equals(input.LaunchTemplateVersion))) return false;
            if (this.DryRun != input.DryRun || (this.DryRun != null && !this.DryRun.Equals(input.DryRun))) return false;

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
                if (this.LaunchTemplateId != null) hashCode = hashCode * 59 + this.LaunchTemplateId.GetHashCode();
                if (this.LaunchTemplateVersion != null) hashCode = hashCode * 59 + this.LaunchTemplateVersion.GetHashCode();
                if (this.DryRun != null) hashCode = hashCode * 59 + this.DryRun.GetHashCode();
                return hashCode;
            }
        }
    }
}
