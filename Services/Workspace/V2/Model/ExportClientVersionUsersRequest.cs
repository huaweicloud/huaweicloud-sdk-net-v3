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
    public class ExportClientVersionUsersRequest 
    {
        /// <summary>
        /// 导出文件语言（zh-cn/en-us）。
        /// </summary>
        /// <value>导出文件语言（zh-cn/en-us）。</value>
        [JsonConverter(typeof(EnumClassConverter<LanguageEnum>))]
        public class LanguageEnum
        {
            /// <summary>
            /// Enum ZH_CN for value: zh-cn
            /// </summary>
            public static readonly LanguageEnum ZH_CN = new LanguageEnum("zh-cn");

            /// <summary>
            /// Enum EN_US for value: en-us
            /// </summary>
            public static readonly LanguageEnum EN_US = new LanguageEnum("en-us");

            private static readonly Dictionary<string, LanguageEnum> StaticFields =
            new Dictionary<string, LanguageEnum>()
            {
                { "zh-cn", ZH_CN },
                { "en-us", EN_US },
            };

            private string _value;

            public LanguageEnum()
            {

            }

            public LanguageEnum(string value)
            {
                _value = value;
            }

            public static LanguageEnum FromValue(string value)
            {
                if(value == null){
                    return null;
                }

                if (StaticFields.ContainsKey(value))
                {
                    return StaticFields[value];
                }

                return null;
            }

            public string GetValue()
            {
                return _value;
            }

            public override string ToString()
            {
                return $"{_value}";
            }

            public override int GetHashCode()
            {
                return this._value.GetHashCode();
            }

            public override bool Equals(object obj)
            {
                if (obj == null)
                {
                    return false;
                }

                if (ReferenceEquals(this, obj))
                {
                    return true;
                }

                if (this.Equals(obj as LanguageEnum))
                {
                    return true;
                }

                return false;
            }

            public bool Equals(LanguageEnum obj)
            {
                if ((object)obj == null)
                {
                    return false;
                }
                return StringComparer.OrdinalIgnoreCase.Equals(this._value, obj.GetValue());
            }

            public static bool operator ==(LanguageEnum a, LanguageEnum b)
            {
                if (ReferenceEquals(a, b))
                {
                    return true;
                }

                if ((object)a == null)
                {
                    return false;
                }

                return a.Equals(b);
            }

            public static bool operator !=(LanguageEnum a, LanguageEnum b)
            {
                return !(a == b);
            }
        }


        /// <summary>
        /// 客户端版本号。
        /// </summary>
        [SDKProperty("client_version", IsQuery = true)]
        [JsonProperty("client_version", NullValueHandling = NullValueHandling.Ignore)]
        public string ClientVersion { get; set; }

        /// <summary>
        /// 操作系统类型（Linux/Windows/Android/Mac）。
        /// </summary>
        [SDKProperty("os_type", IsQuery = true)]
        [JsonProperty("os_type", NullValueHandling = NullValueHandling.Ignore)]
        public string OsType { get; set; }

        /// <summary>
        /// 用户名（模糊匹配）。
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
        /// 最近连接时间起始（UTC ISO 8601格式，如2026-07-10T03:52:37Z）。
        /// </summary>
        [SDKProperty("last_connect_time_start", IsQuery = true)]
        [JsonProperty("last_connect_time_start", NullValueHandling = NullValueHandling.Ignore)]
        public string LastConnectTimeStart { get; set; }

        /// <summary>
        /// 最近连接时间截止（UTC ISO 8601格式，如2026-07-10T03:52:37Z）。
        /// </summary>
        [SDKProperty("last_connect_time_end", IsQuery = true)]
        [JsonProperty("last_connect_time_end", NullValueHandling = NullValueHandling.Ignore)]
        public string LastConnectTimeEnd { get; set; }

        /// <summary>
        /// 导出文件语言（zh-cn/en-us）。
        /// </summary>
        [SDKProperty("language", IsQuery = true)]
        [JsonProperty("language", NullValueHandling = NullValueHandling.Ignore)]
        public LanguageEnum Language { get; set; }
        /// <summary>
        /// 时区标识（IANA时区ID，如 Asia/Shanghai；或UTC偏移，如 +08:00）。不传时导出文件中last_login_time按UTC返回，传入时按指定时区转换。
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
            sb.Append("class ExportClientVersionUsersRequest {\n");
            sb.Append("  clientVersion: ").Append(ClientVersion).Append("\n");
            sb.Append("  osType: ").Append(OsType).Append("\n");
            sb.Append("  userName: ").Append(UserName).Append("\n");
            sb.Append("  clientIp: ").Append(ClientIp).Append("\n");
            sb.Append("  clientMac: ").Append(ClientMac).Append("\n");
            sb.Append("  lastConnectTimeStart: ").Append(LastConnectTimeStart).Append("\n");
            sb.Append("  lastConnectTimeEnd: ").Append(LastConnectTimeEnd).Append("\n");
            sb.Append("  language: ").Append(Language).Append("\n");
            sb.Append("  timezone: ").Append(Timezone).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ExportClientVersionUsersRequest);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ExportClientVersionUsersRequest input)
        {
            if (input == null) return false;
            if (this.ClientVersion != input.ClientVersion || (this.ClientVersion != null && !this.ClientVersion.Equals(input.ClientVersion))) return false;
            if (this.OsType != input.OsType || (this.OsType != null && !this.OsType.Equals(input.OsType))) return false;
            if (this.UserName != input.UserName || (this.UserName != null && !this.UserName.Equals(input.UserName))) return false;
            if (this.ClientIp != input.ClientIp || (this.ClientIp != null && !this.ClientIp.Equals(input.ClientIp))) return false;
            if (this.ClientMac != input.ClientMac || (this.ClientMac != null && !this.ClientMac.Equals(input.ClientMac))) return false;
            if (this.LastConnectTimeStart != input.LastConnectTimeStart || (this.LastConnectTimeStart != null && !this.LastConnectTimeStart.Equals(input.LastConnectTimeStart))) return false;
            if (this.LastConnectTimeEnd != input.LastConnectTimeEnd || (this.LastConnectTimeEnd != null && !this.LastConnectTimeEnd.Equals(input.LastConnectTimeEnd))) return false;
            if (this.Language != input.Language) return false;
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
                hashCode = hashCode * 59 + this.Language.GetHashCode();
                if (this.Timezone != null) hashCode = hashCode * 59 + this.Timezone.GetHashCode();
                return hashCode;
            }
        }
    }
}
