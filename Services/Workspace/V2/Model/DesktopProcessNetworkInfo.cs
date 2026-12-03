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
    /// 进程网络信息。
    /// </summary>
    public class DesktopProcessNetworkInfo 
    {

        /// <summary>
        /// 每秒网络发送字节数。
        /// </summary>
        [JsonProperty("send_bytes_per_sec", NullValueHandling = NullValueHandling.Ignore)]
        public long? SendBytesPerSec { get; set; }

        /// <summary>
        /// 每秒网络接收字节数。
        /// </summary>
        [JsonProperty("recv_bytes_per_sec", NullValueHandling = NullValueHandling.Ignore)]
        public long? RecvBytesPerSec { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class DesktopProcessNetworkInfo {\n");
            sb.Append("  sendBytesPerSec: ").Append(SendBytesPerSec).Append("\n");
            sb.Append("  recvBytesPerSec: ").Append(RecvBytesPerSec).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as DesktopProcessNetworkInfo);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(DesktopProcessNetworkInfo input)
        {
            if (input == null) return false;
            if (this.SendBytesPerSec != input.SendBytesPerSec || (this.SendBytesPerSec != null && !this.SendBytesPerSec.Equals(input.SendBytesPerSec))) return false;
            if (this.RecvBytesPerSec != input.RecvBytesPerSec || (this.RecvBytesPerSec != null && !this.RecvBytesPerSec.Equals(input.RecvBytesPerSec))) return false;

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
                if (this.SendBytesPerSec != null) hashCode = hashCode * 59 + this.SendBytesPerSec.GetHashCode();
                if (this.RecvBytesPerSec != null) hashCode = hashCode * 59 + this.RecvBytesPerSec.GetHashCode();
                return hashCode;
            }
        }
    }
}
