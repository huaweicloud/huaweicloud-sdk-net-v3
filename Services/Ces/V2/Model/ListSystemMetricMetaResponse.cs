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
    /// Response Object
    /// </summary>
    public class ListSystemMetricMetaResponse : SdkResponse
    {

        /// <summary>
        /// **参数解释**： 云服务指标列表条目，包含云服务指标的详细信息。 
        /// </summary>
        [JsonProperty("system_metrics", NullValueHandling = NullValueHandling.Ignore)]
        public List<MetricItem> SystemMetrics { get; set; }

        /// <summary>
        /// **参数解释**： 记录总数。 
        /// </summary>
        [JsonProperty("count", NullValueHandling = NullValueHandling.Ignore)]
        public int? Count { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ListSystemMetricMetaResponse {\n");
            sb.Append("  systemMetrics: ").Append(SystemMetrics).Append("\n");
            sb.Append("  count: ").Append(Count).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ListSystemMetricMetaResponse);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ListSystemMetricMetaResponse input)
        {
            if (input == null) return false;
            if (this.SystemMetrics != input.SystemMetrics || (this.SystemMetrics != null && input.SystemMetrics != null && !this.SystemMetrics.SequenceEqual(input.SystemMetrics))) return false;
            if (this.Count != input.Count || (this.Count != null && !this.Count.Equals(input.Count))) return false;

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
                if (this.SystemMetrics != null) hashCode = hashCode * 59 + this.SystemMetrics.GetHashCode();
                if (this.Count != null) hashCode = hashCode * 59 + this.Count.GetHashCode();
                return hashCode;
            }
        }
    }
}
