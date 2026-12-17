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
    /// Request Object
    /// </summary>
    public class ShowResourceFlavorRequest 
    {

        /// <summary>
        /// **参数解释**：资源规格名称。 **约束限制**：不涉及。 **取值范围**：不涉及。 **默认取值**：不涉及。
        /// </summary>
        [SDKProperty("resourceflavor_name", IsPath = true)]
        [JsonProperty("resourceflavor_name", NullValueHandling = NullValueHandling.Ignore)]
        public string ResourceflavorName { get; set; }

        /// <summary>
        /// **参数解释**：使用该资源规格的资源池。 **约束限制**：可选。与nodePool参数配合使用，适用于A3资源规格。 **取值范围**：资源池id。 **默认取值**：不涉及。
        /// </summary>
        [SDKProperty("pool", IsQuery = true)]
        [JsonProperty("pool", NullValueHandling = NullValueHandling.Ignore)]
        public string Pool { get; set; }

        /// <summary>
        /// **参数解释**：使用该资源规格的节点池。 **约束限制**：可选。与pool参数配合使用，适用于A3资源规格。 **取值范围**：节点池名称。 **默认取值**：不涉及。
        /// </summary>
        [SDKProperty("nodePool", IsQuery = true)]
        [JsonProperty("nodePool", NullValueHandling = NullValueHandling.Ignore)]
        public string NodePool { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ShowResourceFlavorRequest {\n");
            sb.Append("  resourceflavorName: ").Append(ResourceflavorName).Append("\n");
            sb.Append("  pool: ").Append(Pool).Append("\n");
            sb.Append("  nodePool: ").Append(NodePool).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ShowResourceFlavorRequest);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ShowResourceFlavorRequest input)
        {
            if (input == null) return false;
            if (this.ResourceflavorName != input.ResourceflavorName || (this.ResourceflavorName != null && !this.ResourceflavorName.Equals(input.ResourceflavorName))) return false;
            if (this.Pool != input.Pool || (this.Pool != null && !this.Pool.Equals(input.Pool))) return false;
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
                if (this.ResourceflavorName != null) hashCode = hashCode * 59 + this.ResourceflavorName.GetHashCode();
                if (this.Pool != null) hashCode = hashCode * 59 + this.Pool.GetHashCode();
                if (this.NodePool != null) hashCode = hashCode * 59 + this.NodePool.GetHashCode();
                return hashCode;
            }
        }
    }
}
