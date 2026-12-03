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
    /// Request Object
    /// </summary>
    public class ListClientVersionUsersRequest 
    {

        /// <summary>
        /// 客户端版本号。
        /// </summary>
        [SDKProperty("client_version", IsQuery = true)]
        [JsonProperty("client_version", NullValueHandling = NullValueHandling.Ignore)]
        public string ClientVersion { get; set; }

        /// <summary>
        /// 操作系统类型（Linux/Windows/Android/Mac），代码层校验。
        /// </summary>
        [SDKProperty("os_type", IsQuery = true)]
        [JsonProperty("os_type", NullValueHandling = NullValueHandling.Ignore)]
        public string OsType { get; set; }

        /// <summary>
        /// 用户名（模糊匹配，不含@domain后缀）。
        /// </summary>
        [SDKProperty("user_name", IsQuery = true)]
        [JsonProperty("user_name", NullValueHandling = NullValueHandling.Ignore)]
        public string UserName { get; set; }

        /// <summary>
        /// 终端IP（精确匹配）。
        /// </summary>
        [SDKProperty("client_ip", IsQuery = true)]
        [JsonProperty("client_ip", NullValueHandling = NullValueHandling.Ignore)]
        public string ClientIp { get; set; }

        /// <summary>
        /// 终端MAC地址（精确匹配）。
        /// </summary>
        [SDKProperty("client_mac", IsQuery = true)]
        [JsonProperty("client_mac", NullValueHandling = NullValueHandling.Ignore)]
        public string ClientMac { get; set; }

        /// <summary>
        /// 最后连接时间起始（UTC ISO 8601格式，如2026-07-10T03:52:37Z）。
        /// </summary>
        [SDKProperty("last_connect_time_start", IsQuery = true)]
        [JsonProperty("last_connect_time_start", NullValueHandling = NullValueHandling.Ignore)]
        public string LastConnectTimeStart { get; set; }

        /// <summary>
        /// 最后连接时间结束（UTC ISO 8601格式，如2026-07-10T03:52:37Z）。
        /// </summary>
        [SDKProperty("last_connect_time_end", IsQuery = true)]
        [JsonProperty("last_connect_time_end", NullValueHandling = NullValueHandling.Ignore)]
        public string LastConnectTimeEnd { get; set; }

        /// <summary>
        /// 分页偏移量。
        /// </summary>
        [SDKProperty("offset", IsQuery = true)]
        [JsonProperty("offset", NullValueHandling = NullValueHandling.Ignore)]
        public int? Offset { get; set; }

        /// <summary>
        /// 分页大小。
        /// </summary>
        [SDKProperty("limit", IsQuery = true)]
        [JsonProperty("limit", NullValueHandling = NullValueHandling.Ignore)]
        public int? Limit { get; set; }

        /// <summary>
        /// 时区标识（IANA时区ID，如 Asia/Shanghai；或UTC偏移，如 +08:00）。不传时last_login_time按UTC返回，传入时按指定时区转换。
        /// </summary>
        [SDKProperty("timezone", IsQuery = true)]
        [JsonProperty("timezone", NullValueHandling = NullValueHandling.Ignore)]
        public string Timezone { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ListClientVersionUsersRequest {\n");
            sb.Append("  clientVersion: ").Append(ClientVersion).Append("\n");
            sb.Append("  osType: ").Append(OsType).Append("\n");
            sb.Append("  userName: ").Append(UserName).Append("\n");
            sb.Append("  clientIp: ").Append(ClientIp).Append("\n");
            sb.Append("  clientMac: ").Append(ClientMac).Append("\n");
            sb.Append("  lastConnectTimeStart: ").Append(LastConnectTimeStart).Append("\n");
            sb.Append("  lastConnectTimeEnd: ").Append(LastConnectTimeEnd).Append("\n");
            sb.Append("  offset: ").Append(Offset).Append("\n");
            sb.Append("  limit: ").Append(Limit).Append("\n");
            sb.Append("  timezone: ").Append(Timezone).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ListClientVersionUsersRequest);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ListClientVersionUsersRequest input)
        {
            if (input == null) return false;
            if (this.ClientVersion != input.ClientVersion || (this.ClientVersion != null && !this.ClientVersion.Equals(input.ClientVersion))) return false;
            if (this.OsType != input.OsType || (this.OsType != null && !this.OsType.Equals(input.OsType))) return false;
            if (this.UserName != input.UserName || (this.UserName != null && !this.UserName.Equals(input.UserName))) return false;
            if (this.ClientIp != input.ClientIp || (this.ClientIp != null && !this.ClientIp.Equals(input.ClientIp))) return false;
            if (this.ClientMac != input.ClientMac || (this.ClientMac != null && !this.ClientMac.Equals(input.ClientMac))) return false;
            if (this.LastConnectTimeStart != input.LastConnectTimeStart || (this.LastConnectTimeStart != null && !this.LastConnectTimeStart.Equals(input.LastConnectTimeStart))) return false;
            if (this.LastConnectTimeEnd != input.LastConnectTimeEnd || (this.LastConnectTimeEnd != null && !this.LastConnectTimeEnd.Equals(input.LastConnectTimeEnd))) return false;
            if (this.Offset != input.Offset || (this.Offset != null && !this.Offset.Equals(input.Offset))) return false;
            if (this.Limit != input.Limit || (this.Limit != null && !this.Limit.Equals(input.Limit))) return false;
            if (this.Timezone != input.Timezone || (this.Timezone != null && !this.Timezone.Equals(input.Timezone))) return false;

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
                if (this.ClientVersion != null) hashCode = hashCode * 59 + this.ClientVersion.GetHashCode();
                if (this.OsType != null) hashCode = hashCode * 59 + this.OsType.GetHashCode();
                if (this.UserName != null) hashCode = hashCode * 59 + this.UserName.GetHashCode();
                if (this.ClientIp != null) hashCode = hashCode * 59 + this.ClientIp.GetHashCode();
                if (this.ClientMac != null) hashCode = hashCode * 59 + this.ClientMac.GetHashCode();
                if (this.LastConnectTimeStart != null) hashCode = hashCode * 59 + this.LastConnectTimeStart.GetHashCode();
                if (this.LastConnectTimeEnd != null) hashCode = hashCode * 59 + this.LastConnectTimeEnd.GetHashCode();
                if (this.Offset != null) hashCode = hashCode * 59 + this.Offset.GetHashCode();
                if (this.Limit != null) hashCode = hashCode * 59 + this.Limit.GetHashCode();
                if (this.Timezone != null) hashCode = hashCode * 59 + this.Timezone.GetHashCode();
                return hashCode;
            }
        }
    }
}
