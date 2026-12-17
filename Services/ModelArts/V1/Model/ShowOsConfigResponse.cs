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
    /// Response Object
    /// </summary>
    public class ShowOsConfigResponse : SdkResponse
    {

        /// <summary>
        /// **参数解释**：网络配置项。
        /// </summary>
        [JsonProperty("networkCidrs", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> NetworkCidrs { get; set; }

        /// <summary>
        /// **参数解释**：用户可创建网络个数配额。 **取值范围**：不涉及
        /// </summary>
        [JsonProperty("networkQuota", NullValueHandling = NullValueHandling.Ignore)]
        public int? NetworkQuota { get; set; }

        /// <summary>
        /// **参数解释**：可选的网络子网类型列表。
        /// </summary>
        [JsonProperty("networkSubnetTypes", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> NetworkSubnetTypes { get; set; }

        /// <summary>
        /// **参数解释**：用户可创建资源池个数配额。 **取值范围**：不涉及
        /// </summary>
        [JsonProperty("poolQuota", NullValueHandling = NullValueHandling.Ignore)]
        public int? PoolQuota { get; set; }

        /// <summary>
        /// **参数解释**：当前环境/局点是否支持创建高可用资源池。 **取值范围**： - true：支持 - false：不支持
        /// </summary>
        [JsonProperty("poolHighAvailable", NullValueHandling = NullValueHandling.Ignore)]
        public bool? PoolHighAvailable { get; set; }

        /// <summary>
        /// **参数解释**：资源池支持包含的最多的资源规格数量。 **取值范围**：不涉及。
        /// </summary>
        [JsonProperty("maxPoolFlavors", NullValueHandling = NullValueHandling.Ignore)]
        public int? MaxPoolFlavors { get; set; }

        /// <summary>
        /// **参数解释**：k8s集群管理节点规格列表。 **取值范围**：不涉及。
        /// </summary>
        [JsonProperty("clusterFlavorSpecs", NullValueHandling = NullValueHandling.Ignore)]
        public string ClusterFlavorSpecs { get; set; }

        /// <summary>
        /// **参数解释**：当前环境导入的license支持创建的作业类型。 **取值范围**：可选值如下：   - single：标识只支持创建单训练、单推理的资源池   - multi：表示支持创建训推共池。
        /// </summary>
        [JsonProperty("licenseScopeType", NullValueHandling = NullValueHandling.Ignore)]
        public string LicenseScopeType { get; set; }

        /// <summary>
        /// **参数解释**：支持选择的节点镜像版本列表。
        /// </summary>
        [JsonProperty("nodeOSVersionSupport", NullValueHandling = NullValueHandling.Ignore)]
        public List<OsVersion> NodeOSVersionSupport { get; set; }

        /// <summary>
        /// **参数解释**：支持的磁盘类型。
        /// </summary>
        [JsonProperty("volumeTypes", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> VolumeTypes { get; set; }

        /// <summary>
        /// **参数解释**：资源池作业类型相关配置信息。
        /// </summary>
        [JsonProperty("poolScopePlugins", NullValueHandling = NullValueHandling.Ignore)]
        public List<PoolScopePlugin> PoolScopePlugins { get; set; }

        /// <summary>
        /// 参数解释：创建lite cluster支持选择的cce集群版本列表。 取值范围：不涉及。
        /// </summary>
        [JsonProperty("liteClusterSupportCceVersions", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> LiteClusterSupportCceVersions { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("autoRecoveryDefaults", NullValueHandling = NullValueHandling.Ignore)]
        public IdleAutoRecoveryDefaults AutoRecoveryDefaults { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ShowOsConfigResponse {\n");
            sb.Append("  networkCidrs: ").Append(NetworkCidrs).Append("\n");
            sb.Append("  networkQuota: ").Append(NetworkQuota).Append("\n");
            sb.Append("  networkSubnetTypes: ").Append(NetworkSubnetTypes).Append("\n");
            sb.Append("  poolQuota: ").Append(PoolQuota).Append("\n");
            sb.Append("  poolHighAvailable: ").Append(PoolHighAvailable).Append("\n");
            sb.Append("  maxPoolFlavors: ").Append(MaxPoolFlavors).Append("\n");
            sb.Append("  clusterFlavorSpecs: ").Append(ClusterFlavorSpecs).Append("\n");
            sb.Append("  licenseScopeType: ").Append(LicenseScopeType).Append("\n");
            sb.Append("  nodeOSVersionSupport: ").Append(NodeOSVersionSupport).Append("\n");
            sb.Append("  volumeTypes: ").Append(VolumeTypes).Append("\n");
            sb.Append("  poolScopePlugins: ").Append(PoolScopePlugins).Append("\n");
            sb.Append("  liteClusterSupportCceVersions: ").Append(LiteClusterSupportCceVersions).Append("\n");
            sb.Append("  autoRecoveryDefaults: ").Append(AutoRecoveryDefaults).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ShowOsConfigResponse);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ShowOsConfigResponse input)
        {
            if (input == null) return false;
            if (this.NetworkCidrs != input.NetworkCidrs || (this.NetworkCidrs != null && input.NetworkCidrs != null && !this.NetworkCidrs.SequenceEqual(input.NetworkCidrs))) return false;
            if (this.NetworkQuota != input.NetworkQuota || (this.NetworkQuota != null && !this.NetworkQuota.Equals(input.NetworkQuota))) return false;
            if (this.NetworkSubnetTypes != input.NetworkSubnetTypes || (this.NetworkSubnetTypes != null && input.NetworkSubnetTypes != null && !this.NetworkSubnetTypes.SequenceEqual(input.NetworkSubnetTypes))) return false;
            if (this.PoolQuota != input.PoolQuota || (this.PoolQuota != null && !this.PoolQuota.Equals(input.PoolQuota))) return false;
            if (this.PoolHighAvailable != input.PoolHighAvailable || (this.PoolHighAvailable != null && !this.PoolHighAvailable.Equals(input.PoolHighAvailable))) return false;
            if (this.MaxPoolFlavors != input.MaxPoolFlavors || (this.MaxPoolFlavors != null && !this.MaxPoolFlavors.Equals(input.MaxPoolFlavors))) return false;
            if (this.ClusterFlavorSpecs != input.ClusterFlavorSpecs || (this.ClusterFlavorSpecs != null && !this.ClusterFlavorSpecs.Equals(input.ClusterFlavorSpecs))) return false;
            if (this.LicenseScopeType != input.LicenseScopeType || (this.LicenseScopeType != null && !this.LicenseScopeType.Equals(input.LicenseScopeType))) return false;
            if (this.NodeOSVersionSupport != input.NodeOSVersionSupport || (this.NodeOSVersionSupport != null && input.NodeOSVersionSupport != null && !this.NodeOSVersionSupport.SequenceEqual(input.NodeOSVersionSupport))) return false;
            if (this.VolumeTypes != input.VolumeTypes || (this.VolumeTypes != null && input.VolumeTypes != null && !this.VolumeTypes.SequenceEqual(input.VolumeTypes))) return false;
            if (this.PoolScopePlugins != input.PoolScopePlugins || (this.PoolScopePlugins != null && input.PoolScopePlugins != null && !this.PoolScopePlugins.SequenceEqual(input.PoolScopePlugins))) return false;
            if (this.LiteClusterSupportCceVersions != input.LiteClusterSupportCceVersions || (this.LiteClusterSupportCceVersions != null && input.LiteClusterSupportCceVersions != null && !this.LiteClusterSupportCceVersions.SequenceEqual(input.LiteClusterSupportCceVersions))) return false;
            if (this.AutoRecoveryDefaults != input.AutoRecoveryDefaults || (this.AutoRecoveryDefaults != null && !this.AutoRecoveryDefaults.Equals(input.AutoRecoveryDefaults))) return false;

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
                if (this.NetworkCidrs != null) hashCode = hashCode * 59 + this.NetworkCidrs.GetHashCode();
                if (this.NetworkQuota != null) hashCode = hashCode * 59 + this.NetworkQuota.GetHashCode();
                if (this.NetworkSubnetTypes != null) hashCode = hashCode * 59 + this.NetworkSubnetTypes.GetHashCode();
                if (this.PoolQuota != null) hashCode = hashCode * 59 + this.PoolQuota.GetHashCode();
                if (this.PoolHighAvailable != null) hashCode = hashCode * 59 + this.PoolHighAvailable.GetHashCode();
                if (this.MaxPoolFlavors != null) hashCode = hashCode * 59 + this.MaxPoolFlavors.GetHashCode();
                if (this.ClusterFlavorSpecs != null) hashCode = hashCode * 59 + this.ClusterFlavorSpecs.GetHashCode();
                if (this.LicenseScopeType != null) hashCode = hashCode * 59 + this.LicenseScopeType.GetHashCode();
                if (this.NodeOSVersionSupport != null) hashCode = hashCode * 59 + this.NodeOSVersionSupport.GetHashCode();
                if (this.VolumeTypes != null) hashCode = hashCode * 59 + this.VolumeTypes.GetHashCode();
                if (this.PoolScopePlugins != null) hashCode = hashCode * 59 + this.PoolScopePlugins.GetHashCode();
                if (this.LiteClusterSupportCceVersions != null) hashCode = hashCode * 59 + this.LiteClusterSupportCceVersions.GetHashCode();
                if (this.AutoRecoveryDefaults != null) hashCode = hashCode * 59 + this.AutoRecoveryDefaults.GetHashCode();
                return hashCode;
            }
        }
    }
}
