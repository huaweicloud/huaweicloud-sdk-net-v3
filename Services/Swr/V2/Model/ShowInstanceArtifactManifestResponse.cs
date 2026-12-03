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
    /// Response Object
    /// </summary>
    public class ShowInstanceArtifactManifestResponse : SdkResponse
    {

        /// <summary>
        /// Manifest的schema版本号
        /// </summary>
        [JsonProperty("schemaVersion", NullValueHandling = NullValueHandling.Ignore)]
        public int? SchemaVersion { get; set; }

        /// <summary>
        /// Manifest的MIME类型
        /// </summary>
        [JsonProperty("mediaType", NullValueHandling = NullValueHandling.Ignore)]
        public string MediaType { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("config", NullValueHandling = NullValueHandling.Ignore)]
        public ManifestDescriptor Config { get; set; }

        /// <summary>
        /// Manifest引用的镜像层描述信息列表
        /// </summary>
        [JsonProperty("layers", NullValueHandling = NullValueHandling.Ignore)]
        public List<ManifestDescriptor> Layers { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ShowInstanceArtifactManifestResponse {\n");
            sb.Append("  schemaVersion: ").Append(SchemaVersion).Append("\n");
            sb.Append("  mediaType: ").Append(MediaType).Append("\n");
            sb.Append("  config: ").Append(Config).Append("\n");
            sb.Append("  layers: ").Append(Layers).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ShowInstanceArtifactManifestResponse);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ShowInstanceArtifactManifestResponse input)
        {
            if (input == null) return false;
            if (this.SchemaVersion != input.SchemaVersion || (this.SchemaVersion != null && !this.SchemaVersion.Equals(input.SchemaVersion))) return false;
            if (this.MediaType != input.MediaType || (this.MediaType != null && !this.MediaType.Equals(input.MediaType))) return false;
            if (this.Config != input.Config || (this.Config != null && !this.Config.Equals(input.Config))) return false;
            if (this.Layers != input.Layers || (this.Layers != null && input.Layers != null && !this.Layers.SequenceEqual(input.Layers))) return false;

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
                if (this.SchemaVersion != null) hashCode = hashCode * 59 + this.SchemaVersion.GetHashCode();
                if (this.MediaType != null) hashCode = hashCode * 59 + this.MediaType.GetHashCode();
                if (this.Config != null) hashCode = hashCode * 59 + this.Config.GetHashCode();
                if (this.Layers != null) hashCode = hashCode * 59 + this.Layers.GetHashCode();
                return hashCode;
            }
        }
    }
}
