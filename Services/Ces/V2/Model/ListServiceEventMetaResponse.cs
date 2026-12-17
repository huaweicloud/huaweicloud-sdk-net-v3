using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.Ces.V2.Model
{
    /// <summary>
    /// Response Object
    /// </summary>
    public class ListServiceEventMetaResponse : SdkResponse
    {

        /// <summary>
        /// **参数解释**： 云服务事件列表响应体，包含云服务系统事件的详细信息。 
        /// </summary>
        [JsonProperty("system_events", NullValueHandling = NullValueHandling.Ignore)]
        public List<SystemEvent> SystemEvents { get; set; }

        /// <summary>
        /// **参数解释**： 查询记录总数。 
        /// </summary>
        [JsonProperty("count", NullValueHandling = NullValueHandling.Ignore)]
        public int? Count { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ListServiceEventMetaResponse {\n");
            sb.Append("  systemEvents: ").Append(SystemEvents).Append("\n");
            sb.Append("  count: ").Append(Count).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ListServiceEventMetaResponse);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ListServiceEventMetaResponse input)
        {
            if (input == null) return false;
            if (this.SystemEvents != input.SystemEvents || (this.SystemEvents != null && input.SystemEvents != null && !this.SystemEvents.SequenceEqual(input.SystemEvents))) return false;
            if (this.Count != input.Count || (this.Count != null && !this.Count.Equals(input.Count))) return false;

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
                if (this.SystemEvents != null) hashCode = hashCode * 59 + this.SystemEvents.GetHashCode();
                if (this.Count != null) hashCode = hashCode * 59 + this.Count.GetHashCode();
                return hashCode;
            }
        }
    }
}
