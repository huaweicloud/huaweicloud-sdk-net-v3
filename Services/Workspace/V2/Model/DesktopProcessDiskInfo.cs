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
    /// 进程磁盘信息。
    /// </summary>
    public class DesktopProcessDiskInfo 
    {

        /// <summary>
        /// 每秒磁盘读字节数。
        /// </summary>
        [JsonProperty("io_read_bytes_per_sec", NullValueHandling = NullValueHandling.Ignore)]
        public long? IoReadBytesPerSec { get; set; }

        /// <summary>
        /// 每秒磁盘写字节数。
        /// </summary>
        [JsonProperty("io_write_bytes_per_sec", NullValueHandling = NullValueHandling.Ignore)]
        public long? IoWriteBytesPerSec { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class DesktopProcessDiskInfo {\n");
            sb.Append("  ioReadBytesPerSec: ").Append(IoReadBytesPerSec).Append("\n");
            sb.Append("  ioWriteBytesPerSec: ").Append(IoWriteBytesPerSec).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as DesktopProcessDiskInfo);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(DesktopProcessDiskInfo input)
        {
            if (input == null) return false;
            if (this.IoReadBytesPerSec != input.IoReadBytesPerSec || (this.IoReadBytesPerSec != null && !this.IoReadBytesPerSec.Equals(input.IoReadBytesPerSec))) return false;
            if (this.IoWriteBytesPerSec != input.IoWriteBytesPerSec || (this.IoWriteBytesPerSec != null && !this.IoWriteBytesPerSec.Equals(input.IoWriteBytesPerSec))) return false;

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
                if (this.IoReadBytesPerSec != null) hashCode = hashCode * 59 + this.IoReadBytesPerSec.GetHashCode();
                if (this.IoWriteBytesPerSec != null) hashCode = hashCode * 59 + this.IoWriteBytesPerSec.GetHashCode();
                return hashCode;
            }
        }
    }
}
