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
    /// 步长选项对外展示的名称。
    /// </summary>
    public class DisplayInfo 
    {

        /// <summary>
        /// **参数解释**：中文名称。 **取值范围**：不涉及。
        /// </summary>
        [JsonProperty("zh_CN", NullValueHandling = NullValueHandling.Ignore)]
        public string ZhCN { get; set; }

        /// <summary>
        /// **参数解释**：英文名称。 **取值范围**：不涉及。
        /// </summary>
        [JsonProperty("en_US", NullValueHandling = NullValueHandling.Ignore)]
        public string EnUS { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class DisplayInfo {\n");
            sb.Append("  zhCN: ").Append(ZhCN).Append("\n");
            sb.Append("  enUS: ").Append(EnUS).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as DisplayInfo);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(DisplayInfo input)
        {
            if (input == null) return false;
            if (this.ZhCN != input.ZhCN || (this.ZhCN != null && !this.ZhCN.Equals(input.ZhCN))) return false;
            if (this.EnUS != input.EnUS || (this.EnUS != null && !this.EnUS.Equals(input.EnUS))) return false;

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
                if (this.ZhCN != null) hashCode = hashCode * 59 + this.ZhCN.GetHashCode();
                if (this.EnUS != null) hashCode = hashCode * 59 + this.EnUS.GetHashCode();
                return hashCode;
            }
        }
    }
}
