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
    /// 集群证书有效期
    /// </summary>
    public class ClusterCertDuration 
    {

        /// <summary>
        /// **参数解释：** 集群证书有效时间。 **约束限制：** duration、duration_minutes和expire_at参数至少需要指定一个，参数生效的优先级为：expire_at &gt; duration_minutes &gt; duration。 **取值范围：** -1或[1,1827] &gt; - 最小值为1天，最大值为5年，因此取值范围为1-1827（以天为单位，实际上限取决于5年内闰年的数量，例如5年内存在一个闰年则上限为1826天）； &gt; - 若填-1则为最大值5年。 **默认取值：** 不涉及
        /// </summary>
        [JsonProperty("duration", NullValueHandling = NullValueHandling.Ignore)]
        public int? Duration { get; set; }

        /// <summary>
        /// **参数解释：** 集群证书到期时间。 **约束限制：** duration、duration_minutes和expire_at参数至少需要指定一个，参数生效的优先级为：expire_at &gt; duration_minutes &gt; duration。 **取值范围：** 证书到期时间须在当前时间后15分钟至5年之间，参数格式为：2025-01-01 16:00:00 +0000 UTC。 **默认取值：** 不涉及
        /// </summary>
        [JsonProperty("expire_at", NullValueHandling = NullValueHandling.Ignore)]
        public string ExpireAt { get; set; }

        /// <summary>
        /// **参数解释：** 集群证书有效时间，单位为分钟。 **约束限制：** duration、duration_minutes和expire_at参数至少需要指定一个，参数生效的优先级为：expire_at &gt; duration_minutes &gt; duration。 **取值范围：** 最小值为15分钟，最大值为5年，因此取值范围为15-2630880（以分钟为单位，实际上限取决于5年内闰年的数量，例如5年内存在一个闰年则上限为2629440分钟）。 **默认取值：** 不涉及
        /// </summary>
        [JsonProperty("duration_minutes", NullValueHandling = NullValueHandling.Ignore)]
        public int? DurationMinutes { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ClusterCertDuration {\n");
            sb.Append("  duration: ").Append(Duration).Append("\n");
            sb.Append("  expireAt: ").Append(ExpireAt).Append("\n");
            sb.Append("  durationMinutes: ").Append(DurationMinutes).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ClusterCertDuration);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ClusterCertDuration input)
        {
            if (input == null) return false;
            if (this.Duration != input.Duration || (this.Duration != null && !this.Duration.Equals(input.Duration))) return false;
            if (this.ExpireAt != input.ExpireAt || (this.ExpireAt != null && !this.ExpireAt.Equals(input.ExpireAt))) return false;
            if (this.DurationMinutes != input.DurationMinutes || (this.DurationMinutes != null && !this.DurationMinutes.Equals(input.DurationMinutes))) return false;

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
                if (this.Duration != null) hashCode = hashCode * 59 + this.Duration.GetHashCode();
                if (this.ExpireAt != null) hashCode = hashCode * 59 + this.ExpireAt.GetHashCode();
                if (this.DurationMinutes != null) hashCode = hashCode * 59 + this.DurationMinutes.GetHashCode();
                return hashCode;
            }
        }
    }
}
