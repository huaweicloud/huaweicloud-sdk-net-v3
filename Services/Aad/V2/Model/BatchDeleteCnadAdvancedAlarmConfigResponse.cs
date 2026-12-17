using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.Aad.V2.Model
{
    /// <summary>
    /// Response Object
    /// </summary>
    public class BatchDeleteCnadAdvancedAlarmConfigResponse : SdkResponse
    {

        /// <summary>
        /// 删除成功的告警配置id
        /// </summary>
        [JsonProperty("succeed_alarm_ids", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> SucceedAlarmIds { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class BatchDeleteCnadAdvancedAlarmConfigResponse {\n");
            sb.Append("  succeedAlarmIds: ").Append(SucceedAlarmIds).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as BatchDeleteCnadAdvancedAlarmConfigResponse);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(BatchDeleteCnadAdvancedAlarmConfigResponse input)
        {
            if (input == null) return false;
            if (this.SucceedAlarmIds != input.SucceedAlarmIds || (this.SucceedAlarmIds != null && input.SucceedAlarmIds != null && !this.SucceedAlarmIds.SequenceEqual(input.SucceedAlarmIds))) return false;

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
                if (this.SucceedAlarmIds != null) hashCode = hashCode * 59 + this.SucceedAlarmIds.GetHashCode();
                return hashCode;
            }
        }
    }
}
