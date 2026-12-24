using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.Ddm.V1.Model
{
    /// <summary>
    /// 
    /// </summary>
    public class ChangeRelatedDnsReq 
    {

        /// <summary>
        /// **参数解释**：  源DN实例ID列表，此参数是DN实例的唯一标识。  **约束限制**：  不涉及。  **取值范围**：  列表内的值只能由英文字母、数字组成，后缀为in01，长度为36个字符。  **默认取值**：  不涉及。
        /// </summary>
        [JsonProperty("source_dn_ids", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> SourceDnIds { get; set; }

        /// <summary>
        /// **参数解释**：  目标DN实例ID列表，此参数是DN实例的唯一标识。  **约束限制**：  不涉及。  **取值范围**：  列表内的值只能由英文字母、数字组成，后缀为in01，长度为36个字符。  **默认取值**：  不涉及。
        /// </summary>
        [JsonProperty("destination_dn_ids", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> DestinationDnIds { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ChangeRelatedDnsReq {\n");
            sb.Append("  sourceDnIds: ").Append(SourceDnIds).Append("\n");
            sb.Append("  destinationDnIds: ").Append(DestinationDnIds).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ChangeRelatedDnsReq);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ChangeRelatedDnsReq input)
        {
            if (input == null) return false;
            if (this.SourceDnIds != input.SourceDnIds || (this.SourceDnIds != null && input.SourceDnIds != null && !this.SourceDnIds.SequenceEqual(input.SourceDnIds))) return false;
            if (this.DestinationDnIds != input.DestinationDnIds || (this.DestinationDnIds != null && input.DestinationDnIds != null && !this.DestinationDnIds.SequenceEqual(input.DestinationDnIds))) return false;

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
                if (this.SourceDnIds != null) hashCode = hashCode * 59 + this.SourceDnIds.GetHashCode();
                if (this.DestinationDnIds != null) hashCode = hashCode * 59 + this.DestinationDnIds.GetHashCode();
                return hashCode;
            }
        }
    }
}
