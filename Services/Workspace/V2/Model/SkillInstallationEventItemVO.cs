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
    /// 技能安装事件流水列表项。
    /// </summary>
    public class SkillInstallationEventItemVO 
    {

        /// <summary>
        /// 事件ID。
        /// </summary>
        [JsonProperty("id", NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }

        /// <summary>
        /// 实例ID。
        /// </summary>
        [JsonProperty("instance_id", NullValueHandling = NullValueHandling.Ignore)]
        public string InstanceId { get; set; }

        /// <summary>
        /// 实例名称。
        /// </summary>
        [JsonProperty("instance_name", NullValueHandling = NullValueHandling.Ignore)]
        public string InstanceName { get; set; }

        /// <summary>
        /// 技能ID。
        /// </summary>
        [JsonProperty("skill_id", NullValueHandling = NullValueHandling.Ignore)]
        public string SkillId { get; set; }

        /// <summary>
        /// 技能名称。
        /// </summary>
        [JsonProperty("display_name", NullValueHandling = NullValueHandling.Ignore)]
        public string DisplayName { get; set; }

        /// <summary>
        /// 技能slug。
        /// </summary>
        [JsonProperty("slug", NullValueHandling = NullValueHandling.Ignore)]
        public string Slug { get; set; }

        /// <summary>
        /// 操作类型：INSTALL/UNINSTALL/UPGRADE/ROLLBACK。
        /// </summary>
        [JsonProperty("action", NullValueHandling = NullValueHandling.Ignore)]
        public string Action { get; set; }

        /// <summary>
        /// 操作结果：SUCCESS/FAILED。
        /// </summary>
        [JsonProperty("result", NullValueHandling = NullValueHandling.Ignore)]
        public string Result { get; set; }

        /// <summary>
        /// 原技能包ID（升级/回滚时有值）。
        /// </summary>
        [JsonProperty("from_package_id", NullValueHandling = NullValueHandling.Ignore)]
        public string FromPackageId { get; set; }

        /// <summary>
        /// 原技能包版本号。
        /// </summary>
        [JsonProperty("from_version", NullValueHandling = NullValueHandling.Ignore)]
        public string FromVersion { get; set; }

        /// <summary>
        /// 目标技能包ID。
        /// </summary>
        [JsonProperty("to_package_id", NullValueHandling = NullValueHandling.Ignore)]
        public string ToPackageId { get; set; }

        /// <summary>
        /// 目标技能包版本号。
        /// </summary>
        [JsonProperty("version", NullValueHandling = NullValueHandling.Ignore)]
        public string Version { get; set; }

        /// <summary>
        /// 失败时的错误信息。
        /// </summary>
        [JsonProperty("error_message", NullValueHandling = NullValueHandling.Ignore)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// 操作人。
        /// </summary>
        [JsonProperty("operated_by", NullValueHandling = NullValueHandling.Ignore)]
        public string OperatedBy { get; set; }

        /// <summary>
        /// 操作人角色：COMMON/TENANT。
        /// </summary>
        [JsonProperty("operated_role", NullValueHandling = NullValueHandling.Ignore)]
        public string OperatedRole { get; set; }

        /// <summary>
        /// 操作发起时间（ISO8601格式，UTC时区）。
        /// </summary>
        [JsonProperty("operated_at", NullValueHandling = NullValueHandling.Ignore)]
        public string OperatedAt { get; set; }

        /// <summary>
        /// 操作完成时间（ISO8601格式，UTC时区）。
        /// </summary>
        [JsonProperty("finished_at", NullValueHandling = NullValueHandling.Ignore)]
        public string FinishedAt { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class SkillInstallationEventItemVO {\n");
            sb.Append("  id: ").Append(Id).Append("\n");
            sb.Append("  instanceId: ").Append(InstanceId).Append("\n");
            sb.Append("  instanceName: ").Append(InstanceName).Append("\n");
            sb.Append("  skillId: ").Append(SkillId).Append("\n");
            sb.Append("  displayName: ").Append(DisplayName).Append("\n");
            sb.Append("  slug: ").Append(Slug).Append("\n");
            sb.Append("  action: ").Append(Action).Append("\n");
            sb.Append("  result: ").Append(Result).Append("\n");
            sb.Append("  fromPackageId: ").Append(FromPackageId).Append("\n");
            sb.Append("  fromVersion: ").Append(FromVersion).Append("\n");
            sb.Append("  toPackageId: ").Append(ToPackageId).Append("\n");
            sb.Append("  version: ").Append(Version).Append("\n");
            sb.Append("  errorMessage: ").Append(ErrorMessage).Append("\n");
            sb.Append("  operatedBy: ").Append(OperatedBy).Append("\n");
            sb.Append("  operatedRole: ").Append(OperatedRole).Append("\n");
            sb.Append("  operatedAt: ").Append(OperatedAt).Append("\n");
            sb.Append("  finishedAt: ").Append(FinishedAt).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as SkillInstallationEventItemVO);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(SkillInstallationEventItemVO input)
        {
            if (input == null) return false;
            if (this.Id != input.Id || (this.Id != null && !this.Id.Equals(input.Id))) return false;
            if (this.InstanceId != input.InstanceId || (this.InstanceId != null && !this.InstanceId.Equals(input.InstanceId))) return false;
            if (this.InstanceName != input.InstanceName || (this.InstanceName != null && !this.InstanceName.Equals(input.InstanceName))) return false;
            if (this.SkillId != input.SkillId || (this.SkillId != null && !this.SkillId.Equals(input.SkillId))) return false;
            if (this.DisplayName != input.DisplayName || (this.DisplayName != null && !this.DisplayName.Equals(input.DisplayName))) return false;
            if (this.Slug != input.Slug || (this.Slug != null && !this.Slug.Equals(input.Slug))) return false;
            if (this.Action != input.Action || (this.Action != null && !this.Action.Equals(input.Action))) return false;
            if (this.Result != input.Result || (this.Result != null && !this.Result.Equals(input.Result))) return false;
            if (this.FromPackageId != input.FromPackageId || (this.FromPackageId != null && !this.FromPackageId.Equals(input.FromPackageId))) return false;
            if (this.FromVersion != input.FromVersion || (this.FromVersion != null && !this.FromVersion.Equals(input.FromVersion))) return false;
            if (this.ToPackageId != input.ToPackageId || (this.ToPackageId != null && !this.ToPackageId.Equals(input.ToPackageId))) return false;
            if (this.Version != input.Version || (this.Version != null && !this.Version.Equals(input.Version))) return false;
            if (this.ErrorMessage != input.ErrorMessage || (this.ErrorMessage != null && !this.ErrorMessage.Equals(input.ErrorMessage))) return false;
            if (this.OperatedBy != input.OperatedBy || (this.OperatedBy != null && !this.OperatedBy.Equals(input.OperatedBy))) return false;
            if (this.OperatedRole != input.OperatedRole || (this.OperatedRole != null && !this.OperatedRole.Equals(input.OperatedRole))) return false;
            if (this.OperatedAt != input.OperatedAt || (this.OperatedAt != null && !this.OperatedAt.Equals(input.OperatedAt))) return false;
            if (this.FinishedAt != input.FinishedAt || (this.FinishedAt != null && !this.FinishedAt.Equals(input.FinishedAt))) return false;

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
                if (this.Id != null) hashCode = hashCode * 59 + this.Id.GetHashCode();
                if (this.InstanceId != null) hashCode = hashCode * 59 + this.InstanceId.GetHashCode();
                if (this.InstanceName != null) hashCode = hashCode * 59 + this.InstanceName.GetHashCode();
                if (this.SkillId != null) hashCode = hashCode * 59 + this.SkillId.GetHashCode();
                if (this.DisplayName != null) hashCode = hashCode * 59 + this.DisplayName.GetHashCode();
                if (this.Slug != null) hashCode = hashCode * 59 + this.Slug.GetHashCode();
                if (this.Action != null) hashCode = hashCode * 59 + this.Action.GetHashCode();
                if (this.Result != null) hashCode = hashCode * 59 + this.Result.GetHashCode();
                if (this.FromPackageId != null) hashCode = hashCode * 59 + this.FromPackageId.GetHashCode();
                if (this.FromVersion != null) hashCode = hashCode * 59 + this.FromVersion.GetHashCode();
                if (this.ToPackageId != null) hashCode = hashCode * 59 + this.ToPackageId.GetHashCode();
                if (this.Version != null) hashCode = hashCode * 59 + this.Version.GetHashCode();
                if (this.ErrorMessage != null) hashCode = hashCode * 59 + this.ErrorMessage.GetHashCode();
                if (this.OperatedBy != null) hashCode = hashCode * 59 + this.OperatedBy.GetHashCode();
                if (this.OperatedRole != null) hashCode = hashCode * 59 + this.OperatedRole.GetHashCode();
                if (this.OperatedAt != null) hashCode = hashCode * 59 + this.OperatedAt.GetHashCode();
                if (this.FinishedAt != null) hashCode = hashCode * 59 + this.FinishedAt.GetHashCode();
                return hashCode;
            }
        }
    }
}
