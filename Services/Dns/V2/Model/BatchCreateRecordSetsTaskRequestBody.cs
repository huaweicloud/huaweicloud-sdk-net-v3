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
    /// **参数解释：** 批量创建记录集任务请求，包含待创建的记录集列表。 **约束限制：** 不涉及。
    /// </summary>
    public class BatchCreateRecordSetsTaskRequestBody 
    {

        /// <summary>
        /// **参数解释：** 批量创建记录集列表。 该字段为数组，每个元素包含记录集ID、名称、类型、TTL及解析记录值列表等字段。 **约束限制：** - 每个任务支持创建1~2000条记录集。
        /// </summary>
        [JsonProperty("recordsets", NullValueHandling = NullValueHandling.Ignore)]
        public List<BatchCreateRecordSetsTaskItem> Recordsets { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class BatchCreateRecordSetsTaskRequestBody {\n");
            sb.Append("  recordsets: ").Append(Recordsets).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as BatchCreateRecordSetsTaskRequestBody);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(BatchCreateRecordSetsTaskRequestBody input)
        {
            if (input == null) return false;
            if (this.Recordsets != input.Recordsets || (this.Recordsets != null && input.Recordsets != null && !this.Recordsets.SequenceEqual(input.Recordsets))) return false;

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
                if (this.Recordsets != null) hashCode = hashCode * 59 + this.Recordsets.GetHashCode();
                return hashCode;
            }
        }
    }
}
