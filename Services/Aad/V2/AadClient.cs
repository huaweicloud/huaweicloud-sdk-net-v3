using System;
using System.Net.Http;
using System.Collections.Generic;
using HuaweiCloud.SDK.Core;
using HuaweiCloud.SDK.Aad.V2.Model;

namespace HuaweiCloud.SDK.Aad.V2
{
    public partial class AadClient : Client
    {
        public static ClientBuilder<AadClient> NewBuilder()
        {
            return new ClientBuilder<AadClient>("GlobalCredentials");
        }

        
        /// <summary>
        /// 添加频率控制规则
        ///
        /// 添加频率控制规则。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public AddFrequencyControlRuleResponse AddFrequencyControlRule(AddFrequencyControlRuleRequest addFrequencyControlRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/policies/waf/frequency-control-rule", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", addFrequencyControlRuleRequest);
            var response = DoHttpRequestSync("POST", request);
            return JsonUtils.DeSerialize<AddFrequencyControlRuleResponse>(response);
        }

        public SyncInvoker<AddFrequencyControlRuleResponse> AddFrequencyControlRuleInvoker(AddFrequencyControlRuleRequest addFrequencyControlRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/policies/waf/frequency-control-rule", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", addFrequencyControlRuleRequest);
            return new SyncInvoker<AddFrequencyControlRuleResponse>(this, "POST", request, JsonUtils.DeSerialize<AddFrequencyControlRuleResponse>);
        }
        
        /// <summary>
        /// 防护策略web-cc黑白名单-创建黑白名单规则
        ///
        /// 防护策略web-cc黑白名单-创建黑白名单规则
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public AddWafWhiteIpRuleResponse AddWafWhiteIpRule(AddWafWhiteIpRuleRequest addWafWhiteIpRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/policies/waf/blackwhite-list", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", addWafWhiteIpRuleRequest);
            var response = DoHttpRequestSync("POST", request);
            return JsonUtils.DeSerializeNull<AddWafWhiteIpRuleResponse>(response);
        }

        public SyncInvoker<AddWafWhiteIpRuleResponse> AddWafWhiteIpRuleInvoker(AddWafWhiteIpRuleRequest addWafWhiteIpRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/policies/waf/blackwhite-list", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", addWafWhiteIpRuleRequest);
            return new SyncInvoker<AddWafWhiteIpRuleResponse>(this, "POST", request, JsonUtils.DeSerializeNull<AddWafWhiteIpRuleResponse>);
        }
        
        /// <summary>
        /// 批量删除高级告警通知配置
        ///
        /// 批量删除高级告警通知配置。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public BatchDeleteAdvancedAlarmConfigResponse BatchDeleteAdvancedAlarmConfig(BatchDeleteAdvancedAlarmConfigRequest batchDeleteAdvancedAlarmConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/aad/alarms/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteAdvancedAlarmConfigRequest);
            var response = DoHttpRequestSync("POST", request);
            return JsonUtils.DeSerialize<BatchDeleteAdvancedAlarmConfigResponse>(response);
        }

        public SyncInvoker<BatchDeleteAdvancedAlarmConfigResponse> BatchDeleteAdvancedAlarmConfigInvoker(BatchDeleteAdvancedAlarmConfigRequest batchDeleteAdvancedAlarmConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/aad/alarms/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteAdvancedAlarmConfigRequest);
            return new SyncInvoker<BatchDeleteAdvancedAlarmConfigResponse>(this, "POST", request, JsonUtils.DeSerialize<BatchDeleteAdvancedAlarmConfigResponse>);
        }
        
        /// <summary>
        /// 批量删除高级高警配置
        ///
        /// 批量删除高级高警配置。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public BatchDeleteCnadAdvancedAlarmConfigResponse BatchDeleteCnadAdvancedAlarmConfig(BatchDeleteCnadAdvancedAlarmConfigRequest batchDeleteCnadAdvancedAlarmConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/cnad/alarms/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteCnadAdvancedAlarmConfigRequest);
            var response = DoHttpRequestSync("POST", request);
            return JsonUtils.DeSerialize<BatchDeleteCnadAdvancedAlarmConfigResponse>(response);
        }

        public SyncInvoker<BatchDeleteCnadAdvancedAlarmConfigResponse> BatchDeleteCnadAdvancedAlarmConfigInvoker(BatchDeleteCnadAdvancedAlarmConfigRequest batchDeleteCnadAdvancedAlarmConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/cnad/alarms/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteCnadAdvancedAlarmConfigRequest);
            return new SyncInvoker<BatchDeleteCnadAdvancedAlarmConfigResponse>(this, "POST", request, JsonUtils.DeSerialize<BatchDeleteCnadAdvancedAlarmConfigResponse>);
        }
        
        /// <summary>
        /// 创建高级告警通知配置
        ///
        /// 创建高级告警通知配置。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public CreateAdvancedAlarmConfigResponse CreateAdvancedAlarmConfig(CreateAdvancedAlarmConfigRequest createAdvancedAlarmConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/aad/alarms", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createAdvancedAlarmConfigRequest);
            var response = DoHttpRequestSync("POST", request);
            return JsonUtils.DeSerialize<CreateAdvancedAlarmConfigResponse>(response);
        }

        public SyncInvoker<CreateAdvancedAlarmConfigResponse> CreateAdvancedAlarmConfigInvoker(CreateAdvancedAlarmConfigRequest createAdvancedAlarmConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/aad/alarms", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createAdvancedAlarmConfigRequest);
            return new SyncInvoker<CreateAdvancedAlarmConfigResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateAdvancedAlarmConfigResponse>);
        }
        
        /// <summary>
        /// 设置高级告警配置
        ///
        /// 设置告警配置。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public CreateCnadAdvancedAlarmConfigResponse CreateCnadAdvancedAlarmConfig(CreateCnadAdvancedAlarmConfigRequest createCnadAdvancedAlarmConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/cnad/alarm-config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createCnadAdvancedAlarmConfigRequest);
            var response = DoHttpRequestSync("POST", request);
            return JsonUtils.DeSerialize<CreateCnadAdvancedAlarmConfigResponse>(response);
        }

        public SyncInvoker<CreateCnadAdvancedAlarmConfigResponse> CreateCnadAdvancedAlarmConfigInvoker(CreateCnadAdvancedAlarmConfigRequest createCnadAdvancedAlarmConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/cnad/alarm-config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createCnadAdvancedAlarmConfigRequest);
            return new SyncInvoker<CreateCnadAdvancedAlarmConfigResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateCnadAdvancedAlarmConfigResponse>);
        }
        
        /// <summary>
        /// 创建防护域名
        ///
        /// 创建防护域名
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public CreateDomainResponse CreateDomain(CreateDomainRequest createDomainRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/domains", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createDomainRequest);
            var response = DoHttpRequestSync("POST", request);
            return JsonUtils.DeSerialize<CreateDomainResponse>(response);
        }

        public SyncInvoker<CreateDomainResponse> CreateDomainInvoker(CreateDomainRequest createDomainRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/domains", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createDomainRequest);
            return new SyncInvoker<CreateDomainResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateDomainResponse>);
        }
        
        /// <summary>
        /// 创建实例
        ///
        /// 创建实例
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public CreateInstanceResponse CreateInstance(CreateInstanceRequest createInstanceRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/instance", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createInstanceRequest);
            var response = DoHttpRequestSync("POST", request);
            return JsonUtils.DeSerialize<CreateInstanceResponse>(response);
        }

        public SyncInvoker<CreateInstanceResponse> CreateInstanceInvoker(CreateInstanceRequest createInstanceRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/instance", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createInstanceRequest);
            return new SyncInvoker<CreateInstanceResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateInstanceResponse>);
        }
        
        /// <summary>
        /// 删除防护域名
        ///
        /// 删除防护域名
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public DeleteDomainResponse DeleteDomain(DeleteDomainRequest deleteDomainRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/domains", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteDomainRequest);
            var response = DoHttpRequestSync("DELETE", request);
            return JsonUtils.DeSerialize<DeleteDomainResponse>(response);
        }

        public SyncInvoker<DeleteDomainResponse> DeleteDomainInvoker(DeleteDomainRequest deleteDomainRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/domains", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteDomainRequest);
            return new SyncInvoker<DeleteDomainResponse>(this, "DELETE", request, JsonUtils.DeSerialize<DeleteDomainResponse>);
        }
        
        /// <summary>
        /// 删除频率控制规则
        ///
        /// 删除频率控制规则。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public DeleteFrequencyControlRuleResponse DeleteFrequencyControlRule(DeleteFrequencyControlRuleRequest deleteFrequencyControlRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteFrequencyControlRuleRequest.PolicyId, out var valueOfPolicyId)) urlParam.Add("policy_id", valueOfPolicyId);
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/policies/{policy_id}/waf/frequency-control-rule", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteFrequencyControlRuleRequest);
            var response = DoHttpRequestSync("DELETE", request);
            return JsonUtils.DeSerialize<DeleteFrequencyControlRuleResponse>(response);
        }

        public SyncInvoker<DeleteFrequencyControlRuleResponse> DeleteFrequencyControlRuleInvoker(DeleteFrequencyControlRuleRequest deleteFrequencyControlRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteFrequencyControlRuleRequest.PolicyId, out var valueOfPolicyId)) urlParam.Add("policy_id", valueOfPolicyId);
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/policies/{policy_id}/waf/frequency-control-rule", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteFrequencyControlRuleRequest);
            return new SyncInvoker<DeleteFrequencyControlRuleResponse>(this, "DELETE", request, JsonUtils.DeSerialize<DeleteFrequencyControlRuleResponse>);
        }
        
        /// <summary>
        /// 防护策略web-cc黑白名单-删除黑白名单规则
        ///
        /// 防护策略web-cc黑白名单-删除黑白名单规则
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public DeleteWafWhiteIpRuleResponse DeleteWafWhiteIpRule(DeleteWafWhiteIpRuleRequest deleteWafWhiteIpRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/policies/waf/blackwhite-list", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteWafWhiteIpRuleRequest);
            var response = DoHttpRequestSync("DELETE", request);
            return JsonUtils.DeSerializeNull<DeleteWafWhiteIpRuleResponse>(response);
        }

        public SyncInvoker<DeleteWafWhiteIpRuleResponse> DeleteWafWhiteIpRuleInvoker(DeleteWafWhiteIpRuleRequest deleteWafWhiteIpRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/policies/waf/blackwhite-list", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteWafWhiteIpRuleRequest);
            return new SyncInvoker<DeleteWafWhiteIpRuleResponse>(this, "DELETE", request, JsonUtils.DeSerializeNull<DeleteWafWhiteIpRuleResponse>);
        }
        
        /// <summary>
        /// 查询DDoS攻击事件列表
        ///
        /// 查询DDoS攻击事件列表
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public ListDDoSAttackEventResponse ListDDoSAttackEvent(ListDDoSAttackEventRequest listDDoSAttackEventRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listDDoSAttackEventRequest.InstanceId, out var valueOfInstanceId)) urlParam.Add("instance_id", valueOfInstanceId);
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/instances/{instance_id}/ddos-info/attack/events", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDDoSAttackEventRequest);
            var response = DoHttpRequestSync("POST", request);
            return JsonUtils.DeSerialize<ListDDoSAttackEventResponse>(response);
        }

        public SyncInvoker<ListDDoSAttackEventResponse> ListDDoSAttackEventInvoker(ListDDoSAttackEventRequest listDDoSAttackEventRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listDDoSAttackEventRequest.InstanceId, out var valueOfInstanceId)) urlParam.Add("instance_id", valueOfInstanceId);
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/instances/{instance_id}/ddos-info/attack/events", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDDoSAttackEventRequest);
            return new SyncInvoker<ListDDoSAttackEventResponse>(this, "POST", request, JsonUtils.DeSerialize<ListDDoSAttackEventResponse>);
        }
        
        /// <summary>
        /// 黑洞事件列表
        ///
        /// 黑洞事件列表
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public ListDDoSBlackHoleEventResponse ListDDoSBlackHoleEvent(ListDDoSBlackHoleEventRequest listDDoSBlackHoleEventRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/instances/ddos-info/attack/blackhole-event", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDDoSBlackHoleEventRequest);
            var response = DoHttpRequestSync("GET", request);
            return JsonUtils.DeSerialize<ListDDoSBlackHoleEventResponse>(response);
        }

        public SyncInvoker<ListDDoSBlackHoleEventResponse> ListDDoSBlackHoleEventInvoker(ListDDoSBlackHoleEventRequest listDDoSBlackHoleEventRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/instances/ddos-info/attack/blackhole-event", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDDoSBlackHoleEventRequest);
            return new SyncInvoker<ListDDoSBlackHoleEventResponse>(this, "GET", request, JsonUtils.DeSerialize<ListDDoSBlackHoleEventResponse>);
        }
        
        /// <summary>
        /// 查询新建连接数和并发连接数
        ///
        /// 查询新建连接数和并发连接数
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public ListDDoSConnectionNumberResponse ListDDoSConnectionNumber(ListDDoSConnectionNumberRequest listDDoSConnectionNumberRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listDDoSConnectionNumberRequest.InstanceId, out var valueOfInstanceId)) urlParam.Add("instance_id", valueOfInstanceId);
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/instances/{instance_id}/ddos-info/flow/connection-numbers", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDDoSConnectionNumberRequest);
            var response = DoHttpRequestSync("GET", request);
            return JsonUtils.DeSerialize<ListDDoSConnectionNumberResponse>(response);
        }

        public SyncInvoker<ListDDoSConnectionNumberResponse> ListDDoSConnectionNumberInvoker(ListDDoSConnectionNumberRequest listDDoSConnectionNumberRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listDDoSConnectionNumberRequest.InstanceId, out var valueOfInstanceId)) urlParam.Add("instance_id", valueOfInstanceId);
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/instances/{instance_id}/ddos-info/flow/connection-numbers", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDDoSConnectionNumberRequest);
            return new SyncInvoker<ListDDoSConnectionNumberResponse>(this, "GET", request, JsonUtils.DeSerialize<ListDDoSConnectionNumberResponse>);
        }
        
        /// <summary>
        /// 查询DDoS攻击防护BPS/PPS流量
        ///
        /// 查询DDoS攻击防护BPS/PPS流量
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public ListDDoSFlowResponse ListDDoSFlow(ListDDoSFlowRequest listDDoSFlowRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listDDoSFlowRequest.InstanceId, out var valueOfInstanceId)) urlParam.Add("instance_id", valueOfInstanceId);
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/instances/{instance_id}/ddos-info/flow", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDDoSFlowRequest);
            var response = DoHttpRequestSync("GET", request);
            return JsonUtils.DeSerialize<ListDDoSFlowResponse>(response);
        }

        public SyncInvoker<ListDDoSFlowResponse> ListDDoSFlowInvoker(ListDDoSFlowRequest listDDoSFlowRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listDDoSFlowRequest.InstanceId, out var valueOfInstanceId)) urlParam.Add("instance_id", valueOfInstanceId);
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/instances/{instance_id}/ddos-info/flow", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDDoSFlowRequest);
            return new SyncInvoker<ListDDoSFlowResponse>(this, "GET", request, JsonUtils.DeSerialize<ListDDoSFlowResponse>);
        }
        
        /// <summary>
        /// 查询频率控制规则列表
        ///
        /// 查询频率控制规则列表
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public ListFrequencyControlRuleResponse ListFrequencyControlRule(ListFrequencyControlRuleRequest listFrequencyControlRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/policies/waf/frequency-control-rule", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listFrequencyControlRuleRequest);
            var response = DoHttpRequestSync("GET", request);
            return JsonUtils.DeSerialize<ListFrequencyControlRuleResponse>(response);
        }

        public SyncInvoker<ListFrequencyControlRuleResponse> ListFrequencyControlRuleInvoker(ListFrequencyControlRuleRequest listFrequencyControlRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/policies/waf/frequency-control-rule", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listFrequencyControlRuleRequest);
            return new SyncInvoker<ListFrequencyControlRuleResponse>(this, "GET", request, JsonUtils.DeSerialize<ListFrequencyControlRuleResponse>);
        }
        
        /// <summary>
        /// 查询控制台WAF全局配置
        ///
        /// 查询控制台WAF全局配置
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public ListGlobalConfigResponse ListGlobalConfig(ListGlobalConfigRequest listGlobalConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/domains/global-config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listGlobalConfigRequest);
            var response = DoHttpRequestSync("GET", request);
            return JsonUtils.DeSerialize<ListGlobalConfigResponse>(response);
        }

        public SyncInvoker<ListGlobalConfigResponse> ListGlobalConfigInvoker(ListGlobalConfigRequest listGlobalConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/domains/global-config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listGlobalConfigRequest);
            return new SyncInvoker<ListGlobalConfigResponse>(this, "GET", request, JsonUtils.DeSerialize<ListGlobalConfigResponse>);
        }
        
        /// <summary>
        /// 查询实例关联的域名信息
        ///
        /// 查询实例关联的域名信息
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public ListInstanceDomainsResponse ListInstanceDomains(ListInstanceDomainsRequest listInstanceDomainsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listInstanceDomainsRequest.InstanceId, out var valueOfInstanceId)) urlParam.Add("instance_id", valueOfInstanceId);
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/instances/{instance_id}/domains", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listInstanceDomainsRequest);
            var response = DoHttpRequestSync("GET", request);
            return JsonUtils.DeSerialize<ListInstanceDomainsResponse>(response);
        }

        public SyncInvoker<ListInstanceDomainsResponse> ListInstanceDomainsInvoker(ListInstanceDomainsRequest listInstanceDomainsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listInstanceDomainsRequest.InstanceId, out var valueOfInstanceId)) urlParam.Add("instance_id", valueOfInstanceId);
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/instances/{instance_id}/domains", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listInstanceDomainsRequest);
            return new SyncInvoker<ListInstanceDomainsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListInstanceDomainsResponse>);
        }
        
        /// <summary>
        /// 查询回源ip列表
        ///
        /// 查询回源ip列表
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public ListSourceIpResponse ListSourceIp(ListSourceIpRequest listSourceIpRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/source-ip", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listSourceIpRequest);
            var response = DoHttpRequestSync("GET", request);
            return JsonUtils.DeSerialize<ListSourceIpResponse>(response);
        }

        public SyncInvoker<ListSourceIpResponse> ListSourceIpInvoker(ListSourceIpRequest listSourceIpRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/source-ip", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listSourceIpRequest);
            return new SyncInvoker<ListSourceIpResponse>(this, "GET", request, JsonUtils.DeSerialize<ListSourceIpResponse>);
        }
        
        /// <summary>
        /// 查询攻击事件列表
        ///
        /// 查询攻击事件列表
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public ListWafAttackEventResponse ListWafAttackEvent(ListWafAttackEventRequest listWafAttackEventRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/domains/waf-info/attack/event", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listWafAttackEventRequest);
            var response = DoHttpRequestSync("GET", request);
            return JsonUtils.DeSerialize<ListWafAttackEventResponse>(response);
        }

        public SyncInvoker<ListWafAttackEventResponse> ListWafAttackEventInvoker(ListWafAttackEventRequest listWafAttackEventRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/domains/waf-info/attack/event", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listWafAttackEventRequest);
            return new SyncInvoker<ListWafAttackEventResponse>(this, "GET", request, JsonUtils.DeSerialize<ListWafAttackEventResponse>);
        }
        
        /// <summary>
        /// 带宽曲线
        ///
        /// 带宽曲线
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public ListWafBandwidthResponse ListWafBandwidth(ListWafBandwidthRequest listWafBandwidthRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/domains/waf-info/flow/bandwidth", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listWafBandwidthRequest);
            var response = DoHttpRequestSync("GET", request);
            return JsonUtils.DeSerialize<ListWafBandwidthResponse>(response);
        }

        public SyncInvoker<ListWafBandwidthResponse> ListWafBandwidthInvoker(ListWafBandwidthRequest listWafBandwidthRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/domains/waf-info/flow/bandwidth", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listWafBandwidthRequest);
            return new SyncInvoker<ListWafBandwidthResponse>(this, "GET", request, JsonUtils.DeSerialize<ListWafBandwidthResponse>);
        }
        
        /// <summary>
        /// 查询精准防护规则
        ///
        /// 查询精准防护规则
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public ListWafCustomRuleResponse ListWafCustomRule(ListWafCustomRuleRequest listWafCustomRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/policies/waf/custom-rule", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listWafCustomRuleRequest);
            var response = DoHttpRequestSync("GET", request);
            return JsonUtils.DeSerialize<ListWafCustomRuleResponse>(response);
        }

        public SyncInvoker<ListWafCustomRuleResponse> ListWafCustomRuleInvoker(ListWafCustomRuleRequest listWafCustomRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/policies/waf/custom-rule", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listWafCustomRuleRequest);
            return new SyncInvoker<ListWafCustomRuleResponse>(this, "GET", request, JsonUtils.DeSerialize<ListWafCustomRuleResponse>);
        }
        
        /// <summary>
        /// 查询区域封禁规则
        ///
        /// 查询区域封禁规则
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public ListWafGeoIpRuleResponse ListWafGeoIpRule(ListWafGeoIpRuleRequest listWafGeoIpRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/policies/waf/geoip-rule", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listWafGeoIpRuleRequest);
            var response = DoHttpRequestSync("GET", request);
            return JsonUtils.DeSerialize<ListWafGeoIpRuleResponse>(response);
        }

        public SyncInvoker<ListWafGeoIpRuleResponse> ListWafGeoIpRuleInvoker(ListWafGeoIpRuleRequest listWafGeoIpRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/policies/waf/geoip-rule", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listWafGeoIpRuleRequest);
            return new SyncInvoker<ListWafGeoIpRuleResponse>(this, "GET", request, JsonUtils.DeSerialize<ListWafGeoIpRuleResponse>);
        }
        
        /// <summary>
        /// 查询请求QPS
        ///
        /// 查询请求QPS
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public ListWafQpsResponse ListWafQps(ListWafQpsRequest listWafQpsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/domains/waf-info/flow/qps", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listWafQpsRequest);
            var response = DoHttpRequestSync("GET", request);
            return JsonUtils.DeSerialize<ListWafQpsResponse>(response);
        }

        public SyncInvoker<ListWafQpsResponse> ListWafQpsInvoker(ListWafQpsRequest listWafQpsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/domains/waf-info/flow/qps", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listWafQpsRequest);
            return new SyncInvoker<ListWafQpsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListWafQpsResponse>);
        }
        
        /// <summary>
        /// 防护策略web-cc黑白名单-查询黑白名单规则
        ///
        /// 防护策略web-cc黑白名单-查询黑白名单规则
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public ListWafWhiteIpRuleResponse ListWafWhiteIpRule(ListWafWhiteIpRuleRequest listWafWhiteIpRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/policies/waf/blackwhite-list", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listWafWhiteIpRuleRequest);
            var response = DoHttpRequestSync("GET", request);
            return JsonUtils.DeSerialize<ListWafWhiteIpRuleResponse>(response);
        }

        public SyncInvoker<ListWafWhiteIpRuleResponse> ListWafWhiteIpRuleInvoker(ListWafWhiteIpRuleRequest listWafWhiteIpRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/policies/waf/blackwhite-list", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listWafWhiteIpRuleRequest);
            return new SyncInvoker<ListWafWhiteIpRuleResponse>(this, "GET", request, JsonUtils.DeSerialize<ListWafWhiteIpRuleResponse>);
        }
        
        /// <summary>
        /// 查询DDoS攻击防护的黑白名单列表
        ///
        /// 查询DDoS攻击防护的黑白名单列表
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public ListWhiteBlackIpRuleResponse ListWhiteBlackIpRule(ListWhiteBlackIpRuleRequest listWhiteBlackIpRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/policies/ddos/blackwhite-list", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listWhiteBlackIpRuleRequest);
            var response = DoHttpRequestSync("GET", request);
            return JsonUtils.DeSerialize<ListWhiteBlackIpRuleResponse>(response);
        }

        public SyncInvoker<ListWhiteBlackIpRuleResponse> ListWhiteBlackIpRuleInvoker(ListWhiteBlackIpRuleRequest listWhiteBlackIpRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/policies/ddos/blackwhite-list", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listWhiteBlackIpRuleRequest);
            return new SyncInvoker<ListWhiteBlackIpRuleResponse>(this, "GET", request, JsonUtils.DeSerialize<ListWhiteBlackIpRuleResponse>);
        }
        
        /// <summary>
        /// 查询高级告警通知配置
        ///
        /// 查询高级告警通知配置。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public ShowAdvancedAlarmConfigResponse ShowAdvancedAlarmConfig(ShowAdvancedAlarmConfigRequest showAdvancedAlarmConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/aad/alarms", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showAdvancedAlarmConfigRequest);
            var response = DoHttpRequestSync("GET", request);
            return JsonUtils.DeSerialize<ShowAdvancedAlarmConfigResponse>(response);
        }

        public SyncInvoker<ShowAdvancedAlarmConfigResponse> ShowAdvancedAlarmConfigInvoker(ShowAdvancedAlarmConfigRequest showAdvancedAlarmConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/aad/alarms", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showAdvancedAlarmConfigRequest);
            return new SyncInvoker<ShowAdvancedAlarmConfigResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowAdvancedAlarmConfigResponse>);
        }
        
        /// <summary>
        /// 查询告警设置
        ///
        /// 查询告警设置
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public ShowAlarmConfigResponse ShowAlarmConfig(ShowAlarmConfigRequest showAlarmConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/alarm", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showAlarmConfigRequest);
            var response = DoHttpRequestSync("GET", request);
            return JsonUtils.DeSerialize<ShowAlarmConfigResponse>(response);
        }

        public SyncInvoker<ShowAlarmConfigResponse> ShowAlarmConfigInvoker(ShowAlarmConfigRequest showAlarmConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/alarm", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showAlarmConfigRequest);
            return new SyncInvoker<ShowAlarmConfigResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowAlarmConfigResponse>);
        }
        
        /// <summary>
        /// 查询高防入流量峰值、攻击流量峰值、DDoS攻击次数
        ///
        /// 查询高防入流量峰值、攻击流量峰值、DDoS攻击次数
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public ShowDDoSPeakResponse ShowDDoSPeak(ShowDDoSPeakRequest showDDoSPeakRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showDDoSPeakRequest.InstanceId, out var valueOfInstanceId)) urlParam.Add("instance_id", valueOfInstanceId);
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/instances/{instance_id}/ddos-info/flow/peak", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showDDoSPeakRequest);
            var response = DoHttpRequestSync("GET", request);
            return JsonUtils.DeSerialize<ShowDDoSPeakResponse>(response);
        }

        public SyncInvoker<ShowDDoSPeakResponse> ShowDDoSPeakInvoker(ShowDDoSPeakRequest showDDoSPeakRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showDDoSPeakRequest.InstanceId, out var valueOfInstanceId)) urlParam.Add("instance_id", valueOfInstanceId);
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/instances/{instance_id}/ddos-info/flow/peak", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showDDoSPeakRequest);
            return new SyncInvoker<ShowDDoSPeakResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowDDoSPeakResponse>);
        }
        
        /// <summary>
        /// 查询域名关联的证书信息
        ///
        /// 查询域名关联的证书信息
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public ShowDomainCertificateResponse ShowDomainCertificate(ShowDomainCertificateRequest showDomainCertificateRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showDomainCertificateRequest.DomainId, out var valueOfDomainId)) urlParam.Add("domain_id", valueOfDomainId);
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/domains/{domain_id}/certificate", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showDomainCertificateRequest);
            var response = DoHttpRequestSync("GET", request);
            return JsonUtils.DeSerialize<ShowDomainCertificateResponse>(response);
        }

        public SyncInvoker<ShowDomainCertificateResponse> ShowDomainCertificateInvoker(ShowDomainCertificateRequest showDomainCertificateRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showDomainCertificateRequest.DomainId, out var valueOfDomainId)) urlParam.Add("domain_id", valueOfDomainId);
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/domains/{domain_id}/certificate", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showDomainCertificateRequest);
            return new SyncInvoker<ShowDomainCertificateResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowDomainCertificateResponse>);
        }
        
        /// <summary>
        /// 查询域名详情
        ///
        /// 查询域名详情
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public ShowDomainDetailResponse ShowDomainDetail(ShowDomainDetailRequest showDomainDetailRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showDomainDetailRequest.DomainId, out var valueOfDomainId)) urlParam.Add("domain_id", valueOfDomainId);
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/domains/{domain_id}/detail", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showDomainDetailRequest);
            var response = DoHttpRequestSync("GET", request);
            return JsonUtils.DeSerialize<ShowDomainDetailResponse>(response);
        }

        public SyncInvoker<ShowDomainDetailResponse> ShowDomainDetailInvoker(ShowDomainDetailRequest showDomainDetailRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showDomainDetailRequest.DomainId, out var valueOfDomainId)) urlParam.Add("domain_id", valueOfDomainId);
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/domains/{domain_id}/detail", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showDomainDetailRequest);
            return new SyncInvoker<ShowDomainDetailResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowDomainDetailResponse>);
        }
        
        /// <summary>
        /// 查看域名配置
        ///
        /// 查看域名配置
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public ShowDomainNameConfigResponse ShowDomainNameConfig(ShowDomainNameConfigRequest showDomainNameConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showDomainNameConfigRequest.DomainId, out var valueOfDomainId)) urlParam.Add("domain_id", valueOfDomainId);
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/domains/{domain_id}/config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showDomainNameConfigRequest);
            var response = DoHttpRequestSync("GET", request);
            return JsonUtils.DeSerialize<ShowDomainNameConfigResponse>(response);
        }

        public SyncInvoker<ShowDomainNameConfigResponse> ShowDomainNameConfigInvoker(ShowDomainNameConfigRequest showDomainNameConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showDomainNameConfigRequest.DomainId, out var valueOfDomainId)) urlParam.Add("domain_id", valueOfDomainId);
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/domains/{domain_id}/config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showDomainNameConfigRequest);
            return new SyncInvoker<ShowDomainNameConfigResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowDomainNameConfigResponse>);
        }
        
        /// <summary>
        /// 查询流量封禁信息
        ///
        /// 查询流量封禁信息
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public ShowFlowBlockResponse ShowFlowBlock(ShowFlowBlockRequest showFlowBlockRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/policies/ddos/flow-block", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showFlowBlockRequest);
            var response = DoHttpRequestSync("GET", request);
            return JsonUtils.DeSerialize<ShowFlowBlockResponse>(response);
        }

        public SyncInvoker<ShowFlowBlockResponse> ShowFlowBlockInvoker(ShowFlowBlockRequest showFlowBlockRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/policies/ddos/flow-block", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showFlowBlockRequest);
            return new SyncInvoker<ShowFlowBlockResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowFlowBlockResponse>);
        }
        
        /// <summary>
        /// 查询实例详情
        ///
        /// 查询实例详情
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public ShowInstanceByInstanceIdResponse ShowInstanceByInstanceId(ShowInstanceByInstanceIdRequest showInstanceByInstanceIdRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showInstanceByInstanceIdRequest.InstanceId, out var valueOfInstanceId)) urlParam.Add("instance_id", valueOfInstanceId);
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/instances/{instance_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showInstanceByInstanceIdRequest);
            var response = DoHttpRequestSync("GET", request);
            return JsonUtils.DeSerialize<ShowInstanceByInstanceIdResponse>(response);
        }

        public SyncInvoker<ShowInstanceByInstanceIdResponse> ShowInstanceByInstanceIdInvoker(ShowInstanceByInstanceIdRequest showInstanceByInstanceIdRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showInstanceByInstanceIdRequest.InstanceId, out var valueOfInstanceId)) urlParam.Add("instance_id", valueOfInstanceId);
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/instances/{instance_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showInstanceByInstanceIdRequest);
            return new SyncInvoker<ShowInstanceByInstanceIdResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowInstanceByInstanceIdResponse>);
        }
        
        /// <summary>
        /// 查询WEB防护策略配置
        ///
        /// 查询WEB防护策略配置
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public ShowWafPolicyResponse ShowWafPolicy(ShowWafPolicyRequest showWafPolicyRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/policies/waf", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showWafPolicyRequest);
            var response = DoHttpRequestSync("GET", request);
            return JsonUtils.DeSerialize<ShowWafPolicyResponse>(response);
        }

        public SyncInvoker<ShowWafPolicyResponse> ShowWafPolicyInvoker(ShowWafPolicyRequest showWafPolicyRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/policies/waf", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showWafPolicyRequest);
            return new SyncInvoker<ShowWafPolicyResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowWafPolicyResponse>);
        }
        
        /// <summary>
        /// 查询CC攻击防护请求QPS
        ///
        /// 查询CC攻击防护请求QPS
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public ShowWafQpsResponse ShowWafQps(ShowWafQpsRequest showWafQpsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/domains/waf-info/flow/request/peak", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showWafQpsRequest);
            var response = DoHttpRequestSync("GET", request);
            return JsonUtils.DeSerialize<ShowWafQpsResponse>(response);
        }

        public SyncInvoker<ShowWafQpsResponse> ShowWafQpsInvoker(ShowWafQpsRequest showWafQpsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/domains/waf-info/flow/request/peak", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showWafQpsRequest);
            return new SyncInvoker<ShowWafQpsResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowWafQpsResponse>);
        }
        
        /// <summary>
        /// 更新高级告警通知配置
        ///
        /// 更新高级告警通知配置。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public UpdateAdvancedAlarmConfigResponse UpdateAdvancedAlarmConfig(UpdateAdvancedAlarmConfigRequest updateAdvancedAlarmConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateAdvancedAlarmConfigRequest.AlarmId, out var valueOfAlarmId)) urlParam.Add("alarm_id", valueOfAlarmId);
            var urlPath = HttpUtils.AddUrlPath("/v3/aad/alarms/{alarm_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateAdvancedAlarmConfigRequest);
            var response = DoHttpRequestSync("PUT", request);
            return JsonUtils.DeSerialize<UpdateAdvancedAlarmConfigResponse>(response);
        }

        public SyncInvoker<UpdateAdvancedAlarmConfigResponse> UpdateAdvancedAlarmConfigInvoker(UpdateAdvancedAlarmConfigRequest updateAdvancedAlarmConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateAdvancedAlarmConfigRequest.AlarmId, out var valueOfAlarmId)) urlParam.Add("alarm_id", valueOfAlarmId);
            var urlPath = HttpUtils.AddUrlPath("/v3/aad/alarms/{alarm_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateAdvancedAlarmConfigRequest);
            return new SyncInvoker<UpdateAdvancedAlarmConfigResponse>(this, "PUT", request, JsonUtils.DeSerialize<UpdateAdvancedAlarmConfigResponse>);
        }
        
        /// <summary>
        /// 更新高级告警配置
        ///
        /// 更新高级告警配置。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public UpdateCnadAdvancedAlarmConfigResponse UpdateCnadAdvancedAlarmConfig(UpdateCnadAdvancedAlarmConfigRequest updateCnadAdvancedAlarmConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateCnadAdvancedAlarmConfigRequest.AlarmId, out var valueOfAlarmId)) urlParam.Add("alarm_id", valueOfAlarmId);
            var urlPath = HttpUtils.AddUrlPath("/v2/cnad/alarms/{alarm_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateCnadAdvancedAlarmConfigRequest);
            var response = DoHttpRequestSync("PUT", request);
            return JsonUtils.DeSerialize<UpdateCnadAdvancedAlarmConfigResponse>(response);
        }

        public SyncInvoker<UpdateCnadAdvancedAlarmConfigResponse> UpdateCnadAdvancedAlarmConfigInvoker(UpdateCnadAdvancedAlarmConfigRequest updateCnadAdvancedAlarmConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateCnadAdvancedAlarmConfigRequest.AlarmId, out var valueOfAlarmId)) urlParam.Add("alarm_id", valueOfAlarmId);
            var urlPath = HttpUtils.AddUrlPath("/v2/cnad/alarms/{alarm_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateCnadAdvancedAlarmConfigRequest);
            return new SyncInvoker<UpdateCnadAdvancedAlarmConfigResponse>(this, "PUT", request, JsonUtils.DeSerialize<UpdateCnadAdvancedAlarmConfigResponse>);
        }
        
        /// <summary>
        /// 修改域名配置
        ///
        /// 修改域名配置
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public UpdateDomainConfigResponse UpdateDomainConfig(UpdateDomainConfigRequest updateDomainConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateDomainConfigRequest.DomainId, out var valueOfDomainId)) urlParam.Add("domain_id", valueOfDomainId);
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/domains/{domain_id}/config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateDomainConfigRequest);
            var response = DoHttpRequestSync("PUT", request);
            return JsonUtils.DeSerialize<UpdateDomainConfigResponse>(response);
        }

        public SyncInvoker<UpdateDomainConfigResponse> UpdateDomainConfigInvoker(UpdateDomainConfigRequest updateDomainConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateDomainConfigRequest.DomainId, out var valueOfDomainId)) urlParam.Add("domain_id", valueOfDomainId);
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/domains/{domain_id}/config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateDomainConfigRequest);
            return new SyncInvoker<UpdateDomainConfigResponse>(this, "PUT", request, JsonUtils.DeSerialize<UpdateDomainConfigResponse>);
        }
        
        /// <summary>
        /// 修改转发规则中的源站IP
        ///
        /// 修改转发规则中的源站IP
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public UpdateForwardRuleResponse UpdateForwardRule(UpdateForwardRuleRequest updateForwardRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateForwardRuleRequest.InstanceId, out var valueOfInstanceId)) urlParam.Add("instance_id", valueOfInstanceId);
            if (StringUtils.TryConvertToNonEmptyString(updateForwardRuleRequest.RuleId, out var valueOfRuleId)) urlParam.Add("rule_id", valueOfRuleId);
            if (StringUtils.TryConvertToNonEmptyString(updateForwardRuleRequest.Ip, out var valueOfIp)) urlParam.Add("ip", valueOfIp);
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/forward-rules/{instance_id}/{ip}/{rule_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateForwardRuleRequest);
            var response = DoHttpRequestSync("PUT", request);
            return JsonUtils.DeSerialize<UpdateForwardRuleResponse>(response);
        }

        public SyncInvoker<UpdateForwardRuleResponse> UpdateForwardRuleInvoker(UpdateForwardRuleRequest updateForwardRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateForwardRuleRequest.InstanceId, out var valueOfInstanceId)) urlParam.Add("instance_id", valueOfInstanceId);
            if (StringUtils.TryConvertToNonEmptyString(updateForwardRuleRequest.RuleId, out var valueOfRuleId)) urlParam.Add("rule_id", valueOfRuleId);
            if (StringUtils.TryConvertToNonEmptyString(updateForwardRuleRequest.Ip, out var valueOfIp)) urlParam.Add("ip", valueOfIp);
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/forward-rules/{instance_id}/{ip}/{rule_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateForwardRuleRequest);
            return new SyncInvoker<UpdateForwardRuleResponse>(this, "PUT", request, JsonUtils.DeSerialize<UpdateForwardRuleResponse>);
        }
        
        /// <summary>
        /// 修改频率控制规则
        ///
        /// 修改频率控制规则。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public UpdateFrequencyControlRuleResponse UpdateFrequencyControlRule(UpdateFrequencyControlRuleRequest updateFrequencyControlRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateFrequencyControlRuleRequest.PolicyId, out var valueOfPolicyId)) urlParam.Add("policy_id", valueOfPolicyId);
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/policies/{policy_id}/waf/frequency-control-rule", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateFrequencyControlRuleRequest);
            var response = DoHttpRequestSync("PUT", request);
            return JsonUtils.DeSerialize<UpdateFrequencyControlRuleResponse>(response);
        }

        public SyncInvoker<UpdateFrequencyControlRuleResponse> UpdateFrequencyControlRuleInvoker(UpdateFrequencyControlRuleRequest updateFrequencyControlRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateFrequencyControlRuleRequest.PolicyId, out var valueOfPolicyId)) urlParam.Add("policy_id", valueOfPolicyId);
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/policies/{policy_id}/waf/frequency-control-rule", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateFrequencyControlRuleRequest);
            return new SyncInvoker<UpdateFrequencyControlRuleResponse>(this, "PUT", request, JsonUtils.DeSerialize<UpdateFrequencyControlRuleResponse>);
        }
        
        /// <summary>
        /// 修改实例名称
        ///
        /// 修改实例名称
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public UpdateInstanceNameResponse UpdateInstanceName(UpdateInstanceNameRequest updateInstanceNameRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateInstanceNameRequest.InstanceId, out var valueOfInstanceId)) urlParam.Add("instance_id", valueOfInstanceId);
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/instances/{instance_id}/name", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateInstanceNameRequest);
            var response = DoHttpRequestSync("PUT", request);
            return JsonUtils.DeSerialize<UpdateInstanceNameResponse>(response);
        }

        public SyncInvoker<UpdateInstanceNameResponse> UpdateInstanceNameInvoker(UpdateInstanceNameRequest updateInstanceNameRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateInstanceNameRequest.InstanceId, out var valueOfInstanceId)) urlParam.Add("instance_id", valueOfInstanceId);
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/instances/{instance_id}/name", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateInstanceNameRequest);
            return new SyncInvoker<UpdateInstanceNameResponse>(this, "PUT", request, JsonUtils.DeSerialize<UpdateInstanceNameResponse>);
        }
        
        /// <summary>
        /// 修改实例规格
        ///
        /// 修改实例规格
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public UpgradeInstanceSpecResponse UpgradeInstanceSpec(UpgradeInstanceSpecRequest upgradeInstanceSpecRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/instance", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", upgradeInstanceSpecRequest);
            var response = DoHttpRequestSync("PUT", request);
            return JsonUtils.DeSerialize<UpgradeInstanceSpecResponse>(response);
        }

        public SyncInvoker<UpgradeInstanceSpecResponse> UpgradeInstanceSpecInvoker(UpgradeInstanceSpecRequest upgradeInstanceSpecRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/aad/instance", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", upgradeInstanceSpecRequest);
            return new SyncInvoker<UpgradeInstanceSpecResponse>(this, "PUT", request, JsonUtils.DeSerialize<UpgradeInstanceSpecResponse>);
        }
        
    }
}