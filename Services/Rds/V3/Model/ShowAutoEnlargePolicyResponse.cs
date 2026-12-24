using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.Rds.V3.Model
{
    /// <summary>
    /// Response Object
    /// </summary>
    public class ShowAutoEnlargePolicyResponse : SdkResponse
    {

        /// <summary>
        /// 是否已开启自动扩容，true为开启
        /// </summary>
        [JsonProperty("switch_option", NullValueHandling = NullValueHandling.Ignore)]
        public bool? SwitchOption { get; set; }

        /// <summary>
        /// 扩容上限，单位GB
        /// </summary>
        [JsonProperty("limit_size", NullValueHandling = NullValueHandling.Ignore)]
        public int? LimitSize { get; set; }

        /// <summary>
        /// 可用空间百分比，小于等于此值或者10GB时触发扩容
        /// </summary>
        [JsonProperty("trigger_threshold", NullValueHandling = NullValueHandling.Ignore)]
        public int? TriggerThreshold { get; set; }

        /// <summary>
        /// 每次自动扩容的百分比步长，开启自定义步长功能时返回。
        /// </summary>
        [JsonProperty("step_percent", NullValueHandling = NullValueHandling.Ignore)]
        public int? StepPercent { get; set; }

        /// <summary>
        /// 备机磁盘使用率达到trigger_threshold字段配置的阈值时，是否触发实例扩容，仅RDS for MySQL的主备实例支持。
        /// </summary>
        [JsonProperty("consider_standby_disk", NullValueHandling = NullValueHandling.Ignore)]
        public bool? ConsiderStandbyDisk { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ShowAutoEnlargePolicyResponse {\n");
            sb.Append("  switchOption: ").Append(SwitchOption).Append("\n");
            sb.Append("  limitSize: ").Append(LimitSize).Append("\n");
            sb.Append("  triggerThreshold: ").Append(TriggerThreshold).Append("\n");
            sb.Append("  stepPercent: ").Append(StepPercent).Append("\n");
            sb.Append("  considerStandbyDisk: ").Append(ConsiderStandbyDisk).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ShowAutoEnlargePolicyResponse);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ShowAutoEnlargePolicyResponse input)
        {
            if (input == null) return false;
            if (this.SwitchOption != input.SwitchOption || (this.SwitchOption != null && !this.SwitchOption.Equals(input.SwitchOption))) return false;
            if (this.LimitSize != input.LimitSize || (this.LimitSize != null && !this.LimitSize.Equals(input.LimitSize))) return false;
            if (this.TriggerThreshold != input.TriggerThreshold || (this.TriggerThreshold != null && !this.TriggerThreshold.Equals(input.TriggerThreshold))) return false;
            if (this.StepPercent != input.StepPercent || (this.StepPercent != null && !this.StepPercent.Equals(input.StepPercent))) return false;
            if (this.ConsiderStandbyDisk != input.ConsiderStandbyDisk || (this.ConsiderStandbyDisk != null && !this.ConsiderStandbyDisk.Equals(input.ConsiderStandbyDisk))) return false;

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
                if (this.SwitchOption != null) hashCode = hashCode * 59 + this.SwitchOption.GetHashCode();
                if (this.LimitSize != null) hashCode = hashCode * 59 + this.LimitSize.GetHashCode();
                if (this.TriggerThreshold != null) hashCode = hashCode * 59 + this.TriggerThreshold.GetHashCode();
                if (this.StepPercent != null) hashCode = hashCode * 59 + this.StepPercent.GetHashCode();
                if (this.ConsiderStandbyDisk != null) hashCode = hashCode * 59 + this.ConsiderStandbyDisk.GetHashCode();
                return hashCode;
            }
        }
    }
}
