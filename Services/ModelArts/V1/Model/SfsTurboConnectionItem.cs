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
    /// 通过挂载网卡方式打通网络参数模型。
    /// </summary>
    public class SfsTurboConnectionItem 
    {

        /// <summary>
        /// **参数解释**：sfsTurbo实例的名称。 **取值范围**：不涉及。
        /// </summary>
        [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        /// <summary>
        /// **参数解释**：sfsTurbo实例的ID。 **取值范围**：不涉及。
        /// </summary>
        [JsonProperty("sfsId", NullValueHandling = NullValueHandling.Ignore)]
        public string SfsId { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class SfsTurboConnectionItem {\n");
            sb.Append("  name: ").Append(Name).Append("\n");
            sb.Append("  sfsId: ").Append(SfsId).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as SfsTurboConnectionItem);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(SfsTurboConnectionItem input)
        {
            if (input == null) return false;
            if (this.Name != input.Name || (this.Name != null && !this.Name.Equals(input.Name))) return false;
            if (this.SfsId != input.SfsId || (this.SfsId != null && !this.SfsId.Equals(input.SfsId))) return false;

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
                if (this.Name != null) hashCode = hashCode * 59 + this.Name.GetHashCode();
                if (this.SfsId != null) hashCode = hashCode * 59 + this.SfsId.GetHashCode();
                return hashCode;
            }
        }
    }
}
