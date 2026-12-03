using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.GaussDBforNoSQL.V3.Model
{
    /// <summary>
    /// Response Object
    /// </summary>
    public class ShowColdVolumeResponse : SdkResponse
    {

        /// <summary>
        /// **参数解释：** 冷数据存储总大小，单位：GB。 **取值范围：** 不涉及。
        /// </summary>
        [JsonProperty("total_size", NullValueHandling = NullValueHandling.Ignore)]
        public string TotalSize { get; set; }

        /// <summary>
        /// **参数解释：** 冷数据存储已使用大小，单位：GB。 **取值范围：** 不涉及。
        /// </summary>
        [JsonProperty("used_size", NullValueHandling = NullValueHandling.Ignore)]
        public string UsedSize { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ShowColdVolumeResponse {\n");
            sb.Append("  totalSize: ").Append(TotalSize).Append("\n");
            sb.Append("  usedSize: ").Append(UsedSize).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ShowColdVolumeResponse);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ShowColdVolumeResponse input)
        {
            if (input == null) return false;
            if (this.TotalSize != input.TotalSize || (this.TotalSize != null && !this.TotalSize.Equals(input.TotalSize))) return false;
            if (this.UsedSize != input.UsedSize || (this.UsedSize != null && !this.UsedSize.Equals(input.UsedSize))) return false;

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
                if (this.TotalSize != null) hashCode = hashCode * 59 + this.TotalSize.GetHashCode();
                if (this.UsedSize != null) hashCode = hashCode * 59 + this.UsedSize.GetHashCode();
                return hashCode;
            }
        }
    }
}
