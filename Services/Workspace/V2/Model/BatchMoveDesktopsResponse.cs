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
    public class BatchMoveDesktopsResponse : SdkResponse
    {

        /// <summary>
        /// 异步任务ID。
        /// </summary>
        [JsonProperty("job_id", NullValueHandling = NullValueHandling.Ignore)]
        public string JobId { get; set; }

        /// <summary>
        /// 校验失败的桌面列表。
        /// </summary>
        [JsonProperty("failed_desktops", NullValueHandling = NullValueHandling.Ignore)]
        public List<FailedDesktop> FailedDesktops { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class BatchMoveDesktopsResponse {\n");
            sb.Append("  jobId: ").Append(JobId).Append("\n");
            sb.Append("  failedDesktops: ").Append(FailedDesktops).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as BatchMoveDesktopsResponse);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(BatchMoveDesktopsResponse input)
        {
            if (input == null) return false;
            if (this.JobId != input.JobId || (this.JobId != null && !this.JobId.Equals(input.JobId))) return false;
            if (this.FailedDesktops != input.FailedDesktops || (this.FailedDesktops != null && input.FailedDesktops != null && !this.FailedDesktops.SequenceEqual(input.FailedDesktops))) return false;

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
                if (this.JobId != null) hashCode = hashCode * 59 + this.JobId.GetHashCode();
                if (this.FailedDesktops != null) hashCode = hashCode * 59 + this.FailedDesktops.GetHashCode();
                return hashCode;
            }
        }
    }
}
