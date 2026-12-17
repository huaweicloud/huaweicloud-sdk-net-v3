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
    /// 
    /// </summary>
    public class CloudConnectionUsedSceneValue 
    {
        /// <summary>
        /// - 参数解释：云连接实例的使用场景，用于标识云连接实例主要服务的业务类型。 - 约束限制：不涉及。 - 取值范围：   - vpc: 虚拟私有云，用于连接VPC网络，实现跨区域VPC互联   - er: 企业路由器 - 默认取值：vpc。
        /// </summary>
        /// <value>- 参数解释：云连接实例的使用场景，用于标识云连接实例主要服务的业务类型。 - 约束限制：不涉及。 - 取值范围：   - vpc: 虚拟私有云，用于连接VPC网络，实现跨区域VPC互联   - er: 企业路由器 - 默认取值：vpc。</value>
        [JsonConverter(typeof(EnumClassConverter<UsedSceneEnum>))]
        public class UsedSceneEnum
        {
            /// <summary>
            /// Enum VPC for value: vpc
            /// </summary>
            public static readonly UsedSceneEnum VPC = new UsedSceneEnum("vpc");

            /// <summary>
            /// Enum ER for value: er
            /// </summary>
            public static readonly UsedSceneEnum ER = new UsedSceneEnum("er");

            private static readonly Dictionary<string, UsedSceneEnum> StaticFields =
            new Dictionary<string, UsedSceneEnum>()
            {
                { "vpc", VPC },
                { "er", ER },
            };

            private string _value;

            public UsedSceneEnum()
            {

            }

            public UsedSceneEnum(string value)
            {
                _value = value;
            }

            public static UsedSceneEnum FromValue(string value)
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

                if (this.Equals(obj as UsedSceneEnum))
                {
                    return true;
                }

                return false;
            }

            public bool Equals(UsedSceneEnum obj)
            {
                if ((object)obj == null)
                {
                    return false;
                }
                return StringComparer.OrdinalIgnoreCase.Equals(this._value, obj.GetValue());
            }

            public static bool operator ==(UsedSceneEnum a, UsedSceneEnum b)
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

            public static bool operator !=(UsedSceneEnum a, UsedSceneEnum b)
            {
                return !(a == b);
            }
        }


        /// <summary>
        /// - 参数解释：云连接实例的使用场景，用于标识云连接实例主要服务的业务类型。 - 约束限制：不涉及。 - 取值范围：   - vpc: 虚拟私有云，用于连接VPC网络，实现跨区域VPC互联   - er: 企业路由器 - 默认取值：vpc。
        /// </summary>
        [JsonProperty("used_scene", NullValueHandling = NullValueHandling.Ignore)]
        public UsedSceneEnum UsedScene { get; set; }


        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class CloudConnectionUsedSceneValue {\n");
            sb.Append("  usedScene: ").Append(UsedScene).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as CloudConnectionUsedSceneValue);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(CloudConnectionUsedSceneValue input)
        {
            if (input == null) return false;
            if (this.UsedScene != input.UsedScene) return false;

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
                hashCode = hashCode * 59 + this.UsedScene.GetHashCode();
                return hashCode;
            }
        }
    }
}
