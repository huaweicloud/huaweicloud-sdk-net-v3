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
    /// Request Object
    /// </summary>
    public class ListSimpleTopNDimsRequest 
    {
        /// <summary>
        /// **参数解释**： 命名空间。 **约束限制**： 不涉及 **取值范围**： - SYS.NAT：NAT网关 - SYS.DCAAS：云专线 **默认取值**： 不涉及 
        /// </summary>
        /// <value>**参数解释**： 命名空间。 **约束限制**： 不涉及 **取值范围**： - SYS.NAT：NAT网关 - SYS.DCAAS：云专线 **默认取值**： 不涉及 </value>
        [JsonConverter(typeof(EnumClassConverter<NamespaceEnum>))]
        public class NamespaceEnum
        {
            /// <summary>
            /// Enum SYS_NAT for value: SYS.NAT
            /// </summary>
            public static readonly NamespaceEnum SYS_NAT = new NamespaceEnum("SYS.NAT");

            /// <summary>
            /// Enum SYS_DCAAS for value: SYS.DCAAS
            /// </summary>
            public static readonly NamespaceEnum SYS_DCAAS = new NamespaceEnum("SYS.DCAAS");

            private static readonly Dictionary<string, NamespaceEnum> StaticFields =
            new Dictionary<string, NamespaceEnum>()
            {
                { "SYS.NAT", SYS_NAT },
                { "SYS.DCAAS", SYS_DCAAS },
            };

            private string _value;

            public NamespaceEnum()
            {

            }

            public NamespaceEnum(string value)
            {
                _value = value;
            }

            public static NamespaceEnum FromValue(string value)
            {
                if(value == null){
                    return null;
                }

                if (StaticFields.ContainsKey(value))
                {
                    return StaticFields[value];
                }

                return null;
            }

            public string GetValue()
            {
                return _value;
            }

            public override string ToString()
            {
                return $"{_value}";
            }

            public override int GetHashCode()
            {
                return this._value.GetHashCode();
            }

            public override bool Equals(object obj)
            {
                if (obj == null)
                {
                    return false;
                }

                if (ReferenceEquals(this, obj))
                {
                    return true;
                }

                if (this.Equals(obj as NamespaceEnum))
                {
                    return true;
                }

                return false;
            }

            public bool Equals(NamespaceEnum obj)
            {
                if ((object)obj == null)
                {
                    return false;
                }
                return StringComparer.OrdinalIgnoreCase.Equals(this._value, obj.GetValue());
            }

            public static bool operator ==(NamespaceEnum a, NamespaceEnum b)
            {
                if (ReferenceEquals(a, b))
                {
                    return true;
                }

                if ((object)a == null)
                {
                    return false;
                }

                return a.Equals(b);
            }

            public static bool operator !=(NamespaceEnum a, NamespaceEnum b)
            {
                return !(a == b);
            }
        }


        /// <summary>
        /// **参数解释**： 命名空间。 **约束限制**： 不涉及 **取值范围**： - SYS.NAT：NAT网关 - SYS.DCAAS：云专线 **默认取值**： 不涉及 
        /// </summary>
        [SDKProperty("namespace", IsQuery = true)]
        [JsonProperty("namespace", NullValueHandling = NullValueHandling.Ignore)]
        public NamespaceEnum Namespace { get; set; }
        /// <summary>
        /// **参数解释**： 资源的监控指标ID。 NAT网关指标ID请参见：[[NAT网关监控指标说明](https://support.huaweicloud.com/usermanual-natgateway/nat_ces_0002.html)](tag:hc)[[NAT网关监控指标说明](https://support.huaweicloud.com/intl/zh-cn/usermanual-natgateway/nat_ces_0002.html)](tag:hk)[《NAT网关用户指南》中“NAT网关监控指标说明”章节](tag:ax)。 云专线的指标ID请参见：[[支持的基础监控指标](https://support.huaweicloud.com/usermanual-dc/dc_04_0802.html)](tag:hc)[[支持的基础监控指标](https://support.huaweicloud.com/intl/zh-cn/usermanual-dc/dc_04_0802.html)](tag:hk)[《云专线用户指南》中“支持的基础监控指标”章节](tag:ax)。 **约束限制**： 不涉及 **取值范围**： NAT网关与云专线支持的指标ID。 **默认取值**： 不涉及 
        /// </summary>
        [SDKProperty("metric_name", IsQuery = true)]
        [JsonProperty("metric_name", NullValueHandling = NullValueHandling.Ignore)]
        public string MetricName { get; set; }

        /// <summary>
        /// **参数解释**： 资源所属维度，多维度逗号分隔，格式为dimName1:dimValue1,dimName2:dimValue2, 如nat_gateway_id:6f3c6f91-4b24-4e1b-b7d1-a94ac1cb011d。 NAT网关支持的维度请参见：[[NAT网关监控指标说明](https://support.huaweicloud.com/usermanual-natgateway/nat_ces_0002.html)](tag:hc)[[NAT网关监控指标说明](https://support.huaweicloud.com/intl/zh-cn/usermanual-natgateway/nat_ces_0002.html)](tag:hk)[《NAT网关用户指南》中“NAT网关监控指标说明”章节](tag:ax) 云专线支持的维度请参见：[[支持的基础监控指标](https://support.huaweicloud.com/usermanual-dc/dc_04_0802.html)](tag:hc)[[支持的基础监控指标](https://support.huaweicloud.com/intl/zh-cn/usermanual-dc/dc_04_0802.html)](tag:hk)[《云专线用户指南》中“支持的基础监控指标”章节](tag:ax) **约束限制**： 不涉及 **取值范围**： NAT网关和云专线支持的维度。 **默认取值**： 不涉及 
        /// </summary>
        [SDKProperty("filter_dims", IsQuery = true)]
        [JsonProperty("filter_dims", NullValueHandling = NullValueHandling.Ignore)]
        public string FilterDims { get; set; }

        /// <summary>
        /// **参数解释**： 查询TopN数据的时间点，UNIX时间戳，单位毫秒，示例：1785837834807。  **约束限制**： 不涉及 **取值范围**： 毫秒级时间戳，范围为0到9999999999999的字符串。 **默认取值**： 不涉及 
        /// </summary>
        [SDKProperty("timestamp", IsQuery = true)]
        [JsonProperty("timestamp", NullValueHandling = NullValueHandling.Ignore)]
        public string Timestamp { get; set; }

        /// <summary>
        /// **参数解释**： top排序值。 **约束限制**： 不涉及 **取值范围**： 1到200 **默认取值**： 200 
        /// </summary>
        [SDKProperty("top_n", IsQuery = true)]
        [JsonProperty("top_n", NullValueHandling = NullValueHandling.Ignore)]
        public int? TopN { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ListSimpleTopNDimsRequest {\n");
            sb.Append("  Namespace: ").Append(Namespace).Append("\n");
            sb.Append("  metricName: ").Append(MetricName).Append("\n");
            sb.Append("  filterDims: ").Append(FilterDims).Append("\n");
            sb.Append("  timestamp: ").Append(Timestamp).Append("\n");
            sb.Append("  topN: ").Append(TopN).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ListSimpleTopNDimsRequest);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ListSimpleTopNDimsRequest input)
        {
            if (input == null) return false;
            if (this.Namespace != input.Namespace) return false;
            if (this.MetricName != input.MetricName || (this.MetricName != null && !this.MetricName.Equals(input.MetricName))) return false;
            if (this.FilterDims != input.FilterDims || (this.FilterDims != null && !this.FilterDims.Equals(input.FilterDims))) return false;
            if (this.Timestamp != input.Timestamp || (this.Timestamp != null && !this.Timestamp.Equals(input.Timestamp))) return false;
            if (this.TopN != input.TopN || (this.TopN != null && !this.TopN.Equals(input.TopN))) return false;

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
                hashCode = hashCode * 59 + this.Namespace.GetHashCode();
                if (this.MetricName != null) hashCode = hashCode * 59 + this.MetricName.GetHashCode();
                if (this.FilterDims != null) hashCode = hashCode * 59 + this.FilterDims.GetHashCode();
                if (this.Timestamp != null) hashCode = hashCode * 59 + this.Timestamp.GetHashCode();
                if (this.TopN != null) hashCode = hashCode * 59 + this.TopN.GetHashCode();
                return hashCode;
            }
        }
    }
}
