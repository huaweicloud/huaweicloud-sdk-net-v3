using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.ModelArts.V1.Model
{
    /// <summary>
    /// 
    /// </summary>
    public class PodSpecResp 
    {

        /// <summary>
        /// **参数解释**：privilege容器镜像tag，存量未重启实例为空。 **取值范围**：不涉及。
        /// </summary>
        [JsonProperty("privilege_version", NullValueHandling = NullValueHandling.Ignore)]
        public string PrivilegeVersion { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class PodSpecResp {\n");
            sb.Append("  privilegeVersion: ").Append(PrivilegeVersion).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as PodSpecResp);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(PodSpecResp input)
        {
            if (input == null) return false;
            if (this.PrivilegeVersion != input.PrivilegeVersion || (this.PrivilegeVersion != null && !this.PrivilegeVersion.Equals(input.PrivilegeVersion))) return false;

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
                if (this.PrivilegeVersion != null) hashCode = hashCode * 59 + this.PrivilegeVersion.GetHashCode();
                return hashCode;
            }
        }
    }
}
