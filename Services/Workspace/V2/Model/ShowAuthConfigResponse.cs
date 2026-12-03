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
    /// Response Object
    /// </summary>
    public class ShowAuthConfigResponse : SdkResponse
    {

        /// <summary>
        /// 认证配置ID。
        /// </summary>
        [JsonProperty("id", NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }

        /// <summary>
        /// 认证类型 LOCAL_PASSWORD：本地密码认证模式 KERBEROS：Windows AD认证模式 LDAP：第三方LDAP模式 CLIENT_TOKEN：金审UKEY客户端Token认证模式 OAUTH2：第三方单点登录模式
        /// </summary>
        [JsonProperty("auth_type", NullValueHandling = NullValueHandling.Ignore)]
        public string AuthType { get; set; }

        /// <summary>
        /// 当前状态。
        /// </summary>
        [JsonProperty("enable", NullValueHandling = NullValueHandling.Ignore)]
        public bool? Enable { get; set; }

        /// <summary>
        /// 当前状态。
        /// </summary>
        [JsonProperty("is_multi_domain_authenticate_enabled", NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsMultiDomainAuthenticateEnabled { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("radius_gateway_config", NullValueHandling = NullValueHandling.Ignore)]
        public RadiusGatewayConfigInfo RadiusGatewayConfig { get; set; }

        /// <summary>
        /// 第三方认证接口配置信息。
        /// </summary>
        [JsonProperty("third_party_auth_config", NullValueHandling = NullValueHandling.Ignore)]
        public List<ThirdPartyAuthConfig> ThirdPartyAuthConfig { get; set; }

        /// <summary>
        /// 应急登录模式。
        /// </summary>
        [JsonProperty("emergency_login_mode", NullValueHandling = NullValueHandling.Ignore)]
        public string EmergencyLoginMode { get; set; }

        /// <summary>
        /// 短信验证码登录开关。
        /// </summary>
        [JsonProperty("sms_login_enabled", NullValueHandling = NullValueHandling.Ignore)]
        public bool? SmsLoginEnabled { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("login_captcha", NullValueHandling = NullValueHandling.Ignore)]
        public LoginCaptchaConfig LoginCaptcha { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("saml2_auth_config", NullValueHandling = NullValueHandling.Ignore)]
        public Saml2AuthConfig Saml2AuthConfig { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("third_gateway_config", NullValueHandling = NullValueHandling.Ignore)]
        public ThirdGatewayConfigInfo ThirdGatewayConfig { get; set; }

        /// <summary>
        /// AD应急模式（0-非应急，1-强制应急，2-自适应）。
        /// </summary>
        [JsonProperty("ad_emergency_mode", NullValueHandling = NullValueHandling.Ignore)]
        public string AdEmergencyMode { get; set; }



        /// <summary>
        /// Get the string
        /// </summary>
        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append("class ShowAuthConfigResponse {\n");
            sb.Append("  id: ").Append(Id).Append("\n");
            sb.Append("  authType: ").Append(AuthType).Append("\n");
            sb.Append("  enable: ").Append(Enable).Append("\n");
            sb.Append("  isMultiDomainAuthenticateEnabled: ").Append(IsMultiDomainAuthenticateEnabled).Append("\n");
            sb.Append("  radiusGatewayConfig: ").Append(RadiusGatewayConfig).Append("\n");
            sb.Append("  thirdPartyAuthConfig: ").Append(ThirdPartyAuthConfig).Append("\n");
            sb.Append("  emergencyLoginMode: ").Append(EmergencyLoginMode).Append("\n");
            sb.Append("  smsLoginEnabled: ").Append(SmsLoginEnabled).Append("\n");
            sb.Append("  loginCaptcha: ").Append(LoginCaptcha).Append("\n");
            sb.Append("  saml2AuthConfig: ").Append(Saml2AuthConfig).Append("\n");
            sb.Append("  thirdGatewayConfig: ").Append(ThirdGatewayConfig).Append("\n");
            sb.Append("  adEmergencyMode: ").Append(AdEmergencyMode).Append("\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public override bool Equals(object input)
        {
            return this.Equals(input as ShowAuthConfigResponse);
        }

        /// <summary>
        /// Returns true if objects are equal
        /// </summary>
        public bool Equals(ShowAuthConfigResponse input)
        {
            if (input == null) return false;
            if (this.Id != input.Id || (this.Id != null && !this.Id.Equals(input.Id))) return false;
            if (this.AuthType != input.AuthType || (this.AuthType != null && !this.AuthType.Equals(input.AuthType))) return false;
            if (this.Enable != input.Enable || (this.Enable != null && !this.Enable.Equals(input.Enable))) return false;
            if (this.IsMultiDomainAuthenticateEnabled != input.IsMultiDomainAuthenticateEnabled || (this.IsMultiDomainAuthenticateEnabled != null && !this.IsMultiDomainAuthenticateEnabled.Equals(input.IsMultiDomainAuthenticateEnabled))) return false;
            if (this.RadiusGatewayConfig != input.RadiusGatewayConfig || (this.RadiusGatewayConfig != null && !this.RadiusGatewayConfig.Equals(input.RadiusGatewayConfig))) return false;
            if (this.ThirdPartyAuthConfig != input.ThirdPartyAuthConfig || (this.ThirdPartyAuthConfig != null && input.ThirdPartyAuthConfig != null && !this.ThirdPartyAuthConfig.SequenceEqual(input.ThirdPartyAuthConfig))) return false;
            if (this.EmergencyLoginMode != input.EmergencyLoginMode || (this.EmergencyLoginMode != null && !this.EmergencyLoginMode.Equals(input.EmergencyLoginMode))) return false;
            if (this.SmsLoginEnabled != input.SmsLoginEnabled || (this.SmsLoginEnabled != null && !this.SmsLoginEnabled.Equals(input.SmsLoginEnabled))) return false;
            if (this.LoginCaptcha != input.LoginCaptcha || (this.LoginCaptcha != null && !this.LoginCaptcha.Equals(input.LoginCaptcha))) return false;
            if (this.Saml2AuthConfig != input.Saml2AuthConfig || (this.Saml2AuthConfig != null && !this.Saml2AuthConfig.Equals(input.Saml2AuthConfig))) return false;
            if (this.ThirdGatewayConfig != input.ThirdGatewayConfig || (this.ThirdGatewayConfig != null && !this.ThirdGatewayConfig.Equals(input.ThirdGatewayConfig))) return false;
            if (this.AdEmergencyMode != input.AdEmergencyMode || (this.AdEmergencyMode != null && !this.AdEmergencyMode.Equals(input.AdEmergencyMode))) return false;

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
                if (this.AuthType != null) hashCode = hashCode * 59 + this.AuthType.GetHashCode();
                if (this.Enable != null) hashCode = hashCode * 59 + this.Enable.GetHashCode();
                if (this.IsMultiDomainAuthenticateEnabled != null) hashCode = hashCode * 59 + this.IsMultiDomainAuthenticateEnabled.GetHashCode();
                if (this.RadiusGatewayConfig != null) hashCode = hashCode * 59 + this.RadiusGatewayConfig.GetHashCode();
                if (this.ThirdPartyAuthConfig != null) hashCode = hashCode * 59 + this.ThirdPartyAuthConfig.GetHashCode();
                if (this.EmergencyLoginMode != null) hashCode = hashCode * 59 + this.EmergencyLoginMode.GetHashCode();
                if (this.SmsLoginEnabled != null) hashCode = hashCode * 59 + this.SmsLoginEnabled.GetHashCode();
                if (this.LoginCaptcha != null) hashCode = hashCode * 59 + this.LoginCaptcha.GetHashCode();
                if (this.Saml2AuthConfig != null) hashCode = hashCode * 59 + this.Saml2AuthConfig.GetHashCode();
                if (this.ThirdGatewayConfig != null) hashCode = hashCode * 59 + this.ThirdGatewayConfig.GetHashCode();
                if (this.AdEmergencyMode != null) hashCode = hashCode * 59 + this.AdEmergencyMode.GetHashCode();
                return hashCode;
            }
        }
    }
}
