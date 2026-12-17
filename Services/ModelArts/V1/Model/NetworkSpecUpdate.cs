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
    /// 网络资源描述更新信息。
    /// </summary>
    public class NetworkSpecUpdate 
    {

        /// <summary>
        /// **参数解释**：是否启用ipv6，一旦开启，将不能关闭。 **约束限制**：不涉及。 **取值范围**：不涉及。 **默认取值**：不涉及。
        /// </summary>
        [JsonProperty("ipv6enable", NullValueHandling = NullValueHandling.Ignore)]
        public bool? Ipv6enable { get; set; }

        /// <summary>
        /// **参数解释**：扩展网段列表，更新时支持新增或删除扩展网段；删除的扩展网段下不能仍有子网使用。 **约束限制**：最多5个；仅支持IPv4；掩码范围为3~28；新增的扩展网段不能与主网段、预留网段、其他扩展网段以及已打通的对端VPC网段重叠。 **取值范围**：不涉及。 **默认取值**：不涉及。
        /// </summary>
        [JsonProperty("extendCidrs", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> ExtendCidrs { get; set; }

        /// <summary>
        /// **参数解释**：子网列表，更新时支持新增或删除子网；删除的子网需未被资源池或其他网络资源使用，且无业务端口占用。 **约束限制**：子网名称不能重复；子网cidr一旦创建不可修改，新增子网的cidr必须包含在网络cidr或某个扩展网段内，且子网间cidr不能重叠；至少包含一个普通子网。 **取值范围**：不涉及。 **默认取值**：不涉及。
        /// </summary>
        [JsonProperty("subnets", NullValueHandling = NullValueHandling.Ignore)]
        public List<Subnet> Subnets { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("expressGateway", NullValueHandling = NullValueHandling.Ignore)]
        public ExpressGateway ExpressGateway { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("connection", NullValueHandling = NullValueHandling.Ignore)]
        public NetworkConnection Connection { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class NetworkSpecUpdate {\n");
            sb.Append("  ipv6enable: ").Append(Ipv6enable).Append("\n");
            sb.Append("  extendCidrs: ").Append(ExtendCidrs).Append("\n");
            sb.Append("  subnets: ").Append(Subnets).Append("\n");
            sb.Append("  expressGateway: ").Append(ExpressGateway).Append("\n");
            sb.Append("  connection: ").Append(Connection).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as NetworkSpecUpdate);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(NetworkSpecUpdate input)
        {
            if (input == null) return false;
            if (this.Ipv6enable != input.Ipv6enable || (this.Ipv6enable != null && !this.Ipv6enable.Equals(input.Ipv6enable))) return false;
            if (this.ExtendCidrs != input.ExtendCidrs || (this.ExtendCidrs != null && input.ExtendCidrs != null && !this.ExtendCidrs.SequenceEqual(input.ExtendCidrs))) return false;
            if (this.Subnets != input.Subnets || (this.Subnets != null && input.Subnets != null && !this.Subnets.SequenceEqual(input.Subnets))) return false;
            if (this.ExpressGateway != input.ExpressGateway || (this.ExpressGateway != null && !this.ExpressGateway.Equals(input.ExpressGateway))) return false;
            if (this.Connection != input.Connection || (this.Connection != null && !this.Connection.Equals(input.Connection))) return false;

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
                if (this.Ipv6enable != null) hashCode = hashCode * 59 + this.Ipv6enable.GetHashCode();
                if (this.ExtendCidrs != null) hashCode = hashCode * 59 + this.ExtendCidrs.GetHashCode();
                if (this.Subnets != null) hashCode = hashCode * 59 + this.Subnets.GetHashCode();
                if (this.ExpressGateway != null) hashCode = hashCode * 59 + this.ExpressGateway.GetHashCode();
                if (this.Connection != null) hashCode = hashCode * 59 + this.Connection.GetHashCode();
                return hashCode;
            }
        }
    }
}
