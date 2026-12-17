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
    /// 故障节点维修预授权配置。 **参数解释**：故障节点维修预授权配置。开启后，将在故障节点无业务时按配置的 action 自动授权事件，无需人工授权。 **约束限制**：主要用于资源池 PoolResource 及节点池配置。
    /// </summary>
    public class IdleAutoRecovery 
    {

        /// <summary>
        /// **参数解释**：自动授权的维修动作列表。节点故障产生计划事件时，若计划事件类型在列表中则自动授权。 **取值范围**：可选值如下：   - node_reboot：节点重启   - system_maintenance：系统维修   - localdisk_recovery：本地盘恢复
        /// </summary>
        [JsonProperty("actions", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> Actions { get; set; }

        /// <summary>
        /// **参数解释**：自动授权触发模式。 **取值范围**：可选值如下：  - idle：空闲时自动授权，节点无业务负载时才触发
        /// </summary>
        [JsonProperty("mode", NullValueHandling = NullValueHandling.Ignore)]
        public string Mode { get; set; }

        /// <summary>
        /// **参数解释**：用户自定义 Pod 名称黑名单列表。名称包含此处字符串的 Pod 不纳入无业务判定范围。 **取值范围**：Pod 名称仅支持小写字母、数字、中划线和点号，以字母或数字开头和结尾，最长 253 个字符 **约束限制**：用户自定义黑名单字段最多可配置 maxBlackListItems 项，默认10项。
        /// </summary>
        [JsonProperty("podBlackList", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> PodBlackList { get; set; }

        /// <summary>
        /// **参数解释**：用户自定义命名空间黑名单列表。黑名单内命名空间的 Pod 不参与空闲判定。 **取值范围**：命名空间仅支持小写字母、数字和中划线，以字母或数字开头和结尾，最长 63 个字符 **约束限制**：用户自定义黑名单字段最多可配置 maxBlackListItems 项。默认10项。
        /// </summary>
        [JsonProperty("namespaceBlackList", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> NamespaceBlackList { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class IdleAutoRecovery {\n");
            sb.Append("  actions: ").Append(Actions).Append("\n");
            sb.Append("  mode: ").Append(Mode).Append("\n");
            sb.Append("  podBlackList: ").Append(PodBlackList).Append("\n");
            sb.Append("  namespaceBlackList: ").Append(NamespaceBlackList).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as IdleAutoRecovery);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(IdleAutoRecovery input)
        {
            if (input == null) return false;
            if (this.Actions != input.Actions || (this.Actions != null && input.Actions != null && !this.Actions.SequenceEqual(input.Actions))) return false;
            if (this.Mode != input.Mode || (this.Mode != null && !this.Mode.Equals(input.Mode))) return false;
            if (this.PodBlackList != input.PodBlackList || (this.PodBlackList != null && input.PodBlackList != null && !this.PodBlackList.SequenceEqual(input.PodBlackList))) return false;
            if (this.NamespaceBlackList != input.NamespaceBlackList || (this.NamespaceBlackList != null && input.NamespaceBlackList != null && !this.NamespaceBlackList.SequenceEqual(input.NamespaceBlackList))) return false;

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
                if (this.Actions != null) hashCode = hashCode * 59 + this.Actions.GetHashCode();
                if (this.Mode != null) hashCode = hashCode * 59 + this.Mode.GetHashCode();
                if (this.PodBlackList != null) hashCode = hashCode * 59 + this.PodBlackList.GetHashCode();
                if (this.NamespaceBlackList != null) hashCode = hashCode * 59 + this.NamespaceBlackList.GetHashCode();
                return hashCode;
            }
        }
    }
}
