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
    /// 进程GPU信息。
    /// </summary>
    public class DesktopProcessGpuInfo 
    {

        /// <summary>
        /// GPU占用率。
        /// </summary>
        [JsonProperty("utilization_percent", NullValueHandling = NullValueHandling.Ignore)]
        public double? UtilizationPercent { get; set; }

        /// <summary>
        /// GPU显存使用量，单位字节。
        /// </summary>
        [JsonProperty("memory_bytes", NullValueHandling = NullValueHandling.Ignore)]
        public long? MemoryBytes { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class DesktopProcessGpuInfo {\n");
            sb.Append("  utilizationPercent: ").Append(UtilizationPercent).Append("\n");
            sb.Append("  memoryBytes: ").Append(MemoryBytes).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as DesktopProcessGpuInfo);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(DesktopProcessGpuInfo input)
        {
            if (input == null) return false;
            if (this.UtilizationPercent != input.UtilizationPercent || (this.UtilizationPercent != null && !this.UtilizationPercent.Equals(input.UtilizationPercent))) return false;
            if (this.MemoryBytes != input.MemoryBytes || (this.MemoryBytes != null && !this.MemoryBytes.Equals(input.MemoryBytes))) return false;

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
                if (this.UtilizationPercent != null) hashCode = hashCode * 59 + this.UtilizationPercent.GetHashCode();
                if (this.MemoryBytes != null) hashCode = hashCode * 59 + this.MemoryBytes.GetHashCode();
                return hashCode;
            }
        }
    }
}
