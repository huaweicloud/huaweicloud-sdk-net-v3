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
    /// 节点池状态信息。
    /// </summary>
    public class NodePoolStatus 
    {

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("resources", NullValueHandling = NullValueHandling.Ignore)]
        public NodePoolStatusResources Resources { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("nodeFragmentation", NullValueHandling = NullValueHandling.Ignore)]
        public NodeFragmentation NodeFragmentation { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class NodePoolStatus {\n");
            sb.Append("  resources: ").Append(Resources).Append("\n");
            sb.Append("  nodeFragmentation: ").Append(NodeFragmentation).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as NodePoolStatus);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(NodePoolStatus input)
        {
            if (input == null) return false;
            if (this.Resources != input.Resources || (this.Resources != null && !this.Resources.Equals(input.Resources))) return false;
            if (this.NodeFragmentation != input.NodeFragmentation || (this.NodeFragmentation != null && !this.NodeFragmentation.Equals(input.NodeFragmentation))) return false;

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
                if (this.Resources != null) hashCode = hashCode * 59 + this.Resources.GetHashCode();
                if (this.NodeFragmentation != null) hashCode = hashCode * 59 + this.NodeFragmentation.GetHashCode();
                return hashCode;
            }
        }
    }
}
