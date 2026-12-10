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
    public class Extend 
    {

        /// <summary>
        /// **参数解释**：指标扩展字段。 **取值范围**：不涉及。
        /// </summary>
        [JsonProperty("field", NullValueHandling = NullValueHandling.Ignore)]
        public string Field { get; set; }

        /// <summary>
        /// **参数解释**：指标扩展字段中文名称。 **取值范围**：不涉及。
        /// </summary>
        [JsonProperty("cn", NullValueHandling = NullValueHandling.Ignore)]
        public string Cn { get; set; }

        /// <summary>
        /// **参数解释**：指标扩展字段中文描述。 **取值范围**：不涉及。
        /// </summary>
        [JsonProperty("des_cn", NullValueHandling = NullValueHandling.Ignore)]
        public string DesCn { get; set; }

        /// <summary>
        /// **参数解释**：指标扩展字段英文名称。 **取值范围**：不涉及。
        /// </summary>
        [JsonProperty("en", NullValueHandling = NullValueHandling.Ignore)]
        public string En { get; set; }

        /// <summary>
        /// **参数解释**：指标扩展字段英文描述。 **取值范围**：不涉及。
        /// </summary>
        [JsonProperty("des_en", NullValueHandling = NullValueHandling.Ignore)]
        public string DesEn { get; set; }

        /// <summary>
        /// **参数解释**：指标扩展字段单位。 **取值范围**：不涉及。
        /// </summary>
        [JsonProperty("unit", NullValueHandling = NullValueHandling.Ignore)]
        public string Unit { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class Extend {\n");
            sb.Append("  field: ").Append(Field).Append("\n");
            sb.Append("  cn: ").Append(Cn).Append("\n");
            sb.Append("  desCn: ").Append(DesCn).Append("\n");
            sb.Append("  en: ").Append(En).Append("\n");
            sb.Append("  desEn: ").Append(DesEn).Append("\n");
            sb.Append("  unit: ").Append(Unit).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as Extend);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(Extend input)
        {
            if (input == null) return false;
            if (this.Field != input.Field || (this.Field != null && !this.Field.Equals(input.Field))) return false;
            if (this.Cn != input.Cn || (this.Cn != null && !this.Cn.Equals(input.Cn))) return false;
            if (this.DesCn != input.DesCn || (this.DesCn != null && !this.DesCn.Equals(input.DesCn))) return false;
            if (this.En != input.En || (this.En != null && !this.En.Equals(input.En))) return false;
            if (this.DesEn != input.DesEn || (this.DesEn != null && !this.DesEn.Equals(input.DesEn))) return false;
            if (this.Unit != input.Unit || (this.Unit != null && !this.Unit.Equals(input.Unit))) return false;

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
                if (this.Field != null) hashCode = hashCode * 59 + this.Field.GetHashCode();
                if (this.Cn != null) hashCode = hashCode * 59 + this.Cn.GetHashCode();
                if (this.DesCn != null) hashCode = hashCode * 59 + this.DesCn.GetHashCode();
                if (this.En != null) hashCode = hashCode * 59 + this.En.GetHashCode();
                if (this.DesEn != null) hashCode = hashCode * 59 + this.DesEn.GetHashCode();
                if (this.Unit != null) hashCode = hashCode * 59 + this.Unit.GetHashCode();
                return hashCode;
            }
        }
    }
}
