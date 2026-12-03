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
    /// 限速配额项。
    /// </summary>
    public class SpeedLimitQuotaItem 
    {

        /// <summary>
        /// 配额记录ID。
        /// </summary>
        [JsonProperty("id", NullValueHandling = NullValueHandling.Ignore)]
        public Guid? Id { get; set; }

        /// <summary>
        /// 站点ID。
        /// </summary>
        [JsonProperty("site_id", NullValueHandling = NullValueHandling.Ignore)]
        public string SiteId { get; set; }

        /// <summary>
        /// 站点名称。
        /// </summary>
        [JsonProperty("site_name", NullValueHandling = NullValueHandling.Ignore)]
        public string SiteName { get; set; }

        /// <summary>
        /// 上传限速值（Mb/s）。
        /// </summary>
        [JsonProperty("upload_speed_limit", NullValueHandling = NullValueHandling.Ignore)]
        public long? UploadSpeedLimit { get; set; }

        /// <summary>
        /// 下载限速值（Mb/s）。
        /// </summary>
        [JsonProperty("download_speed_limit", NullValueHandling = NullValueHandling.Ignore)]
        public long? DownloadSpeedLimit { get; set; }

        /// <summary>
        /// 是否启用限速。
        /// </summary>
        [JsonProperty("enabled", NullValueHandling = NullValueHandling.Ignore)]
        public bool? Enabled { get; set; }

        /// <summary>
        /// 创建时间，UTC时间，格式为RFC3339，例如2024-01-01T00:00:00Z。
        /// </summary>
        [JsonProperty("create_time", NullValueHandling = NullValueHandling.Ignore)]
        public string CreateTime { get; set; }

        /// <summary>
        /// 更新时间，UTC时间，格式为RFC3339，例如2024-01-01T00:00:00Z。
        /// </summary>
        [JsonProperty("update_time", NullValueHandling = NullValueHandling.Ignore)]
        public string UpdateTime { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class SpeedLimitQuotaItem {\n");
            sb.Append("  id: ").Append(Id).Append("\n");
            sb.Append("  siteId: ").Append(SiteId).Append("\n");
            sb.Append("  siteName: ").Append(SiteName).Append("\n");
            sb.Append("  uploadSpeedLimit: ").Append(UploadSpeedLimit).Append("\n");
            sb.Append("  downloadSpeedLimit: ").Append(DownloadSpeedLimit).Append("\n");
            sb.Append("  enabled: ").Append(Enabled).Append("\n");
            sb.Append("  createTime: ").Append(CreateTime).Append("\n");
            sb.Append("  updateTime: ").Append(UpdateTime).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as SpeedLimitQuotaItem);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(SpeedLimitQuotaItem input)
        {
            if (input == null) return false;
            if (this.Id != input.Id || (this.Id != null && !this.Id.Equals(input.Id))) return false;
            if (this.SiteId != input.SiteId || (this.SiteId != null && !this.SiteId.Equals(input.SiteId))) return false;
            if (this.SiteName != input.SiteName || (this.SiteName != null && !this.SiteName.Equals(input.SiteName))) return false;
            if (this.UploadSpeedLimit != input.UploadSpeedLimit || (this.UploadSpeedLimit != null && !this.UploadSpeedLimit.Equals(input.UploadSpeedLimit))) return false;
            if (this.DownloadSpeedLimit != input.DownloadSpeedLimit || (this.DownloadSpeedLimit != null && !this.DownloadSpeedLimit.Equals(input.DownloadSpeedLimit))) return false;
            if (this.Enabled != input.Enabled || (this.Enabled != null && !this.Enabled.Equals(input.Enabled))) return false;
            if (this.CreateTime != input.CreateTime || (this.CreateTime != null && !this.CreateTime.Equals(input.CreateTime))) return false;
            if (this.UpdateTime != input.UpdateTime || (this.UpdateTime != null && !this.UpdateTime.Equals(input.UpdateTime))) return false;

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
                if (this.Id != null) hashCode = hashCode * 59 + this.Id.GetHashCode();
                if (this.SiteId != null) hashCode = hashCode * 59 + this.SiteId.GetHashCode();
                if (this.SiteName != null) hashCode = hashCode * 59 + this.SiteName.GetHashCode();
                if (this.UploadSpeedLimit != null) hashCode = hashCode * 59 + this.UploadSpeedLimit.GetHashCode();
                if (this.DownloadSpeedLimit != null) hashCode = hashCode * 59 + this.DownloadSpeedLimit.GetHashCode();
                if (this.Enabled != null) hashCode = hashCode * 59 + this.Enabled.GetHashCode();
                if (this.CreateTime != null) hashCode = hashCode * 59 + this.CreateTime.GetHashCode();
                if (this.UpdateTime != null) hashCode = hashCode * 59 + this.UpdateTime.GetHashCode();
                return hashCode;
            }
        }
    }
}
