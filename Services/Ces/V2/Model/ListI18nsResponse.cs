using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.Ces.V2.Model
{
    /// <summary>
    /// Response Object
    /// </summary>
    public class ListI18nsResponse : SdkResponse
    {

        /// <summary>
        /// **参数解释**: 国际化词条列表。 **取值范围**: 不涉及 
        /// </summary>
        [JsonProperty("i18ns", NullValueHandling = NullValueHandling.Ignore)]
        public Dictionary<string, Object> I18ns { get; set; }

        /// <summary>
        /// **参数解释**: 国际化词条总数。 **取值范围**: 不涉及 
        /// </summary>
        [JsonProperty("count", NullValueHandling = NullValueHandling.Ignore)]
        public int? Count { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ListI18nsResponse {\n");
            sb.Append("  i18ns: ").Append(I18ns).Append("\n");
            sb.Append("  count: ").Append(Count).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ListI18nsResponse);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ListI18nsResponse input)
        {
            if (input == null) return false;
            if (this.I18ns != input.I18ns || (this.I18ns != null && input.I18ns != null && !this.I18ns.SequenceEqual(input.I18ns))) return false;
            if (this.Count != input.Count || (this.Count != null && !this.Count.Equals(input.Count))) return false;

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
                if (this.I18ns != null) hashCode = hashCode * 59 + this.I18ns.GetHashCode();
                if (this.Count != null) hashCode = hashCode * 59 + this.Count.GetHashCode();
                return hashCode;
            }
        }
    }
}
