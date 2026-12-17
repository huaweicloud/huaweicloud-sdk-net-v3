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
    /// 
    /// </summary>
    public class NetworkUpdateLabels 
    {

        /// <summary>
        /// **参数解释**：网络所在的工作空间ID。 **约束限制**：不涉及。 **取值范围**：不涉及。 **默认取值**：不涉及。
        /// </summary>
        [JsonProperty("os.modelarts/workspace.id", NullValueHandling = NullValueHandling.Ignore)]
        public string OsModelartsWorkspaceId { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class NetworkUpdateLabels {\n");
            sb.Append("  osModelartsWorkspaceId: ").Append(OsModelartsWorkspaceId).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as NetworkUpdateLabels);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(NetworkUpdateLabels input)
        {
            if (input == null) return false;
            if (this.OsModelartsWorkspaceId != input.OsModelartsWorkspaceId || (this.OsModelartsWorkspaceId != null && !this.OsModelartsWorkspaceId.Equals(input.OsModelartsWorkspaceId))) return false;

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
                if (this.OsModelartsWorkspaceId != null) hashCode = hashCode * 59 + this.OsModelartsWorkspaceId.GetHashCode();
                return hashCode;
            }
        }
    }
}
