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
    /// Response Object
    /// </summary>
    public class ShowInferServiceExecutionResponse : SdkResponse
    {

        /// <summary>
        /// **参数解释：** 资源池api-server地址。 **取值范围：** 不涉及。
        /// </summary>
        [JsonProperty("endpoint", NullValueHandling = NullValueHandling.Ignore)]
        public string Endpoint { get; set; }

        /// <summary>
        /// **参数解释：** 待登录的容器名。 **取值范围：** 不涉及。
        /// </summary>
        [JsonProperty("pod_name", NullValueHandling = NullValueHandling.Ignore)]
        public string PodName { get; set; }

        /// <summary>
        /// **参数解释：** pod状态。 **取值范围：** 不涉及。
        /// </summary>
        [JsonProperty("pod_status", NullValueHandling = NullValueHandling.Ignore)]
        public string PodStatus { get; set; }

        /// <summary>
        /// **参数解释：** 待登录的容器名。 **取值范围：** 不涉及。
        /// </summary>
        [JsonProperty("container_name", NullValueHandling = NullValueHandling.Ignore)]
        public string ContainerName { get; set; }

        /// <summary>
        /// **参数解释：** pod所在的namespace。 **取值范围：** 不涉及。
        /// </summary>
        [JsonProperty("namespace", NullValueHandling = NullValueHandling.Ignore)]
        public string Namespace { get; set; }

        /// <summary>
        /// **参数解释：** 集群所属租户token。 **取值范围：** 不涉及。
        /// </summary>
        [JsonProperty("cluster_token", NullValueHandling = NullValueHandling.Ignore)]
        public string ClusterToken { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ShowInferServiceExecutionResponse {\n");
            sb.Append("  endpoint: ").Append(Endpoint).Append("\n");
            sb.Append("  podName: ").Append(PodName).Append("\n");
            sb.Append("  podStatus: ").Append(PodStatus).Append("\n");
            sb.Append("  containerName: ").Append(ContainerName).Append("\n");
            sb.Append("  Namespace: ").Append(Namespace).Append("\n");
            sb.Append("  clusterToken: ").Append(ClusterToken).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ShowInferServiceExecutionResponse);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ShowInferServiceExecutionResponse input)
        {
            if (input == null) return false;
            if (this.Endpoint != input.Endpoint || (this.Endpoint != null && !this.Endpoint.Equals(input.Endpoint))) return false;
            if (this.PodName != input.PodName || (this.PodName != null && !this.PodName.Equals(input.PodName))) return false;
            if (this.PodStatus != input.PodStatus || (this.PodStatus != null && !this.PodStatus.Equals(input.PodStatus))) return false;
            if (this.ContainerName != input.ContainerName || (this.ContainerName != null && !this.ContainerName.Equals(input.ContainerName))) return false;
            if (this.Namespace != input.Namespace || (this.Namespace != null && !this.Namespace.Equals(input.Namespace))) return false;
            if (this.ClusterToken != input.ClusterToken || (this.ClusterToken != null && !this.ClusterToken.Equals(input.ClusterToken))) return false;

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
                if (this.Endpoint != null) hashCode = hashCode * 59 + this.Endpoint.GetHashCode();
                if (this.PodName != null) hashCode = hashCode * 59 + this.PodName.GetHashCode();
                if (this.PodStatus != null) hashCode = hashCode * 59 + this.PodStatus.GetHashCode();
                if (this.ContainerName != null) hashCode = hashCode * 59 + this.ContainerName.GetHashCode();
                if (this.Namespace != null) hashCode = hashCode * 59 + this.Namespace.GetHashCode();
                if (this.ClusterToken != null) hashCode = hashCode * 59 + this.ClusterToken.GetHashCode();
                return hashCode;
            }
        }
    }
}
