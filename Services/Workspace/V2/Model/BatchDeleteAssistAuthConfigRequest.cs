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
    /// 批量删除辅助认证策略请求
    /// </summary>
    public class BatchDeleteAssistAuthConfigRequest 
    {

        /// <summary>
        /// 要删除的策略ID列表
        /// </summary>
        [JsonProperty("config_ids", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> ConfigIds { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class BatchDeleteAssistAuthConfigRequest {\n");
            sb.Append("  configIds: ").Append(ConfigIds).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as BatchDeleteAssistAuthConfigRequest);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(BatchDeleteAssistAuthConfigRequest input)
        {
            if (input == null) return false;
            if (this.ConfigIds != input.ConfigIds || (this.ConfigIds != null && input.ConfigIds != null && !this.ConfigIds.SequenceEqual(input.ConfigIds))) return false;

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
                if (this.ConfigIds != null) hashCode = hashCode * 59 + this.ConfigIds.GetHashCode();
                return hashCode;
            }
        }
    }
}
