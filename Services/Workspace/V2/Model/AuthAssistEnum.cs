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
    /// 认证类型。 NONE：无辅助认证类型 OTP：OTP辅助认证 HMFA：硬件MFA辅助认证 RADIUS_GATEWAY：一步法RADIUS辅助认证 RADIUS：RADIUS辅助认证 SMS_MFA：短信MFA辅助认证
    /// </summary>
    /// <value>认证类型。 NONE：无辅助认证类型 OTP：OTP辅助认证 HMFA：硬件MFA辅助认证 RADIUS_GATEWAY：一步法RADIUS辅助认证 RADIUS：RADIUS辅助认证 SMS_MFA：短信MFA辅助认证</value>
    
    [JsonConverter(typeof(StringEnumConverter))]
    
    public enum AuthAssistEnum
    {
        /// <summary>
        /// Enum OTP for value: OTP
        /// </summary>
        [EnumMember(Value = "OTP")]
        OTP = 1,

        /// <summary>
        /// Enum RADIUS_GATEWAY for value: RADIUS_GATEWAY
        /// </summary>
        [EnumMember(Value = "RADIUS_GATEWAY")]
        RADIUS_GATEWAY = 2,

        /// <summary>
        /// Enum RADIUS for value: RADIUS
        /// </summary>
        [EnumMember(Value = "RADIUS")]
        RADIUS = 3,

        /// <summary>
        /// Enum SMS_MFA for value: SMS_MFA
        /// </summary>
        [EnumMember(Value = "SMS_MFA")]
        SMS_MFA = 4

    }

}
