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
    /// 资源池/节点池内的NPU/GPU节点碎片统计。
    /// </summary>
    public class NodeFragmentation 
    {

        /// <summary>
        /// 参与统计的节点总数（含NPU/GPU卡的节点）。
        /// </summary>
        [JsonProperty("totalNodes", NullValueHandling = NullValueHandling.Ignore)]
        public int? TotalNodes { get; set; }

        /// <summary>
        /// 部分NPU/GPU被占用节点数。
        /// </summary>
        [JsonProperty("partiallyAllocatedNodes", NullValueHandling = NullValueHandling.Ignore)]
        public int? PartiallyAllocatedNodes { get; set; }

        /// <summary>
        /// 完整资源节点数（全部卡未用）。
        /// </summary>
        [JsonProperty("idleNodes", NullValueHandling = NullValueHandling.Ignore)]
        public int? IdleNodes { get; set; }

        /// <summary>
        /// 卡被全部使用的节点。
        /// </summary>
        [JsonProperty("fullyAllocatedNodes", NullValueHandling = NullValueHandling.Ignore)]
        public int? FullyAllocatedNodes { get; set; }

        /// <summary>
        /// 总NPU/GPU卡数。
        /// </summary>
        [JsonProperty("totalCards", NullValueHandling = NullValueHandling.Ignore)]
        public string TotalCards { get; set; }

        /// <summary>
        /// 已用NPU/GPU卡数。
        /// </summary>
        [JsonProperty("usedCards", NullValueHandling = NullValueHandling.Ignore)]
        public string UsedCards { get; set; }

        /// <summary>
        /// 碎片NPU/GPU卡数，节点上使用部分NPU/GPU卡，剩余未使用的卡计入碎片卡数，节点未被使用NPU/GPU的情况不计入碎片卡数。
        /// </summary>
        [JsonProperty("fragmentCards", NullValueHandling = NullValueHandling.Ignore)]
        public string FragmentCards { get; set; }

        /// <summary>
        /// 完全空闲节点上的全部物理卡。
        /// </summary>
        [JsonProperty("idleNodeCards", NullValueHandling = NullValueHandling.Ignore)]
        public string IdleNodeCards { get; set; }

        /// <summary>
        /// 节点池名称。
        /// </summary>
        [JsonProperty("nodePool", NullValueHandling = NullValueHandling.Ignore)]
        public string NodePool { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class NodeFragmentation {\n");
            sb.Append("  totalNodes: ").Append(TotalNodes).Append("\n");
            sb.Append("  partiallyAllocatedNodes: ").Append(PartiallyAllocatedNodes).Append("\n");
            sb.Append("  idleNodes: ").Append(IdleNodes).Append("\n");
            sb.Append("  fullyAllocatedNodes: ").Append(FullyAllocatedNodes).Append("\n");
            sb.Append("  totalCards: ").Append(TotalCards).Append("\n");
            sb.Append("  usedCards: ").Append(UsedCards).Append("\n");
            sb.Append("  fragmentCards: ").Append(FragmentCards).Append("\n");
            sb.Append("  idleNodeCards: ").Append(IdleNodeCards).Append("\n");
            sb.Append("  nodePool: ").Append(NodePool).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as NodeFragmentation);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(NodeFragmentation input)
        {
            if (input == null) return false;
            if (this.TotalNodes != input.TotalNodes || (this.TotalNodes != null && !this.TotalNodes.Equals(input.TotalNodes))) return false;
            if (this.PartiallyAllocatedNodes != input.PartiallyAllocatedNodes || (this.PartiallyAllocatedNodes != null && !this.PartiallyAllocatedNodes.Equals(input.PartiallyAllocatedNodes))) return false;
            if (this.IdleNodes != input.IdleNodes || (this.IdleNodes != null && !this.IdleNodes.Equals(input.IdleNodes))) return false;
            if (this.FullyAllocatedNodes != input.FullyAllocatedNodes || (this.FullyAllocatedNodes != null && !this.FullyAllocatedNodes.Equals(input.FullyAllocatedNodes))) return false;
            if (this.TotalCards != input.TotalCards || (this.TotalCards != null && !this.TotalCards.Equals(input.TotalCards))) return false;
            if (this.UsedCards != input.UsedCards || (this.UsedCards != null && !this.UsedCards.Equals(input.UsedCards))) return false;
            if (this.FragmentCards != input.FragmentCards || (this.FragmentCards != null && !this.FragmentCards.Equals(input.FragmentCards))) return false;
            if (this.IdleNodeCards != input.IdleNodeCards || (this.IdleNodeCards != null && !this.IdleNodeCards.Equals(input.IdleNodeCards))) return false;
            if (this.NodePool != input.NodePool || (this.NodePool != null && !this.NodePool.Equals(input.NodePool))) return false;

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
                if (this.TotalNodes != null) hashCode = hashCode * 59 + this.TotalNodes.GetHashCode();
                if (this.PartiallyAllocatedNodes != null) hashCode = hashCode * 59 + this.PartiallyAllocatedNodes.GetHashCode();
                if (this.IdleNodes != null) hashCode = hashCode * 59 + this.IdleNodes.GetHashCode();
                if (this.FullyAllocatedNodes != null) hashCode = hashCode * 59 + this.FullyAllocatedNodes.GetHashCode();
                if (this.TotalCards != null) hashCode = hashCode * 59 + this.TotalCards.GetHashCode();
                if (this.UsedCards != null) hashCode = hashCode * 59 + this.UsedCards.GetHashCode();
                if (this.FragmentCards != null) hashCode = hashCode * 59 + this.FragmentCards.GetHashCode();
                if (this.IdleNodeCards != null) hashCode = hashCode * 59 + this.IdleNodeCards.GetHashCode();
                if (this.NodePool != null) hashCode = hashCode * 59 + this.NodePool.GetHashCode();
                return hashCode;
            }
        }
    }
}
