using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.Ecs.V2.Model
{
    /// <summary>
    /// 
    /// </summary>
    public class EventExecuteOptions 
    {
        /// <summary>
        /// Defines executor
        /// </summary>
        [JsonConverter(typeof(EnumClassConverter<ExecutorEnum>))]
        public class ExecutorEnum
        {
            /// <summary>
            /// Enum INTERNAL for value: internal
            /// </summary>
            public static readonly ExecutorEnum INTERNAL = new ExecutorEnum("internal");

            /// <summary>
            /// Enum EXTERNAL for value: external
            /// </summary>
            public static readonly ExecutorEnum EXTERNAL = new ExecutorEnum("external");

            private static readonly Dictionary<string, ExecutorEnum> StaticFields =
            new Dictionary<string, ExecutorEnum>()
            {
                { "internal", INTERNAL },
                { "external", EXTERNAL },
            };

            private string _value;

            public ExecutorEnum()
            {

            }

            public ExecutorEnum(string value)
            {
                _value = value;
            }

            public static ExecutorEnum FromValue(string value)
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

                if (this.Equals(obj as ExecutorEnum))
                {
                    return true;
                }

                return false;
            }

            public bool Equals(ExecutorEnum obj)
            {
                if ((object)obj == null)
                {
                    return false;
                }
                return StringComparer.OrdinalIgnoreCase.Equals(this._value, obj.GetValue());
            }

            public static bool operator ==(ExecutorEnum a, ExecutorEnum b)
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

            public static bool operator !=(ExecutorEnum a, ExecutorEnum b)
            {
                return !(a == b);
            }
        }


        /// <summary>
        /// 宿主机ID
        /// </summary>
        [JsonProperty("host_id", NullValueHandling = NullValueHandling.Ignore)]
        public string HostId { get; set; }

        /// <summary>
        /// 本地盘设备名
        /// </summary>
        [JsonProperty("device", NullValueHandling = NullValueHandling.Ignore)]
        public string Device { get; set; }

        /// <summary>
        /// 本地盘挂载唯一标识
        /// </summary>
        [JsonProperty("wwn", NullValueHandling = NullValueHandling.Ignore)]
        public string Wwn { get; set; }

        /// <summary>
        /// 本地盘序列号
        /// </summary>
        [JsonProperty("serial_number", NullValueHandling = NullValueHandling.Ignore)]
        public string SerialNumber { get; set; }

        /// <summary>
        /// flavorID
        /// </summary>
        [JsonProperty("resize_target_flavor_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ResizeTargetFlavorId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("executor", NullValueHandling = NullValueHandling.Ignore)]
        public ExecutorEnum Executor { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("user_visible", NullValueHandling = NullValueHandling.Ignore)]
        public bool? UserVisible { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class EventExecuteOptions {\n");
            sb.Append("  hostId: ").Append(HostId).Append("\n");
            sb.Append("  device: ").Append(Device).Append("\n");
            sb.Append("  wwn: ").Append(Wwn).Append("\n");
            sb.Append("  serialNumber: ").Append(SerialNumber).Append("\n");
            sb.Append("  resizeTargetFlavorId: ").Append(ResizeTargetFlavorId).Append("\n");
            sb.Append("  executor: ").Append(Executor).Append("\n");
            sb.Append("  userVisible: ").Append(UserVisible).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as EventExecuteOptions);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(EventExecuteOptions input)
        {
            if (input == null) return false;
            if (this.HostId != input.HostId || (this.HostId != null && !this.HostId.Equals(input.HostId))) return false;
            if (this.Device != input.Device || (this.Device != null && !this.Device.Equals(input.Device))) return false;
            if (this.Wwn != input.Wwn || (this.Wwn != null && !this.Wwn.Equals(input.Wwn))) return false;
            if (this.SerialNumber != input.SerialNumber || (this.SerialNumber != null && !this.SerialNumber.Equals(input.SerialNumber))) return false;
            if (this.ResizeTargetFlavorId != input.ResizeTargetFlavorId || (this.ResizeTargetFlavorId != null && !this.ResizeTargetFlavorId.Equals(input.ResizeTargetFlavorId))) return false;
            if (this.Executor != input.Executor) return false;
            if (this.UserVisible != input.UserVisible || (this.UserVisible != null && !this.UserVisible.Equals(input.UserVisible))) return false;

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
                if (this.HostId != null) hashCode = hashCode * 59 + this.HostId.GetHashCode();
                if (this.Device != null) hashCode = hashCode * 59 + this.Device.GetHashCode();
                if (this.Wwn != null) hashCode = hashCode * 59 + this.Wwn.GetHashCode();
                if (this.SerialNumber != null) hashCode = hashCode * 59 + this.SerialNumber.GetHashCode();
                if (this.ResizeTargetFlavorId != null) hashCode = hashCode * 59 + this.ResizeTargetFlavorId.GetHashCode();
                hashCode = hashCode * 59 + this.Executor.GetHashCode();
                if (this.UserVisible != null) hashCode = hashCode * 59 + this.UserVisible.GetHashCode();
                return hashCode;
            }
        }
    }
}
