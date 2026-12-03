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
    /// 检查AD密码正确性和有效期响应。
    /// </summary>
    public class CheckKerberosPasswordRsp 
    {

        /// <summary>
        /// AD ldap连接账号。
        /// </summary>
        [JsonProperty("user_name", NullValueHandling = NullValueHandling.Ignore)]
        public string UserName { get; set; }

        /// <summary>
        /// 上次修改密码时间。
        /// </summary>
        [JsonProperty("pwd_last_set_time", NullValueHandling = NullValueHandling.Ignore)]
        public string PwdLastSetTime { get; set; }

        /// <summary>
        /// 密码永不过期。
        /// </summary>
        [JsonProperty("pwd_never_expired", NullValueHandling = NullValueHandling.Ignore)]
        public bool? PwdNeverExpired { get; set; }

        /// <summary>
        /// 密码有效天数。
        /// </summary>
        [JsonProperty("pwd_valid_days", NullValueHandling = NullValueHandling.Ignore)]
        public int? PwdValidDays { get; set; }

        /// <summary>
        /// 密码正确性。
        /// </summary>
        [JsonProperty("pwd_valid", NullValueHandling = NullValueHandling.Ignore)]
        public bool? PwdValid { get; set; }

        /// <summary>
        /// 账户永不过期。
        /// </summary>
        [JsonProperty("account_never_expired", NullValueHandling = NullValueHandling.Ignore)]
        public bool? AccountNeverExpired { get; set; }

        /// <summary>
        /// 账户过期时间。
        /// </summary>
        [JsonProperty("account_expired_time", NullValueHandling = NullValueHandling.Ignore)]
        public string AccountExpiredTime { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CheckKerberosPasswordRsp {\n");
            sb.Append("  userName: ").Append(UserName).Append("\n");
            sb.Append("  pwdLastSetTime: ").Append(PwdLastSetTime).Append("\n");
            sb.Append("  pwdNeverExpired: ").Append(PwdNeverExpired).Append("\n");
            sb.Append("  pwdValidDays: ").Append(PwdValidDays).Append("\n");
            sb.Append("  pwdValid: ").Append(PwdValid).Append("\n");
            sb.Append("  accountNeverExpired: ").Append(AccountNeverExpired).Append("\n");
            sb.Append("  accountExpiredTime: ").Append(AccountExpiredTime).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as CheckKerberosPasswordRsp);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(CheckKerberosPasswordRsp input)
        {
            if (input == null) return false;
            if (this.UserName != input.UserName || (this.UserName != null && !this.UserName.Equals(input.UserName))) return false;
            if (this.PwdLastSetTime != input.PwdLastSetTime || (this.PwdLastSetTime != null && !this.PwdLastSetTime.Equals(input.PwdLastSetTime))) return false;
            if (this.PwdNeverExpired != input.PwdNeverExpired || (this.PwdNeverExpired != null && !this.PwdNeverExpired.Equals(input.PwdNeverExpired))) return false;
            if (this.PwdValidDays != input.PwdValidDays || (this.PwdValidDays != null && !this.PwdValidDays.Equals(input.PwdValidDays))) return false;
            if (this.PwdValid != input.PwdValid || (this.PwdValid != null && !this.PwdValid.Equals(input.PwdValid))) return false;
            if (this.AccountNeverExpired != input.AccountNeverExpired || (this.AccountNeverExpired != null && !this.AccountNeverExpired.Equals(input.AccountNeverExpired))) return false;
            if (this.AccountExpiredTime != input.AccountExpiredTime || (this.AccountExpiredTime != null && !this.AccountExpiredTime.Equals(input.AccountExpiredTime))) return false;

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
                if (this.UserName != null) hashCode = hashCode * 59 + this.UserName.GetHashCode();
                if (this.PwdLastSetTime != null) hashCode = hashCode * 59 + this.PwdLastSetTime.GetHashCode();
                if (this.PwdNeverExpired != null) hashCode = hashCode * 59 + this.PwdNeverExpired.GetHashCode();
                if (this.PwdValidDays != null) hashCode = hashCode * 59 + this.PwdValidDays.GetHashCode();
                if (this.PwdValid != null) hashCode = hashCode * 59 + this.PwdValid.GetHashCode();
                if (this.AccountNeverExpired != null) hashCode = hashCode * 59 + this.AccountNeverExpired.GetHashCode();
                if (this.AccountExpiredTime != null) hashCode = hashCode * 59 + this.AccountExpiredTime.GetHashCode();
                return hashCode;
            }
        }
    }
}
