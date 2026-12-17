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
    /// 通知模板信息
    /// </summary>
    public class NotificationTemplate 
    {
        /// <summary>
        /// **参数解释**： 通知内容模板类型。 **约束限制**： 不涉及。 **取值范围**： - sms:短信 - email: 邮件 - http(s)：http或者https - smn：SMN - welink：Welink - dingding：钉钉 - wechat：企业微信 - feishu：飞书 **默认取值**： 不涉及。 
        /// </summary>
        /// <value>**参数解释**： 通知内容模板类型。 **约束限制**： 不涉及。 **取值范围**： - sms:短信 - email: 邮件 - http(s)：http或者https - smn：SMN - welink：Welink - dingding：钉钉 - wechat：企业微信 - feishu：飞书 **默认取值**： 不涉及。 </value>
        [JsonConverter(typeof(EnumClassConverter<NoticeTypeEnum>))]
        public class NoticeTypeEnum
        {
            /// <summary>
            /// Enum SMS for value: sms
            /// </summary>
            public static readonly NoticeTypeEnum SMS = new NoticeTypeEnum("sms");

            /// <summary>
            /// Enum EMAIL for value: email
            /// </summary>
            public static readonly NoticeTypeEnum EMAIL = new NoticeTypeEnum("email");

            /// <summary>
            /// Enum HTTP_S_ for value: http(s)
            /// </summary>
            public static readonly NoticeTypeEnum HTTP_S_ = new NoticeTypeEnum("http(s)");

            /// <summary>
            /// Enum SMN for value: smn
            /// </summary>
            public static readonly NoticeTypeEnum SMN = new NoticeTypeEnum("smn");

            /// <summary>
            /// Enum WELINK for value: welink
            /// </summary>
            public static readonly NoticeTypeEnum WELINK = new NoticeTypeEnum("welink");

            /// <summary>
            /// Enum DINGDING for value: dingding
            /// </summary>
            public static readonly NoticeTypeEnum DINGDING = new NoticeTypeEnum("dingding");

            /// <summary>
            /// Enum WECHAT for value: wechat
            /// </summary>
            public static readonly NoticeTypeEnum WECHAT = new NoticeTypeEnum("wechat");

            /// <summary>
            /// Enum FEISHU for value: feishu
            /// </summary>
            public static readonly NoticeTypeEnum FEISHU = new NoticeTypeEnum("feishu");

            private static readonly Dictionary<string, NoticeTypeEnum> StaticFields =
            new Dictionary<string, NoticeTypeEnum>()
            {
                { "sms", SMS },
                { "email", EMAIL },
                { "http(s)", HTTP_S_ },
                { "smn", SMN },
                { "welink", WELINK },
                { "dingding", DINGDING },
                { "wechat", WECHAT },
                { "feishu", FEISHU },
            };

            private string _value;

            public NoticeTypeEnum()
            {

            }

            public NoticeTypeEnum(string value)
            {
                _value = value;
            }

            public static NoticeTypeEnum FromValue(string value)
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

                if (this.Equals(obj as NoticeTypeEnum))
                {
                    return true;
                }

                return false;
            }

            public bool Equals(NoticeTypeEnum obj)
            {
                if ((object)obj == null)
                {
                    return false;
                }
                return StringComparer.OrdinalIgnoreCase.Equals(this._value, obj.GetValue());
            }

            public static bool operator ==(NoticeTypeEnum a, NoticeTypeEnum b)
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

            public static bool operator !=(NoticeTypeEnum a, NoticeTypeEnum b)
            {
                return !(a == b);
            }
        }


        /// <summary>
        /// **参数解释**： 通知内容模板类型。 **约束限制**： 不涉及。 **取值范围**： - sms:短信 - email: 邮件 - http(s)：http或者https - smn：SMN - welink：Welink - dingding：钉钉 - wechat：企业微信 - feishu：飞书 **默认取值**： 不涉及。 
        /// </summary>
        [JsonProperty("notice_type", NullValueHandling = NullValueHandling.Ignore)]
        public NoticeTypeEnum NoticeType { get; set; }
        /// <summary>
        /// **参数解释**： 通知内容模板ID。 **约束限制**： 不涉及。 **取值范围**： 长度0到64字符。 **默认取值**： 不涉及。 
        /// </summary>
        [JsonProperty("alarm_notification_template_id", NullValueHandling = NullValueHandling.Ignore)]
        public string AlarmNotificationTemplateId { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class NotificationTemplate {\n");
            sb.Append("  noticeType: ").Append(NoticeType).Append("\n");
            sb.Append("  alarmNotificationTemplateId: ").Append(AlarmNotificationTemplateId).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as NotificationTemplate);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(NotificationTemplate input)
        {
            if (input == null) return false;
            if (this.NoticeType != input.NoticeType) return false;
            if (this.AlarmNotificationTemplateId != input.AlarmNotificationTemplateId || (this.AlarmNotificationTemplateId != null && !this.AlarmNotificationTemplateId.Equals(input.AlarmNotificationTemplateId))) return false;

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
                hashCode = hashCode * 59 + this.NoticeType.GetHashCode();
                if (this.AlarmNotificationTemplateId != null) hashCode = hashCode * 59 + this.AlarmNotificationTemplateId.GetHashCode();
                return hashCode;
            }
        }
    }
}
