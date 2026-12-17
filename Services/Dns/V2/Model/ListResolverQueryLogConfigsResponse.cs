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
    /// Response Object
    /// </summary>
    public class ListResolverQueryLogConfigsResponse : SdkResponse
    {

        /// <summary>
        /// **参数解释：** 解析器访问日志列表。 该字段为数组，每个元素包含日志配置ID、LTS日志组ID及日志主题ID等。
        /// </summary>
        [JsonProperty("resolver_query_log_configs", NullValueHandling = NullValueHandling.Ignore)]
        public List<ResolverQueryLogConfig> ResolverQueryLogConfigs { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("page_info", NullValueHandling = NullValueHandling.Ignore)]
        public PageInfo PageInfo { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ListResolverQueryLogConfigsResponse {\n");
            sb.Append("  resolverQueryLogConfigs: ").Append(ResolverQueryLogConfigs).Append("\n");
            sb.Append("  pageInfo: ").Append(PageInfo).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ListResolverQueryLogConfigsResponse);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ListResolverQueryLogConfigsResponse input)
        {
            if (input == null) return false;
            if (this.ResolverQueryLogConfigs != input.ResolverQueryLogConfigs || (this.ResolverQueryLogConfigs != null && input.ResolverQueryLogConfigs != null && !this.ResolverQueryLogConfigs.SequenceEqual(input.ResolverQueryLogConfigs))) return false;
            if (this.PageInfo != input.PageInfo || (this.PageInfo != null && !this.PageInfo.Equals(input.PageInfo))) return false;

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
                if (this.ResolverQueryLogConfigs != null) hashCode = hashCode * 59 + this.ResolverQueryLogConfigs.GetHashCode();
                if (this.PageInfo != null) hashCode = hashCode * 59 + this.PageInfo.GetHashCode();
                return hashCode;
            }
        }
    }
}
