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
    /// 
    /// </summary>
    public class CreateInstanceRequestBody 
    {

        /// <summary>
        /// ip类型：0-IPV4,1-IPV6。当resource_region为asia_pacific时，ip_type仅支持0-IPV4。
        /// </summary>
        [JsonProperty("ip_type", NullValueHandling = NullValueHandling.Ignore)]
        public int? IpType { get; set; }

        /// <summary>
        /// 资源区域：north_china-华北、east_china-华东、asia_pacific-亚太。
        /// </summary>
        [JsonProperty("resource_region", NullValueHandling = NullValueHandling.Ignore)]
        public string ResourceRegion { get; set; }

        /// <summary>
        /// 保底带宽。当resource_region为north_china、east_china时，basic_bandwidth不可为空；当resource_region为asia_pacific时，basic_bandwidth必须为空。
        /// </summary>
        [JsonProperty("basic_bandwidth", NullValueHandling = NullValueHandling.Ignore)]
        public int? BasicBandwidth { get; set; }

        /// <summary>
        /// 弹性带宽。当resource_region为north_china、east_china时，elastic_bandwidth不可为空；当resource_region为asia_pacific时，elastic_bandwidth必须为空。
        /// </summary>
        [JsonProperty("elastic_bandwidth", NullValueHandling = NullValueHandling.Ignore)]
        public int? ElasticBandwidth { get; set; }

        /// <summary>
        /// 防护套餐：basic-保险防护，unlimited-无限防护。当resource_region为asia_pacific时，protection_package不可为空，当resource_region不为asia_pacific时，protection_package必须为空。
        /// </summary>
        [JsonProperty("protection_package", NullValueHandling = NullValueHandling.Ignore)]
        public string ProtectionPackage { get; set; }

        /// <summary>
        /// 实例接入类型：0-网站类，1-IP接入。
        /// </summary>
        [JsonProperty("instance_access_type", NullValueHandling = NullValueHandling.Ignore)]
        public string InstanceAccessType { get; set; }

        /// <summary>
        /// 防护域名数，步长为5。当instance_access_type为1-IP接入时，protected_domain必须为空，当instance_access_type为0-网站类时，protected_domain不可为空；当resource_region为north_china、east_china时，protected_domain取值范围[50,500]，当resource_region为asia_pacific时，protected_domain取值范围[10,200]。
        /// </summary>
        [JsonProperty("protected_domain", NullValueHandling = NullValueHandling.Ignore)]
        public int? ProtectedDomain { get; set; }

        /// <summary>
        /// 转发规则数，步长为5。当instance_access_type为1-IP接入时，forwarding_rule不可为空，当instance_access_type为0-网站类时，forwarding_rule必须为空；当resource_region为north_china、east_china时，forwarding_rule取值范围[50,500]，当resource_region为asia_pacific时，forwarding_rule取值范围[5,200]。
        /// </summary>
        [JsonProperty("forwarding_rule", NullValueHandling = NullValueHandling.Ignore)]
        public int? ForwardingRule { get; set; }

        /// <summary>
        /// 业务qps。当instance_access_type为1-IP接入时，basic_qps必须为空，当instance_access_type为0-网站类时，basic_qps不可为空；当resource_region为north_china、east_china时，basic_qps取值范围[3000,100000]，当resource_region为asia_pacific时，basic_qps取值范围[1000,100000]。
        /// </summary>
        [JsonProperty("basic_qps", NullValueHandling = NullValueHandling.Ignore)]
        public int? BasicQps { get; set; }

        /// <summary>
        /// 订购时长, 月：1,2,3,4,5,6,7,8,9个月，年：1年。
        /// </summary>
        [JsonProperty("duration", NullValueHandling = NullValueHandling.Ignore)]
        public int? Duration { get; set; }

        /// <summary>
        /// 购买数量。
        /// </summary>
        [JsonProperty("amount", NullValueHandling = NullValueHandling.Ignore)]
        public int? Amount { get; set; }

        /// <summary>
        /// 实例名称。一次创建多个实例时，系统会自动在实例名后增加后缀，例如：CAD-0001。
        /// </summary>
        [JsonProperty("instance_name", NullValueHandling = NullValueHandling.Ignore)]
        public string InstanceName { get; set; }

        /// <summary>
        /// 业务带宽。
        /// </summary>
        [JsonProperty("service_bandwidth", NullValueHandling = NullValueHandling.Ignore)]
        public int? ServiceBandwidth { get; set; }

        /// <summary>
        /// 订购周期类型：2：月；3：年。
        /// </summary>
        [JsonProperty("period_type", NullValueHandling = NullValueHandling.Ignore)]
        public int? PeriodType { get; set; }

        /// <summary>
        /// 企业项目id。
        /// </summary>
        [JsonProperty("enterprise_project_id", NullValueHandling = NullValueHandling.Ignore)]
        public string EnterpriseProjectId { get; set; }

        /// <summary>
        /// 弹性业务带宽类型, 置空表示不开启，2-日95，3-月95。当resource_region为north_china、east_china时，仅支持月95。
        /// </summary>
        [JsonProperty("elastic_service_bandwidth_type", NullValueHandling = NullValueHandling.Ignore)]
        public int? ElasticServiceBandwidthType { get; set; }

        /// <summary>
        /// 弹性业务带宽增加值
        /// </summary>
        [JsonProperty("elastic_service_bandwidth", NullValueHandling = NullValueHandling.Ignore)]
        public int? ElasticServiceBandwidth { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CreateInstanceRequestBody {\n");
            sb.Append("  ipType: ").Append(IpType).Append("\n");
            sb.Append("  resourceRegion: ").Append(ResourceRegion).Append("\n");
            sb.Append("  basicBandwidth: ").Append(BasicBandwidth).Append("\n");
            sb.Append("  elasticBandwidth: ").Append(ElasticBandwidth).Append("\n");
            sb.Append("  protectionPackage: ").Append(ProtectionPackage).Append("\n");
            sb.Append("  instanceAccessType: ").Append(InstanceAccessType).Append("\n");
            sb.Append("  protectedDomain: ").Append(ProtectedDomain).Append("\n");
            sb.Append("  forwardingRule: ").Append(ForwardingRule).Append("\n");
            sb.Append("  basicQps: ").Append(BasicQps).Append("\n");
            sb.Append("  duration: ").Append(Duration).Append("\n");
            sb.Append("  amount: ").Append(Amount).Append("\n");
            sb.Append("  instanceName: ").Append(InstanceName).Append("\n");
            sb.Append("  serviceBandwidth: ").Append(ServiceBandwidth).Append("\n");
            sb.Append("  periodType: ").Append(PeriodType).Append("\n");
            sb.Append("  enterpriseProjectId: ").Append(EnterpriseProjectId).Append("\n");
            sb.Append("  elasticServiceBandwidthType: ").Append(ElasticServiceBandwidthType).Append("\n");
            sb.Append("  elasticServiceBandwidth: ").Append(ElasticServiceBandwidth).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as CreateInstanceRequestBody);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(CreateInstanceRequestBody input)
        {
            if (input == null) return false;
            if (this.IpType != input.IpType || (this.IpType != null && !this.IpType.Equals(input.IpType))) return false;
            if (this.ResourceRegion != input.ResourceRegion || (this.ResourceRegion != null && !this.ResourceRegion.Equals(input.ResourceRegion))) return false;
            if (this.BasicBandwidth != input.BasicBandwidth || (this.BasicBandwidth != null && !this.BasicBandwidth.Equals(input.BasicBandwidth))) return false;
            if (this.ElasticBandwidth != input.ElasticBandwidth || (this.ElasticBandwidth != null && !this.ElasticBandwidth.Equals(input.ElasticBandwidth))) return false;
            if (this.ProtectionPackage != input.ProtectionPackage || (this.ProtectionPackage != null && !this.ProtectionPackage.Equals(input.ProtectionPackage))) return false;
            if (this.InstanceAccessType != input.InstanceAccessType || (this.InstanceAccessType != null && !this.InstanceAccessType.Equals(input.InstanceAccessType))) return false;
            if (this.ProtectedDomain != input.ProtectedDomain || (this.ProtectedDomain != null && !this.ProtectedDomain.Equals(input.ProtectedDomain))) return false;
            if (this.ForwardingRule != input.ForwardingRule || (this.ForwardingRule != null && !this.ForwardingRule.Equals(input.ForwardingRule))) return false;
            if (this.BasicQps != input.BasicQps || (this.BasicQps != null && !this.BasicQps.Equals(input.BasicQps))) return false;
            if (this.Duration != input.Duration || (this.Duration != null && !this.Duration.Equals(input.Duration))) return false;
            if (this.Amount != input.Amount || (this.Amount != null && !this.Amount.Equals(input.Amount))) return false;
            if (this.InstanceName != input.InstanceName || (this.InstanceName != null && !this.InstanceName.Equals(input.InstanceName))) return false;
            if (this.ServiceBandwidth != input.ServiceBandwidth || (this.ServiceBandwidth != null && !this.ServiceBandwidth.Equals(input.ServiceBandwidth))) return false;
            if (this.PeriodType != input.PeriodType || (this.PeriodType != null && !this.PeriodType.Equals(input.PeriodType))) return false;
            if (this.EnterpriseProjectId != input.EnterpriseProjectId || (this.EnterpriseProjectId != null && !this.EnterpriseProjectId.Equals(input.EnterpriseProjectId))) return false;
            if (this.ElasticServiceBandwidthType != input.ElasticServiceBandwidthType || (this.ElasticServiceBandwidthType != null && !this.ElasticServiceBandwidthType.Equals(input.ElasticServiceBandwidthType))) return false;
            if (this.ElasticServiceBandwidth != input.ElasticServiceBandwidth || (this.ElasticServiceBandwidth != null && !this.ElasticServiceBandwidth.Equals(input.ElasticServiceBandwidth))) return false;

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
                if (this.IpType != null) hashCode = hashCode * 59 + this.IpType.GetHashCode();
                if (this.ResourceRegion != null) hashCode = hashCode * 59 + this.ResourceRegion.GetHashCode();
                if (this.BasicBandwidth != null) hashCode = hashCode * 59 + this.BasicBandwidth.GetHashCode();
                if (this.ElasticBandwidth != null) hashCode = hashCode * 59 + this.ElasticBandwidth.GetHashCode();
                if (this.ProtectionPackage != null) hashCode = hashCode * 59 + this.ProtectionPackage.GetHashCode();
                if (this.InstanceAccessType != null) hashCode = hashCode * 59 + this.InstanceAccessType.GetHashCode();
                if (this.ProtectedDomain != null) hashCode = hashCode * 59 + this.ProtectedDomain.GetHashCode();
                if (this.ForwardingRule != null) hashCode = hashCode * 59 + this.ForwardingRule.GetHashCode();
                if (this.BasicQps != null) hashCode = hashCode * 59 + this.BasicQps.GetHashCode();
                if (this.Duration != null) hashCode = hashCode * 59 + this.Duration.GetHashCode();
                if (this.Amount != null) hashCode = hashCode * 59 + this.Amount.GetHashCode();
                if (this.InstanceName != null) hashCode = hashCode * 59 + this.InstanceName.GetHashCode();
                if (this.ServiceBandwidth != null) hashCode = hashCode * 59 + this.ServiceBandwidth.GetHashCode();
                if (this.PeriodType != null) hashCode = hashCode * 59 + this.PeriodType.GetHashCode();
                if (this.EnterpriseProjectId != null) hashCode = hashCode * 59 + this.EnterpriseProjectId.GetHashCode();
                if (this.ElasticServiceBandwidthType != null) hashCode = hashCode * 59 + this.ElasticServiceBandwidthType.GetHashCode();
                if (this.ElasticServiceBandwidth != null) hashCode = hashCode * 59 + this.ElasticServiceBandwidth.GetHashCode();
                return hashCode;
            }
        }
    }
}
