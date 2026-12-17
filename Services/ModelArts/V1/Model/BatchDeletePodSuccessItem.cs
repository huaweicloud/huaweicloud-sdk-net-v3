using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.ModelArts.V1.Model
{
    /// <summary>
    /// 批量删除成功的pod
    /// </summary>
    public class BatchDeletePodSuccessItem 
    {

        /// <summary>
        /// **参数解释：** 删除成功的pod ID。 **约束限制：** 不涉及。 **取值范围：** 不涉及。 **默认取值：** 不涉及。
        /// </summary>
        [JsonProperty("pod_id", NullValueHandling = NullValueHandling.Ignore)]
        public string PodId { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class BatchDeletePodSuccessItem {\n");
            sb.Append("  podId: ").Append(PodId).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as BatchDeletePodSuccessItem);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(BatchDeletePodSuccessItem input)
        {
            if (input == null) return false;
            if (this.PodId != input.PodId || (this.PodId != null && !this.PodId.Equals(input.PodId))) return false;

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
                if (this.PodId != null) hashCode = hashCode * 59 + this.PodId.GetHashCode();
                return hashCode;
            }
        }
    }
}
