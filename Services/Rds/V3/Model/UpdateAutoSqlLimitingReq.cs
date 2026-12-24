using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.Rds.V3.Model
{
    /// <summary>
    /// 设置自治限流请求体。
    /// </summary>
    public class UpdateAutoSqlLimitingReq 
    {

        /// <summary>
        /// **参数解释**：  CPU使用率阈值。  **约束限制**：  condition参数为空时，cpu_usage与active_sessions参数只能填入一个。  **取值范围**：  70-100。  **默认取值**：  不涉及。
        /// </summary>
        [JsonProperty("cpu_usage", NullValueHandling = NullValueHandling.Ignore)]
        public int? CpuUsage { get; set; }

        /// <summary>
        /// **参数解释**：  活跃会话数阈值。  **约束限制**：  condition参数为空时，cpu_usage与active_sessions参数只能填入一个。  **取值范围**：  1-5000。  **默认取值**：  不涉及。
        /// </summary>
        [JsonProperty("active_sessions", NullValueHandling = NullValueHandling.Ignore)]
        public int? ActiveSessions { get; set; }

        /// <summary>
        /// **参数解释**：  进行CPU、活跃会话的复合判断条件。  **约束限制**：  不涉及。  **取值范围**：  - or：cpu_usage和active_sessions条件满足任意一种，进行自治限流。 - and：cpu_usage和active_sessions条件均满足时，进行自治限流。 - 空：只使用cpu_usage和active_sessions中的一种条件进行限流检测。  **默认取值**：  空。
        /// </summary>
        [JsonProperty("condition", NullValueHandling = NullValueHandling.Ignore)]
        public string Condition { get; set; }

        /// <summary>
        /// **参数解释**：  触发限流的异常事件持续时长（分钟）。  **约束限制**：  不涉及。  **取值范围**：  2-60。  **默认取值**：  不涉及。
        /// </summary>
        [JsonProperty("duration", NullValueHandling = NullValueHandling.Ignore)]
        public int? Duration { get; set; }

        /// <summary>
        /// **参数解释**：  限流时间窗起始时间。  **约束限制**：  不涉及。  **取值范围**：  00:00-23:59。  **默认取值**：  不涉及。
        /// </summary>
        [JsonProperty("start_time", NullValueHandling = NullValueHandling.Ignore)]
        public string StartTime { get; set; }

        /// <summary>
        /// **参数解释**：  限流时间窗结束时间。  **约束限制**：  不涉及。  **取值范围**：  00:00-23:59。  **默认取值**：  不涉及。
        /// </summary>
        [JsonProperty("end_time", NullValueHandling = NullValueHandling.Ignore)]
        public string EndTime { get; set; }

        /// <summary>
        /// **参数解释**：  限流期间，允许执行的SQL数量。  **约束限制**：  仅当is_keyword不为true时，该参数生效。  **取值范围**：  0-5000。  **默认取值**：  不涉及。
        /// </summary>
        [JsonProperty("session_allow", NullValueHandling = NullValueHandling.Ignore)]
        public int? SessionAllow { get; set; }

        /// <summary>
        /// **参数解释**：  限流的用户列表。  **约束限制**：  仅当is_keyword不为true时，该参数生效。  **取值范围**：  不涉及。  **默认取值**：  不涉及。
        /// </summary>
        [JsonProperty("user", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> User { get; set; }

        /// <summary>
        /// **参数解释**：  限流的数据库库名列表。  **约束限制**：  仅当is_keyword不为true时，该参数生效。  **取值范围**：  不涉及。  **默认取值**：  不涉及。
        /// </summary>
        [JsonProperty("db", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> Db { get; set; }

        /// <summary>
        /// **参数解释**：  每次限流的最大时长（分钟）。  **约束限制**：  不涉及。  **取值范围**：  1-1440。  **默认取值**：  不涉及。
        /// </summary>
        [JsonProperty("clear_time", NullValueHandling = NullValueHandling.Ignore)]
        public int? ClearTime { get; set; }

        /// <summary>
        /// **参数解释**：  自治限流是否使用关键字限流。  **约束限制**：  该功能为白名单功能，如果需要使用，请提交工单申请。  **取值范围**：  - true：自治限流使用关键字限流。 - false：自治限流使用非关键字限流。  **默认取值**：  false。
        /// </summary>
        [JsonProperty("is_keyword", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsKeyword { get; set; }

        /// <summary>
        /// **参数解释**：  触发自治限流关键字限流时，单条限流规则限制的SQL并发数。  **约束限制**：  仅当is_keyword为true时，该参数生效。  **取值范围**：  0-10000000。  **默认取值**：  不涉及。
        /// </summary>
        [JsonProperty("max_concurrency", NullValueHandling = NullValueHandling.Ignore)]
        public int? MaxConcurrency { get; set; }

        /// <summary>
        /// **参数解释**：  是否保留已有SQL限流规则。  使用关键字方式限流会开启SQL限流开关，如果当前SQL限流开关状态为关闭，SQL限流规则将被清理。  **约束限制**：  仅当is_keyword为true时，该参数生效。  **取值范围**：  - true：保留存量限流规则。 - false：不保留存量限流规则。  **默认取值**：  false。
        /// </summary>
        [JsonProperty("retain_sql_rule", NullValueHandling = NullValueHandling.Ignore)]
        public bool? RetainSqlRule { get; set; }

        /// <summary>
        /// **参数解释**：  使用关键字自治限流，触发限流时是否kill满足规则的已有会话。  **约束限制**：  仅当is_keyword为true时，该参数生效。  **取值范围**：  - true：触发限流时kill满足规则的已有会话。 - false：触发限流时不kill满足规则的已有会话。  **默认取值**：  false。
        /// </summary>
        [JsonProperty("kill_session_switch", NullValueHandling = NullValueHandling.Ignore)]
        public bool? KillSessionSwitch { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class UpdateAutoSqlLimitingReq {\n");
            sb.Append("  cpuUsage: ").Append(CpuUsage).Append("\n");
            sb.Append("  activeSessions: ").Append(ActiveSessions).Append("\n");
            sb.Append("  condition: ").Append(Condition).Append("\n");
            sb.Append("  duration: ").Append(Duration).Append("\n");
            sb.Append("  startTime: ").Append(StartTime).Append("\n");
            sb.Append("  endTime: ").Append(EndTime).Append("\n");
            sb.Append("  sessionAllow: ").Append(SessionAllow).Append("\n");
            sb.Append("  user: ").Append(User).Append("\n");
            sb.Append("  db: ").Append(Db).Append("\n");
            sb.Append("  clearTime: ").Append(ClearTime).Append("\n");
            sb.Append("  isKeyword: ").Append(IsKeyword).Append("\n");
            sb.Append("  maxConcurrency: ").Append(MaxConcurrency).Append("\n");
            sb.Append("  retainSqlRule: ").Append(RetainSqlRule).Append("\n");
            sb.Append("  killSessionSwitch: ").Append(KillSessionSwitch).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as UpdateAutoSqlLimitingReq);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(UpdateAutoSqlLimitingReq input)
        {
            if (input == null) return false;
            if (this.CpuUsage != input.CpuUsage || (this.CpuUsage != null && !this.CpuUsage.Equals(input.CpuUsage))) return false;
            if (this.ActiveSessions != input.ActiveSessions || (this.ActiveSessions != null && !this.ActiveSessions.Equals(input.ActiveSessions))) return false;
            if (this.Condition != input.Condition || (this.Condition != null && !this.Condition.Equals(input.Condition))) return false;
            if (this.Duration != input.Duration || (this.Duration != null && !this.Duration.Equals(input.Duration))) return false;
            if (this.StartTime != input.StartTime || (this.StartTime != null && !this.StartTime.Equals(input.StartTime))) return false;
            if (this.EndTime != input.EndTime || (this.EndTime != null && !this.EndTime.Equals(input.EndTime))) return false;
            if (this.SessionAllow != input.SessionAllow || (this.SessionAllow != null && !this.SessionAllow.Equals(input.SessionAllow))) return false;
            if (this.User != input.User || (this.User != null && input.User != null && !this.User.SequenceEqual(input.User))) return false;
            if (this.Db != input.Db || (this.Db != null && input.Db != null && !this.Db.SequenceEqual(input.Db))) return false;
            if (this.ClearTime != input.ClearTime || (this.ClearTime != null && !this.ClearTime.Equals(input.ClearTime))) return false;
            if (this.IsKeyword != input.IsKeyword || (this.IsKeyword != null && !this.IsKeyword.Equals(input.IsKeyword))) return false;
            if (this.MaxConcurrency != input.MaxConcurrency || (this.MaxConcurrency != null && !this.MaxConcurrency.Equals(input.MaxConcurrency))) return false;
            if (this.RetainSqlRule != input.RetainSqlRule || (this.RetainSqlRule != null && !this.RetainSqlRule.Equals(input.RetainSqlRule))) return false;
            if (this.KillSessionSwitch != input.KillSessionSwitch || (this.KillSessionSwitch != null && !this.KillSessionSwitch.Equals(input.KillSessionSwitch))) return false;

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
                if (this.CpuUsage != null) hashCode = hashCode * 59 + this.CpuUsage.GetHashCode();
                if (this.ActiveSessions != null) hashCode = hashCode * 59 + this.ActiveSessions.GetHashCode();
                if (this.Condition != null) hashCode = hashCode * 59 + this.Condition.GetHashCode();
                if (this.Duration != null) hashCode = hashCode * 59 + this.Duration.GetHashCode();
                if (this.StartTime != null) hashCode = hashCode * 59 + this.StartTime.GetHashCode();
                if (this.EndTime != null) hashCode = hashCode * 59 + this.EndTime.GetHashCode();
                if (this.SessionAllow != null) hashCode = hashCode * 59 + this.SessionAllow.GetHashCode();
                if (this.User != null) hashCode = hashCode * 59 + this.User.GetHashCode();
                if (this.Db != null) hashCode = hashCode * 59 + this.Db.GetHashCode();
                if (this.ClearTime != null) hashCode = hashCode * 59 + this.ClearTime.GetHashCode();
                if (this.IsKeyword != null) hashCode = hashCode * 59 + this.IsKeyword.GetHashCode();
                if (this.MaxConcurrency != null) hashCode = hashCode * 59 + this.MaxConcurrency.GetHashCode();
                if (this.RetainSqlRule != null) hashCode = hashCode * 59 + this.RetainSqlRule.GetHashCode();
                if (this.KillSessionSwitch != null) hashCode = hashCode * 59 + this.KillSessionSwitch.GetHashCode();
                return hashCode;
            }
        }
    }
}
