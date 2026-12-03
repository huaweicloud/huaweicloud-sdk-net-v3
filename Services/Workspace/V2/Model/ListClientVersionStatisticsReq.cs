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
    /// 查询客户端版本用户统计请求。
    /// </summary>
    public class ListClientVersionStatisticsReq 
    {

        /// <summary>
        /// 客户端版本号与操作系统类型组合列表。
        /// </summary>
        [JsonProperty("client_version_filters", NullValueHandling = NullValueHandling.Ignore)]
        public List<ClientVersionOsType> ClientVersionFilters { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ListClientVersionStatisticsReq {\n");
            sb.Append("  clientVersionFilters: ").Append(ClientVersionFilters).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ListClientVersionStatisticsReq);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ListClientVersionStatisticsReq input)
        {
            if (input == null) return false;
            if (this.ClientVersionFilters != input.ClientVersionFilters || (this.ClientVersionFilters != null && input.ClientVersionFilters != null && !this.ClientVersionFilters.SequenceEqual(input.ClientVersionFilters))) return false;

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
                if (this.ClientVersionFilters != null) hashCode = hashCode * 59 + this.ClientVersionFilters.GetHashCode();
                return hashCode;
            }
        }
    }
}
