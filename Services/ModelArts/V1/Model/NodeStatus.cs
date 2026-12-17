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
    /// 节点状态数据模型。
    /// </summary>
    public class NodeStatus 
    {

        /// <summary>
        /// **参数解释**：节点当前状态。 **取值范围**：可选值如下： - Available：节点可用。 - Creating：节点创建中。 - Deleting：节点删除中。 - Abnormal：节点异常。 - Checking: 节点自检中。
        /// </summary>
        [JsonProperty("phase", NullValueHandling = NullValueHandling.Ignore)]
        public string Phase { get; set; }

        /// <summary>
        /// **参数解释**：节点所在的az。 **取值范围**：不涉及。
        /// </summary>
        [JsonProperty("az", NullValueHandling = NullValueHandling.Ignore)]
        public string Az { get; set; }

        /// <summary>
        /// **参数解释**：节点的IP地址。 **取值范围**：不涉及。
        /// </summary>
        [JsonProperty("privateIp", NullValueHandling = NullValueHandling.Ignore)]
        public string PrivateIp { get; set; }

        /// <summary>
        /// **参数解释**：节点的IPV6地址。 **取值范围**：不涉及。
        /// </summary>
        [JsonProperty("privateIpV6", NullValueHandling = NullValueHandling.Ignore)]
        public string PrivateIpV6 { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("resources", NullValueHandling = NullValueHandling.Ignore)]
        public NodeResource Resources { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("availableResources", NullValueHandling = NullValueHandling.Ignore)]
        public NodeResource AvailableResources { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("remainingResources", NullValueHandling = NullValueHandling.Ignore)]
        public NodeResource RemainingResources { get; set; }

        /// <summary>
        /// 节点异常原因。
        /// </summary>
        [JsonProperty("abnormalReason", NullValueHandling = NullValueHandling.Ignore)]
        public string AbnormalReason { get; set; }

        /// <summary>
        /// 节点上运行中的工作负载数量。
        /// </summary>
        [JsonProperty("workloadCount", NullValueHandling = NullValueHandling.Ignore)]
        public int? WorkloadCount { get; set; }

        /// <summary>
        /// 同一批次超节点内节点上运行中的工作负载数量总和。
        /// </summary>
        [JsonProperty("workloadCountByBatch", NullValueHandling = NullValueHandling.Ignore)]
        public int? WorkloadCountByBatch { get; set; }

        /// <summary>
        /// 同一批次超节点内同一Slice内节点上运行中的工作负载数量总和。
        /// </summary>
        [JsonProperty("workloadCountBySpod", NullValueHandling = NullValueHandling.Ignore)]
        public int? WorkloadCountBySpod { get; set; }

        /// <summary>
        /// 碎片NPU/GPU卡数，节点上使用部分NPU/GPU卡，剩余未使用的卡计入碎片卡数，节点未被使用NPU/GPU的情况不计入碎片卡数。
        /// </summary>
        [JsonProperty("fragmentCards", NullValueHandling = NullValueHandling.Ignore)]
        public string FragmentCards { get; set; }

        /// <summary>
        /// 同一批次超节点内节点碎片总和。
        /// </summary>
        [JsonProperty("fragmentCardsByBatch", NullValueHandling = NullValueHandling.Ignore)]
        public string FragmentCardsByBatch { get; set; }

        /// <summary>
        /// 同一批次超节点内同一Slice内节点碎片总和。
        /// </summary>
        [JsonProperty("fragmentCardsBySpod", NullValueHandling = NullValueHandling.Ignore)]
        public string FragmentCardsBySpod { get; set; }

        /// <summary>
        /// **参数解释**：节点上的插件状态信息。
        /// </summary>
        [JsonProperty("plugins", NullValueHandling = NullValueHandling.Ignore)]
        public List<NodePluginCondition> Plugins { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("driver", NullValueHandling = NullValueHandling.Ignore)]
        public NodeDriverStatus Driver { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("os", NullValueHandling = NullValueHandling.Ignore)]
        public Osvo Os { get; set; }

        /// <summary>
        /// **参数解释**：节点上存在的污点。
        /// </summary>
        [JsonProperty("taints", NullValueHandling = NullValueHandling.Ignore)]
        public List<Taint> Taints { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("rootVolume", NullValueHandling = NullValueHandling.Ignore)]
        public VolumeVO RootVolume { get; set; }

        /// <summary>
        /// **参数解释**：节点上挂载的数据盘。
        /// </summary>
        [JsonProperty("dataVolumes", NullValueHandling = NullValueHandling.Ignore)]
        public List<VolumeVO> DataVolumes { get; set; }

        /// <summary>
        /// **参数解释**：节点被调度开关，用于控制是否接受新作业调度。 **取值范围**：可选值如下： - False：默认值，节点可正常调度。 - True：节点不可调度。
        /// </summary>
        [JsonProperty("unschedulable", NullValueHandling = NullValueHandling.Ignore)]
        public bool? Unschedulable { get; set; }

        /// <summary>
        /// **参数解释**：节点故障信息
        /// </summary>
        [JsonProperty("faults", NullValueHandling = NullValueHandling.Ignore)]
        public List<NodeFault> Faults { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class NodeStatus {\n");
            sb.Append("  phase: ").Append(Phase).Append("\n");
            sb.Append("  az: ").Append(Az).Append("\n");
            sb.Append("  privateIp: ").Append(PrivateIp).Append("\n");
            sb.Append("  privateIpV6: ").Append(PrivateIpV6).Append("\n");
            sb.Append("  resources: ").Append(Resources).Append("\n");
            sb.Append("  availableResources: ").Append(AvailableResources).Append("\n");
            sb.Append("  remainingResources: ").Append(RemainingResources).Append("\n");
            sb.Append("  abnormalReason: ").Append(AbnormalReason).Append("\n");
            sb.Append("  workloadCount: ").Append(WorkloadCount).Append("\n");
            sb.Append("  workloadCountByBatch: ").Append(WorkloadCountByBatch).Append("\n");
            sb.Append("  workloadCountBySpod: ").Append(WorkloadCountBySpod).Append("\n");
            sb.Append("  fragmentCards: ").Append(FragmentCards).Append("\n");
            sb.Append("  fragmentCardsByBatch: ").Append(FragmentCardsByBatch).Append("\n");
            sb.Append("  fragmentCardsBySpod: ").Append(FragmentCardsBySpod).Append("\n");
            sb.Append("  plugins: ").Append(Plugins).Append("\n");
            sb.Append("  driver: ").Append(Driver).Append("\n");
            sb.Append("  os: ").Append(Os).Append("\n");
            sb.Append("  taints: ").Append(Taints).Append("\n");
            sb.Append("  rootVolume: ").Append(RootVolume).Append("\n");
            sb.Append("  dataVolumes: ").Append(DataVolumes).Append("\n");
            sb.Append("  unschedulable: ").Append(Unschedulable).Append("\n");
            sb.Append("  faults: ").Append(Faults).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as NodeStatus);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(NodeStatus input)
        {
            if (input == null) return false;
            if (this.Phase != input.Phase || (this.Phase != null && !this.Phase.Equals(input.Phase))) return false;
            if (this.Az != input.Az || (this.Az != null && !this.Az.Equals(input.Az))) return false;
            if (this.PrivateIp != input.PrivateIp || (this.PrivateIp != null && !this.PrivateIp.Equals(input.PrivateIp))) return false;
            if (this.PrivateIpV6 != input.PrivateIpV6 || (this.PrivateIpV6 != null && !this.PrivateIpV6.Equals(input.PrivateIpV6))) return false;
            if (this.Resources != input.Resources || (this.Resources != null && !this.Resources.Equals(input.Resources))) return false;
            if (this.AvailableResources != input.AvailableResources || (this.AvailableResources != null && !this.AvailableResources.Equals(input.AvailableResources))) return false;
            if (this.RemainingResources != input.RemainingResources || (this.RemainingResources != null && !this.RemainingResources.Equals(input.RemainingResources))) return false;
            if (this.AbnormalReason != input.AbnormalReason || (this.AbnormalReason != null && !this.AbnormalReason.Equals(input.AbnormalReason))) return false;
            if (this.WorkloadCount != input.WorkloadCount || (this.WorkloadCount != null && !this.WorkloadCount.Equals(input.WorkloadCount))) return false;
            if (this.WorkloadCountByBatch != input.WorkloadCountByBatch || (this.WorkloadCountByBatch != null && !this.WorkloadCountByBatch.Equals(input.WorkloadCountByBatch))) return false;
            if (this.WorkloadCountBySpod != input.WorkloadCountBySpod || (this.WorkloadCountBySpod != null && !this.WorkloadCountBySpod.Equals(input.WorkloadCountBySpod))) return false;
            if (this.FragmentCards != input.FragmentCards || (this.FragmentCards != null && !this.FragmentCards.Equals(input.FragmentCards))) return false;
            if (this.FragmentCardsByBatch != input.FragmentCardsByBatch || (this.FragmentCardsByBatch != null && !this.FragmentCardsByBatch.Equals(input.FragmentCardsByBatch))) return false;
            if (this.FragmentCardsBySpod != input.FragmentCardsBySpod || (this.FragmentCardsBySpod != null && !this.FragmentCardsBySpod.Equals(input.FragmentCardsBySpod))) return false;
            if (this.Plugins != input.Plugins || (this.Plugins != null && input.Plugins != null && !this.Plugins.SequenceEqual(input.Plugins))) return false;
            if (this.Driver != input.Driver || (this.Driver != null && !this.Driver.Equals(input.Driver))) return false;
            if (this.Os != input.Os || (this.Os != null && !this.Os.Equals(input.Os))) return false;
            if (this.Taints != input.Taints || (this.Taints != null && input.Taints != null && !this.Taints.SequenceEqual(input.Taints))) return false;
            if (this.RootVolume != input.RootVolume || (this.RootVolume != null && !this.RootVolume.Equals(input.RootVolume))) return false;
            if (this.DataVolumes != input.DataVolumes || (this.DataVolumes != null && input.DataVolumes != null && !this.DataVolumes.SequenceEqual(input.DataVolumes))) return false;
            if (this.Unschedulable != input.Unschedulable || (this.Unschedulable != null && !this.Unschedulable.Equals(input.Unschedulable))) return false;
            if (this.Faults != input.Faults || (this.Faults != null && input.Faults != null && !this.Faults.SequenceEqual(input.Faults))) return false;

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
                if (this.Phase != null) hashCode = hashCode * 59 + this.Phase.GetHashCode();
                if (this.Az != null) hashCode = hashCode * 59 + this.Az.GetHashCode();
                if (this.PrivateIp != null) hashCode = hashCode * 59 + this.PrivateIp.GetHashCode();
                if (this.PrivateIpV6 != null) hashCode = hashCode * 59 + this.PrivateIpV6.GetHashCode();
                if (this.Resources != null) hashCode = hashCode * 59 + this.Resources.GetHashCode();
                if (this.AvailableResources != null) hashCode = hashCode * 59 + this.AvailableResources.GetHashCode();
                if (this.RemainingResources != null) hashCode = hashCode * 59 + this.RemainingResources.GetHashCode();
                if (this.AbnormalReason != null) hashCode = hashCode * 59 + this.AbnormalReason.GetHashCode();
                if (this.WorkloadCount != null) hashCode = hashCode * 59 + this.WorkloadCount.GetHashCode();
                if (this.WorkloadCountByBatch != null) hashCode = hashCode * 59 + this.WorkloadCountByBatch.GetHashCode();
                if (this.WorkloadCountBySpod != null) hashCode = hashCode * 59 + this.WorkloadCountBySpod.GetHashCode();
                if (this.FragmentCards != null) hashCode = hashCode * 59 + this.FragmentCards.GetHashCode();
                if (this.FragmentCardsByBatch != null) hashCode = hashCode * 59 + this.FragmentCardsByBatch.GetHashCode();
                if (this.FragmentCardsBySpod != null) hashCode = hashCode * 59 + this.FragmentCardsBySpod.GetHashCode();
                if (this.Plugins != null) hashCode = hashCode * 59 + this.Plugins.GetHashCode();
                if (this.Driver != null) hashCode = hashCode * 59 + this.Driver.GetHashCode();
                if (this.Os != null) hashCode = hashCode * 59 + this.Os.GetHashCode();
                if (this.Taints != null) hashCode = hashCode * 59 + this.Taints.GetHashCode();
                if (this.RootVolume != null) hashCode = hashCode * 59 + this.RootVolume.GetHashCode();
                if (this.DataVolumes != null) hashCode = hashCode * 59 + this.DataVolumes.GetHashCode();
                if (this.Unschedulable != null) hashCode = hashCode * 59 + this.Unschedulable.GetHashCode();
                if (this.Faults != null) hashCode = hashCode * 59 + this.Faults.GetHashCode();
                return hashCode;
            }
        }
    }
}
