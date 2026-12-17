using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.Cc.V3.Model
{
    /// <summary>
    /// 
    /// </summary>
    public class CloudConnectionSupportListCapabilityValue 
    {

        /// <summary>
        /// 租户支持的列表。
        /// </summary>
        [JsonProperty("support_list", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> SupportList { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CloudConnectionSupportListCapabilityValue {\n");
            sb.Append("  supportList: ").Append(SupportList).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as CloudConnectionSupportListCapabilityValue);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(CloudConnectionSupportListCapabilityValue input)
        {
            if (input == null) return false;
            if (this.SupportList != input.SupportList || (this.SupportList != null && input.SupportList != null && !this.SupportList.SequenceEqual(input.SupportList))) return false;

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
                if (this.SupportList != null) hashCode = hashCode * 59 + this.SupportList.GetHashCode();
                return hashCode;
            }
        }
    }
}
