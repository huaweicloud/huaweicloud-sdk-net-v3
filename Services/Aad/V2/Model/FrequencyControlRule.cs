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
    public class FrequencyControlRule 
    {

        /// <summary>
        /// id
        /// </summary>
        [JsonProperty("id", NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }

        /// <summary>
        /// 规则名称。
        /// </summary>
        [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        /// <summary>
        /// 限制频率。
        /// </summary>
        [JsonProperty("limit_num", NullValueHandling = NullValueHandling.Ignore)]
        public int? LimitNum { get; set; }

        /// <summary>
        /// 限速周期。
        /// </summary>
        [JsonProperty("limit_period", NullValueHandling = NullValueHandling.Ignore)]
        public int? LimitPeriod { get; set; }

        /// <summary>
        /// 阻断时长。
        /// </summary>
        [JsonProperty("lock_time", NullValueHandling = NullValueHandling.Ignore)]
        public int? LockTime { get; set; }

        /// <summary>
        /// 限速模式：源限速、目的限速。 源限速： - ip：IP限速，根据IP区分单个Web访问者。 - cookie：用户限速，根据Cookie键值区分单个Web访问者。 - header：用户限速，根据Header区分单个Web访问者。 - other：根据Referer（自定义请求访问的来源）字段区分单个Web访问者。  目的限速： - policy：策略限速。 - domain：域名限速。 - url：url限速。
        /// </summary>
        [JsonProperty("tag_type", NullValueHandling = NullValueHandling.Ignore)]
        public string TagType { get; set; }

        /// <summary>
        /// 用户标识，当限速模式为用户限速（cookie或header）时。 选择cookie时，为cookie字段名。 选择header时，为需要防护的自定义HTTP首部。
        /// </summary>
        [JsonProperty("tag_index", NullValueHandling = NullValueHandling.Ignore)]
        public string TagIndex { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("tag_condition", NullValueHandling = NullValueHandling.Ignore)]
        public TagCondition TagCondition { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("action", NullValueHandling = NullValueHandling.Ignore)]
        public ActionInfo Action { get; set; }

        /// <summary>
        /// 限速条件。
        /// </summary>
        [JsonProperty("conditions", NullValueHandling = NullValueHandling.Ignore)]
        public List<FrequencyControlCondition> Conditions { get; set; }

        /// <summary>
        /// 放行频率。
        /// </summary>
        [JsonProperty("unlock_num", NullValueHandling = NullValueHandling.Ignore)]
        public int? UnlockNum { get; set; }

        /// <summary>
        /// 域名聚合统计。
        /// </summary>
        [JsonProperty("domain_aggregation", NullValueHandling = NullValueHandling.Ignore)]
        public bool? DomainAggregation { get; set; }

        /// <summary>
        /// 全局计数。
        /// </summary>
        [JsonProperty("region_aggregation", NullValueHandling = NullValueHandling.Ignore)]
        public bool? RegionAggregation { get; set; }

        /// <summary>
        /// 锁定验证。
        /// </summary>
        [JsonProperty("captcha_lock_time", NullValueHandling = NullValueHandling.Ignore)]
        public int? CaptchaLockTime { get; set; }

        /// <summary>
        /// 是否灰度生效。 - false：立即生效。
        /// </summary>
        [JsonProperty("grayscale_time", NullValueHandling = NullValueHandling.Ignore)]
        public bool? GrayscaleTime { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class FrequencyControlRule {\n");
            sb.Append("  id: ").Append(Id).Append("\n");
            sb.Append("  name: ").Append(Name).Append("\n");
            sb.Append("  limitNum: ").Append(LimitNum).Append("\n");
            sb.Append("  limitPeriod: ").Append(LimitPeriod).Append("\n");
            sb.Append("  lockTime: ").Append(LockTime).Append("\n");
            sb.Append("  tagType: ").Append(TagType).Append("\n");
            sb.Append("  tagIndex: ").Append(TagIndex).Append("\n");
            sb.Append("  tagCondition: ").Append(TagCondition).Append("\n");
            sb.Append("  action: ").Append(Action).Append("\n");
            sb.Append("  conditions: ").Append(Conditions).Append("\n");
            sb.Append("  unlockNum: ").Append(UnlockNum).Append("\n");
            sb.Append("  domainAggregation: ").Append(DomainAggregation).Append("\n");
            sb.Append("  regionAggregation: ").Append(RegionAggregation).Append("\n");
            sb.Append("  captchaLockTime: ").Append(CaptchaLockTime).Append("\n");
            sb.Append("  grayscaleTime: ").Append(GrayscaleTime).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as FrequencyControlRule);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(FrequencyControlRule input)
        {
            if (input == null) return false;
            if (this.Id != input.Id || (this.Id != null && !this.Id.Equals(input.Id))) return false;
            if (this.Name != input.Name || (this.Name != null && !this.Name.Equals(input.Name))) return false;
            if (this.LimitNum != input.LimitNum || (this.LimitNum != null && !this.LimitNum.Equals(input.LimitNum))) return false;
            if (this.LimitPeriod != input.LimitPeriod || (this.LimitPeriod != null && !this.LimitPeriod.Equals(input.LimitPeriod))) return false;
            if (this.LockTime != input.LockTime || (this.LockTime != null && !this.LockTime.Equals(input.LockTime))) return false;
            if (this.TagType != input.TagType || (this.TagType != null && !this.TagType.Equals(input.TagType))) return false;
            if (this.TagIndex != input.TagIndex || (this.TagIndex != null && !this.TagIndex.Equals(input.TagIndex))) return false;
            if (this.TagCondition != input.TagCondition || (this.TagCondition != null && !this.TagCondition.Equals(input.TagCondition))) return false;
            if (this.Action != input.Action || (this.Action != null && !this.Action.Equals(input.Action))) return false;
            if (this.Conditions != input.Conditions || (this.Conditions != null && input.Conditions != null && !this.Conditions.SequenceEqual(input.Conditions))) return false;
            if (this.UnlockNum != input.UnlockNum || (this.UnlockNum != null && !this.UnlockNum.Equals(input.UnlockNum))) return false;
            if (this.DomainAggregation != input.DomainAggregation || (this.DomainAggregation != null && !this.DomainAggregation.Equals(input.DomainAggregation))) return false;
            if (this.RegionAggregation != input.RegionAggregation || (this.RegionAggregation != null && !this.RegionAggregation.Equals(input.RegionAggregation))) return false;
            if (this.CaptchaLockTime != input.CaptchaLockTime || (this.CaptchaLockTime != null && !this.CaptchaLockTime.Equals(input.CaptchaLockTime))) return false;
            if (this.GrayscaleTime != input.GrayscaleTime || (this.GrayscaleTime != null && !this.GrayscaleTime.Equals(input.GrayscaleTime))) return false;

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
                if (this.Name != null) hashCode = hashCode * 59 + this.Name.GetHashCode();
                if (this.LimitNum != null) hashCode = hashCode * 59 + this.LimitNum.GetHashCode();
                if (this.LimitPeriod != null) hashCode = hashCode * 59 + this.LimitPeriod.GetHashCode();
                if (this.LockTime != null) hashCode = hashCode * 59 + this.LockTime.GetHashCode();
                if (this.TagType != null) hashCode = hashCode * 59 + this.TagType.GetHashCode();
                if (this.TagIndex != null) hashCode = hashCode * 59 + this.TagIndex.GetHashCode();
                if (this.TagCondition != null) hashCode = hashCode * 59 + this.TagCondition.GetHashCode();
                if (this.Action != null) hashCode = hashCode * 59 + this.Action.GetHashCode();
                if (this.Conditions != null) hashCode = hashCode * 59 + this.Conditions.GetHashCode();
                if (this.UnlockNum != null) hashCode = hashCode * 59 + this.UnlockNum.GetHashCode();
                if (this.DomainAggregation != null) hashCode = hashCode * 59 + this.DomainAggregation.GetHashCode();
                if (this.RegionAggregation != null) hashCode = hashCode * 59 + this.RegionAggregation.GetHashCode();
                if (this.CaptchaLockTime != null) hashCode = hashCode * 59 + this.CaptchaLockTime.GetHashCode();
                if (this.GrayscaleTime != null) hashCode = hashCode * 59 + this.GrayscaleTime.GetHashCode();
                return hashCode;
            }
        }
    }
}
