using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.WorkspaceApp.V1.Model
{
    /// <summary>
    /// 按HDA版本统计云应用数量请求。
    /// </summary>
    public class CountServerByHdaVersionReq 
    {

        /// <summary>
        /// HDA版本过滤条件列表。
        /// </summary>
        [JsonProperty("agent_version_filters", NullValueHandling = NullValueHandling.Ignore)]
        public List<HdaVersionFilter> AgentVersionFilters { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CountServerByHdaVersionReq {\n");
            sb.Append("  agentVersionFilters: ").Append(AgentVersionFilters).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as CountServerByHdaVersionReq);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(CountServerByHdaVersionReq input)
        {
            if (input == null) return false;
            if (this.AgentVersionFilters != input.AgentVersionFilters || (this.AgentVersionFilters != null && input.AgentVersionFilters != null && !this.AgentVersionFilters.SequenceEqual(input.AgentVersionFilters))) return false;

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
                if (this.AgentVersionFilters != null) hashCode = hashCode * 59 + this.AgentVersionFilters.GetHashCode();
                return hashCode;
            }
        }
    }
}
