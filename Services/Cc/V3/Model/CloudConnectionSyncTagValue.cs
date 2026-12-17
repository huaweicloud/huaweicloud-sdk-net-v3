using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.Cc.V3.Model
{
    /// <summary>
    /// 同步标签。
    /// </summary>
    public class CloudConnectionSyncTagValue 
    {
        /// <summary>
        /// Defines syncTag
        /// </summary>
        [JsonConverter(typeof(EnumClassConverter<SyncTagEnum>))]
        public class SyncTagEnum
        {
            /// <summary>
            /// Enum GCB for value: gcb
            /// </summary>
            public static readonly SyncTagEnum GCB = new SyncTagEnum("gcb");

            private static readonly Dictionary<string, SyncTagEnum> StaticFields =
            new Dictionary<string, SyncTagEnum>()
            {
                { "gcb", GCB },
            };

            private string _value;

            public SyncTagEnum()
            {

            }

            public SyncTagEnum(string value)
            {
                _value = value;
            }

            public static SyncTagEnum FromValue(string value)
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

                if (this.Equals(obj as SyncTagEnum))
                {
                    return true;
                }

                return false;
            }

            public bool Equals(SyncTagEnum obj)
            {
                if ((object)obj == null)
                {
                    return false;
                }
                return StringComparer.OrdinalIgnoreCase.Equals(this._value, obj.GetValue());
            }

            public static bool operator ==(SyncTagEnum a, SyncTagEnum b)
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

            public static bool operator !=(SyncTagEnum a, SyncTagEnum b)
            {
                return !(a == b);
            }
        }



        /// <summary>
        /// - 参数解释：云连接实例的同步标签，用于标识需要同步的资源类型。 - 约束限制：不涉及。 - 取值范围：   - gcb: 同步全域互联带宽 - 默认取值：无。
        /// </summary>
        [JsonProperty("sync_tag", NullValueHandling = NullValueHandling.Ignore)]
        public List<SyncTagEnum> SyncTag { get; set; }


        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CloudConnectionSyncTagValue {\n");
            sb.Append("  syncTag: ").Append(SyncTag).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as CloudConnectionSyncTagValue);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(CloudConnectionSyncTagValue input)
        {
            if (input == null) return false;
            if (this.SyncTag != input.SyncTag || (this.SyncTag != null && input.SyncTag != null && !this.SyncTag.SequenceEqual(input.SyncTag))) return false;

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
                hashCode = hashCode * 59 + this.SyncTag.GetHashCode();
                return hashCode;
            }
        }
    }
}
