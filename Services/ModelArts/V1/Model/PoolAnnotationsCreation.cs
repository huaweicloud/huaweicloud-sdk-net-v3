using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.ModelArts.V1.Model
{
    /// <summary>
    /// 资源池的注释信息。
    /// </summary>
    public class PoolAnnotationsCreation 
    {

        /// <summary>
        /// **参数解释**：资源池的描述信息。 **约束限制**：不涉及。 **取值范围**：不涉及。 **默认取值**：不涉及。
        /// </summary>
        [JsonProperty("os.modelarts/description", NullValueHandling = NullValueHandling.Ignore)]
        public string OsModelartsDescription { get; set; }

        /// <summary>
        /// **参数解释**：计费模式。 **约束限制**：不涉及。 **取值范围**：可选值如下： - 0：按需计费 - 1：包周期计费 **默认取值**：不涉及。
        /// </summary>
        [JsonProperty("os.modelarts/billing.mode", NullValueHandling = NullValueHandling.Ignore)]
        public string OsModelartsBillingMode { get; set; }

        /// <summary>
        /// **参数解释**：包周期订购周期，比如2。当计费模式为包周期时该参数必传。 **约束限制**：不涉及。 **取值范围**：不涉及。 **默认取值**：不涉及。
        /// </summary>
        [JsonProperty("os.modelarts/period.num", NullValueHandling = NullValueHandling.Ignore)]
        public string OsModelartsPeriodNum { get; set; }

        /// <summary>
        /// **参数解释**：包周期订购类型。当计费模式为包周期时该参数必传。 **约束限制**：不涉及。 **取值范围**：可选值如下： - 2：月 - 3：年 **默认取值**：不涉及。
        /// </summary>
        [JsonProperty("os.modelarts/period.type", NullValueHandling = NullValueHandling.Ignore)]
        public string OsModelartsPeriodType { get; set; }

        /// <summary>
        /// **参数解释**：是否自动续费。 **约束限制**：不涉及。 **取值范围**：可选值如下： - 0：不自动续费  - 1：自动续费 **默认取值**：0。
        /// </summary>
        [JsonProperty("os.modelarts/auto.renew", NullValueHandling = NullValueHandling.Ignore)]
        public string OsModelartsAutoRenew { get; set; }

        /// <summary>
        /// **参数解释**：是否自动付费，仅在用户购买包周期资源时生效。 **约束限制**：不涉及。 **取值范围**：可选值如下： - true：自动付费 - false：手动付费，默认值 **默认取值**：不涉及。
        /// </summary>
        [JsonProperty("os.modelarts/auto.pay", NullValueHandling = NullValueHandling.Ignore)]
        public string OsModelartsAutoPay { get; set; }

        /// <summary>
        /// **参数解释**：用户在cbc选择的折扣信息。 **约束限制**：不涉及。 **取值范围**：不涉及。 **默认取值**：不涉及。
        /// </summary>
        [JsonProperty("os.modelarts/promotion.info", NullValueHandling = NullValueHandling.Ignore)]
        public string OsModelartsPromotionInfo { get; set; }

        /// <summary>
        /// **参数解释**：订购订单支付完成后跳转的url地址。 **约束限制**：不涉及。 **取值范围**：不涉及。 **默认取值**：不涉及。
        /// </summary>
        [JsonProperty("os.modelarts/service.console.url", NullValueHandling = NullValueHandling.Ignore)]
        public string OsModelartsServiceConsoleUrl { get; set; }

        /// <summary>
        /// **参数解释**：订单id，包周期资源池创建或者计费模式变更的时候该参数必需。 **约束限制**：不涉及。 **取值范围**：不涉及。 **默认取值**：不涉及。
        /// </summary>
        [JsonProperty("os.modelarts/order.id", NullValueHandling = NullValueHandling.Ignore)]
        public string OsModelartsOrderId { get; set; }

        /// <summary>
        /// **参数解释**：资源池的调度算法。 **约束限制**：不涉及。 **取值范围**：可选值如下： - FIFO：先进先出，默认值 - Range：遍历调度 - Step: 阶梯轮询 - Rank: 分级调度 **默认取值**：FIFO。
        /// </summary>
        [JsonProperty("os.modelarts.pool/scheduler.queue.strategy", NullValueHandling = NullValueHandling.Ignore)]
        public string OsModelartsPoolSchedulerQueueStrategy { get; set; }

        /// <summary>
        /// **参数解释**：资源池的调度策略配置。 **约束限制**：仅当调度策略为Step或Rank时生效。 **取值范围**：Json字符串，自行配置，示例如下： - Step: {\&quot;step_config\&quot;:{\&quot;timeout\&quot;:300}} - Rank: {\&quot;rank_config\&quot;:[{\&quot;max_priority\&quot;:3,\&quot;min_priority\&quot;:3,\&quot;rank_strategy\&quot;:\&quot;Step\&quot;,\&quot;step_config\&quot;:{\&quot;timeout\&quot;:300}},{\&quot;max_priority\&quot;:2,\&quot;min_priority\&quot;:1,\&quot;rank_strategy\&quot;:\&quot;Range\&quot;}]} **默认取值**：不涉及。
        /// </summary>
        [JsonProperty("os.modelarts.pool/scheduler.queue.strategy.config", NullValueHandling = NullValueHandling.Ignore)]
        public string OsModelartsPoolSchedulerQueueStrategyConfig { get; set; }

        /// <summary>
        /// **参数解释**：包周期资源池购买策略。 **约束限制**：包周期包多年，当前只支持零预付。 **取值范围**：ZERO_PAY **默认取值**：不涉及。
        /// </summary>
        [JsonProperty("os.modelarts/fee.install.mode", NullValueHandling = NullValueHandling.Ignore)]
        public string OsModelartsFeeInstallMode { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class PoolAnnotationsCreation {\n");
            sb.Append("  osModelartsDescription: ").Append(OsModelartsDescription).Append("\n");
            sb.Append("  osModelartsBillingMode: ").Append(OsModelartsBillingMode).Append("\n");
            sb.Append("  osModelartsPeriodNum: ").Append(OsModelartsPeriodNum).Append("\n");
            sb.Append("  osModelartsPeriodType: ").Append(OsModelartsPeriodType).Append("\n");
            sb.Append("  osModelartsAutoRenew: ").Append(OsModelartsAutoRenew).Append("\n");
            sb.Append("  osModelartsAutoPay: ").Append(OsModelartsAutoPay).Append("\n");
            sb.Append("  osModelartsPromotionInfo: ").Append(OsModelartsPromotionInfo).Append("\n");
            sb.Append("  osModelartsServiceConsoleUrl: ").Append(OsModelartsServiceConsoleUrl).Append("\n");
            sb.Append("  osModelartsOrderId: ").Append(OsModelartsOrderId).Append("\n");
            sb.Append("  osModelartsPoolSchedulerQueueStrategy: ").Append(OsModelartsPoolSchedulerQueueStrategy).Append("\n");
            sb.Append("  osModelartsPoolSchedulerQueueStrategyConfig: ").Append(OsModelartsPoolSchedulerQueueStrategyConfig).Append("\n");
            sb.Append("  osModelartsFeeInstallMode: ").Append(OsModelartsFeeInstallMode).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as PoolAnnotationsCreation);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(PoolAnnotationsCreation input)
        {
            if (input == null) return false;
            if (this.OsModelartsDescription != input.OsModelartsDescription || (this.OsModelartsDescription != null && !this.OsModelartsDescription.Equals(input.OsModelartsDescription))) return false;
            if (this.OsModelartsBillingMode != input.OsModelartsBillingMode || (this.OsModelartsBillingMode != null && !this.OsModelartsBillingMode.Equals(input.OsModelartsBillingMode))) return false;
            if (this.OsModelartsPeriodNum != input.OsModelartsPeriodNum || (this.OsModelartsPeriodNum != null && !this.OsModelartsPeriodNum.Equals(input.OsModelartsPeriodNum))) return false;
            if (this.OsModelartsPeriodType != input.OsModelartsPeriodType || (this.OsModelartsPeriodType != null && !this.OsModelartsPeriodType.Equals(input.OsModelartsPeriodType))) return false;
            if (this.OsModelartsAutoRenew != input.OsModelartsAutoRenew || (this.OsModelartsAutoRenew != null && !this.OsModelartsAutoRenew.Equals(input.OsModelartsAutoRenew))) return false;
            if (this.OsModelartsAutoPay != input.OsModelartsAutoPay || (this.OsModelartsAutoPay != null && !this.OsModelartsAutoPay.Equals(input.OsModelartsAutoPay))) return false;
            if (this.OsModelartsPromotionInfo != input.OsModelartsPromotionInfo || (this.OsModelartsPromotionInfo != null && !this.OsModelartsPromotionInfo.Equals(input.OsModelartsPromotionInfo))) return false;
            if (this.OsModelartsServiceConsoleUrl != input.OsModelartsServiceConsoleUrl || (this.OsModelartsServiceConsoleUrl != null && !this.OsModelartsServiceConsoleUrl.Equals(input.OsModelartsServiceConsoleUrl))) return false;
            if (this.OsModelartsOrderId != input.OsModelartsOrderId || (this.OsModelartsOrderId != null && !this.OsModelartsOrderId.Equals(input.OsModelartsOrderId))) return false;
            if (this.OsModelartsPoolSchedulerQueueStrategy != input.OsModelartsPoolSchedulerQueueStrategy || (this.OsModelartsPoolSchedulerQueueStrategy != null && !this.OsModelartsPoolSchedulerQueueStrategy.Equals(input.OsModelartsPoolSchedulerQueueStrategy))) return false;
            if (this.OsModelartsPoolSchedulerQueueStrategyConfig != input.OsModelartsPoolSchedulerQueueStrategyConfig || (this.OsModelartsPoolSchedulerQueueStrategyConfig != null && !this.OsModelartsPoolSchedulerQueueStrategyConfig.Equals(input.OsModelartsPoolSchedulerQueueStrategyConfig))) return false;
            if (this.OsModelartsFeeInstallMode != input.OsModelartsFeeInstallMode || (this.OsModelartsFeeInstallMode != null && !this.OsModelartsFeeInstallMode.Equals(input.OsModelartsFeeInstallMode))) return false;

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
                if (this.OsModelartsDescription != null) hashCode = hashCode * 59 + this.OsModelartsDescription.GetHashCode();
                if (this.OsModelartsBillingMode != null) hashCode = hashCode * 59 + this.OsModelartsBillingMode.GetHashCode();
                if (this.OsModelartsPeriodNum != null) hashCode = hashCode * 59 + this.OsModelartsPeriodNum.GetHashCode();
                if (this.OsModelartsPeriodType != null) hashCode = hashCode * 59 + this.OsModelartsPeriodType.GetHashCode();
                if (this.OsModelartsAutoRenew != null) hashCode = hashCode * 59 + this.OsModelartsAutoRenew.GetHashCode();
                if (this.OsModelartsAutoPay != null) hashCode = hashCode * 59 + this.OsModelartsAutoPay.GetHashCode();
                if (this.OsModelartsPromotionInfo != null) hashCode = hashCode * 59 + this.OsModelartsPromotionInfo.GetHashCode();
                if (this.OsModelartsServiceConsoleUrl != null) hashCode = hashCode * 59 + this.OsModelartsServiceConsoleUrl.GetHashCode();
                if (this.OsModelartsOrderId != null) hashCode = hashCode * 59 + this.OsModelartsOrderId.GetHashCode();
                if (this.OsModelartsPoolSchedulerQueueStrategy != null) hashCode = hashCode * 59 + this.OsModelartsPoolSchedulerQueueStrategy.GetHashCode();
                if (this.OsModelartsPoolSchedulerQueueStrategyConfig != null) hashCode = hashCode * 59 + this.OsModelartsPoolSchedulerQueueStrategyConfig.GetHashCode();
                if (this.OsModelartsFeeInstallMode != null) hashCode = hashCode * 59 + this.OsModelartsFeeInstallMode.GetHashCode();
                return hashCode;
            }
        }
    }
}
