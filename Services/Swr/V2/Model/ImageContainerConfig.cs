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
    /// 
    /// </summary>
    public class ImageContainerConfig 
    {

        /// <summary>
        /// 容器的主机名
        /// </summary>
        [JsonProperty("Hostname", NullValueHandling = NullValueHandling.Ignore)]
        public string Hostname { get; set; }

        /// <summary>
        /// 容器的域名
        /// </summary>
        [JsonProperty("Domainname", NullValueHandling = NullValueHandling.Ignore)]
        public string Domainname { get; set; }

        /// <summary>
        /// 容器内运行进程的用户
        /// </summary>
        [JsonProperty("User", NullValueHandling = NullValueHandling.Ignore)]
        public string User { get; set; }

        /// <summary>
        /// 是否绑定标准输入
        /// </summary>
        [JsonProperty("AttachStdin", NullValueHandling = NullValueHandling.Ignore)]
        public bool? AttachStdin { get; set; }

        /// <summary>
        /// 是否绑定标准输出
        /// </summary>
        [JsonProperty("AttachStdout", NullValueHandling = NullValueHandling.Ignore)]
        public bool? AttachStdout { get; set; }

        /// <summary>
        /// 是否绑定标准错误输出
        /// </summary>
        [JsonProperty("AttachStderr", NullValueHandling = NullValueHandling.Ignore)]
        public bool? AttachStderr { get; set; }

        /// <summary>
        /// 是否分配伪终端
        /// </summary>
        [JsonProperty("Tty", NullValueHandling = NullValueHandling.Ignore)]
        public bool? Tty { get; set; }

        /// <summary>
        /// 是否保持标准输入开启
        /// </summary>
        [JsonProperty("OpenStdin", NullValueHandling = NullValueHandling.Ignore)]
        public bool? OpenStdin { get; set; }

        /// <summary>
        /// 是否在客户端断开连接后关闭标准输入
        /// </summary>
        [JsonProperty("StdinOnce", NullValueHandling = NullValueHandling.Ignore)]
        public bool? StdinOnce { get; set; }

        /// <summary>
        /// 容器的环境变量列表
        /// </summary>
        [JsonProperty("Env", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> Env { get; set; }

        /// <summary>
        /// 容器的启动命令
        /// </summary>
        [JsonProperty("Cmd", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> Cmd { get; set; }

        /// <summary>
        /// 容器引用的镜像摘要
        /// </summary>
        [JsonProperty("Image", NullValueHandling = NullValueHandling.Ignore)]
        public string Image { get; set; }

        /// <summary>
        /// 容器挂载的卷配置
        /// </summary>
        [JsonProperty("Volumes", NullValueHandling = NullValueHandling.Ignore)]
        public Object Volumes { get; set; }

        /// <summary>
        /// 容器的工作目录
        /// </summary>
        [JsonProperty("WorkingDir", NullValueHandling = NullValueHandling.Ignore)]
        public string WorkingDir { get; set; }

        /// <summary>
        /// 容器的入口命令
        /// </summary>
        [JsonProperty("Entrypoint", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> Entrypoint { get; set; }

        /// <summary>
        /// 镜像被作为基础镜像构建时触发的命令
        /// </summary>
        [JsonProperty("OnBuild", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> OnBuild { get; set; }

        /// <summary>
        /// 容器的标签
        /// </summary>
        [JsonProperty("Labels", NullValueHandling = NullValueHandling.Ignore)]
        public Object Labels { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ImageContainerConfig {\n");
            sb.Append("  hostname: ").Append(Hostname).Append("\n");
            sb.Append("  domainname: ").Append(Domainname).Append("\n");
            sb.Append("  user: ").Append(User).Append("\n");
            sb.Append("  attachStdin: ").Append(AttachStdin).Append("\n");
            sb.Append("  attachStdout: ").Append(AttachStdout).Append("\n");
            sb.Append("  attachStderr: ").Append(AttachStderr).Append("\n");
            sb.Append("  tty: ").Append(Tty).Append("\n");
            sb.Append("  openStdin: ").Append(OpenStdin).Append("\n");
            sb.Append("  stdinOnce: ").Append(StdinOnce).Append("\n");
            sb.Append("  env: ").Append(Env).Append("\n");
            sb.Append("  cmd: ").Append(Cmd).Append("\n");
            sb.Append("  image: ").Append(Image).Append("\n");
            sb.Append("  volumes: ").Append(Volumes).Append("\n");
            sb.Append("  workingDir: ").Append(WorkingDir).Append("\n");
            sb.Append("  entrypoint: ").Append(Entrypoint).Append("\n");
            sb.Append("  onBuild: ").Append(OnBuild).Append("\n");
            sb.Append("  labels: ").Append(Labels).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ImageContainerConfig);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ImageContainerConfig input)
        {
            if (input == null) return false;
            if (this.Hostname != input.Hostname || (this.Hostname != null && !this.Hostname.Equals(input.Hostname))) return false;
            if (this.Domainname != input.Domainname || (this.Domainname != null && !this.Domainname.Equals(input.Domainname))) return false;
            if (this.User != input.User || (this.User != null && !this.User.Equals(input.User))) return false;
            if (this.AttachStdin != input.AttachStdin || (this.AttachStdin != null && !this.AttachStdin.Equals(input.AttachStdin))) return false;
            if (this.AttachStdout != input.AttachStdout || (this.AttachStdout != null && !this.AttachStdout.Equals(input.AttachStdout))) return false;
            if (this.AttachStderr != input.AttachStderr || (this.AttachStderr != null && !this.AttachStderr.Equals(input.AttachStderr))) return false;
            if (this.Tty != input.Tty || (this.Tty != null && !this.Tty.Equals(input.Tty))) return false;
            if (this.OpenStdin != input.OpenStdin || (this.OpenStdin != null && !this.OpenStdin.Equals(input.OpenStdin))) return false;
            if (this.StdinOnce != input.StdinOnce || (this.StdinOnce != null && !this.StdinOnce.Equals(input.StdinOnce))) return false;
            if (this.Env != input.Env || (this.Env != null && input.Env != null && !this.Env.SequenceEqual(input.Env))) return false;
            if (this.Cmd != input.Cmd || (this.Cmd != null && input.Cmd != null && !this.Cmd.SequenceEqual(input.Cmd))) return false;
            if (this.Image != input.Image || (this.Image != null && !this.Image.Equals(input.Image))) return false;
            if (this.Volumes != input.Volumes || (this.Volumes != null && !this.Volumes.Equals(input.Volumes))) return false;
            if (this.WorkingDir != input.WorkingDir || (this.WorkingDir != null && !this.WorkingDir.Equals(input.WorkingDir))) return false;
            if (this.Entrypoint != input.Entrypoint || (this.Entrypoint != null && input.Entrypoint != null && !this.Entrypoint.SequenceEqual(input.Entrypoint))) return false;
            if (this.OnBuild != input.OnBuild || (this.OnBuild != null && input.OnBuild != null && !this.OnBuild.SequenceEqual(input.OnBuild))) return false;
            if (this.Labels != input.Labels || (this.Labels != null && !this.Labels.Equals(input.Labels))) return false;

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
                if (this.Hostname != null) hashCode = hashCode * 59 + this.Hostname.GetHashCode();
                if (this.Domainname != null) hashCode = hashCode * 59 + this.Domainname.GetHashCode();
                if (this.User != null) hashCode = hashCode * 59 + this.User.GetHashCode();
                if (this.AttachStdin != null) hashCode = hashCode * 59 + this.AttachStdin.GetHashCode();
                if (this.AttachStdout != null) hashCode = hashCode * 59 + this.AttachStdout.GetHashCode();
                if (this.AttachStderr != null) hashCode = hashCode * 59 + this.AttachStderr.GetHashCode();
                if (this.Tty != null) hashCode = hashCode * 59 + this.Tty.GetHashCode();
                if (this.OpenStdin != null) hashCode = hashCode * 59 + this.OpenStdin.GetHashCode();
                if (this.StdinOnce != null) hashCode = hashCode * 59 + this.StdinOnce.GetHashCode();
                if (this.Env != null) hashCode = hashCode * 59 + this.Env.GetHashCode();
                if (this.Cmd != null) hashCode = hashCode * 59 + this.Cmd.GetHashCode();
                if (this.Image != null) hashCode = hashCode * 59 + this.Image.GetHashCode();
                if (this.Volumes != null) hashCode = hashCode * 59 + this.Volumes.GetHashCode();
                if (this.WorkingDir != null) hashCode = hashCode * 59 + this.WorkingDir.GetHashCode();
                if (this.Entrypoint != null) hashCode = hashCode * 59 + this.Entrypoint.GetHashCode();
                if (this.OnBuild != null) hashCode = hashCode * 59 + this.OnBuild.GetHashCode();
                if (this.Labels != null) hashCode = hashCode * 59 + this.Labels.GetHashCode();
                return hashCode;
            }
        }
    }
}
