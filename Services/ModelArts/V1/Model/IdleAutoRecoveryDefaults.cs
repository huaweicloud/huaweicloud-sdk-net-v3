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
    /// **参数解释**：故障节点维修预授权。节点空闲判定默认配置参数。
    /// </summary>
    public class IdleAutoRecoveryDefaults 
    {

        /// <summary>
        /// **参数解释**：命名空间黑名单列表，黑名单内命名空间的 Pod 不参与空闲判定。
        /// </summary>
        [JsonProperty("namespaceBlackList", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> NamespaceBlackList { get; set; }

        /// <summary>
        /// **参数解释**：Pod 名称黑名单列表，名称包含此处字段的 Pod 不参与空闲判定。
        /// </summary>
        [JsonProperty("podBlackList", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> PodBlackList { get; set; }

        /// <summary>
        /// **参数解释**：是否排除 DaemonSet Pod（不参与空闲判定）。 **取值范围**：可选值如下：  - true：排除，DaemonSet Pod 作为系统Pod，不参与空闲判定。  - false：不排除，DaemonSet Pod 作为业务Pod，参与空闲判定。
        /// </summary>
        [JsonProperty("excludeDaemonSet", NullValueHandling = NullValueHandling.Ignore)]
        public bool? ExcludeDaemonSet { get; set; }

        /// <summary>
        /// **参数解释**：用户新增配置的黑名单最大条目数。默认为10项。
        /// </summary>
        [JsonProperty("maxBlackListItems", NullValueHandling = NullValueHandling.Ignore)]
        public int? MaxBlackListItems { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class IdleAutoRecoveryDefaults {\n");
            sb.Append("  namespaceBlackList: ").Append(NamespaceBlackList).Append("\n");
            sb.Append("  podBlackList: ").Append(PodBlackList).Append("\n");
            sb.Append("  excludeDaemonSet: ").Append(ExcludeDaemonSet).Append("\n");
            sb.Append("  maxBlackListItems: ").Append(MaxBlackListItems).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as IdleAutoRecoveryDefaults);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(IdleAutoRecoveryDefaults input)
        {
            if (input == null) return false;
            if (this.NamespaceBlackList != input.NamespaceBlackList || (this.NamespaceBlackList != null && input.NamespaceBlackList != null && !this.NamespaceBlackList.SequenceEqual(input.NamespaceBlackList))) return false;
            if (this.PodBlackList != input.PodBlackList || (this.PodBlackList != null && input.PodBlackList != null && !this.PodBlackList.SequenceEqual(input.PodBlackList))) return false;
            if (this.ExcludeDaemonSet != input.ExcludeDaemonSet || (this.ExcludeDaemonSet != null && !this.ExcludeDaemonSet.Equals(input.ExcludeDaemonSet))) return false;
            if (this.MaxBlackListItems != input.MaxBlackListItems || (this.MaxBlackListItems != null && !this.MaxBlackListItems.Equals(input.MaxBlackListItems))) return false;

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
                if (this.NamespaceBlackList != null) hashCode = hashCode * 59 + this.NamespaceBlackList.GetHashCode();
                if (this.PodBlackList != null) hashCode = hashCode * 59 + this.PodBlackList.GetHashCode();
                if (this.ExcludeDaemonSet != null) hashCode = hashCode * 59 + this.ExcludeDaemonSet.GetHashCode();
                if (this.MaxBlackListItems != null) hashCode = hashCode * 59 + this.MaxBlackListItems.GetHashCode();
                return hashCode;
            }
        }
    }
}
