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
    public class PageRespInfo 
    {
        /// <summary>
        /// 阻断页面类型。自定义阻断页面时。 - application/json - text/html - text/xml。
        /// </summary>
        /// <value>阻断页面类型。自定义阻断页面时。 - application/json - text/html - text/xml。</value>
        [JsonConverter(typeof(EnumClassConverter<ContentTypeEnum>))]
        public class ContentTypeEnum
        {
            /// <summary>
            /// Enum APPLICATION_JSON for value: application/json
            /// </summary>
            public static readonly ContentTypeEnum APPLICATION_JSON = new ContentTypeEnum("application/json");

            /// <summary>
            /// Enum TEXT_HTML for value: text/html
            /// </summary>
            public static readonly ContentTypeEnum TEXT_HTML = new ContentTypeEnum("text/html");

            /// <summary>
            /// Enum TEXT_XML for value: text/xml
            /// </summary>
            public static readonly ContentTypeEnum TEXT_XML = new ContentTypeEnum("text/xml");

            private static readonly Dictionary<string, ContentTypeEnum> StaticFields =
            new Dictionary<string, ContentTypeEnum>()
            {
                { "application/json", APPLICATION_JSON },
                { "text/html", TEXT_HTML },
                { "text/xml", TEXT_XML },
            };

            private string _value;

            public ContentTypeEnum()
            {

            }

            public ContentTypeEnum(string value)
            {
                _value = value;
            }

            public static ContentTypeEnum FromValue(string value)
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

                if (this.Equals(obj as ContentTypeEnum))
                {
                    return true;
                }

                return false;
            }

            public bool Equals(ContentTypeEnum obj)
            {
                if ((object)obj == null)
                {
                    return false;
                }
                return StringComparer.OrdinalIgnoreCase.Equals(this._value, obj.GetValue());
            }

            public static bool operator ==(ContentTypeEnum a, ContentTypeEnum b)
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

            public static bool operator !=(ContentTypeEnum a, ContentTypeEnum b)
            {
                return !(a == b);
            }
        }


        /// <summary>
        /// 阻断页面类型。自定义阻断页面时。 - application/json - text/html - text/xml。
        /// </summary>
        [JsonProperty("content_type", NullValueHandling = NullValueHandling.Ignore)]
        public ContentTypeEnum ContentType { get; set; }
        /// <summary>
        /// 阻断页面内容。自定义阻断页面时必填，最长8192字符。
        /// </summary>
        [JsonProperty("content", NullValueHandling = NullValueHandling.Ignore)]
        public string Content { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class PageRespInfo {\n");
            sb.Append("  contentType: ").Append(ContentType).Append("\n");
            sb.Append("  content: ").Append(Content).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as PageRespInfo);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(PageRespInfo input)
        {
            if (input == null) return false;
            if (this.ContentType != input.ContentType) return false;
            if (this.Content != input.Content || (this.Content != null && !this.Content.Equals(input.Content))) return false;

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
                hashCode = hashCode * 59 + this.ContentType.GetHashCode();
                if (this.Content != null) hashCode = hashCode * 59 + this.Content.GetHashCode();
                return hashCode;
            }
        }
    }
}
