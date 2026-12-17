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
    /// **参数解释：** 批量删除公网记录集任务请求，包含域名列表及记录集名称前缀。 **约束限制：** 不涉及。
    /// </summary>
    public class BatchDeletePublicRecordsetsTaskRequestBody 
    {

        /// <summary>
        /// **参数解释：** 托管该记录的域名。 该字段为字符串数组，每个元素为一个公网域名名称。 **约束限制：** 不涉及。
        /// </summary>
        [JsonProperty("zone_names", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> ZoneNames { get; set; }

        /// <summary>
        /// **参数解释：** 主机记录。 该字段为字符串数组，每个元素为记录集名称的前缀，用于批量匹配以该前缀开头的记录集。 **约束限制：** 不涉及。
        /// </summary>
        [JsonProperty("recordset_name_prefixes", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> RecordsetNamePrefixes { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class BatchDeletePublicRecordsetsTaskRequestBody {\n");
            sb.Append("  zoneNames: ").Append(ZoneNames).Append("\n");
            sb.Append("  recordsetNamePrefixes: ").Append(RecordsetNamePrefixes).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as BatchDeletePublicRecordsetsTaskRequestBody);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(BatchDeletePublicRecordsetsTaskRequestBody input)
        {
            if (input == null) return false;
            if (this.ZoneNames != input.ZoneNames || (this.ZoneNames != null && input.ZoneNames != null && !this.ZoneNames.SequenceEqual(input.ZoneNames))) return false;
            if (this.RecordsetNamePrefixes != input.RecordsetNamePrefixes || (this.RecordsetNamePrefixes != null && input.RecordsetNamePrefixes != null && !this.RecordsetNamePrefixes.SequenceEqual(input.RecordsetNamePrefixes))) return false;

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
                if (this.ZoneNames != null) hashCode = hashCode * 59 + this.ZoneNames.GetHashCode();
                if (this.RecordsetNamePrefixes != null) hashCode = hashCode * 59 + this.RecordsetNamePrefixes.GetHashCode();
                return hashCode;
            }
        }
    }
}
