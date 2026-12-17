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
    public class ListSimpleTopNDimsResponse : SdkResponse
    {

        /// <summary>
        /// **参数解释**： TopN指标的维度信息。 
        /// </summary>
        [JsonProperty("top", NullValueHandling = NullValueHandling.Ignore)]
        public List<SimpleTopNDimItem> Top { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ListSimpleTopNDimsResponse {\n");
            sb.Append("  top: ").Append(Top).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ListSimpleTopNDimsResponse);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ListSimpleTopNDimsResponse input)
        {
            if (input == null) return false;
            if (this.Top != input.Top || (this.Top != null && input.Top != null && !this.Top.SequenceEqual(input.Top))) return false;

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
                if (this.Top != null) hashCode = hashCode * 59 + this.Top.GetHashCode();
                return hashCode;
            }
        }
    }
}
