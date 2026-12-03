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
    /// 指标。
    /// </summary>
    public class Metric 
    {

        /// <summary>
        /// 指标名称。
        /// </summary>
        [JsonProperty("metric_name", NullValueHandling = NullValueHandling.Ignore)]
        public string MetricName { get; set; }

        /// <summary>
        /// 指标值。
        /// </summary>
        [JsonProperty("metric_value", NullValueHandling = NullValueHandling.Ignore)]
        public double? MetricValue { get; set; }

        /// <summary>
        /// 字符串型指标值，不同指标格式如下： cpu_top: [{\&quot;rk\&quot;: 1, \&quot;p\&quot;:1234, \&quot;n\&quot;:\&quot;chrome.exe\&quot;,\&quot;c\&quot;:18.5}] rk：排名，p：进程ID，n：进程名称，c：CPU使用率（%）。 mem_top: [{\&quot;rk\&quot;: 1, \&quot;p\&quot;:1234, \&quot;n\&quot;:\&quot;chrome.exe\&quot;,\&quot;m\&quot;:2048}] rk：排名，p：进程ID，n：进程名称，m：内存使用量（MB）。 disk_activity_top: [{\&quot;rk\&quot;: 1, \&quot;p\&quot;:1234, \&quot;n\&quot;:\&quot;chrome.exe\&quot;,\&quot;r\&quot;:10485730, \&quot;w\&quot;: 2097152}] rk：排名，p：进程ID，n：进程名称，r：读取速度（Kbps），w：写入速度（Kbps）。 disk_read_top: 同 disk_activity_top 格式。 disk_write_top: 同 disk_activity_top 格式。 net_in_top: [{\&quot;rk\&quot;: 1, \&quot;p\&quot;:1234, \&quot;n\&quot;:\&quot;chrome.exe\&quot;,\&quot;r\&quot;:85730, \&quot;s\&quot;:7152}] rk：排名，p：进程ID，n：进程名称，r：接收速度（Kbps），s：发送速度（Kbps）。 net_out_top: 同 net_in_top 格式。 handle_top: [{\&quot;rk\&quot;: 1, \&quot;p\&quot;:1234, \&quot;n\&quot;:\&quot;chrome.exe\&quot;,\&quot;h\&quot;:85730}] rk：排名，p：进程ID，n：进程名称，h：句柄数（个）。 gpu_mem_top: [{\&quot;rk\&quot;: 1, \&quot;p\&quot;:1234, \&quot;n\&quot;:\&quot;chrome.exe\&quot;,\&quot;g\&quot;:85730}] rk：排名，p：进程ID，n：进程名称，g：显存使用量（MB）。 inventory_apps: [{\&quot;n\&quot;: \&quot;VLC media player\&quot;, \&quot;v\&quot;: \&quot;3.0.8\&quot;, \&quot;p\&quot;: \&quot;VideoLan\&quot;, \&quot;t\&quot;: \&quot;2025-04-18\&quot;}] n：应用名称，v：版本，p：发布者，t：安装时间。 inventory_services: [{\&quot;n\&quot;: \&quot;AJRouter\&quot;, \&quot;d\&quot;: \&quot;AIJoyn Router Service\&quot;, \&quot;s\&quot;: \&quot;Stopped\&quot;, \&quot;st\&quot;: \&quot;Manual\&quot;}] n：服务名称，d：描述，s：状态（Running 运行中，Stopped 已停止，Paused 暂停），st：启动类型（Automatic 自动启动，Manual 手动启动，Disabled 禁止，Unknown 未知）。 inventory_drivers: [{\&quot;n\&quot;: \&quot;1394ohci\&quot;, \&quot;d\&quot;: \&quot;1394 OHCI Compliant Host Controller\&quot;, \&quot;s\&quot;: \&quot;Stopped\&quot;}] n：驱动名称，d：描述，s：状态（Running 运行中，Stopped 已停止，Paused 暂停）。 inventory_devices: [{\&quot;n\&quot;: \&quot;Token 3000\&quot;, \&quot;vid\&quot;: \&quot;xxxx\&quot;, \&quot;pid\&quot;: \&quot;yyyy\&quot;, \&quot;dr\&quot;: \&quot;zzz.inf\&quot;}] n：设备名称，vid：供应商编号，pid：产品编号，dr：驱动。
        /// </summary>
        [JsonProperty("string_value", NullValueHandling = NullValueHandling.Ignore)]
        public string StringValue { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class Metric {\n");
            sb.Append("  metricName: ").Append(MetricName).Append("\n");
            sb.Append("  metricValue: ").Append(MetricValue).Append("\n");
            sb.Append("  stringValue: ").Append(StringValue).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as Metric);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(Metric input)
        {
            if (input == null) return false;
            if (this.MetricName != input.MetricName || (this.MetricName != null && !this.MetricName.Equals(input.MetricName))) return false;
            if (this.MetricValue != input.MetricValue || (this.MetricValue != null && !this.MetricValue.Equals(input.MetricValue))) return false;
            if (this.StringValue != input.StringValue || (this.StringValue != null && !this.StringValue.Equals(input.StringValue))) return false;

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
                if (this.MetricName != null) hashCode = hashCode * 59 + this.MetricName.GetHashCode();
                if (this.MetricValue != null) hashCode = hashCode * 59 + this.MetricValue.GetHashCode();
                if (this.StringValue != null) hashCode = hashCode * 59 + this.StringValue.GetHashCode();
                return hashCode;
            }
        }
    }
}
