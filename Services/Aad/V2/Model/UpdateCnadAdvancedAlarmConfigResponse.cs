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
    /// Response Object
    /// </summary>
    public class UpdateCnadAdvancedAlarmConfigResponse : SdkResponse
    {

        /// <summary>
        /// id
        /// </summary>
        [JsonProperty("alarm_id", NullValueHandling = NullValueHandling.Ignore)]
        public string AlarmId { get; set; }

        /// <summary>
        /// 告警通知配置名称
        /// </summary>
        [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        /// <summary>
        /// 告警通知配置是否开启
        /// </summary>
        [JsonProperty("is_enabled", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsEnabled { get; set; }

        /// <summary>
        /// topic
        /// </summary>
        [JsonProperty("topic_urn", NullValueHandling = NullValueHandling.Ignore)]
        public string TopicUrn { get; set; }

        /// <summary>
        /// 企业项目id
        /// </summary>
        [JsonProperty("enterprise_project_id", NullValueHandling = NullValueHandling.Ignore)]
        public string EnterpriseProjectId { get; set; }

        /// <summary>
        /// 更新时间，13位毫秒级时间戳
        /// </summary>
        [JsonProperty("update_time", NullValueHandling = NullValueHandling.Ignore)]
        public long? UpdateTime { get; set; }

        /// <summary>
        /// ddos攻击事件是否通知
        /// </summary>
        [JsonProperty("is_notify_ddos", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsNotifyDdos { get; set; }

        /// <summary>
        /// 黑洞事件是否通知
        /// </summary>
        [JsonProperty("is_notify_blackhole", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsNotifyBlackhole { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class UpdateCnadAdvancedAlarmConfigResponse {\n");
            sb.Append("  alarmId: ").Append(AlarmId).Append("\n");
            sb.Append("  name: ").Append(Name).Append("\n");
            sb.Append("  isEnabled: ").Append(IsEnabled).Append("\n");
            sb.Append("  topicUrn: ").Append(TopicUrn).Append("\n");
            sb.Append("  enterpriseProjectId: ").Append(EnterpriseProjectId).Append("\n");
            sb.Append("  updateTime: ").Append(UpdateTime).Append("\n");
            sb.Append("  isNotifyDdos: ").Append(IsNotifyDdos).Append("\n");
            sb.Append("  isNotifyBlackhole: ").Append(IsNotifyBlackhole).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as UpdateCnadAdvancedAlarmConfigResponse);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(UpdateCnadAdvancedAlarmConfigResponse input)
        {
            if (input == null) return false;
            if (this.AlarmId != input.AlarmId || (this.AlarmId != null && !this.AlarmId.Equals(input.AlarmId))) return false;
            if (this.Name != input.Name || (this.Name != null && !this.Name.Equals(input.Name))) return false;
            if (this.IsEnabled != input.IsEnabled || (this.IsEnabled != null && !this.IsEnabled.Equals(input.IsEnabled))) return false;
            if (this.TopicUrn != input.TopicUrn || (this.TopicUrn != null && !this.TopicUrn.Equals(input.TopicUrn))) return false;
            if (this.EnterpriseProjectId != input.EnterpriseProjectId || (this.EnterpriseProjectId != null && !this.EnterpriseProjectId.Equals(input.EnterpriseProjectId))) return false;
            if (this.UpdateTime != input.UpdateTime || (this.UpdateTime != null && !this.UpdateTime.Equals(input.UpdateTime))) return false;
            if (this.IsNotifyDdos != input.IsNotifyDdos || (this.IsNotifyDdos != null && !this.IsNotifyDdos.Equals(input.IsNotifyDdos))) return false;
            if (this.IsNotifyBlackhole != input.IsNotifyBlackhole || (this.IsNotifyBlackhole != null && !this.IsNotifyBlackhole.Equals(input.IsNotifyBlackhole))) return false;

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
                if (this.AlarmId != null) hashCode = hashCode * 59 + this.AlarmId.GetHashCode();
                if (this.Name != null) hashCode = hashCode * 59 + this.Name.GetHashCode();
                if (this.IsEnabled != null) hashCode = hashCode * 59 + this.IsEnabled.GetHashCode();
                if (this.TopicUrn != null) hashCode = hashCode * 59 + this.TopicUrn.GetHashCode();
                if (this.EnterpriseProjectId != null) hashCode = hashCode * 59 + this.EnterpriseProjectId.GetHashCode();
                if (this.UpdateTime != null) hashCode = hashCode * 59 + this.UpdateTime.GetHashCode();
                if (this.IsNotifyDdos != null) hashCode = hashCode * 59 + this.IsNotifyDdos.GetHashCode();
                if (this.IsNotifyBlackhole != null) hashCode = hashCode * 59 + this.IsNotifyBlackhole.GetHashCode();
                return hashCode;
            }
        }
    }
}
