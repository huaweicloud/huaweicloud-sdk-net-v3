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
    /// **参数解释**：资源池作业类型的配置信息。
    /// </summary>
    public class PoolScopePlugin 
    {

        /// <summary>
        /// **参数解释**：作业类型。 **取值范围**：可选值如下：   - Train：训练作业   - Infer：推理作业   - [Notebook：Notebook作业](tag:hc)   - [X-Infer：Kubeinfer作业](tag:hc)   - [X-Infer2.0: 推理2.0 X-In作业](tag:hcs)
        /// </summary>
        [JsonProperty("scope", NullValueHandling = NullValueHandling.Ignore)]
        public string Scope { get; set; }

        /// <summary>
        /// **参数解释**：插件列表。
        /// </summary>
        [JsonProperty("plugins", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> Plugins { get; set; }

        /// <summary>
        /// **参数解释**：是否有外部依赖。 **取值范围**：可选值如下：   - false： 启用该作业类型没有外部依赖。   - true：启用该作业类型有外部依赖。
        /// </summary>
        [JsonProperty("externalDependency", NullValueHandling = NullValueHandling.Ignore)]
        public bool? ExternalDependency { get; set; }

        /// <summary>
        /// **参数解释**：是否支持失败重试。 **取值范围**：可选值如下：   - false：不支持。   - true：支持。
        /// </summary>
        [JsonProperty("supportRetry", NullValueHandling = NullValueHandling.Ignore)]
        public bool? SupportRetry { get; set; }

        /// <summary>
        /// **参数解释**：保留网段。
        /// </summary>
        [JsonProperty("reservedNetworkCidr", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> ReservedNetworkCidr { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class PoolScopePlugin {\n");
            sb.Append("  scope: ").Append(Scope).Append("\n");
            sb.Append("  plugins: ").Append(Plugins).Append("\n");
            sb.Append("  externalDependency: ").Append(ExternalDependency).Append("\n");
            sb.Append("  supportRetry: ").Append(SupportRetry).Append("\n");
            sb.Append("  reservedNetworkCidr: ").Append(ReservedNetworkCidr).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as PoolScopePlugin);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(PoolScopePlugin input)
        {
            if (input == null) return false;
            if (this.Scope != input.Scope || (this.Scope != null && !this.Scope.Equals(input.Scope))) return false;
            if (this.Plugins != input.Plugins || (this.Plugins != null && input.Plugins != null && !this.Plugins.SequenceEqual(input.Plugins))) return false;
            if (this.ExternalDependency != input.ExternalDependency || (this.ExternalDependency != null && !this.ExternalDependency.Equals(input.ExternalDependency))) return false;
            if (this.SupportRetry != input.SupportRetry || (this.SupportRetry != null && !this.SupportRetry.Equals(input.SupportRetry))) return false;
            if (this.ReservedNetworkCidr != input.ReservedNetworkCidr || (this.ReservedNetworkCidr != null && input.ReservedNetworkCidr != null && !this.ReservedNetworkCidr.SequenceEqual(input.ReservedNetworkCidr))) return false;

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
                if (this.Scope != null) hashCode = hashCode * 59 + this.Scope.GetHashCode();
                if (this.Plugins != null) hashCode = hashCode * 59 + this.Plugins.GetHashCode();
                if (this.ExternalDependency != null) hashCode = hashCode * 59 + this.ExternalDependency.GetHashCode();
                if (this.SupportRetry != null) hashCode = hashCode * 59 + this.SupportRetry.GetHashCode();
                if (this.ReservedNetworkCidr != null) hashCode = hashCode * 59 + this.ReservedNetworkCidr.GetHashCode();
                return hashCode;
            }
        }
    }
}
