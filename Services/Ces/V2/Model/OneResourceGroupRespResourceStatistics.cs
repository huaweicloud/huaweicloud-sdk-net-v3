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
    /// **参数解释**： 资源分组中的资源信息统计。
    /// </summary>
    public class OneResourceGroupRespResourceStatistics 
    {

        /// <summary>
        /// **参数解释**： 该资源分组中指标告警当前处在告警状态的资源个数。 **取值范围**： 在0到9999999区间内。
        /// </summary>
        [JsonProperty("unhealthy", NullValueHandling = NullValueHandling.Ignore)]
        public int? Unhealthy { get; set; }

        /// <summary>
        /// **参数解释**： 该资源分组中资源的总个数。  **取值范围**： 在0到9999999区间内。
        /// </summary>
        [JsonProperty("total", NullValueHandling = NullValueHandling.Ignore)]
        public int? Total { get; set; }

        /// <summary>
        /// **参数解释**： 该资源分组中事件告警当前处在告警状态的资源个数。 **取值范围**： 在0到9999999区间内。
        /// </summary>
        [JsonProperty("event_unhealthy", NullValueHandling = NullValueHandling.Ignore)]
        public int? EventUnhealthy { get; set; }

        /// <summary>
        /// **参数解释**： 该资源分组中选择的资源类型个数，如资源分组添加了弹性云服务、弹性公网IP和带宽则值为2。 **取值范围**： 在0到9999999区间内。
        /// </summary>
        [JsonProperty("namespaces", NullValueHandling = NullValueHandling.Ignore)]
        public int? Namespaces { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class OneResourceGroupRespResourceStatistics {\n");
            sb.Append("  unhealthy: ").Append(Unhealthy).Append("\n");
            sb.Append("  total: ").Append(Total).Append("\n");
            sb.Append("  eventUnhealthy: ").Append(EventUnhealthy).Append("\n");
            sb.Append("  namespaces: ").Append(Namespaces).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as OneResourceGroupRespResourceStatistics);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(OneResourceGroupRespResourceStatistics input)
        {
            if (input == null) return false;
            if (this.Unhealthy != input.Unhealthy || (this.Unhealthy != null && !this.Unhealthy.Equals(input.Unhealthy))) return false;
            if (this.Total != input.Total || (this.Total != null && !this.Total.Equals(input.Total))) return false;
            if (this.EventUnhealthy != input.EventUnhealthy || (this.EventUnhealthy != null && !this.EventUnhealthy.Equals(input.EventUnhealthy))) return false;
            if (this.Namespaces != input.Namespaces || (this.Namespaces != null && !this.Namespaces.Equals(input.Namespaces))) return false;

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
                if (this.Unhealthy != null) hashCode = hashCode * 59 + this.Unhealthy.GetHashCode();
                if (this.Total != null) hashCode = hashCode * 59 + this.Total.GetHashCode();
                if (this.EventUnhealthy != null) hashCode = hashCode * 59 + this.EventUnhealthy.GetHashCode();
                if (this.Namespaces != null) hashCode = hashCode * 59 + this.Namespaces.GetHashCode();
                return hashCode;
            }
        }
    }
}
