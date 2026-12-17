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
    /// Request Object
    /// </summary>
    public class ListFrequencyControlRuleRequest 
    {
        /// <summary>
        /// 防护区域，默认0。 - 0：大陆。 - 1：海外。
        /// </summary>
        /// <value>防护区域，默认0。 - 0：大陆。 - 1：海外。</value>
        [JsonConverter(typeof(EnumClassConverter<OverseasTypeEnum>))]
        public class OverseasTypeEnum
        {
            /// <summary>
            /// Enum NUMBER_1 for value: 1
            /// </summary>
            public static readonly OverseasTypeEnum NUMBER_1 = new OverseasTypeEnum(1);

            /// <summary>
            /// Enum NUMBER_0 for value: 0
            /// </summary>
            public static readonly OverseasTypeEnum NUMBER_0 = new OverseasTypeEnum(0);

            private static readonly Dictionary<int?, OverseasTypeEnum> StaticFields =
            new Dictionary<int?, OverseasTypeEnum>()
            {
                { 1, NUMBER_1 },
                { 0, NUMBER_0 },
            };

            private int? _value;

            public OverseasTypeEnum()
            {

            }

            public OverseasTypeEnum(int? value)
            {
                _value = value;
            }

            public static OverseasTypeEnum FromValue(int? value)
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

            public int? GetValue()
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

                if (this.Equals(obj as OverseasTypeEnum))
                {
                    return true;
                }

                return false;
            }

            public bool Equals(OverseasTypeEnum obj)
            {
                if ((object)obj == null)
                {
                    return false;
                }
                return StringComparer.OrdinalIgnoreCase.Equals(this._value, obj.GetValue());
            }

            public static bool operator ==(OverseasTypeEnum a, OverseasTypeEnum b)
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

            public static bool operator !=(OverseasTypeEnum a, OverseasTypeEnum b)
            {
                return !(a == b);
            }
        }


        /// <summary>
        /// 域名
        /// </summary>
        [SDKProperty("domain_name", IsQuery = true)]
        [JsonProperty("domain_name", NullValueHandling = NullValueHandling.Ignore)]
        public string DomainName { get; set; }

        /// <summary>
        /// 防护区域，默认0。 - 0：大陆。 - 1：海外。
        /// </summary>
        [SDKProperty("overseas_type", IsQuery = true)]
        [JsonProperty("overseas_type", NullValueHandling = NullValueHandling.Ignore)]
        public OverseasTypeEnum OverseasType { get; set; }


        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ListFrequencyControlRuleRequest {\n");
            sb.Append("  domainName: ").Append(DomainName).Append("\n");
            sb.Append("  overseasType: ").Append(OverseasType).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ListFrequencyControlRuleRequest);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ListFrequencyControlRuleRequest input)
        {
            if (input == null) return false;
            if (this.DomainName != input.DomainName || (this.DomainName != null && !this.DomainName.Equals(input.DomainName))) return false;
            if (this.OverseasType != input.OverseasType) return false;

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
                if (this.DomainName != null) hashCode = hashCode * 59 + this.DomainName.GetHashCode();
                hashCode = hashCode * 59 + this.OverseasType.GetHashCode();
                return hashCode;
            }
        }
    }
}
