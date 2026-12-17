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
    /// 资源池状态信息。
    /// </summary>
    public class NetworkStatus 
    {

        /// <summary>
        /// **参数解释**：网络资源的当前状态。 **取值范围**：可选值如下： - Creating：网络创建中。 - Active：网络正常。 - Abnormal：网络异常。
        /// </summary>
        [JsonProperty("phase", NullValueHandling = NullValueHandling.Ignore)]
        public string Phase { get; set; }

        /// <summary>
        /// **参数解释**：网络异常原因的描述信息。 **取值范围**：不涉及。
        /// </summary>
        [JsonProperty("message", NullValueHandling = NullValueHandling.Ignore)]
        public string Message { get; set; }

        /// <summary>
        /// **参数解释**：网络是否已启用ipv6。 **取值范围**：不涉及。
        /// </summary>
        [JsonProperty("ipv6enable", NullValueHandling = NullValueHandling.Ignore)]
        public bool? Ipv6enable { get; set; }

        /// <summary>
        /// **参数解释**：网络对应的VPC ID。 **取值范围**：不涉及。
        /// </summary>
        [JsonProperty("vpcId", NullValueHandling = NullValueHandling.Ignore)]
        public string VpcId { get; set; }

        /// <summary>
        /// **参数解释**：已添加的扩展网段列表。 **取值范围**：不涉及。
        /// </summary>
        [JsonProperty("extendCidrs", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> ExtendCidrs { get; set; }

        /// <summary>
        /// **参数解释**：网络中子网的状态信息列表。
        /// </summary>
        [JsonProperty("subnets", NullValueHandling = NullValueHandling.Ignore)]
        public List<SubnetStatus> Subnets { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("expressGateway", NullValueHandling = NullValueHandling.Ignore)]
        public ExpressGatewayStatus ExpressGateway { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("connectionStatus", NullValueHandling = NullValueHandling.Ignore)]
        public NetworkConnectionStatus ConnectionStatus { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class NetworkStatus {\n");
            sb.Append("  phase: ").Append(Phase).Append("\n");
            sb.Append("  message: ").Append(Message).Append("\n");
            sb.Append("  ipv6enable: ").Append(Ipv6enable).Append("\n");
            sb.Append("  vpcId: ").Append(VpcId).Append("\n");
            sb.Append("  extendCidrs: ").Append(ExtendCidrs).Append("\n");
            sb.Append("  subnets: ").Append(Subnets).Append("\n");
            sb.Append("  expressGateway: ").Append(ExpressGateway).Append("\n");
            sb.Append("  connectionStatus: ").Append(ConnectionStatus).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as NetworkStatus);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(NetworkStatus input)
        {
            if (input == null) return false;
            if (this.Phase != input.Phase || (this.Phase != null && !this.Phase.Equals(input.Phase))) return false;
            if (this.Message != input.Message || (this.Message != null && !this.Message.Equals(input.Message))) return false;
            if (this.Ipv6enable != input.Ipv6enable || (this.Ipv6enable != null && !this.Ipv6enable.Equals(input.Ipv6enable))) return false;
            if (this.VpcId != input.VpcId || (this.VpcId != null && !this.VpcId.Equals(input.VpcId))) return false;
            if (this.ExtendCidrs != input.ExtendCidrs || (this.ExtendCidrs != null && input.ExtendCidrs != null && !this.ExtendCidrs.SequenceEqual(input.ExtendCidrs))) return false;
            if (this.Subnets != input.Subnets || (this.Subnets != null && input.Subnets != null && !this.Subnets.SequenceEqual(input.Subnets))) return false;
            if (this.ExpressGateway != input.ExpressGateway || (this.ExpressGateway != null && !this.ExpressGateway.Equals(input.ExpressGateway))) return false;
            if (this.ConnectionStatus != input.ConnectionStatus || (this.ConnectionStatus != null && !this.ConnectionStatus.Equals(input.ConnectionStatus))) return false;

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
                if (this.Phase != null) hashCode = hashCode * 59 + this.Phase.GetHashCode();
                if (this.Message != null) hashCode = hashCode * 59 + this.Message.GetHashCode();
                if (this.Ipv6enable != null) hashCode = hashCode * 59 + this.Ipv6enable.GetHashCode();
                if (this.VpcId != null) hashCode = hashCode * 59 + this.VpcId.GetHashCode();
                if (this.ExtendCidrs != null) hashCode = hashCode * 59 + this.ExtendCidrs.GetHashCode();
                if (this.Subnets != null) hashCode = hashCode * 59 + this.Subnets.GetHashCode();
                if (this.ExpressGateway != null) hashCode = hashCode * 59 + this.ExpressGateway.GetHashCode();
                if (this.ConnectionStatus != null) hashCode = hashCode * 59 + this.ConnectionStatus.GetHashCode();
                return hashCode;
            }
        }
    }
}
