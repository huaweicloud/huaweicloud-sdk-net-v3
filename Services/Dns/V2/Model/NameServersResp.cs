using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.Dns.V2.Model
{
    /// <summary>
    /// 
    /// </summary>
    public class NameServersResp 
    {

        /// <summary>
        /// **参数解释：** 待查询名称服务器的类型。如果为空，表示查询所有类型的名称服务器。 **取值范围：** - public：表示查询公网的名称服务器。 - private：表示查询内网的名称服务器。
        /// </summary>
        [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
        public string Type { get; set; }

        /// <summary>
        /// **参数解释：** 待查询的region ID。当查询公网的名称服务器时，此处不填。 **取值范围：** 不涉及。
        /// </summary>
        [JsonProperty("region", NullValueHandling = NullValueHandling.Ignore)]
        public string Region { get; set; }

        /// <summary>
        /// **参数解释：** 名称服务器列表。 该字段为数组，每个元素包含主机记录与DNS名称服务器地址，用于子域名委派解析。
        /// </summary>
        [JsonProperty("ns_records", NullValueHandling = NullValueHandling.Ignore)]
        public List<NsRecords> NsRecords { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class NameServersResp {\n");
            sb.Append("  type: ").Append(Type).Append("\n");
            sb.Append("  region: ").Append(Region).Append("\n");
            sb.Append("  nsRecords: ").Append(NsRecords).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as NameServersResp);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(NameServersResp input)
        {
            if (input == null) return false;
            if (this.Type != input.Type || (this.Type != null && !this.Type.Equals(input.Type))) return false;
            if (this.Region != input.Region || (this.Region != null && !this.Region.Equals(input.Region))) return false;
            if (this.NsRecords != input.NsRecords || (this.NsRecords != null && input.NsRecords != null && !this.NsRecords.SequenceEqual(input.NsRecords))) return false;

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
                if (this.Type != null) hashCode = hashCode * 59 + this.Type.GetHashCode();
                if (this.Region != null) hashCode = hashCode * 59 + this.Region.GetHashCode();
                if (this.NsRecords != null) hashCode = hashCode * 59 + this.NsRecords.GetHashCode();
                return hashCode;
            }
        }
    }
}
