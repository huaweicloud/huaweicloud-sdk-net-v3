using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.Workspace.V2.Model
{
    /// <summary>
    /// 进程内存信息。
    /// </summary>
    public class DesktopProcessMemoryInfo 
    {

        /// <summary>
        /// 工作集内存大小，单位字节。
        /// </summary>
        [JsonProperty("working_set_bytes", NullValueHandling = NullValueHandling.Ignore)]
        public long? WorkingSetBytes { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class DesktopProcessMemoryInfo {\n");
            sb.Append("  workingSetBytes: ").Append(WorkingSetBytes).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as DesktopProcessMemoryInfo);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(DesktopProcessMemoryInfo input)
        {
            if (input == null) return false;
            if (this.WorkingSetBytes != input.WorkingSetBytes || (this.WorkingSetBytes != null && !this.WorkingSetBytes.Equals(input.WorkingSetBytes))) return false;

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
                if (this.WorkingSetBytes != null) hashCode = hashCode * 59 + this.WorkingSetBytes.GetHashCode();
                return hashCode;
            }
        }
    }
}
