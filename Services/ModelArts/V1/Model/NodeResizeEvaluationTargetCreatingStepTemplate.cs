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
    /// **参数解释**：超节点可选的目标规格步长信息。 **约束限制**：不涉及。 **取值范围**：不涉及。 **默认取值**：不涉及。
    /// </summary>
    public class NodeResizeEvaluationTargetCreatingStepTemplate 
    {

        /// <summary>
        /// **参数解释**：超节点的规格。 **取值范围**：不涉及。
        /// </summary>
        [JsonProperty("flavor", NullValueHandling = NullValueHandling.Ignore)]
        public string Flavor { get; set; }

        /// <summary>
        /// **参数解释**：超节点的步长信息。
        /// </summary>
        [JsonProperty("creatingSteps", NullValueHandling = NullValueHandling.Ignore)]
        public List<SuperCreatingStep> CreatingSteps { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class NodeResizeEvaluationTargetCreatingStepTemplate {\n");
            sb.Append("  flavor: ").Append(Flavor).Append("\n");
            sb.Append("  creatingSteps: ").Append(CreatingSteps).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as NodeResizeEvaluationTargetCreatingStepTemplate);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(NodeResizeEvaluationTargetCreatingStepTemplate input)
        {
            if (input == null) return false;
            if (this.Flavor != input.Flavor || (this.Flavor != null && !this.Flavor.Equals(input.Flavor))) return false;
            if (this.CreatingSteps != input.CreatingSteps || (this.CreatingSteps != null && input.CreatingSteps != null && !this.CreatingSteps.SequenceEqual(input.CreatingSteps))) return false;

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
                if (this.Flavor != null) hashCode = hashCode * 59 + this.Flavor.GetHashCode();
                if (this.CreatingSteps != null) hashCode = hashCode * 59 + this.CreatingSteps.GetHashCode();
                return hashCode;
            }
        }
    }
}
