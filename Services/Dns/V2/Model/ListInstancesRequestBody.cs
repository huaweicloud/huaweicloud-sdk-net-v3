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
    /// **参数解释：** 查询资源实例请求，包含维度名称、资源ID列表及标签过滤条件。 **约束限制：** 不涉及。
    /// </summary>
    public class ListInstancesRequestBody 
    {

        /// <summary>
        /// **参数解释：** DNS批量查询接口支持查询的维度。 该字段为字符串数组，每个元素为一个维度名称，用于按维度筛选监控实例。支持的维度取值： - dns_public_zone_id：公网域名ID - dns_public_recordset_id：公网记录集ID，需与dns_public_zone_id组合使用 - dns_private_zone_id：内网域名ID - vpc_id：VPC ID，需与dns_private_zone_id组合使用  **约束限制：** 不涉及。
        /// </summary>
        [JsonProperty("dim_name", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> DimName { get; set; }

        /// <summary>
        /// **参数解释：** DNS上报的资源ID列表。二维数组，外层数组每个元素为一个资源ID组合，内层子数组的元素顺序与dim_name中的维度顺序一一对应。 获取方式：通过查询公网域名列表（ListPublicZones）或内网域名列表（ListPrivateZones）接口获取。 **约束限制：** 当dim_name为组合维度（如dns_public_zone_id与dns_public_recordset_id）时，每个内层子数组需按dim_name的维度顺序提供对应数量的ID。
        /// </summary>
        [JsonProperty("ids", NullValueHandling = NullValueHandling.Ignore)]
        public List<List<string>> Ids { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ListInstancesRequestBody {\n");
            sb.Append("  dimName: ").Append(DimName).Append("\n");
            sb.Append("  ids: ").Append(Ids).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ListInstancesRequestBody);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ListInstancesRequestBody input)
        {
            if (input == null) return false;
            if (this.DimName != input.DimName || (this.DimName != null && input.DimName != null && !this.DimName.SequenceEqual(input.DimName))) return false;
            if (this.Ids != input.Ids || (this.Ids != null && input.Ids != null && !this.Ids.SequenceEqual(input.Ids))) return false;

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
                if (this.DimName != null) hashCode = hashCode * 59 + this.DimName.GetHashCode();
                if (this.Ids != null) hashCode = hashCode * 59 + this.Ids.GetHashCode();
                return hashCode;
            }
        }
    }
}
