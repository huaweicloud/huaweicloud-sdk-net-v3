using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.Serialization;

using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using HuaweiCloud.SDK.Core;

namespace HuaweiCloud.SDK.Swr.V2.Model
{
    /// <summary>
    /// 
    /// </summary>
    public class ImageConfigRootfs 
    {

        /// <summary>
        /// 根文件系统的类型，当前取值为layers
        /// </summary>
        [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
        public string Type { get; set; }

        /// <summary>
        /// 镜像层的摘要列表
        /// </summary>
        [JsonProperty("diff_ids", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> DiffIds { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ImageConfigRootfs {\n");
            sb.Append("  type: ").Append(Type).Append("\n");
            sb.Append("  diffIds: ").Append(DiffIds).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ImageConfigRootfs);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ImageConfigRootfs input)
        {
            if (input == null) return false;
            if (this.Type != input.Type || (this.Type != null && !this.Type.Equals(input.Type))) return false;
            if (this.DiffIds != input.DiffIds || (this.DiffIds != null && input.DiffIds != null && !this.DiffIds.SequenceEqual(input.DiffIds))) return false;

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
                if (this.Type != null) hashCode = hashCode * 59 + this.Type.GetHashCode();
                if (this.DiffIds != null) hashCode = hashCode * 59 + this.DiffIds.GetHashCode();
                return hashCode;
            }
        }
    }
}
