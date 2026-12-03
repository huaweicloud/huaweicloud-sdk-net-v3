using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.Workspace.V2.Model
{
    /// <summary>
    /// 更新限速配额请求。
    /// </summary>
    public class UpdateSpeedLimitQuotasReq 
    {

        /// <summary>
        /// 限速配额列表。
        /// </summary>
        [JsonProperty("speed_limit_quotas", NullValueHandling = NullValueHandling.Ignore)]
        public List<SpeedLimitQuotaItem> SpeedLimitQuotas { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class UpdateSpeedLimitQuotasReq {\n");
            sb.Append("  speedLimitQuotas: ").Append(SpeedLimitQuotas).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as UpdateSpeedLimitQuotasReq);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(UpdateSpeedLimitQuotasReq input)
        {
            if (input == null) return false;
            if (this.SpeedLimitQuotas != input.SpeedLimitQuotas || (this.SpeedLimitQuotas != null && input.SpeedLimitQuotas != null && !this.SpeedLimitQuotas.SequenceEqual(input.SpeedLimitQuotas))) return false;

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
                if (this.SpeedLimitQuotas != null) hashCode = hashCode * 59 + this.SpeedLimitQuotas.GetHashCode();
                return hashCode;
            }
        }
    }
}
