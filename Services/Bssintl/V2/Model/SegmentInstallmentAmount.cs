using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.Bssintl.V2.Model
{
    /// <summary>
    /// 
    /// </summary>
    public class SegmentInstallmentAmount 
    {

        /// <summary>
        /// 分期金额的官网价
        /// </summary>
        [JsonProperty("installment_official_website_amount", NullValueHandling = NullValueHandling.Ignore)]
        public string InstallmentOfficialWebsiteAmount { get; set; }

        /// <summary>
        /// 分期金额的折扣价
        /// </summary>
        [JsonProperty("installment_official_discount_amount", NullValueHandling = NullValueHandling.Ignore)]
        public string InstallmentOfficialDiscountAmount { get; set; }

        /// <summary>
        /// 分期金额的成交价，分期金额的成交价&#x3D;分期金额的官网价-分期金额的折扣价。
        /// </summary>
        [JsonProperty("installment_amount", NullValueHandling = NullValueHandling.Ignore)]
        public string InstallmentAmount { get; set; }

        /// <summary>
        /// 分段起始周期
        /// </summary>
        [JsonProperty("start_period", NullValueHandling = NullValueHandling.Ignore)]
        public int? StartPeriod { get; set; }

        /// <summary>
        /// 分段结束周期
        /// </summary>
        [JsonProperty("end_period", NullValueHandling = NullValueHandling.Ignore)]
        public int? EndPeriod { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class SegmentInstallmentAmount {\n");
            sb.Append("  installmentOfficialWebsiteAmount: ").Append(InstallmentOfficialWebsiteAmount).Append("\n");
            sb.Append("  installmentOfficialDiscountAmount: ").Append(InstallmentOfficialDiscountAmount).Append("\n");
            sb.Append("  installmentAmount: ").Append(InstallmentAmount).Append("\n");
            sb.Append("  startPeriod: ").Append(StartPeriod).Append("\n");
            sb.Append("  endPeriod: ").Append(EndPeriod).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as SegmentInstallmentAmount);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(SegmentInstallmentAmount input)
        {
            if (input == null) return false;
            if (this.InstallmentOfficialWebsiteAmount != input.InstallmentOfficialWebsiteAmount || (this.InstallmentOfficialWebsiteAmount != null && !this.InstallmentOfficialWebsiteAmount.Equals(input.InstallmentOfficialWebsiteAmount))) return false;
            if (this.InstallmentOfficialDiscountAmount != input.InstallmentOfficialDiscountAmount || (this.InstallmentOfficialDiscountAmount != null && !this.InstallmentOfficialDiscountAmount.Equals(input.InstallmentOfficialDiscountAmount))) return false;
            if (this.InstallmentAmount != input.InstallmentAmount || (this.InstallmentAmount != null && !this.InstallmentAmount.Equals(input.InstallmentAmount))) return false;
            if (this.StartPeriod != input.StartPeriod || (this.StartPeriod != null && !this.StartPeriod.Equals(input.StartPeriod))) return false;
            if (this.EndPeriod != input.EndPeriod || (this.EndPeriod != null && !this.EndPeriod.Equals(input.EndPeriod))) return false;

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
                if (this.InstallmentOfficialWebsiteAmount != null) hashCode = hashCode * 59 + this.InstallmentOfficialWebsiteAmount.GetHashCode();
                if (this.InstallmentOfficialDiscountAmount != null) hashCode = hashCode * 59 + this.InstallmentOfficialDiscountAmount.GetHashCode();
                if (this.InstallmentAmount != null) hashCode = hashCode * 59 + this.InstallmentAmount.GetHashCode();
                if (this.StartPeriod != null) hashCode = hashCode * 59 + this.StartPeriod.GetHashCode();
                if (this.EndPeriod != null) hashCode = hashCode * 59 + this.EndPeriod.GetHashCode();
                return hashCode;
            }
        }
    }
}
