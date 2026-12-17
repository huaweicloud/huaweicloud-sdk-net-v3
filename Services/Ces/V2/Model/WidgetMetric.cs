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
    /// 
    /// </summary>
    public class WidgetMetric 
    {
        /// <summary>
        /// **参数解释**： 阈值线所在的Y轴位置。 **约束限制**： 当view的值为table或circular_bar时，不支持该参数。 **取值范围**： - left：左Y轴 - right：右Y轴 **默认取值**： 不涉及。 
        /// </summary>
        /// <value>**参数解释**： 阈值线所在的Y轴位置。 **约束限制**： 当view的值为table或circular_bar时，不支持该参数。 **取值范围**： - left：左Y轴 - right：右Y轴 **默认取值**： 不涉及。 </value>
        [JsonConverter(typeof(EnumClassConverter<YAxisPositionEnum>))]
        public class YAxisPositionEnum
        {
            /// <summary>
            /// Enum LEFT for value: left
            /// </summary>
            public static readonly YAxisPositionEnum LEFT = new YAxisPositionEnum("left");

            /// <summary>
            /// Enum RIGHT for value: right
            /// </summary>
            public static readonly YAxisPositionEnum RIGHT = new YAxisPositionEnum("right");

            private static readonly Dictionary<string, YAxisPositionEnum> StaticFields =
            new Dictionary<string, YAxisPositionEnum>()
            {
                { "left", LEFT },
                { "right", RIGHT },
            };

            private string _value;

            public YAxisPositionEnum()
            {

            }

            public YAxisPositionEnum(string value)
            {
                _value = value;
            }

            public static YAxisPositionEnum FromValue(string value)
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

                if (this.Equals(obj as YAxisPositionEnum))
                {
                    return true;
                }

                return false;
            }

            public bool Equals(YAxisPositionEnum obj)
            {
                if ((object)obj == null)
                {
                    return false;
                }
                return StringComparer.OrdinalIgnoreCase.Equals(this._value, obj.GetValue());
            }

            public static bool operator ==(YAxisPositionEnum a, YAxisPositionEnum b)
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

            public static bool operator !=(YAxisPositionEnum a, YAxisPositionEnum b)
            {
                return !(a == b);
            }
        }

        /// <summary>
        /// **参数解释**： 排序字段。 **约束限制**： 不涉及。 **取值范围**： - asc：正序 - desc：倒序 **默认取值**： 不涉及。 
        /// </summary>
        /// <value>**参数解释**： 排序字段。 **约束限制**： 不涉及。 **取值范围**： - asc：正序 - desc：倒序 **默认取值**： 不涉及。 </value>
        [JsonConverter(typeof(EnumClassConverter<OrderEnum>))]
        public class OrderEnum
        {
            /// <summary>
            /// Enum ASC for value: asc
            /// </summary>
            public static readonly OrderEnum ASC = new OrderEnum("asc");

            /// <summary>
            /// Enum DESC for value: desc
            /// </summary>
            public static readonly OrderEnum DESC = new OrderEnum("desc");

            private static readonly Dictionary<string, OrderEnum> StaticFields =
            new Dictionary<string, OrderEnum>()
            {
                { "asc", ASC },
                { "desc", DESC },
            };

            private string _value;

            public OrderEnum()
            {

            }

            public OrderEnum(string value)
            {
                _value = value;
            }

            public static OrderEnum FromValue(string value)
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

                if (this.Equals(obj as OrderEnum))
                {
                    return true;
                }

                return false;
            }

            public bool Equals(OrderEnum obj)
            {
                if ((object)obj == null)
                {
                    return false;
                }
                return StringComparer.OrdinalIgnoreCase.Equals(this._value, obj.GetValue());
            }

            public static bool operator ==(OrderEnum a, OrderEnum b)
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

            public static bool operator !=(OrderEnum a, OrderEnum b)
            {
                return !(a == b);
            }
        }


        /// <summary>
        /// **参数解释**： 查询服务的命名空间，各服务命名空间请参阅[[支持监控的服务列表](https://support.huaweicloud.com/api-ces/ces_03_0059.html)](tag:hc)[[支持监控的服务列表](https://support.huaweicloud.com/intl/zh-cn/api-ces/ces_03_0059.html)](tag:hk)[[支持监控的服务列表](https://support.huaweicloud.com/eu/en-us/api-ces/ces_03_0059.html)](tag:hws_eu)[[支持监控的服务列表](ces_03_0059.xml)](tag:ax,cmcc,ctc,dt,dt_test,hcso_dt,fcs,fcs_vm,mix,g42,hk_g42,hk_sbc,hk_tm,hk_vdf,hws_ocb,ocb,sbc,srg)。 **约束限制**： 不涉及。 **取值范围**： 格式为service.item，如SYS.ECS（弹性云服务器）；service和item必须是字符串，必须以字母开头，只能包含0-9/a-z/A-Z/_。字符串的长度必须在 3 到 32个字符之间。 **默认取值**： 不涉及。 
        /// </summary>
        [JsonProperty("namespace", NullValueHandling = NullValueHandling.Ignore)]
        public string Namespace { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("dimensions", NullValueHandling = NullValueHandling.Ignore)]
        public DimensionInfo Dimensions { get; set; }

        /// <summary>
        /// **参数解释**： 多个指标名称。 **约束限制**： 当view为table时，才能传该参数。 **取值范围**： 长度为1到1080个字符，只能选择同维度下多个指标，多个指标名称之间用逗号隔开。 **默认取值**： 不涉及。 
        /// </summary>
        [JsonProperty("metric_name", NullValueHandling = NullValueHandling.Ignore)]
        public string MetricName { get; set; }

        /// <summary>
        /// **参数解释**： 监控视图的指标别名列表。 **约束限制**： 当filter_type为specific_instances时，才允许传该参数。 包含的指标别名对象个数为0到200。 
        /// </summary>
        [JsonProperty("alias", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> Alias { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("extra_info", NullValueHandling = NullValueHandling.Ignore)]
        public ExtraInfo ExtraInfo { get; set; }

        /// <summary>
        /// **参数解释**： 阈值线所在的Y轴位置。 **约束限制**： 当view的值为table或circular_bar时，不支持该参数。 **取值范围**： - left：左Y轴 - right：右Y轴 **默认取值**： 不涉及。 
        /// </summary>
        [JsonProperty("y_axis_position", NullValueHandling = NullValueHandling.Ignore)]
        public YAxisPositionEnum YAxisPosition { get; set; }
        /// <summary>
        /// **参数解释**： 是否开启聚合。 **约束限制**： 当filter_type为all_instances或resource_groups时，该值必须为true。 当前仅以下region支持开启聚合： 华东-上海一、西南-贵阳一、华北-乌兰察布一、亚太-新加坡、华北-北京一、华北-北京四、华南-广州、华东-上海二、中国-香港。 **取值范围**： - true：表示开启聚合 - false：表示不开启聚合 **默认取值**： false 
        /// </summary>
        [JsonProperty("rollup_enable", NullValueHandling = NullValueHandling.Ignore)]
        public bool? RollupEnable { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("rollup_filter", NullValueHandling = NullValueHandling.Ignore)]
        public RollupFilter? RollupFilter { get; set; }

        /// <summary>
        /// **参数解释**： 聚合维度。 **约束限制**： 当rollup_enable为true时必填。 **取值范围**： 长度为1到32个字符，可以聚合到指标所属维度及指标所属维度的上层维度，当指标所在维度是一维时，可以聚合到用户维度。 **默认取值**： 不涉及。 
        /// </summary>
        [JsonProperty("rollup_dimension", NullValueHandling = NullValueHandling.Ignore)]
        public string RollupDimension { get; set; }

        /// <summary>
        /// **参数解释**： 是否展示同比（上周同一时间）数据。 **约束限制**： 不涉及。 **取值范围**： - true：展示 - false：不展示 **默认取值**： 不涉及。 
        /// </summary>
        [JsonProperty("last_week_compare_enable", NullValueHandling = NullValueHandling.Ignore)]
        public bool? LastWeekCompareEnable { get; set; }

        /// <summary>
        /// **参数解释**： 是否展示环比（昨天同一时间）数据。 **约束限制**： 不涉及。 **取值范围**： - true：展示 - false：不展示 **默认取值**： 不涉及。 
        /// </summary>
        [JsonProperty("yesterday_compare_enable", NullValueHandling = NullValueHandling.Ignore)]
        public bool? YesterdayCompareEnable { get; set; }

        /// <summary>
        /// **参数解释**： 维度名称。各服务资源的维度名称，请参阅具体云服务的文档。您可以直接从[[支持监控的服务列表](https://support.huaweicloud.com/api-ces/ces_03_0059.html)](tag:hc)[[支持监控的服务列表](https://support.huaweicloud.com/intl/zh-cn/api-ces/ces_03_0059.html)](tag:hk)[[支持监控的服务列表](https://support.huaweicloud.com/eu/en-us/api-ces/ces_03_0059.html)](tag:hws_eu)[[支持监控的服务列表](ces_03_0059.xml)](tag:ax,cmcc,ctc,dt,dt_test,hcso_dt,fcs,fcs_vm,mix,g42,hk_g42,hk_sbc,hk_tm,hk_vdf,hws_ocb,ocb,sbc,srg)页面导航至相应文档 **约束限制**： 不涉及。 **取值范围**： 必须以字母开头，只能包含0-9/a-z/A-Z/_/-，多维度用\&quot;,\&quot;分隔，每个维度的最大长度为32。总长度为1到131个字符。目前最大支持4个维度。举例：单维度场景：instance_id；多维度场景：instance_id,disk。 **默认取值**： 不涉及。 
        /// </summary>
        [JsonProperty("metric_dimension", NullValueHandling = NullValueHandling.Ignore)]
        public string MetricDimension { get; set; }

        /// <summary>
        /// **参数解释**： 展示数据数量。 **约束限制**： 不涉及。 **取值范围**： 最小值为1，最大值为200。 **默认取值**： 不涉及。 
        /// </summary>
        [JsonProperty("top_num", NullValueHandling = NullValueHandling.Ignore)]
        public int? TopNum { get; set; }

        /// <summary>
        /// **参数解释**： 单位。 **约束限制**： 不涉及。 **取值范围**： 长度为0到32个字符。 **默认取值**： 不涉及。 
        /// </summary>
        [JsonProperty("unit", NullValueHandling = NullValueHandling.Ignore)]
        public string Unit { get; set; }

        /// <summary>
        /// **参数解释**： 排序字段。 **约束限制**： 不涉及。 **取值范围**： - asc：正序 - desc：倒序 **默认取值**： 不涉及。 
        /// </summary>
        [JsonProperty("order", NullValueHandling = NullValueHandling.Ignore)]
        public OrderEnum Order { get; set; }
        /// <summary>
        /// **参数解释**： 资源的监控指标名称，必须以字母开头，只能包含0-9/a-z/A-Z/_，字符长度最短为1，最大为64；如：弹性云服务器中的监控指标cpu_util，表示弹性服务器的CPU使用率；文档数据库中的指标mongo001_command_ps，表示command执行频率；各服务资源的指标名称，请参阅具体云服务的文档。您可以直接从[[支持监控的服务列表](https://support.huaweicloud.com/api-ces/ces_03_0059.html)](tag:hc)[[支持监控的服务列表](https://support.huaweicloud.com/intl/zh-cn/api-ces/ces_03_0059.html)](tag:hk)[[支持监控的服务列表](https://support.huaweicloud.com/eu/en-us/api-ces/ces_03_0059.html)](tag:hws_eu)[[支持监控的服务列表](ces_03_0059.xml)](tag:ax,cmcc,ctc,dt,dt_test,hcso_dt,fcs,fcs_vm,mix,g42,hk_g42,hk_sbc,hk_tm,hk_vdf,hws_ocb,ocb,sbc,srg)页面导航至相应文档。 **约束限制**： 当view为table时，才能传该参数。 **取值范围**： 长度为1到96个字符。 **默认取值**： 不涉及。 
        /// </summary>
        [JsonProperty("topn_metric_name", NullValueHandling = NullValueHandling.Ignore)]
        public string TopnMetricName { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class WidgetMetric {\n");
            sb.Append("  Namespace: ").Append(Namespace).Append("\n");
            sb.Append("  dimensions: ").Append(Dimensions).Append("\n");
            sb.Append("  metricName: ").Append(MetricName).Append("\n");
            sb.Append("  alias: ").Append(Alias).Append("\n");
            sb.Append("  extraInfo: ").Append(ExtraInfo).Append("\n");
            sb.Append("  yAxisPosition: ").Append(YAxisPosition).Append("\n");
            sb.Append("  rollupEnable: ").Append(RollupEnable).Append("\n");
            sb.Append("  rollupFilter: ").Append(RollupFilter).Append("\n");
            sb.Append("  rollupDimension: ").Append(RollupDimension).Append("\n");
            sb.Append("  lastWeekCompareEnable: ").Append(LastWeekCompareEnable).Append("\n");
            sb.Append("  yesterdayCompareEnable: ").Append(YesterdayCompareEnable).Append("\n");
            sb.Append("  metricDimension: ").Append(MetricDimension).Append("\n");
            sb.Append("  topNum: ").Append(TopNum).Append("\n");
            sb.Append("  unit: ").Append(Unit).Append("\n");
            sb.Append("  order: ").Append(Order).Append("\n");
            sb.Append("  topnMetricName: ").Append(TopnMetricName).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as WidgetMetric);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(WidgetMetric input)
        {
            if (input == null) return false;
            if (this.Namespace != input.Namespace || (this.Namespace != null && !this.Namespace.Equals(input.Namespace))) return false;
            if (this.Dimensions != input.Dimensions || (this.Dimensions != null && !this.Dimensions.Equals(input.Dimensions))) return false;
            if (this.MetricName != input.MetricName || (this.MetricName != null && !this.MetricName.Equals(input.MetricName))) return false;
            if (this.Alias != input.Alias || (this.Alias != null && input.Alias != null && !this.Alias.SequenceEqual(input.Alias))) return false;
            if (this.ExtraInfo != input.ExtraInfo || (this.ExtraInfo != null && !this.ExtraInfo.Equals(input.ExtraInfo))) return false;
            if (this.YAxisPosition != input.YAxisPosition) return false;
            if (this.RollupEnable != input.RollupEnable || (this.RollupEnable != null && !this.RollupEnable.Equals(input.RollupEnable))) return false;
            if (this.RollupFilter != input.RollupFilter || (this.RollupFilter != null && !this.RollupFilter.Equals(input.RollupFilter))) return false;
            if (this.RollupDimension != input.RollupDimension || (this.RollupDimension != null && !this.RollupDimension.Equals(input.RollupDimension))) return false;
            if (this.LastWeekCompareEnable != input.LastWeekCompareEnable || (this.LastWeekCompareEnable != null && !this.LastWeekCompareEnable.Equals(input.LastWeekCompareEnable))) return false;
            if (this.YesterdayCompareEnable != input.YesterdayCompareEnable || (this.YesterdayCompareEnable != null && !this.YesterdayCompareEnable.Equals(input.YesterdayCompareEnable))) return false;
            if (this.MetricDimension != input.MetricDimension || (this.MetricDimension != null && !this.MetricDimension.Equals(input.MetricDimension))) return false;
            if (this.TopNum != input.TopNum || (this.TopNum != null && !this.TopNum.Equals(input.TopNum))) return false;
            if (this.Unit != input.Unit || (this.Unit != null && !this.Unit.Equals(input.Unit))) return false;
            if (this.Order != input.Order) return false;
            if (this.TopnMetricName != input.TopnMetricName || (this.TopnMetricName != null && !this.TopnMetricName.Equals(input.TopnMetricName))) return false;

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
                if (this.Namespace != null) hashCode = hashCode * 59 + this.Namespace.GetHashCode();
                if (this.Dimensions != null) hashCode = hashCode * 59 + this.Dimensions.GetHashCode();
                if (this.MetricName != null) hashCode = hashCode * 59 + this.MetricName.GetHashCode();
                if (this.Alias != null) hashCode = hashCode * 59 + this.Alias.GetHashCode();
                if (this.ExtraInfo != null) hashCode = hashCode * 59 + this.ExtraInfo.GetHashCode();
                hashCode = hashCode * 59 + this.YAxisPosition.GetHashCode();
                if (this.RollupEnable != null) hashCode = hashCode * 59 + this.RollupEnable.GetHashCode();
                if (this.RollupFilter != null) hashCode = hashCode * 59 + this.RollupFilter.GetHashCode();
                if (this.RollupDimension != null) hashCode = hashCode * 59 + this.RollupDimension.GetHashCode();
                if (this.LastWeekCompareEnable != null) hashCode = hashCode * 59 + this.LastWeekCompareEnable.GetHashCode();
                if (this.YesterdayCompareEnable != null) hashCode = hashCode * 59 + this.YesterdayCompareEnable.GetHashCode();
                if (this.MetricDimension != null) hashCode = hashCode * 59 + this.MetricDimension.GetHashCode();
                if (this.TopNum != null) hashCode = hashCode * 59 + this.TopNum.GetHashCode();
                if (this.Unit != null) hashCode = hashCode * 59 + this.Unit.GetHashCode();
                hashCode = hashCode * 59 + this.Order.GetHashCode();
                if (this.TopnMetricName != null) hashCode = hashCode * 59 + this.TopnMetricName.GetHashCode();
                return hashCode;
            }
        }
    }
}
