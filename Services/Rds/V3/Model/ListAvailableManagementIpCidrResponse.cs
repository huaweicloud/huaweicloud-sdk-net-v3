using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.Rds.V3.Model
{
    /// <summary>
    /// Response Object
    /// </summary>
    public class ListAvailableManagementIpCidrResponse : SdkResponse
    {

        /// <summary>
        /// 可用管理IP网段列表。
        /// </summary>
        [JsonProperty("available_cidr_options", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> AvailableCidrOptions { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ListAvailableManagementIpCidrResponse {\n");
            sb.Append("  availableCidrOptions: ").Append(AvailableCidrOptions).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ListAvailableManagementIpCidrResponse);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ListAvailableManagementIpCidrResponse input)
        {
            if (input == null) return false;
            if (this.AvailableCidrOptions != input.AvailableCidrOptions || (this.AvailableCidrOptions != null && input.AvailableCidrOptions != null && !this.AvailableCidrOptions.SequenceEqual(input.AvailableCidrOptions))) return false;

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
                if (this.AvailableCidrOptions != null) hashCode = hashCode * 59 + this.AvailableCidrOptions.GetHashCode();
                return hashCode;
            }
        }
    }
}
