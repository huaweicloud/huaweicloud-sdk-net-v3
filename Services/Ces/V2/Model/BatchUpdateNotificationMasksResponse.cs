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
    /// Response Object
    /// </summary>
    public class BatchUpdateNotificationMasksResponse : SdkResponse
    {

        /// <summary>
        /// **参数解释**： 创建成功的关联ID列表。 
        /// </summary>
        [JsonProperty("relation_ids", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> RelationIds { get; set; }

        /// <summary>
        /// **参数解释**： 屏蔽规则ID，通过[[查询告警通知屏蔽列表](https://support.huaweicloud.com/api-ces/ListNotificationMasks.html)](tag:hc)[[查询告警通知屏蔽列表](https://support.huaweicloud.com/intl/zh-cn/api-ces/ListNotificationMasks.html)](tag:hk)[[查询告警通知屏蔽列表](https://support.huaweicloud.com/eu/api-ces/ListNotificationMasks.html)](tag:hws_eu)[[查询告警通知屏蔽列表](ListNotificationMasks.xml)](tag:ax,cmcc,ctc,dt,dt_test,hcso_dt,fcs,fcs_vm,mix,g42,hk_g42,hk_sbc,hk_tm,hk_vdf,hws_ocb,ocb,sbc,srg)接口获取屏蔽规则ID。 &gt; 创建时relation_type&#x3D;ALARM_RULE时，所创建的告警屏蔽只属于告警规则，与其他类型的通知屏蔽不同，不在告警屏蔽页面显示，返回体中通知屏蔽ID（notification_mask_id）固定为空。  **取值范围**： 以nm开头，后跟0到62位字母或数字。 
        /// </summary>
        [JsonProperty("notification_mask_id", NullValueHandling = NullValueHandling.Ignore)]
        public string NotificationMaskId { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class BatchUpdateNotificationMasksResponse {\n");
            sb.Append("  relationIds: ").Append(RelationIds).Append("\n");
            sb.Append("  notificationMaskId: ").Append(NotificationMaskId).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as BatchUpdateNotificationMasksResponse);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(BatchUpdateNotificationMasksResponse input)
        {
            if (input == null) return false;
            if (this.RelationIds != input.RelationIds || (this.RelationIds != null && input.RelationIds != null && !this.RelationIds.SequenceEqual(input.RelationIds))) return false;
            if (this.NotificationMaskId != input.NotificationMaskId || (this.NotificationMaskId != null && !this.NotificationMaskId.Equals(input.NotificationMaskId))) return false;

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
                if (this.RelationIds != null) hashCode = hashCode * 59 + this.RelationIds.GetHashCode();
                if (this.NotificationMaskId != null) hashCode = hashCode * 59 + this.NotificationMaskId.GetHashCode();
                return hashCode;
            }
        }
    }
}
