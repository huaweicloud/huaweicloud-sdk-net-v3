using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.Cce.V3.Model
{
    /// <summary>
    /// **参数解释：** 集群的OpenID Connect (OIDC) Provider配置信息。 **约束限制：** 该字段仅在获取指定的集群时返回。 **取值范围：** 不涉及 **默认取值：** 不涉及
    /// </summary>
    public class ClusterSpecOidcProvider 
    {

        /// <summary>
        /// **参数解释：** 是否开启集群的OIDC Provider功能。 **约束限制：** 不涉及 **取值范围：** - true: 已开启 - false: 未开启 **默认取值：** 不涉及
        /// </summary>
        [JsonProperty("oidcProviderEnabled", NullValueHandling = NullValueHandling.Ignore)]
        public bool? OidcProviderEnabled { get; set; }

        /// <summary>
        /// **参数解释：** OIDC Provider的访问地址。 **约束限制：** 不涉及 **取值范围：** 不涉及 **默认取值：** 不涉及
        /// </summary>
        [JsonProperty("oidcProviderUrl", NullValueHandling = NullValueHandling.Ignore)]
        public string OidcProviderUrl { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ClusterSpecOidcProvider {\n");
            sb.Append("  oidcProviderEnabled: ").Append(OidcProviderEnabled).Append("\n");
            sb.Append("  oidcProviderUrl: ").Append(OidcProviderUrl).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ClusterSpecOidcProvider);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ClusterSpecOidcProvider input)
        {
            if (input == null) return false;
            if (this.OidcProviderEnabled != input.OidcProviderEnabled || (this.OidcProviderEnabled != null && !this.OidcProviderEnabled.Equals(input.OidcProviderEnabled))) return false;
            if (this.OidcProviderUrl != input.OidcProviderUrl || (this.OidcProviderUrl != null && !this.OidcProviderUrl.Equals(input.OidcProviderUrl))) return false;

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
                if (this.OidcProviderEnabled != null) hashCode = hashCode * 59 + this.OidcProviderEnabled.GetHashCode();
                if (this.OidcProviderUrl != null) hashCode = hashCode * 59 + this.OidcProviderUrl.GetHashCode();
                return hashCode;
            }
        }
    }
}
