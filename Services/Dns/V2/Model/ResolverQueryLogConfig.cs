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
    /// 
    /// </summary>
    public class ResolverQueryLogConfig 
    {

        /// <summary>
        /// **参数解释：** 解析器访问日志的ID，用于唯一标识解析器访问日志配置，可用于后续的查询、更新或删除操作。 **取值范围：** 不涉及。
        /// </summary>
        [JsonProperty("id", NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }

        /// <summary>
        /// **参数解释：** 日志组ID。用于在日志服务LTS中标识日志组，解析器访问日志存储在该日志组下。 **取值范围：** 不涉及。
        /// </summary>
        [JsonProperty("lts_group_id", NullValueHandling = NullValueHandling.Ignore)]
        public string LtsGroupId { get; set; }

        /// <summary>
        /// **参数解释：** 日志流ID。用于在日志服务LTS中标识日志流，解析器访问日志存储在该日志流下。 **取值范围：** 不涉及。
        /// </summary>
        [JsonProperty("lts_topic_id", NullValueHandling = NullValueHandling.Ignore)]
        public string LtsTopicId { get; set; }

        /// <summary>
        /// **参数解释：** 关联的VPC ID列表，返回已关联到此解析器访问日志配置的所有VPC ID。 该字段为字符串数组，每个元素为一个VPC ID。
        /// </summary>
        [JsonProperty("vpc_ids", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> VpcIds { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ResolverQueryLogConfig {\n");
            sb.Append("  id: ").Append(Id).Append("\n");
            sb.Append("  ltsGroupId: ").Append(LtsGroupId).Append("\n");
            sb.Append("  ltsTopicId: ").Append(LtsTopicId).Append("\n");
            sb.Append("  vpcIds: ").Append(VpcIds).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ResolverQueryLogConfig);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ResolverQueryLogConfig input)
        {
            if (input == null) return false;
            if (this.Id != input.Id || (this.Id != null && !this.Id.Equals(input.Id))) return false;
            if (this.LtsGroupId != input.LtsGroupId || (this.LtsGroupId != null && !this.LtsGroupId.Equals(input.LtsGroupId))) return false;
            if (this.LtsTopicId != input.LtsTopicId || (this.LtsTopicId != null && !this.LtsTopicId.Equals(input.LtsTopicId))) return false;
            if (this.VpcIds != input.VpcIds || (this.VpcIds != null && input.VpcIds != null && !this.VpcIds.SequenceEqual(input.VpcIds))) return false;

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
                if (this.Id != null) hashCode = hashCode * 59 + this.Id.GetHashCode();
                if (this.LtsGroupId != null) hashCode = hashCode * 59 + this.LtsGroupId.GetHashCode();
                if (this.LtsTopicId != null) hashCode = hashCode * 59 + this.LtsTopicId.GetHashCode();
                if (this.VpcIds != null) hashCode = hashCode * 59 + this.VpcIds.GetHashCode();
                return hashCode;
            }
        }
    }
}
