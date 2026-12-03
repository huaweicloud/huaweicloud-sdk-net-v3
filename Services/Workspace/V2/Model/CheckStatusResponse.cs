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
    /// Response Object
    /// </summary>
    public class CheckStatusResponse : SdkResponse
    {

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("check_kerberos_password_rsp", NullValueHandling = NullValueHandling.Ignore)]
        public CheckKerberosPasswordRsp CheckKerberosPasswordRsp { get; set; }

        /// <summary>
        /// 出错时错误码。
        /// </summary>
        [JsonProperty("invalid_code", NullValueHandling = NullValueHandling.Ignore)]
        public string InvalidCode { get; set; }

        /// <summary>
        /// 出错时错误描述。
        /// </summary>
        [JsonProperty("invalid_msg", NullValueHandling = NullValueHandling.Ignore)]
        public string InvalidMsg { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CheckStatusResponse {\n");
            sb.Append("  checkKerberosPasswordRsp: ").Append(CheckKerberosPasswordRsp).Append("\n");
            sb.Append("  invalidCode: ").Append(InvalidCode).Append("\n");
            sb.Append("  invalidMsg: ").Append(InvalidMsg).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as CheckStatusResponse);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(CheckStatusResponse input)
        {
            if (input == null) return false;
            if (this.CheckKerberosPasswordRsp != input.CheckKerberosPasswordRsp || (this.CheckKerberosPasswordRsp != null && !this.CheckKerberosPasswordRsp.Equals(input.CheckKerberosPasswordRsp))) return false;
            if (this.InvalidCode != input.InvalidCode || (this.InvalidCode != null && !this.InvalidCode.Equals(input.InvalidCode))) return false;
            if (this.InvalidMsg != input.InvalidMsg || (this.InvalidMsg != null && !this.InvalidMsg.Equals(input.InvalidMsg))) return false;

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
                if (this.CheckKerberosPasswordRsp != null) hashCode = hashCode * 59 + this.CheckKerberosPasswordRsp.GetHashCode();
                if (this.InvalidCode != null) hashCode = hashCode * 59 + this.InvalidCode.GetHashCode();
                if (this.InvalidMsg != null) hashCode = hashCode * 59 + this.InvalidMsg.GetHashCode();
                return hashCode;
            }
        }
    }
}
