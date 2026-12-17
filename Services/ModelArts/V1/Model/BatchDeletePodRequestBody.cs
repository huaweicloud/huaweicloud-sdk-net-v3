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
    /// 批量删除pod请求body体
    /// </summary>
    public class BatchDeletePodRequestBody 
    {

        /// <summary>
        /// **参数解释：** 批量删除的pod ID列表。 **约束限制：** 0 &lt; id个数 &lt;&#x3D; 50。 **取值范围：** 不涉及。 **默认取值：** 不涉及。
        /// </summary>
        [JsonProperty("pod_ids", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> PodIds { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class BatchDeletePodRequestBody {\n");
            sb.Append("  podIds: ").Append(PodIds).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as BatchDeletePodRequestBody);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(BatchDeletePodRequestBody input)
        {
            if (input == null) return false;
            if (this.PodIds != input.PodIds || (this.PodIds != null && input.PodIds != null && !this.PodIds.SequenceEqual(input.PodIds))) return false;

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
                if (this.PodIds != null) hashCode = hashCode * 59 + this.PodIds.GetHashCode();
                return hashCode;
            }
        }
    }
}
