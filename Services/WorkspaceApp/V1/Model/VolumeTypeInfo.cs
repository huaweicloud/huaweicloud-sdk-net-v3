using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.WorkspaceApp.V1.Model
{
    /// <summary>
    /// 
    /// </summary>
    public class VolumeTypeInfo 
    {
        /// <summary>
        /// 磁盘套餐可用性状态: * &#x60;CREATE_AND_EXPAND&#x60; - 创建和扩容 * &#x60;EXPAND_ONLY&#x60; - 仅扩容 * &#x60;NONE&#x60; - 不支持任何操作
        /// </summary>
        /// <value>磁盘套餐可用性状态: * &#x60;CREATE_AND_EXPAND&#x60; - 创建和扩容 * &#x60;EXPAND_ONLY&#x60; - 仅扩容 * &#x60;NONE&#x60; - 不支持任何操作</value>
        [JsonConverter(typeof(EnumClassConverter<SupportModeEnum>))]
        public class SupportModeEnum
        {
            /// <summary>
            /// Enum CREATE_AND_EXPAND for value: CREATE_AND_EXPAND
            /// </summary>
            public static readonly SupportModeEnum CREATE_AND_EXPAND = new SupportModeEnum("CREATE_AND_EXPAND");

            /// <summary>
            /// Enum EXPAND_ONLY for value: EXPAND_ONLY
            /// </summary>
            public static readonly SupportModeEnum EXPAND_ONLY = new SupportModeEnum("EXPAND_ONLY");

            /// <summary>
            /// Enum NONE for value: NONE
            /// </summary>
            public static readonly SupportModeEnum NONE = new SupportModeEnum("NONE");

            private static readonly Dictionary<string, SupportModeEnum> StaticFields =
            new Dictionary<string, SupportModeEnum>()
            {
                { "CREATE_AND_EXPAND", CREATE_AND_EXPAND },
                { "EXPAND_ONLY", EXPAND_ONLY },
                { "NONE", NONE },
            };

            private string _value;

            public SupportModeEnum()
            {

            }

            public SupportModeEnum(string value)
            {
                _value = value;
            }

            public static SupportModeEnum FromValue(string value)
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

                if (this.Equals(obj as SupportModeEnum))
                {
                    return true;
                }

                return false;
            }

            public bool Equals(SupportModeEnum obj)
            {
                if ((object)obj == null)
                {
                    return false;
                }
                return StringComparer.OrdinalIgnoreCase.Equals(this._value, obj.GetValue());
            }

            public static bool operator ==(SupportModeEnum a, SupportModeEnum b)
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

            public static bool operator !=(SupportModeEnum a, SupportModeEnum b)
            {
                return !(a == b);
            }
        }


        /// <summary>
        /// 磁盘套餐可用性状态: * &#x60;CREATE_AND_EXPAND&#x60; - 创建和扩容 * &#x60;EXPAND_ONLY&#x60; - 仅扩容 * &#x60;NONE&#x60; - 不支持任何操作
        /// </summary>
        [JsonProperty("support_mode", NullValueHandling = NullValueHandling.Ignore)]
        public SupportModeEnum SupportMode { get; set; }
        /// <summary>
        /// 资源规格编码。
        /// </summary>
        [JsonProperty("resource_spec_code", NullValueHandling = NullValueHandling.Ignore)]
        public string ResourceSpecCode { get; set; }

        /// <summary>
        /// 磁盘类型： - SSD：超高IO磁盘 - SAS：高IO磁盘
        /// </summary>
        [JsonProperty("volume_type", NullValueHandling = NullValueHandling.Ignore)]
        public string VolumeType { get; set; }

        /// <summary>
        /// 磁盘产品类型： - workspace
        /// </summary>
        [JsonProperty("volume_product_type", NullValueHandling = NullValueHandling.Ignore)]
        public string VolumeProductType { get; set; }

        /// <summary>
        /// 资源类型: -hws.resource.type.workspace.volume： 云办公桌面磁盘 -hws.resource.type.workspace.desktop： 云办公桌面 -hws.resource.type.workspace.appstream： 云应用 -hws.resource.type.workspace.appstreamsession： 云应用多会话
        /// </summary>
        [JsonProperty("resource_type", NullValueHandling = NullValueHandling.Ignore)]
        public string ResourceType { get; set; }

        /// <summary>
        /// 资源所属云服务类型编码： - hws.service.type.vdi - hws.service.type.marketplace
        /// </summary>
        [JsonProperty("cloud_service_type", NullValueHandling = NullValueHandling.Ignore)]
        public string CloudServiceType { get; set; }

        /// <summary>
        /// 磁盘中英文名称。
        /// </summary>
        [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
        public List<Dictionary<string, string>> Name { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("volume_type_extra_specs", NullValueHandling = NullValueHandling.Ignore)]
        public VolumeTypeExtraSpecs VolumeTypeExtraSpecs { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class VolumeTypeInfo {\n");
            sb.Append("  supportMode: ").Append(SupportMode).Append("\n");
            sb.Append("  resourceSpecCode: ").Append(ResourceSpecCode).Append("\n");
            sb.Append("  volumeType: ").Append(VolumeType).Append("\n");
            sb.Append("  volumeProductType: ").Append(VolumeProductType).Append("\n");
            sb.Append("  resourceType: ").Append(ResourceType).Append("\n");
            sb.Append("  cloudServiceType: ").Append(CloudServiceType).Append("\n");
            sb.Append("  name: ").Append(Name).Append("\n");
            sb.Append("  volumeTypeExtraSpecs: ").Append(VolumeTypeExtraSpecs).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as VolumeTypeInfo);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(VolumeTypeInfo input)
        {
            if (input == null) return false;
            if (this.SupportMode != input.SupportMode) return false;
            if (this.ResourceSpecCode != input.ResourceSpecCode || (this.ResourceSpecCode != null && !this.ResourceSpecCode.Equals(input.ResourceSpecCode))) return false;
            if (this.VolumeType != input.VolumeType || (this.VolumeType != null && !this.VolumeType.Equals(input.VolumeType))) return false;
            if (this.VolumeProductType != input.VolumeProductType || (this.VolumeProductType != null && !this.VolumeProductType.Equals(input.VolumeProductType))) return false;
            if (this.ResourceType != input.ResourceType || (this.ResourceType != null && !this.ResourceType.Equals(input.ResourceType))) return false;
            if (this.CloudServiceType != input.CloudServiceType || (this.CloudServiceType != null && !this.CloudServiceType.Equals(input.CloudServiceType))) return false;
            if (this.Name != input.Name || (this.Name != null && input.Name != null && !this.Name.SequenceEqual(input.Name))) return false;
            if (this.VolumeTypeExtraSpecs != input.VolumeTypeExtraSpecs || (this.VolumeTypeExtraSpecs != null && !this.VolumeTypeExtraSpecs.Equals(input.VolumeTypeExtraSpecs))) return false;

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
                hashCode = hashCode * 59 + this.SupportMode.GetHashCode();
                if (this.ResourceSpecCode != null) hashCode = hashCode * 59 + this.ResourceSpecCode.GetHashCode();
                if (this.VolumeType != null) hashCode = hashCode * 59 + this.VolumeType.GetHashCode();
                if (this.VolumeProductType != null) hashCode = hashCode * 59 + this.VolumeProductType.GetHashCode();
                if (this.ResourceType != null) hashCode = hashCode * 59 + this.ResourceType.GetHashCode();
                if (this.CloudServiceType != null) hashCode = hashCode * 59 + this.CloudServiceType.GetHashCode();
                if (this.Name != null) hashCode = hashCode * 59 + this.Name.GetHashCode();
                if (this.VolumeTypeExtraSpecs != null) hashCode = hashCode * 59 + this.VolumeTypeExtraSpecs.GetHashCode();
                return hashCode;
            }
        }
    }
}
