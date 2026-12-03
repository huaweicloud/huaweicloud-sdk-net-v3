using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.Swr.V2.Model
{
    /// <summary>
    /// Response Object
    /// </summary>
    public class ShowRepoTagConfigResponse : SdkResponse
    {

        /// <summary>
        /// 镜像的CPU架构
        /// </summary>
        [JsonProperty("architecture", NullValueHandling = NullValueHandling.Ignore)]
        public string Architecture { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("config", NullValueHandling = NullValueHandling.Ignore)]
        public ImageContainerConfig Config { get; set; }

        /// <summary>
        /// 创建镜像的容器ID
        /// </summary>
        [JsonProperty("container", NullValueHandling = NullValueHandling.Ignore)]
        public string Container { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("container_config", NullValueHandling = NullValueHandling.Ignore)]
        public ImageContainerConfig ContainerConfig { get; set; }

        /// <summary>
        /// 镜像的创建时间，UTC时间格式
        /// </summary>
        [JsonProperty("created", NullValueHandling = NullValueHandling.Ignore)]
        public string Created { get; set; }

        /// <summary>
        /// 构建镜像的Docker版本
        /// </summary>
        [JsonProperty("docker_version", NullValueHandling = NullValueHandling.Ignore)]
        public string DockerVersion { get; set; }

        /// <summary>
        /// 镜像的构建历史列表
        /// </summary>
        [JsonProperty("history", NullValueHandling = NullValueHandling.Ignore)]
        public List<ImageConfigHistory> History { get; set; }

        /// <summary>
        /// 镜像的操作系统类型
        /// </summary>
        [JsonProperty("os", NullValueHandling = NullValueHandling.Ignore)]
        public string Os { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("rootfs", NullValueHandling = NullValueHandling.Ignore)]
        public ImageConfigRootfs Rootfs { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ShowRepoTagConfigResponse {\n");
            sb.Append("  architecture: ").Append(Architecture).Append("\n");
            sb.Append("  config: ").Append(Config).Append("\n");
            sb.Append("  container: ").Append(Container).Append("\n");
            sb.Append("  containerConfig: ").Append(ContainerConfig).Append("\n");
            sb.Append("  created: ").Append(Created).Append("\n");
            sb.Append("  dockerVersion: ").Append(DockerVersion).Append("\n");
            sb.Append("  history: ").Append(History).Append("\n");
            sb.Append("  os: ").Append(Os).Append("\n");
            sb.Append("  rootfs: ").Append(Rootfs).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ShowRepoTagConfigResponse);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ShowRepoTagConfigResponse input)
        {
            if (input == null) return false;
            if (this.Architecture != input.Architecture || (this.Architecture != null && !this.Architecture.Equals(input.Architecture))) return false;
            if (this.Config != input.Config || (this.Config != null && !this.Config.Equals(input.Config))) return false;
            if (this.Container != input.Container || (this.Container != null && !this.Container.Equals(input.Container))) return false;
            if (this.ContainerConfig != input.ContainerConfig || (this.ContainerConfig != null && !this.ContainerConfig.Equals(input.ContainerConfig))) return false;
            if (this.Created != input.Created || (this.Created != null && !this.Created.Equals(input.Created))) return false;
            if (this.DockerVersion != input.DockerVersion || (this.DockerVersion != null && !this.DockerVersion.Equals(input.DockerVersion))) return false;
            if (this.History != input.History || (this.History != null && input.History != null && !this.History.SequenceEqual(input.History))) return false;
            if (this.Os != input.Os || (this.Os != null && !this.Os.Equals(input.Os))) return false;
            if (this.Rootfs != input.Rootfs || (this.Rootfs != null && !this.Rootfs.Equals(input.Rootfs))) return false;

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
                if (this.Architecture != null) hashCode = hashCode * 59 + this.Architecture.GetHashCode();
                if (this.Config != null) hashCode = hashCode * 59 + this.Config.GetHashCode();
                if (this.Container != null) hashCode = hashCode * 59 + this.Container.GetHashCode();
                if (this.ContainerConfig != null) hashCode = hashCode * 59 + this.ContainerConfig.GetHashCode();
                if (this.Created != null) hashCode = hashCode * 59 + this.Created.GetHashCode();
                if (this.DockerVersion != null) hashCode = hashCode * 59 + this.DockerVersion.GetHashCode();
                if (this.History != null) hashCode = hashCode * 59 + this.History.GetHashCode();
                if (this.Os != null) hashCode = hashCode * 59 + this.Os.GetHashCode();
                if (this.Rootfs != null) hashCode = hashCode * 59 + this.Rootfs.GetHashCode();
                return hashCode;
            }
        }
    }
}
