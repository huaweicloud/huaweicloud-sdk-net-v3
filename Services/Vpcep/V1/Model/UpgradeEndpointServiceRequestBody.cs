using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.Vpcep.V1.Model
{
    /// <summary>
    /// 升级终端节点服务接口请求结构体
    /// </summary>
    public class UpgradeEndpointServiceRequestBody 
    {
        /// <summary>
        /// 请求动作，取值：upgrade - 升级；rollback - 升级回滚。
        /// </summary>
        /// <value>请求动作，取值：upgrade - 升级；rollback - 升级回滚。</value>
        [JsonConverter(typeof(EnumClassConverter<ActionEnum>))]
        public class ActionEnum
        {
            /// <summary>
            /// Enum UPGRADE for value: upgrade
            /// </summary>
            public static readonly ActionEnum UPGRADE = new ActionEnum("upgrade");

            /// <summary>
            /// Enum ROLLBACK for value: rollback
            /// </summary>
            public static readonly ActionEnum ROLLBACK = new ActionEnum("rollback");

            private static readonly Dictionary<string, ActionEnum> StaticFields =
            new Dictionary<string, ActionEnum>()
            {
                { "upgrade", UPGRADE },
                { "rollback", ROLLBACK },
            };

            private string _value;

            public ActionEnum()
            {

            }

            public ActionEnum(string value)
            {
                _value = value;
            }

            public static ActionEnum FromValue(string value)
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

                if (this.Equals(obj as ActionEnum))
                {
                    return true;
                }

                return false;
            }

            public bool Equals(ActionEnum obj)
            {
                if ((object)obj == null)
                {
                    return false;
                }
                return StringComparer.OrdinalIgnoreCase.Equals(this._value, obj.GetValue());
            }

            public static bool operator ==(ActionEnum a, ActionEnum b)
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

            public static bool operator !=(ActionEnum a, ActionEnum b)
            {
                return !(a == b);
            }
        }


        /// <summary>
        /// 请求动作，取值：upgrade - 升级；rollback - 升级回滚。
        /// </summary>
        [JsonProperty("action", NullValueHandling = NullValueHandling.Ignore)]
        public ActionEnum Action { get; set; }
        /// <summary>
        /// 升级后是否开启多后端服务模式，开启后EPS不支持端口映射功能。 false, 关闭，默认。 true, 打开。 说明： 如需使用“多后端服务模式”功能，请提交工单申请开通使用。
        /// </summary>
        [JsonProperty("enable_multi_server", NullValueHandling = NullValueHandling.Ignore)]
        public bool? EnableMultiServer { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class UpgradeEndpointServiceRequestBody {\n");
            sb.Append("  action: ").Append(Action).Append("\n");
            sb.Append("  enableMultiServer: ").Append(EnableMultiServer).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as UpgradeEndpointServiceRequestBody);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(UpgradeEndpointServiceRequestBody input)
        {
            if (input == null) return false;
            if (this.Action != input.Action) return false;
            if (this.EnableMultiServer != input.EnableMultiServer || (this.EnableMultiServer != null && !this.EnableMultiServer.Equals(input.EnableMultiServer))) return false;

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
                hashCode = hashCode * 59 + this.Action.GetHashCode();
                if (this.EnableMultiServer != null) hashCode = hashCode * 59 + this.EnableMultiServer.GetHashCode();
                return hashCode;
            }
        }
    }
}
