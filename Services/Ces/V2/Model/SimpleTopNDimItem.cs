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
    /// 
    /// </summary>
    public class SimpleTopNDimItem 
    {

        /// <summary>
        /// **参数解释**： 指标的维度名和维度值。 格式：维度名:维度值。 
        /// </summary>
        [JsonProperty("dim", NullValueHandling = NullValueHandling.Ignore)]
        public Dictionary<string, string> Dim { get; set; }

        /// <summary>
        /// **参数解释**： 查询的指标值 **取值范围**： 0到9999999999999.0 
        /// </summary>
        [JsonProperty("value", NullValueHandling = NullValueHandling.Ignore)]
        public decimal? Value { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class SimpleTopNDimItem {\n");
            sb.Append("  dim: ").Append(Dim).Append("\n");
            sb.Append("  value: ").Append(Value).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as SimpleTopNDimItem);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(SimpleTopNDimItem input)
        {
            if (input == null) return false;
            if (this.Dim != input.Dim || (this.Dim != null && input.Dim != null && !this.Dim.SequenceEqual(input.Dim))) return false;
            if (this.Value != input.Value || (this.Value != null && !this.Value.Equals(input.Value))) return false;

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
                if (this.Dim != null) hashCode = hashCode * 59 + this.Dim.GetHashCode();
                if (this.Value != null) hashCode = hashCode * 59 + this.Value.GetHashCode();
                return hashCode;
            }
        }
    }
}
