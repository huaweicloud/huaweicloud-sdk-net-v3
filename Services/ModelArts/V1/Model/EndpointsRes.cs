using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.ModelArts.V1.Model
{
    /// <summary>
    /// Jupyter、Code-Server、本地IDE（如VS Code）或通过SSH远程接入Notebook实例时需要的相关配置。
    /// </summary>
    public class EndpointsRes 
    {
        /// <summary>
        /// **参数解释**：访问Notebook的途径。 **取值范围**：枚举类型，取值如下： - SSH：可以通过SSH协议远程连接Notebook。 - NOTEBOOK：可以通过Jupyter方式接入Notebook。（创建接口不返回） - CODE_SERVER：可以通过Code-Server方式接入Notebook。（创建接口不返回）
        /// </summary>
        /// <value>**参数解释**：访问Notebook的途径。 **取值范围**：枚举类型，取值如下： - SSH：可以通过SSH协议远程连接Notebook。 - NOTEBOOK：可以通过Jupyter方式接入Notebook。（创建接口不返回） - CODE_SERVER：可以通过Code-Server方式接入Notebook。（创建接口不返回）</value>
        [JsonConverter(typeof(EnumClassConverter<ServiceEnum>))]
        public class ServiceEnum
        {
            /// <summary>
            /// Enum NOTEBOOK for value: NOTEBOOK
            /// </summary>
            public static readonly ServiceEnum NOTEBOOK = new ServiceEnum("NOTEBOOK");

            /// <summary>
            /// Enum SSH for value: SSH
            /// </summary>
            public static readonly ServiceEnum SSH = new ServiceEnum("SSH");

            /// <summary>
            /// Enum CODE_SERVER for value: CODE_SERVER
            /// </summary>
            public static readonly ServiceEnum CODE_SERVER = new ServiceEnum("CODE_SERVER");

            private static readonly Dictionary<string, ServiceEnum> StaticFields =
            new Dictionary<string, ServiceEnum>()
            {
                { "NOTEBOOK", NOTEBOOK },
                { "SSH", SSH },
                { "CODE_SERVER", CODE_SERVER },
            };

            private string _value;

            public ServiceEnum()
            {

            }

            public ServiceEnum(string value)
            {
                _value = value;
            }

            public static ServiceEnum FromValue(string value)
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

                if (this.Equals(obj as ServiceEnum))
                {
                    return true;
                }

                return false;
            }

            public bool Equals(ServiceEnum obj)
            {
                if ((object)obj == null)
                {
                    return false;
                }
                return StringComparer.OrdinalIgnoreCase.Equals(this._value, obj.GetValue());
            }

            public static bool operator ==(ServiceEnum a, ServiceEnum b)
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

            public static bool operator !=(ServiceEnum a, ServiceEnum b)
            {
                return !(a == b);
            }
        }


        /// <summary>
        /// **参数解释**：访问Notebook的途径。 **取值范围**：枚举类型，取值如下： - NOTEBOOK：可以通过https协议访问Notebook。 - SSH：可以通过SSH协议远程连接Notebook。
        /// </summary>
        [JsonProperty("dev_service", NullValueHandling = NullValueHandling.Ignore)]
        public string DevService { get; set; }

        /// <summary>
        /// **参数解释**：SSH密钥对名称列表，允许设置多个密钥对实现同时对SSH实例的访问。 **取值范围**：不涉及。
        /// </summary>
        [JsonProperty("key_pair_names", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> KeyPairNames { get; set; }

        /// <summary>
        /// **参数解释**：访问Notebook的途径。 **取值范围**：枚举类型，取值如下： - SSH：可以通过SSH协议远程连接Notebook。 - NOTEBOOK：可以通过Jupyter方式接入Notebook。（创建接口不返回） - CODE_SERVER：可以通过Code-Server方式接入Notebook。（创建接口不返回）
        /// </summary>
        [JsonProperty("service", NullValueHandling = NullValueHandling.Ignore)]
        public ServiceEnum Service { get; set; }
        /// <summary>
        /// **参数解释**：实例私有IP地址。 **取值范围**：不涉及。
        /// </summary>
        [JsonProperty("uri", NullValueHandling = NullValueHandling.Ignore)]
        public string Uri { get; set; }

        /// <summary>
        /// **参数解释**：返回Jupyter或Code-Server使用的版本号 **取值范围**：不涉及。
        /// </summary>
        [JsonProperty("version", NullValueHandling = NullValueHandling.Ignore)]
        public string Version { get; set; }

        /// <summary>
        /// **参数解释**：通过应用专属URL直接打开应用进入远程开发模式 **取值范围**：不涉及。
        /// </summary>
        [JsonProperty("extensions", NullValueHandling = NullValueHandling.Ignore)]
        public Dictionary<string, string> Extensions { get; set; }

        /// <summary>
        /// **参数解释**：允许通过SSH协议访问Notebook的公网IP地址白名单列表，默认都可以访问。当配置指定IP后，则仅允许IP所在的客户端实现对Notebook的访问。 **取值范围**：不涉及。
        /// </summary>
        [JsonProperty("allowed_access_ips", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> AllowedAccessIps { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class EndpointsRes {\n");
            sb.Append("  devService: ").Append(DevService).Append("\n");
            sb.Append("  keyPairNames: ").Append(KeyPairNames).Append("\n");
            sb.Append("  service: ").Append(Service).Append("\n");
            sb.Append("  uri: ").Append(Uri).Append("\n");
            sb.Append("  version: ").Append(Version).Append("\n");
            sb.Append("  extensions: ").Append(Extensions).Append("\n");
            sb.Append("  allowedAccessIps: ").Append(AllowedAccessIps).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as EndpointsRes);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(EndpointsRes input)
        {
            if (input == null) return false;
            if (this.DevService != input.DevService || (this.DevService != null && !this.DevService.Equals(input.DevService))) return false;
            if (this.KeyPairNames != input.KeyPairNames || (this.KeyPairNames != null && input.KeyPairNames != null && !this.KeyPairNames.SequenceEqual(input.KeyPairNames))) return false;
            if (this.Service != input.Service) return false;
            if (this.Uri != input.Uri || (this.Uri != null && !this.Uri.Equals(input.Uri))) return false;
            if (this.Version != input.Version || (this.Version != null && !this.Version.Equals(input.Version))) return false;
            if (this.Extensions != input.Extensions || (this.Extensions != null && input.Extensions != null && !this.Extensions.SequenceEqual(input.Extensions))) return false;
            if (this.AllowedAccessIps != input.AllowedAccessIps || (this.AllowedAccessIps != null && input.AllowedAccessIps != null && !this.AllowedAccessIps.SequenceEqual(input.AllowedAccessIps))) return false;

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
                if (this.DevService != null) hashCode = hashCode * 59 + this.DevService.GetHashCode();
                if (this.KeyPairNames != null) hashCode = hashCode * 59 + this.KeyPairNames.GetHashCode();
                hashCode = hashCode * 59 + this.Service.GetHashCode();
                if (this.Uri != null) hashCode = hashCode * 59 + this.Uri.GetHashCode();
                if (this.Version != null) hashCode = hashCode * 59 + this.Version.GetHashCode();
                if (this.Extensions != null) hashCode = hashCode * 59 + this.Extensions.GetHashCode();
                if (this.AllowedAccessIps != null) hashCode = hashCode * 59 + this.AllowedAccessIps.GetHashCode();
                return hashCode;
            }
        }
    }
}
