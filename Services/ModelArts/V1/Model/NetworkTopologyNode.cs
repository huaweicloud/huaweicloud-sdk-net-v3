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
    /// 资源池网络拓扑节点信息。
    /// </summary>
    public class NetworkTopologyNode 
    {

        /// <summary>
        /// 拓扑层级类型,可扩展。当前取值如下： - roce：参数面网络 - superpod：超平面网络 - rack：机柜（仅A5机型存在）
        /// </summary>
        [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
        public string Type { get; set; }

        /// <summary>
        /// 该层级下所有节点总数。
        /// </summary>
        [JsonProperty("count", NullValueHandling = NullValueHandling.Ignore)]
        public int? Count { get; set; }

        /// <summary>
        /// 该层级下可用节点数（状态为Available且非HA冗余的节点）。
        /// </summary>
        [JsonProperty("availableCount", NullValueHandling = NullValueHandling.Ignore)]
        public int? AvailableCount { get; set; }

        /// <summary>
        /// 资源规格名称。
        /// </summary>
        [JsonProperty("resourceflavor", NullValueHandling = NullValueHandling.Ignore)]
        public string Resourceflavor { get; set; }

        /// <summary>
        /// 对应的节点标签键。
        /// </summary>
        [JsonProperty("labelkey", NullValueHandling = NullValueHandling.Ignore)]
        public string Labelkey { get; set; }

        /// <summary>
        /// 对应的节点标签值。
        /// </summary>
        [JsonProperty("labelvalue", NullValueHandling = NullValueHandling.Ignore)]
        public string Labelvalue { get; set; }

        /// <summary>
        /// 子拓扑节点列表。
        /// </summary>
        [JsonProperty("subs", NullValueHandling = NullValueHandling.Ignore)]
        public List<NetworkTopologyNode> Subs { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class NetworkTopologyNode {\n");
            sb.Append("  type: ").Append(Type).Append("\n");
            sb.Append("  count: ").Append(Count).Append("\n");
            sb.Append("  availableCount: ").Append(AvailableCount).Append("\n");
            sb.Append("  resourceflavor: ").Append(Resourceflavor).Append("\n");
            sb.Append("  labelkey: ").Append(Labelkey).Append("\n");
            sb.Append("  labelvalue: ").Append(Labelvalue).Append("\n");
            sb.Append("  subs: ").Append(Subs).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as NetworkTopologyNode);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(NetworkTopologyNode input)
        {
            if (input == null) return false;
            if (this.Type != input.Type || (this.Type != null && !this.Type.Equals(input.Type))) return false;
            if (this.Count != input.Count || (this.Count != null && !this.Count.Equals(input.Count))) return false;
            if (this.AvailableCount != input.AvailableCount || (this.AvailableCount != null && !this.AvailableCount.Equals(input.AvailableCount))) return false;
            if (this.Resourceflavor != input.Resourceflavor || (this.Resourceflavor != null && !this.Resourceflavor.Equals(input.Resourceflavor))) return false;
            if (this.Labelkey != input.Labelkey || (this.Labelkey != null && !this.Labelkey.Equals(input.Labelkey))) return false;
            if (this.Labelvalue != input.Labelvalue || (this.Labelvalue != null && !this.Labelvalue.Equals(input.Labelvalue))) return false;
            if (this.Subs != input.Subs || (this.Subs != null && input.Subs != null && !this.Subs.SequenceEqual(input.Subs))) return false;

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
                if (this.Type != null) hashCode = hashCode * 59 + this.Type.GetHashCode();
                if (this.Count != null) hashCode = hashCode * 59 + this.Count.GetHashCode();
                if (this.AvailableCount != null) hashCode = hashCode * 59 + this.AvailableCount.GetHashCode();
                if (this.Resourceflavor != null) hashCode = hashCode * 59 + this.Resourceflavor.GetHashCode();
                if (this.Labelkey != null) hashCode = hashCode * 59 + this.Labelkey.GetHashCode();
                if (this.Labelvalue != null) hashCode = hashCode * 59 + this.Labelvalue.GetHashCode();
                if (this.Subs != null) hashCode = hashCode * 59 + this.Subs.GetHashCode();
                return hashCode;
            }
        }
    }
}
