using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.ModelArts.V1.Model
{
    /// <summary>
    /// 数据存储更新请求体
    /// </summary>
    public class VolumeUpdateRequest 
    {

        /// <summary>
        /// **参数解释**：挂载参数列表。 **约束限制**：相同文件系统（OBS桶/并行文件系统/SFS Turbo）的工作目录挂载和扩展存储挂载点，挂载参数必须一致 **取值范围**：不涉及。 **默认取值**：空。
        /// </summary>
        [JsonProperty("mount_options", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> MountOptions { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class VolumeUpdateRequest {\n");
            sb.Append("  mountOptions: ").Append(MountOptions).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as VolumeUpdateRequest);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(VolumeUpdateRequest input)
        {
            if (input == null) return false;
            if (this.MountOptions != input.MountOptions || (this.MountOptions != null && input.MountOptions != null && !this.MountOptions.SequenceEqual(input.MountOptions))) return false;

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
                if (this.MountOptions != null) hashCode = hashCode * 59 + this.MountOptions.GetHashCode();
                return hashCode;
            }
        }
    }
}
