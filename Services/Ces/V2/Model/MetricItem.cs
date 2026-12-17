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
    /// **参数解释**： 云服务指标列表条目，包含云服务指标的详细信息。 
    /// </summary>
    public class MetricItem 
    {

        /// <summary>
        /// **参数解释**： 云服务命名空间。 **取值范围**： 字符串类型，长度为3-32个字符。 
        /// </summary>
        [JsonProperty("namespace", NullValueHandling = NullValueHandling.Ignore)]
        public string Namespace { get; set; }

        /// <summary>
        /// **参数解释**： 云服务命名空间国际化词条。 **取值范围**： 字符串类型，长度为1-128个字符。 
        /// </summary>
        [JsonProperty("namespace_label", NullValueHandling = NullValueHandling.Ignore)]
        public string NamespaceLabel { get; set; }

        /// <summary>
        /// **参数解释**： 维度名：多维度场景时,维度名之间逗号分隔，例如：\&quot;instance_id,node_id\&quot;。 **取值范围**： 字符串类型，长度为1-131个字符。 
        /// </summary>
        [JsonProperty("dim_name", NullValueHandling = NullValueHandling.Ignore)]
        public string DimName { get; set; }

        /// <summary>
        /// **参数解释**： 维度名国际化词条。 **取值范围**： 字符串类型，长度为1-515个字符。 
        /// </summary>
        [JsonProperty("dim_name_label", NullValueHandling = NullValueHandling.Ignore)]
        public string DimNameLabel { get; set; }

        /// <summary>
        /// **参数解释**： 系统指标名。 **取值范围**： 字符串类型，长度为1-96个字符。 
        /// </summary>
        [JsonProperty("metric_name", NullValueHandling = NullValueHandling.Ignore)]
        public string MetricName { get; set; }

        /// <summary>
        /// **参数解释**： 系统指标名国际化词条。 **取值范围**： 字符串类型，长度为1-128个字符。 
        /// </summary>
        [JsonProperty("metric_name_label", NullValueHandling = NullValueHandling.Ignore)]
        public string MetricNameLabel { get; set; }

        /// <summary>
        /// **参数解释**： 系统指标名国际化描述词条。 **取值范围**： 字符串类型，长度为1-512个字符。 
        /// </summary>
        [JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
        public string Description { get; set; }

        /// <summary>
        /// **参数解释**： 指标上周周期，单位：秒。 **取值范围**： - 5: 5秒 - 10: 10秒 - 30: 30秒 - 60: 60秒 - 240: 240秒 - 300: 300秒 - 600: 600秒 - 900: 900秒 - 1800: 1800秒 
        /// </summary>
        [JsonProperty("period", NullValueHandling = NullValueHandling.Ignore)]
        public int? Period { get; set; }

        /// <summary>
        /// **参数解释**： 指标单位。 **取值范围**： 字符串类型，长度为0-64个字符。 
        /// </summary>
        [JsonProperty("unit", NullValueHandling = NullValueHandling.Ignore)]
        public string Unit { get; set; }

        /// <summary>
        /// **参数解释**  控制指标是否连续上报。true 表示云服务按照配置的周期连续上报监控指标；false 表示云服务非连续周期上报指标。影响监控图表连续性与告警的实时性。  **取值范围**  - true：按上报周期持续上报指标  - false：非周期上报指标 
        /// </summary>
        [JsonProperty("is_report_continuously", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsReportContinuously { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class MetricItem {\n");
            sb.Append("  Namespace: ").Append(Namespace).Append("\n");
            sb.Append("  namespaceLabel: ").Append(NamespaceLabel).Append("\n");
            sb.Append("  dimName: ").Append(DimName).Append("\n");
            sb.Append("  dimNameLabel: ").Append(DimNameLabel).Append("\n");
            sb.Append("  metricName: ").Append(MetricName).Append("\n");
            sb.Append("  metricNameLabel: ").Append(MetricNameLabel).Append("\n");
            sb.Append("  description: ").Append(Description).Append("\n");
            sb.Append("  period: ").Append(Period).Append("\n");
            sb.Append("  unit: ").Append(Unit).Append("\n");
            sb.Append("  isReportContinuously: ").Append(IsReportContinuously).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as MetricItem);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(MetricItem input)
        {
            if (input == null) return false;
            if (this.Namespace != input.Namespace || (this.Namespace != null && !this.Namespace.Equals(input.Namespace))) return false;
            if (this.NamespaceLabel != input.NamespaceLabel || (this.NamespaceLabel != null && !this.NamespaceLabel.Equals(input.NamespaceLabel))) return false;
            if (this.DimName != input.DimName || (this.DimName != null && !this.DimName.Equals(input.DimName))) return false;
            if (this.DimNameLabel != input.DimNameLabel || (this.DimNameLabel != null && !this.DimNameLabel.Equals(input.DimNameLabel))) return false;
            if (this.MetricName != input.MetricName || (this.MetricName != null && !this.MetricName.Equals(input.MetricName))) return false;
            if (this.MetricNameLabel != input.MetricNameLabel || (this.MetricNameLabel != null && !this.MetricNameLabel.Equals(input.MetricNameLabel))) return false;
            if (this.Description != input.Description || (this.Description != null && !this.Description.Equals(input.Description))) return false;
            if (this.Period != input.Period || (this.Period != null && !this.Period.Equals(input.Period))) return false;
            if (this.Unit != input.Unit || (this.Unit != null && !this.Unit.Equals(input.Unit))) return false;
            if (this.IsReportContinuously != input.IsReportContinuously || (this.IsReportContinuously != null && !this.IsReportContinuously.Equals(input.IsReportContinuously))) return false;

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
                if (this.NamespaceLabel != null) hashCode = hashCode * 59 + this.NamespaceLabel.GetHashCode();
                if (this.DimName != null) hashCode = hashCode * 59 + this.DimName.GetHashCode();
                if (this.DimNameLabel != null) hashCode = hashCode * 59 + this.DimNameLabel.GetHashCode();
                if (this.MetricName != null) hashCode = hashCode * 59 + this.MetricName.GetHashCode();
                if (this.MetricNameLabel != null) hashCode = hashCode * 59 + this.MetricNameLabel.GetHashCode();
                if (this.Description != null) hashCode = hashCode * 59 + this.Description.GetHashCode();
                if (this.Period != null) hashCode = hashCode * 59 + this.Period.GetHashCode();
                if (this.Unit != null) hashCode = hashCode * 59 + this.Unit.GetHashCode();
                if (this.IsReportContinuously != null) hashCode = hashCode * 59 + this.IsReportContinuously.GetHashCode();
                return hashCode;
            }
        }
    }
}
