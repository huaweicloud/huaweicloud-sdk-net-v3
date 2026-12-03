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
    /// 桌面实时进程信息。
    /// </summary>
    public class DesktopProcessInfo 
    {

        /// <summary>
        /// 进程ID。
        /// </summary>
        [JsonProperty("pid", NullValueHandling = NullValueHandling.Ignore)]
        public long? Pid { get; set; }

        /// <summary>
        /// 进程名称。
        /// </summary>
        [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        /// <summary>
        /// 进程状态。running 运行中，stopped 已停止。
        /// </summary>
        [JsonProperty("status", NullValueHandling = NullValueHandling.Ignore)]
        public string Status { get; set; }

        /// <summary>
        /// 进程命令行。
        /// </summary>
        [JsonProperty("commandline", NullValueHandling = NullValueHandling.Ignore)]
        public string Commandline { get; set; }

        /// <summary>
        /// 会话ID。
        /// </summary>
        [JsonProperty("session_id", NullValueHandling = NullValueHandling.Ignore)]
        public int? SessionId { get; set; }

        /// <summary>
        /// CPU占用率。
        /// </summary>
        [JsonProperty("cpu_percent", NullValueHandling = NullValueHandling.Ignore)]
        public double? CpuPercent { get; set; }

        /// <summary>
        /// 进程架构。
        /// </summary>
        [JsonProperty("arch", NullValueHandling = NullValueHandling.Ignore)]
        public string Arch { get; set; }

        /// <summary>
        /// 进程组ID。
        /// </summary>
        [JsonProperty("group_id", NullValueHandling = NullValueHandling.Ignore)]
        public int? GroupId { get; set; }

        /// <summary>
        /// 进程组名称。
        /// </summary>
        [JsonProperty("group_name", NullValueHandling = NullValueHandling.Ignore)]
        public string GroupName { get; set; }

        /// <summary>
        /// 是否为云桌面关键进程，1表示是，0表示否。
        /// </summary>
        [JsonProperty("huawei_cloud_process", NullValueHandling = NullValueHandling.Ignore)]
        public int? HuaweiCloudProcess { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("memory", NullValueHandling = NullValueHandling.Ignore)]
        public DesktopProcessMemoryInfo Memory { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("disk", NullValueHandling = NullValueHandling.Ignore)]
        public DesktopProcessDiskInfo Disk { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("network", NullValueHandling = NullValueHandling.Ignore)]
        public DesktopProcessNetworkInfo Network { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("gpu", NullValueHandling = NullValueHandling.Ignore)]
        public DesktopProcessGpuInfo Gpu { get; set; }

        /// <summary>
        /// 线程数。
        /// </summary>
        [JsonProperty("thread_count", NullValueHandling = NullValueHandling.Ignore)]
        public int? ThreadCount { get; set; }

        /// <summary>
        /// 句柄数。
        /// </summary>
        [JsonProperty("handle_count", NullValueHandling = NullValueHandling.Ignore)]
        public int? HandleCount { get; set; }

        /// <summary>
        /// 进程所属用户。
        /// </summary>
        [JsonProperty("user", NullValueHandling = NullValueHandling.Ignore)]
        public string User { get; set; }

        /// <summary>
        /// 进程启动时间，Unix时间戳，单位秒。
        /// </summary>
        [JsonProperty("start_time", NullValueHandling = NullValueHandling.Ignore)]
        public long? StartTime { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class DesktopProcessInfo {\n");
            sb.Append("  pid: ").Append(Pid).Append("\n");
            sb.Append("  name: ").Append(Name).Append("\n");
            sb.Append("  status: ").Append(Status).Append("\n");
            sb.Append("  commandline: ").Append(Commandline).Append("\n");
            sb.Append("  sessionId: ").Append(SessionId).Append("\n");
            sb.Append("  cpuPercent: ").Append(CpuPercent).Append("\n");
            sb.Append("  arch: ").Append(Arch).Append("\n");
            sb.Append("  groupId: ").Append(GroupId).Append("\n");
            sb.Append("  groupName: ").Append(GroupName).Append("\n");
            sb.Append("  huaweiCloudProcess: ").Append(HuaweiCloudProcess).Append("\n");
            sb.Append("  memory: ").Append(Memory).Append("\n");
            sb.Append("  disk: ").Append(Disk).Append("\n");
            sb.Append("  network: ").Append(Network).Append("\n");
            sb.Append("  gpu: ").Append(Gpu).Append("\n");
            sb.Append("  threadCount: ").Append(ThreadCount).Append("\n");
            sb.Append("  handleCount: ").Append(HandleCount).Append("\n");
            sb.Append("  user: ").Append(User).Append("\n");
            sb.Append("  startTime: ").Append(StartTime).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as DesktopProcessInfo);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(DesktopProcessInfo input)
        {
            if (input == null) return false;
            if (this.Pid != input.Pid || (this.Pid != null && !this.Pid.Equals(input.Pid))) return false;
            if (this.Name != input.Name || (this.Name != null && !this.Name.Equals(input.Name))) return false;
            if (this.Status != input.Status || (this.Status != null && !this.Status.Equals(input.Status))) return false;
            if (this.Commandline != input.Commandline || (this.Commandline != null && !this.Commandline.Equals(input.Commandline))) return false;
            if (this.SessionId != input.SessionId || (this.SessionId != null && !this.SessionId.Equals(input.SessionId))) return false;
            if (this.CpuPercent != input.CpuPercent || (this.CpuPercent != null && !this.CpuPercent.Equals(input.CpuPercent))) return false;
            if (this.Arch != input.Arch || (this.Arch != null && !this.Arch.Equals(input.Arch))) return false;
            if (this.GroupId != input.GroupId || (this.GroupId != null && !this.GroupId.Equals(input.GroupId))) return false;
            if (this.GroupName != input.GroupName || (this.GroupName != null && !this.GroupName.Equals(input.GroupName))) return false;
            if (this.HuaweiCloudProcess != input.HuaweiCloudProcess || (this.HuaweiCloudProcess != null && !this.HuaweiCloudProcess.Equals(input.HuaweiCloudProcess))) return false;
            if (this.Memory != input.Memory || (this.Memory != null && !this.Memory.Equals(input.Memory))) return false;
            if (this.Disk != input.Disk || (this.Disk != null && !this.Disk.Equals(input.Disk))) return false;
            if (this.Network != input.Network || (this.Network != null && !this.Network.Equals(input.Network))) return false;
            if (this.Gpu != input.Gpu || (this.Gpu != null && !this.Gpu.Equals(input.Gpu))) return false;
            if (this.ThreadCount != input.ThreadCount || (this.ThreadCount != null && !this.ThreadCount.Equals(input.ThreadCount))) return false;
            if (this.HandleCount != input.HandleCount || (this.HandleCount != null && !this.HandleCount.Equals(input.HandleCount))) return false;
            if (this.User != input.User || (this.User != null && !this.User.Equals(input.User))) return false;
            if (this.StartTime != input.StartTime || (this.StartTime != null && !this.StartTime.Equals(input.StartTime))) return false;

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
                if (this.Pid != null) hashCode = hashCode * 59 + this.Pid.GetHashCode();
                if (this.Name != null) hashCode = hashCode * 59 + this.Name.GetHashCode();
                if (this.Status != null) hashCode = hashCode * 59 + this.Status.GetHashCode();
                if (this.Commandline != null) hashCode = hashCode * 59 + this.Commandline.GetHashCode();
                if (this.SessionId != null) hashCode = hashCode * 59 + this.SessionId.GetHashCode();
                if (this.CpuPercent != null) hashCode = hashCode * 59 + this.CpuPercent.GetHashCode();
                if (this.Arch != null) hashCode = hashCode * 59 + this.Arch.GetHashCode();
                if (this.GroupId != null) hashCode = hashCode * 59 + this.GroupId.GetHashCode();
                if (this.GroupName != null) hashCode = hashCode * 59 + this.GroupName.GetHashCode();
                if (this.HuaweiCloudProcess != null) hashCode = hashCode * 59 + this.HuaweiCloudProcess.GetHashCode();
                if (this.Memory != null) hashCode = hashCode * 59 + this.Memory.GetHashCode();
                if (this.Disk != null) hashCode = hashCode * 59 + this.Disk.GetHashCode();
                if (this.Network != null) hashCode = hashCode * 59 + this.Network.GetHashCode();
                if (this.Gpu != null) hashCode = hashCode * 59 + this.Gpu.GetHashCode();
                if (this.ThreadCount != null) hashCode = hashCode * 59 + this.ThreadCount.GetHashCode();
                if (this.HandleCount != null) hashCode = hashCode * 59 + this.HandleCount.GetHashCode();
                if (this.User != null) hashCode = hashCode * 59 + this.User.GetHashCode();
                if (this.StartTime != null) hashCode = hashCode * 59 + this.StartTime.GetHashCode();
                return hashCode;
            }
        }
    }
}
