using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.Workspace.V2.Model
{
    /// <summary>
    /// 保存租户版本配置请求
    /// </summary>
    public class UpdateCustomVersionConfigReq 
    {

        /// <summary>
        /// 自定义描述
        /// </summary>
        [JsonProperty("custom_release_note", NullValueHandling = NullValueHandling.Ignore)]
        public string CustomReleaseNote { get; set; }

        /// <summary>
        /// 版本下载地址
        /// </summary>
        [JsonProperty("version_download_url", NullValueHandling = NullValueHandling.Ignore)]
        public string VersionDownloadUrl { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class UpdateCustomVersionConfigReq {\n");
            sb.Append("  customReleaseNote: ").Append(CustomReleaseNote).Append("\n");
            sb.Append("  versionDownloadUrl: ").Append(VersionDownloadUrl).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as UpdateCustomVersionConfigReq);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(UpdateCustomVersionConfigReq input)
        {
            if (input == null) return false;
            if (this.CustomReleaseNote != input.CustomReleaseNote || (this.CustomReleaseNote != null && !this.CustomReleaseNote.Equals(input.CustomReleaseNote))) return false;
            if (this.VersionDownloadUrl != input.VersionDownloadUrl || (this.VersionDownloadUrl != null && !this.VersionDownloadUrl.Equals(input.VersionDownloadUrl))) return false;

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
                if (this.CustomReleaseNote != null) hashCode = hashCode * 59 + this.CustomReleaseNote.GetHashCode();
                if (this.VersionDownloadUrl != null) hashCode = hashCode * 59 + this.VersionDownloadUrl.GetHashCode();
                return hashCode;
            }
        }
    }
}
