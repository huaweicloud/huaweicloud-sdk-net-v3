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
    public class CheckStatusRequest 
    {

        /// <summary>
        /// 检测类型，包括KERBEROS_PASSWORD、MFA_SERVER等。
        /// </summary>
        [SDKProperty("check_type", IsQuery = true)]
        [JsonProperty("check_type", NullValueHandling = NullValueHandling.Ignore)]
        public string CheckType { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CheckStatusRequest {\n");
            sb.Append("  checkType: ").Append(CheckType).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as CheckStatusRequest);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(CheckStatusRequest input)
        {
            if (input == null) return false;
            if (this.CheckType != input.CheckType || (this.CheckType != null && !this.CheckType.Equals(input.CheckType))) return false;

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
                if (this.CheckType != null) hashCode = hashCode * 59 + this.CheckType.GetHashCode();
                return hashCode;
            }
        }
    }
}
