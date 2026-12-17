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
    public class ShowMetricDisplayConfigResponse : SdkResponse
    {
        /// <summary>
        /// **参数解释** 指标数据是否存储在当前区域。 **取值范围** - local：指标数据存储在当前区域。 - remote：指标数据存储不在当前区域[，请前往新加坡查看指标数据](tag:hk)。 - none：未对接CES,无相关数据。 
        /// </summary>
        /// <value>**参数解释** 指标数据是否存储在当前区域。 **取值范围** - local：指标数据存储在当前区域。 - remote：指标数据存储不在当前区域[，请前往新加坡查看指标数据](tag:hk)。 - none：未对接CES,无相关数据。 </value>
        [JsonConverter(typeof(EnumClassConverter<StorageRegionEnum>))]
        public class StorageRegionEnum
        {
            /// <summary>
            /// Enum LOCAL for value: local
            /// </summary>
            public static readonly StorageRegionEnum LOCAL = new StorageRegionEnum("local");

            /// <summary>
            /// Enum REMOTE for value: remote
            /// </summary>
            public static readonly StorageRegionEnum REMOTE = new StorageRegionEnum("remote");

            /// <summary>
            /// Enum NONE for value: none
            /// </summary>
            public static readonly StorageRegionEnum NONE = new StorageRegionEnum("none");

            private static readonly Dictionary<string, StorageRegionEnum> StaticFields =
            new Dictionary<string, StorageRegionEnum>()
            {
                { "local", LOCAL },
                { "remote", REMOTE },
                { "none", NONE },
            };

            private string _value;

            public StorageRegionEnum()
            {

            }

            public StorageRegionEnum(string value)
            {
                _value = value;
            }

            public static StorageRegionEnum FromValue(string value)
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

                if (this.Equals(obj as StorageRegionEnum))
                {
                    return true;
                }

                return false;
            }

            public bool Equals(StorageRegionEnum obj)
            {
                if ((object)obj == null)
                {
                    return false;
                }
                return StringComparer.OrdinalIgnoreCase.Equals(this._value, obj.GetValue());
            }

            public static bool operator ==(StorageRegionEnum a, StorageRegionEnum b)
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

            public static bool operator !=(StorageRegionEnum a, StorageRegionEnum b)
            {
                return !(a == b);
            }
        }


        /// <summary>
        /// **参数解释** 指标数据是否存储在当前区域。 **取值范围** - local：指标数据存储在当前区域。 - remote：指标数据存储不在当前区域[，请前往新加坡查看指标数据](tag:hk)。 - none：未对接CES,无相关数据。 
        /// </summary>
        [JsonProperty("storage_region", NullValueHandling = NullValueHandling.Ignore)]
        public StorageRegionEnum StorageRegion { get; set; }


        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ShowMetricDisplayConfigResponse {\n");
            sb.Append("  storageRegion: ").Append(StorageRegion).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ShowMetricDisplayConfigResponse);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ShowMetricDisplayConfigResponse input)
        {
            if (input == null) return false;
            if (this.StorageRegion != input.StorageRegion) return false;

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
                hashCode = hashCode * 59 + this.StorageRegion.GetHashCode();
                return hashCode;
            }
        }
    }
}
