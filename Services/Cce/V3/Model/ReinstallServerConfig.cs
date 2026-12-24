using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.Cce.V3.Model
{
    /// <summary>
    /// 节点重装场景服务器配置
    /// </summary>
    public class ReinstallServerConfig 
    {

        /// <summary>
        /// **参数解释**： 云服务器标签（资源标签），键必须唯一，CCE支持的最大用户自定义标签数量依region而定，自定义标签数上限为8个。 **约束限制**： 不涉及 
        /// </summary>
        [JsonProperty("userTags", NullValueHandling = NullValueHandling.Ignore)]
        public List<UserTag> UserTags { get; set; }

        /// <summary>
        /// **参数解释**： 是否开启云监控（CES）。开启后，节点安装完成时将自动安装 CES Agent，用户可在 CES 控制台查看主机监控指标和告警。  **约束限制**： - 该配置仅在镜像已内置 UniAgent 时生效。部分公共镜像已内置，[例如 Huawei Cloud EulerOS 2.0、Ubuntu 22.04 等，](tag:hws,hws_hk)私有镜像需用户自行内置。 - 对于自定义节点池，重置或纳管节点时该参数不生效，节点将自动继承节点池配置中的对应设置。  **取值范围**： - true：开启 CES 监控 - false：关闭 CES 监控  **默认取值**： false
        /// </summary>
        [JsonProperty("enabledCESMonitoring", NullValueHandling = NullValueHandling.Ignore)]
        public bool? EnabledCESMonitoring { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("rootVolume", NullValueHandling = NullValueHandling.Ignore)]
        public ReinstallVolumeSpec RootVolume { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ReinstallServerConfig {\n");
            sb.Append("  userTags: ").Append(UserTags).Append("\n");
            sb.Append("  enabledCESMonitoring: ").Append(EnabledCESMonitoring).Append("\n");
            sb.Append("  rootVolume: ").Append(RootVolume).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ReinstallServerConfig);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ReinstallServerConfig input)
        {
            if (input == null) return false;
            if (this.UserTags != input.UserTags || (this.UserTags != null && input.UserTags != null && !this.UserTags.SequenceEqual(input.UserTags))) return false;
            if (this.EnabledCESMonitoring != input.EnabledCESMonitoring || (this.EnabledCESMonitoring != null && !this.EnabledCESMonitoring.Equals(input.EnabledCESMonitoring))) return false;
            if (this.RootVolume != input.RootVolume || (this.RootVolume != null && !this.RootVolume.Equals(input.RootVolume))) return false;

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
                if (this.UserTags != null) hashCode = hashCode * 59 + this.UserTags.GetHashCode();
                if (this.EnabledCESMonitoring != null) hashCode = hashCode * 59 + this.EnabledCESMonitoring.GetHashCode();
                if (this.RootVolume != null) hashCode = hashCode * 59 + this.RootVolume.GetHashCode();
                return hashCode;
            }
        }
    }
}
