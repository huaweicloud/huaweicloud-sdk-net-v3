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
    public class Event 
    {
        /// <summary>
        /// 事件类型
        /// </summary>
        /// <value>事件类型</value>
        [JsonConverter(typeof(EnumClassConverter<TypeEnum>))]
        public class TypeEnum
        {
            /// <summary>
            /// Enum INSTANCE_REBOOT for value: instance-reboot
            /// </summary>
            public static readonly TypeEnum INSTANCE_REBOOT = new TypeEnum("instance-reboot");

            /// <summary>
            /// Enum INSTANCE_STOP for value: instance-stop
            /// </summary>
            public static readonly TypeEnum INSTANCE_STOP = new TypeEnum("instance-stop");

            /// <summary>
            /// Enum INSTANCE_MIGRATE for value: instance-migrate
            /// </summary>
            public static readonly TypeEnum INSTANCE_MIGRATE = new TypeEnum("instance-migrate");

            /// <summary>
            /// Enum INSTANCE_REDEPLOY for value: instance-redeploy
            /// </summary>
            public static readonly TypeEnum INSTANCE_REDEPLOY = new TypeEnum("instance-redeploy");

            /// <summary>
            /// Enum INSTANCE_RESIZE for value: instance-resize
            /// </summary>
            public static readonly TypeEnum INSTANCE_RESIZE = new TypeEnum("instance-resize");

            /// <summary>
            /// Enum LOCALDISK_RECOVERY for value: localdisk-recovery
            /// </summary>
            public static readonly TypeEnum LOCALDISK_RECOVERY = new TypeEnum("localdisk-recovery");

            /// <summary>
            /// Enum SYSTEM_MAINTENANCE for value: system-maintenance
            /// </summary>
            public static readonly TypeEnum SYSTEM_MAINTENANCE = new TypeEnum("system-maintenance");

            /// <summary>
            /// Enum INSTANCE_LIVEMIGRATE for value: instance-livemigrate
            /// </summary>
            public static readonly TypeEnum INSTANCE_LIVEMIGRATE = new TypeEnum("instance-livemigrate");

            /// <summary>
            /// Enum INSTANCE_EVACUATE for value: instance-evacuate
            /// </summary>
            public static readonly TypeEnum INSTANCE_EVACUATE = new TypeEnum("instance-evacuate");

            /// <summary>
            /// Enum SYSTEM_REBOOT for value: system-reboot
            /// </summary>
            public static readonly TypeEnum SYSTEM_REBOOT = new TypeEnum("system-reboot");

            private static readonly Dictionary<string, TypeEnum> StaticFields =
            new Dictionary<string, TypeEnum>()
            {
                { "instance-reboot", INSTANCE_REBOOT },
                { "instance-stop", INSTANCE_STOP },
                { "instance-migrate", INSTANCE_MIGRATE },
                { "instance-redeploy", INSTANCE_REDEPLOY },
                { "instance-resize", INSTANCE_RESIZE },
                { "localdisk-recovery", LOCALDISK_RECOVERY },
                { "system-maintenance", SYSTEM_MAINTENANCE },
                { "instance-livemigrate", INSTANCE_LIVEMIGRATE },
                { "instance-evacuate", INSTANCE_EVACUATE },
                { "system-reboot", SYSTEM_REBOOT },
            };

            private string _value;

            public TypeEnum()
            {

            }

            public TypeEnum(string value)
            {
                _value = value;
            }

            public static TypeEnum FromValue(string value)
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

                if (this.Equals(obj as TypeEnum))
                {
                    return true;
                }

                return false;
            }

            public bool Equals(TypeEnum obj)
            {
                if ((object)obj == null)
                {
                    return false;
                }
                return StringComparer.OrdinalIgnoreCase.Equals(this._value, obj.GetValue());
            }

            public static bool operator ==(TypeEnum a, TypeEnum b)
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

            public static bool operator !=(TypeEnum a, TypeEnum b)
            {
                return !(a == b);
            }
        }

        /// <summary>
        /// 事件状态
        /// </summary>
        /// <value>事件状态</value>
        [JsonConverter(typeof(EnumClassConverter<StateEnum>))]
        public class StateEnum
        {
            /// <summary>
            /// Enum INQUIRING for value: inquiring
            /// </summary>
            public static readonly StateEnum INQUIRING = new StateEnum("inquiring");

            /// <summary>
            /// Enum SCHEDULED for value: scheduled
            /// </summary>
            public static readonly StateEnum SCHEDULED = new StateEnum("scheduled");

            /// <summary>
            /// Enum EXECUTING for value: executing
            /// </summary>
            public static readonly StateEnum EXECUTING = new StateEnum("executing");

            /// <summary>
            /// Enum COMPLETED for value: completed
            /// </summary>
            public static readonly StateEnum COMPLETED = new StateEnum("completed");

            /// <summary>
            /// Enum FAILED for value: failed
            /// </summary>
            public static readonly StateEnum FAILED = new StateEnum("failed");

            /// <summary>
            /// Enum CANCELED for value: canceled
            /// </summary>
            public static readonly StateEnum CANCELED = new StateEnum("canceled");

            private static readonly Dictionary<string, StateEnum> StaticFields =
            new Dictionary<string, StateEnum>()
            {
                { "inquiring", INQUIRING },
                { "scheduled", SCHEDULED },
                { "executing", EXECUTING },
                { "completed", COMPLETED },
                { "failed", FAILED },
                { "canceled", CANCELED },
            };

            private string _value;

            public StateEnum()
            {

            }

            public StateEnum(string value)
            {
                _value = value;
            }

            public static StateEnum FromValue(string value)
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

                if (this.Equals(obj as StateEnum))
                {
                    return true;
                }

                return false;
            }

            public bool Equals(StateEnum obj)
            {
                if ((object)obj == null)
                {
                    return false;
                }
                return StringComparer.OrdinalIgnoreCase.Equals(this._value, obj.GetValue());
            }

            public static bool operator ==(StateEnum a, StateEnum b)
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

            public static bool operator !=(StateEnum a, StateEnum b)
            {
                return !(a == b);
            }
        }


        /// <summary>
        /// 事件类型
        /// </summary>
        [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
        public TypeEnum Type { get; set; }
        /// <summary>
        /// 事件状态
        /// </summary>
        [JsonProperty("state", NullValueHandling = NullValueHandling.Ignore)]
        public StateEnum State { get; set; }
        /// <summary>
        /// 事件计划执行开始时间
        /// </summary>
        [JsonProperty("not_before", NullValueHandling = NullValueHandling.Ignore)]
        public string NotBefore { get; set; }

        /// <summary>
        /// 事件计划执行完成时间
        /// </summary>
        [JsonProperty("not_after", NullValueHandling = NullValueHandling.Ignore)]
        public string NotAfter { get; set; }

        /// <summary>
        /// 事件计划执行开始时间deadline
        /// </summary>
        [JsonProperty("not_before_deadline", NullValueHandling = NullValueHandling.Ignore)]
        public string NotBeforeDeadline { get; set; }

        /// <summary>
        /// 事件描述
        /// </summary>
        [JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
        public string Description { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("execute_options", NullValueHandling = NullValueHandling.Ignore)]
        public EventExecuteOptions ExecuteOptions { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class Event {\n");
            sb.Append("  type: ").Append(Type).Append("\n");
            sb.Append("  state: ").Append(State).Append("\n");
            sb.Append("  notBefore: ").Append(NotBefore).Append("\n");
            sb.Append("  notAfter: ").Append(NotAfter).Append("\n");
            sb.Append("  notBeforeDeadline: ").Append(NotBeforeDeadline).Append("\n");
            sb.Append("  description: ").Append(Description).Append("\n");
            sb.Append("  executeOptions: ").Append(ExecuteOptions).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as Event);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(Event input)
        {
            if (input == null) return false;
            if (this.Type != input.Type) return false;
            if (this.State != input.State) return false;
            if (this.NotBefore != input.NotBefore || (this.NotBefore != null && !this.NotBefore.Equals(input.NotBefore))) return false;
            if (this.NotAfter != input.NotAfter || (this.NotAfter != null && !this.NotAfter.Equals(input.NotAfter))) return false;
            if (this.NotBeforeDeadline != input.NotBeforeDeadline || (this.NotBeforeDeadline != null && !this.NotBeforeDeadline.Equals(input.NotBeforeDeadline))) return false;
            if (this.Description != input.Description || (this.Description != null && !this.Description.Equals(input.Description))) return false;
            if (this.ExecuteOptions != input.ExecuteOptions || (this.ExecuteOptions != null && !this.ExecuteOptions.Equals(input.ExecuteOptions))) return false;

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
                hashCode = hashCode * 59 + this.Type.GetHashCode();
                hashCode = hashCode * 59 + this.State.GetHashCode();
                if (this.NotBefore != null) hashCode = hashCode * 59 + this.NotBefore.GetHashCode();
                if (this.NotAfter != null) hashCode = hashCode * 59 + this.NotAfter.GetHashCode();
                if (this.NotBeforeDeadline != null) hashCode = hashCode * 59 + this.NotBeforeDeadline.GetHashCode();
                if (this.Description != null) hashCode = hashCode * 59 + this.Description.GetHashCode();
                if (this.ExecuteOptions != null) hashCode = hashCode * 59 + this.ExecuteOptions.GetHashCode();
                return hashCode;
            }
        }
    }
}
