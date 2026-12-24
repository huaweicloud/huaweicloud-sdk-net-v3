using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.Elb.V3.Model
{
    /// <summary>
    /// 
    /// </summary>
    public class Extension 
    {

        /// <summary>
        /// **参数解释**： EP ID，即企业后端服务（Enterprise Backend）的ID。当service_lb_mode为ep模式（LB支持跨租户访问）时，该ID用于标识LB绑定的企业后端服务实例。  **约束限制**： 不涉及  **取值范围**： 不涉及  **默认取值**： 不涉及
        /// </summary>
        [JsonProperty("ep_id", NullValueHandling = NullValueHandling.Ignore)]
        public string EpId { get; set; }

        /// <summary>
        /// **参数解释**： EP Service ID，即企业后端服务（Enterprise Backend）的实例服务ID，用于标识ep模式下LB绑定的企业后端服务实例，与ep_id共同确定LB跨租户访问的后端服务。  **约束限制**： 不涉及  **取值范围**： 不涉及  **默认取值**： 不涉及
        /// </summary>
        [JsonProperty("ep_service_id", NullValueHandling = NullValueHandling.Ignore)]
        public string EpServiceId { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class Extension {\n");
            sb.Append("  epId: ").Append(EpId).Append("\n");
            sb.Append("  epServiceId: ").Append(EpServiceId).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as Extension);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(Extension input)
        {
            if (input == null) return false;
            if (this.EpId != input.EpId || (this.EpId != null && !this.EpId.Equals(input.EpId))) return false;
            if (this.EpServiceId != input.EpServiceId || (this.EpServiceId != null && !this.EpServiceId.Equals(input.EpServiceId))) return false;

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
                if (this.EpId != null) hashCode = hashCode * 59 + this.EpId.GetHashCode();
                if (this.EpServiceId != null) hashCode = hashCode * 59 + this.EpServiceId.GetHashCode();
                return hashCode;
            }
        }
    }
}
