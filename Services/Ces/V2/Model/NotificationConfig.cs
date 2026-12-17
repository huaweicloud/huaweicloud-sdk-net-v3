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
    public class NotificationConfig 
    {
        /// <summary>
        /// Defines notificationActionTypes
        /// </summary>
        [JsonConverter(typeof(EnumClassConverter<NotificationActionTypesEnum>))]
        public class NotificationActionTypesEnum
        {
            /// <summary>
            /// Enum ALARM for value: alarm
            /// </summary>
            public static readonly NotificationActionTypesEnum ALARM = new NotificationActionTypesEnum("alarm");

            /// <summary>
            /// Enum OK for value: ok
            /// </summary>
            public static readonly NotificationActionTypesEnum OK = new NotificationActionTypesEnum("ok");

            private static readonly Dictionary<string, NotificationActionTypesEnum> StaticFields =
            new Dictionary<string, NotificationActionTypesEnum>()
            {
                { "alarm", ALARM },
                { "ok", OK },
            };

            private string _value;

            public NotificationActionTypesEnum()
            {

            }

            public NotificationActionTypesEnum(string value)
            {
                _value = value;
            }

            public static NotificationActionTypesEnum FromValue(string value)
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

                if (this.Equals(obj as NotificationActionTypesEnum))
                {
                    return true;
                }

                return false;
            }

            public bool Equals(NotificationActionTypesEnum obj)
            {
                if ((object)obj == null)
                {
                    return false;
                }
                return StringComparer.OrdinalIgnoreCase.Equals(this._value, obj.GetValue());
            }

            public static bool operator ==(NotificationActionTypesEnum a, NotificationActionTypesEnum b)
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

            public static bool operator !=(NotificationActionTypesEnum a, NotificationActionTypesEnum b)
            {
                return !(a == b);
            }
        }



        /// <summary>
        /// **参数解释**： 通知支持的动作类型配置（alarm：触发，ok：恢复）。 **约束限制**： 列表元素取值只能是alarm和ok。 **取值范围**： 列表长度为1到2。 **默认取值**： 不涉及。 
        /// </summary>
        [JsonProperty("notification_action_types", NullValueHandling = NullValueHandling.Ignore)]
        public List<NotificationActionTypesEnum> NotificationActionTypes { get; set; }
        /// <summary>
        /// **参数解释**： 通知生效开始时间。 **约束限制**： 必须为时间值格式（00:00-23:59）。 **取值范围**： 时间范围为00:00到23:59。 **默认取值**： 不涉及。 
        /// </summary>
        [JsonProperty("validate_start_time", NullValueHandling = NullValueHandling.Ignore)]
        public string ValidateStartTime { get; set; }

        /// <summary>
        /// **参数解释**： 通知生效截止时间。 **约束限制**： 必须为时间值格式（00:00-23:59）。 **取值范围**： 时间范围为00:00到23:59。 **默认取值**： 不涉及。 
        /// </summary>
        [JsonProperty("validate_end_time", NullValueHandling = NullValueHandling.Ignore)]
        public string ValidateEndTime { get; set; }

        /// <summary>
        /// **参数解释**： 生效时间时区定义。 **约束限制**： 必须为时区格式。 **取值范围**： 不涉及。 **默认取值**： 不涉及。 
        /// </summary>
        [JsonProperty("effective_timezone", NullValueHandling = NullValueHandling.Ignore)]
        public string EffectiveTimezone { get; set; }

        /// <summary>
        /// **参数解释**： 通知终端列表。 **约束限制**： 不涉及。 **取值范围**： 列表对象数量为1到20。 **默认取值**： 不涉及。 
        /// </summary>
        [JsonProperty("notification_actions", NullValueHandling = NullValueHandling.Ignore)]
        public List<NotificationAction> NotificationActions { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("notification_template_info", NullValueHandling = NullValueHandling.Ignore)]
        public NotificationTemplateInfo NotificationTemplateInfo { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class NotificationConfig {\n");
            sb.Append("  notificationActionTypes: ").Append(NotificationActionTypes).Append("\n");
            sb.Append("  validateStartTime: ").Append(ValidateStartTime).Append("\n");
            sb.Append("  validateEndTime: ").Append(ValidateEndTime).Append("\n");
            sb.Append("  effectiveTimezone: ").Append(EffectiveTimezone).Append("\n");
            sb.Append("  notificationActions: ").Append(NotificationActions).Append("\n");
            sb.Append("  notificationTemplateInfo: ").Append(NotificationTemplateInfo).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as NotificationConfig);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(NotificationConfig input)
        {
            if (input == null) return false;
            if (this.NotificationActionTypes != input.NotificationActionTypes || (this.NotificationActionTypes != null && input.NotificationActionTypes != null && !this.NotificationActionTypes.SequenceEqual(input.NotificationActionTypes))) return false;
            if (this.ValidateStartTime != input.ValidateStartTime || (this.ValidateStartTime != null && !this.ValidateStartTime.Equals(input.ValidateStartTime))) return false;
            if (this.ValidateEndTime != input.ValidateEndTime || (this.ValidateEndTime != null && !this.ValidateEndTime.Equals(input.ValidateEndTime))) return false;
            if (this.EffectiveTimezone != input.EffectiveTimezone || (this.EffectiveTimezone != null && !this.EffectiveTimezone.Equals(input.EffectiveTimezone))) return false;
            if (this.NotificationActions != input.NotificationActions || (this.NotificationActions != null && input.NotificationActions != null && !this.NotificationActions.SequenceEqual(input.NotificationActions))) return false;
            if (this.NotificationTemplateInfo != input.NotificationTemplateInfo || (this.NotificationTemplateInfo != null && !this.NotificationTemplateInfo.Equals(input.NotificationTemplateInfo))) return false;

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
                hashCode = hashCode * 59 + this.NotificationActionTypes.GetHashCode();
                if (this.ValidateStartTime != null) hashCode = hashCode * 59 + this.ValidateStartTime.GetHashCode();
                if (this.ValidateEndTime != null) hashCode = hashCode * 59 + this.ValidateEndTime.GetHashCode();
                if (this.EffectiveTimezone != null) hashCode = hashCode * 59 + this.EffectiveTimezone.GetHashCode();
                if (this.NotificationActions != null) hashCode = hashCode * 59 + this.NotificationActions.GetHashCode();
                if (this.NotificationTemplateInfo != null) hashCode = hashCode * 59 + this.NotificationTemplateInfo.GetHashCode();
                return hashCode;
            }
        }
    }
}
