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
    /// 资源规格的标签信息。
    /// </summary>
    public class ResourceFlavorLabel 
    {

        /// <summary>
        /// **参数解释**：资源规格支持作业类型，以“.”分割。 **约束限制**：不涉及。 **取值范围**：不涉及。 **默认取值**：不涉及。
        /// </summary>
        [JsonProperty("os.modelarts/scope", NullValueHandling = NullValueHandling.Ignore)]
        public string OsModelartsScope { get; set; }

        /// <summary>
        /// **参数解释**：裸金属规格标志。true表示该规格是裸金属规格。 **约束限制**：不涉及。 **取值范围**：不涉及。 **默认取值**：不涉及。
        /// </summary>
        [JsonProperty("os.modelarts.flavor/baremetal", NullValueHandling = NullValueHandling.Ignore)]
        public string OsModelartsFlavorBaremetal { get; set; }

        /// <summary>
        /// **参数解释**：是否含有本地盘标志。true表示该规格含有本地盘。 **约束限制**：不涉及。 **取值范围**：不涉及。 **默认取值**：不涉及。
        /// </summary>
        [JsonProperty("os.modelarts.flavor/localdisk", NullValueHandling = NullValueHandling.Ignore)]
        public string OsModelartsFlavorLocaldisk { get; set; }

        /// <summary>
        /// **参数解释**：资源所属region。 **约束限制**：不涉及。 **取值范围**：不涉及。 **默认取值**：不涉及。
        /// </summary>
        [JsonProperty("os.modelarts/region", NullValueHandling = NullValueHandling.Ignore)]
        public string OsModelartsRegion { get; set; }

        /// <summary>
        /// **参数解释**：该资源规格创建的节点间支持的跨参数面方案。 **约束限制**：不涉及。 **取值范围**：可选值如下： - tongtu：启用通途（SoftUB）协议实现跨物理集群之间的参数面数据传输。 **默认取值**：不涉及。
        /// </summary>
        [JsonProperty("os.modelarts.flavor/XParameterPlane", NullValueHandling = NullValueHandling.Ignore)]
        public string OsModelartsFlavorXParameterPlane { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ResourceFlavorLabel {\n");
            sb.Append("  osModelartsScope: ").Append(OsModelartsScope).Append("\n");
            sb.Append("  osModelartsFlavorBaremetal: ").Append(OsModelartsFlavorBaremetal).Append("\n");
            sb.Append("  osModelartsFlavorLocaldisk: ").Append(OsModelartsFlavorLocaldisk).Append("\n");
            sb.Append("  osModelartsRegion: ").Append(OsModelartsRegion).Append("\n");
            sb.Append("  osModelartsFlavorXParameterPlane: ").Append(OsModelartsFlavorXParameterPlane).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ResourceFlavorLabel);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ResourceFlavorLabel input)
        {
            if (input == null) return false;
            if (this.OsModelartsScope != input.OsModelartsScope || (this.OsModelartsScope != null && !this.OsModelartsScope.Equals(input.OsModelartsScope))) return false;
            if (this.OsModelartsFlavorBaremetal != input.OsModelartsFlavorBaremetal || (this.OsModelartsFlavorBaremetal != null && !this.OsModelartsFlavorBaremetal.Equals(input.OsModelartsFlavorBaremetal))) return false;
            if (this.OsModelartsFlavorLocaldisk != input.OsModelartsFlavorLocaldisk || (this.OsModelartsFlavorLocaldisk != null && !this.OsModelartsFlavorLocaldisk.Equals(input.OsModelartsFlavorLocaldisk))) return false;
            if (this.OsModelartsRegion != input.OsModelartsRegion || (this.OsModelartsRegion != null && !this.OsModelartsRegion.Equals(input.OsModelartsRegion))) return false;
            if (this.OsModelartsFlavorXParameterPlane != input.OsModelartsFlavorXParameterPlane || (this.OsModelartsFlavorXParameterPlane != null && !this.OsModelartsFlavorXParameterPlane.Equals(input.OsModelartsFlavorXParameterPlane))) return false;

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
                if (this.OsModelartsScope != null) hashCode = hashCode * 59 + this.OsModelartsScope.GetHashCode();
                if (this.OsModelartsFlavorBaremetal != null) hashCode = hashCode * 59 + this.OsModelartsFlavorBaremetal.GetHashCode();
                if (this.OsModelartsFlavorLocaldisk != null) hashCode = hashCode * 59 + this.OsModelartsFlavorLocaldisk.GetHashCode();
                if (this.OsModelartsRegion != null) hashCode = hashCode * 59 + this.OsModelartsRegion.GetHashCode();
                if (this.OsModelartsFlavorXParameterPlane != null) hashCode = hashCode * 59 + this.OsModelartsFlavorXParameterPlane.GetHashCode();
                return hashCode;
            }
        }
    }
}
