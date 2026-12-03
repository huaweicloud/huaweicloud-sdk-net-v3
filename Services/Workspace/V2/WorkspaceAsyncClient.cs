using System;
using System.Net.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using HuaweiCloud.SDK.Core;
using HuaweiCloud.SDK.Workspace.V2.Model;

namespace HuaweiCloud.SDK.Workspace.V2
{
    public partial class WorkspaceAsyncClient : Client
    {
        public static ClientBuilder<WorkspaceAsyncClient> NewBuilder()
        {
            return new ClientBuilder<WorkspaceAsyncClient>();
        }

        
        /// <summary>
        /// 获取云办公服务接入地址备份配置
        ///
        /// 该接口用于获取云办公服务接入地址备份配置。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListAccessAddressBackupConfigResponse> ListAccessAddressBackupConfigAsync(ListAccessAddressBackupConfigRequest listAccessAddressBackupConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/access-config/address-backup", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAccessAddressBackupConfigRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListAccessAddressBackupConfigResponse>(response);
        }

        public AsyncInvoker<ListAccessAddressBackupConfigResponse> ListAccessAddressBackupConfigAsyncInvoker(ListAccessAddressBackupConfigRequest listAccessAddressBackupConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/access-config/address-backup", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAccessAddressBackupConfigRequest);
            return new AsyncInvoker<ListAccessAddressBackupConfigResponse>(this, "GET", request, JsonUtils.DeSerialize<ListAccessAddressBackupConfigResponse>);
        }
        
        /// <summary>
        /// 修改云办公服务接入地址备份配置
        ///
        /// 该接口用于修改云办公服务接入地址备份配置。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateAccessAddressBackupConfigResponse> UpdateAccessAddressBackupConfigAsync(UpdateAccessAddressBackupConfigRequest updateAccessAddressBackupConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/access-config/address-backup", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateAccessAddressBackupConfigRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<UpdateAccessAddressBackupConfigResponse>(response);
        }

        public AsyncInvoker<UpdateAccessAddressBackupConfigResponse> UpdateAccessAddressBackupConfigAsyncInvoker(UpdateAccessAddressBackupConfigRequest updateAccessAddressBackupConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/access-config/address-backup", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateAccessAddressBackupConfigRequest);
            return new AsyncInvoker<UpdateAccessAddressBackupConfigResponse>(this, "POST", request, JsonUtils.DeSerializeNull<UpdateAccessAddressBackupConfigResponse>);
        }
        
        /// <summary>
        /// 删除接入策略
        ///
        /// 该接口用于删除指定接入策略。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchDeleteAccessPoliciesResponse> BatchDeleteAccessPoliciesAsync(BatchDeleteAccessPoliciesRequest batchDeleteAccessPoliciesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/access-policy", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteAccessPoliciesRequest);
            var response = await DoHttpRequestAsync("DELETE", request);
            return JsonUtils.DeSerializeNull<BatchDeleteAccessPoliciesResponse>(response);
        }

        public AsyncInvoker<BatchDeleteAccessPoliciesResponse> BatchDeleteAccessPoliciesAsyncInvoker(BatchDeleteAccessPoliciesRequest batchDeleteAccessPoliciesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/access-policy", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteAccessPoliciesRequest);
            return new AsyncInvoker<BatchDeleteAccessPoliciesResponse>(this, "DELETE", request, JsonUtils.DeSerializeNull<BatchDeleteAccessPoliciesResponse>);
        }
        
        /// <summary>
        /// 创建接入策略
        ///
        /// 该接口用于创建接入策略。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateAccessPolicyResponse> CreateAccessPolicyAsync(CreateAccessPolicyRequest createAccessPolicyRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/access-policy", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createAccessPolicyRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<CreateAccessPolicyResponse>(response);
        }

        public AsyncInvoker<CreateAccessPolicyResponse> CreateAccessPolicyAsyncInvoker(CreateAccessPolicyRequest createAccessPolicyRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/access-policy", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createAccessPolicyRequest);
            return new AsyncInvoker<CreateAccessPolicyResponse>(this, "POST", request, JsonUtils.DeSerializeNull<CreateAccessPolicyResponse>);
        }
        
        /// <summary>
        /// 导入ip模板下载
        ///
        /// 该接口用于导入Ip模板下载。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExportIpTemplateResponse> ExportIpTemplateAsync(ExportIpTemplateRequest exportIpTemplateRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/ip/template/download", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportIpTemplateRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerializeNull<ExportIpTemplateResponse>(response);
        }

        public AsyncInvoker<ExportIpTemplateResponse> ExportIpTemplateAsyncInvoker(ExportIpTemplateRequest exportIpTemplateRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/ip/template/download", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportIpTemplateRequest);
            return new AsyncInvoker<ExportIpTemplateResponse>(this, "GET", request, JsonUtils.DeSerializeNull<ExportIpTemplateResponse>);
        }
        
        /// <summary>
        /// 导入ip列表
        ///
        /// 以excel文件形式导入ip列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ImportIpResponse> ImportIpAsync(ImportIpRequest importIpRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/ip/import", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "multipart/form-data", importIpRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ImportIpResponse>(response);
        }

        public AsyncInvoker<ImportIpResponse> ImportIpAsyncInvoker(ImportIpRequest importIpRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/ip/import", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "multipart/form-data", importIpRequest);
            return new AsyncInvoker<ImportIpResponse>(this, "POST", request, JsonUtils.DeSerialize<ImportIpResponse>);
        }
        
        /// <summary>
        /// 查询接入策略
        ///
        /// 该接口用于查询接入策略。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListAccessPoliciesResponse> ListAccessPoliciesAsync(ListAccessPoliciesRequest listAccessPoliciesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/access-policy", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAccessPoliciesRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListAccessPoliciesResponse>(response);
        }

        public AsyncInvoker<ListAccessPoliciesResponse> ListAccessPoliciesAsyncInvoker(ListAccessPoliciesRequest listAccessPoliciesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/access-policy", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAccessPoliciesRequest);
            return new AsyncInvoker<ListAccessPoliciesResponse>(this, "GET", request, JsonUtils.DeSerialize<ListAccessPoliciesResponse>);
        }
        
        /// <summary>
        /// 查询指定接入策略的应用对象
        ///
        /// 该接口用于查询指定接入策略的应用对象。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListAccessPolicyObjectsResponse> ListAccessPolicyObjectsAsync(ListAccessPolicyObjectsRequest listAccessPolicyObjectsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listAccessPolicyObjectsRequest.AccessPolicyId, out var valueOfAccessPolicyId)) urlParam.Add("access_policy_id", valueOfAccessPolicyId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/access-policy/{access_policy_id}/objects", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAccessPolicyObjectsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListAccessPolicyObjectsResponse>(response);
        }

        public AsyncInvoker<ListAccessPolicyObjectsResponse> ListAccessPolicyObjectsAsyncInvoker(ListAccessPolicyObjectsRequest listAccessPolicyObjectsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listAccessPolicyObjectsRequest.AccessPolicyId, out var valueOfAccessPolicyId)) urlParam.Add("access_policy_id", valueOfAccessPolicyId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/access-policy/{access_policy_id}/objects", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAccessPolicyObjectsRequest);
            return new AsyncInvoker<ListAccessPolicyObjectsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListAccessPolicyObjectsResponse>);
        }
        
        /// <summary>
        /// 更新指定接入策略
        ///
        /// 该接口用于更新指定接入策略。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateAccessPolicyResponse> UpdateAccessPolicyAsync(UpdateAccessPolicyRequest updateAccessPolicyRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateAccessPolicyRequest.AccessPolicyId, out var valueOfAccessPolicyId)) urlParam.Add("access_policy_id", valueOfAccessPolicyId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/access-policy/{access_policy_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateAccessPolicyRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerializeNull<UpdateAccessPolicyResponse>(response);
        }

        public AsyncInvoker<UpdateAccessPolicyResponse> UpdateAccessPolicyAsyncInvoker(UpdateAccessPolicyRequest updateAccessPolicyRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateAccessPolicyRequest.AccessPolicyId, out var valueOfAccessPolicyId)) urlParam.Add("access_policy_id", valueOfAccessPolicyId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/access-policy/{access_policy_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateAccessPolicyRequest);
            return new AsyncInvoker<UpdateAccessPolicyResponse>(this, "PUT", request, JsonUtils.DeSerializeNull<UpdateAccessPolicyResponse>);
        }
        
        /// <summary>
        /// 更新指定接入策略的应用对象
        ///
        /// 该接口用于更新指定接入策略的应用对象。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateAccessPolicyObjectsResponse> UpdateAccessPolicyObjectsAsync(UpdateAccessPolicyObjectsRequest updateAccessPolicyObjectsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateAccessPolicyObjectsRequest.AccessPolicyId, out var valueOfAccessPolicyId)) urlParam.Add("access_policy_id", valueOfAccessPolicyId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/access-policy/{access_policy_id}/objects", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateAccessPolicyObjectsRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerializeNull<UpdateAccessPolicyObjectsResponse>(response);
        }

        public AsyncInvoker<UpdateAccessPolicyObjectsResponse> UpdateAccessPolicyObjectsAsyncInvoker(UpdateAccessPolicyObjectsRequest updateAccessPolicyObjectsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateAccessPolicyObjectsRequest.AccessPolicyId, out var valueOfAccessPolicyId)) urlParam.Add("access_policy_id", valueOfAccessPolicyId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/access-policy/{access_policy_id}/objects", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateAccessPolicyObjectsRequest);
            return new AsyncInvoker<UpdateAccessPolicyObjectsResponse>(this, "PUT", request, JsonUtils.DeSerializeNull<UpdateAccessPolicyObjectsResponse>);
        }
        
        /// <summary>
        /// 开通委托功能
        ///
        /// 开通委托功能。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateAgenciesResponse> CreateAgenciesAsync(CreateAgenciesRequest createAgenciesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/agencies", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createAgenciesRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<CreateAgenciesResponse>(response);
        }

        public AsyncInvoker<CreateAgenciesResponse> CreateAgenciesAsyncInvoker(CreateAgenciesRequest createAgenciesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/agencies", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createAgenciesRequest);
            return new AsyncInvoker<CreateAgenciesResponse>(this, "POST", request, JsonUtils.DeSerializeNull<CreateAgenciesResponse>);
        }
        
        /// <summary>
        /// 查询委托功能
        ///
        /// 查询委托功能。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListAgenciesResponse> ListAgenciesAsync(ListAgenciesRequest listAgenciesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/agencies", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAgenciesRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListAgenciesResponse>(response);
        }

        public AsyncInvoker<ListAgenciesResponse> ListAgenciesAsyncInvoker(ListAgenciesRequest listAgenciesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/agencies", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAgenciesRequest);
            return new AsyncInvoker<ListAgenciesResponse>(this, "GET", request, JsonUtils.DeSerialize<ListAgenciesResponse>);
        }
        
        /// <summary>
        /// 查询 Agent 实例列表
        ///
        /// 查询 Agent 实例列表，支持多条件筛选、排序和分页。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListAgentInstancesResponse> ListAgentInstancesAsync(ListAgentInstancesRequest listAgentInstancesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/instances", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAgentInstancesRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListAgentInstancesResponse>(response);
        }

        public AsyncInvoker<ListAgentInstancesResponse> ListAgentInstancesAsyncInvoker(ListAgentInstancesRequest listAgentInstancesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/instances", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAgentInstancesRequest);
            return new AsyncInvoker<ListAgentInstancesResponse>(this, "GET", request, JsonUtils.DeSerialize<ListAgentInstancesResponse>);
        }
        
        /// <summary>
        /// 查询 Agent 实例关联的模型分组列表
        ///
        /// 根据 Agent 实例 ID 查询其关联的所有模型分组，按优先级升序排列，支持分页。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListInstanceModelGroupsResponse> ListInstanceModelGroupsAsync(ListInstanceModelGroupsRequest listInstanceModelGroupsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listInstanceModelGroupsRequest.InstanceId, out var valueOfInstanceId)) urlParam.Add("instance_id", valueOfInstanceId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/instances/{instance_id}/model-groups", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listInstanceModelGroupsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListInstanceModelGroupsResponse>(response);
        }

        public AsyncInvoker<ListInstanceModelGroupsResponse> ListInstanceModelGroupsAsyncInvoker(ListInstanceModelGroupsRequest listInstanceModelGroupsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listInstanceModelGroupsRequest.InstanceId, out var valueOfInstanceId)) urlParam.Add("instance_id", valueOfInstanceId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/instances/{instance_id}/model-groups", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listInstanceModelGroupsRequest);
            return new AsyncInvoker<ListInstanceModelGroupsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListInstanceModelGroupsResponse>);
        }
        
        /// <summary>
        /// 查询 Agent 实例统计信息
        ///
        /// 查询 Agent 实例统计信息，包括桌面总数、未配置模型桌面数、未配置通道桌面数、存在风险桌面数。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListInstanceStatisticsResponse> ListInstanceStatisticsAsync(ListInstanceStatisticsRequest listInstanceStatisticsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/instances/statistics", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listInstanceStatisticsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListInstanceStatisticsResponse>(response);
        }

        public AsyncInvoker<ListInstanceStatisticsResponse> ListInstanceStatisticsAsyncInvoker(ListInstanceStatisticsRequest listInstanceStatisticsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/instances/statistics", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listInstanceStatisticsRequest);
            return new AsyncInvoker<ListInstanceStatisticsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListInstanceStatisticsResponse>);
        }
        
        /// <summary>
        /// 查询订阅AI助手的项目，用户组，用户列表
        ///
        /// 查询订阅AI助手的项目，用户组，用户列表
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListSubscribeAiAssistantUsersResponse> ListSubscribeAiAssistantUsersAsync(ListSubscribeAiAssistantUsersRequest listSubscribeAiAssistantUsersRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/users/ai-assistant/subscribe", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listSubscribeAiAssistantUsersRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListSubscribeAiAssistantUsersResponse>(response);
        }

        public AsyncInvoker<ListSubscribeAiAssistantUsersResponse> ListSubscribeAiAssistantUsersAsyncInvoker(ListSubscribeAiAssistantUsersRequest listSubscribeAiAssistantUsersRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/users/ai-assistant/subscribe", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listSubscribeAiAssistantUsersRequest);
            return new AsyncInvoker<ListSubscribeAiAssistantUsersResponse>(this, "GET", request, JsonUtils.DeSerialize<ListSubscribeAiAssistantUsersResponse>);
        }
        
        /// <summary>
        /// 查询用户使用频次统计
        ///
        /// 查询用户使用频次统计。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowAiAssistantUsageFrequencyResponse> ShowAiAssistantUsageFrequencyAsync(ShowAiAssistantUsageFrequencyRequest showAiAssistantUsageFrequencyRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/users/ai-assistant/statistics/usage-frequency", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showAiAssistantUsageFrequencyRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowAiAssistantUsageFrequencyResponse>(response);
        }

        public AsyncInvoker<ShowAiAssistantUsageFrequencyResponse> ShowAiAssistantUsageFrequencyAsyncInvoker(ShowAiAssistantUsageFrequencyRequest showAiAssistantUsageFrequencyRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/users/ai-assistant/statistics/usage-frequency", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showAiAssistantUsageFrequencyRequest);
            return new AsyncInvoker<ShowAiAssistantUsageFrequencyResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowAiAssistantUsageFrequencyResponse>);
        }
        
        /// <summary>
        /// 订阅和取消AI助手
        ///
        /// 订阅用户可以使用ai提供的能力。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<SubscribeAiAssistantResponse> SubscribeAiAssistantAsync(SubscribeAiAssistantRequest subscribeAiAssistantRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/users/ai-assistant/subscribe", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", subscribeAiAssistantRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<SubscribeAiAssistantResponse>(response);
        }

        public AsyncInvoker<SubscribeAiAssistantResponse> SubscribeAiAssistantAsyncInvoker(SubscribeAiAssistantRequest subscribeAiAssistantRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/users/ai-assistant/subscribe", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", subscribeAiAssistantRequest);
            return new AsyncInvoker<SubscribeAiAssistantResponse>(this, "POST", request, JsonUtils.DeSerializeNull<SubscribeAiAssistantResponse>);
        }
        
        /// <summary>
        /// 查询告警统计
        ///
        /// 返回各级别告警数。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListAlarmStatisticsResponse> ListAlarmStatisticsAsync(ListAlarmStatisticsRequest listAlarmStatisticsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics/alarms", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAlarmStatisticsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListAlarmStatisticsResponse>(response);
        }

        public AsyncInvoker<ListAlarmStatisticsResponse> ListAlarmStatisticsAsyncInvoker(ListAlarmStatisticsRequest listAlarmStatisticsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics/alarms", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAlarmStatisticsRequest);
            return new AsyncInvoker<ListAlarmStatisticsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListAlarmStatisticsResponse>);
        }
        
        /// <summary>
        /// 查询告警列表
        ///
        /// 从ces查询告警列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListAlarmsResponse> ListAlarmsAsync(ListAlarmsRequest listAlarmsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/alarms", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAlarmsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListAlarmsResponse>(response);
        }

        public AsyncInvoker<ListAlarmsResponse> ListAlarmsAsyncInvoker(ListAlarmsRequest listAlarmsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/alarms", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAlarmsRequest);
            return new AsyncInvoker<ListAlarmsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListAlarmsResponse>);
        }
        
        /// <summary>
        /// 批量删除应用
        ///
        /// 批量删除应用。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchDeleteAppsResponse> BatchDeleteAppsAsync(BatchDeleteAppsRequest batchDeleteAppsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/apps/actions/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteAppsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<BatchDeleteAppsResponse>(response);
        }

        public AsyncInvoker<BatchDeleteAppsResponse> BatchDeleteAppsAsyncInvoker(BatchDeleteAppsRequest batchDeleteAppsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/apps/actions/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteAppsRequest);
            return new AsyncInvoker<BatchDeleteAppsResponse>(this, "POST", request, JsonUtils.DeSerializeNull<BatchDeleteAppsResponse>);
        }
        
        /// <summary>
        /// 批量删除job
        ///
        /// 批量删除job。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchDeleteJobsResponse> BatchDeleteJobsAsync(BatchDeleteJobsRequest batchDeleteJobsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/jobs/actions/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteJobsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<BatchDeleteJobsResponse>(response);
        }

        public AsyncInvoker<BatchDeleteJobsResponse> BatchDeleteJobsAsyncInvoker(BatchDeleteJobsRequest batchDeleteJobsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/jobs/actions/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteJobsRequest);
            return new AsyncInvoker<BatchDeleteJobsResponse>(this, "POST", request, JsonUtils.DeSerializeNull<BatchDeleteJobsResponse>);
        }
        
        /// <summary>
        /// 批量设置不可见
        ///
        /// 批量设置不可见。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchDisableAppsResponse> BatchDisableAppsAsync(BatchDisableAppsRequest batchDisableAppsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/apps/actions/batch-disable", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDisableAppsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<BatchDisableAppsResponse>(response);
        }

        public AsyncInvoker<BatchDisableAppsResponse> BatchDisableAppsAsyncInvoker(BatchDisableAppsRequest batchDisableAppsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/apps/actions/batch-disable", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDisableAppsRequest);
            return new AsyncInvoker<BatchDisableAppsResponse>(this, "POST", request, JsonUtils.DeSerializeNull<BatchDisableAppsResponse>);
        }
        
        /// <summary>
        /// 批量设置可见
        ///
        /// 批量设置可见。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchEnableAppsResponse> BatchEnableAppsAsync(BatchEnableAppsRequest batchEnableAppsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/apps/actions/batch-enable", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchEnableAppsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<BatchEnableAppsResponse>(response);
        }

        public AsyncInvoker<BatchEnableAppsResponse> BatchEnableAppsAsyncInvoker(BatchEnableAppsRequest batchEnableAppsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/apps/actions/batch-enable", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchEnableAppsRequest);
            return new AsyncInvoker<BatchEnableAppsResponse>(this, "POST", request, JsonUtils.DeSerializeNull<BatchEnableAppsResponse>);
        }
        
        /// <summary>
        /// 批量自动安装安装应用
        ///
        /// 批量自动安装安装应用 (应用需支持静默安装或者解压安装)。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchInstallAppsResponse> BatchInstallAppsAsync(BatchInstallAppsRequest batchInstallAppsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/apps/actions/batch-auto-install", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchInstallAppsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<BatchInstallAppsResponse>(response);
        }

        public AsyncInvoker<BatchInstallAppsResponse> BatchInstallAppsAsyncInvoker(BatchInstallAppsRequest batchInstallAppsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/apps/actions/batch-auto-install", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchInstallAppsRequest);
            return new AsyncInvoker<BatchInstallAppsResponse>(this, "POST", request, JsonUtils.DeSerializeNull<BatchInstallAppsResponse>);
        }
        
        /// <summary>
        /// 批量设置应用授权
        ///
        /// 批量设置应用授权。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchUpdateAppAuthorizationsResponse> BatchUpdateAppAuthorizationsAsync(BatchUpdateAppAuthorizationsRequest batchUpdateAppAuthorizationsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/apps/actions/batch-assign-authorization", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchUpdateAppAuthorizationsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<BatchUpdateAppAuthorizationsResponse>(response);
        }

        public AsyncInvoker<BatchUpdateAppAuthorizationsResponse> BatchUpdateAppAuthorizationsAsyncInvoker(BatchUpdateAppAuthorizationsRequest batchUpdateAppAuthorizationsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/apps/actions/batch-assign-authorization", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchUpdateAppAuthorizationsRequest);
            return new AsyncInvoker<BatchUpdateAppAuthorizationsResponse>(this, "POST", request, JsonUtils.DeSerializeNull<BatchUpdateAppAuthorizationsResponse>);
        }
        
        /// <summary>
        /// 添加并授权默认桶
        ///
        /// 添加并授权默认桶,桶不存在时会自动创建OBS桶。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateAndAuthorizeBucketResponse> CreateAndAuthorizeBucketAsync(CreateAndAuthorizeBucketRequest createAndAuthorizeBucketRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/buckets", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createAndAuthorizeBucketRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreateAndAuthorizeBucketResponse>(response);
        }

        public AsyncInvoker<CreateAndAuthorizeBucketResponse> CreateAndAuthorizeBucketAsyncInvoker(CreateAndAuthorizeBucketRequest createAndAuthorizeBucketRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/buckets", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createAndAuthorizeBucketRequest);
            return new AsyncInvoker<CreateAndAuthorizeBucketResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateAndAuthorizeBucketResponse>);
        }
        
        /// <summary>
        /// 生成访问凭证信息
        ///
        /// 生成桶凭证信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateBucketCredentialResponse> CreateBucketCredentialAsync(CreateBucketCredentialRequest createBucketCredentialRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/buckets/actions/create-credential", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createBucketCredentialRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreateBucketCredentialResponse>(response);
        }

        public AsyncInvoker<CreateBucketCredentialResponse> CreateBucketCredentialAsyncInvoker(CreateBucketCredentialRequest createBucketCredentialRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/buckets/actions/create-credential", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createBucketCredentialRequest);
            return new AsyncInvoker<CreateBucketCredentialResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateBucketCredentialResponse>);
        }
        
        /// <summary>
        /// 删除应用
        ///
        /// 删除应用。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteAppResponse> DeleteAppAsync(DeleteAppRequest deleteAppRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteAppRequest.AppId, out var valueOfAppId)) urlParam.Add("app_id", valueOfAppId);
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/apps/{app_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteAppRequest);
            var response = await DoHttpRequestAsync("DELETE", request);
            return JsonUtils.DeSerializeNull<DeleteAppResponse>(response);
        }

        public AsyncInvoker<DeleteAppResponse> DeleteAppAsyncInvoker(DeleteAppRequest deleteAppRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteAppRequest.AppId, out var valueOfAppId)) urlParam.Add("app_id", valueOfAppId);
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/apps/{app_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteAppRequest);
            return new AsyncInvoker<DeleteAppResponse>(this, "DELETE", request, JsonUtils.DeSerializeNull<DeleteAppResponse>);
        }
        
        /// <summary>
        /// 自动安装应用
        ///
        /// 自动安装应用(应用需支持静默安装或者解压安装)。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<InstallAppResponse> InstallAppAsync(InstallAppRequest installAppRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(installAppRequest.AppId, out var valueOfAppId)) urlParam.Add("app_id", valueOfAppId);
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/apps/{app_id}/actions/auto-install", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", installAppRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<InstallAppResponse>(response);
        }

        public AsyncInvoker<InstallAppResponse> InstallAppAsyncInvoker(InstallAppRequest installAppRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(installAppRequest.AppId, out var valueOfAppId)) urlParam.Add("app_id", valueOfAppId);
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/apps/{app_id}/actions/auto-install", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", installAppRequest);
            return new AsyncInvoker<InstallAppResponse>(this, "POST", request, JsonUtils.DeSerializeNull<InstallAppResponse>);
        }
        
        /// <summary>
        /// 查询应用授权信息
        ///
        /// 查询应用授权信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListAppAuthorizationsResponse> ListAppAuthorizationsAsync(ListAppAuthorizationsRequest listAppAuthorizationsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listAppAuthorizationsRequest.AppId, out var valueOfAppId)) urlParam.Add("app_id", valueOfAppId);
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/apps/{app_id}/authorizations", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAppAuthorizationsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListAppAuthorizationsResponse>(response);
        }

        public AsyncInvoker<ListAppAuthorizationsResponse> ListAppAuthorizationsAsyncInvoker(ListAppAuthorizationsRequest listAppAuthorizationsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listAppAuthorizationsRequest.AppId, out var valueOfAppId)) urlParam.Add("app_id", valueOfAppId);
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/apps/{app_id}/authorizations", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAppAuthorizationsRequest);
            return new AsyncInvoker<ListAppAuthorizationsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListAppAuthorizationsResponse>);
        }
        
        /// <summary>
        /// 查询应用分类信息
        ///
        /// 查询应用分类信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListAppCatalogsResponse> ListAppCatalogsAsync(ListAppCatalogsRequest listAppCatalogsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/app-catalogs", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAppCatalogsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListAppCatalogsResponse>(response);
        }

        public AsyncInvoker<ListAppCatalogsResponse> ListAppCatalogsAsyncInvoker(ListAppCatalogsRequest listAppCatalogsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/app-catalogs", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAppCatalogsRequest);
            return new AsyncInvoker<ListAppCatalogsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListAppCatalogsResponse>);
        }
        
        /// <summary>
        /// 按照名称分页查询应用
        ///
        /// 按照名称分页查询应用。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListAppsResponse> ListAppsAsync(ListAppsRequest listAppsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/apps", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAppsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListAppsResponse>(response);
        }

        public AsyncInvoker<ListAppsResponse> ListAppsAsyncInvoker(ListAppsRequest listAppsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/apps", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAppsRequest);
            return new AsyncInvoker<ListAppsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListAppsResponse>);
        }
        
        /// <summary>
        /// 查询应用安装job信息
        ///
        /// 查询应用安装job信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListJobsResponse> ListJobsAsync(ListJobsRequest listJobsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/jobs", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listJobsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListJobsResponse>(response);
        }

        public AsyncInvoker<ListJobsResponse> ListJobsAsyncInvoker(ListJobsRequest listJobsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/jobs", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listJobsRequest);
            return new AsyncInvoker<ListJobsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListJobsResponse>);
        }
        
        /// <summary>
        /// 重试失败job
        ///
        /// 重试指定失败job(仅支持失败job重试，其他类型job重试会响应错误)。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<RetryJobsResponse> RetryJobsAsync(RetryJobsRequest retryJobsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/jobs/actions/retry", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", retryJobsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<RetryJobsResponse>(response);
        }

        public AsyncInvoker<RetryJobsResponse> RetryJobsAsyncInvoker(RetryJobsRequest retryJobsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/jobs/actions/retry", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", retryJobsRequest);
            return new AsyncInvoker<RetryJobsResponse>(this, "POST", request, JsonUtils.DeSerializeNull<RetryJobsResponse>);
        }
        
        /// <summary>
        /// 设置应用授权
        ///
        /// 设置应用授权。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateAppAuthorizationsResponse> UpdateAppAuthorizationsAsync(UpdateAppAuthorizationsRequest updateAppAuthorizationsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateAppAuthorizationsRequest.AppId, out var valueOfAppId)) urlParam.Add("app_id", valueOfAppId);
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/apps/{app_id}/actions/assign-authorizations", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateAppAuthorizationsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<UpdateAppAuthorizationsResponse>(response);
        }

        public AsyncInvoker<UpdateAppAuthorizationsResponse> UpdateAppAuthorizationsAsyncInvoker(UpdateAppAuthorizationsRequest updateAppAuthorizationsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateAppAuthorizationsRequest.AppId, out var valueOfAppId)) urlParam.Add("app_id", valueOfAppId);
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/apps/{app_id}/actions/assign-authorizations", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateAppAuthorizationsRequest);
            return new AsyncInvoker<UpdateAppAuthorizationsResponse>(this, "POST", request, JsonUtils.DeSerializeNull<UpdateAppAuthorizationsResponse>);
        }
        
        /// <summary>
        /// 修改应用
        ///
        /// 修改应用。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateUploadedAppResponse> UpdateUploadedAppAsync(UpdateUploadedAppRequest updateUploadedAppRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateUploadedAppRequest.AppId, out var valueOfAppId)) urlParam.Add("app_id", valueOfAppId);
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/apps/{app_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateUploadedAppRequest);
            var response = await DoHttpRequestAsync("PATCH", request);
            return JsonUtils.DeSerialize<UpdateUploadedAppResponse>(response);
        }

        public AsyncInvoker<UpdateUploadedAppResponse> UpdateUploadedAppAsyncInvoker(UpdateUploadedAppRequest updateUploadedAppRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateUploadedAppRequest.AppId, out var valueOfAppId)) urlParam.Add("app_id", valueOfAppId);
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/apps/{app_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateUploadedAppRequest);
            return new AsyncInvoker<UpdateUploadedAppResponse>(this, "PATCH", request, JsonUtils.DeSerialize<UpdateUploadedAppResponse>);
        }
        
        /// <summary>
        /// 添加应用
        ///
        /// 添加应用应用。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UploadAppResponse> UploadAppAsync(UploadAppRequest uploadAppRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/apps", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", uploadAppRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<UploadAppResponse>(response);
        }

        public AsyncInvoker<UploadAppResponse> UploadAppAsyncInvoker(UploadAppRequest uploadAppRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/apps", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", uploadAppRequest);
            return new AsyncInvoker<UploadAppResponse>(this, "POST", request, JsonUtils.DeSerialize<UploadAppResponse>);
        }
        
        /// <summary>
        /// 增加管控规则
        ///
        /// 增加管控规则。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<AddRestrictedRuleResponse> AddRestrictedRuleAsync(AddRestrictedRuleRequest addRestrictedRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/app-restricted-rules", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", addRestrictedRuleRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<AddRestrictedRuleResponse>(response);
        }

        public AsyncInvoker<AddRestrictedRuleResponse> AddRestrictedRuleAsyncInvoker(AddRestrictedRuleRequest addRestrictedRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/app-restricted-rules", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", addRestrictedRuleRequest);
            return new AsyncInvoker<AddRestrictedRuleResponse>(this, "POST", request, JsonUtils.DeSerializeNull<AddRestrictedRuleResponse>);
        }
        
        /// <summary>
        /// 批量删除规则
        ///
        /// 批量删除规则。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchDeleteAppRulesResponse> BatchDeleteAppRulesAsync(BatchDeleteAppRulesRequest batchDeleteAppRulesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/app-rules/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteAppRulesRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<BatchDeleteAppRulesResponse>(response);
        }

        public AsyncInvoker<BatchDeleteAppRulesResponse> BatchDeleteAppRulesAsyncInvoker(BatchDeleteAppRulesRequest batchDeleteAppRulesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/app-rules/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteAppRulesRequest);
            return new AsyncInvoker<BatchDeleteAppRulesResponse>(this, "POST", request, JsonUtils.DeSerializeNull<BatchDeleteAppRulesResponse>);
        }
        
        /// <summary>
        /// 创建应用规则
        ///
        /// 创建应用规则。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateAppRuleResponse> CreateAppRuleAsync(CreateAppRuleRequest createAppRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/app-rules", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createAppRuleRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreateAppRuleResponse>(response);
        }

        public AsyncInvoker<CreateAppRuleResponse> CreateAppRuleAsyncInvoker(CreateAppRuleRequest createAppRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/app-rules", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createAppRuleRequest);
            return new AsyncInvoker<CreateAppRuleResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateAppRuleResponse>);
        }
        
        /// <summary>
        /// 删除应用规则
        ///
        /// 删除应用规则。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteAppRuleResponse> DeleteAppRuleAsync(DeleteAppRuleRequest deleteAppRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteAppRuleRequest.RuleId, out var valueOfRuleId)) urlParam.Add("rule_id", valueOfRuleId);
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/app-rules/{rule_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteAppRuleRequest);
            var response = await DoHttpRequestAsync("DELETE", request);
            return JsonUtils.DeSerializeNull<DeleteAppRuleResponse>(response);
        }

        public AsyncInvoker<DeleteAppRuleResponse> DeleteAppRuleAsyncInvoker(DeleteAppRuleRequest deleteAppRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteAppRuleRequest.RuleId, out var valueOfRuleId)) urlParam.Add("rule_id", valueOfRuleId);
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/app-rules/{rule_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteAppRuleRequest);
            return new AsyncInvoker<DeleteAppRuleResponse>(this, "DELETE", request, JsonUtils.DeSerializeNull<DeleteAppRuleResponse>);
        }
        
        /// <summary>
        /// 批量删除管控规则
        ///
        /// 批量删除管控规则。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteRestrictedRuleResponse> DeleteRestrictedRuleAsync(DeleteRestrictedRuleRequest deleteRestrictedRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/app-restricted-rules/actions/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteRestrictedRuleRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<DeleteRestrictedRuleResponse>(response);
        }

        public AsyncInvoker<DeleteRestrictedRuleResponse> DeleteRestrictedRuleAsyncInvoker(DeleteRestrictedRuleRequest deleteRestrictedRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/app-restricted-rules/actions/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteRestrictedRuleRequest);
            return new AsyncInvoker<DeleteRestrictedRuleResponse>(this, "POST", request, JsonUtils.DeSerializeNull<DeleteRestrictedRuleResponse>);
        }
        
        /// <summary>
        /// 禁用规则管控
        ///
        /// 禁用规则管控。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DisableRuleRestrictionResponse> DisableRuleRestrictionAsync(DisableRuleRestrictionRequest disableRuleRestrictionRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/app-rules/actions/disable-rule-restriction", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", disableRuleRestrictionRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<DisableRuleRestrictionResponse>(response);
        }

        public AsyncInvoker<DisableRuleRestrictionResponse> DisableRuleRestrictionAsyncInvoker(DisableRuleRestrictionRequest disableRuleRestrictionRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/app-rules/actions/disable-rule-restriction", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", disableRuleRestrictionRequest);
            return new AsyncInvoker<DisableRuleRestrictionResponse>(this, "POST", request, JsonUtils.DeSerializeNull<DisableRuleRestrictionResponse>);
        }
        
        /// <summary>
        /// 启用规则管控
        ///
        /// 启用规则管控。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<EnableRuleRestrictionResponse> EnableRuleRestrictionAsync(EnableRuleRestrictionRequest enableRuleRestrictionRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/app-rules/actions/enable-rule-restriction", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", enableRuleRestrictionRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<EnableRuleRestrictionResponse>(response);
        }

        public AsyncInvoker<EnableRuleRestrictionResponse> EnableRuleRestrictionAsyncInvoker(EnableRuleRestrictionRequest enableRuleRestrictionRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/app-rules/actions/enable-rule-restriction", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", enableRuleRestrictionRequest);
            return new AsyncInvoker<EnableRuleRestrictionResponse>(this, "POST", request, JsonUtils.DeSerializeNull<EnableRuleRestrictionResponse>);
        }
        
        /// <summary>
        /// 查询应用规则
        ///
        /// 查询应用规则。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListAppRuleResponse> ListAppRuleAsync(ListAppRuleRequest listAppRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/app-rules", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAppRuleRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListAppRuleResponse>(response);
        }

        public AsyncInvoker<ListAppRuleResponse> ListAppRuleAsyncInvoker(ListAppRuleRequest listAppRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/app-rules", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAppRuleRequest);
            return new AsyncInvoker<ListAppRuleResponse>(this, "GET", request, JsonUtils.DeSerialize<ListAppRuleResponse>);
        }
        
        /// <summary>
        /// 查询管控规则列表
        ///
        /// 查询管控规则列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListRestrictedRuleResponse> ListRestrictedRuleAsync(ListRestrictedRuleRequest listRestrictedRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/app-restricted-rules", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listRestrictedRuleRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListRestrictedRuleResponse>(response);
        }

        public AsyncInvoker<ListRestrictedRuleResponse> ListRestrictedRuleAsyncInvoker(ListRestrictedRuleRequest listRestrictedRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/app-restricted-rules", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listRestrictedRuleRequest);
            return new AsyncInvoker<ListRestrictedRuleResponse>(this, "GET", request, JsonUtils.DeSerialize<ListRestrictedRuleResponse>);
        }
        
        /// <summary>
        /// 设置管控规则
        ///
        /// 设置管控规则。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<SetRuleRestrictionResponse> SetRuleRestrictionAsync(SetRuleRestrictionRequest setRuleRestrictionRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/app-rules/actions/set-rule-restriction", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", setRuleRestrictionRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<SetRuleRestrictionResponse>(response);
        }

        public AsyncInvoker<SetRuleRestrictionResponse> SetRuleRestrictionAsyncInvoker(SetRuleRestrictionRequest setRuleRestrictionRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/app-rules/actions/set-rule-restriction", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", setRuleRestrictionRequest);
            return new AsyncInvoker<SetRuleRestrictionResponse>(this, "POST", request, JsonUtils.DeSerializeNull<SetRuleRestrictionResponse>);
        }
        
        /// <summary>
        /// 查询管控规则
        ///
        /// 查询对应管控规则。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowRuleRestrictionResponse> ShowRuleRestrictionAsync(ShowRuleRestrictionRequest showRuleRestrictionRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/app-rules/actions/get-rule-restriction", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showRuleRestrictionRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowRuleRestrictionResponse>(response);
        }

        public AsyncInvoker<ShowRuleRestrictionResponse> ShowRuleRestrictionAsyncInvoker(ShowRuleRestrictionRequest showRuleRestrictionRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/app-rules/actions/get-rule-restriction", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showRuleRestrictionRequest);
            return new AsyncInvoker<ShowRuleRestrictionResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowRuleRestrictionResponse>);
        }
        
        /// <summary>
        /// 修改应用规则
        ///
        /// 修改应用规则。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateAppRuleResponse> UpdateAppRuleAsync(UpdateAppRuleRequest updateAppRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateAppRuleRequest.RuleId, out var valueOfRuleId)) urlParam.Add("rule_id", valueOfRuleId);
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/app-rules/{rule_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateAppRuleRequest);
            var response = await DoHttpRequestAsync("PATCH", request);
            return JsonUtils.DeSerialize<UpdateAppRuleResponse>(response);
        }

        public AsyncInvoker<UpdateAppRuleResponse> UpdateAppRuleAsyncInvoker(UpdateAppRuleRequest updateAppRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateAppRuleRequest.RuleId, out var valueOfRuleId)) urlParam.Add("rule_id", valueOfRuleId);
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/app-rules/{rule_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateAppRuleRequest);
            return new AsyncInvoker<UpdateAppRuleResponse>(this, "PATCH", request, JsonUtils.DeSerialize<UpdateAppRuleResponse>);
        }
        
        /// <summary>
        /// 批量删除辅助认证策略
        ///
        /// 根据策略ID列表批量删除辅助认证策略。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchDeleteAssistAuthConfigsResponse> BatchDeleteAssistAuthConfigsAsync(BatchDeleteAssistAuthConfigsRequest batchDeleteAssistAuthConfigsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/assist-auth-config/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteAssistAuthConfigsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<BatchDeleteAssistAuthConfigsResponse>(response);
        }

        public AsyncInvoker<BatchDeleteAssistAuthConfigsResponse> BatchDeleteAssistAuthConfigsAsyncInvoker(BatchDeleteAssistAuthConfigsRequest batchDeleteAssistAuthConfigsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/assist-auth-config/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteAssistAuthConfigsRequest);
            return new AsyncInvoker<BatchDeleteAssistAuthConfigsResponse>(this, "POST", request, JsonUtils.DeSerializeNull<BatchDeleteAssistAuthConfigsResponse>);
        }
        
        /// <summary>
        /// 检测相关状态
        ///
        /// 检测相关状态。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CheckStatusResponse> CheckStatusAsync(CheckStatusRequest checkStatusRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/auth-config/status", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", checkStatusRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<CheckStatusResponse>(response);
        }

        public AsyncInvoker<CheckStatusResponse> CheckStatusAsyncInvoker(CheckStatusRequest checkStatusRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/auth-config/status", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", checkStatusRequest);
            return new AsyncInvoker<CheckStatusResponse>(this, "GET", request, JsonUtils.DeSerialize<CheckStatusResponse>);
        }
        
        /// <summary>
        /// 创建辅助认证策略配置
        ///
        /// 创建辅助认证策略配置。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateAssistAuthMethodConfigResponse> CreateAssistAuthMethodConfigAsync(CreateAssistAuthMethodConfigRequest createAssistAuthMethodConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/assist-auth-config/method-config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createAssistAuthMethodConfigRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreateAssistAuthMethodConfigResponse>(response);
        }

        public AsyncInvoker<CreateAssistAuthMethodConfigResponse> CreateAssistAuthMethodConfigAsyncInvoker(CreateAssistAuthMethodConfigRequest createAssistAuthMethodConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/assist-auth-config/method-config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createAssistAuthMethodConfigRequest);
            return new AsyncInvoker<CreateAssistAuthMethodConfigResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateAssistAuthMethodConfigResponse>);
        }
        
        /// <summary>
        /// 下载SAML 2.0元数据信息
        ///
        /// 下载SAML 2.0元数据信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DownloadMetadataResponse> DownloadMetadataAsync(DownloadMetadataRequest downloadMetadataRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/auth-config/saml2/metadata", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", downloadMetadataRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<DownloadMetadataResponse>(response);
        }

        public AsyncInvoker<DownloadMetadataResponse> DownloadMetadataAsyncInvoker(DownloadMetadataRequest downloadMetadataRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/auth-config/saml2/metadata", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", downloadMetadataRequest);
            return new AsyncInvoker<DownloadMetadataResponse>(this, "GET", request, JsonUtils.DeSerialize<DownloadMetadataResponse>);
        }
        
        /// <summary>
        /// 下载SAML 2.0 SP元数据信息
        ///
        /// 下载SAML 2.0 SP元数据信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DownloadSpMetadataResponse> DownloadSpMetadataAsync(DownloadSpMetadataRequest downloadSpMetadataRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/auth-config/saml2/sp/metadata", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", downloadSpMetadataRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<DownloadSpMetadataResponse>(response);
        }

        public AsyncInvoker<DownloadSpMetadataResponse> DownloadSpMetadataAsyncInvoker(DownloadSpMetadataRequest downloadSpMetadataRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/auth-config/saml2/sp/metadata", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", downloadSpMetadataRequest);
            return new AsyncInvoker<DownloadSpMetadataResponse>(this, "GET", request, JsonUtils.DeSerialize<DownloadSpMetadataResponse>);
        }
        
        /// <summary>
        /// 查询辅助认证策略列表
        ///
        /// 查询辅助认证策略列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListAssistAuthConfigsResponse> ListAssistAuthConfigsAsync(ListAssistAuthConfigsRequest listAssistAuthConfigsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/assist-auth-config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAssistAuthConfigsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListAssistAuthConfigsResponse>(response);
        }

        public AsyncInvoker<ListAssistAuthConfigsResponse> ListAssistAuthConfigsAsyncInvoker(ListAssistAuthConfigsRequest listAssistAuthConfigsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/assist-auth-config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAssistAuthConfigsRequest);
            return new AsyncInvoker<ListAssistAuthConfigsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListAssistAuthConfigsResponse>);
        }
        
        /// <summary>
        /// 查询辅助认证配置
        ///
        /// 查询辅助认证的配置信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowAssistAuthConfigResponse> ShowAssistAuthConfigAsync(ShowAssistAuthConfigRequest showAssistAuthConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/assist-auth-config/method-config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showAssistAuthConfigRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowAssistAuthConfigResponse>(response);
        }

        public AsyncInvoker<ShowAssistAuthConfigResponse> ShowAssistAuthConfigAsyncInvoker(ShowAssistAuthConfigRequest showAssistAuthConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/assist-auth-config/method-config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showAssistAuthConfigRequest);
            return new AsyncInvoker<ShowAssistAuthConfigResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowAssistAuthConfigResponse>);
        }
        
        /// <summary>
        /// 查询辅助认证应用对象列表
        ///
        /// 查询辅助认证应用对象列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowAssistAuthConfigApplyObjectsResponse> ShowAssistAuthConfigApplyObjectsAsync(ShowAssistAuthConfigApplyObjectsRequest showAssistAuthConfigApplyObjectsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/assist-auth-config/apply-objects", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showAssistAuthConfigApplyObjectsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowAssistAuthConfigApplyObjectsResponse>(response);
        }

        public AsyncInvoker<ShowAssistAuthConfigApplyObjectsResponse> ShowAssistAuthConfigApplyObjectsAsyncInvoker(ShowAssistAuthConfigApplyObjectsRequest showAssistAuthConfigApplyObjectsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/assist-auth-config/apply-objects", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showAssistAuthConfigApplyObjectsRequest);
            return new AsyncInvoker<ShowAssistAuthConfigApplyObjectsResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowAssistAuthConfigApplyObjectsResponse>);
        }
        
        /// <summary>
        /// 查询认证登录方式
        ///
        /// 查询认证登录方式配置信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowAuthConfigResponse> ShowAuthConfigAsync(ShowAuthConfigRequest showAuthConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/auth-config/method-config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showAuthConfigRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowAuthConfigResponse>(response);
        }

        public AsyncInvoker<ShowAuthConfigResponse> ShowAuthConfigAsyncInvoker(ShowAuthConfigRequest showAuthConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/auth-config/method-config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showAuthConfigRequest);
            return new AsyncInvoker<ShowAuthConfigResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowAuthConfigResponse>);
        }
        
        /// <summary>
        /// 更新辅助认证应用对象列表
        ///
        /// 更新辅助认证应用对象列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateAssistAuthConfigApplyObjectsResponse> UpdateAssistAuthConfigApplyObjectsAsync(UpdateAssistAuthConfigApplyObjectsRequest updateAssistAuthConfigApplyObjectsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/assist-auth-config/apply-objects", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateAssistAuthConfigApplyObjectsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<UpdateAssistAuthConfigApplyObjectsResponse>(response);
        }

        public AsyncInvoker<UpdateAssistAuthConfigApplyObjectsResponse> UpdateAssistAuthConfigApplyObjectsAsyncInvoker(UpdateAssistAuthConfigApplyObjectsRequest updateAssistAuthConfigApplyObjectsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/assist-auth-config/apply-objects", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateAssistAuthConfigApplyObjectsRequest);
            return new AsyncInvoker<UpdateAssistAuthConfigApplyObjectsResponse>(this, "POST", request, JsonUtils.DeSerializeNull<UpdateAssistAuthConfigApplyObjectsResponse>);
        }
        
        /// <summary>
        /// 更新辅助认证策略配置
        ///
        /// 更新辅助认证策略配置。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateAssistAuthMethodConfigResponse> UpdateAssistAuthMethodConfigAsync(UpdateAssistAuthMethodConfigRequest updateAssistAuthMethodConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/assist-auth-config/method-config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateAssistAuthMethodConfigRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerializeNull<UpdateAssistAuthMethodConfigResponse>(response);
        }

        public AsyncInvoker<UpdateAssistAuthMethodConfigResponse> UpdateAssistAuthMethodConfigAsyncInvoker(UpdateAssistAuthMethodConfigRequest updateAssistAuthMethodConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/assist-auth-config/method-config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateAssistAuthMethodConfigRequest);
            return new AsyncInvoker<UpdateAssistAuthMethodConfigResponse>(this, "PUT", request, JsonUtils.DeSerializeNull<UpdateAssistAuthMethodConfigResponse>);
        }
        
        /// <summary>
        /// 增量更新认证配置
        ///
        /// 增量更新指定认证配置。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateAuthConfigResponse> UpdateAuthConfigAsync(UpdateAuthConfigRequest updateAuthConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateAuthConfigRequest.AuthConfigId, out var valueOfAuthConfigId)) urlParam.Add("auth_config_id", valueOfAuthConfigId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/auth-configs/{auth_config_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateAuthConfigRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerialize<UpdateAuthConfigResponse>(response);
        }

        public AsyncInvoker<UpdateAuthConfigResponse> UpdateAuthConfigAsyncInvoker(UpdateAuthConfigRequest updateAuthConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateAuthConfigRequest.AuthConfigId, out var valueOfAuthConfigId)) urlParam.Add("auth_config_id", valueOfAuthConfigId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/auth-configs/{auth_config_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateAuthConfigRequest);
            return new AsyncInvoker<UpdateAuthConfigResponse>(this, "PUT", request, JsonUtils.DeSerialize<UpdateAuthConfigResponse>);
        }
        
        /// <summary>
        /// 更新认证策略配置
        ///
        /// 更新认证策略配置信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateAuthMethodConfigResponse> UpdateAuthMethodConfigAsync(UpdateAuthMethodConfigRequest updateAuthMethodConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/auth-config/method-config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateAuthMethodConfigRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerialize<UpdateAuthMethodConfigResponse>(response);
        }

        public AsyncInvoker<UpdateAuthMethodConfigResponse> UpdateAuthMethodConfigAsyncInvoker(UpdateAuthMethodConfigRequest updateAuthMethodConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/auth-config/method-config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateAuthMethodConfigRequest);
            return new AsyncInvoker<UpdateAuthMethodConfigResponse>(this, "PUT", request, JsonUtils.DeSerialize<UpdateAuthMethodConfigResponse>);
        }
        
        /// <summary>
        /// 校验配置是否合法（当前仅支持SAML2配置校验）
        ///
        /// 校验配置是否合法（当前仅支持SAML2配置校验）。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ValidateConfigResponse> ValidateConfigAsync(ValidateConfigRequest validateConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/auth-config/validate-config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", validateConfigRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<ValidateConfigResponse>(response);
        }

        public AsyncInvoker<ValidateConfigResponse> ValidateConfigAsyncInvoker(ValidateConfigRequest validateConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/auth-config/validate-config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", validateConfigRequest);
            return new AsyncInvoker<ValidateConfigResponse>(this, "POST", request, JsonUtils.DeSerializeNull<ValidateConfigResponse>);
        }
        
        /// <summary>
        /// 查询可用分区列表
        ///
        /// 该接口用于查询云桌面支持的可用分区列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListAvailabilityZonesResponse> ListAvailabilityZonesAsync(ListAvailabilityZonesRequest listAvailabilityZonesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/availability-zones", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAvailabilityZonesRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListAvailabilityZonesResponse>(response);
        }

        public AsyncInvoker<ListAvailabilityZonesResponse> ListAvailabilityZonesAsyncInvoker(ListAvailabilityZonesRequest listAvailabilityZonesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/availability-zones", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAvailabilityZonesRequest);
            return new AsyncInvoker<ListAvailabilityZonesResponse>(this, "GET", request, JsonUtils.DeSerialize<ListAvailabilityZonesResponse>);
        }
        
        /// <summary>
        /// 查询可用分区列表概要
        ///
        /// 该接口用于查询云桌面支持的可用分区列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListAzsResponse> ListAzsAsync(ListAzsRequest listAzsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/availability-zones/summary", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAzsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListAzsResponse>(response);
        }

        public AsyncInvoker<ListAzsResponse> ListAzsAsyncInvoker(ListAzsRequest listAzsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/availability-zones/summary", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAzsRequest);
            return new AsyncInvoker<ListAzsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListAzsResponse>);
        }
        
        /// <summary>
        /// 查询可用分区详情
        ///
        /// 该接口用于查询云桌面支持的可用分区列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowAzDetailsResponse> ShowAzDetailsAsync(ShowAzDetailsRequest showAzDetailsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/availability-zones/detail", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showAzDetailsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowAzDetailsResponse>(response);
        }

        public AsyncInvoker<ShowAzDetailsResponse> ShowAzDetailsAsyncInvoker(ShowAzDetailsRequest showAzDetailsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/availability-zones/detail", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showAzDetailsRequest);
            return new AsyncInvoker<ShowAzDetailsResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowAzDetailsResponse>);
        }
        
        /// <summary>
        /// 创建证书
        ///
        /// 创建证书。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateCertResponse> CreateCertAsync(CreateCertRequest createCertRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/certmanager/private-certificate-authorities", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createCertRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<CreateCertResponse>(response);
        }

        public AsyncInvoker<CreateCertResponse> CreateCertAsyncInvoker(CreateCertRequest createCertRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/certmanager/private-certificate-authorities", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createCertRequest);
            return new AsyncInvoker<CreateCertResponse>(this, "POST", request, JsonUtils.DeSerializeNull<CreateCertResponse>);
        }
        
        /// <summary>
        /// 删除ca证书
        ///
        /// 删除ca证书。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteCertResponse> DeleteCertAsync(DeleteCertRequest deleteCertRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteCertRequest.CertId, out var valueOfCertId)) urlParam.Add("cert_id", valueOfCertId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/certmanager/private-certificate-authorities/{cert_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteCertRequest);
            var response = await DoHttpRequestAsync("DELETE", request);
            return JsonUtils.DeSerializeNull<DeleteCertResponse>(response);
        }

        public AsyncInvoker<DeleteCertResponse> DeleteCertAsyncInvoker(DeleteCertRequest deleteCertRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteCertRequest.CertId, out var valueOfCertId)) urlParam.Add("cert_id", valueOfCertId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/certmanager/private-certificate-authorities/{cert_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteCertRequest);
            return new AsyncInvoker<DeleteCertResponse>(this, "DELETE", request, JsonUtils.DeSerializeNull<DeleteCertResponse>);
        }
        
        /// <summary>
        /// 导出ca证书crl文件
        ///
        /// 导出ca证书crl文件。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExportCertCrlFileResponse> ExportCertCrlFileAsync(ExportCertCrlFileRequest exportCertCrlFileRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(exportCertCrlFileRequest.CertId, out var valueOfCertId)) urlParam.Add("cert_id", valueOfCertId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/certmanager/private-certificate-authorities/{cert_id}/crl", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportCertCrlFileRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ExportCertCrlFileResponse>(response);
        }

        public AsyncInvoker<ExportCertCrlFileResponse> ExportCertCrlFileAsyncInvoker(ExportCertCrlFileRequest exportCertCrlFileRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(exportCertCrlFileRequest.CertId, out var valueOfCertId)) urlParam.Add("cert_id", valueOfCertId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/certmanager/private-certificate-authorities/{cert_id}/crl", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportCertCrlFileRequest);
            return new AsyncInvoker<ExportCertCrlFileResponse>(this, "POST", request, JsonUtils.DeSerialize<ExportCertCrlFileResponse>);
        }
        
        /// <summary>
        /// 导出ca证书签名请求
        ///
        /// 导出ca证书签名请求。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExportCertCsrFileResponse> ExportCertCsrFileAsync(ExportCertCsrFileRequest exportCertCsrFileRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/certmanager/private-certificate-authorities/csr", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportCertCsrFileRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ExportCertCsrFileResponse>(response);
        }

        public AsyncInvoker<ExportCertCsrFileResponse> ExportCertCsrFileAsyncInvoker(ExportCertCsrFileRequest exportCertCsrFileRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/certmanager/private-certificate-authorities/csr", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportCertCsrFileRequest);
            return new AsyncInvoker<ExportCertCsrFileResponse>(this, "POST", request, JsonUtils.DeSerialize<ExportCertCsrFileResponse>);
        }
        
        /// <summary>
        /// 导出ca证书pem文件
        ///
        /// 导出ca证书pem文件。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExportCertPemFileResponse> ExportCertPemFileAsync(ExportCertPemFileRequest exportCertPemFileRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(exportCertPemFileRequest.CertId, out var valueOfCertId)) urlParam.Add("cert_id", valueOfCertId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/certmanager/private-certificate-authorities/{cert_id}/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportCertPemFileRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ExportCertPemFileResponse>(response);
        }

        public AsyncInvoker<ExportCertPemFileResponse> ExportCertPemFileAsyncInvoker(ExportCertPemFileRequest exportCertPemFileRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(exportCertPemFileRequest.CertId, out var valueOfCertId)) urlParam.Add("cert_id", valueOfCertId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/certmanager/private-certificate-authorities/{cert_id}/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportCertPemFileRequest);
            return new AsyncInvoker<ExportCertPemFileResponse>(this, "POST", request, JsonUtils.DeSerialize<ExportCertPemFileResponse>);
        }
        
        /// <summary>
        /// 导入ca子证书
        ///
        /// 导入ca子证书。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ImportCertResponse> ImportCertAsync(ImportCertRequest importCertRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/certmanager/private-certificate-authorities/import", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", importCertRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<ImportCertResponse>(response);
        }

        public AsyncInvoker<ImportCertResponse> ImportCertAsyncInvoker(ImportCertRequest importCertRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/certmanager/private-certificate-authorities/import", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", importCertRequest);
            return new AsyncInvoker<ImportCertResponse>(this, "POST", request, JsonUtils.DeSerializeNull<ImportCertResponse>);
        }
        
        /// <summary>
        /// 查询CA证书列表
        ///
        /// 查询CA证书列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListCertsResponse> ListCertsAsync(ListCertsRequest listCertsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/certmanager/private-certificate-authorities", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listCertsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListCertsResponse>(response);
        }

        public AsyncInvoker<ListCertsResponse> ListCertsAsyncInvoker(ListCertsRequest listCertsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/certmanager/private-certificate-authorities", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listCertsRequest);
            return new AsyncInvoker<ListCertsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListCertsResponse>);
        }
        
        /// <summary>
        /// 启用或禁用ca证书
        ///
        /// 启用或禁用ca证书。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<SetCertStatusResponse> SetCertStatusAsync(SetCertStatusRequest setCertStatusRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(setCertStatusRequest.CertId, out var valueOfCertId)) urlParam.Add("cert_id", valueOfCertId);
            if (StringUtils.TryConvertToNonEmptyString(setCertStatusRequest.Status, out var valueOfStatus)) urlParam.Add("status", valueOfStatus);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/certmanager/private-certificate-authorities/{cert_id}/status/{status}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", setCertStatusRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<SetCertStatusResponse>(response);
        }

        public AsyncInvoker<SetCertStatusResponse> SetCertStatusAsyncInvoker(SetCertStatusRequest setCertStatusRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(setCertStatusRequest.CertId, out var valueOfCertId)) urlParam.Add("cert_id", valueOfCertId);
            if (StringUtils.TryConvertToNonEmptyString(setCertStatusRequest.Status, out var valueOfStatus)) urlParam.Add("status", valueOfStatus);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/certmanager/private-certificate-authorities/{cert_id}/status/{status}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", setCertStatusRequest);
            return new AsyncInvoker<SetCertStatusResponse>(this, "POST", request, JsonUtils.DeSerializeNull<SetCertStatusResponse>);
        }
        
        /// <summary>
        /// 查询ca证书详情
        ///
        /// 查询ca证书详情。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowCertDetailResponse> ShowCertDetailAsync(ShowCertDetailRequest showCertDetailRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showCertDetailRequest.CertId, out var valueOfCertId)) urlParam.Add("cert_id", valueOfCertId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/certmanager/private-certificate-authorities/{cert_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showCertDetailRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowCertDetailResponse>(response);
        }

        public AsyncInvoker<ShowCertDetailResponse> ShowCertDetailAsyncInvoker(ShowCertDetailRequest showCertDetailRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showCertDetailRequest.CertId, out var valueOfCertId)) urlParam.Add("cert_id", valueOfCertId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/certmanager/private-certificate-authorities/{cert_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showCertDetailRequest);
            return new AsyncInvoker<ShowCertDetailResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowCertDetailResponse>);
        }
        
        /// <summary>
        /// 批量检查加域
        ///
        /// 该接口用于批量检查桌面是否支持重新加入AD域。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchCheckDesktopRejoinDomainResponse> BatchCheckDesktopRejoinDomainAsync(BatchCheckDesktopRejoinDomainRequest batchCheckDesktopRejoinDomainRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/batch-rejoin-domain/check", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchCheckDesktopRejoinDomainRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<BatchCheckDesktopRejoinDomainResponse>(response);
        }

        public AsyncInvoker<BatchCheckDesktopRejoinDomainResponse> BatchCheckDesktopRejoinDomainAsyncInvoker(BatchCheckDesktopRejoinDomainRequest batchCheckDesktopRejoinDomainRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/batch-rejoin-domain/check", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchCheckDesktopRejoinDomainRequest);
            return new AsyncInvoker<BatchCheckDesktopRejoinDomainResponse>(this, "POST", request, JsonUtils.DeSerialize<BatchCheckDesktopRejoinDomainResponse>);
        }
        
        /// <summary>
        /// 检查桌面镜像是否存在
        ///
        /// 用于校验指定桌面列表的桌面镜像，当前是否存在，如果存在返回对应的imageId，不存在就不返回。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CheckDesktopImagesResponse> CheckDesktopImagesAsync(CheckDesktopImagesRequest checkDesktopImagesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/check-images", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", checkDesktopImagesRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CheckDesktopImagesResponse>(response);
        }

        public AsyncInvoker<CheckDesktopImagesResponse> CheckDesktopImagesAsyncInvoker(CheckDesktopImagesRequest checkDesktopImagesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/check-images", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", checkDesktopImagesRequest);
            return new AsyncInvoker<CheckDesktopImagesResponse>(this, "POST", request, JsonUtils.DeSerialize<CheckDesktopImagesResponse>);
        }
        
        /// <summary>
        /// sysprep版本信息检查
        ///
        /// 检查sysprep版本信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CheckSysprepInfoResponse> CheckSysprepInfoAsync(CheckSysprepInfoRequest checkSysprepInfoRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/sysprep", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", checkSysprepInfoRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CheckSysprepInfoResponse>(response);
        }

        public AsyncInvoker<CheckSysprepInfoResponse> CheckSysprepInfoAsyncInvoker(CheckSysprepInfoRequest checkSysprepInfoRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/sysprep", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", checkSysprepInfoRequest);
            return new AsyncInvoker<CheckSysprepInfoResponse>(this, "POST", request, JsonUtils.DeSerialize<CheckSysprepInfoResponse>);
        }
        
        /// <summary>
        /// 查询公共技能列表（只读）
        ///
        /// 企业租户查询公共技能列表（只读），支持按分类、状态过滤。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListCommonSkillsResponse> ListCommonSkillsAsync(ListCommonSkillsRequest listCommonSkillsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/common-skills", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listCommonSkillsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListCommonSkillsResponse>(response);
        }

        public AsyncInvoker<ListCommonSkillsResponse> ListCommonSkillsAsyncInvoker(ListCommonSkillsRequest listCommonSkillsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/common-skills", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listCommonSkillsRequest);
            return new AsyncInvoker<ListCommonSkillsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListCommonSkillsResponse>);
        }
        
        /// <summary>
        /// 查询公共技能详情（只读）
        ///
        /// 企业租户查询公共技能详情（只读）。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowCommonSkillResponse> ShowCommonSkillAsync(ShowCommonSkillRequest showCommonSkillRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showCommonSkillRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/common-skills/{skill_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showCommonSkillRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowCommonSkillResponse>(response);
        }

        public AsyncInvoker<ShowCommonSkillResponse> ShowCommonSkillAsyncInvoker(ShowCommonSkillRequest showCommonSkillRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showCommonSkillRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/common-skills/{skill_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showCommonSkillRequest);
            return new AsyncInvoker<ShowCommonSkillResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowCommonSkillResponse>);
        }
        
        /// <summary>
        /// 导出连接记录(待废弃)
        ///
        /// 该接口用于导出连接记录，待废弃。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        [Obsolete("This method is deprecated and will be removed in the future versions")]
        public async Task<ExportUserLoginInfoNewResponse> ExportUserLoginInfoNewAsync(ExportUserLoginInfoNewRequest exportUserLoginInfoNewRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/connections/desktops/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportUserLoginInfoNewRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerializeNull<ExportUserLoginInfoNewResponse>(response);
        }

        [Obsolete("This method is deprecated and will be removed in the future versions")]
        public AsyncInvoker<ExportUserLoginInfoNewResponse> ExportUserLoginInfoNewAsyncInvoker(ExportUserLoginInfoNewRequest exportUserLoginInfoNewRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/connections/desktops/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportUserLoginInfoNewRequest);
            return new AsyncInvoker<ExportUserLoginInfoNewResponse>(this, "GET", request, JsonUtils.DeSerializeNull<ExportUserLoginInfoNewResponse>);
        }
        
        /// <summary>
        /// 查询登录人数
        ///
        /// 该接口用于查询登录人数，注意查询参数不可全空。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListHistoryOnlineInfoNewResponse> ListHistoryOnlineInfoNewAsync(ListHistoryOnlineInfoNewRequest listHistoryOnlineInfoNewRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/connections/online-users", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listHistoryOnlineInfoNewRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListHistoryOnlineInfoNewResponse>(response);
        }

        public AsyncInvoker<ListHistoryOnlineInfoNewResponse> ListHistoryOnlineInfoNewAsyncInvoker(ListHistoryOnlineInfoNewRequest listHistoryOnlineInfoNewRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/connections/online-users", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listHistoryOnlineInfoNewRequest);
            return new AsyncInvoker<ListHistoryOnlineInfoNewResponse>(this, "GET", request, JsonUtils.DeSerialize<ListHistoryOnlineInfoNewResponse>);
        }
        
        /// <summary>
        /// 查询桌面登录状态
        ///
        /// 该接口用于查询桌面登录状态。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListInstancesStatusResponse> ListInstancesStatusAsync(ListInstancesStatusRequest listInstancesStatusRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/connections/status", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listInstancesStatusRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListInstancesStatusResponse>(response);
        }

        public AsyncInvoker<ListInstancesStatusResponse> ListInstancesStatusAsyncInvoker(ListInstancesStatusRequest listInstancesStatusRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/connections/status", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listInstancesStatusRequest);
            return new AsyncInvoker<ListInstancesStatusResponse>(this, "GET", request, JsonUtils.DeSerialize<ListInstancesStatusResponse>);
        }
        
        /// <summary>
        /// 查询登录信息
        ///
        /// 该接口用于查询登录信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListLoginRecordsNewResponse> ListLoginRecordsNewAsync(ListLoginRecordsNewRequest listLoginRecordsNewRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/connections/desktops", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listLoginRecordsNewRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListLoginRecordsNewResponse>(response);
        }

        public AsyncInvoker<ListLoginRecordsNewResponse> ListLoginRecordsNewAsyncInvoker(ListLoginRecordsNewRequest listLoginRecordsNewRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/connections/desktops", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listLoginRecordsNewRequest);
            return new AsyncInvoker<ListLoginRecordsNewResponse>(this, "GET", request, JsonUtils.DeSerialize<ListLoginRecordsNewResponse>);
        }
        
        /// <summary>
        /// 导出连接记录
        ///
        /// 该接口用于导出连接记录;
        /// 最多导出30天内的数据;
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExportUserConnectionNewResponse> ExportUserConnectionNewAsync(ExportUserConnectionNewRequest exportUserConnectionNewRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/{project_id}/desktops/connections/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportUserConnectionNewRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ExportUserConnectionNewResponse>(response);
        }

        public AsyncInvoker<ExportUserConnectionNewResponse> ExportUserConnectionNewAsyncInvoker(ExportUserConnectionNewRequest exportUserConnectionNewRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/{project_id}/desktops/connections/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportUserConnectionNewRequest);
            return new AsyncInvoker<ExportUserConnectionNewResponse>(this, "GET", request, JsonUtils.DeSerialize<ExportUserConnectionNewResponse>);
        }
        
        /// <summary>
        /// 分配用户
        ///
        /// 将桌面分配给用户。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<AttachInstancesResponse> AttachInstancesAsync(AttachInstancesRequest attachInstancesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/attach", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", attachInstancesRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<AttachInstancesResponse>(response);
        }

        public AsyncInvoker<AttachInstancesResponse> AttachInstancesAsyncInvoker(AttachInstancesRequest attachInstancesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/attach", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", attachInstancesRequest);
            return new AsyncInvoker<AttachInstancesResponse>(this, "POST", request, JsonUtils.DeSerialize<AttachInstancesResponse>);
        }
        
        /// <summary>
        /// 预批量分配用户
        ///
        /// 预批量将桌面分配给用户。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchAssociateInstancesResponse> BatchAssociateInstancesAsync(BatchAssociateInstancesRequest batchAssociateInstancesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/pre-batch-attach", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchAssociateInstancesRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<BatchAssociateInstancesResponse>(response);
        }

        public AsyncInvoker<BatchAssociateInstancesResponse> BatchAssociateInstancesAsyncInvoker(BatchAssociateInstancesRequest batchAssociateInstancesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/pre-batch-attach", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchAssociateInstancesRequest);
            return new AsyncInvoker<BatchAssociateInstancesResponse>(this, "POST", request, JsonUtils.DeSerialize<BatchAssociateInstancesResponse>);
        }
        
        /// <summary>
        /// 批量分配用户
        ///
        /// 批量分配桌面给用户。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchAttachInstancesResponse> BatchAttachInstancesAsync(BatchAttachInstancesRequest batchAttachInstancesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/batch-attach", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchAttachInstancesRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<BatchAttachInstancesResponse>(response);
        }

        public AsyncInvoker<BatchAttachInstancesResponse> BatchAttachInstancesAsyncInvoker(BatchAttachInstancesRequest batchAttachInstancesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/batch-attach", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchAttachInstancesRequest);
            return new AsyncInvoker<BatchAttachInstancesResponse>(this, "POST", request, JsonUtils.DeSerialize<BatchAttachInstancesResponse>);
        }
        
        /// <summary>
        /// 批量切换桌面网络
        ///
        /// 批量切换桌面vpc、子网、ip、安全组。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchChangeDesktopNetworkResponse> BatchChangeDesktopNetworkAsync(BatchChangeDesktopNetworkRequest batchChangeDesktopNetworkRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/networks/batch-change", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchChangeDesktopNetworkRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<BatchChangeDesktopNetworkResponse>(response);
        }

        public AsyncInvoker<BatchChangeDesktopNetworkResponse> BatchChangeDesktopNetworkAsyncInvoker(BatchChangeDesktopNetworkRequest batchChangeDesktopNetworkRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/networks/batch-change", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchChangeDesktopNetworkRequest);
            return new AsyncInvoker<BatchChangeDesktopNetworkResponse>(this, "POST", request, JsonUtils.DeSerialize<BatchChangeDesktopNetworkResponse>);
        }
        
        /// <summary>
        /// 批量删除桌面
        ///
        /// 批量删除桌面，删除后无法恢复。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchDeleteDesktopsResponse> BatchDeleteDesktopsAsync(BatchDeleteDesktopsRequest batchDeleteDesktopsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteDesktopsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<BatchDeleteDesktopsResponse>(response);
        }

        public AsyncInvoker<BatchDeleteDesktopsResponse> BatchDeleteDesktopsAsyncInvoker(BatchDeleteDesktopsRequest batchDeleteDesktopsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteDesktopsRequest);
            return new AsyncInvoker<BatchDeleteDesktopsResponse>(this, "POST", request, JsonUtils.DeSerialize<BatchDeleteDesktopsResponse>);
        }
        
        /// <summary>
        /// 批量解绑用户
        ///
        /// 批量将桌面和用户解绑。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchDetachInstancesResponse> BatchDetachInstancesAsync(BatchDetachInstancesRequest batchDetachInstancesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/batch-detach", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDetachInstancesRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<BatchDetachInstancesResponse>(response);
        }

        public AsyncInvoker<BatchDetachInstancesResponse> BatchDetachInstancesAsyncInvoker(BatchDetachInstancesRequest batchDetachInstancesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/batch-detach", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDetachInstancesRequest);
            return new AsyncInvoker<BatchDetachInstancesResponse>(this, "POST", request, JsonUtils.DeSerialize<BatchDetachInstancesResponse>);
        }
        
        /// <summary>
        /// 安装监控插件
        ///
        /// 批量为桌面安装监控插件。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchInstallAgentResponse> BatchInstallAgentAsync(BatchInstallAgentRequest batchInstallAgentRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/agents", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchInstallAgentRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<BatchInstallAgentResponse>(response);
        }

        public AsyncInvoker<BatchInstallAgentResponse> BatchInstallAgentAsyncInvoker(BatchInstallAgentRequest batchInstallAgentRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/agents", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchInstallAgentRequest);
            return new AsyncInvoker<BatchInstallAgentResponse>(this, "POST", request, JsonUtils.DeSerialize<BatchInstallAgentResponse>);
        }
        
        /// <summary>
        /// 批量注销桌面
        ///
        /// 批量注销桌面。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchLogoffDesktopsResponse> BatchLogoffDesktopsAsync(BatchLogoffDesktopsRequest batchLogoffDesktopsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/logoff", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchLogoffDesktopsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<BatchLogoffDesktopsResponse>(response);
        }

        public AsyncInvoker<BatchLogoffDesktopsResponse> BatchLogoffDesktopsAsyncInvoker(BatchLogoffDesktopsRequest batchLogoffDesktopsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/logoff", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchLogoffDesktopsRequest);
            return new AsyncInvoker<BatchLogoffDesktopsResponse>(this, "POST", request, JsonUtils.DeSerializeNull<BatchLogoffDesktopsResponse>);
        }
        
        /// <summary>
        /// 调整桌面归属
        ///
        /// 调整桌面归属。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchMoveDesktopsResponse> BatchMoveDesktopsAsync(BatchMoveDesktopsRequest batchMoveDesktopsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/batch-move", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchMoveDesktopsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<BatchMoveDesktopsResponse>(response);
        }

        public AsyncInvoker<BatchMoveDesktopsResponse> BatchMoveDesktopsAsyncInvoker(BatchMoveDesktopsRequest batchMoveDesktopsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/batch-move", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchMoveDesktopsRequest);
            return new AsyncInvoker<BatchMoveDesktopsResponse>(this, "POST", request, JsonUtils.DeSerialize<BatchMoveDesktopsResponse>);
        }
        
        /// <summary>
        /// 重建桌面
        ///
        /// 批量重建桌面系统盘。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchRebuildDesktopsSystemDiskResponse> BatchRebuildDesktopsSystemDiskAsync(BatchRebuildDesktopsSystemDiskRequest batchRebuildDesktopsSystemDiskRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/rebuild", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchRebuildDesktopsSystemDiskRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<BatchRebuildDesktopsSystemDiskResponse>(response);
        }

        public AsyncInvoker<BatchRebuildDesktopsSystemDiskResponse> BatchRebuildDesktopsSystemDiskAsyncInvoker(BatchRebuildDesktopsSystemDiskRequest batchRebuildDesktopsSystemDiskRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/rebuild", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchRebuildDesktopsSystemDiskRequest);
            return new AsyncInvoker<BatchRebuildDesktopsSystemDiskResponse>(this, "POST", request, JsonUtils.DeSerialize<BatchRebuildDesktopsSystemDiskResponse>);
        }
        
        /// <summary>
        /// 操作桌面
        ///
        /// 批量操作桌面，用于批量开机、关机、休眠和重启。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchRunDesktopsResponse> BatchRunDesktopsAsync(BatchRunDesktopsRequest batchRunDesktopsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/action", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchRunDesktopsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<BatchRunDesktopsResponse>(response);
        }

        public AsyncInvoker<BatchRunDesktopsResponse> BatchRunDesktopsAsyncInvoker(BatchRunDesktopsRequest batchRunDesktopsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/action", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchRunDesktopsRequest);
            return new AsyncInvoker<BatchRunDesktopsResponse>(this, "POST", request, JsonUtils.DeSerialize<BatchRunDesktopsResponse>);
        }
        
        /// <summary>
        /// 批量终止桌面进程
        ///
        /// 批量终止指定桌面上的进程。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchStopDesktopProcessesResponse> BatchStopDesktopProcessesAsync(BatchStopDesktopProcessesRequest batchStopDesktopProcessesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(batchStopDesktopProcessesRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/processes/batch-stop", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchStopDesktopProcessesRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<BatchStopDesktopProcessesResponse>(response);
        }

        public AsyncInvoker<BatchStopDesktopProcessesResponse> BatchStopDesktopProcessesAsyncInvoker(BatchStopDesktopProcessesRequest batchStopDesktopProcessesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(batchStopDesktopProcessesRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/processes/batch-stop", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchStopDesktopProcessesRequest);
            return new AsyncInvoker<BatchStopDesktopProcessesResponse>(this, "POST", request, JsonUtils.DeSerialize<BatchStopDesktopProcessesResponse>);
        }
        
        /// <summary>
        /// 批量重新加入AD域
        ///
        /// 该接口用于Windows桌面批量重新加入AD域，一般用于解决桌面脱域的情况使用。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchUpdateDesktopDomainResponse> BatchUpdateDesktopDomainAsync(BatchUpdateDesktopDomainRequest batchUpdateDesktopDomainRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/batch-rejoin-domain", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchUpdateDesktopDomainRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<BatchUpdateDesktopDomainResponse>(response);
        }

        public AsyncInvoker<BatchUpdateDesktopDomainResponse> BatchUpdateDesktopDomainAsyncInvoker(BatchUpdateDesktopDomainRequest batchUpdateDesktopDomainRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/batch-rejoin-domain", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchUpdateDesktopDomainRequest);
            return new AsyncInvoker<BatchUpdateDesktopDomainResponse>(this, "POST", request, JsonUtils.DeSerialize<BatchUpdateDesktopDomainResponse>);
        }
        
        /// <summary>
        /// 取消远程协助
        ///
        /// 取消远程协助。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CancelRemoteAssistanceResponse> CancelRemoteAssistanceAsync(CancelRemoteAssistanceRequest cancelRemoteAssistanceRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(cancelRemoteAssistanceRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/remote-assistance", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", cancelRemoteAssistanceRequest);
            var response = await DoHttpRequestAsync("DELETE", request);
            return JsonUtils.DeSerializeNull<CancelRemoteAssistanceResponse>(response);
        }

        public AsyncInvoker<CancelRemoteAssistanceResponse> CancelRemoteAssistanceAsyncInvoker(CancelRemoteAssistanceRequest cancelRemoteAssistanceRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(cancelRemoteAssistanceRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/remote-assistance", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", cancelRemoteAssistanceRequest);
            return new AsyncInvoker<CancelRemoteAssistanceResponse>(this, "DELETE", request, JsonUtils.DeSerializeNull<CancelRemoteAssistanceResponse>);
        }
        
        /// <summary>
        /// 切换桌面网络
        ///
        /// 切换桌面vpc、子网、ip、安全组。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ChangeDesktopNetworkResponse> ChangeDesktopNetworkAsync(ChangeDesktopNetworkRequest changeDesktopNetworkRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(changeDesktopNetworkRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/networks", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", changeDesktopNetworkRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerialize<ChangeDesktopNetworkResponse>(response);
        }

        public AsyncInvoker<ChangeDesktopNetworkResponse> ChangeDesktopNetworkAsyncInvoker(ChangeDesktopNetworkRequest changeDesktopNetworkRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(changeDesktopNetworkRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/networks", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", changeDesktopNetworkRequest);
            return new AsyncInvoker<ChangeDesktopNetworkResponse>(this, "PUT", request, JsonUtils.DeSerialize<ChangeDesktopNetworkResponse>);
        }
        
        /// <summary>
        /// 桌面转镜像
        ///
        /// 桌面转镜像。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ChangeDesktopToImageResponse> ChangeDesktopToImageAsync(ChangeDesktopToImageRequest changeDesktopToImageRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/desktop-to-image", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", changeDesktopToImageRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ChangeDesktopToImageResponse>(response);
        }

        public AsyncInvoker<ChangeDesktopToImageResponse> ChangeDesktopToImageAsyncInvoker(ChangeDesktopToImageRequest changeDesktopToImageRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/desktop-to-image", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", changeDesktopToImageRequest);
            return new AsyncInvoker<ChangeDesktopToImageResponse>(this, "POST", request, JsonUtils.DeSerialize<ChangeDesktopToImageResponse>);
        }
        
        /// <summary>
        /// 批量修改用户权限组
        ///
        /// 批量修改用户权限组。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ChangeUserPrivilegeGroupResponse> ChangeUserPrivilegeGroupAsync(ChangeUserPrivilegeGroupRequest changeUserPrivilegeGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/change-user-privilege-group", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", changeUserPrivilegeGroupRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ChangeUserPrivilegeGroupResponse>(response);
        }

        public AsyncInvoker<ChangeUserPrivilegeGroupResponse> ChangeUserPrivilegeGroupAsyncInvoker(ChangeUserPrivilegeGroupRequest changeUserPrivilegeGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/change-user-privilege-group", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", changeUserPrivilegeGroupRequest);
            return new AsyncInvoker<ChangeUserPrivilegeGroupResponse>(this, "POST", request, JsonUtils.DeSerialize<ChangeUserPrivilegeGroupResponse>);
        }
        
        /// <summary>
        /// 创建桌面
        ///
        /// 创建桌面，并将此桌面分配给用户，当桌面创建成功后用户可以登录使用。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateDesktopResponse> CreateDesktopAsync(CreateDesktopRequest createDesktopRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createDesktopRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreateDesktopResponse>(response);
        }

        public AsyncInvoker<CreateDesktopResponse> CreateDesktopAsyncInvoker(CreateDesktopRequest createDesktopRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createDesktopRequest);
            return new AsyncInvoker<CreateDesktopResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateDesktopResponse>);
        }
        
        /// <summary>
        /// 创建远程协助
        ///
        /// 创建远程协助。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateRemoteAssistanceResponse> CreateRemoteAssistanceAsync(CreateRemoteAssistanceRequest createRemoteAssistanceRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(createRemoteAssistanceRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/remote-assistance", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createRemoteAssistanceRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreateRemoteAssistanceResponse>(response);
        }

        public AsyncInvoker<CreateRemoteAssistanceResponse> CreateRemoteAssistanceAsyncInvoker(CreateRemoteAssistanceRequest createRemoteAssistanceRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(createRemoteAssistanceRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/remote-assistance", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createRemoteAssistanceRequest);
            return new AsyncInvoker<CreateRemoteAssistanceResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateRemoteAssistanceResponse>);
        }
        
        /// <summary>
        /// 删除单个桌面
        ///
        /// 删除单个桌面，删除后无法恢复。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteDesktopResponse> DeleteDesktopAsync(DeleteDesktopRequest deleteDesktopRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteDesktopRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteDesktopRequest);
            var response = await DoHttpRequestAsync("DELETE", request);
            return JsonUtils.DeSerializeNull<DeleteDesktopResponse>(response);
        }

        public AsyncInvoker<DeleteDesktopResponse> DeleteDesktopAsyncInvoker(DeleteDesktopRequest deleteDesktopRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteDesktopRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteDesktopRequest);
            return new AsyncInvoker<DeleteDesktopResponse>(this, "DELETE", request, JsonUtils.DeSerializeNull<DeleteDesktopResponse>);
        }
        
        /// <summary>
        /// 解绑用户
        ///
        /// 将桌面和用户解绑。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DetachInstancesResponse> DetachInstancesAsync(DetachInstancesRequest detachInstancesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/detach", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", detachInstancesRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<DetachInstancesResponse>(response);
        }

        public AsyncInvoker<DetachInstancesResponse> DetachInstancesAsyncInvoker(DetachInstancesRequest detachInstancesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/detach", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", detachInstancesRequest);
            return new AsyncInvoker<DetachInstancesResponse>(this, "POST", request, JsonUtils.DeSerialize<DetachInstancesResponse>);
        }
        
        /// <summary>
        /// 导出该版本的桌面列表
        ///
        /// 根据agent版本号、操作系统类型、桌面名称、用户名等条件导出桌面版本列表的Excel文件。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExportDesktopVersionListResponse> ExportDesktopVersionListAsync(ExportDesktopVersionListRequest exportDesktopVersionListRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/list-by-version/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportDesktopVersionListRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ExportDesktopVersionListResponse>(response);
        }

        public AsyncInvoker<ExportDesktopVersionListResponse> ExportDesktopVersionListAsyncInvoker(ExportDesktopVersionListRequest exportDesktopVersionListRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/list-by-version/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportDesktopVersionListRequest);
            return new AsyncInvoker<ExportDesktopVersionListResponse>(this, "GET", request, JsonUtils.DeSerialize<ExportDesktopVersionListResponse>);
        }
        
        /// <summary>
        /// 查询桌面安装监控插件详情
        ///
        /// 展示桌面安装监控插件详情。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListAgentsInstallConditionResponse> ListAgentsInstallConditionAsync(ListAgentsInstallConditionRequest listAgentsInstallConditionRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/agents", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAgentsInstallConditionRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListAgentsInstallConditionResponse>(response);
        }

        public AsyncInvoker<ListAgentsInstallConditionResponse> ListAgentsInstallConditionAsyncInvoker(ListAgentsInstallConditionRequest listAgentsInstallConditionRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/agents", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAgentsInstallConditionRequest);
            return new AsyncInvoker<ListAgentsInstallConditionResponse>(this, "GET", request, JsonUtils.DeSerialize<ListAgentsInstallConditionResponse>);
        }
        
        /// <summary>
        /// 查询桌面开关机信息
        ///
        /// 获取桌面开关机信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListDesktopActionsResponse> ListDesktopActionsAsync(ListDesktopActionsRequest listDesktopActionsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listDesktopActionsRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/actions", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopActionsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListDesktopActionsResponse>(response);
        }

        public AsyncInvoker<ListDesktopActionsResponse> ListDesktopActionsAsyncInvoker(ListDesktopActionsRequest listDesktopActionsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listDesktopActionsRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/actions", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopActionsRequest);
            return new AsyncInvoker<ListDesktopActionsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListDesktopActionsResponse>);
        }
        
        /// <summary>
        /// 查询桌面解绑信息
        ///
        /// 查询桌面解绑信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListDesktopDetachInfoResponse> ListDesktopDetachInfoAsync(ListDesktopDetachInfoRequest listDesktopDetachInfoRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listDesktopDetachInfoRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/detach-info", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopDetachInfoRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListDesktopDetachInfoResponse>(response);
        }

        public AsyncInvoker<ListDesktopDetachInfoResponse> ListDesktopDetachInfoAsyncInvoker(ListDesktopDetachInfoRequest listDesktopDetachInfoRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listDesktopDetachInfoRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/detach-info", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopDetachInfoRequest);
            return new AsyncInvoker<ListDesktopDetachInfoResponse>(this, "GET", request, JsonUtils.DeSerialize<ListDesktopDetachInfoResponse>);
        }
        
        /// <summary>
        /// 获取桌面实时进程列表
        ///
        /// 获取指定桌面的实时进程详细信息列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListDesktopProcessesResponse> ListDesktopProcessesAsync(ListDesktopProcessesRequest listDesktopProcessesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listDesktopProcessesRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/processes", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopProcessesRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListDesktopProcessesResponse>(response);
        }

        public AsyncInvoker<ListDesktopProcessesResponse> ListDesktopProcessesAsyncInvoker(ListDesktopProcessesRequest listDesktopProcessesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listDesktopProcessesRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/processes", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopProcessesRequest);
            return new AsyncInvoker<ListDesktopProcessesResponse>(this, "GET", request, JsonUtils.DeSerialize<ListDesktopProcessesResponse>);
        }
        
        /// <summary>
        /// 查询桌面版本统计信息
        ///
        /// 查询每个桌面版本下的桌面数量统计信息，支持按版本号过滤。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListDesktopStatisticsByVersionResponse> ListDesktopStatisticsByVersionAsync(ListDesktopStatisticsByVersionRequest listDesktopStatisticsByVersionRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/statistics/by-version", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopStatisticsByVersionRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListDesktopStatisticsByVersionResponse>(response);
        }

        public AsyncInvoker<ListDesktopStatisticsByVersionResponse> ListDesktopStatisticsByVersionAsyncInvoker(ListDesktopStatisticsByVersionRequest listDesktopStatisticsByVersionRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/statistics/by-version", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopStatisticsByVersionRequest);
            return new AsyncInvoker<ListDesktopStatisticsByVersionResponse>(this, "GET", request, JsonUtils.DeSerialize<ListDesktopStatisticsByVersionResponse>);
        }
        
        /// <summary>
        /// 查询该版本的桌面列表
        ///
        /// 根据agent版本号、操作系统类型、桌面名称、用户名等条件查询桌面版本信息列表，支持分页查询。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListDesktopVersionResponse> ListDesktopVersionAsync(ListDesktopVersionRequest listDesktopVersionRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/list-by-version", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopVersionRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListDesktopVersionResponse>(response);
        }

        public AsyncInvoker<ListDesktopVersionResponse> ListDesktopVersionAsyncInvoker(ListDesktopVersionRequest listDesktopVersionRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/list-by-version", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopVersionRequest);
            return new AsyncInvoker<ListDesktopVersionResponse>(this, "GET", request, JsonUtils.DeSerialize<ListDesktopVersionResponse>);
        }
        
        /// <summary>
        /// 查询桌面列表
        ///
        /// 该接口用于查询桌面虚拟机列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListDesktopsResponse> ListDesktopsAsync(ListDesktopsRequest listDesktopsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListDesktopsResponse>(response);
        }

        public AsyncInvoker<ListDesktopsResponse> ListDesktopsAsyncInvoker(ListDesktopsRequest listDesktopsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopsRequest);
            return new AsyncInvoker<ListDesktopsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListDesktopsResponse>);
        }
        
        /// <summary>
        /// 查询桌面连接状态列表
        ///
        /// 查询桌面连接状态列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListDesktopsConnectStatusResponse> ListDesktopsConnectStatusAsync(ListDesktopsConnectStatusRequest listDesktopsConnectStatusRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/connect-desktops", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopsConnectStatusRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListDesktopsConnectStatusResponse>(response);
        }

        public AsyncInvoker<ListDesktopsConnectStatusResponse> ListDesktopsConnectStatusAsyncInvoker(ListDesktopsConnectStatusRequest listDesktopsConnectStatusRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/connect-desktops", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopsConnectStatusRequest);
            return new AsyncInvoker<ListDesktopsConnectStatusResponse>(this, "GET", request, JsonUtils.DeSerialize<ListDesktopsConnectStatusResponse>);
        }
        
        /// <summary>
        /// 查询桌面详情列表
        ///
        /// 查询桌面详情信息列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListDesktopsDetailResponse> ListDesktopsDetailAsync(ListDesktopsDetailRequest listDesktopsDetailRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/detail", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopsDetailRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListDesktopsDetailResponse>(response);
        }

        public AsyncInvoker<ListDesktopsDetailResponse> ListDesktopsDetailAsyncInvoker(ListDesktopsDetailRequest listDesktopsDetailRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/detail", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopsDetailRequest);
            return new AsyncInvoker<ListDesktopsDetailResponse>(this, "GET", request, JsonUtils.DeSerialize<ListDesktopsDetailResponse>);
        }
        
        /// <summary>
        /// 重新加入AD域
        ///
        /// 该接口用于Windows桌面重新加入AD域，一般用于解决桌面脱域的情况使用。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<RegisterDomainResponse> RegisterDomainAsync(RegisterDomainRequest registerDomainRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(registerDomainRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/rejoin-domain", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", registerDomainRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<RegisterDomainResponse>(response);
        }

        public AsyncInvoker<RegisterDomainResponse> RegisterDomainAsyncInvoker(RegisterDomainRequest registerDomainRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(registerDomainRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/rejoin-domain", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", registerDomainRequest);
            return new AsyncInvoker<RegisterDomainResponse>(this, "POST", request, JsonUtils.DeSerialize<RegisterDomainResponse>);
        }
        
        /// <summary>
        /// 变更规格
        ///
        /// 变更云桌面规格，只支持变更CPU和内存，不支持变更磁盘，不支持同规格互相变更。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ResizeDesktopResponse> ResizeDesktopAsync(ResizeDesktopRequest resizeDesktopRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/resize", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", resizeDesktopRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ResizeDesktopResponse>(response);
        }

        public AsyncInvoker<ResizeDesktopResponse> ResizeDesktopAsyncInvoker(ResizeDesktopRequest resizeDesktopRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/resize", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", resizeDesktopRequest);
            return new AsyncInvoker<ResizeDesktopResponse>(this, "POST", request, JsonUtils.DeSerialize<ResizeDesktopResponse>);
        }
        
        /// <summary>
        /// 发送消息通知
        ///
        /// 用于管理员向桌面发送消息通知。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<SendNotificationsResponse> SendNotificationsAsync(SendNotificationsRequest sendNotificationsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/notifications", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", sendNotificationsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<SendNotificationsResponse>(response);
        }

        public AsyncInvoker<SendNotificationsResponse> SendNotificationsAsyncInvoker(SendNotificationsRequest sendNotificationsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/notifications", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", sendNotificationsRequest);
            return new AsyncInvoker<SendNotificationsResponse>(this, "POST", request, JsonUtils.DeSerialize<SendNotificationsResponse>);
        }
        
        /// <summary>
        /// 批量设置桌面维护模式
        ///
        /// 批量设置桌面管理员维护模式。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<SetMaintenanceModeResponse> SetMaintenanceModeAsync(SetMaintenanceModeRequest setMaintenanceModeRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/maintenance-mode", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", setMaintenanceModeRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerializeNull<SetMaintenanceModeResponse>(response);
        }

        public AsyncInvoker<SetMaintenanceModeResponse> SetMaintenanceModeAsyncInvoker(SetMaintenanceModeRequest setMaintenanceModeRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/maintenance-mode", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", setMaintenanceModeRequest);
            return new AsyncInvoker<SetMaintenanceModeResponse>(this, "PUT", request, JsonUtils.DeSerializeNull<SetMaintenanceModeResponse>);
        }
        
        /// <summary>
        /// 查询单个桌面详情
        ///
        /// 指定桌面Id查询详细信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowDesktopDetailResponse> ShowDesktopDetailAsync(ShowDesktopDetailRequest showDesktopDetailRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showDesktopDetailRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showDesktopDetailRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowDesktopDetailResponse>(response);
        }

        public AsyncInvoker<ShowDesktopDetailResponse> ShowDesktopDetailAsyncInvoker(ShowDesktopDetailRequest showDesktopDetailRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showDesktopDetailRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showDesktopDetailRequest);
            return new AsyncInvoker<ShowDesktopDetailResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowDesktopDetailResponse>);
        }
        
        /// <summary>
        /// 查询桌面监控信息
        ///
        /// 该接口可获取某一计算机在一段时间段(范围：1小时到30天)的数据信息（例如CPU占用率、内存占用率、用户的在线时间段等），最长数据保存时间不能超过180天。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowDesktopMonitorDataResponse> ShowDesktopMonitorDataAsync(ShowDesktopMonitorDataRequest showDesktopMonitorDataRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showDesktopMonitorDataRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-monitor/{desktop_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showDesktopMonitorDataRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowDesktopMonitorDataResponse>(response);
        }

        public AsyncInvoker<ShowDesktopMonitorDataResponse> ShowDesktopMonitorDataAsyncInvoker(ShowDesktopMonitorDataRequest showDesktopMonitorDataRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showDesktopMonitorDataRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-monitor/{desktop_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showDesktopMonitorDataRequest);
            return new AsyncInvoker<ShowDesktopMonitorDataResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowDesktopMonitorDataResponse>);
        }
        
        /// <summary>
        /// 查询桌面网络
        ///
        /// 查询桌面vpc、子网、privateIp、EIP、安全组。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowDesktopNetworkResponse> ShowDesktopNetworkAsync(ShowDesktopNetworkRequest showDesktopNetworkRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showDesktopNetworkRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/networks", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showDesktopNetworkRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowDesktopNetworkResponse>(response);
        }

        public AsyncInvoker<ShowDesktopNetworkResponse> ShowDesktopNetworkAsyncInvoker(ShowDesktopNetworkRequest showDesktopNetworkRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showDesktopNetworkRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/networks", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showDesktopNetworkRequest);
            return new AsyncInvoker<ShowDesktopNetworkResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowDesktopNetworkResponse>);
        }
        
        /// <summary>
        /// 批量查询桌面网络
        ///
        /// 查询桌面vpc、子网、privateIp、EIP、安全组。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowDesktopNetworksResponse> ShowDesktopNetworksAsync(ShowDesktopNetworksRequest showDesktopNetworksRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/networks", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showDesktopNetworksRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowDesktopNetworksResponse>(response);
        }

        public AsyncInvoker<ShowDesktopNetworksResponse> ShowDesktopNetworksAsyncInvoker(ShowDesktopNetworksRequest showDesktopNetworksRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/networks", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showDesktopNetworksRequest);
            return new AsyncInvoker<ShowDesktopNetworksResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowDesktopNetworksResponse>);
        }
        
        /// <summary>
        /// 根据桌面id查询远程协助信息
        ///
        /// 根据桌面id查询远程协助信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowDesktopRemoteAssistanceInfoResponse> ShowDesktopRemoteAssistanceInfoAsync(ShowDesktopRemoteAssistanceInfoRequest showDesktopRemoteAssistanceInfoRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showDesktopRemoteAssistanceInfoRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/remote-assistance", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showDesktopRemoteAssistanceInfoRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowDesktopRemoteAssistanceInfoResponse>(response);
        }

        public AsyncInvoker<ShowDesktopRemoteAssistanceInfoResponse> ShowDesktopRemoteAssistanceInfoAsyncInvoker(ShowDesktopRemoteAssistanceInfoRequest showDesktopRemoteAssistanceInfoRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showDesktopRemoteAssistanceInfoRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/remote-assistance", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showDesktopRemoteAssistanceInfoRequest);
            return new AsyncInvoker<ShowDesktopRemoteAssistanceInfoResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowDesktopRemoteAssistanceInfoResponse>);
        }
        
        /// <summary>
        /// 远程登录控制台
        ///
        /// 用于直接获取远程登录控制台地址。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowRemoteConsoleAddressResponse> ShowRemoteConsoleAddressAsync(ShowRemoteConsoleAddressRequest showRemoteConsoleAddressRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showRemoteConsoleAddressRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/remote-consoles", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showRemoteConsoleAddressRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowRemoteConsoleAddressResponse>(response);
        }

        public AsyncInvoker<ShowRemoteConsoleAddressResponse> ShowRemoteConsoleAddressAsyncInvoker(ShowRemoteConsoleAddressRequest showRemoteConsoleAddressRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showRemoteConsoleAddressRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/remote-consoles", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showRemoteConsoleAddressRequest);
            return new AsyncInvoker<ShowRemoteConsoleAddressResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowRemoteConsoleAddressResponse>);
        }
        
        /// <summary>
        /// 查询sysprep版本信息
        ///
        /// 查询sysprep版本信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowSysprepInfoResponse> ShowSysprepInfoAsync(ShowSysprepInfoRequest showSysprepInfoRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showSysprepInfoRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/sysprep", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showSysprepInfoRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowSysprepInfoResponse>(response);
        }

        public AsyncInvoker<ShowSysprepInfoResponse> ShowSysprepInfoAsyncInvoker(ShowSysprepInfoRequest showSysprepInfoRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showSysprepInfoRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/sysprep", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showSysprepInfoRequest);
            return new AsyncInvoker<ShowSysprepInfoResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowSysprepInfoResponse>);
        }
        
        /// <summary>
        /// 修改桌面属性
        ///
        /// 修改桌面属性。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateDesktopResponse> UpdateDesktopAsync(UpdateDesktopRequest updateDesktopRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateDesktopRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateDesktopRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerialize<UpdateDesktopResponse>(response);
        }

        public AsyncInvoker<UpdateDesktopResponse> UpdateDesktopAsyncInvoker(UpdateDesktopRequest updateDesktopRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateDesktopRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateDesktopRequest);
            return new AsyncInvoker<UpdateDesktopResponse>(this, "PUT", request, JsonUtils.DeSerialize<UpdateDesktopResponse>);
        }
        
        /// <summary>
        /// 更新桌面SID
        ///
        /// 该接口用于桌面sid和WindowsAD中的SID不同时，更新桌面SID使其与AD中的SID保持一致，一般用于解决桌面脱域的情况使用。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateDesktopSidsResponse> UpdateDesktopSidsAsync(UpdateDesktopSidsRequest updateDesktopSidsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/sids", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateDesktopSidsRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerializeNull<UpdateDesktopSidsResponse>(response);
        }

        public AsyncInvoker<UpdateDesktopSidsResponse> UpdateDesktopSidsAsyncInvoker(UpdateDesktopSidsRequest updateDesktopSidsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/sids", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateDesktopSidsRequest);
            return new AsyncInvoker<UpdateDesktopSidsResponse>(this, "PUT", request, JsonUtils.DeSerializeNull<UpdateDesktopSidsResponse>);
        }
        
        /// <summary>
        /// AD场景支持桌面更换关联用户名
        ///
        /// AD场景支持桌面更换关联用户名。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateDesktopUsernameResponse> UpdateDesktopUsernameAsync(UpdateDesktopUsernameRequest updateDesktopUsernameRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/change-username", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateDesktopUsernameRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerializeNull<UpdateDesktopUsernameResponse>(response);
        }

        public AsyncInvoker<UpdateDesktopUsernameResponse> UpdateDesktopUsernameAsyncInvoker(UpdateDesktopUsernameRequest updateDesktopUsernameRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/change-username", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateDesktopUsernameRequest);
            return new AsyncInvoker<UpdateDesktopUsernameResponse>(this, "PUT", request, JsonUtils.DeSerializeNull<UpdateDesktopUsernameResponse>);
        }
        
        /// <summary>
        /// 批量删除桌面名称策略
        ///
        /// 批量删除桌面名称策略。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchDeleteDesktopNamePolicyResponse> BatchDeleteDesktopNamePolicyAsync(BatchDeleteDesktopNamePolicyRequest batchDeleteDesktopNamePolicyRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-name-policies/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteDesktopNamePolicyRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<BatchDeleteDesktopNamePolicyResponse>(response);
        }

        public AsyncInvoker<BatchDeleteDesktopNamePolicyResponse> BatchDeleteDesktopNamePolicyAsyncInvoker(BatchDeleteDesktopNamePolicyRequest batchDeleteDesktopNamePolicyRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-name-policies/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteDesktopNamePolicyRequest);
            return new AsyncInvoker<BatchDeleteDesktopNamePolicyResponse>(this, "POST", request, JsonUtils.DeSerializeNull<BatchDeleteDesktopNamePolicyResponse>);
        }
        
        /// <summary>
        /// 创建桌面名称策略
        ///
        /// 创建桌面名称策略，用于自动生成桌面名称。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateDesktopNamePolicyResponse> CreateDesktopNamePolicyAsync(CreateDesktopNamePolicyRequest createDesktopNamePolicyRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-name-policies", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createDesktopNamePolicyRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreateDesktopNamePolicyResponse>(response);
        }

        public AsyncInvoker<CreateDesktopNamePolicyResponse> CreateDesktopNamePolicyAsyncInvoker(CreateDesktopNamePolicyRequest createDesktopNamePolicyRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-name-policies", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createDesktopNamePolicyRequest);
            return new AsyncInvoker<CreateDesktopNamePolicyResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateDesktopNamePolicyResponse>);
        }
        
        /// <summary>
        /// 获取桌面名称策略
        ///
        /// 获取桌面名称策略，用于自动生成桌面名称。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListDesktopNamePolicyResponse> ListDesktopNamePolicyAsync(ListDesktopNamePolicyRequest listDesktopNamePolicyRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-name-policies", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopNamePolicyRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListDesktopNamePolicyResponse>(response);
        }

        public AsyncInvoker<ListDesktopNamePolicyResponse> ListDesktopNamePolicyAsyncInvoker(ListDesktopNamePolicyRequest listDesktopNamePolicyRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-name-policies", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopNamePolicyRequest);
            return new AsyncInvoker<ListDesktopNamePolicyResponse>(this, "GET", request, JsonUtils.DeSerialize<ListDesktopNamePolicyResponse>);
        }
        
        /// <summary>
        /// 更新桌面名称策略
        ///
        /// 更新桌面名称策略，用于自动生成桌面名称。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateDesktopNamePolicyResponse> UpdateDesktopNamePolicyAsync(UpdateDesktopNamePolicyRequest updateDesktopNamePolicyRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateDesktopNamePolicyRequest.PolicyId, out var valueOfPolicyId)) urlParam.Add("policy_id", valueOfPolicyId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-name-policies/{policy_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateDesktopNamePolicyRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerializeNull<UpdateDesktopNamePolicyResponse>(response);
        }

        public AsyncInvoker<UpdateDesktopNamePolicyResponse> UpdateDesktopNamePolicyAsyncInvoker(UpdateDesktopNamePolicyRequest updateDesktopNamePolicyRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateDesktopNamePolicyRequest.PolicyId, out var valueOfPolicyId)) urlParam.Add("policy_id", valueOfPolicyId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-name-policies/{policy_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateDesktopNamePolicyRequest);
            return new AsyncInvoker<UpdateDesktopNamePolicyResponse>(this, "PUT", request, JsonUtils.DeSerializeNull<UpdateDesktopNamePolicyResponse>);
        }
        
        /// <summary>
        /// 桌面池批量添加磁盘
        ///
        /// 桌面池批量添加磁盘。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<AddDesktopPoolVolumesResponse> AddDesktopPoolVolumesAsync(AddDesktopPoolVolumesRequest addDesktopPoolVolumesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(addDesktopPoolVolumesRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}/volumes/batch-add", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", addDesktopPoolVolumesRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<AddDesktopPoolVolumesResponse>(response);
        }

        public AsyncInvoker<AddDesktopPoolVolumesResponse> AddDesktopPoolVolumesAsyncInvoker(AddDesktopPoolVolumesRequest addDesktopPoolVolumesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(addDesktopPoolVolumesRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}/volumes/batch-add", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", addDesktopPoolVolumesRequest);
            return new AsyncInvoker<AddDesktopPoolVolumesResponse>(this, "POST", request, JsonUtils.DeSerialize<AddDesktopPoolVolumesResponse>);
        }
        
        /// <summary>
        /// 桌面池绑定用户
        ///
        /// 将用户绑定到桌面池。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<AttachDesktopPoolUserResponse> AttachDesktopPoolUserAsync(AttachDesktopPoolUserRequest attachDesktopPoolUserRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(attachDesktopPoolUserRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}/attach", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", attachDesktopPoolUserRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<AttachDesktopPoolUserResponse>(response);
        }

        public AsyncInvoker<AttachDesktopPoolUserResponse> AttachDesktopPoolUserAsyncInvoker(AttachDesktopPoolUserRequest attachDesktopPoolUserRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(attachDesktopPoolUserRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}/attach", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", attachDesktopPoolUserRequest);
            return new AsyncInvoker<AttachDesktopPoolUserResponse>(this, "POST", request, JsonUtils.DeSerialize<AttachDesktopPoolUserResponse>);
        }
        
        /// <summary>
        /// 创建桌面池
        ///
        /// 创建桌面池，可将此桌面池分配给用户、用户组，用户登录时会绑定其中一个桌面。
        /// 注:需通过开通委托功能接口先对云服务进行授权才可以使用该功能
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateDesktopPoolResponse> CreateDesktopPoolAsync(CreateDesktopPoolRequest createDesktopPoolRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createDesktopPoolRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreateDesktopPoolResponse>(response);
        }

        public AsyncInvoker<CreateDesktopPoolResponse> CreateDesktopPoolAsyncInvoker(CreateDesktopPoolRequest createDesktopPoolRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createDesktopPoolRequest);
            return new AsyncInvoker<CreateDesktopPoolResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateDesktopPoolResponse>);
        }
        
        /// <summary>
        /// 桌面池授权用户、用户组
        ///
        /// 该接口用于桌面池授权用户、用户组。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateDesktopPoolAuthorizedObjectsResponse> CreateDesktopPoolAuthorizedObjectsAsync(CreateDesktopPoolAuthorizedObjectsRequest createDesktopPoolAuthorizedObjectsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(createDesktopPoolAuthorizedObjectsRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}/users", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createDesktopPoolAuthorizedObjectsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<CreateDesktopPoolAuthorizedObjectsResponse>(response);
        }

        public AsyncInvoker<CreateDesktopPoolAuthorizedObjectsResponse> CreateDesktopPoolAuthorizedObjectsAsyncInvoker(CreateDesktopPoolAuthorizedObjectsRequest createDesktopPoolAuthorizedObjectsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(createDesktopPoolAuthorizedObjectsRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}/users", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createDesktopPoolAuthorizedObjectsRequest);
            return new AsyncInvoker<CreateDesktopPoolAuthorizedObjectsResponse>(this, "POST", request, JsonUtils.DeSerializeNull<CreateDesktopPoolAuthorizedObjectsResponse>);
        }
        
        /// <summary>
        /// 删除桌面池
        ///
        /// 当桌面池内无桌面时可删除桌面池，桌面池删除后无法恢复。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteDesktopPoolResponse> DeleteDesktopPoolAsync(DeleteDesktopPoolRequest deleteDesktopPoolRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteDesktopPoolRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteDesktopPoolRequest);
            var response = await DoHttpRequestAsync("DELETE", request);
            return JsonUtils.DeSerializeNull<DeleteDesktopPoolResponse>(response);
        }

        public AsyncInvoker<DeleteDesktopPoolResponse> DeleteDesktopPoolAsyncInvoker(DeleteDesktopPoolRequest deleteDesktopPoolRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteDesktopPoolRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteDesktopPoolRequest);
            return new AsyncInvoker<DeleteDesktopPoolResponse>(this, "DELETE", request, JsonUtils.DeSerializeNull<DeleteDesktopPoolResponse>);
        }
        
        /// <summary>
        /// 桌面池批量删除磁盘
        ///
        /// 桌面池批量删除磁盘。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteDesktopPoolVolumesResponse> DeleteDesktopPoolVolumesAsync(DeleteDesktopPoolVolumesRequest deleteDesktopPoolVolumesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteDesktopPoolVolumesRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}/volumes/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteDesktopPoolVolumesRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<DeleteDesktopPoolVolumesResponse>(response);
        }

        public AsyncInvoker<DeleteDesktopPoolVolumesResponse> DeleteDesktopPoolVolumesAsyncInvoker(DeleteDesktopPoolVolumesRequest deleteDesktopPoolVolumesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteDesktopPoolVolumesRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}/volumes/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteDesktopPoolVolumesRequest);
            return new AsyncInvoker<DeleteDesktopPoolVolumesResponse>(this, "POST", request, JsonUtils.DeSerialize<DeleteDesktopPoolVolumesResponse>);
        }
        
        /// <summary>
        /// 操作桌面池
        ///
        /// 操作桌面池，用于桌面池里面的桌面批量开机、关机、重启和休眠。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExecuteDesktopPoolActionResponse> ExecuteDesktopPoolActionAsync(ExecuteDesktopPoolActionRequest executeDesktopPoolActionRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(executeDesktopPoolActionRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}/action", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", executeDesktopPoolActionRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ExecuteDesktopPoolActionResponse>(response);
        }

        public AsyncInvoker<ExecuteDesktopPoolActionResponse> ExecuteDesktopPoolActionAsyncInvoker(ExecuteDesktopPoolActionRequest executeDesktopPoolActionRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(executeDesktopPoolActionRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}/action", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", executeDesktopPoolActionRequest);
            return new AsyncInvoker<ExecuteDesktopPoolActionResponse>(this, "POST", request, JsonUtils.DeSerialize<ExecuteDesktopPoolActionResponse>);
        }
        
        /// <summary>
        /// 桌面池批量执行脚本
        ///
        /// 桌面池批量执行脚本。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExecuteDesktopPoolScriptResponse> ExecuteDesktopPoolScriptAsync(ExecuteDesktopPoolScriptRequest executeDesktopPoolScriptRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(executeDesktopPoolScriptRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}/script-executions", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", executeDesktopPoolScriptRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ExecuteDesktopPoolScriptResponse>(response);
        }

        public AsyncInvoker<ExecuteDesktopPoolScriptResponse> ExecuteDesktopPoolScriptAsyncInvoker(ExecuteDesktopPoolScriptRequest executeDesktopPoolScriptRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(executeDesktopPoolScriptRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}/script-executions", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", executeDesktopPoolScriptRequest);
            return new AsyncInvoker<ExecuteDesktopPoolScriptResponse>(this, "POST", request, JsonUtils.DeSerialize<ExecuteDesktopPoolScriptResponse>);
        }
        
        /// <summary>
        /// 扩容桌面池
        ///
        /// 扩容桌面池。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExpandDesktopPoolResponse> ExpandDesktopPoolAsync(ExpandDesktopPoolRequest expandDesktopPoolRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(expandDesktopPoolRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}/expand", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", expandDesktopPoolRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ExpandDesktopPoolResponse>(response);
        }

        public AsyncInvoker<ExpandDesktopPoolResponse> ExpandDesktopPoolAsyncInvoker(ExpandDesktopPoolRequest expandDesktopPoolRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(expandDesktopPoolRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}/expand", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", expandDesktopPoolRequest);
            return new AsyncInvoker<ExpandDesktopPoolResponse>(this, "POST", request, JsonUtils.DeSerialize<ExpandDesktopPoolResponse>);
        }
        
        /// <summary>
        /// 桌面池批量扩容磁盘
        ///
        /// 桌面池批量扩容磁盘。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExpandDesktopPoolVolumesResponse> ExpandDesktopPoolVolumesAsync(ExpandDesktopPoolVolumesRequest expandDesktopPoolVolumesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(expandDesktopPoolVolumesRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}/volumes/batch-expand", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", expandDesktopPoolVolumesRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ExpandDesktopPoolVolumesResponse>(response);
        }

        public AsyncInvoker<ExpandDesktopPoolVolumesResponse> ExpandDesktopPoolVolumesAsyncInvoker(ExpandDesktopPoolVolumesRequest expandDesktopPoolVolumesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(expandDesktopPoolVolumesRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}/volumes/batch-expand", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", expandDesktopPoolVolumesRequest);
            return new AsyncInvoker<ExpandDesktopPoolVolumesResponse>(this, "POST", request, JsonUtils.DeSerialize<ExpandDesktopPoolVolumesResponse>);
        }
        
        /// <summary>
        /// 查询桌面池授权的用户、用户组
        ///
        /// 该接口用于查询指定桌面池授权的用户、用户组。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListDesktopPoolAuthorizedObjectsResponse> ListDesktopPoolAuthorizedObjectsAsync(ListDesktopPoolAuthorizedObjectsRequest listDesktopPoolAuthorizedObjectsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listDesktopPoolAuthorizedObjectsRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}/users", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopPoolAuthorizedObjectsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListDesktopPoolAuthorizedObjectsResponse>(response);
        }

        public AsyncInvoker<ListDesktopPoolAuthorizedObjectsResponse> ListDesktopPoolAuthorizedObjectsAsyncInvoker(ListDesktopPoolAuthorizedObjectsRequest listDesktopPoolAuthorizedObjectsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listDesktopPoolAuthorizedObjectsRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}/users", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopPoolAuthorizedObjectsRequest);
            return new AsyncInvoker<ListDesktopPoolAuthorizedObjectsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListDesktopPoolAuthorizedObjectsResponse>);
        }
        
        /// <summary>
        /// 查询桌面池列表
        ///
        /// 该接口用于查询桌面池列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListDesktopPoolsResponse> ListDesktopPoolsAsync(ListDesktopPoolsRequest listDesktopPoolsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopPoolsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListDesktopPoolsResponse>(response);
        }

        public AsyncInvoker<ListDesktopPoolsResponse> ListDesktopPoolsAsyncInvoker(ListDesktopPoolsRequest listDesktopPoolsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopPoolsRequest);
            return new AsyncInvoker<ListDesktopPoolsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListDesktopPoolsResponse>);
        }
        
        /// <summary>
        /// 查询用户所关联的桌面池列表
        ///
        /// 该接口用于查询用户所关联的桌面池列表
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListDesktopPoolsByUsersResponse> ListDesktopPoolsByUsersAsync(ListDesktopPoolsByUsersRequest listDesktopPoolsByUsersRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/statistics/by-users", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopPoolsByUsersRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListDesktopPoolsByUsersResponse>(response);
        }

        public AsyncInvoker<ListDesktopPoolsByUsersResponse> ListDesktopPoolsByUsersAsyncInvoker(ListDesktopPoolsByUsersRequest listDesktopPoolsByUsersRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/statistics/by-users", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopPoolsByUsersRequest);
            return new AsyncInvoker<ListDesktopPoolsByUsersResponse>(this, "GET", request, JsonUtils.DeSerialize<ListDesktopPoolsByUsersResponse>);
        }
        
        /// <summary>
        /// 查询桌面池中差异统计
        ///
        /// 该接口用于查询桌面池中差异统计
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListInconsistentStaticsResponse> ListInconsistentStaticsAsync(ListInconsistentStaticsRequest listInconsistentStaticsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listInconsistentStaticsRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}/inconsistent-statics", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listInconsistentStaticsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListInconsistentStaticsResponse>(response);
        }

        public AsyncInvoker<ListInconsistentStaticsResponse> ListInconsistentStaticsAsyncInvoker(ListInconsistentStaticsRequest listInconsistentStaticsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listInconsistentStaticsRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}/inconsistent-statics", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listInconsistentStaticsRequest);
            return new AsyncInvoker<ListInconsistentStaticsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListInconsistentStaticsResponse>);
        }
        
        /// <summary>
        /// 查询桌面池下的桌面信息
        ///
        /// 该接口用于查询桌面池下的桌面信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListPoolDesktopsDetailResponse> ListPoolDesktopsDetailAsync(ListPoolDesktopsDetailRequest listPoolDesktopsDetailRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listPoolDesktopsDetailRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}/desktops", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listPoolDesktopsDetailRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListPoolDesktopsDetailResponse>(response);
        }

        public AsyncInvoker<ListPoolDesktopsDetailResponse> ListPoolDesktopsDetailAsyncInvoker(ListPoolDesktopsDetailRequest listPoolDesktopsDetailRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listPoolDesktopsDetailRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}/desktops", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listPoolDesktopsDetailRequest);
            return new AsyncInvoker<ListPoolDesktopsDetailResponse>(this, "GET", request, JsonUtils.DeSerialize<ListPoolDesktopsDetailResponse>);
        }
        
        /// <summary>
        /// 桌面池重建系统盘
        ///
        /// 桌面池重建系统盘。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<RebuildDesktopPoolResponse> RebuildDesktopPoolAsync(RebuildDesktopPoolRequest rebuildDesktopPoolRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(rebuildDesktopPoolRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}/rebuild", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", rebuildDesktopPoolRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<RebuildDesktopPoolResponse>(response);
        }

        public AsyncInvoker<RebuildDesktopPoolResponse> RebuildDesktopPoolAsyncInvoker(RebuildDesktopPoolRequest rebuildDesktopPoolRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(rebuildDesktopPoolRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}/rebuild", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", rebuildDesktopPoolRequest);
            return new AsyncInvoker<RebuildDesktopPoolResponse>(this, "POST", request, JsonUtils.DeSerialize<RebuildDesktopPoolResponse>);
        }
        
        /// <summary>
        /// 桌面池变更规格
        ///
        /// 桌面池变更规格。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ResizeDesktopPoolResponse> ResizeDesktopPoolAsync(ResizeDesktopPoolRequest resizeDesktopPoolRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(resizeDesktopPoolRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}/resize", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", resizeDesktopPoolRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ResizeDesktopPoolResponse>(response);
        }

        public AsyncInvoker<ResizeDesktopPoolResponse> ResizeDesktopPoolAsyncInvoker(ResizeDesktopPoolRequest resizeDesktopPoolRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(resizeDesktopPoolRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}/resize", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", resizeDesktopPoolRequest);
            return new AsyncInvoker<ResizeDesktopPoolResponse>(this, "POST", request, JsonUtils.DeSerialize<ResizeDesktopPoolResponse>);
        }
        
        /// <summary>
        /// 发送消息通知
        ///
        /// 用于管理员向桌面发送消息通知。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<SendDesktopPoolNotificationsResponse> SendDesktopPoolNotificationsAsync(SendDesktopPoolNotificationsRequest sendDesktopPoolNotificationsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(sendDesktopPoolNotificationsRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}/notifications", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", sendDesktopPoolNotificationsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<SendDesktopPoolNotificationsResponse>(response);
        }

        public AsyncInvoker<SendDesktopPoolNotificationsResponse> SendDesktopPoolNotificationsAsyncInvoker(SendDesktopPoolNotificationsRequest sendDesktopPoolNotificationsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(sendDesktopPoolNotificationsRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}/notifications", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", sendDesktopPoolNotificationsRequest);
            return new AsyncInvoker<SendDesktopPoolNotificationsResponse>(this, "POST", request, JsonUtils.DeSerialize<SendDesktopPoolNotificationsResponse>);
        }
        
        /// <summary>
        /// 查询桌面池详情
        ///
        /// 指定桌面池Id查询详细信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowDesktopPoolDetailResponse> ShowDesktopPoolDetailAsync(ShowDesktopPoolDetailRequest showDesktopPoolDetailRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showDesktopPoolDetailRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showDesktopPoolDetailRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowDesktopPoolDetailResponse>(response);
        }

        public AsyncInvoker<ShowDesktopPoolDetailResponse> ShowDesktopPoolDetailAsyncInvoker(ShowDesktopPoolDetailRequest showDesktopPoolDetailRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showDesktopPoolDetailRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showDesktopPoolDetailRequest);
            return new AsyncInvoker<ShowDesktopPoolDetailResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowDesktopPoolDetailResponse>);
        }
        
        /// <summary>
        /// 查询桌面池的脚本执行任务列表
        ///
        /// 桌面池的脚本执行任务列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowDesktopPoolsScriptExecTasksResponse> ShowDesktopPoolsScriptExecTasksAsync(ShowDesktopPoolsScriptExecTasksRequest showDesktopPoolsScriptExecTasksRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/script-execution-tasks/detail", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showDesktopPoolsScriptExecTasksRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowDesktopPoolsScriptExecTasksResponse>(response);
        }

        public AsyncInvoker<ShowDesktopPoolsScriptExecTasksResponse> ShowDesktopPoolsScriptExecTasksAsyncInvoker(ShowDesktopPoolsScriptExecTasksRequest showDesktopPoolsScriptExecTasksRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/script-execution-tasks/detail", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showDesktopPoolsScriptExecTasksRequest);
            return new AsyncInvoker<ShowDesktopPoolsScriptExecTasksResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowDesktopPoolsScriptExecTasksResponse>);
        }
        
        /// <summary>
        /// 修改桌面池属性
        ///
        /// 修改桌面池属性。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateDesktopPoolResponse> UpdateDesktopPoolAsync(UpdateDesktopPoolRequest updateDesktopPoolRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateDesktopPoolRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateDesktopPoolRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerializeNull<UpdateDesktopPoolResponse>(response);
        }

        public AsyncInvoker<UpdateDesktopPoolResponse> UpdateDesktopPoolAsyncInvoker(UpdateDesktopPoolRequest updateDesktopPoolRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateDesktopPoolRequest.PoolId, out var valueOfPoolId)) urlParam.Add("pool_id", valueOfPoolId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pools/{pool_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateDesktopPoolRequest);
            return new AsyncInvoker<UpdateDesktopPoolResponse>(this, "PUT", request, JsonUtils.DeSerializeNull<UpdateDesktopPoolResponse>);
        }
        
        /// <summary>
        /// 批量添加多个桌面标签
        ///
        /// 同时对多个桌面批量添加标签，如果创建的标签已经存在（key相同）则覆，最大支持100个桌面，每个桌面最大20个标签。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchAddDesktopsTagsResponse> BatchAddDesktopsTagsAsync(BatchAddDesktopsTagsRequest batchAddDesktopsTagsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/batch-tags", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchAddDesktopsTagsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<BatchAddDesktopsTagsResponse>(response);
        }

        public AsyncInvoker<BatchAddDesktopsTagsResponse> BatchAddDesktopsTagsAsyncInvoker(BatchAddDesktopsTagsRequest batchAddDesktopsTagsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/batch-tags", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchAddDesktopsTagsRequest);
            return new AsyncInvoker<BatchAddDesktopsTagsResponse>(this, "POST", request, JsonUtils.DeSerializeNull<BatchAddDesktopsTagsResponse>);
        }
        
        /// <summary>
        /// 批量添加或删除标签
        ///
        /// 为指定桌面批量添加或删除标签。创建时，如果创建的标签已经存在（key相同），则覆盖。删除时，如果删除的标签不存在，默认处理成功。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchChangeTagsResponse> BatchChangeTagsAsync(BatchChangeTagsRequest batchChangeTagsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(batchChangeTagsRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/tags/action", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchChangeTagsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<BatchChangeTagsResponse>(response);
        }

        public AsyncInvoker<BatchChangeTagsResponse> BatchChangeTagsAsyncInvoker(BatchChangeTagsRequest batchChangeTagsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(batchChangeTagsRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/tags/action", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchChangeTagsRequest);
            return new AsyncInvoker<BatchChangeTagsResponse>(this, "POST", request, JsonUtils.DeSerializeNull<BatchChangeTagsResponse>);
        }
        
        /// <summary>
        /// 批量删除多个桌面标签
        ///
        /// 同时对多个桌面批量添加标签，删除时，如果删除的标签不存在默认处理成功，最大支持100个桌面，每个桌面最大20个标签。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchDeleteDesktopsTagsResponse> BatchDeleteDesktopsTagsAsync(BatchDeleteDesktopsTagsRequest batchDeleteDesktopsTagsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/batch-tags", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteDesktopsTagsRequest);
            var response = await DoHttpRequestAsync("DELETE", request);
            return JsonUtils.DeSerializeNull<BatchDeleteDesktopsTagsResponse>(response);
        }

        public AsyncInvoker<BatchDeleteDesktopsTagsResponse> BatchDeleteDesktopsTagsAsyncInvoker(BatchDeleteDesktopsTagsRequest batchDeleteDesktopsTagsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/batch-tags", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteDesktopsTagsRequest);
            return new AsyncInvoker<BatchDeleteDesktopsTagsResponse>(this, "DELETE", request, JsonUtils.DeSerializeNull<BatchDeleteDesktopsTagsResponse>);
        }
        
        /// <summary>
        /// 创建桌面标签
        ///
        /// 该接口用于为桌面创建标签，一个桌面上最多有10个标签。创建时，如果创建的标签已经存在（key相同），则覆盖。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateTagResponse> CreateTagAsync(CreateTagRequest createTagRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(createTagRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/tags", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createTagRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<CreateTagResponse>(response);
        }

        public AsyncInvoker<CreateTagResponse> CreateTagAsyncInvoker(CreateTagRequest createTagRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(createTagRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/tags", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createTagRequest);
            return new AsyncInvoker<CreateTagResponse>(this, "POST", request, JsonUtils.DeSerializeNull<CreateTagResponse>);
        }
        
        /// <summary>
        /// 删除桌面标签
        ///
        /// 该接口用于删除桌面标签。删除时，如果删除的标签不存在，默认处理成功。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteTagResponse> DeleteTagAsync(DeleteTagRequest deleteTagRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteTagRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            if (StringUtils.TryConvertToNonEmptyString(deleteTagRequest.Key, out var valueOfKey)) urlParam.Add("key", valueOfKey);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/tags/{key}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteTagRequest);
            var response = await DoHttpRequestAsync("DELETE", request);
            return JsonUtils.DeSerializeNull<DeleteTagResponse>(response);
        }

        public AsyncInvoker<DeleteTagResponse> DeleteTagAsyncInvoker(DeleteTagRequest deleteTagRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteTagRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            if (StringUtils.TryConvertToNonEmptyString(deleteTagRequest.Key, out var valueOfKey)) urlParam.Add("key", valueOfKey);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/tags/{key}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteTagRequest);
            return new AsyncInvoker<DeleteTagResponse>(this, "DELETE", request, JsonUtils.DeSerializeNull<DeleteTagResponse>);
        }
        
        /// <summary>
        /// 使用标签过滤桌面（已废弃）
        ///
        /// 使用标签过滤桌面。该接口已废弃，请使用post /v2/{project_id}/desktops/resource-instances/action
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        [Obsolete("This method is deprecated and will be removed in the future versions")]
        public async Task<ListDesktopByTagsResponse> ListDesktopByTagsAsync(ListDesktopByTagsRequest listDesktopByTagsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/resource_instances/action", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopByTagsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ListDesktopByTagsResponse>(response);
        }

        [Obsolete("This method is deprecated and will be removed in the future versions")]
        public AsyncInvoker<ListDesktopByTagsResponse> ListDesktopByTagsAsyncInvoker(ListDesktopByTagsRequest listDesktopByTagsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/resource_instances/action", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopByTagsRequest);
            return new AsyncInvoker<ListDesktopByTagsResponse>(this, "POST", request, JsonUtils.DeSerialize<ListDesktopByTagsResponse>);
        }
        
        /// <summary>
        /// 使用标签过滤桌面
        ///
        /// 使用标签过滤桌面。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListDesktopsByTagsResponse> ListDesktopsByTagsAsync(ListDesktopsByTagsRequest listDesktopsByTagsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/resource-instances/action", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopsByTagsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ListDesktopsByTagsResponse>(response);
        }

        public AsyncInvoker<ListDesktopsByTagsResponse> ListDesktopsByTagsAsyncInvoker(ListDesktopsByTagsRequest listDesktopsByTagsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/resource-instances/action", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopsByTagsRequest);
            return new AsyncInvoker<ListDesktopsByTagsResponse>(this, "POST", request, JsonUtils.DeSerialize<ListDesktopsByTagsResponse>);
        }
        
        /// <summary>
        /// 查询项目标签
        ///
        /// 查询租户的所有标签集合。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListProjectTagsResponse> ListProjectTagsAsync(ListProjectTagsRequest listProjectTagsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/tags", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listProjectTagsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListProjectTagsResponse>(response);
        }

        public AsyncInvoker<ListProjectTagsResponse> ListProjectTagsAsyncInvoker(ListProjectTagsRequest listProjectTagsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/tags", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listProjectTagsRequest);
            return new AsyncInvoker<ListProjectTagsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListProjectTagsResponse>);
        }
        
        /// <summary>
        /// 查询桌面标签
        ///
        /// 查询指定桌面的标签信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowTagByDesktopIdResponse> ShowTagByDesktopIdAsync(ShowTagByDesktopIdRequest showTagByDesktopIdRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showTagByDesktopIdRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/tags", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showTagByDesktopIdRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowTagByDesktopIdResponse>(response);
        }

        public AsyncInvoker<ShowTagByDesktopIdResponse> ShowTagByDesktopIdAsyncInvoker(ShowTagByDesktopIdRequest showTagByDesktopIdRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showTagByDesktopIdRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/tags", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showTagByDesktopIdRequest);
            return new AsyncInvoker<ShowTagByDesktopIdResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowTagByDesktopIdResponse>);
        }
        
        /// <summary>
        /// 查询休眠类型
        ///
        /// 查询休眠类型
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowHibernateTypeResponse> ShowHibernateTypeAsync(ShowHibernateTypeRequest showHibernateTypeRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/hibernate-type", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showHibernateTypeRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowHibernateTypeResponse>(response);
        }

        public AsyncInvoker<ShowHibernateTypeResponse> ShowHibernateTypeAsyncInvoker(ShowHibernateTypeRequest showHibernateTypeRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/hibernate-type", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showHibernateTypeRequest);
            return new AsyncInvoker<ShowHibernateTypeResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowHibernateTypeResponse>);
        }
        
        /// <summary>
        /// 批量删除导出任务记录
        ///
        /// 批量删除导出任务记录。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteExportTasksResponse> DeleteExportTasksAsync(DeleteExportTasksRequest deleteExportTasksRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/export-tasks/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json;charset=UTF-8", deleteExportTasksRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<DeleteExportTasksResponse>(response);
        }

        public AsyncInvoker<DeleteExportTasksResponse> DeleteExportTasksAsyncInvoker(DeleteExportTasksRequest deleteExportTasksRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/export-tasks/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json;charset=UTF-8", deleteExportTasksRequest);
            return new AsyncInvoker<DeleteExportTasksResponse>(this, "POST", request, JsonUtils.DeSerializeNull<DeleteExportTasksResponse>);
        }
        
        /// <summary>
        /// 下载导出的文件
        ///
        /// 下载导出的文件。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DownloadExportFileResponse> DownloadExportFileAsync(DownloadExportFileRequest downloadExportFileRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(downloadExportFileRequest.TaskId, out var valueOfTaskId)) urlParam.Add("task_id", valueOfTaskId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/export-tasks/{task_id}/download", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", downloadExportFileRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerializeNull<DownloadExportFileResponse>(response);
        }

        public AsyncInvoker<DownloadExportFileResponse> DownloadExportFileAsyncInvoker(DownloadExportFileRequest downloadExportFileRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(downloadExportFileRequest.TaskId, out var valueOfTaskId)) urlParam.Add("task_id", valueOfTaskId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/export-tasks/{task_id}/download", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", downloadExportFileRequest);
            return new AsyncInvoker<DownloadExportFileResponse>(this, "GET", request, JsonUtils.DeSerializeNull<DownloadExportFileResponse>);
        }
        
        /// <summary>
        /// 查询导出任务列表
        ///
        /// 查询导出任务列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListExportTasksResponse> ListExportTasksAsync(ListExportTasksRequest listExportTasksRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/export-tasks", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listExportTasksRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListExportTasksResponse>(response);
        }

        public AsyncInvoker<ListExportTasksResponse> ListExportTasksAsyncInvoker(ListExportTasksRequest listExportTasksRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/export-tasks", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listExportTasksRequest);
            return new AsyncInvoker<ListExportTasksResponse>(this, "GET", request, JsonUtils.DeSerialize<ListExportTasksResponse>);
        }
        
        /// <summary>
        /// 批量删除用户组
        ///
        /// 该接口用于批量删除用户组。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchDeleteUserGroupsResponse> BatchDeleteUserGroupsAsync(BatchDeleteUserGroupsRequest batchDeleteUserGroupsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/groups/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteUserGroupsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<BatchDeleteUserGroupsResponse>(response);
        }

        public AsyncInvoker<BatchDeleteUserGroupsResponse> BatchDeleteUserGroupsAsyncInvoker(BatchDeleteUserGroupsRequest batchDeleteUserGroupsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/groups/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteUserGroupsRequest);
            return new AsyncInvoker<BatchDeleteUserGroupsResponse>(this, "POST", request, JsonUtils.DeSerializeNull<BatchDeleteUserGroupsResponse>);
        }
        
        /// <summary>
        /// 创建用户组
        ///
        /// 该接口用于创建用户组。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateUserGroupResponse> CreateUserGroupAsync(CreateUserGroupRequest createUserGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/groups", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createUserGroupRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<CreateUserGroupResponse>(response);
        }

        public AsyncInvoker<CreateUserGroupResponse> CreateUserGroupAsyncInvoker(CreateUserGroupRequest createUserGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/groups", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createUserGroupRequest);
            return new AsyncInvoker<CreateUserGroupResponse>(this, "POST", request, JsonUtils.DeSerializeNull<CreateUserGroupResponse>);
        }
        
        /// <summary>
        /// 删除用户组
        ///
        /// 删除用户组。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteUserGroupResponse> DeleteUserGroupAsync(DeleteUserGroupRequest deleteUserGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteUserGroupRequest.GroupId, out var valueOfGroupId)) urlParam.Add("group_id", valueOfGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/groups/{group_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteUserGroupRequest);
            var response = await DoHttpRequestAsync("DELETE", request);
            return JsonUtils.DeSerializeNull<DeleteUserGroupResponse>(response);
        }

        public AsyncInvoker<DeleteUserGroupResponse> DeleteUserGroupAsyncInvoker(DeleteUserGroupRequest deleteUserGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteUserGroupRequest.GroupId, out var valueOfGroupId)) urlParam.Add("group_id", valueOfGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/groups/{group_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteUserGroupRequest);
            return new AsyncInvoker<DeleteUserGroupResponse>(this, "DELETE", request, JsonUtils.DeSerializeNull<DeleteUserGroupResponse>);
        }
        
        /// <summary>
        /// 导出用户组
        ///
        /// 以excel文件形式导出用户组。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExportUserGroupsResponse> ExportUserGroupsAsync(ExportUserGroupsRequest exportUserGroupsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/groups/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportUserGroupsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerializeNull<ExportUserGroupsResponse>(response);
        }

        public AsyncInvoker<ExportUserGroupsResponse> ExportUserGroupsAsyncInvoker(ExportUserGroupsRequest exportUserGroupsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/groups/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportUserGroupsRequest);
            return new AsyncInvoker<ExportUserGroupsResponse>(this, "GET", request, JsonUtils.DeSerializeNull<ExportUserGroupsResponse>);
        }
        
        /// <summary>
        /// 查询用户组列表
        ///
        /// 查询用户组列表，支持分页。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListUserGroupsResponse> ListUserGroupsAsync(ListUserGroupsRequest listUserGroupsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/groups", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listUserGroupsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListUserGroupsResponse>(response);
        }

        public AsyncInvoker<ListUserGroupsResponse> ListUserGroupsAsyncInvoker(ListUserGroupsRequest listUserGroupsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/groups", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listUserGroupsRequest);
            return new AsyncInvoker<ListUserGroupsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListUserGroupsResponse>);
        }
        
        /// <summary>
        /// 查询用户组中的用户
        ///
        /// 该接口用于查询用户组中的用户。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListUsersOfGroupResponse> ListUsersOfGroupAsync(ListUsersOfGroupRequest listUsersOfGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listUsersOfGroupRequest.GroupId, out var valueOfGroupId)) urlParam.Add("group_id", valueOfGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/groups/{group_id}/users", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listUsersOfGroupRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListUsersOfGroupResponse>(response);
        }

        public AsyncInvoker<ListUsersOfGroupResponse> ListUsersOfGroupAsyncInvoker(ListUsersOfGroupRequest listUsersOfGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listUsersOfGroupRequest.GroupId, out var valueOfGroupId)) urlParam.Add("group_id", valueOfGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/groups/{group_id}/users", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listUsersOfGroupRequest);
            return new AsyncInvoker<ListUsersOfGroupResponse>(this, "GET", request, JsonUtils.DeSerialize<ListUsersOfGroupResponse>);
        }
        
        /// <summary>
        /// 操作用户组
        ///
        /// 操作用户组，如添加用户、删除用户。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<RunActionsOnGroupResponse> RunActionsOnGroupAsync(RunActionsOnGroupRequest runActionsOnGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(runActionsOnGroupRequest.GroupId, out var valueOfGroupId)) urlParam.Add("group_id", valueOfGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/groups/{group_id}/actions", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", runActionsOnGroupRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<RunActionsOnGroupResponse>(response);
        }

        public AsyncInvoker<RunActionsOnGroupResponse> RunActionsOnGroupAsyncInvoker(RunActionsOnGroupRequest runActionsOnGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(runActionsOnGroupRequest.GroupId, out var valueOfGroupId)) urlParam.Add("group_id", valueOfGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/groups/{group_id}/actions", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", runActionsOnGroupRequest);
            return new AsyncInvoker<RunActionsOnGroupResponse>(this, "POST", request, JsonUtils.DeSerializeNull<RunActionsOnGroupResponse>);
        }
        
        /// <summary>
        /// 修改用户组信息
        ///
        /// 该接口用于修改用户组信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateUserGroupResponse> UpdateUserGroupAsync(UpdateUserGroupRequest updateUserGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateUserGroupRequest.GroupId, out var valueOfGroupId)) urlParam.Add("group_id", valueOfGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/groups/{group_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateUserGroupRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerializeNull<UpdateUserGroupResponse>(response);
        }

        public AsyncInvoker<UpdateUserGroupResponse> UpdateUserGroupAsyncInvoker(UpdateUserGroupRequest updateUserGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateUserGroupRequest.GroupId, out var valueOfGroupId)) urlParam.Add("group_id", valueOfGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/groups/{group_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateUserGroupRequest);
            return new AsyncInvoker<UpdateUserGroupResponse>(this, "PUT", request, JsonUtils.DeSerializeNull<UpdateUserGroupResponse>);
        }
        
        /// <summary>
        /// 导出用户组的用户
        ///
        /// 以excel文件形式导出用户组用户。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExportUserGroupUsersNewResponse> ExportUserGroupUsersNewAsync(ExportUserGroupUsersNewRequest exportUserGroupUsersNewRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(exportUserGroupUsersNewRequest.GroupId, out var valueOfGroupId)) urlParam.Add("group_id", valueOfGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v3/{project_id}/groups/{group_id}/users/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportUserGroupUsersNewRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ExportUserGroupUsersNewResponse>(response);
        }

        public AsyncInvoker<ExportUserGroupUsersNewResponse> ExportUserGroupUsersNewAsyncInvoker(ExportUserGroupUsersNewRequest exportUserGroupUsersNewRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(exportUserGroupUsersNewRequest.GroupId, out var valueOfGroupId)) urlParam.Add("group_id", valueOfGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v3/{project_id}/groups/{group_id}/users/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportUserGroupUsersNewRequest);
            return new AsyncInvoker<ExportUserGroupUsersNewResponse>(this, "GET", request, JsonUtils.DeSerialize<ExportUserGroupUsersNewResponse>);
        }
        
        /// <summary>
        /// 导出云办公主机列表
        ///
        /// 导出云办公主机列表的详情
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExportHostsDetailResponse> ExportHostsDetailAsync(ExportHostsDetailRequest exportHostsDetailRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/hosts/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportHostsDetailRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ExportHostsDetailResponse>(response);
        }

        public AsyncInvoker<ExportHostsDetailResponse> ExportHostsDetailAsyncInvoker(ExportHostsDetailRequest exportHostsDetailRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/hosts/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportHostsDetailRequest);
            return new AsyncInvoker<ExportHostsDetailResponse>(this, "GET", request, JsonUtils.DeSerialize<ExportHostsDetailResponse>);
        }
        
        /// <summary>
        /// 查询云办公主机列表
        ///
        /// 展示云办公主机列表的详情。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListHostsDetailResponse> ListHostsDetailAsync(ListHostsDetailRequest listHostsDetailRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/hosts", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listHostsDetailRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListHostsDetailResponse>(response);
        }

        public AsyncInvoker<ListHostsDetailResponse> ListHostsDetailAsyncInvoker(ListHostsDetailRequest listHostsDetailRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/hosts", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listHostsDetailRequest);
            return new AsyncInvoker<ListHostsDetailResponse>(this, "GET", request, JsonUtils.DeSerialize<ListHostsDetailResponse>);
        }
        
        /// <summary>
        /// 查询云办公主机包含桌面信息
        ///
        /// 查询云办公主机包含桌面信息，提供给console使用。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListServersByHostIdResponse> ListServersByHostIdAsync(ListServersByHostIdRequest listServersByHostIdRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listServersByHostIdRequest.HostId, out var valueOfHostId)) urlParam.Add("host_id", valueOfHostId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/hosts/{host_id}/servers", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listServersByHostIdRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListServersByHostIdResponse>(response);
        }

        public AsyncInvoker<ListServersByHostIdResponse> ListServersByHostIdAsyncInvoker(ListServersByHostIdRequest listServersByHostIdRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listServersByHostIdRequest.HostId, out var valueOfHostId)) urlParam.Add("host_id", valueOfHostId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/hosts/{host_id}/servers", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listServersByHostIdRequest);
            return new AsyncInvoker<ListServersByHostIdResponse>(this, "GET", request, JsonUtils.DeSerialize<ListServersByHostIdResponse>);
        }
        
        /// <summary>
        /// 更新云办公主机信息
        ///
        /// 通过云办公主机的id更新云办公主机的信息，提供给console、赞齐使用。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateHostsResponse> UpdateHostsAsync(UpdateHostsRequest updateHostsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/hosts", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateHostsRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerializeNull<UpdateHostsResponse>(response);
        }

        public AsyncInvoker<UpdateHostsResponse> UpdateHostsAsyncInvoker(UpdateHostsRequest updateHostsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/hosts", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateHostsRequest);
            return new AsyncInvoker<UpdateHostsResponse>(this, "PUT", request, JsonUtils.DeSerializeNull<UpdateHostsResponse>);
        }
        
        /// <summary>
        /// 删除 IM 通道配置
        ///
        /// 删除指定 Agent 实例上某个平台的 IM 通道配置。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteImChannelResponse> DeleteImChannelAsync(DeleteImChannelRequest deleteImChannelRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteImChannelRequest.Id, out var valueOfId)) urlParam.Add("id", valueOfId);
            if (StringUtils.TryConvertToNonEmptyString(deleteImChannelRequest.Platform, out var valueOfPlatform)) urlParam.Add("platform", valueOfPlatform);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/{id}/im-channels/{platform}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteImChannelRequest);
            var response = await DoHttpRequestAsync("DELETE", request);
            return JsonUtils.DeSerializeNull<DeleteImChannelResponse>(response);
        }

        public AsyncInvoker<DeleteImChannelResponse> DeleteImChannelAsyncInvoker(DeleteImChannelRequest deleteImChannelRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteImChannelRequest.Id, out var valueOfId)) urlParam.Add("id", valueOfId);
            if (StringUtils.TryConvertToNonEmptyString(deleteImChannelRequest.Platform, out var valueOfPlatform)) urlParam.Add("platform", valueOfPlatform);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/{id}/im-channels/{platform}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteImChannelRequest);
            return new AsyncInvoker<DeleteImChannelResponse>(this, "DELETE", request, JsonUtils.DeSerializeNull<DeleteImChannelResponse>);
        }
        
        /// <summary>
        /// 查询 IM 通道配置列表
        ///
        /// 根据 Agent 实例主键 ID 查询其配置的 IM 通道列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListImChannelsResponse> ListImChannelsAsync(ListImChannelsRequest listImChannelsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listImChannelsRequest.Id, out var valueOfId)) urlParam.Add("id", valueOfId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/{id}/im-channels", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listImChannelsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListImChannelsResponse>(response);
        }

        public AsyncInvoker<ListImChannelsResponse> ListImChannelsAsyncInvoker(ListImChannelsRequest listImChannelsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listImChannelsRequest.Id, out var valueOfId)) urlParam.Add("id", valueOfId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/{id}/im-channels", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listImChannelsRequest);
            return new AsyncInvoker<ListImChannelsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListImChannelsResponse>);
        }
        
        /// <summary>
        /// 下发 IM 通道配置
        ///
        /// 配置 IM 通道（钉钉/企业微信/飞书/wework）。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<SaveImChannelsResponse> SaveImChannelsAsync(SaveImChannelsRequest saveImChannelsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/im-channels", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", saveImChannelsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<SaveImChannelsResponse>(response);
        }

        public AsyncInvoker<SaveImChannelsResponse> SaveImChannelsAsyncInvoker(SaveImChannelsRequest saveImChannelsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/im-channels", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", saveImChannelsRequest);
            return new AsyncInvoker<SaveImChannelsResponse>(this, "POST", request, JsonUtils.DeSerialize<SaveImChannelsResponse>);
        }
        
        /// <summary>
        /// 查询产品镜像列表
        ///
        /// 该接口用于查询云桌面支持的产品镜像列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListImagesResponse> ListImagesAsync(ListImagesRequest listImagesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/images", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listImagesRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListImagesResponse>(response);
        }

        public AsyncInvoker<ListImagesResponse> ListImagesAsyncInvoker(ListImagesRequest listImagesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/images", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listImagesRequest);
            return new AsyncInvoker<ListImagesResponse>(this, "GET", request, JsonUtils.DeSerialize<ListImagesResponse>);
        }
        
        /// <summary>
        /// 根据Agent版本和操作系统类型统计镜像数量
        ///
        /// 根据(agent_version, os_type)列表批量统计镜像数量。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CountImagesByAgentVersionAndOsTypeResponse> CountImagesByAgentVersionAndOsTypeAsync(CountImagesByAgentVersionAndOsTypeRequest countImagesByAgentVersionAndOsTypeRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/{project_id}/images/statistics/by-version", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", countImagesByAgentVersionAndOsTypeRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CountImagesByAgentVersionAndOsTypeResponse>(response);
        }

        public AsyncInvoker<CountImagesByAgentVersionAndOsTypeResponse> CountImagesByAgentVersionAndOsTypeAsyncInvoker(CountImagesByAgentVersionAndOsTypeRequest countImagesByAgentVersionAndOsTypeRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/{project_id}/images/statistics/by-version", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", countImagesByAgentVersionAndOsTypeRequest);
            return new AsyncInvoker<CountImagesByAgentVersionAndOsTypeResponse>(this, "POST", request, JsonUtils.DeSerialize<CountImagesByAgentVersionAndOsTypeResponse>);
        }
        
        /// <summary>
        /// 导出镜像列表
        ///
        /// 根据筛选条件导出镜像列表Excel，返回导出任务ID。支持按agent_version筛选。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExportImagesResponse> ExportImagesAsync(ExportImagesRequest exportImagesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/{project_id}/images/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportImagesRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ExportImagesResponse>(response);
        }

        public AsyncInvoker<ExportImagesResponse> ExportImagesAsyncInvoker(ExportImagesRequest exportImagesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/{project_id}/images/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportImagesRequest);
            return new AsyncInvoker<ExportImagesResponse>(this, "GET", request, JsonUtils.DeSerialize<ExportImagesResponse>);
        }
        
        /// <summary>
        /// 获取云市场镜像列表
        ///
        /// 获取云市场镜像列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListMarketImagesResponse> ListMarketImagesAsync(ListMarketImagesRequest listMarketImagesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/market-images", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listMarketImagesRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListMarketImagesResponse>(response);
        }

        public AsyncInvoker<ListMarketImagesResponse> ListMarketImagesAsyncInvoker(ListMarketImagesRequest listMarketImagesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/market-images", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listMarketImagesRequest);
            return new AsyncInvoker<ListMarketImagesResponse>(this, "GET", request, JsonUtils.DeSerialize<ListMarketImagesResponse>);
        }
        
        /// <summary>
        /// 包周期桌面增配变更批量询价
        ///
        /// 包周期桌面增配变更批量询价。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<EstimateAddResourcesResponse> EstimateAddResourcesAsync(EstimateAddResourcesRequest estimateAddResourcesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/periodic/inquiry/add-resources", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", estimateAddResourcesRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<EstimateAddResourcesResponse>(response);
        }

        public AsyncInvoker<EstimateAddResourcesResponse> EstimateAddResourcesAsyncInvoker(EstimateAddResourcesRequest estimateAddResourcesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/periodic/inquiry/add-resources", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", estimateAddResourcesRequest);
            return new AsyncInvoker<EstimateAddResourcesResponse>(this, "POST", request, JsonUtils.DeSerialize<EstimateAddResourcesResponse>);
        }
        
        /// <summary>
        /// 批量包周期桌面切换镜像询价
        ///
        /// 批量包周期桌面切换镜像(由不收费镜像变更至收费镜像)询价。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<EstimateChangeImagesResponse> EstimateChangeImagesAsync(EstimateChangeImagesRequest estimateChangeImagesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/periodic/inquiry/change-image", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", estimateChangeImagesRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<EstimateChangeImagesResponse>(response);
        }

        public AsyncInvoker<EstimateChangeImagesResponse> EstimateChangeImagesAsyncInvoker(EstimateChangeImagesRequest estimateChangeImagesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/periodic/inquiry/change-image", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", estimateChangeImagesRequest);
            return new AsyncInvoker<EstimateChangeImagesResponse>(this, "POST", request, JsonUtils.DeSerialize<EstimateChangeImagesResponse>);
        }
        
        /// <summary>
        /// 包周期桌面池添加单个磁盘批量询价
        ///
        /// 包周期桌面池添加单个磁盘批量询价。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<EstimateDesktopPoolAddVolumeResponse> EstimateDesktopPoolAddVolumeAsync(EstimateDesktopPoolAddVolumeRequest estimateDesktopPoolAddVolumeRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pool/periodic/inquiry/add-volume", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", estimateDesktopPoolAddVolumeRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<EstimateDesktopPoolAddVolumeResponse>(response);
        }

        public AsyncInvoker<EstimateDesktopPoolAddVolumeResponse> EstimateDesktopPoolAddVolumeAsyncInvoker(EstimateDesktopPoolAddVolumeRequest estimateDesktopPoolAddVolumeRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pool/periodic/inquiry/add-volume", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", estimateDesktopPoolAddVolumeRequest);
            return new AsyncInvoker<EstimateDesktopPoolAddVolumeResponse>(this, "POST", request, JsonUtils.DeSerialize<EstimateDesktopPoolAddVolumeResponse>);
        }
        
        /// <summary>
        /// 包周期桌面池切换镜像批量询价
        ///
        /// 包周期桌面池切换镜像(由不收费镜像变更至收费镜像)批量询价。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<EstimateDesktopPoolChangeImageResponse> EstimateDesktopPoolChangeImageAsync(EstimateDesktopPoolChangeImageRequest estimateDesktopPoolChangeImageRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pool/periodic/inquiry/change-image", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", estimateDesktopPoolChangeImageRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<EstimateDesktopPoolChangeImageResponse>(response);
        }

        public AsyncInvoker<EstimateDesktopPoolChangeImageResponse> EstimateDesktopPoolChangeImageAsyncInvoker(EstimateDesktopPoolChangeImageRequest estimateDesktopPoolChangeImageRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pool/periodic/inquiry/change-image", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", estimateDesktopPoolChangeImageRequest);
            return new AsyncInvoker<EstimateDesktopPoolChangeImageResponse>(this, "POST", request, JsonUtils.DeSerialize<EstimateDesktopPoolChangeImageResponse>);
        }
        
        /// <summary>
        /// 包周期桌面池扩容磁盘批量询价
        ///
        /// 包周期桌面池扩容磁盘批量询价。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<EstimateDesktopPoolExtendVolumeResponse> EstimateDesktopPoolExtendVolumeAsync(EstimateDesktopPoolExtendVolumeRequest estimateDesktopPoolExtendVolumeRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pool/periodic/inquiry/extend-volume", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", estimateDesktopPoolExtendVolumeRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<EstimateDesktopPoolExtendVolumeResponse>(response);
        }

        public AsyncInvoker<EstimateDesktopPoolExtendVolumeResponse> EstimateDesktopPoolExtendVolumeAsyncInvoker(EstimateDesktopPoolExtendVolumeRequest estimateDesktopPoolExtendVolumeRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pool/periodic/inquiry/extend-volume", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", estimateDesktopPoolExtendVolumeRequest);
            return new AsyncInvoker<EstimateDesktopPoolExtendVolumeResponse>(this, "POST", request, JsonUtils.DeSerialize<EstimateDesktopPoolExtendVolumeResponse>);
        }
        
        /// <summary>
        /// 包周期桌面池变更规格批量询价
        ///
        /// 包周期桌面池变更规格批量询价。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<EstimateDesktopPoolResizeResponse> EstimateDesktopPoolResizeAsync(EstimateDesktopPoolResizeRequest estimateDesktopPoolResizeRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pool/periodic/inquiry/resize", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", estimateDesktopPoolResizeRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<EstimateDesktopPoolResizeResponse>(response);
        }

        public AsyncInvoker<EstimateDesktopPoolResizeResponse> EstimateDesktopPoolResizeAsyncInvoker(EstimateDesktopPoolResizeRequest estimateDesktopPoolResizeRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pool/periodic/inquiry/resize", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", estimateDesktopPoolResizeRequest);
            return new AsyncInvoker<EstimateDesktopPoolResizeResponse>(this, "POST", request, JsonUtils.DeSerialize<EstimateDesktopPoolResizeResponse>);
        }
        
        /// <summary>
        /// 重试任务
        ///
        /// 该接口用来对失败的任务进行重试，当前仅支持开户和销户的任务重试。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<RunActionsOnWorkspaceJobResponse> RunActionsOnWorkspaceJobAsync(RunActionsOnWorkspaceJobRequest runActionsOnWorkspaceJobRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(runActionsOnWorkspaceJobRequest.JobId, out var valueOfJobId)) urlParam.Add("job_id", valueOfJobId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/workspace-jobs/{job_id}/actions", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", runActionsOnWorkspaceJobRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<RunActionsOnWorkspaceJobResponse>(response);
        }

        public AsyncInvoker<RunActionsOnWorkspaceJobResponse> RunActionsOnWorkspaceJobAsyncInvoker(RunActionsOnWorkspaceJobRequest runActionsOnWorkspaceJobRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(runActionsOnWorkspaceJobRequest.JobId, out var valueOfJobId)) urlParam.Add("job_id", valueOfJobId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/workspace-jobs/{job_id}/actions", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", runActionsOnWorkspaceJobRequest);
            return new AsyncInvoker<RunActionsOnWorkspaceJobResponse>(this, "POST", request, JsonUtils.DeSerialize<RunActionsOnWorkspaceJobResponse>);
        }
        
        /// <summary>
        /// 删除子任务
        ///
        /// 该接口用于删除子任务，changeAccessVpc，cancelWorkspace，applyWorkspace类型任务不支持删除。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchDeleteSubJobsResponse> BatchDeleteSubJobsAsync(BatchDeleteSubJobsRequest batchDeleteSubJobsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/workspace-sub-jobs/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteSubJobsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<BatchDeleteSubJobsResponse>(response);
        }

        public AsyncInvoker<BatchDeleteSubJobsResponse> BatchDeleteSubJobsAsyncInvoker(BatchDeleteSubJobsRequest batchDeleteSubJobsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/workspace-sub-jobs/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteSubJobsRequest);
            return new AsyncInvoker<BatchDeleteSubJobsResponse>(this, "POST", request, JsonUtils.DeSerializeNull<BatchDeleteSubJobsResponse>);
        }
        
        /// <summary>
        /// 子任务查询
        ///
        /// 该接口用于查询异步任务执行情况，比如查询创建桌面的执行状态。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListItaSubJobsResponse> ListItaSubJobsAsync(ListItaSubJobsRequest listItaSubJobsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/workspace-sub-jobs", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listItaSubJobsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListItaSubJobsResponse>(response);
        }

        public AsyncInvoker<ListItaSubJobsResponse> ListItaSubJobsAsyncInvoker(ListItaSubJobsRequest listItaSubJobsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/workspace-sub-jobs", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listItaSubJobsRequest);
            return new AsyncInvoker<ListItaSubJobsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListItaSubJobsResponse>);
        }
        
        /// <summary>
        /// 查询任务详情
        ///
        /// 该接口用于查询异步任务的执行情况，比如查询创建桌面任务的执行状态。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowJobResponse> ShowJobAsync(ShowJobRequest showJobRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showJobRequest.JobId, out var valueOfJobId)) urlParam.Add("job_id", valueOfJobId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/workspace-jobs/{job_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showJobRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowJobResponse>(response);
        }

        public AsyncInvoker<ShowJobResponse> ShowJobAsyncInvoker(ShowJobRequest showJobRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showJobRequest.JobId, out var valueOfJobId)) urlParam.Add("job_id", valueOfJobId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/workspace-jobs/{job_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showJobRequest);
            return new AsyncInvoker<ShowJobResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowJobResponse>);
        }
        
        /// <summary>
        /// 批量关联模型分组与资源（桌面/桌面标签）
        ///
        /// 批量关联模型分组与资源。支持根据模型分组关联桌面/桌面标签，也支持根据桌面/桌面标签关联模型分组。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ApplyModelConfigResponse> ApplyModelConfigAsync(ApplyModelConfigRequest applyModelConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-configs/apply", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", applyModelConfigRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ApplyModelConfigResponse>(response);
        }

        public AsyncInvoker<ApplyModelConfigResponse> ApplyModelConfigAsyncInvoker(ApplyModelConfigRequest applyModelConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-configs/apply", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", applyModelConfigRequest);
            return new AsyncInvoker<ApplyModelConfigResponse>(this, "POST", request, JsonUtils.DeSerialize<ApplyModelConfigResponse>);
        }
        
        /// <summary>
        /// 批量移除模型分组与资源的关联
        ///
        /// 批量移除模型分组与资源（桌面/桌面标签）的关联。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<RemoveModelConfigResponse> RemoveModelConfigAsync(RemoveModelConfigRequest removeModelConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-configs/apply", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", removeModelConfigRequest);
            var response = await DoHttpRequestAsync("DELETE", request);
            return JsonUtils.DeSerialize<RemoveModelConfigResponse>(response);
        }

        public AsyncInvoker<RemoveModelConfigResponse> RemoveModelConfigAsyncInvoker(RemoveModelConfigRequest removeModelConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-configs/apply", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", removeModelConfigRequest);
            return new AsyncInvoker<RemoveModelConfigResponse>(this, "DELETE", request, JsonUtils.DeSerialize<RemoveModelConfigResponse>);
        }
        
        /// <summary>
        /// 批量绑定供应商到模型组
        ///
        /// 批量添加供应商关联到指定模型分组。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchBindProvidersResponse> BatchBindProvidersAsync(BatchBindProvidersRequest batchBindProvidersRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(batchBindProvidersRequest.GroupId, out var valueOfGroupId)) urlParam.Add("group_id", valueOfGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-groups/{group_id}/providers/batch", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchBindProvidersRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<BatchBindProvidersResponse>(response);
        }

        public AsyncInvoker<BatchBindProvidersResponse> BatchBindProvidersAsyncInvoker(BatchBindProvidersRequest batchBindProvidersRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(batchBindProvidersRequest.GroupId, out var valueOfGroupId)) urlParam.Add("group_id", valueOfGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-groups/{group_id}/providers/batch", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchBindProvidersRequest);
            return new AsyncInvoker<BatchBindProvidersResponse>(this, "POST", request, JsonUtils.DeSerialize<BatchBindProvidersResponse>);
        }
        
        /// <summary>
        /// 批量解绑供应商从模型组
        ///
        /// 批量移除供应商关联，当全部成功时返回200，部分成功时返回207。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchDeleteProvidersResponse> BatchDeleteProvidersAsync(BatchDeleteProvidersRequest batchDeleteProvidersRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(batchDeleteProvidersRequest.GroupId, out var valueOfGroupId)) urlParam.Add("group_id", valueOfGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-groups/{group_id}/providers/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteProvidersRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<BatchDeleteProvidersResponse>(response);
        }

        public AsyncInvoker<BatchDeleteProvidersResponse> BatchDeleteProvidersAsyncInvoker(BatchDeleteProvidersRequest batchDeleteProvidersRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(batchDeleteProvidersRequest.GroupId, out var valueOfGroupId)) urlParam.Add("group_id", valueOfGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-groups/{group_id}/providers/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteProvidersRequest);
            return new AsyncInvoker<BatchDeleteProvidersResponse>(this, "POST", request, JsonUtils.DeSerialize<BatchDeleteProvidersResponse>);
        }
        
        /// <summary>
        /// 新增模型组
        ///
        /// 新增模型组，支持同时关联供应商。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateModelGroupResponse> CreateModelGroupAsync(CreateModelGroupRequest createModelGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-groups", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createModelGroupRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreateModelGroupResponse>(response);
        }

        public AsyncInvoker<CreateModelGroupResponse> CreateModelGroupAsyncInvoker(CreateModelGroupRequest createModelGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-groups", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createModelGroupRequest);
            return new AsyncInvoker<CreateModelGroupResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateModelGroupResponse>);
        }
        
        /// <summary>
        /// 删除模型组
        ///
        /// 删除模型组。如果模型组已被Agent实例或桌面标签授权绑定，禁止删除，返回422错误。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteModelGroupResponse> DeleteModelGroupAsync(DeleteModelGroupRequest deleteModelGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteModelGroupRequest.GroupId, out var valueOfGroupId)) urlParam.Add("group_id", valueOfGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-groups/{group_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteModelGroupRequest);
            var response = await DoHttpRequestAsync("DELETE", request);
            return JsonUtils.DeSerializeNull<DeleteModelGroupResponse>(response);
        }

        public AsyncInvoker<DeleteModelGroupResponse> DeleteModelGroupAsyncInvoker(DeleteModelGroupRequest deleteModelGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteModelGroupRequest.GroupId, out var valueOfGroupId)) urlParam.Add("group_id", valueOfGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-groups/{group_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteModelGroupRequest);
            return new AsyncInvoker<DeleteModelGroupResponse>(this, "DELETE", request, JsonUtils.DeSerializeNull<DeleteModelGroupResponse>);
        }
        
        /// <summary>
        /// 查询模型组关联的供应商列表
        ///
        /// 分页查询模型组关联的供应商。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListModelGroupProvidersResponse> ListModelGroupProvidersAsync(ListModelGroupProvidersRequest listModelGroupProvidersRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listModelGroupProvidersRequest.GroupId, out var valueOfGroupId)) urlParam.Add("group_id", valueOfGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-groups/{group_id}/providers", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listModelGroupProvidersRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListModelGroupProvidersResponse>(response);
        }

        public AsyncInvoker<ListModelGroupProvidersResponse> ListModelGroupProvidersAsyncInvoker(ListModelGroupProvidersRequest listModelGroupProvidersRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listModelGroupProvidersRequest.GroupId, out var valueOfGroupId)) urlParam.Add("group_id", valueOfGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-groups/{group_id}/providers", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listModelGroupProvidersRequest);
            return new AsyncInvoker<ListModelGroupProvidersResponse>(this, "GET", request, JsonUtils.DeSerialize<ListModelGroupProvidersResponse>);
        }
        
        /// <summary>
        /// 查询模型分组关联的应用对象列表
        ///
        /// 分页查询模型分组关联的应用对象（Agent实例或桌面标签）。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListModelGroupResourcesResponse> ListModelGroupResourcesAsync(ListModelGroupResourcesRequest listModelGroupResourcesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listModelGroupResourcesRequest.GroupId, out var valueOfGroupId)) urlParam.Add("group_id", valueOfGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-groups/{group_id}/resources", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listModelGroupResourcesRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListModelGroupResourcesResponse>(response);
        }

        public AsyncInvoker<ListModelGroupResourcesResponse> ListModelGroupResourcesAsyncInvoker(ListModelGroupResourcesRequest listModelGroupResourcesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listModelGroupResourcesRequest.GroupId, out var valueOfGroupId)) urlParam.Add("group_id", valueOfGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-groups/{group_id}/resources", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listModelGroupResourcesRequest);
            return new AsyncInvoker<ListModelGroupResourcesResponse>(this, "GET", request, JsonUtils.DeSerialize<ListModelGroupResourcesResponse>);
        }
        
        /// <summary>
        /// 查询模型组列表
        ///
        /// 查询模型组列表，支持模糊搜索。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListModelGroupsResponse> ListModelGroupsAsync(ListModelGroupsRequest listModelGroupsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-groups", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listModelGroupsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListModelGroupsResponse>(response);
        }

        public AsyncInvoker<ListModelGroupsResponse> ListModelGroupsAsyncInvoker(ListModelGroupsRequest listModelGroupsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-groups", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listModelGroupsRequest);
            return new AsyncInvoker<ListModelGroupsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListModelGroupsResponse>);
        }
        
        /// <summary>
        /// 查询模型组详情
        ///
        /// 查询模型组详情，包含关联的供应商简化信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowModelGroupResponse> ShowModelGroupAsync(ShowModelGroupRequest showModelGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showModelGroupRequest.GroupId, out var valueOfGroupId)) urlParam.Add("group_id", valueOfGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-groups/{group_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showModelGroupRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowModelGroupResponse>(response);
        }

        public AsyncInvoker<ShowModelGroupResponse> ShowModelGroupAsyncInvoker(ShowModelGroupRequest showModelGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showModelGroupRequest.GroupId, out var valueOfGroupId)) urlParam.Add("group_id", valueOfGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-groups/{group_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showModelGroupRequest);
            return new AsyncInvoker<ShowModelGroupResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowModelGroupResponse>);
        }
        
        /// <summary>
        /// 更新模型组
        ///
        /// 更新模型组信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateModelGroupResponse> UpdateModelGroupAsync(UpdateModelGroupRequest updateModelGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateModelGroupRequest.GroupId, out var valueOfGroupId)) urlParam.Add("group_id", valueOfGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-groups/{group_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateModelGroupRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerialize<UpdateModelGroupResponse>(response);
        }

        public AsyncInvoker<UpdateModelGroupResponse> UpdateModelGroupAsyncInvoker(UpdateModelGroupRequest updateModelGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateModelGroupRequest.GroupId, out var valueOfGroupId)) urlParam.Add("group_id", valueOfGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-groups/{group_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateModelGroupRequest);
            return new AsyncInvoker<UpdateModelGroupResponse>(this, "PUT", request, JsonUtils.DeSerialize<UpdateModelGroupResponse>);
        }
        
        /// <summary>
        /// 批量新增模型
        ///
        /// 批量创建模型（供应商已存在后追加新增模型）。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchCreateModelResponse> BatchCreateModelAsync(BatchCreateModelRequest batchCreateModelRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(batchCreateModelRequest.ProviderId, out var valueOfProviderId)) urlParam.Add("provider_id", valueOfProviderId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-providers/{provider_id}/models/batch", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchCreateModelRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<BatchCreateModelResponse>(response);
        }

        public AsyncInvoker<BatchCreateModelResponse> BatchCreateModelAsyncInvoker(BatchCreateModelRequest batchCreateModelRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(batchCreateModelRequest.ProviderId, out var valueOfProviderId)) urlParam.Add("provider_id", valueOfProviderId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-providers/{provider_id}/models/batch", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchCreateModelRequest);
            return new AsyncInvoker<BatchCreateModelResponse>(this, "POST", request, JsonUtils.DeSerialize<BatchCreateModelResponse>);
        }
        
        /// <summary>
        /// 批量删除模型
        ///
        /// 批量删除模型（支持部分失败）。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchDeleteModelResponse> BatchDeleteModelAsync(BatchDeleteModelRequest batchDeleteModelRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(batchDeleteModelRequest.ProviderId, out var valueOfProviderId)) urlParam.Add("provider_id", valueOfProviderId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-providers/{provider_id}/models/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteModelRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<BatchDeleteModelResponse>(response);
        }

        public AsyncInvoker<BatchDeleteModelResponse> BatchDeleteModelAsyncInvoker(BatchDeleteModelRequest batchDeleteModelRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(batchDeleteModelRequest.ProviderId, out var valueOfProviderId)) urlParam.Add("provider_id", valueOfProviderId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-providers/{provider_id}/models/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteModelRequest);
            return new AsyncInvoker<BatchDeleteModelResponse>(this, "POST", request, JsonUtils.DeSerialize<BatchDeleteModelResponse>);
        }
        
        /// <summary>
        /// 查询模型列表
        ///
        /// 获取指定供应商下的模型列表，支持分页。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListModelsResponse> ListModelsAsync(ListModelsRequest listModelsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listModelsRequest.ProviderId, out var valueOfProviderId)) urlParam.Add("provider_id", valueOfProviderId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-providers/{provider_id}/models", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listModelsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListModelsResponse>(response);
        }

        public AsyncInvoker<ListModelsResponse> ListModelsAsyncInvoker(ListModelsRequest listModelsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listModelsRequest.ProviderId, out var valueOfProviderId)) urlParam.Add("provider_id", valueOfProviderId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-providers/{provider_id}/models", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listModelsRequest);
            return new AsyncInvoker<ListModelsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListModelsResponse>);
        }
        
        /// <summary>
        /// 查询模型详情
        ///
        /// 获取模型详情。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowModelResponse> ShowModelAsync(ShowModelRequest showModelRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showModelRequest.ProviderId, out var valueOfProviderId)) urlParam.Add("provider_id", valueOfProviderId);
            if (StringUtils.TryConvertToNonEmptyString(showModelRequest.ModelId, out var valueOfModelId)) urlParam.Add("model_id", valueOfModelId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-providers/{provider_id}/models/{model_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showModelRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowModelResponse>(response);
        }

        public AsyncInvoker<ShowModelResponse> ShowModelAsyncInvoker(ShowModelRequest showModelRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showModelRequest.ProviderId, out var valueOfProviderId)) urlParam.Add("provider_id", valueOfProviderId);
            if (StringUtils.TryConvertToNonEmptyString(showModelRequest.ModelId, out var valueOfModelId)) urlParam.Add("model_id", valueOfModelId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-providers/{provider_id}/models/{model_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showModelRequest);
            return new AsyncInvoker<ShowModelResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowModelResponse>);
        }
        
        /// <summary>
        /// 更新模型
        ///
        /// 更新模型信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateModelResponse> UpdateModelAsync(UpdateModelRequest updateModelRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateModelRequest.ProviderId, out var valueOfProviderId)) urlParam.Add("provider_id", valueOfProviderId);
            if (StringUtils.TryConvertToNonEmptyString(updateModelRequest.ModelId, out var valueOfModelId)) urlParam.Add("model_id", valueOfModelId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-providers/{provider_id}/models/{model_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateModelRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerialize<UpdateModelResponse>(response);
        }

        public AsyncInvoker<UpdateModelResponse> UpdateModelAsyncInvoker(UpdateModelRequest updateModelRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateModelRequest.ProviderId, out var valueOfProviderId)) urlParam.Add("provider_id", valueOfProviderId);
            if (StringUtils.TryConvertToNonEmptyString(updateModelRequest.ModelId, out var valueOfModelId)) urlParam.Add("model_id", valueOfModelId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-providers/{provider_id}/models/{model_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateModelRequest);
            return new AsyncInvoker<UpdateModelResponse>(this, "PUT", request, JsonUtils.DeSerialize<UpdateModelResponse>);
        }
        
        /// <summary>
        /// 查询租户的NAT映射配置项
        ///
        /// 查询租户的NAT映射配置项。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListNatMappingConfigsResponse> ListNatMappingConfigsAsync(ListNatMappingConfigsRequest listNatMappingConfigsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/nat-mapping-configs", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listNatMappingConfigsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListNatMappingConfigsResponse>(response);
        }

        public AsyncInvoker<ListNatMappingConfigsResponse> ListNatMappingConfigsAsyncInvoker(ListNatMappingConfigsRequest listNatMappingConfigsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/nat-mapping-configs", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listNatMappingConfigsRequest);
            return new AsyncInvoker<ListNatMappingConfigsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListNatMappingConfigsResponse>);
        }
        
        /// <summary>
        /// 修改租户的NAT映射配置项
        ///
        /// 修改租户的NAT映射配置项。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateNatMappingConfigsResponse> UpdateNatMappingConfigsAsync(UpdateNatMappingConfigsRequest updateNatMappingConfigsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/nat-mapping-configs", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateNatMappingConfigsRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerializeNull<UpdateNatMappingConfigsResponse>(response);
        }

        public AsyncInvoker<UpdateNatMappingConfigsResponse> UpdateNatMappingConfigsAsyncInvoker(UpdateNatMappingConfigsRequest updateNatMappingConfigsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/nat-mapping-configs", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateNatMappingConfigsRequest);
            return new AsyncInvoker<UpdateNatMappingConfigsResponse>(this, "PUT", request, JsonUtils.DeSerializeNull<UpdateNatMappingConfigsResponse>);
        }
        
        /// <summary>
        /// 开通桌面上网功能
        ///
        /// 开通桌面上网功能。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ApplyDesktopsInternetResponse> ApplyDesktopsInternetAsync(ApplyDesktopsInternetRequest applyDesktopsInternetRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/eips", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", applyDesktopsInternetRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ApplyDesktopsInternetResponse>(response);
        }

        public AsyncInvoker<ApplyDesktopsInternetResponse> ApplyDesktopsInternetAsyncInvoker(ApplyDesktopsInternetRequest applyDesktopsInternetRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/eips", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", applyDesktopsInternetRequest);
            return new AsyncInvoker<ApplyDesktopsInternetResponse>(this, "POST", request, JsonUtils.DeSerialize<ApplyDesktopsInternetResponse>);
        }
        
        /// <summary>
        /// 开通上网功能
        ///
        /// 开通上网功能。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ApplyInternetResponse> ApplyInternetAsync(ApplyInternetRequest applyInternetRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/internet", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", applyInternetRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<ApplyInternetResponse>(response);
        }

        public AsyncInvoker<ApplyInternetResponse> ApplyInternetAsyncInvoker(ApplyInternetRequest applyInternetRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/internet", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", applyInternetRequest);
            return new AsyncInvoker<ApplyInternetResponse>(this, "POST", request, JsonUtils.DeSerializeNull<ApplyInternetResponse>);
        }
        
        /// <summary>
        /// 创建云办公带宽
        ///
        /// 创建按需云办公带宽。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ApplySubnetBandwidthResponse> ApplySubnetBandwidthAsync(ApplySubnetBandwidthRequest applySubnetBandwidthRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/bandwidths", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", applySubnetBandwidthRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ApplySubnetBandwidthResponse>(response);
        }

        public AsyncInvoker<ApplySubnetBandwidthResponse> ApplySubnetBandwidthAsyncInvoker(ApplySubnetBandwidthRequest applySubnetBandwidthRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/bandwidths", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", applySubnetBandwidthRequest);
            return new AsyncInvoker<ApplySubnetBandwidthResponse>(this, "POST", request, JsonUtils.DeSerialize<ApplySubnetBandwidthResponse>);
        }
        
        /// <summary>
        /// 桌面绑定EIP
        ///
        /// 桌面绑定EIP。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<AssociateDesktopsEipResponse> AssociateDesktopsEipAsync(AssociateDesktopsEipRequest associateDesktopsEipRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/eips/binding", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", associateDesktopsEipRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<AssociateDesktopsEipResponse>(response);
        }

        public AsyncInvoker<AssociateDesktopsEipResponse> AssociateDesktopsEipAsyncInvoker(AssociateDesktopsEipRequest associateDesktopsEipRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/eips/binding", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", associateDesktopsEipRequest);
            return new AsyncInvoker<AssociateDesktopsEipResponse>(this, "POST", request, JsonUtils.DeSerializeNull<AssociateDesktopsEipResponse>);
        }
        
        /// <summary>
        /// 批量桌面解绑EIP
        ///
        /// 批量桌面解绑EIP。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchDisassociateDesktopsEipResponse> BatchDisassociateDesktopsEipAsync(BatchDisassociateDesktopsEipRequest batchDisassociateDesktopsEipRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/eips/unbinding", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDisassociateDesktopsEipRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<BatchDisassociateDesktopsEipResponse>(response);
        }

        public AsyncInvoker<BatchDisassociateDesktopsEipResponse> BatchDisassociateDesktopsEipAsyncInvoker(BatchDisassociateDesktopsEipRequest batchDisassociateDesktopsEipRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/eips/unbinding", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDisassociateDesktopsEipRequest);
            return new AsyncInvoker<BatchDisassociateDesktopsEipResponse>(this, "POST", request, JsonUtils.DeSerializeNull<BatchDisassociateDesktopsEipResponse>);
        }
        
        /// <summary>
        /// 校验租户冲突网段
        ///
        /// 该接口用于校验租户网段是否冲突,返回冲突网段列表
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CheckCidrResponse> CheckCidrAsync(CheckCidrRequest checkCidrRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/check-cidr", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", checkCidrRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CheckCidrResponse>(response);
        }

        public AsyncInvoker<CheckCidrResponse> CheckCidrAsyncInvoker(CheckCidrRequest checkCidrRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/check-cidr", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", checkCidrRequest);
            return new AsyncInvoker<CheckCidrResponse>(this, "POST", request, JsonUtils.DeSerialize<CheckCidrResponse>);
        }
        
        /// <summary>
        /// 删除云办公带宽
        ///
        /// 删除云办公带宽。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteSubnetBandwidthResponse> DeleteSubnetBandwidthAsync(DeleteSubnetBandwidthRequest deleteSubnetBandwidthRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteSubnetBandwidthRequest.BandwidthId, out var valueOfBandwidthId)) urlParam.Add("bandwidth_id", valueOfBandwidthId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/bandwidths/{bandwidth_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteSubnetBandwidthRequest);
            var response = await DoHttpRequestAsync("DELETE", request);
            return JsonUtils.DeSerialize<DeleteSubnetBandwidthResponse>(response);
        }

        public AsyncInvoker<DeleteSubnetBandwidthResponse> DeleteSubnetBandwidthAsyncInvoker(DeleteSubnetBandwidthRequest deleteSubnetBandwidthRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteSubnetBandwidthRequest.BandwidthId, out var valueOfBandwidthId)) urlParam.Add("bandwidth_id", valueOfBandwidthId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/bandwidths/{bandwidth_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteSubnetBandwidthRequest);
            return new AsyncInvoker<DeleteSubnetBandwidthResponse>(this, "DELETE", request, JsonUtils.DeSerialize<DeleteSubnetBandwidthResponse>);
        }
        
        /// <summary>
        /// 查询已绑定桌面和未绑定的EIP
        ///
        /// 查询已绑定桌面和未绑定的EIP。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListDesktopsEipsResponse> ListDesktopsEipsAsync(ListDesktopsEipsRequest listDesktopsEipsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/eips", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopsEipsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListDesktopsEipsResponse>(response);
        }

        public AsyncInvoker<ListDesktopsEipsResponse> ListDesktopsEipsAsyncInvoker(ListDesktopsEipsRequest listDesktopsEipsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/eips", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopsEipsRequest);
            return new AsyncInvoker<ListDesktopsEipsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListDesktopsEipsResponse>);
        }
        
        /// <summary>
        /// 查询上网功能
        ///
        /// 查询上网功能。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListInternetResponse> ListInternetAsync(ListInternetRequest listInternetRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/internet", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listInternetRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListInternetResponse>(response);
        }

        public AsyncInvoker<ListInternetResponse> ListInternetAsyncInvoker(ListInternetRequest listInternetRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/internet", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listInternetRequest);
            return new AsyncInvoker<ListInternetResponse>(this, "GET", request, JsonUtils.DeSerialize<ListInternetResponse>);
        }
        
        /// <summary>
        /// 查询NAT网关列表
        ///
        /// 查询NAT网关列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListNatGatewaysResponse> ListNatGatewaysAsync(ListNatGatewaysRequest listNatGatewaysRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/nat-gateways", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listNatGatewaysRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListNatGatewaysResponse>(response);
        }

        public AsyncInvoker<ListNatGatewaysResponse> ListNatGatewaysAsyncInvoker(ListNatGatewaysRequest listNatGatewaysRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/nat-gateways", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listNatGatewaysRequest);
            return new AsyncInvoker<ListNatGatewaysResponse>(this, "GET", request, JsonUtils.DeSerialize<ListNatGatewaysResponse>);
        }
        
        /// <summary>
        /// 查询端口列表
        ///
        /// 查询端口列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListPortsResponse> ListPortsAsync(ListPortsRequest listPortsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/ports", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listPortsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListPortsResponse>(response);
        }

        public AsyncInvoker<ListPortsResponse> ListPortsAsyncInvoker(ListPortsRequest listPortsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/ports", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listPortsRequest);
            return new AsyncInvoker<ListPortsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListPortsResponse>);
        }
        
        /// <summary>
        /// 查询安全组列表
        ///
        /// 该接口查询安全组列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListSecurityGroupsResponse> ListSecurityGroupsAsync(ListSecurityGroupsRequest listSecurityGroupsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/security-groups", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listSecurityGroupsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListSecurityGroupsResponse>(response);
        }

        public AsyncInvoker<ListSecurityGroupsResponse> ListSecurityGroupsAsyncInvoker(ListSecurityGroupsRequest listSecurityGroupsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/security-groups", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listSecurityGroupsRequest);
            return new AsyncInvoker<ListSecurityGroupsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListSecurityGroupsResponse>);
        }
        
        /// <summary>
        /// 查询云办公带宽列表
        ///
        /// 查询云办公带宽列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListSubnetBandwidthsResponse> ListSubnetBandwidthsAsync(ListSubnetBandwidthsRequest listSubnetBandwidthsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/bandwidths", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listSubnetBandwidthsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListSubnetBandwidthsResponse>(response);
        }

        public AsyncInvoker<ListSubnetBandwidthsResponse> ListSubnetBandwidthsAsyncInvoker(ListSubnetBandwidthsRequest listSubnetBandwidthsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/bandwidths", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listSubnetBandwidthsRequest);
            return new AsyncInvoker<ListSubnetBandwidthsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListSubnetBandwidthsResponse>);
        }
        
        /// <summary>
        /// 查询子网列表
        ///
        /// 查询子网列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListSubnetsResponse> ListSubnetsAsync(ListSubnetsRequest listSubnetsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/subnets", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listSubnetsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListSubnetsResponse>(response);
        }

        public AsyncInvoker<ListSubnetsResponse> ListSubnetsAsyncInvoker(ListSubnetsRequest listSubnetsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/subnets", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listSubnetsRequest);
            return new AsyncInvoker<ListSubnetsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListSubnetsResponse>);
        }
        
        /// <summary>
        /// 查询vpc
        ///
        /// 查询vpc。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListVpcInfoResponse> ListVpcInfoAsync(ListVpcInfoRequest listVpcInfoRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/vpcs", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listVpcInfoRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListVpcInfoResponse>(response);
        }

        public AsyncInvoker<ListVpcInfoResponse> ListVpcInfoAsyncInvoker(ListVpcInfoRequest listVpcInfoRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/vpcs", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listVpcInfoRequest);
            return new AsyncInvoker<ListVpcInfoResponse>(this, "GET", request, JsonUtils.DeSerialize<ListVpcInfoResponse>);
        }
        
        /// <summary>
        /// 查询云办公带宽的控制配置
        ///
        /// 查询云办公带宽的控制配置。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowSubnetBandwidthControlListResponse> ShowSubnetBandwidthControlListAsync(ShowSubnetBandwidthControlListRequest showSubnetBandwidthControlListRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showSubnetBandwidthControlListRequest.BandwidthId, out var valueOfBandwidthId)) urlParam.Add("bandwidth_id", valueOfBandwidthId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/bandwidths/{bandwidth_id}/control-list", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showSubnetBandwidthControlListRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowSubnetBandwidthControlListResponse>(response);
        }

        public AsyncInvoker<ShowSubnetBandwidthControlListResponse> ShowSubnetBandwidthControlListAsyncInvoker(ShowSubnetBandwidthControlListRequest showSubnetBandwidthControlListRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showSubnetBandwidthControlListRequest.BandwidthId, out var valueOfBandwidthId)) urlParam.Add("bandwidth_id", valueOfBandwidthId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/bandwidths/{bandwidth_id}/control-list", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showSubnetBandwidthControlListRequest);
            return new AsyncInvoker<ShowSubnetBandwidthControlListResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowSubnetBandwidthControlListResponse>);
        }
        
        /// <summary>
        /// 查询正在被使用的子网id列表
        ///
        /// 根据子网id列表查询正在被桌面使用的子网id，并且返回subnetId列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowUsingSubnetsResponse> ShowUsingSubnetsAsync(ShowUsingSubnetsRequest showUsingSubnetsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/subnets/using-subnets", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showUsingSubnetsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowUsingSubnetsResponse>(response);
        }

        public AsyncInvoker<ShowUsingSubnetsResponse> ShowUsingSubnetsAsyncInvoker(ShowUsingSubnetsRequest showUsingSubnetsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/subnets/using-subnets", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showUsingSubnetsRequest);
            return new AsyncInvoker<ShowUsingSubnetsResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowUsingSubnetsResponse>);
        }
        
        /// <summary>
        /// 修改云办公带宽
        ///
        /// 修改云办公带宽。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateSubnetBandwidthResponse> UpdateSubnetBandwidthAsync(UpdateSubnetBandwidthRequest updateSubnetBandwidthRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateSubnetBandwidthRequest.BandwidthId, out var valueOfBandwidthId)) urlParam.Add("bandwidth_id", valueOfBandwidthId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/bandwidths/{bandwidth_id}/update", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateSubnetBandwidthRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<UpdateSubnetBandwidthResponse>(response);
        }

        public AsyncInvoker<UpdateSubnetBandwidthResponse> UpdateSubnetBandwidthAsyncInvoker(UpdateSubnetBandwidthRequest updateSubnetBandwidthRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateSubnetBandwidthRequest.BandwidthId, out var valueOfBandwidthId)) urlParam.Add("bandwidth_id", valueOfBandwidthId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/bandwidths/{bandwidth_id}/update", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateSubnetBandwidthRequest);
            return new AsyncInvoker<UpdateSubnetBandwidthResponse>(this, "POST", request, JsonUtils.DeSerialize<UpdateSubnetBandwidthResponse>);
        }
        
        /// <summary>
        /// 修改云办公带宽的控制配置
        ///
        /// 修改云办公带宽的控制配置。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateSubnetBandwidthControlListResponse> UpdateSubnetBandwidthControlListAsync(UpdateSubnetBandwidthControlListRequest updateSubnetBandwidthControlListRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateSubnetBandwidthControlListRequest.BandwidthId, out var valueOfBandwidthId)) urlParam.Add("bandwidth_id", valueOfBandwidthId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/bandwidths/{bandwidth_id}/control-list", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateSubnetBandwidthControlListRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerializeNull<UpdateSubnetBandwidthControlListResponse>(response);
        }

        public AsyncInvoker<UpdateSubnetBandwidthControlListResponse> UpdateSubnetBandwidthControlListAsyncInvoker(UpdateSubnetBandwidthControlListRequest updateSubnetBandwidthControlListRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateSubnetBandwidthControlListRequest.BandwidthId, out var valueOfBandwidthId)) urlParam.Add("bandwidth_id", valueOfBandwidthId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/bandwidths/{bandwidth_id}/control-list", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateSubnetBandwidthControlListRequest);
            return new AsyncInvoker<UpdateSubnetBandwidthControlListResponse>(this, "PUT", request, JsonUtils.DeSerializeNull<UpdateSubnetBandwidthControlListResponse>);
        }
        
        /// <summary>
        /// 创建变更订单
        ///
        /// 变更规格、扩容磁盘。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateChangeOrderResponse> CreateChangeOrderAsync(CreateChangeOrderRequest createChangeOrderRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(createChangeOrderRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/periodic/{desktop_id}/change/order", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createChangeOrderRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreateChangeOrderResponse>(response);
        }

        public AsyncInvoker<CreateChangeOrderResponse> CreateChangeOrderAsyncInvoker(CreateChangeOrderRequest createChangeOrderRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(createChangeOrderRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/periodic/{desktop_id}/change/order", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createChangeOrderRequest);
            return new AsyncInvoker<CreateChangeOrderResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateChangeOrderResponse>);
        }
        
        /// <summary>
        /// 包周期桌面批量变更下单
        ///
        /// 包周期桌面批量变更下单。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateDesktopBatchOrderResponse> CreateDesktopBatchOrderAsync(CreateDesktopBatchOrderRequest createDesktopBatchOrderRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/periodic/change/batch-order", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createDesktopBatchOrderRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreateDesktopBatchOrderResponse>(response);
        }

        public AsyncInvoker<CreateDesktopBatchOrderResponse> CreateDesktopBatchOrderAsyncInvoker(CreateDesktopBatchOrderRequest createDesktopBatchOrderRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/periodic/change/batch-order", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createDesktopBatchOrderRequest);
            return new AsyncInvoker<CreateDesktopBatchOrderResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateDesktopBatchOrderResponse>);
        }
        
        /// <summary>
        /// 创建桌面订单
        ///
        /// 创建桌面订单。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateDesktopOrderResponse> CreateDesktopOrderAsync(CreateDesktopOrderRequest createDesktopOrderRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/orders/subscribe", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createDesktopOrderRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreateDesktopOrderResponse>(response);
        }

        public AsyncInvoker<CreateDesktopOrderResponse> CreateDesktopOrderAsyncInvoker(CreateDesktopOrderRequest createDesktopOrderRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/orders/subscribe", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createDesktopOrderRequest);
            return new AsyncInvoker<CreateDesktopOrderResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateDesktopOrderResponse>);
        }
        
        /// <summary>
        /// 包周期桌面池批量变更下单
        ///
        /// 包周期桌面池批量变更下单。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateDesktopPoolChangeOrderResponse> CreateDesktopPoolChangeOrderAsync(CreateDesktopPoolChangeOrderRequest createDesktopPoolChangeOrderRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pool/periodic/change/order", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createDesktopPoolChangeOrderRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreateDesktopPoolChangeOrderResponse>(response);
        }

        public AsyncInvoker<CreateDesktopPoolChangeOrderResponse> CreateDesktopPoolChangeOrderAsyncInvoker(CreateDesktopPoolChangeOrderRequest createDesktopPoolChangeOrderRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop-pool/periodic/change/order", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createDesktopPoolChangeOrderRequest);
            return new AsyncInvoker<CreateDesktopPoolChangeOrderResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateDesktopPoolChangeOrderResponse>);
        }
        
        /// <summary>
        /// 包周期下单
        ///
        /// 包周期资源（桌面、磁盘）下订单。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateOrderResponse> CreateOrderAsync(CreateOrderRequest createOrderRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/periodic/subscribe/order", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createOrderRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreateOrderResponse>(response);
        }

        public AsyncInvoker<CreateOrderResponse> CreateOrderAsyncInvoker(CreateOrderRequest createOrderRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/periodic/subscribe/order", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createOrderRequest);
            return new AsyncInvoker<CreateOrderResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateOrderResponse>);
        }
        
        /// <summary>
        /// 创建资源包订单
        ///
        /// 创建资源包订单。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateResourcePackagesOrderResponse> CreateResourcePackagesOrderAsync(CreateResourcePackagesOrderRequest createResourcePackagesOrderRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/resource-packages/order", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createResourcePackagesOrderRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreateResourcePackagesOrderResponse>(response);
        }

        public AsyncInvoker<CreateResourcePackagesOrderResponse> CreateResourcePackagesOrderAsyncInvoker(CreateResourcePackagesOrderRequest createResourcePackagesOrderRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/resource-packages/order", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createResourcePackagesOrderRequest);
            return new AsyncInvoker<CreateResourcePackagesOrderResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateResourcePackagesOrderResponse>);
        }
        
        /// <summary>
        /// 包周期云办公带宽变更下单
        ///
        /// 包周期云办公带宽变更下单。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateSubnetBandwidthChangeOrderResponse> CreateSubnetBandwidthChangeOrderAsync(CreateSubnetBandwidthChangeOrderRequest createSubnetBandwidthChangeOrderRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(createSubnetBandwidthChangeOrderRequest.BandwidthId, out var valueOfBandwidthId)) urlParam.Add("bandwidth_id", valueOfBandwidthId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/bandwidths/{bandwidth_id}/periodic/change/order", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createSubnetBandwidthChangeOrderRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreateSubnetBandwidthChangeOrderResponse>(response);
        }

        public AsyncInvoker<CreateSubnetBandwidthChangeOrderResponse> CreateSubnetBandwidthChangeOrderAsyncInvoker(CreateSubnetBandwidthChangeOrderRequest createSubnetBandwidthChangeOrderRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(createSubnetBandwidthChangeOrderRequest.BandwidthId, out var valueOfBandwidthId)) urlParam.Add("bandwidth_id", valueOfBandwidthId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/bandwidths/{bandwidth_id}/periodic/change/order", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createSubnetBandwidthChangeOrderRequest);
            return new AsyncInvoker<CreateSubnetBandwidthChangeOrderResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateSubnetBandwidthChangeOrderResponse>);
        }
        
        /// <summary>
        /// 新增OU信息
        ///
        /// 该接口用于创建OU。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<AddOuResponse> AddOuAsync(AddOuRequest addOuRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/ous", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", addOuRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<AddOuResponse>(response);
        }

        public AsyncInvoker<AddOuResponse> AddOuAsyncInvoker(AddOuRequest addOuRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/ous", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", addOuRequest);
            return new AsyncInvoker<AddOuResponse>(this, "POST", request, JsonUtils.DeSerialize<AddOuResponse>);
        }
        
        /// <summary>
        /// 删除OU信息
        ///
        /// 该接口用于删除OU信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteOuResponse> DeleteOuAsync(DeleteOuRequest deleteOuRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteOuRequest.OuId, out var valueOfOuId)) urlParam.Add("ou_id", valueOfOuId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/ous/{ou_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteOuRequest);
            var response = await DoHttpRequestAsync("DELETE", request);
            return JsonUtils.DeSerializeNull<DeleteOuResponse>(response);
        }

        public AsyncInvoker<DeleteOuResponse> DeleteOuAsyncInvoker(DeleteOuRequest deleteOuRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteOuRequest.OuId, out var valueOfOuId)) urlParam.Add("ou_id", valueOfOuId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/ous/{ou_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteOuRequest);
            return new AsyncInvoker<DeleteOuResponse>(this, "DELETE", request, JsonUtils.DeSerializeNull<DeleteOuResponse>);
        }
        
        /// <summary>
        /// 查询OU下用户信息
        ///
        /// 查询OU下用户信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListAdOuUsersResponse> ListAdOuUsersAsync(ListAdOuUsersRequest listAdOuUsersRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/ou-users", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAdOuUsersRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListAdOuUsersResponse>(response);
        }

        public AsyncInvoker<ListAdOuUsersResponse> ListAdOuUsersAsyncInvoker(ListAdOuUsersRequest listAdOuUsersRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/ou-users", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAdOuUsersRequest);
            return new AsyncInvoker<ListAdOuUsersResponse>(this, "GET", request, JsonUtils.DeSerialize<ListAdOuUsersResponse>);
        }
        
        /// <summary>
        /// 查询AD里的OU列表
        ///
        /// 查询AD里的OU列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListAdOusResponse> ListAdOusAsync(ListAdOusRequest listAdOusRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/ad-ous", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAdOusRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListAdOusResponse>(response);
        }

        public AsyncInvoker<ListAdOusResponse> ListAdOusAsyncInvoker(ListAdOusRequest listAdOusRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/ad-ous", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAdOusRequest);
            return new AsyncInvoker<ListAdOusResponse>(this, "GET", request, JsonUtils.DeSerialize<ListAdOusResponse>);
        }
        
        /// <summary>
        /// 查询OU列表
        ///
        /// 查询OU列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListOuDetailsResponse> ListOuDetailsAsync(ListOuDetailsRequest listOuDetailsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/ous", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listOuDetailsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListOuDetailsResponse>(response);
        }

        public AsyncInvoker<ListOuDetailsResponse> ListOuDetailsAsyncInvoker(ListOuDetailsRequest listOuDetailsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/ous", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listOuDetailsRequest);
            return new AsyncInvoker<ListOuDetailsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListOuDetailsResponse>);
        }
        
        /// <summary>
        /// 更新OU信息
        ///
        /// 更新OU信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateOuInfoResponse> UpdateOuInfoAsync(UpdateOuInfoRequest updateOuInfoRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateOuInfoRequest.OuId, out var valueOfOuId)) urlParam.Add("ou_id", valueOfOuId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/ous/{ou_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateOuInfoRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerializeNull<UpdateOuInfoResponse>(response);
        }

        public AsyncInvoker<UpdateOuInfoResponse> UpdateOuInfoAsyncInvoker(UpdateOuInfoRequest updateOuInfoRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateOuInfoRequest.OuId, out var valueOfOuId)) urlParam.Add("ou_id", valueOfOuId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/ous/{ou_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateOuInfoRequest);
            return new AsyncInvoker<UpdateOuInfoResponse>(this, "PUT", request, JsonUtils.DeSerializeNull<UpdateOuInfoResponse>);
        }
        
        /// <summary>
        /// 修改策略组应用对象
        ///
        /// 批量增加、删除应用对象到指定策略组。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchUpdateTargetOfPolicyGroupResponse> BatchUpdateTargetOfPolicyGroupAsync(BatchUpdateTargetOfPolicyGroupRequest batchUpdateTargetOfPolicyGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(batchUpdateTargetOfPolicyGroupRequest.PolicyGroupId, out var valueOfPolicyGroupId)) urlParam.Add("policy_group_id", valueOfPolicyGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/policy-groups/{policy_group_id}/targets", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchUpdateTargetOfPolicyGroupRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerializeNull<BatchUpdateTargetOfPolicyGroupResponse>(response);
        }

        public AsyncInvoker<BatchUpdateTargetOfPolicyGroupResponse> BatchUpdateTargetOfPolicyGroupAsyncInvoker(BatchUpdateTargetOfPolicyGroupRequest batchUpdateTargetOfPolicyGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(batchUpdateTargetOfPolicyGroupRequest.PolicyGroupId, out var valueOfPolicyGroupId)) urlParam.Add("policy_group_id", valueOfPolicyGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/policy-groups/{policy_group_id}/targets", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchUpdateTargetOfPolicyGroupRequest);
            return new AsyncInvoker<BatchUpdateTargetOfPolicyGroupResponse>(this, "PUT", request, JsonUtils.DeSerializeNull<BatchUpdateTargetOfPolicyGroupResponse>);
        }
        
        /// <summary>
        /// 新增策略组
        ///
        /// 新增策略组。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreatePolicyGroupResponse> CreatePolicyGroupAsync(CreatePolicyGroupRequest createPolicyGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/policy-groups", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createPolicyGroupRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreatePolicyGroupResponse>(response);
        }

        public AsyncInvoker<CreatePolicyGroupResponse> CreatePolicyGroupAsyncInvoker(CreatePolicyGroupRequest createPolicyGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/policy-groups", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createPolicyGroupRequest);
            return new AsyncInvoker<CreatePolicyGroupResponse>(this, "POST", request, JsonUtils.DeSerialize<CreatePolicyGroupResponse>);
        }
        
        /// <summary>
        /// 创建策略模板
        ///
        /// 创建策略模板。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreatePolicyTemplateResponse> CreatePolicyTemplateAsync(CreatePolicyTemplateRequest createPolicyTemplateRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/policy-groups/policy-template", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createPolicyTemplateRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreatePolicyTemplateResponse>(response);
        }

        public AsyncInvoker<CreatePolicyTemplateResponse> CreatePolicyTemplateAsyncInvoker(CreatePolicyTemplateRequest createPolicyTemplateRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/policy-groups/policy-template", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createPolicyTemplateRequest);
            return new AsyncInvoker<CreatePolicyTemplateResponse>(this, "POST", request, JsonUtils.DeSerialize<CreatePolicyTemplateResponse>);
        }
        
        /// <summary>
        /// 删除策略组
        ///
        /// 删除指定策略组，包含策略组对应的策略信息以及应用对象信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeletePolicyGroupResponse> DeletePolicyGroupAsync(DeletePolicyGroupRequest deletePolicyGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deletePolicyGroupRequest.PolicyGroupId, out var valueOfPolicyGroupId)) urlParam.Add("policy_group_id", valueOfPolicyGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/policy-groups/{policy_group_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deletePolicyGroupRequest);
            var response = await DoHttpRequestAsync("DELETE", request);
            return JsonUtils.DeSerializeNull<DeletePolicyGroupResponse>(response);
        }

        public AsyncInvoker<DeletePolicyGroupResponse> DeletePolicyGroupAsyncInvoker(DeletePolicyGroupRequest deletePolicyGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deletePolicyGroupRequest.PolicyGroupId, out var valueOfPolicyGroupId)) urlParam.Add("policy_group_id", valueOfPolicyGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/policy-groups/{policy_group_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deletePolicyGroupRequest);
            return new AsyncInvoker<DeletePolicyGroupResponse>(this, "DELETE", request, JsonUtils.DeSerializeNull<DeletePolicyGroupResponse>);
        }
        
        /// <summary>
        /// 导出策略组
        ///
        /// 导出xml文件形式的策略组。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExportPolicyGroupsResponse> ExportPolicyGroupsAsync(ExportPolicyGroupsRequest exportPolicyGroupsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/policy-groups/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportPolicyGroupsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<ExportPolicyGroupsResponse>(response);
        }

        public AsyncInvoker<ExportPolicyGroupsResponse> ExportPolicyGroupsAsyncInvoker(ExportPolicyGroupsRequest exportPolicyGroupsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/policy-groups/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportPolicyGroupsRequest);
            return new AsyncInvoker<ExportPolicyGroupsResponse>(this, "POST", request, JsonUtils.DeSerializeNull<ExportPolicyGroupsResponse>);
        }
        
        /// <summary>
        /// 导入策略组
        ///
        /// 以xml文件形式导入策略组。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ImportPolicyGroupsResponse> ImportPolicyGroupsAsync(ImportPolicyGroupsRequest importPolicyGroupsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/policy-groups/import", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "multipart/form-data", importPolicyGroupsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ImportPolicyGroupsResponse>(response);
        }

        public AsyncInvoker<ImportPolicyGroupsResponse> ImportPolicyGroupsAsyncInvoker(ImportPolicyGroupsRequest importPolicyGroupsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/policy-groups/import", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "multipart/form-data", importPolicyGroupsRequest);
            return new AsyncInvoker<ImportPolicyGroupsResponse>(this, "POST", request, JsonUtils.DeSerialize<ImportPolicyGroupsResponse>);
        }
        
        /// <summary>
        /// 查询初始策略项
        ///
        /// 查询初始策略项。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListOriginalPolicyInfoResponse> ListOriginalPolicyInfoAsync(ListOriginalPolicyInfoRequest listOriginalPolicyInfoRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/policy-groups/original-policies", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listOriginalPolicyInfoRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListOriginalPolicyInfoResponse>(response);
        }

        public AsyncInvoker<ListOriginalPolicyInfoResponse> ListOriginalPolicyInfoAsyncInvoker(ListOriginalPolicyInfoRequest listOriginalPolicyInfoRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/policy-groups/original-policies", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listOriginalPolicyInfoRequest);
            return new AsyncInvoker<ListOriginalPolicyInfoResponse>(this, "GET", request, JsonUtils.DeSerialize<ListOriginalPolicyInfoResponse>);
        }
        
        /// <summary>
        /// 查询策略组中的策略项
        ///
        /// 查询指定策略组内的策略项。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListPoliciesOfPolicyGroupResponse> ListPoliciesOfPolicyGroupAsync(ListPoliciesOfPolicyGroupRequest listPoliciesOfPolicyGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listPoliciesOfPolicyGroupRequest.PolicyGroupId, out var valueOfPolicyGroupId)) urlParam.Add("policy_group_id", valueOfPolicyGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/policy-groups/{policy_group_id}/policies", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listPoliciesOfPolicyGroupRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListPoliciesOfPolicyGroupResponse>(response);
        }

        public AsyncInvoker<ListPoliciesOfPolicyGroupResponse> ListPoliciesOfPolicyGroupAsyncInvoker(ListPoliciesOfPolicyGroupRequest listPoliciesOfPolicyGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listPoliciesOfPolicyGroupRequest.PolicyGroupId, out var valueOfPolicyGroupId)) urlParam.Add("policy_group_id", valueOfPolicyGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/policy-groups/{policy_group_id}/policies", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listPoliciesOfPolicyGroupRequest);
            return new AsyncInvoker<ListPoliciesOfPolicyGroupResponse>(this, "GET", request, JsonUtils.DeSerialize<ListPoliciesOfPolicyGroupResponse>);
        }
        
        /// <summary>
        /// 查询策略组
        ///
        /// 根据策略组ID查询策略组详细信息，包含策略信息以及应用对象信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListPolicyDetailInfoByIdResponse> ListPolicyDetailInfoByIdAsync(ListPolicyDetailInfoByIdRequest listPolicyDetailInfoByIdRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listPolicyDetailInfoByIdRequest.PolicyGroupId, out var valueOfPolicyGroupId)) urlParam.Add("policy_group_id", valueOfPolicyGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/policy-groups/{policy_group_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listPolicyDetailInfoByIdRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListPolicyDetailInfoByIdResponse>(response);
        }

        public AsyncInvoker<ListPolicyDetailInfoByIdResponse> ListPolicyDetailInfoByIdAsyncInvoker(ListPolicyDetailInfoByIdRequest listPolicyDetailInfoByIdRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listPolicyDetailInfoByIdRequest.PolicyGroupId, out var valueOfPolicyGroupId)) urlParam.Add("policy_group_id", valueOfPolicyGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/policy-groups/{policy_group_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listPolicyDetailInfoByIdRequest);
            return new AsyncInvoker<ListPolicyDetailInfoByIdResponse>(this, "GET", request, JsonUtils.DeSerialize<ListPolicyDetailInfoByIdResponse>);
        }
        
        /// <summary>
        /// 查询策略组列表
        ///
        /// 查询策略组概要信息列表，不包含策略信息以及应用对象信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListPolicyGroupResponse> ListPolicyGroupAsync(ListPolicyGroupRequest listPolicyGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/policy-groups", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listPolicyGroupRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListPolicyGroupResponse>(response);
        }

        public AsyncInvoker<ListPolicyGroupResponse> ListPolicyGroupAsyncInvoker(ListPolicyGroupRequest listPolicyGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/policy-groups", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listPolicyGroupRequest);
            return new AsyncInvoker<ListPolicyGroupResponse>(this, "GET", request, JsonUtils.DeSerialize<ListPolicyGroupResponse>);
        }
        
        /// <summary>
        /// 查询策略组详情列表
        ///
        /// 包含策略信息以及应用对象的信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListPolicyGroupInfoResponse> ListPolicyGroupInfoAsync(ListPolicyGroupInfoRequest listPolicyGroupInfoRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/policy-groups/detail", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listPolicyGroupInfoRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListPolicyGroupInfoResponse>(response);
        }

        public AsyncInvoker<ListPolicyGroupInfoResponse> ListPolicyGroupInfoAsyncInvoker(ListPolicyGroupInfoRequest listPolicyGroupInfoRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/policy-groups/detail", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listPolicyGroupInfoRequest);
            return new AsyncInvoker<ListPolicyGroupInfoResponse>(this, "GET", request, JsonUtils.DeSerialize<ListPolicyGroupInfoResponse>);
        }
        
        /// <summary>
        /// 查询策略组应用对象
        ///
        /// 查询指定策略组所应用的对象。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListTargetOfPolicyGroupResponse> ListTargetOfPolicyGroupAsync(ListTargetOfPolicyGroupRequest listTargetOfPolicyGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listTargetOfPolicyGroupRequest.PolicyGroupId, out var valueOfPolicyGroupId)) urlParam.Add("policy_group_id", valueOfPolicyGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/policy-groups/{policy_group_id}/targets", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listTargetOfPolicyGroupRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListTargetOfPolicyGroupResponse>(response);
        }

        public AsyncInvoker<ListTargetOfPolicyGroupResponse> ListTargetOfPolicyGroupAsyncInvoker(ListTargetOfPolicyGroupRequest listTargetOfPolicyGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listTargetOfPolicyGroupRequest.PolicyGroupId, out var valueOfPolicyGroupId)) urlParam.Add("policy_group_id", valueOfPolicyGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/policy-groups/{policy_group_id}/targets", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listTargetOfPolicyGroupRequest);
            return new AsyncInvoker<ListTargetOfPolicyGroupResponse>(this, "GET", request, JsonUtils.DeSerialize<ListTargetOfPolicyGroupResponse>);
        }
        
        /// <summary>
        /// 修改策略组中的策略项
        ///
        /// 修改一个策略组的部分或者所有策略项。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdatePoliciesOfPolicyGroupResponse> UpdatePoliciesOfPolicyGroupAsync(UpdatePoliciesOfPolicyGroupRequest updatePoliciesOfPolicyGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updatePoliciesOfPolicyGroupRequest.PolicyGroupId, out var valueOfPolicyGroupId)) urlParam.Add("policy_group_id", valueOfPolicyGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/policy-groups/{policy_group_id}/policies", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updatePoliciesOfPolicyGroupRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerialize<UpdatePoliciesOfPolicyGroupResponse>(response);
        }

        public AsyncInvoker<UpdatePoliciesOfPolicyGroupResponse> UpdatePoliciesOfPolicyGroupAsyncInvoker(UpdatePoliciesOfPolicyGroupRequest updatePoliciesOfPolicyGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updatePoliciesOfPolicyGroupRequest.PolicyGroupId, out var valueOfPolicyGroupId)) urlParam.Add("policy_group_id", valueOfPolicyGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/policy-groups/{policy_group_id}/policies", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updatePoliciesOfPolicyGroupRequest);
            return new AsyncInvoker<UpdatePoliciesOfPolicyGroupResponse>(this, "PUT", request, JsonUtils.DeSerialize<UpdatePoliciesOfPolicyGroupResponse>);
        }
        
        /// <summary>
        /// 修改策略组
        ///
        /// 修改指定策略组的信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdatePolicyGroupResponse> UpdatePolicyGroupAsync(UpdatePolicyGroupRequest updatePolicyGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updatePolicyGroupRequest.PolicyGroupId, out var valueOfPolicyGroupId)) urlParam.Add("policy_group_id", valueOfPolicyGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/policy-groups/{policy_group_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updatePolicyGroupRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerialize<UpdatePolicyGroupResponse>(response);
        }

        public AsyncInvoker<UpdatePolicyGroupResponse> UpdatePolicyGroupAsyncInvoker(UpdatePolicyGroupRequest updatePolicyGroupRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updatePolicyGroupRequest.PolicyGroupId, out var valueOfPolicyGroupId)) urlParam.Add("policy_group_id", valueOfPolicyGroupId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/policy-groups/{policy_group_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updatePolicyGroupRequest);
            return new AsyncInvoker<UpdatePolicyGroupResponse>(this, "PUT", request, JsonUtils.DeSerialize<UpdatePolicyGroupResponse>);
        }
        
        /// <summary>
        /// 查询可订购小时包类型
        ///
        /// 该接口用于查询可订购小时包类型。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListHourPackagesTypeResponse> ListHourPackagesTypeAsync(ListHourPackagesTypeRequest listHourPackagesTypeRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/products/hour-packages", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listHourPackagesTypeRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListHourPackagesTypeResponse>(response);
        }

        public AsyncInvoker<ListHourPackagesTypeResponse> ListHourPackagesTypeAsyncInvoker(ListHourPackagesTypeRequest listHourPackagesTypeRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/products/hour-packages", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listHourPackagesTypeRequest);
            return new AsyncInvoker<ListHourPackagesTypeResponse>(this, "GET", request, JsonUtils.DeSerialize<ListHourPackagesTypeResponse>);
        }
        
        /// <summary>
        /// 查询产品套餐列表
        ///
        /// 该接口用于查询云桌面支持的产品套餐列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListProductsResponse> ListProductsAsync(ListProductsRequest listProductsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/products", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listProductsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListProductsResponse>(response);
        }

        public AsyncInvoker<ListProductsResponse> ListProductsAsyncInvoker(ListProductsRequest listProductsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/products", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listProductsRequest);
            return new AsyncInvoker<ListProductsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListProductsResponse>);
        }
        
        /// <summary>
        /// 查询按需资源包列表
        ///
        /// 该接口用于查询按需资源包列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListResourcePackagesResponse> ListResourcePackagesAsync(ListResourcePackagesRequest listResourcePackagesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/products/resource-packages", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listResourcePackagesRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListResourcePackagesResponse>(response);
        }

        public AsyncInvoker<ListResourcePackagesResponse> ListResourcePackagesAsyncInvoker(ListResourcePackagesRequest listResourcePackagesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/products/resource-packages", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listResourcePackagesRequest);
            return new AsyncInvoker<ListResourcePackagesResponse>(this, "GET", request, JsonUtils.DeSerialize<ListResourcePackagesResponse>);
        }
        
        /// <summary>
        /// 查询协同套餐列表
        ///
        /// 该接口用于查询协同套餐列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListSharerProductsResponse> ListSharerProductsAsync(ListSharerProductsRequest listSharerProductsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/products/sharer", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listSharerProductsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListSharerProductsResponse>(response);
        }

        public AsyncInvoker<ListSharerProductsResponse> ListSharerProductsAsyncInvoker(ListSharerProductsRequest listSharerProductsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/products/sharer", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listSharerProductsRequest);
            return new AsyncInvoker<ListSharerProductsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListSharerProductsResponse>);
        }
        
        /// <summary>
        /// 查询租户功能状态
        ///
        /// 查询租户功能状态。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListTenantProfilesResponse> ListTenantProfilesAsync(ListTenantProfilesRequest listTenantProfilesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/profiles", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listTenantProfilesRequest);
            var response = await DoHttpRequestAsync("GET", request);
            var listTenantProfilesResponse = JsonUtils.DeSerializeNull<ListTenantProfilesResponse>(response);
            listTenantProfilesResponse.Body = JsonUtils.DeSerializeMap<string, bool?>(response);
            return listTenantProfilesResponse;
        }

        public AsyncInvoker<ListTenantProfilesResponse> ListTenantProfilesAsyncInvoker(ListTenantProfilesRequest listTenantProfilesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/profiles", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listTenantProfilesRequest);
            return new AsyncInvoker<ListTenantProfilesResponse>(this, "GET", request, response =>
            {
                var listTenantProfilesResponse = JsonUtils.DeSerializeNull<ListTenantProfilesResponse>(response);
                listTenantProfilesResponse.Body = JsonUtils.DeSerializeMap<string, bool?>(response);
                return listTenantProfilesResponse;
            });
        }
        
        /// <summary>
        /// 启禁用租户功能
        ///
        /// 启禁用租户功能。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateTenantProfileResponse> UpdateTenantProfileAsync(UpdateTenantProfileRequest updateTenantProfileRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/profiles", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateTenantProfileRequest);
            var response = await DoHttpRequestAsync("PATCH", request);
            return JsonUtils.DeSerializeNull<UpdateTenantProfileResponse>(response);
        }

        public AsyncInvoker<UpdateTenantProfileResponse> UpdateTenantProfileAsyncInvoker(UpdateTenantProfileRequest updateTenantProfileRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v1/{project_id}/app-center/profiles", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateTenantProfileRequest);
            return new AsyncInvoker<UpdateTenantProfileResponse>(this, "PATCH", request, JsonUtils.DeSerializeNull<UpdateTenantProfileResponse>);
        }
        
        /// <summary>
        /// 新增供应商配置
        ///
        /// 创建供应商，支持同时批量创建关联的模型。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateProviderResponse> CreateProviderAsync(CreateProviderRequest createProviderRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-providers", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createProviderRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreateProviderResponse>(response);
        }

        public AsyncInvoker<CreateProviderResponse> CreateProviderAsyncInvoker(CreateProviderRequest createProviderRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-providers", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createProviderRequest);
            return new AsyncInvoker<CreateProviderResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateProviderResponse>);
        }
        
        /// <summary>
        /// 删除供应商配置
        ///
        /// 删除供应商。删除成功后自动删除下属所有模型记录；触发模型重新下发事件。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteProviderResponse> DeleteProviderAsync(DeleteProviderRequest deleteProviderRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteProviderRequest.ProviderId, out var valueOfProviderId)) urlParam.Add("provider_id", valueOfProviderId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-providers/{provider_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteProviderRequest);
            var response = await DoHttpRequestAsync("DELETE", request);
            return JsonUtils.DeSerializeNull<DeleteProviderResponse>(response);
        }

        public AsyncInvoker<DeleteProviderResponse> DeleteProviderAsyncInvoker(DeleteProviderRequest deleteProviderRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteProviderRequest.ProviderId, out var valueOfProviderId)) urlParam.Add("provider_id", valueOfProviderId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-providers/{provider_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteProviderRequest);
            return new AsyncInvoker<DeleteProviderResponse>(this, "DELETE", request, JsonUtils.DeSerializeNull<DeleteProviderResponse>);
        }
        
        /// <summary>
        /// 查询供应商模板列表
        ///
        /// 获取内置供应商模板列表（hw_maas、deepseek）。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListProviderTemplatesResponse> ListProviderTemplatesAsync(ListProviderTemplatesRequest listProviderTemplatesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-provider-templates", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listProviderTemplatesRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListProviderTemplatesResponse>(response);
        }

        public AsyncInvoker<ListProviderTemplatesResponse> ListProviderTemplatesAsyncInvoker(ListProviderTemplatesRequest listProviderTemplatesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-provider-templates", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listProviderTemplatesRequest);
            return new AsyncInvoker<ListProviderTemplatesResponse>(this, "GET", request, JsonUtils.DeSerialize<ListProviderTemplatesResponse>);
        }
        
        /// <summary>
        /// 查询供应商配置列表
        ///
        /// 获取供应商列表，支持分页和多维度筛选。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListProvidersResponse> ListProvidersAsync(ListProvidersRequest listProvidersRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-providers", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listProvidersRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListProvidersResponse>(response);
        }

        public AsyncInvoker<ListProvidersResponse> ListProvidersAsyncInvoker(ListProvidersRequest listProvidersRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-providers", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listProvidersRequest);
            return new AsyncInvoker<ListProvidersResponse>(this, "GET", request, JsonUtils.DeSerialize<ListProvidersResponse>);
        }
        
        /// <summary>
        /// 查询供应商远程模型列表
        ///
        /// 根据供应商配置查询第三方平台的可用模型列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListRemoteProviderModelsResponse> ListRemoteProviderModelsAsync(ListRemoteProviderModelsRequest listRemoteProviderModelsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-providers/remote-models/query", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listRemoteProviderModelsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ListRemoteProviderModelsResponse>(response);
        }

        public AsyncInvoker<ListRemoteProviderModelsResponse> ListRemoteProviderModelsAsyncInvoker(ListRemoteProviderModelsRequest listRemoteProviderModelsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-providers/remote-models/query", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listRemoteProviderModelsRequest);
            return new AsyncInvoker<ListRemoteProviderModelsResponse>(this, "POST", request, JsonUtils.DeSerialize<ListRemoteProviderModelsResponse>);
        }
        
        /// <summary>
        /// 查询供应商详情
        ///
        /// 获取供应商详情，包含关联的分组列表和下属模型列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowProviderResponse> ShowProviderAsync(ShowProviderRequest showProviderRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showProviderRequest.ProviderId, out var valueOfProviderId)) urlParam.Add("provider_id", valueOfProviderId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-providers/{provider_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showProviderRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowProviderResponse>(response);
        }

        public AsyncInvoker<ShowProviderResponse> ShowProviderAsyncInvoker(ShowProviderRequest showProviderRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showProviderRequest.ProviderId, out var valueOfProviderId)) urlParam.Add("provider_id", valueOfProviderId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-providers/{provider_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showProviderRequest);
            return new AsyncInvoker<ShowProviderResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowProviderResponse>);
        }
        
        /// <summary>
        /// 更新供应商配置
        ///
        /// 更新供应商信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateProviderResponse> UpdateProviderAsync(UpdateProviderRequest updateProviderRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateProviderRequest.ProviderId, out var valueOfProviderId)) urlParam.Add("provider_id", valueOfProviderId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-providers/{provider_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateProviderRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerialize<UpdateProviderResponse>(response);
        }

        public AsyncInvoker<UpdateProviderResponse> UpdateProviderAsyncInvoker(UpdateProviderRequest updateProviderRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateProviderRequest.ProviderId, out var valueOfProviderId)) urlParam.Add("provider_id", valueOfProviderId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-providers/{provider_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateProviderRequest);
            return new AsyncInvoker<UpdateProviderResponse>(this, "PUT", request, JsonUtils.DeSerialize<UpdateProviderResponse>);
        }
        
        /// <summary>
        /// 验证供应商配置
        ///
        /// 验证供应商连通性和 API Key 有效性。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<VerifyProviderResponse> VerifyProviderAsync(VerifyProviderRequest verifyProviderRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-providers/verify", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", verifyProviderRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<VerifyProviderResponse>(response);
        }

        public AsyncInvoker<VerifyProviderResponse> VerifyProviderAsyncInvoker(VerifyProviderRequest verifyProviderRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/model-providers/verify", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", verifyProviderRequest);
            return new AsyncInvoker<VerifyProviderResponse>(this, "POST", request, JsonUtils.DeSerialize<VerifyProviderResponse>);
        }
        
        /// <summary>
        /// 查询租户单个站点配额详情
        ///
        /// 查询租户单个站点配额详情。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowQuotaDetailsResponse> ShowQuotaDetailsAsync(ShowQuotaDetailsRequest showQuotaDetailsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/quotas/detail", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showQuotaDetailsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowQuotaDetailsResponse>(response);
        }

        public AsyncInvoker<ShowQuotaDetailsResponse> ShowQuotaDetailsAsyncInvoker(ShowQuotaDetailsRequest showQuotaDetailsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/quotas/detail", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showQuotaDetailsRequest);
            return new AsyncInvoker<ShowQuotaDetailsResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowQuotaDetailsResponse>);
        }
        
        /// <summary>
        /// 查询租户配额
        ///
        /// Console Framework和WKSDesktopManager调用该接口查询租户配额。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowQuotasResponse> ShowQuotasAsync(ShowQuotasRequest showQuotasRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/quotas", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showQuotasRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowQuotasResponse>(response);
        }

        public AsyncInvoker<ShowQuotasResponse> ShowQuotasAsyncInvoker(ShowQuotasRequest showQuotasRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/quotas", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showQuotasRequest);
            return new AsyncInvoker<ShowQuotasResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowQuotasResponse>);
        }
        
        /// <summary>
        /// 批量删除定时任务
        ///
        /// 批量删除定时任务。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchDeleteScheduledTasksResponse> BatchDeleteScheduledTasksAsync(BatchDeleteScheduledTasksRequest batchDeleteScheduledTasksRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scheduled-tasks/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteScheduledTasksRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<BatchDeleteScheduledTasksResponse>(response);
        }

        public AsyncInvoker<BatchDeleteScheduledTasksResponse> BatchDeleteScheduledTasksAsyncInvoker(BatchDeleteScheduledTasksRequest batchDeleteScheduledTasksRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scheduled-tasks/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteScheduledTasksRequest);
            return new AsyncInvoker<BatchDeleteScheduledTasksResponse>(this, "POST", request, JsonUtils.DeSerializeNull<BatchDeleteScheduledTasksResponse>);
        }
        
        /// <summary>
        /// 创建定时任务
        ///
        /// 创建定时任务。
        /// 注:需通过开通委托功能接口先对云服务进行授权才可以使用该功能
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateScheduledTasksResponse> CreateScheduledTasksAsync(CreateScheduledTasksRequest createScheduledTasksRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scheduled-tasks", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createScheduledTasksRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreateScheduledTasksResponse>(response);
        }

        public AsyncInvoker<CreateScheduledTasksResponse> CreateScheduledTasksAsyncInvoker(CreateScheduledTasksRequest createScheduledTasksRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scheduled-tasks", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createScheduledTasksRequest);
            return new AsyncInvoker<CreateScheduledTasksResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateScheduledTasksResponse>);
        }
        
        /// <summary>
        /// 删除定时任务
        ///
        /// 删除定时任务。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteScheduledTasksResponse> DeleteScheduledTasksAsync(DeleteScheduledTasksRequest deleteScheduledTasksRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteScheduledTasksRequest.TaskId, out var valueOfTaskId)) urlParam.Add("task_id", valueOfTaskId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scheduled-tasks/{task_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteScheduledTasksRequest);
            var response = await DoHttpRequestAsync("DELETE", request);
            return JsonUtils.DeSerializeNull<DeleteScheduledTasksResponse>(response);
        }

        public AsyncInvoker<DeleteScheduledTasksResponse> DeleteScheduledTasksAsyncInvoker(DeleteScheduledTasksRequest deleteScheduledTasksRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteScheduledTasksRequest.TaskId, out var valueOfTaskId)) urlParam.Add("task_id", valueOfTaskId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scheduled-tasks/{task_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteScheduledTasksRequest);
            return new AsyncInvoker<DeleteScheduledTasksResponse>(this, "DELETE", request, JsonUtils.DeSerializeNull<DeleteScheduledTasksResponse>);
        }
        
        /// <summary>
        /// 导出定时任务记录及执行详情
        ///
        /// 导出定时任务记录及执行详情。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExportScheduledTasksRecordsResponse> ExportScheduledTasksRecordsAsync(ExportScheduledTasksRecordsRequest exportScheduledTasksRecordsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(exportScheduledTasksRecordsRequest.TaskId, out var valueOfTaskId)) urlParam.Add("task_id", valueOfTaskId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scheduled-tasks/{task_id}/records/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportScheduledTasksRecordsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<ExportScheduledTasksRecordsResponse>(response);
        }

        public AsyncInvoker<ExportScheduledTasksRecordsResponse> ExportScheduledTasksRecordsAsyncInvoker(ExportScheduledTasksRecordsRequest exportScheduledTasksRecordsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(exportScheduledTasksRecordsRequest.TaskId, out var valueOfTaskId)) urlParam.Add("task_id", valueOfTaskId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scheduled-tasks/{task_id}/records/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportScheduledTasksRecordsRequest);
            return new AsyncInvoker<ExportScheduledTasksRecordsResponse>(this, "POST", request, JsonUtils.DeSerializeNull<ExportScheduledTasksRecordsResponse>);
        }
        
        /// <summary>
        /// 未来执行的具体时间列表
        ///
        /// 未来执行的具体时间列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListFutureExecutionsResponse> ListFutureExecutionsAsync(ListFutureExecutionsRequest listFutureExecutionsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scheduled-tasks/future-executions", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listFutureExecutionsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ListFutureExecutionsResponse>(response);
        }

        public AsyncInvoker<ListFutureExecutionsResponse> ListFutureExecutionsAsyncInvoker(ListFutureExecutionsRequest listFutureExecutionsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scheduled-tasks/future-executions", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listFutureExecutionsRequest);
            return new AsyncInvoker<ListFutureExecutionsResponse>(this, "POST", request, JsonUtils.DeSerialize<ListFutureExecutionsResponse>);
        }
        
        /// <summary>
        /// 查询生命周期类型配置
        ///
        /// 根据type查询Apollo配置项life.cycle.type.action，获取对应的配置信息。不传type时返回所有配置项。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListLifeCycleTypeConfigurationsResponse> ListLifeCycleTypeConfigurationsAsync(ListLifeCycleTypeConfigurationsRequest listLifeCycleTypeConfigurationsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scheduled-tasks/life-cycle-type/configurations", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listLifeCycleTypeConfigurationsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            var listLifeCycleTypeConfigurationsResponse = JsonUtils.DeSerializeNull<ListLifeCycleTypeConfigurationsResponse>(response);
            listLifeCycleTypeConfigurationsResponse.Body = JsonUtils.DeSerializeMap<string, LifeCycleTypeConfigRsp>(response);
            return listLifeCycleTypeConfigurationsResponse;
        }

        public AsyncInvoker<ListLifeCycleTypeConfigurationsResponse> ListLifeCycleTypeConfigurationsAsyncInvoker(ListLifeCycleTypeConfigurationsRequest listLifeCycleTypeConfigurationsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scheduled-tasks/life-cycle-type/configurations", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listLifeCycleTypeConfigurationsRequest);
            return new AsyncInvoker<ListLifeCycleTypeConfigurationsResponse>(this, "GET", request, response =>
            {
                var listLifeCycleTypeConfigurationsResponse = JsonUtils.DeSerializeNull<ListLifeCycleTypeConfigurationsResponse>(response);
                listLifeCycleTypeConfigurationsResponse.Body = JsonUtils.DeSerializeMap<string, LifeCycleTypeConfigRsp>(response);
                return listLifeCycleTypeConfigurationsResponse;
            });
        }
        
        /// <summary>
        /// 查询定时任务列表
        ///
        /// 查询定时任务列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListScheduledTasksResponse> ListScheduledTasksAsync(ListScheduledTasksRequest listScheduledTasksRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scheduled-tasks", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listScheduledTasksRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListScheduledTasksResponse>(response);
        }

        public AsyncInvoker<ListScheduledTasksResponse> ListScheduledTasksAsyncInvoker(ListScheduledTasksRequest listScheduledTasksRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scheduled-tasks", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listScheduledTasksRequest);
            return new AsyncInvoker<ListScheduledTasksResponse>(this, "GET", request, JsonUtils.DeSerialize<ListScheduledTasksResponse>);
        }
        
        /// <summary>
        /// 查询定时任务执行记录
        ///
        /// 查询定时任务执行记录。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListScheduledTasksRecordsResponse> ListScheduledTasksRecordsAsync(ListScheduledTasksRecordsRequest listScheduledTasksRecordsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listScheduledTasksRecordsRequest.TaskId, out var valueOfTaskId)) urlParam.Add("task_id", valueOfTaskId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scheduled-tasks/{task_id}/records", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listScheduledTasksRecordsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListScheduledTasksRecordsResponse>(response);
        }

        public AsyncInvoker<ListScheduledTasksRecordsResponse> ListScheduledTasksRecordsAsyncInvoker(ListScheduledTasksRecordsRequest listScheduledTasksRecordsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listScheduledTasksRecordsRequest.TaskId, out var valueOfTaskId)) urlParam.Add("task_id", valueOfTaskId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scheduled-tasks/{task_id}/records", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listScheduledTasksRecordsRequest);
            return new AsyncInvoker<ListScheduledTasksRecordsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListScheduledTasksRecordsResponse>);
        }
        
        /// <summary>
        /// 查询定时任务执行记录详情
        ///
        /// 查询定时任务执行记录详情。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListScheduledTasksRecordsDetailsResponse> ListScheduledTasksRecordsDetailsAsync(ListScheduledTasksRecordsDetailsRequest listScheduledTasksRecordsDetailsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listScheduledTasksRecordsDetailsRequest.TaskId, out var valueOfTaskId)) urlParam.Add("task_id", valueOfTaskId);
            if (StringUtils.TryConvertToNonEmptyString(listScheduledTasksRecordsDetailsRequest.RecordId, out var valueOfRecordId)) urlParam.Add("record_id", valueOfRecordId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scheduled-tasks/{task_id}/records/{record_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listScheduledTasksRecordsDetailsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListScheduledTasksRecordsDetailsResponse>(response);
        }

        public AsyncInvoker<ListScheduledTasksRecordsDetailsResponse> ListScheduledTasksRecordsDetailsAsyncInvoker(ListScheduledTasksRecordsDetailsRequest listScheduledTasksRecordsDetailsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listScheduledTasksRecordsDetailsRequest.TaskId, out var valueOfTaskId)) urlParam.Add("task_id", valueOfTaskId);
            if (StringUtils.TryConvertToNonEmptyString(listScheduledTasksRecordsDetailsRequest.RecordId, out var valueOfRecordId)) urlParam.Add("record_id", valueOfRecordId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scheduled-tasks/{task_id}/records/{record_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listScheduledTasksRecordsDetailsRequest);
            return new AsyncInvoker<ListScheduledTasksRecordsDetailsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListScheduledTasksRecordsDetailsResponse>);
        }
        
        /// <summary>
        /// 获取时区配置
        ///
        /// 获取时区配置。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListTimeZonesResponse> ListTimeZonesAsync(ListTimeZonesRequest listTimeZonesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/common/timezones", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listTimeZonesRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListTimeZonesResponse>(response);
        }

        public AsyncInvoker<ListTimeZonesResponse> ListTimeZonesAsyncInvoker(ListTimeZonesRequest listTimeZonesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/common/timezones", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listTimeZonesRequest);
            return new AsyncInvoker<ListTimeZonesResponse>(this, "GET", request, JsonUtils.DeSerialize<ListTimeZonesResponse>);
        }
        
        /// <summary>
        /// 查询定时任务详情
        ///
        /// 查询定时任务详情。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowScheduledTasksResponse> ShowScheduledTasksAsync(ShowScheduledTasksRequest showScheduledTasksRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showScheduledTasksRequest.TaskId, out var valueOfTaskId)) urlParam.Add("task_id", valueOfTaskId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scheduled-tasks/{task_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showScheduledTasksRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowScheduledTasksResponse>(response);
        }

        public AsyncInvoker<ShowScheduledTasksResponse> ShowScheduledTasksAsyncInvoker(ShowScheduledTasksRequest showScheduledTasksRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showScheduledTasksRequest.TaskId, out var valueOfTaskId)) urlParam.Add("task_id", valueOfTaskId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scheduled-tasks/{task_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showScheduledTasksRequest);
            return new AsyncInvoker<ShowScheduledTasksResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowScheduledTasksResponse>);
        }
        
        /// <summary>
        /// 修改定时任务
        ///
        /// 修改定时任务。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateScheduledTasksResponse> UpdateScheduledTasksAsync(UpdateScheduledTasksRequest updateScheduledTasksRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateScheduledTasksRequest.TaskId, out var valueOfTaskId)) urlParam.Add("task_id", valueOfTaskId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scheduled-tasks/{task_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateScheduledTasksRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerializeNull<UpdateScheduledTasksResponse>(response);
        }

        public AsyncInvoker<UpdateScheduledTasksResponse> UpdateScheduledTasksAsyncInvoker(UpdateScheduledTasksRequest updateScheduledTasksRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateScheduledTasksRequest.TaskId, out var valueOfTaskId)) urlParam.Add("task_id", valueOfTaskId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scheduled-tasks/{task_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateScheduledTasksRequest);
            return new AsyncInvoker<UpdateScheduledTasksResponse>(this, "PUT", request, JsonUtils.DeSerializeNull<UpdateScheduledTasksResponse>);
        }
        
        /// <summary>
        /// 创建升级定时任务
        ///
        /// 创建升级任务，支持配置定时任务、执行策略、灰度策略、应用对象等。
        /// - 任务名称在当前项目下唯一
        /// - 创建后默认按配置的定时规则执行
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateUpgradeScheduleTaskResponse> CreateUpgradeScheduleTaskAsync(CreateUpgradeScheduleTaskRequest createUpgradeScheduleTaskRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-task", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createUpgradeScheduleTaskRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreateUpgradeScheduleTaskResponse>(response);
        }

        public AsyncInvoker<CreateUpgradeScheduleTaskResponse> CreateUpgradeScheduleTaskAsyncInvoker(CreateUpgradeScheduleTaskRequest createUpgradeScheduleTaskRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-task", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createUpgradeScheduleTaskRequest);
            return new AsyncInvoker<CreateUpgradeScheduleTaskResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateUpgradeScheduleTaskResponse>);
        }
        
        /// <summary>
        /// 批量删除升级任务
        ///
        /// 批量删除指定的升级任务。
        /// - 同时删除任务关联的应用对象信息
        /// - 删除后不可恢复
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteUpgradeTaskResponse> DeleteUpgradeTaskAsync(DeleteUpgradeTaskRequest deleteUpgradeTaskRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-task/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteUpgradeTaskRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<DeleteUpgradeTaskResponse>(response);
        }

        public AsyncInvoker<DeleteUpgradeTaskResponse> DeleteUpgradeTaskAsyncInvoker(DeleteUpgradeTaskRequest deleteUpgradeTaskRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-task/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteUpgradeTaskRequest);
            return new AsyncInvoker<DeleteUpgradeTaskResponse>(this, "POST", request, JsonUtils.DeSerialize<DeleteUpgradeTaskResponse>);
        }
        
        /// <summary>
        /// 触发升级任务
        ///
        /// 根据配置参数触发桌面升级任务。
        /// - 支持强制升级、版本指定、超时控制及通知功能
        /// - 触发后立即执行，不受定时任务调度
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExecuteTriggerUpgradeResponse> ExecuteTriggerUpgradeAsync(ExecuteTriggerUpgradeRequest executeTriggerUpgradeRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-task/execute", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", executeTriggerUpgradeRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ExecuteTriggerUpgradeResponse>(response);
        }

        public AsyncInvoker<ExecuteTriggerUpgradeResponse> ExecuteTriggerUpgradeAsyncInvoker(ExecuteTriggerUpgradeRequest executeTriggerUpgradeRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-task/execute", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", executeTriggerUpgradeRequest);
            return new AsyncInvoker<ExecuteTriggerUpgradeResponse>(this, "POST", request, JsonUtils.DeSerialize<ExecuteTriggerUpgradeResponse>);
        }
        
        /// <summary>
        /// 查询升级任务应用对象列表
        ///
        /// 分页查询指定任务下的应用对象列表。
        /// - 支持按应用对象名称模糊匹配
        /// - 按任务ID精确匹配
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListTaskApplyObjectsResponse> ListTaskApplyObjectsAsync(ListTaskApplyObjectsRequest listTaskApplyObjectsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listTaskApplyObjectsRequest.TaskId, out var valueOfTaskId)) urlParam.Add("task_id", valueOfTaskId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-task/{task_id}/apply-objects", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listTaskApplyObjectsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListTaskApplyObjectsResponse>(response);
        }

        public AsyncInvoker<ListTaskApplyObjectsResponse> ListTaskApplyObjectsAsyncInvoker(ListTaskApplyObjectsRequest listTaskApplyObjectsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listTaskApplyObjectsRequest.TaskId, out var valueOfTaskId)) urlParam.Add("task_id", valueOfTaskId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-task/{task_id}/apply-objects", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listTaskApplyObjectsRequest);
            return new AsyncInvoker<ListTaskApplyObjectsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListTaskApplyObjectsResponse>);
        }
        
        /// <summary>
        /// 查询升级任务列表
        ///
        /// 分页查询升级任务列表。
        /// - 支持按任务名称（模糊）、任务类型、执行周期类型、启用状态、上次执行状态条件查询
        /// - 默认按创建时间倒序排序
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListUpgradeTasksResponse> ListUpgradeTasksAsync(ListUpgradeTasksRequest listUpgradeTasksRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-tasks", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listUpgradeTasksRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListUpgradeTasksResponse>(response);
        }

        public AsyncInvoker<ListUpgradeTasksResponse> ListUpgradeTasksAsyncInvoker(ListUpgradeTasksRequest listUpgradeTasksRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-tasks", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listUpgradeTasksRequest);
            return new AsyncInvoker<ListUpgradeTasksResponse>(this, "GET", request, JsonUtils.DeSerialize<ListUpgradeTasksResponse>);
        }
        
        /// <summary>
        /// 根据升级记录详情重试
        ///
        /// 根据升级记录详情重试
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<RetryUpgradeRecordDetailResponse> RetryUpgradeRecordDetailAsync(RetryUpgradeRecordDetailRequest retryUpgradeRecordDetailRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(retryUpgradeRecordDetailRequest.RecordId, out var valueOfRecordId)) urlParam.Add("record_id", valueOfRecordId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-record-details/{record_id}/retry", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", retryUpgradeRecordDetailRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<RetryUpgradeRecordDetailResponse>(response);
        }

        public AsyncInvoker<RetryUpgradeRecordDetailResponse> RetryUpgradeRecordDetailAsyncInvoker(RetryUpgradeRecordDetailRequest retryUpgradeRecordDetailRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(retryUpgradeRecordDetailRequest.RecordId, out var valueOfRecordId)) urlParam.Add("record_id", valueOfRecordId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-record-details/{record_id}/retry", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", retryUpgradeRecordDetailRequest);
            return new AsyncInvoker<RetryUpgradeRecordDetailResponse>(this, "POST", request, JsonUtils.DeSerialize<RetryUpgradeRecordDetailResponse>);
        }
        
        /// <summary>
        /// 查询升级任务详情
        ///
        /// 根据任务ID查询升级任务详情。
        /// - 包括定时配置、执行策略、灰度配置、应用对象等完整信息
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowUpgradeTaskDetailResponse> ShowUpgradeTaskDetailAsync(ShowUpgradeTaskDetailRequest showUpgradeTaskDetailRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showUpgradeTaskDetailRequest.TaskId, out var valueOfTaskId)) urlParam.Add("task_id", valueOfTaskId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-task/{task_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showUpgradeTaskDetailRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowUpgradeTaskDetailResponse>(response);
        }

        public AsyncInvoker<ShowUpgradeTaskDetailResponse> ShowUpgradeTaskDetailAsyncInvoker(ShowUpgradeTaskDetailRequest showUpgradeTaskDetailRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showUpgradeTaskDetailRequest.TaskId, out var valueOfTaskId)) urlParam.Add("task_id", valueOfTaskId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-task/{task_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showUpgradeTaskDetailRequest);
            return new AsyncInvoker<ShowUpgradeTaskDetailResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowUpgradeTaskDetailResponse>);
        }
        
        /// <summary>
        /// 修改升级任务
        ///
        /// 修改升级任务配置。
        /// - 仅传入的字段会被更新，未传入的字段保持不变
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateUpgradeTaskResponse> UpdateUpgradeTaskAsync(UpdateUpgradeTaskRequest updateUpgradeTaskRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateUpgradeTaskRequest.TaskId, out var valueOfTaskId)) urlParam.Add("task_id", valueOfTaskId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-task/{task_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateUpgradeTaskRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerialize<UpdateUpgradeTaskResponse>(response);
        }

        public AsyncInvoker<UpdateUpgradeTaskResponse> UpdateUpgradeTaskAsyncInvoker(UpdateUpgradeTaskRequest updateUpgradeTaskRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateUpgradeTaskRequest.TaskId, out var valueOfTaskId)) urlParam.Add("task_id", valueOfTaskId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-task/{task_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateUpgradeTaskRequest);
            return new AsyncInvoker<UpdateUpgradeTaskResponse>(this, "PUT", request, JsonUtils.DeSerialize<UpdateUpgradeTaskResponse>);
        }
        
        /// <summary>
        /// 批量删除录屏记录
        ///
        /// 批量删除录屏记录。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchDeleteScreenRecordsResponse> BatchDeleteScreenRecordsAsync(BatchDeleteScreenRecordsRequest batchDeleteScreenRecordsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/screen-records/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json;charset=utf-8", batchDeleteScreenRecordsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<BatchDeleteScreenRecordsResponse>(response);
        }

        public AsyncInvoker<BatchDeleteScreenRecordsResponse> BatchDeleteScreenRecordsAsyncInvoker(BatchDeleteScreenRecordsRequest batchDeleteScreenRecordsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/screen-records/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json;charset=utf-8", batchDeleteScreenRecordsRequest);
            return new AsyncInvoker<BatchDeleteScreenRecordsResponse>(this, "POST", request, JsonUtils.DeSerialize<BatchDeleteScreenRecordsResponse>);
        }
        
        /// <summary>
        /// 查询桌面关键事件列表
        ///
        /// 查询桌面关键事件列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListDesktopOperationsResponse> ListDesktopOperationsAsync(ListDesktopOperationsRequest listDesktopOperationsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listDesktopOperationsRequest.RecordId, out var valueOfRecordId)) urlParam.Add("record_id", valueOfRecordId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/screen-records/{record_id}/os-operations", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopOperationsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListDesktopOperationsResponse>(response);
        }

        public AsyncInvoker<ListDesktopOperationsResponse> ListDesktopOperationsAsyncInvoker(ListDesktopOperationsRequest listDesktopOperationsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listDesktopOperationsRequest.RecordId, out var valueOfRecordId)) urlParam.Add("record_id", valueOfRecordId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/screen-records/{record_id}/os-operations", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopOperationsRequest);
            return new AsyncInvoker<ListDesktopOperationsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListDesktopOperationsResponse>);
        }
        
        /// <summary>
        /// 查询下载地址列表
        ///
        /// 查询下载地址列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListDownloadAddressResponse> ListDownloadAddressAsync(ListDownloadAddressRequest listDownloadAddressRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/screen-records/download-address", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json;charset=utf-8", listDownloadAddressRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ListDownloadAddressResponse>(response);
        }

        public AsyncInvoker<ListDownloadAddressResponse> ListDownloadAddressAsyncInvoker(ListDownloadAddressRequest listDownloadAddressRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/screen-records/download-address", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json;charset=utf-8", listDownloadAddressRequest);
            return new AsyncInvoker<ListDownloadAddressResponse>(this, "POST", request, JsonUtils.DeSerialize<ListDownloadAddressResponse>);
        }
        
        /// <summary>
        /// 查询录屏记录列表
        ///
        /// 查询录屏记录列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListScreenRecordsResponse> ListScreenRecordsAsync(ListScreenRecordsRequest listScreenRecordsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/screen-records", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listScreenRecordsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListScreenRecordsResponse>(response);
        }

        public AsyncInvoker<ListScreenRecordsResponse> ListScreenRecordsAsyncInvoker(ListScreenRecordsRequest listScreenRecordsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/screen-records", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listScreenRecordsRequest);
            return new AsyncInvoker<ListScreenRecordsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListScreenRecordsResponse>);
        }
        
        /// <summary>
        /// 查询站点录屏限速配置
        ///
        /// 查询站点录屏限速配置。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListScreenRecordsTrafficLimitConfigResponse> ListScreenRecordsTrafficLimitConfigAsync(ListScreenRecordsTrafficLimitConfigRequest listScreenRecordsTrafficLimitConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/screen-records/traffic-limit/configurations", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listScreenRecordsTrafficLimitConfigRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListScreenRecordsTrafficLimitConfigResponse>(response);
        }

        public AsyncInvoker<ListScreenRecordsTrafficLimitConfigResponse> ListScreenRecordsTrafficLimitConfigAsyncInvoker(ListScreenRecordsTrafficLimitConfigRequest listScreenRecordsTrafficLimitConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/screen-records/traffic-limit/configurations", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listScreenRecordsTrafficLimitConfigRequest);
            return new AsyncInvoker<ListScreenRecordsTrafficLimitConfigResponse>(this, "GET", request, JsonUtils.DeSerialize<ListScreenRecordsTrafficLimitConfigResponse>);
        }
        
        /// <summary>
        /// 查询录屏详情
        ///
        /// 查询录屏详情。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowScreenRecordResponse> ShowScreenRecordAsync(ShowScreenRecordRequest showScreenRecordRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showScreenRecordRequest.RecordId, out var valueOfRecordId)) urlParam.Add("record_id", valueOfRecordId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/screen-records/{record_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showScreenRecordRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowScreenRecordResponse>(response);
        }

        public AsyncInvoker<ShowScreenRecordResponse> ShowScreenRecordAsyncInvoker(ShowScreenRecordRequest showScreenRecordRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showScreenRecordRequest.RecordId, out var valueOfRecordId)) urlParam.Add("record_id", valueOfRecordId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/screen-records/{record_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showScreenRecordRequest);
            return new AsyncInvoker<ShowScreenRecordResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowScreenRecordResponse>);
        }
        
        /// <summary>
        /// 更新录屏全速上传详情
        ///
        /// 更新录屏全速上传详情。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateScreenRecordsResponse> UpdateScreenRecordsAsync(UpdateScreenRecordsRequest updateScreenRecordsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateScreenRecordsRequest.RecordId, out var valueOfRecordId)) urlParam.Add("record_id", valueOfRecordId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/screen-records/{record_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json;charset=utf-8", updateScreenRecordsRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerialize<UpdateScreenRecordsResponse>(response);
        }

        public AsyncInvoker<UpdateScreenRecordsResponse> UpdateScreenRecordsAsyncInvoker(UpdateScreenRecordsRequest updateScreenRecordsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateScreenRecordsRequest.RecordId, out var valueOfRecordId)) urlParam.Add("record_id", valueOfRecordId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/screen-records/{record_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json;charset=utf-8", updateScreenRecordsRequest);
            return new AsyncInvoker<UpdateScreenRecordsResponse>(this, "PUT", request, JsonUtils.DeSerialize<UpdateScreenRecordsResponse>);
        }
        
        /// <summary>
        /// 更新站点录屏限速配置
        ///
        /// 更新站点录屏限速配置。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateScreenRecordsTrafficLimitConfigResponse> UpdateScreenRecordsTrafficLimitConfigAsync(UpdateScreenRecordsTrafficLimitConfigRequest updateScreenRecordsTrafficLimitConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/screen-records/traffic-limit/configurations", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json;charset=utf-8", updateScreenRecordsTrafficLimitConfigRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<UpdateScreenRecordsTrafficLimitConfigResponse>(response);
        }

        public AsyncInvoker<UpdateScreenRecordsTrafficLimitConfigResponse> UpdateScreenRecordsTrafficLimitConfigAsyncInvoker(UpdateScreenRecordsTrafficLimitConfigRequest updateScreenRecordsTrafficLimitConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/screen-records/traffic-limit/configurations", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json;charset=utf-8", updateScreenRecordsTrafficLimitConfigRequest);
            return new AsyncInvoker<UpdateScreenRecordsTrafficLimitConfigResponse>(this, "POST", request, JsonUtils.DeSerializeNull<UpdateScreenRecordsTrafficLimitConfigResponse>);
        }
        
        /// <summary>
        /// 新增脚本
        ///
        /// 新增脚本。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateScriptResponse> CreateScriptAsync(CreateScriptRequest createScriptRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scripts", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createScriptRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreateScriptResponse>(response);
        }

        public AsyncInvoker<CreateScriptResponse> CreateScriptAsyncInvoker(CreateScriptRequest createScriptRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scripts", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createScriptRequest);
            return new AsyncInvoker<CreateScriptResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateScriptResponse>);
        }
        
        /// <summary>
        /// 删除脚本
        ///
        /// 删除脚本。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteScriptResponse> DeleteScriptAsync(DeleteScriptRequest deleteScriptRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteScriptRequest.ScriptId, out var valueOfScriptId)) urlParam.Add("script_id", valueOfScriptId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scripts/{script_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteScriptRequest);
            var response = await DoHttpRequestAsync("DELETE", request);
            return JsonUtils.DeSerializeNull<DeleteScriptResponse>(response);
        }

        public AsyncInvoker<DeleteScriptResponse> DeleteScriptAsyncInvoker(DeleteScriptRequest deleteScriptRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteScriptRequest.ScriptId, out var valueOfScriptId)) urlParam.Add("script_id", valueOfScriptId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scripts/{script_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteScriptRequest);
            return new AsyncInvoker<DeleteScriptResponse>(this, "DELETE", request, JsonUtils.DeSerializeNull<DeleteScriptResponse>);
        }
        
        /// <summary>
        /// 按桌面标签下发执行脚本或命令
        ///
        /// 按桌面标签下发执行脚本或命令。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExecuteScriptByDesktopTagResponse> ExecuteScriptByDesktopTagAsync(ExecuteScriptByDesktopTagRequest executeScriptByDesktopTagRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/script-executions/by-desktop-tag", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", executeScriptByDesktopTagRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ExecuteScriptByDesktopTagResponse>(response);
        }

        public AsyncInvoker<ExecuteScriptByDesktopTagResponse> ExecuteScriptByDesktopTagAsyncInvoker(ExecuteScriptByDesktopTagRequest executeScriptByDesktopTagRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/script-executions/by-desktop-tag", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", executeScriptByDesktopTagRequest);
            return new AsyncInvoker<ExecuteScriptByDesktopTagResponse>(this, "POST", request, JsonUtils.DeSerialize<ExecuteScriptByDesktopTagResponse>);
        }
        
        /// <summary>
        /// 批量执行脚本或命令
        ///
        /// 批量执行脚本或命令。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExecuteScriptOrCommandResponse> ExecuteScriptOrCommandAsync(ExecuteScriptOrCommandRequest executeScriptOrCommandRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/script-executions", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", executeScriptOrCommandRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ExecuteScriptOrCommandResponse>(response);
        }

        public AsyncInvoker<ExecuteScriptOrCommandResponse> ExecuteScriptOrCommandAsyncInvoker(ExecuteScriptOrCommandRequest executeScriptOrCommandRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/script-executions", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", executeScriptOrCommandRequest);
            return new AsyncInvoker<ExecuteScriptOrCommandResponse>(this, "POST", request, JsonUtils.DeSerialize<ExecuteScriptOrCommandResponse>);
        }
        
        /// <summary>
        /// 查询脚本执行记录列表
        ///
        /// 查询脚本执行记录列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListScriptRecordsResponse> ListScriptRecordsAsync(ListScriptRecordsRequest listScriptRecordsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/script-execution-records", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listScriptRecordsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListScriptRecordsResponse>(response);
        }

        public AsyncInvoker<ListScriptRecordsResponse> ListScriptRecordsAsyncInvoker(ListScriptRecordsRequest listScriptRecordsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/script-execution-records", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listScriptRecordsRequest);
            return new AsyncInvoker<ListScriptRecordsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListScriptRecordsResponse>);
        }
        
        /// <summary>
        /// 查询脚本任务列表
        ///
        /// 查询脚本任务列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListScriptTasksResponse> ListScriptTasksAsync(ListScriptTasksRequest listScriptTasksRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/script-execution-tasks", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listScriptTasksRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListScriptTasksResponse>(response);
        }

        public AsyncInvoker<ListScriptTasksResponse> ListScriptTasksAsyncInvoker(ListScriptTasksRequest listScriptTasksRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/script-execution-tasks", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listScriptTasksRequest);
            return new AsyncInvoker<ListScriptTasksResponse>(this, "GET", request, JsonUtils.DeSerialize<ListScriptTasksResponse>);
        }
        
        /// <summary>
        /// 查询脚本列表
        ///
        /// 查询脚本列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListScriptsResponse> ListScriptsAsync(ListScriptsRequest listScriptsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scripts", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listScriptsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListScriptsResponse>(response);
        }

        public AsyncInvoker<ListScriptsResponse> ListScriptsAsyncInvoker(ListScriptsRequest listScriptsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scripts", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listScriptsRequest);
            return new AsyncInvoker<ListScriptsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListScriptsResponse>);
        }
        
        /// <summary>
        /// 重试脚本或执行脚本失败的任务
        ///
        /// 重试脚本或执行脚本失败的任务。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<RetryScriptExecutionResponse> RetryScriptExecutionAsync(RetryScriptExecutionRequest retryScriptExecutionRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/script-executions/retry", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", retryScriptExecutionRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<RetryScriptExecutionResponse>(response);
        }

        public AsyncInvoker<RetryScriptExecutionResponse> RetryScriptExecutionAsyncInvoker(RetryScriptExecutionRequest retryScriptExecutionRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/script-executions/retry", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", retryScriptExecutionRequest);
            return new AsyncInvoker<RetryScriptExecutionResponse>(this, "POST", request, JsonUtils.DeSerialize<RetryScriptExecutionResponse>);
        }
        
        /// <summary>
        /// 查询脚本详情
        ///
        /// 查询脚本详情。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowScriptDetailResponse> ShowScriptDetailAsync(ShowScriptDetailRequest showScriptDetailRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showScriptDetailRequest.ScriptId, out var valueOfScriptId)) urlParam.Add("script_id", valueOfScriptId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scripts/{script_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showScriptDetailRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowScriptDetailResponse>(response);
        }

        public AsyncInvoker<ShowScriptDetailResponse> ShowScriptDetailAsyncInvoker(ShowScriptDetailRequest showScriptDetailRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showScriptDetailRequest.ScriptId, out var valueOfScriptId)) urlParam.Add("script_id", valueOfScriptId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scripts/{script_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showScriptDetailRequest);
            return new AsyncInvoker<ShowScriptDetailResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowScriptDetailResponse>);
        }
        
        /// <summary>
        /// 查询脚本执行记录详情
        ///
        /// 查询脚本执行记录详情。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowScriptRecordDetailResponse> ShowScriptRecordDetailAsync(ShowScriptRecordDetailRequest showScriptRecordDetailRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showScriptRecordDetailRequest.RecordId, out var valueOfRecordId)) urlParam.Add("record_id", valueOfRecordId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/script-execution-records/{record_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showScriptRecordDetailRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowScriptRecordDetailResponse>(response);
        }

        public AsyncInvoker<ShowScriptRecordDetailResponse> ShowScriptRecordDetailAsyncInvoker(ShowScriptRecordDetailRequest showScriptRecordDetailRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showScriptRecordDetailRequest.RecordId, out var valueOfRecordId)) urlParam.Add("record_id", valueOfRecordId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/script-execution-records/{record_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showScriptRecordDetailRequest);
            return new AsyncInvoker<ShowScriptRecordDetailResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowScriptRecordDetailResponse>);
        }
        
        /// <summary>
        /// 停止脚本或者命令执行任务
        ///
        /// 停止脚本或者命令执行任务。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<StopScriptExecutionResponse> StopScriptExecutionAsync(StopScriptExecutionRequest stopScriptExecutionRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/script-executions/stop", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", stopScriptExecutionRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<StopScriptExecutionResponse>(response);
        }

        public AsyncInvoker<StopScriptExecutionResponse> StopScriptExecutionAsyncInvoker(StopScriptExecutionRequest stopScriptExecutionRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/script-executions/stop", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", stopScriptExecutionRequest);
            return new AsyncInvoker<StopScriptExecutionResponse>(this, "POST", request, JsonUtils.DeSerializeNull<StopScriptExecutionResponse>);
        }
        
        /// <summary>
        /// 更新脚本
        ///
        /// 更新脚本。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateScriptResponse> UpdateScriptAsync(UpdateScriptRequest updateScriptRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateScriptRequest.ScriptId, out var valueOfScriptId)) urlParam.Add("script_id", valueOfScriptId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scripts/{script_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateScriptRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerializeNull<UpdateScriptResponse>(response);
        }

        public AsyncInvoker<UpdateScriptResponse> UpdateScriptAsyncInvoker(UpdateScriptRequest updateScriptRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateScriptRequest.ScriptId, out var valueOfScriptId)) urlParam.Add("script_id", valueOfScriptId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/scripts/{script_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateScriptRequest);
            return new AsyncInvoker<UpdateScriptResponse>(this, "PUT", request, JsonUtils.DeSerializeNull<UpdateScriptResponse>);
        }
        
        /// <summary>
        /// 桌面购买附属资源
        ///
        /// 存量桌面购买附属资源。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<AddDesktopSubResourcesResponse> AddDesktopSubResourcesAsync(AddDesktopSubResourcesRequest addDesktopSubResourcesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop/sub-resources", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", addDesktopSubResourcesRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<AddDesktopSubResourcesResponse>(response);
        }

        public AsyncInvoker<AddDesktopSubResourcesResponse> AddDesktopSubResourcesAsyncInvoker(AddDesktopSubResourcesRequest addDesktopSubResourcesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop/sub-resources", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", addDesktopSubResourcesRequest);
            return new AsyncInvoker<AddDesktopSubResourcesResponse>(this, "POST", request, JsonUtils.DeSerialize<AddDesktopSubResourcesResponse>);
        }
        
        /// <summary>
        /// 桌面删除附属资源
        ///
        /// 桌面删除附属资源。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteDesktopSubResourcesResponse> DeleteDesktopSubResourcesAsync(DeleteDesktopSubResourcesRequest deleteDesktopSubResourcesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop/delete-sub-resources", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteDesktopSubResourcesRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<DeleteDesktopSubResourcesResponse>(response);
        }

        public AsyncInvoker<DeleteDesktopSubResourcesResponse> DeleteDesktopSubResourcesAsyncInvoker(DeleteDesktopSubResourcesRequest deleteDesktopSubResourcesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktop/delete-sub-resources", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteDesktopSubResourcesRequest);
            return new AsyncInvoker<DeleteDesktopSubResourcesResponse>(this, "POST", request, JsonUtils.DeSerialize<DeleteDesktopSubResourcesResponse>);
        }
        
        /// <summary>
        /// 查询协同桌面默认用户配置
        ///
        /// 查询协同桌面默认用户配置（当前功能公测中,需要使用请联系管理员申请使用）。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowShareSpaceConfigResponse> ShowShareSpaceConfigAsync(ShowShareSpaceConfigRequest showShareSpaceConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/share-space/configuration", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showShareSpaceConfigRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowShareSpaceConfigResponse>(response);
        }

        public AsyncInvoker<ShowShareSpaceConfigResponse> ShowShareSpaceConfigAsyncInvoker(ShowShareSpaceConfigRequest showShareSpaceConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/share-space/configuration", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showShareSpaceConfigRequest);
            return new AsyncInvoker<ShowShareSpaceConfigResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowShareSpaceConfigResponse>);
        }
        
        /// <summary>
        /// 设置协同桌面默认用户配置
        ///
        /// 设置协同桌面默认用户配置（当前功能公测中，需要使用请联系管理员申请使用）。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateShareSpaceConfigResponse> UpdateShareSpaceConfigAsync(UpdateShareSpaceConfigRequest updateShareSpaceConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/share-space/configuration", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateShareSpaceConfigRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerializeNull<UpdateShareSpaceConfigResponse>(response);
        }

        public AsyncInvoker<UpdateShareSpaceConfigResponse> UpdateShareSpaceConfigAsyncInvoker(UpdateShareSpaceConfigRequest updateShareSpaceConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/share-space/configuration", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateShareSpaceConfigRequest);
            return new AsyncInvoker<UpdateShareSpaceConfigResponse>(this, "PUT", request, JsonUtils.DeSerializeNull<UpdateShareSpaceConfigResponse>);
        }
        
        /// <summary>
        /// 新增站点
        ///
        /// 新增站点信息的接口。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<AddSiteResponse> AddSiteAsync(AddSiteRequest addSiteRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/sites", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", addSiteRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<AddSiteResponse>(response);
        }

        public AsyncInvoker<AddSiteResponse> AddSiteAsyncInvoker(AddSiteRequest addSiteRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/sites", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", addSiteRequest);
            return new AsyncInvoker<AddSiteResponse>(this, "POST", request, JsonUtils.DeSerialize<AddSiteResponse>);
        }
        
        /// <summary>
        /// 校验边缘站点资源
        ///
        /// 校验边缘站点资源。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CheckEdgeSiteResourcesResponse> CheckEdgeSiteResourcesAsync(CheckEdgeSiteResourcesRequest checkEdgeSiteResourcesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/check-edge-site-resources", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", checkEdgeSiteResourcesRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CheckEdgeSiteResourcesResponse>(response);
        }

        public AsyncInvoker<CheckEdgeSiteResourcesResponse> CheckEdgeSiteResourcesAsyncInvoker(CheckEdgeSiteResourcesRequest checkEdgeSiteResourcesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/check-edge-site-resources", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", checkEdgeSiteResourcesRequest);
            return new AsyncInvoker<CheckEdgeSiteResourcesResponse>(this, "POST", request, JsonUtils.DeSerialize<CheckEdgeSiteResourcesResponse>);
        }
        
        /// <summary>
        /// 删除站点
        ///
        /// 用于删除站点的接口。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteSiteResponse> DeleteSiteAsync(DeleteSiteRequest deleteSiteRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteSiteRequest.SiteId, out var valueOfSiteId)) urlParam.Add("site_id", valueOfSiteId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/sites/{site_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteSiteRequest);
            var response = await DoHttpRequestAsync("DELETE", request);
            return JsonUtils.DeSerialize<DeleteSiteResponse>(response);
        }

        public AsyncInvoker<DeleteSiteResponse> DeleteSiteAsyncInvoker(DeleteSiteRequest deleteSiteRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteSiteRequest.SiteId, out var valueOfSiteId)) urlParam.Add("site_id", valueOfSiteId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/sites/{site_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteSiteRequest);
            return new AsyncInvoker<DeleteSiteResponse>(this, "DELETE", request, JsonUtils.DeSerialize<DeleteSiteResponse>);
        }
        
        /// <summary>
        /// 查询站点信息
        ///
        /// 用于查询站点信息的接口。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListSiteConfigsResponse> ListSiteConfigsAsync(ListSiteConfigsRequest listSiteConfigsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/sites", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listSiteConfigsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListSiteConfigsResponse>(response);
        }

        public AsyncInvoker<ListSiteConfigsResponse> ListSiteConfigsAsyncInvoker(ListSiteConfigsRequest listSiteConfigsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/sites", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listSiteConfigsRequest);
            return new AsyncInvoker<ListSiteConfigsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListSiteConfigsResponse>);
        }
        
        /// <summary>
        /// 查询边缘小站列表
        ///
        /// 查询边缘小站列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListWksEdgeSitesResponse> ListWksEdgeSitesAsync(ListWksEdgeSitesRequest listWksEdgeSitesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/wks-edge-sites", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listWksEdgeSitesRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListWksEdgeSitesResponse>(response);
        }

        public AsyncInvoker<ListWksEdgeSitesResponse> ListWksEdgeSitesAsyncInvoker(ListWksEdgeSitesRequest listWksEdgeSitesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/wks-edge-sites", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listWksEdgeSitesRequest);
            return new AsyncInvoker<ListWksEdgeSitesResponse>(this, "GET", request, JsonUtils.DeSerialize<ListWksEdgeSitesResponse>);
        }
        
        /// <summary>
        /// 重置站点认证信息
        ///
        /// 重置站点认证信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ResetSiteAuthConfigResponse> ResetSiteAuthConfigAsync(ResetSiteAuthConfigRequest resetSiteAuthConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(resetSiteAuthConfigRequest.SiteId, out var valueOfSiteId)) urlParam.Add("site_id", valueOfSiteId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/sites/{site_id}/reset-auth-config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", resetSiteAuthConfigRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<ResetSiteAuthConfigResponse>(response);
        }

        public AsyncInvoker<ResetSiteAuthConfigResponse> ResetSiteAuthConfigAsyncInvoker(ResetSiteAuthConfigRequest resetSiteAuthConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(resetSiteAuthConfigRequest.SiteId, out var valueOfSiteId)) urlParam.Add("site_id", valueOfSiteId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/sites/{site_id}/reset-auth-config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", resetSiteAuthConfigRequest);
            return new AsyncInvoker<ResetSiteAuthConfigResponse>(this, "POST", request, JsonUtils.DeSerializeNull<ResetSiteAuthConfigResponse>);
        }
        
        /// <summary>
        /// 修改站点接入方式
        ///
        /// 用于修改站点接入方式。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateAccessModeResponse> UpdateAccessModeAsync(UpdateAccessModeRequest updateAccessModeRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateAccessModeRequest.SiteId, out var valueOfSiteId)) urlParam.Add("site_id", valueOfSiteId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/sites/{site_id}/access-mode", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateAccessModeRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerialize<UpdateAccessModeResponse>(response);
        }

        public AsyncInvoker<UpdateAccessModeResponse> UpdateAccessModeAsyncInvoker(UpdateAccessModeRequest updateAccessModeRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateAccessModeRequest.SiteId, out var valueOfSiteId)) urlParam.Add("site_id", valueOfSiteId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/sites/{site_id}/access-mode", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateAccessModeRequest);
            return new AsyncInvoker<UpdateAccessModeResponse>(this, "PUT", request, JsonUtils.DeSerialize<UpdateAccessModeResponse>);
        }
        
        /// <summary>
        /// 修改站点专线自助维护通道
        ///
        /// 用于更新站点属性的接口。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateDcVncResponse> UpdateDcVncAsync(UpdateDcVncRequest updateDcVncRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateDcVncRequest.SiteId, out var valueOfSiteId)) urlParam.Add("site_id", valueOfSiteId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/sites/{site_id}/dc-vnc", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateDcVncRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerializeNull<UpdateDcVncResponse>(response);
        }

        public AsyncInvoker<UpdateDcVncResponse> UpdateDcVncAsyncInvoker(UpdateDcVncRequest updateDcVncRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateDcVncRequest.SiteId, out var valueOfSiteId)) urlParam.Add("site_id", valueOfSiteId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/sites/{site_id}/dc-vnc", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateDcVncRequest);
            return new AsyncInvoker<UpdateDcVncResponse>(this, "PUT", request, JsonUtils.DeSerializeNull<UpdateDcVncResponse>);
        }
        
        /// <summary>
        /// 修改站点业务子网
        ///
        /// 用于修改站点业务子网。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateSubnetIdsResponse> UpdateSubnetIdsAsync(UpdateSubnetIdsRequest updateSubnetIdsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateSubnetIdsRequest.SiteId, out var valueOfSiteId)) urlParam.Add("site_id", valueOfSiteId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/sites/{site_id}/subnet-ids", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateSubnetIdsRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerialize<UpdateSubnetIdsResponse>(response);
        }

        public AsyncInvoker<UpdateSubnetIdsResponse> UpdateSubnetIdsAsyncInvoker(UpdateSubnetIdsRequest updateSubnetIdsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateSubnetIdsRequest.SiteId, out var valueOfSiteId)) urlParam.Add("site_id", valueOfSiteId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/sites/{site_id}/subnet-ids", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateSubnetIdsRequest);
            return new AsyncInvoker<UpdateSubnetIdsResponse>(this, "PUT", request, JsonUtils.DeSerialize<UpdateSubnetIdsResponse>);
        }
        
        /// <summary>
        /// 创建技能绑定
        ///
        /// 批量绑定技能到实例。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateSkillBindingsResponse> CreateSkillBindingsAsync(CreateSkillBindingsRequest createSkillBindingsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skill-bindings", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createSkillBindingsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreateSkillBindingsResponse>(response);
        }

        public AsyncInvoker<CreateSkillBindingsResponse> CreateSkillBindingsAsyncInvoker(CreateSkillBindingsRequest createSkillBindingsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skill-bindings", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createSkillBindingsRequest);
            return new AsyncInvoker<CreateSkillBindingsResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateSkillBindingsResponse>);
        }
        
        /// <summary>
        /// 删除技能绑定
        ///
        /// 批量解绑技能。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteSkillBindingsResponse> DeleteSkillBindingsAsync(DeleteSkillBindingsRequest deleteSkillBindingsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skill-bindings/delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteSkillBindingsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<DeleteSkillBindingsResponse>(response);
        }

        public AsyncInvoker<DeleteSkillBindingsResponse> DeleteSkillBindingsAsyncInvoker(DeleteSkillBindingsRequest deleteSkillBindingsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skill-bindings/delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteSkillBindingsRequest);
            return new AsyncInvoker<DeleteSkillBindingsResponse>(this, "POST", request, JsonUtils.DeSerialize<DeleteSkillBindingsResponse>);
        }
        
        /// <summary>
        /// 查询公共技能绑定的资源列表
        ///
        /// 查询公共技能绑定的资源列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListCommonSkillResourcesResponse> ListCommonSkillResourcesAsync(ListCommonSkillResourcesRequest listCommonSkillResourcesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listCommonSkillResourcesRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/common-skills/{skill_id}/resources", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listCommonSkillResourcesRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListCommonSkillResourcesResponse>(response);
        }

        public AsyncInvoker<ListCommonSkillResourcesResponse> ListCommonSkillResourcesAsyncInvoker(ListCommonSkillResourcesRequest listCommonSkillResourcesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listCommonSkillResourcesRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/common-skills/{skill_id}/resources", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listCommonSkillResourcesRequest);
            return new AsyncInvoker<ListCommonSkillResourcesResponse>(this, "GET", request, JsonUtils.DeSerialize<ListCommonSkillResourcesResponse>);
        }
        
        /// <summary>
        /// 查询实例绑定的技能列表
        ///
        /// 查询实例绑定的技能列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListInstanceSkillsResponse> ListInstanceSkillsAsync(ListInstanceSkillsRequest listInstanceSkillsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listInstanceSkillsRequest.InstanceId, out var valueOfInstanceId)) urlParam.Add("instance_id", valueOfInstanceId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/instances/{instance_id}/skills", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listInstanceSkillsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListInstanceSkillsResponse>(response);
        }

        public AsyncInvoker<ListInstanceSkillsResponse> ListInstanceSkillsAsyncInvoker(ListInstanceSkillsRequest listInstanceSkillsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listInstanceSkillsRequest.InstanceId, out var valueOfInstanceId)) urlParam.Add("instance_id", valueOfInstanceId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/instances/{instance_id}/skills", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listInstanceSkillsRequest);
            return new AsyncInvoker<ListInstanceSkillsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListInstanceSkillsResponse>);
        }
        
        /// <summary>
        /// 查询安全策略管控资源列表
        ///
        /// 查询安全策略管控的资源列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListSecurityPolicyControlResourcesResponse> ListSecurityPolicyControlResourcesAsync(ListSecurityPolicyControlResourcesRequest listSecurityPolicyControlResourcesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/security-policy-control/resources", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listSecurityPolicyControlResourcesRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListSecurityPolicyControlResourcesResponse>(response);
        }

        public AsyncInvoker<ListSecurityPolicyControlResourcesResponse> ListSecurityPolicyControlResourcesAsyncInvoker(ListSecurityPolicyControlResourcesRequest listSecurityPolicyControlResourcesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/security-policy-control/resources", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listSecurityPolicyControlResourcesRequest);
            return new AsyncInvoker<ListSecurityPolicyControlResourcesResponse>(this, "GET", request, JsonUtils.DeSerialize<ListSecurityPolicyControlResourcesResponse>);
        }
        
        /// <summary>
        /// 查询企业技能绑定的资源列表
        ///
        /// 查询企业自研技能绑定的资源列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListSkillResourcesResponse> ListSkillResourcesAsync(ListSkillResourcesRequest listSkillResourcesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listSkillResourcesRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills/{skill_id}/resources", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listSkillResourcesRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListSkillResourcesResponse>(response);
        }

        public AsyncInvoker<ListSkillResourcesResponse> ListSkillResourcesAsyncInvoker(ListSkillResourcesRequest listSkillResourcesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listSkillResourcesRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills/{skill_id}/resources", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listSkillResourcesRequest);
            return new AsyncInvoker<ListSkillResourcesResponse>(this, "GET", request, JsonUtils.DeSerialize<ListSkillResourcesResponse>);
        }
        
        /// <summary>
        /// 更新安全策略管控
        ///
        /// 批量更新实例的安全策略管控状态。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateSecurityPolicyControlResponse> UpdateSecurityPolicyControlAsync(UpdateSecurityPolicyControlRequest updateSecurityPolicyControlRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills/security-policy-control", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateSecurityPolicyControlRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<UpdateSecurityPolicyControlResponse>(response);
        }

        public AsyncInvoker<UpdateSecurityPolicyControlResponse> UpdateSecurityPolicyControlAsyncInvoker(UpdateSecurityPolicyControlRequest updateSecurityPolicyControlRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills/security-policy-control", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateSecurityPolicyControlRequest);
            return new AsyncInvoker<UpdateSecurityPolicyControlResponse>(this, "POST", request, JsonUtils.DeSerialize<UpdateSecurityPolicyControlResponse>);
        }
        
        /// <summary>
        /// 查询技能安装事件流水
        ///
        /// 查询技能安装事件流水列表（数据源：tbl_skill_installation_event 事件流水表）。
        /// 一次安装/升级可能经历多次尝试（失败→重试→成功），流水表完整呈现每次操作的过程与终态。
        /// 支持按实例、技能、技能包（匹配 from_package_id 或 to_package_id）、操作类型、操作结果、时间范围组合过滤；
        /// 租户隔离通过 IAM Token 隐式实现，无需显式传 domainId。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListSkillInstallationEventsResponse> ListSkillInstallationEventsAsync(ListSkillInstallationEventsRequest listSkillInstallationEventsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skill-installation-events/query", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listSkillInstallationEventsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ListSkillInstallationEventsResponse>(response);
        }

        public AsyncInvoker<ListSkillInstallationEventsResponse> ListSkillInstallationEventsAsyncInvoker(ListSkillInstallationEventsRequest listSkillInstallationEventsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skill-installation-events/query", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listSkillInstallationEventsRequest);
            return new AsyncInvoker<ListSkillInstallationEventsResponse>(this, "POST", request, JsonUtils.DeSerialize<ListSkillInstallationEventsResponse>);
        }
        
        /// <summary>
        /// 查询技能安装状态
        ///
        /// 查询技能安装状态列表（数据源：tbl_skill_installation 当前状态表）。
        /// 支持按实例、技能、技能包、安装状态、时间范围组合过滤，所有过滤条件均可选；
        /// 租户隔离通过 IAM Token 隐式实现，无需显式传 domainId。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListSkillInstallationsResponse> ListSkillInstallationsAsync(ListSkillInstallationsRequest listSkillInstallationsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skill-installations/query", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listSkillInstallationsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ListSkillInstallationsResponse>(response);
        }

        public AsyncInvoker<ListSkillInstallationsResponse> ListSkillInstallationsAsyncInvoker(ListSkillInstallationsRequest listSkillInstallationsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skill-installations/query", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listSkillInstallationsRequest);
            return new AsyncInvoker<ListSkillInstallationsResponse>(this, "POST", request, JsonUtils.DeSerialize<ListSkillInstallationsResponse>);
        }
        
        /// <summary>
        /// 批量查询技能包
        ///
        /// 根据技能ID列表批量查询当前生效的技能包信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchListSkillPackagesResponse> BatchListSkillPackagesAsync(BatchListSkillPackagesRequest batchListSkillPackagesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skill-packages/batch-query", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchListSkillPackagesRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<BatchListSkillPackagesResponse>(response);
        }

        public AsyncInvoker<BatchListSkillPackagesResponse> BatchListSkillPackagesAsyncInvoker(BatchListSkillPackagesRequest batchListSkillPackagesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skill-packages/batch-query", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchListSkillPackagesRequest);
            return new AsyncInvoker<BatchListSkillPackagesResponse>(this, "POST", request, JsonUtils.DeSerialize<BatchListSkillPackagesResponse>);
        }
        
        /// <summary>
        /// 生成下载地址
        ///
        /// 生成企业自研技能包的OBS预签名下载地址。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateDownloadUrlResponse> CreateDownloadUrlAsync(CreateDownloadUrlRequest createDownloadUrlRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(createDownloadUrlRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            if (StringUtils.TryConvertToNonEmptyString(createDownloadUrlRequest.PackageId, out var valueOfPackageId)) urlParam.Add("package_id", valueOfPackageId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills/{skill_id}/packages/{package_id}/download-url", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createDownloadUrlRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreateDownloadUrlResponse>(response);
        }

        public AsyncInvoker<CreateDownloadUrlResponse> CreateDownloadUrlAsyncInvoker(CreateDownloadUrlRequest createDownloadUrlRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(createDownloadUrlRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            if (StringUtils.TryConvertToNonEmptyString(createDownloadUrlRequest.PackageId, out var valueOfPackageId)) urlParam.Add("package_id", valueOfPackageId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills/{skill_id}/packages/{package_id}/download-url", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createDownloadUrlRequest);
            return new AsyncInvoker<CreateDownloadUrlResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateDownloadUrlResponse>);
        }
        
        /// <summary>
        /// 创建技能包
        ///
        /// 为企业自研技能上传新版本技能包。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateSkillPackageResponse> CreateSkillPackageAsync(CreateSkillPackageRequest createSkillPackageRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(createSkillPackageRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills/{skill_id}/packages", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createSkillPackageRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreateSkillPackageResponse>(response);
        }

        public AsyncInvoker<CreateSkillPackageResponse> CreateSkillPackageAsyncInvoker(CreateSkillPackageRequest createSkillPackageRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(createSkillPackageRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills/{skill_id}/packages", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createSkillPackageRequest);
            return new AsyncInvoker<CreateSkillPackageResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateSkillPackageResponse>);
        }
        
        /// <summary>
        /// 生成上传地址
        ///
        /// 生成OBS预签名上传地址，用于企业自研技能包上传。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateUploadUrlsResponse> CreateUploadUrlsAsync(CreateUploadUrlsRequest createUploadUrlsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skill-packages/upload-urls", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createUploadUrlsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreateUploadUrlsResponse>(response);
        }

        public AsyncInvoker<CreateUploadUrlsResponse> CreateUploadUrlsAsyncInvoker(CreateUploadUrlsRequest createUploadUrlsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skill-packages/upload-urls", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createUploadUrlsRequest);
            return new AsyncInvoker<CreateUploadUrlsResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateUploadUrlsResponse>);
        }
        
        /// <summary>
        /// 删除技能包
        ///
        /// 删除企业自研技能的技能包。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteSkillPackageResponse> DeleteSkillPackageAsync(DeleteSkillPackageRequest deleteSkillPackageRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteSkillPackageRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            if (StringUtils.TryConvertToNonEmptyString(deleteSkillPackageRequest.PackageId, out var valueOfPackageId)) urlParam.Add("package_id", valueOfPackageId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills/{skill_id}/packages/{package_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteSkillPackageRequest);
            var response = await DoHttpRequestAsync("DELETE", request);
            return JsonUtils.DeSerializeNull<DeleteSkillPackageResponse>(response);
        }

        public AsyncInvoker<DeleteSkillPackageResponse> DeleteSkillPackageAsyncInvoker(DeleteSkillPackageRequest deleteSkillPackageRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteSkillPackageRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            if (StringUtils.TryConvertToNonEmptyString(deleteSkillPackageRequest.PackageId, out var valueOfPackageId)) urlParam.Add("package_id", valueOfPackageId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills/{skill_id}/packages/{package_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteSkillPackageRequest);
            return new AsyncInvoker<DeleteSkillPackageResponse>(this, "DELETE", request, JsonUtils.DeSerializeNull<DeleteSkillPackageResponse>);
        }
        
        /// <summary>
        /// 扩展技能包区域
        ///
        /// 为企业自研技能包扩展新的OBS区域。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExpandSkillPackageRegionResponse> ExpandSkillPackageRegionAsync(ExpandSkillPackageRegionRequest expandSkillPackageRegionRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(expandSkillPackageRegionRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            if (StringUtils.TryConvertToNonEmptyString(expandSkillPackageRegionRequest.PackageId, out var valueOfPackageId)) urlParam.Add("package_id", valueOfPackageId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills/{skill_id}/packages/{package_id}/regions", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", expandSkillPackageRegionRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ExpandSkillPackageRegionResponse>(response);
        }

        public AsyncInvoker<ExpandSkillPackageRegionResponse> ExpandSkillPackageRegionAsyncInvoker(ExpandSkillPackageRegionRequest expandSkillPackageRegionRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(expandSkillPackageRegionRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            if (StringUtils.TryConvertToNonEmptyString(expandSkillPackageRegionRequest.PackageId, out var valueOfPackageId)) urlParam.Add("package_id", valueOfPackageId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills/{skill_id}/packages/{package_id}/regions", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", expandSkillPackageRegionRequest);
            return new AsyncInvoker<ExpandSkillPackageRegionResponse>(this, "POST", request, JsonUtils.DeSerialize<ExpandSkillPackageRegionResponse>);
        }
        
        /// <summary>
        /// 查询公共技能包列表（只读）
        ///
        /// 企业租户查询公共技能的技能包列表（只读）。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListCommonSkillPackagesResponse> ListCommonSkillPackagesAsync(ListCommonSkillPackagesRequest listCommonSkillPackagesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listCommonSkillPackagesRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/common-skills/{skill_id}/packages", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listCommonSkillPackagesRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListCommonSkillPackagesResponse>(response);
        }

        public AsyncInvoker<ListCommonSkillPackagesResponse> ListCommonSkillPackagesAsyncInvoker(ListCommonSkillPackagesRequest listCommonSkillPackagesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listCommonSkillPackagesRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/common-skills/{skill_id}/packages", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listCommonSkillPackagesRequest);
            return new AsyncInvoker<ListCommonSkillPackagesResponse>(this, "GET", request, JsonUtils.DeSerialize<ListCommonSkillPackagesResponse>);
        }
        
        /// <summary>
        /// 查询技能包列表
        ///
        /// 查询企业自研技能的技能包列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListSkillPackagesResponse> ListSkillPackagesAsync(ListSkillPackagesRequest listSkillPackagesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listSkillPackagesRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills/{skill_id}/packages", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listSkillPackagesRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListSkillPackagesResponse>(response);
        }

        public AsyncInvoker<ListSkillPackagesResponse> ListSkillPackagesAsyncInvoker(ListSkillPackagesRequest listSkillPackagesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listSkillPackagesRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills/{skill_id}/packages", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listSkillPackagesRequest);
            return new AsyncInvoker<ListSkillPackagesResponse>(this, "GET", request, JsonUtils.DeSerialize<ListSkillPackagesResponse>);
        }
        
        /// <summary>
        /// 移除技能包区域
        ///
        /// 批量移除企业自研技能包的OBS区域。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<RemoveSkillPackageRegionResponse> RemoveSkillPackageRegionAsync(RemoveSkillPackageRegionRequest removeSkillPackageRegionRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(removeSkillPackageRegionRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            if (StringUtils.TryConvertToNonEmptyString(removeSkillPackageRegionRequest.PackageId, out var valueOfPackageId)) urlParam.Add("package_id", valueOfPackageId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills/{skill_id}/packages/{package_id}/regions/delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", removeSkillPackageRegionRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<RemoveSkillPackageRegionResponse>(response);
        }

        public AsyncInvoker<RemoveSkillPackageRegionResponse> RemoveSkillPackageRegionAsyncInvoker(RemoveSkillPackageRegionRequest removeSkillPackageRegionRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(removeSkillPackageRegionRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            if (StringUtils.TryConvertToNonEmptyString(removeSkillPackageRegionRequest.PackageId, out var valueOfPackageId)) urlParam.Add("package_id", valueOfPackageId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills/{skill_id}/packages/{package_id}/regions/delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", removeSkillPackageRegionRequest);
            return new AsyncInvoker<RemoveSkillPackageRegionResponse>(this, "POST", request, JsonUtils.DeSerialize<RemoveSkillPackageRegionResponse>);
        }
        
        /// <summary>
        /// 查询公共技能包详情（只读）
        ///
        /// 企业租户查询公共技能的技能包详情（只读）。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowCommonSkillPackageResponse> ShowCommonSkillPackageAsync(ShowCommonSkillPackageRequest showCommonSkillPackageRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showCommonSkillPackageRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            if (StringUtils.TryConvertToNonEmptyString(showCommonSkillPackageRequest.PackageId, out var valueOfPackageId)) urlParam.Add("package_id", valueOfPackageId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/common-skills/{skill_id}/packages/{package_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showCommonSkillPackageRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowCommonSkillPackageResponse>(response);
        }

        public AsyncInvoker<ShowCommonSkillPackageResponse> ShowCommonSkillPackageAsyncInvoker(ShowCommonSkillPackageRequest showCommonSkillPackageRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showCommonSkillPackageRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            if (StringUtils.TryConvertToNonEmptyString(showCommonSkillPackageRequest.PackageId, out var valueOfPackageId)) urlParam.Add("package_id", valueOfPackageId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/common-skills/{skill_id}/packages/{package_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showCommonSkillPackageRequest);
            return new AsyncInvoker<ShowCommonSkillPackageResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowCommonSkillPackageResponse>);
        }
        
        /// <summary>
        /// 查询技能包详情
        ///
        /// 查询企业自研技能的技能包详情。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowSkillPackageResponse> ShowSkillPackageAsync(ShowSkillPackageRequest showSkillPackageRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showSkillPackageRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            if (StringUtils.TryConvertToNonEmptyString(showSkillPackageRequest.PackageId, out var valueOfPackageId)) urlParam.Add("package_id", valueOfPackageId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills/{skill_id}/packages/{package_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showSkillPackageRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowSkillPackageResponse>(response);
        }

        public AsyncInvoker<ShowSkillPackageResponse> ShowSkillPackageAsyncInvoker(ShowSkillPackageRequest showSkillPackageRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showSkillPackageRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            if (StringUtils.TryConvertToNonEmptyString(showSkillPackageRequest.PackageId, out var valueOfPackageId)) urlParam.Add("package_id", valueOfPackageId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills/{skill_id}/packages/{package_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showSkillPackageRequest);
            return new AsyncInvoker<ShowSkillPackageResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowSkillPackageResponse>);
        }
        
        /// <summary>
        /// 更新技能包
        ///
        /// 更新企业自研技能的技能包信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateSkillPackageResponse> UpdateSkillPackageAsync(UpdateSkillPackageRequest updateSkillPackageRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateSkillPackageRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            if (StringUtils.TryConvertToNonEmptyString(updateSkillPackageRequest.PackageId, out var valueOfPackageId)) urlParam.Add("package_id", valueOfPackageId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills/{skill_id}/packages/{package_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateSkillPackageRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerialize<UpdateSkillPackageResponse>(response);
        }

        public AsyncInvoker<UpdateSkillPackageResponse> UpdateSkillPackageAsyncInvoker(UpdateSkillPackageRequest updateSkillPackageRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateSkillPackageRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            if (StringUtils.TryConvertToNonEmptyString(updateSkillPackageRequest.PackageId, out var valueOfPackageId)) urlParam.Add("package_id", valueOfPackageId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills/{skill_id}/packages/{package_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateSkillPackageRequest);
            return new AsyncInvoker<UpdateSkillPackageResponse>(this, "PUT", request, JsonUtils.DeSerialize<UpdateSkillPackageResponse>);
        }
        
        /// <summary>
        /// 创建企业自研技能
        ///
        /// 创建企业自研技能，支持同时上传技能包。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateSkillResponse> CreateSkillAsync(CreateSkillRequest createSkillRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createSkillRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreateSkillResponse>(response);
        }

        public AsyncInvoker<CreateSkillResponse> CreateSkillAsyncInvoker(CreateSkillRequest createSkillRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createSkillRequest);
            return new AsyncInvoker<CreateSkillResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateSkillResponse>);
        }
        
        /// <summary>
        /// 删除企业自研技能
        ///
        /// 删除企业自研技能。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteSkillResponse> DeleteSkillAsync(DeleteSkillRequest deleteSkillRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteSkillRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills/{skill_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteSkillRequest);
            var response = await DoHttpRequestAsync("DELETE", request);
            return JsonUtils.DeSerializeNull<DeleteSkillResponse>(response);
        }

        public AsyncInvoker<DeleteSkillResponse> DeleteSkillAsyncInvoker(DeleteSkillRequest deleteSkillRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteSkillRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills/{skill_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteSkillRequest);
            return new AsyncInvoker<DeleteSkillResponse>(this, "DELETE", request, JsonUtils.DeSerializeNull<DeleteSkillResponse>);
        }
        
        /// <summary>
        /// 查询企业自研技能列表
        ///
        /// 查询企业自研技能列表，支持按分类、状态过滤。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListSkillsResponse> ListSkillsAsync(ListSkillsRequest listSkillsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listSkillsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListSkillsResponse>(response);
        }

        public AsyncInvoker<ListSkillsResponse> ListSkillsAsyncInvoker(ListSkillsRequest listSkillsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listSkillsRequest);
            return new AsyncInvoker<ListSkillsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListSkillsResponse>);
        }
        
        /// <summary>
        /// 查询企业自研技能详情
        ///
        /// 查询企业自研技能详情，包含技能包摘要列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowSkillResponse> ShowSkillAsync(ShowSkillRequest showSkillRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showSkillRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills/{skill_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showSkillRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowSkillResponse>(response);
        }

        public AsyncInvoker<ShowSkillResponse> ShowSkillAsyncInvoker(ShowSkillRequest showSkillRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showSkillRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills/{skill_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showSkillRequest);
            return new AsyncInvoker<ShowSkillResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowSkillResponse>);
        }
        
        /// <summary>
        /// 更新企业自研技能
        ///
        /// 更新企业自研技能信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateSkillResponse> UpdateSkillAsync(UpdateSkillRequest updateSkillRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateSkillRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills/{skill_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateSkillRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerialize<UpdateSkillResponse>(response);
        }

        public AsyncInvoker<UpdateSkillResponse> UpdateSkillAsyncInvoker(UpdateSkillRequest updateSkillRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateSkillRequest.SkillId, out var valueOfSkillId)) urlParam.Add("skill_id", valueOfSkillId);
            var urlPath = HttpUtils.AddUrlPath("/v3/ai-agents/skills/{skill_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateSkillRequest);
            return new AsyncInvoker<UpdateSkillResponse>(this, "PUT", request, JsonUtils.DeSerialize<UpdateSkillResponse>);
        }
        
        /// <summary>
        /// 批量创建快照
        ///
        /// 批量创建快照。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchCreateDesktopSnapshotResponse> BatchCreateDesktopSnapshotAsync(BatchCreateDesktopSnapshotRequest batchCreateDesktopSnapshotRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/snapshots/batch-create", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchCreateDesktopSnapshotRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<BatchCreateDesktopSnapshotResponse>(response);
        }

        public AsyncInvoker<BatchCreateDesktopSnapshotResponse> BatchCreateDesktopSnapshotAsyncInvoker(BatchCreateDesktopSnapshotRequest batchCreateDesktopSnapshotRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/snapshots/batch-create", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchCreateDesktopSnapshotRequest);
            return new AsyncInvoker<BatchCreateDesktopSnapshotResponse>(this, "POST", request, JsonUtils.DeSerialize<BatchCreateDesktopSnapshotResponse>);
        }
        
        /// <summary>
        /// 批量删除快照
        ///
        /// 批量删除快照。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchDeleteDesktopSnapshotResponse> BatchDeleteDesktopSnapshotAsync(BatchDeleteDesktopSnapshotRequest batchDeleteDesktopSnapshotRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/snapshots/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteDesktopSnapshotRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<BatchDeleteDesktopSnapshotResponse>(response);
        }

        public AsyncInvoker<BatchDeleteDesktopSnapshotResponse> BatchDeleteDesktopSnapshotAsyncInvoker(BatchDeleteDesktopSnapshotRequest batchDeleteDesktopSnapshotRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/snapshots/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteDesktopSnapshotRequest);
            return new AsyncInvoker<BatchDeleteDesktopSnapshotResponse>(this, "POST", request, JsonUtils.DeSerialize<BatchDeleteDesktopSnapshotResponse>);
        }
        
        /// <summary>
        /// 批量恢复快照
        ///
        /// 批量恢快照。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchRestoreDesktopSnapshotResponse> BatchRestoreDesktopSnapshotAsync(BatchRestoreDesktopSnapshotRequest batchRestoreDesktopSnapshotRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/snapshots/batch-restore", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchRestoreDesktopSnapshotRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<BatchRestoreDesktopSnapshotResponse>(response);
        }

        public AsyncInvoker<BatchRestoreDesktopSnapshotResponse> BatchRestoreDesktopSnapshotAsyncInvoker(BatchRestoreDesktopSnapshotRequest batchRestoreDesktopSnapshotRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/snapshots/batch-restore", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchRestoreDesktopSnapshotRequest);
            return new AsyncInvoker<BatchRestoreDesktopSnapshotResponse>(this, "POST", request, JsonUtils.DeSerialize<BatchRestoreDesktopSnapshotResponse>);
        }
        
        /// <summary>
        /// 查询快照列表
        ///
        /// 查询快照列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListDesktopSnapshotResponse> ListDesktopSnapshotAsync(ListDesktopSnapshotRequest listDesktopSnapshotRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/snapshots", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopSnapshotRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListDesktopSnapshotResponse>(response);
        }

        public AsyncInvoker<ListDesktopSnapshotResponse> ListDesktopSnapshotAsyncInvoker(ListDesktopSnapshotRequest listDesktopSnapshotRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/snapshots", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopSnapshotRequest);
            return new AsyncInvoker<ListDesktopSnapshotResponse>(this, "GET", request, JsonUtils.DeSerialize<ListDesktopSnapshotResponse>);
        }
        
        /// <summary>
        /// 查询限速配额
        ///
        /// 查询租户的限速配额信息，支持按站点过滤。未配置的站点返回默认值100MB/s。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowSpeedLimitQuotasResponse> ShowSpeedLimitQuotasAsync(ShowSpeedLimitQuotasRequest showSpeedLimitQuotasRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/sites/bandwidth-quota/configurations", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showSpeedLimitQuotasRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowSpeedLimitQuotasResponse>(response);
        }

        public AsyncInvoker<ShowSpeedLimitQuotasResponse> ShowSpeedLimitQuotasAsyncInvoker(ShowSpeedLimitQuotasRequest showSpeedLimitQuotasRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/sites/bandwidth-quota/configurations", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showSpeedLimitQuotasRequest);
            return new AsyncInvoker<ShowSpeedLimitQuotasResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowSpeedLimitQuotasResponse>);
        }
        
        /// <summary>
        /// 更新限速配额
        ///
        /// 更新租户的限速配额信息，支持批量upsert操作。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateSpeedLimitQuotasResponse> UpdateSpeedLimitQuotasAsync(UpdateSpeedLimitQuotasRequest updateSpeedLimitQuotasRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/sites/bandwidth-quota/configurations", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateSpeedLimitQuotasRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerialize<UpdateSpeedLimitQuotasResponse>(response);
        }

        public AsyncInvoker<UpdateSpeedLimitQuotasResponse> UpdateSpeedLimitQuotasAsyncInvoker(UpdateSpeedLimitQuotasRequest updateSpeedLimitQuotasRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/sites/bandwidth-quota/configurations", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateSpeedLimitQuotasRequest);
            return new AsyncInvoker<UpdateSpeedLimitQuotasResponse>(this, "PUT", request, JsonUtils.DeSerialize<UpdateSpeedLimitQuotasResponse>);
        }
        
        /// <summary>
        /// 新增通知规则
        ///
        /// 新增对应指标的通知规则;对应指标满足相应的规则条件时发送通知
        /// 同一指标的规则不允许重复;
        /// 统计指标名称，目前仅支持固定值：desktop_idle_duration
        ///   * &#x60;desktop_idle_duration&#x60; -  桌面空闲时长, 仅允许设置 &#39;&gt;&#x3D;&#39; 阈值
        /// 注：需先为云服务添加委托授权，否则无法正常发送通知到SMN
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<AddMetricNotifyRuleResponse> AddMetricNotifyRuleAsync(AddMetricNotifyRuleRequest addMetricNotifyRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics/notify-rules", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json;charset=UTF-8", addMetricNotifyRuleRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<AddMetricNotifyRuleResponse>(response);
        }

        public AsyncInvoker<AddMetricNotifyRuleResponse> AddMetricNotifyRuleAsyncInvoker(AddMetricNotifyRuleRequest addMetricNotifyRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics/notify-rules", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json;charset=UTF-8", addMetricNotifyRuleRequest);
            return new AsyncInvoker<AddMetricNotifyRuleResponse>(this, "POST", request, JsonUtils.DeSerialize<AddMetricNotifyRuleResponse>);
        }
        
        /// <summary>
        /// 删除通知规则
        ///
        /// 删除对应指标的通知规则;对应指标满足相应的规则条件时发送通知
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteMetricNotifyRuleResponse> DeleteMetricNotifyRuleAsync(DeleteMetricNotifyRuleRequest deleteMetricNotifyRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteMetricNotifyRuleRequest.RuleId, out var valueOfRuleId)) urlParam.Add("rule_id", valueOfRuleId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics/notify-rules/{rule_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteMetricNotifyRuleRequest);
            var response = await DoHttpRequestAsync("DELETE", request);
            return JsonUtils.DeSerializeNull<DeleteMetricNotifyRuleResponse>(response);
        }

        public AsyncInvoker<DeleteMetricNotifyRuleResponse> DeleteMetricNotifyRuleAsyncInvoker(DeleteMetricNotifyRuleRequest deleteMetricNotifyRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteMetricNotifyRuleRequest.RuleId, out var valueOfRuleId)) urlParam.Add("rule_id", valueOfRuleId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics/notify-rules/{rule_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteMetricNotifyRuleRequest);
            return new AsyncInvoker<DeleteMetricNotifyRuleResponse>(this, "DELETE", request, JsonUtils.DeSerializeNull<DeleteMetricNotifyRuleResponse>);
        }
        
        /// <summary>
        /// 导出云应用接入统计数据
        ///
        /// 创建云应用接入统计导出任务，仅能导出最近30天的数据。创建后根据taskId调用ListExportTasks查询任务状态，调用DownloadExportFile下载导出文件。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExportAppUserAccessDataResponse> ExportAppUserAccessDataAsync(ExportAppUserAccessDataRequest exportAppUserAccessDataRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics/metrics/app-user-access/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json;charset=UTF-8", exportAppUserAccessDataRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ExportAppUserAccessDataResponse>(response);
        }

        public AsyncInvoker<ExportAppUserAccessDataResponse> ExportAppUserAccessDataAsyncInvoker(ExportAppUserAccessDataRequest exportAppUserAccessDataRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics/metrics/app-user-access/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json;charset=UTF-8", exportAppUserAccessDataRequest);
            return new AsyncInvoker<ExportAppUserAccessDataResponse>(this, "POST", request, JsonUtils.DeSerialize<ExportAppUserAccessDataResponse>);
        }
        
        /// <summary>
        /// 查询云应用接入统计数据
        ///
        /// 查询云应用接入统计数据，一次最多查询30天，支持最近30天的数据查询。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListAppUserAccessDataResponse> ListAppUserAccessDataAsync(ListAppUserAccessDataRequest listAppUserAccessDataRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics/metrics/app-user-access", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAppUserAccessDataRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListAppUserAccessDataResponse>(response);
        }

        public AsyncInvoker<ListAppUserAccessDataResponse> ListAppUserAccessDataAsyncInvoker(ListAppUserAccessDataRequest listAppUserAccessDataRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics/metrics/app-user-access", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listAppUserAccessDataRequest);
            return new AsyncInvoker<ListAppUserAccessDataResponse>(this, "GET", request, JsonUtils.DeSerialize<ListAppUserAccessDataResponse>);
        }
        
        /// <summary>
        /// 查询桌面使用情况统计数据
        ///
        /// 查询桌面使用统计信息;
        /// 云服务每天凌晨02:00进行聚合运算前一天00:00:00~23:59:59的使用时长,并将周期范围内的数据聚合到周期边界上
        /// 跨天的记录会按照统计周期进行计算
        /// 假设一天内桌面登录多次，09:00~12:00,13:00~21:00,22:00~01:00(次日):
        /// 则当天的累计使用时长数据会被汇聚到23:59:59这个点;总使用时长为 3hours(09:00~12:00)+8hours(13:00~21:00)+2hours(22:00~00:00)
        /// 仅能查询最近180天已进行汇聚计算的数据
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListDesktopUsageMetricResponse> ListDesktopUsageMetricAsync(ListDesktopUsageMetricRequest listDesktopUsageMetricRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics/metrics/desktops", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopUsageMetricRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListDesktopUsageMetricResponse>(response);
        }

        public AsyncInvoker<ListDesktopUsageMetricResponse> ListDesktopUsageMetricAsyncInvoker(ListDesktopUsageMetricRequest listDesktopUsageMetricRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics/metrics/desktops", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopUsageMetricRequest);
            return new AsyncInvoker<ListDesktopUsageMetricResponse>(this, "GET", request, JsonUtils.DeSerialize<ListDesktopUsageMetricResponse>);
        }
        
        /// <summary>
        /// 桌面统计
        ///
        /// 统计租户下的普通桌面、桌面池状态，默认仅统计总数。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListDesktopsStatisticsResponse> ListDesktopsStatisticsAsync(ListDesktopsStatisticsRequest listDesktopsStatisticsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopsStatisticsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListDesktopsStatisticsResponse>(response);
        }

        public AsyncInvoker<ListDesktopsStatisticsResponse> ListDesktopsStatisticsAsyncInvoker(ListDesktopsStatisticsRequest listDesktopsStatisticsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listDesktopsStatisticsRequest);
            return new AsyncInvoker<ListDesktopsStatisticsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListDesktopsStatisticsResponse>);
        }
        
        /// <summary>
        /// 登录状态统计
        ///
        /// 查询租户桌面登录状态统计。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListLoginStateResponse> ListLoginStateAsync(ListLoginStateRequest listLoginStateRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/statistics/login-state", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listLoginStateRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListLoginStateResponse>(response);
        }

        public AsyncInvoker<ListLoginStateResponse> ListLoginStateAsyncInvoker(ListLoginStateRequest listLoginStateRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/statistics/login-state", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listLoginStateRequest);
            return new AsyncInvoker<ListLoginStateResponse>(this, "GET", request, JsonUtils.DeSerialize<ListLoginStateResponse>);
        }
        
        /// <summary>
        /// 查询对应指标维度是否存在满足通知规则的记录
        ///
        /// 查询对应指标维度是否存在满足通知规则的记录;
        /// 查询结果仅表示满足相应指标维度下对应通知规则可产生的通知记录
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListMetricNotifyRecordResponse> ListMetricNotifyRecordAsync(ListMetricNotifyRecordRequest listMetricNotifyRecordRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics/notification-records", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listMetricNotifyRecordRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListMetricNotifyRecordResponse>(response);
        }

        public AsyncInvoker<ListMetricNotifyRecordResponse> ListMetricNotifyRecordAsyncInvoker(ListMetricNotifyRecordRequest listMetricNotifyRecordRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics/notification-records", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listMetricNotifyRecordRequest);
            return new AsyncInvoker<ListMetricNotifyRecordResponse>(this, "GET", request, JsonUtils.DeSerialize<ListMetricNotifyRecordResponse>);
        }
        
        /// <summary>
        /// 查询通知规则
        ///
        /// 查询对应指标的通知规则;。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListMetricNotifyRuleResponse> ListMetricNotifyRuleAsync(ListMetricNotifyRuleRequest listMetricNotifyRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics/notify-rules", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listMetricNotifyRuleRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListMetricNotifyRuleResponse>(response);
        }

        public AsyncInvoker<ListMetricNotifyRuleResponse> ListMetricNotifyRuleAsyncInvoker(ListMetricNotifyRuleRequest listMetricNotifyRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics/notify-rules", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listMetricNotifyRuleRequest);
            return new AsyncInvoker<ListMetricNotifyRuleResponse>(this, "GET", request, JsonUtils.DeSerialize<ListMetricNotifyRuleResponse>);
        }
        
        /// <summary>
        /// 查询指标
        ///
        /// 查询指标。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListMetricsResponse> ListMetricsAsync(ListMetricsRequest listMetricsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics/metrics", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listMetricsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            var listMetricsResponse = JsonUtils.DeSerializeNull<ListMetricsResponse>(response);
            listMetricsResponse.Body = JsonUtils.DeSerializeList<Metric>(response);
            return listMetricsResponse;
        }

        public AsyncInvoker<ListMetricsResponse> ListMetricsAsyncInvoker(ListMetricsRequest listMetricsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics/metrics", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listMetricsRequest);
            return new AsyncInvoker<ListMetricsResponse>(this, "GET", request, response =>
            {
                var listMetricsResponse = JsonUtils.DeSerializeNull<ListMetricsResponse>(response);
                listMetricsResponse.Body = JsonUtils.DeSerializeList<Metric>(response);
                return listMetricsResponse;
            });
        }
        
        /// <summary>
        /// 查询指标趋势
        ///
        /// 查询指标趋势。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListMetricsTrendResponse> ListMetricsTrendAsync(ListMetricsTrendRequest listMetricsTrendRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics/metrics/trend", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listMetricsTrendRequest);
            var response = await DoHttpRequestAsync("GET", request);
            var listMetricsTrendResponse = JsonUtils.DeSerializeNull<ListMetricsTrendResponse>(response);
            listMetricsTrendResponse.Body = JsonUtils.DeSerializeList<MetricsWithTime>(response);
            return listMetricsTrendResponse;
        }

        public AsyncInvoker<ListMetricsTrendResponse> ListMetricsTrendAsyncInvoker(ListMetricsTrendRequest listMetricsTrendRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics/metrics/trend", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listMetricsTrendRequest);
            return new AsyncInvoker<ListMetricsTrendResponse>(this, "GET", request, response =>
            {
                var listMetricsTrendResponse = JsonUtils.DeSerializeNull<ListMetricsTrendResponse>(response);
                listMetricsTrendResponse.Body = JsonUtils.DeSerializeList<MetricsWithTime>(response);
                return listMetricsTrendResponse;
            });
        }
        
        /// <summary>
        /// 运行状态统计
        ///
        /// 租户桌面运行状态统计。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListRunStateResponse> ListRunStateAsync(ListRunStateRequest listRunStateRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/statistics/run-state", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listRunStateRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListRunStateResponse>(response);
        }

        public AsyncInvoker<ListRunStateResponse> ListRunStateAsyncInvoker(ListRunStateRequest listRunStateRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/statistics/run-state", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listRunStateRequest);
            return new AsyncInvoker<ListRunStateResponse>(this, "GET", request, JsonUtils.DeSerialize<ListRunStateResponse>);
        }
        
        /// <summary>
        /// 查询在指定时间段未使用的桌面
        ///
        /// 查询在指定时间段未使用的桌面。已废弃，不推荐使用。统计数据推荐使用[查询桌面使用情况统计数据接口](https://console.huaweicloud.com/apiexplorer/#/openapi/Workspace/doc?api&#x3D;ListDesktopUsageMetric)和[查询用户使用统计数据接口](https://console.huaweicloud.com/apiexplorer/#/openapi/Workspace/doc?api&#x3D;ListUserUsageMetric)。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListUnusedDesktopsResponse> ListUnusedDesktopsAsync(ListUnusedDesktopsRequest listUnusedDesktopsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/statistics/unused", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listUnusedDesktopsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListUnusedDesktopsResponse>(response);
        }

        public AsyncInvoker<ListUnusedDesktopsResponse> ListUnusedDesktopsAsyncInvoker(ListUnusedDesktopsRequest listUnusedDesktopsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/statistics/unused", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listUnusedDesktopsRequest);
            return new AsyncInvoker<ListUnusedDesktopsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListUnusedDesktopsResponse>);
        }
        
        /// <summary>
        /// 查询使用桌面的时长
        ///
        /// 查询使用桌面的时长。已废弃，不推荐使用。统计数据推荐使用[查询桌面使用情况统计数据接口](https://console.huaweicloud.com/apiexplorer/#/openapi/Workspace/doc?api&#x3D;ListDesktopUsageMetric)和[查询用户使用统计数据接口](https://console.huaweicloud.com/apiexplorer/#/openapi/Workspace/doc?api&#x3D;ListUserUsageMetric)。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListUsedDesktopInfoResponse> ListUsedDesktopInfoAsync(ListUsedDesktopInfoRequest listUsedDesktopInfoRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/statistics/used", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listUsedDesktopInfoRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ListUsedDesktopInfoResponse>(response);
        }

        public AsyncInvoker<ListUsedDesktopInfoResponse> ListUsedDesktopInfoAsyncInvoker(ListUsedDesktopInfoRequest listUsedDesktopInfoRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/statistics/used", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listUsedDesktopInfoRequest);
            return new AsyncInvoker<ListUsedDesktopInfoResponse>(this, "POST", request, JsonUtils.DeSerialize<ListUsedDesktopInfoResponse>);
        }
        
        /// <summary>
        /// 查询用户使用统计数据
        ///
        /// 查询用户使用统计信息;
        /// 最多查询30天内的数据;
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListUserUsageMetricResponse> ListUserUsageMetricAsync(ListUserUsageMetricRequest listUserUsageMetricRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics/metrics/users", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listUserUsageMetricRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListUserUsageMetricResponse>(response);
        }

        public AsyncInvoker<ListUserUsageMetricResponse> ListUserUsageMetricAsyncInvoker(ListUserUsageMetricRequest listUserUsageMetricRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics/metrics/users", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listUserUsageMetricRequest);
            return new AsyncInvoker<ListUserUsageMetricResponse>(this, "GET", request, JsonUtils.DeSerialize<ListUserUsageMetricResponse>);
        }
        
        /// <summary>
        /// 查询指标环比值
        ///
        /// 查询指标环比值。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowGrowthRateResponse> ShowGrowthRateAsync(ShowGrowthRateRequest showGrowthRateRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics/growth-rate", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showGrowthRateRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowGrowthRateResponse>(response);
        }

        public AsyncInvoker<ShowGrowthRateResponse> ShowGrowthRateAsyncInvoker(ShowGrowthRateRequest showGrowthRateRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics/growth-rate", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showGrowthRateRequest);
            return new AsyncInvoker<ShowGrowthRateResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowGrowthRateResponse>);
        }
        
        /// <summary>
        /// 查询接入云桌面或云应用各阶段时长数据
        ///
        /// 查询接入云桌面或云应用各阶段时长数据。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowUserAccessStagesResponse> ShowUserAccessStagesAsync(ShowUserAccessStagesRequest showUserAccessStagesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics/metrics/access-stages", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showUserAccessStagesRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowUserAccessStagesResponse>(response);
        }

        public AsyncInvoker<ShowUserAccessStagesResponse> ShowUserAccessStagesAsyncInvoker(ShowUserAccessStagesRequest showUserAccessStagesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics/metrics/access-stages", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showUserAccessStagesRequest);
            return new AsyncInvoker<ShowUserAccessStagesResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowUserAccessStagesResponse>);
        }
        
        /// <summary>
        /// 更新通知规则
        ///
        /// 更新对应指标的通知规则;对应指标满足相应的规则条件时发送通知。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateMetricNotifyRuleResponse> UpdateMetricNotifyRuleAsync(UpdateMetricNotifyRuleRequest updateMetricNotifyRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateMetricNotifyRuleRequest.RuleId, out var valueOfRuleId)) urlParam.Add("rule_id", valueOfRuleId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics/notify-rules/{rule_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json;charset=UTF-8", updateMetricNotifyRuleRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerialize<UpdateMetricNotifyRuleResponse>(response);
        }

        public AsyncInvoker<UpdateMetricNotifyRuleResponse> UpdateMetricNotifyRuleAsyncInvoker(UpdateMetricNotifyRuleRequest updateMetricNotifyRuleRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateMetricNotifyRuleRequest.RuleId, out var valueOfRuleId)) urlParam.Add("rule_id", valueOfRuleId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/statistics/notify-rules/{rule_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json;charset=UTF-8", updateMetricNotifyRuleRequest);
            return new AsyncInvoker<UpdateMetricNotifyRuleResponse>(this, "PUT", request, JsonUtils.DeSerialize<UpdateMetricNotifyRuleResponse>);
        }
        
        /// <summary>
        /// 导出桌面使用统计数据
        ///
        /// 导出桌面使用统计信息;
        /// 云服务每天凌晨02:00进行聚合运算前一天00:00:00~23:59:59的使用时长,并将周期范围内的数据聚合到周期边界上
        /// 跨天的记录会按照统计周期进行计算
        /// 假设一天内桌面登录多次，09:00~12:00,13:00~21:00,22:00~01:00(次日):
        /// 则当天的累计使用时长数据会被汇聚到23:59:59这个点;总使用时长为 3hours(09:00~12:00)+8hours(13:00~21:00)+2hours(22:00~00:00)
        /// 仅能导出最近180天已进行汇聚计算的数据
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExportDesktopUsageMetricNewResponse> ExportDesktopUsageMetricNewAsync(ExportDesktopUsageMetricNewRequest exportDesktopUsageMetricNewRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/{project_id}/statistics/metrics/desktops/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportDesktopUsageMetricNewRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ExportDesktopUsageMetricNewResponse>(response);
        }

        public AsyncInvoker<ExportDesktopUsageMetricNewResponse> ExportDesktopUsageMetricNewAsyncInvoker(ExportDesktopUsageMetricNewRequest exportDesktopUsageMetricNewRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/{project_id}/statistics/metrics/desktops/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportDesktopUsageMetricNewRequest);
            return new AsyncInvoker<ExportDesktopUsageMetricNewResponse>(this, "GET", request, JsonUtils.DeSerialize<ExportDesktopUsageMetricNewResponse>);
        }
        
        /// <summary>
        /// 导出用户使用统计数据
        ///
        /// 导出用户使用统计信息;
        /// 最多导出30天内的数据;
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExportUserUsageMetricNewResponse> ExportUserUsageMetricNewAsync(ExportUserUsageMetricNewRequest exportUserUsageMetricNewRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/{project_id}/statistics/metrics/users/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportUserUsageMetricNewRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ExportUserUsageMetricNewResponse>(response);
        }

        public AsyncInvoker<ExportUserUsageMetricNewResponse> ExportUserUsageMetricNewAsyncInvoker(ExportUserUsageMetricNewRequest exportUserUsageMetricNewRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/{project_id}/statistics/metrics/users/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportUserUsageMetricNewRequest);
            return new AsyncInvoker<ExportUserUsageMetricNewResponse>(this, "GET", request, JsonUtils.DeSerialize<ExportUserUsageMetricNewResponse>);
        }
        
        /// <summary>
        /// 根据子网id查询该子网下可用的ip
        ///
        /// 根据子网id查询该子网下可用的ip。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowAvailableIpResponse> ShowAvailableIpAsync(ShowAvailableIpRequest showAvailableIpRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showAvailableIpRequest.SubnetId, out var valueOfSubnetId)) urlParam.Add("subnet_id", valueOfSubnetId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/subnets/{subnet_id}/available-ip", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showAvailableIpRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowAvailableIpResponse>(response);
        }

        public AsyncInvoker<ShowAvailableIpResponse> ShowAvailableIpAsyncInvoker(ShowAvailableIpRequest showAvailableIpRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showAvailableIpRequest.SubnetId, out var valueOfSubnetId)) urlParam.Add("subnet_id", valueOfSubnetId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/subnets/{subnet_id}/available-ip", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showAvailableIpRequest);
            return new AsyncInvoker<ShowAvailableIpResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowAvailableIpResponse>);
        }
        
        /// <summary>
        /// 查询租户个性配置列表
        ///
        /// 查询租户个性配置列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListTenantConfigsResponse> ListTenantConfigsAsync(ListTenantConfigsRequest listTenantConfigsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/tenant-configs", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listTenantConfigsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListTenantConfigsResponse>(response);
        }

        public AsyncInvoker<ListTenantConfigsResponse> ListTenantConfigsAsyncInvoker(ListTenantConfigsRequest listTenantConfigsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/tenant-configs", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listTenantConfigsRequest);
            return new AsyncInvoker<ListTenantConfigsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListTenantConfigsResponse>);
        }
        
        /// <summary>
        /// 修改租户个性配置
        ///
        /// 租户个性配置修改。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateTenantConfigResponse> UpdateTenantConfigAsync(UpdateTenantConfigRequest updateTenantConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/tenant-configs", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateTenantConfigRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerializeNull<UpdateTenantConfigResponse>(response);
        }

        public AsyncInvoker<UpdateTenantConfigResponse> UpdateTenantConfigAsyncInvoker(UpdateTenantConfigRequest updateTenantConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/tenant-configs", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateTenantConfigRequest);
            return new AsyncInvoker<UpdateTenantConfigResponse>(this, "PUT", request, JsonUtils.DeSerializeNull<UpdateTenantConfigResponse>);
        }
        
        /// <summary>
        /// 导出客户端版本用户列表
        ///
        /// 创建客户端版本用户列表导出任务。创建后根据taskId调用ListExportTasks查询任务状态，调用DownloadExportFile下载导出文件。数据来源于离线统计表，每小时刷新一次。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExportClientVersionUsersResponse> ExportClientVersionUsersAsync(ExportClientVersionUsersRequest exportClientVersionUsersRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/list-by-version/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportClientVersionUsersRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ExportClientVersionUsersResponse>(response);
        }

        public AsyncInvoker<ExportClientVersionUsersResponse> ExportClientVersionUsersAsyncInvoker(ExportClientVersionUsersRequest exportClientVersionUsersRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/list-by-version/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportClientVersionUsersRequest);
            return new AsyncInvoker<ExportClientVersionUsersResponse>(this, "GET", request, JsonUtils.DeSerialize<ExportClientVersionUsersResponse>);
        }
        
        /// <summary>
        /// 查询客户端版本用户统计
        ///
        /// 根据租户ID和客户端版本号列表，统计每个版本号下的用户数量。数据来源于离线统计表，每小时刷新一次。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListClientVersionStatisticsResponse> ListClientVersionStatisticsAsync(ListClientVersionStatisticsRequest listClientVersionStatisticsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/statistics/by-version", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json;charset=UTF-8", listClientVersionStatisticsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ListClientVersionStatisticsResponse>(response);
        }

        public AsyncInvoker<ListClientVersionStatisticsResponse> ListClientVersionStatisticsAsyncInvoker(ListClientVersionStatisticsRequest listClientVersionStatisticsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/statistics/by-version", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json;charset=UTF-8", listClientVersionStatisticsRequest);
            return new AsyncInvoker<ListClientVersionStatisticsResponse>(this, "POST", request, JsonUtils.DeSerialize<ListClientVersionStatisticsResponse>);
        }
        
        /// <summary>
        /// 查询客户端版本用户列表
        ///
        /// 根据租户ID、客户端版本号和操作系统类型，分页查询使用该版本的用户列表，支持用户名模糊筛选。数据来源于离线统计表，每小时刷新一次。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListClientVersionUsersResponse> ListClientVersionUsersAsync(ListClientVersionUsersRequest listClientVersionUsersRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/list-by-version", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listClientVersionUsersRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListClientVersionUsersResponse>(response);
        }

        public AsyncInvoker<ListClientVersionUsersResponse> ListClientVersionUsersAsyncInvoker(ListClientVersionUsersRequest listClientVersionUsersRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/list-by-version", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listClientVersionUsersRequest);
            return new AsyncInvoker<ListClientVersionUsersResponse>(this, "GET", request, JsonUtils.DeSerialize<ListClientVersionUsersResponse>);
        }
        
        /// <summary>
        /// 创建升级策略
        ///
        /// 创建升级策略，同时支持关联应用对象。
        /// - 策略名称在当前项目下唯一
        /// - 创建后默认按优先级参与升级匹配
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateTenantUpgradeStrategyResponse> CreateTenantUpgradeStrategyAsync(CreateTenantUpgradeStrategyRequest createTenantUpgradeStrategyRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-strategy", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createTenantUpgradeStrategyRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreateTenantUpgradeStrategyResponse>(response);
        }

        public AsyncInvoker<CreateTenantUpgradeStrategyResponse> CreateTenantUpgradeStrategyAsyncInvoker(CreateTenantUpgradeStrategyRequest createTenantUpgradeStrategyRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-strategy", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createTenantUpgradeStrategyRequest);
            return new AsyncInvoker<CreateTenantUpgradeStrategyResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateTenantUpgradeStrategyResponse>);
        }
        
        /// <summary>
        /// 批量删除升级策略
        ///
        /// 批量删除升级策略。
        /// - 同时删除策略关联的应用对象信息
        /// - 删除后不可恢复
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteTenantUpgradeStrategyResponse> DeleteTenantUpgradeStrategyAsync(DeleteTenantUpgradeStrategyRequest deleteTenantUpgradeStrategyRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-strategy/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteTenantUpgradeStrategyRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<DeleteTenantUpgradeStrategyResponse>(response);
        }

        public AsyncInvoker<DeleteTenantUpgradeStrategyResponse> DeleteTenantUpgradeStrategyAsyncInvoker(DeleteTenantUpgradeStrategyRequest deleteTenantUpgradeStrategyRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-strategy/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteTenantUpgradeStrategyRequest);
            return new AsyncInvoker<DeleteTenantUpgradeStrategyResponse>(this, "POST", request, JsonUtils.DeSerialize<DeleteTenantUpgradeStrategyResponse>);
        }
        
        /// <summary>
        /// 导出升级策略列表
        ///
        /// 异步导出升级策略数据。
        /// - 支持按策略名称、策略类型、是否强制升级、启用状态条件筛选
        /// - 返回导出任务ID，通过任务ID查询导出结果
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExportTenantUpgradeStrategiesResponse> ExportTenantUpgradeStrategiesAsync(ExportTenantUpgradeStrategiesRequest exportTenantUpgradeStrategiesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-strategies/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportTenantUpgradeStrategiesRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ExportTenantUpgradeStrategiesResponse>(response);
        }

        public AsyncInvoker<ExportTenantUpgradeStrategiesResponse> ExportTenantUpgradeStrategiesAsyncInvoker(ExportTenantUpgradeStrategiesRequest exportTenantUpgradeStrategiesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-strategies/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportTenantUpgradeStrategiesRequest);
            return new AsyncInvoker<ExportTenantUpgradeStrategiesResponse>(this, "GET", request, JsonUtils.DeSerialize<ExportTenantUpgradeStrategiesResponse>);
        }
        
        /// <summary>
        /// 查询升级策略应用对象列表
        ///
        /// 分页查询指定策略下的应用对象列表。
        /// - 支持按应用对象名称模糊匹配
        /// - 按策略ID精确匹配
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListApplyObjectsResponse> ListApplyObjectsAsync(ListApplyObjectsRequest listApplyObjectsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listApplyObjectsRequest.StrategyId, out var valueOfStrategyId)) urlParam.Add("strategy_id", valueOfStrategyId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-strategy/{strategy_id}/apply-objects", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listApplyObjectsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListApplyObjectsResponse>(response);
        }

        public AsyncInvoker<ListApplyObjectsResponse> ListApplyObjectsAsyncInvoker(ListApplyObjectsRequest listApplyObjectsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listApplyObjectsRequest.StrategyId, out var valueOfStrategyId)) urlParam.Add("strategy_id", valueOfStrategyId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-strategy/{strategy_id}/apply-objects", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listApplyObjectsRequest);
            return new AsyncInvoker<ListApplyObjectsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListApplyObjectsResponse>);
        }
        
        /// <summary>
        /// 查询升级策略列表
        ///
        /// 分页查询升级策略列表。
        /// - 支持按策略名称（模糊/精确）、策略类型、是否强制升级、启用状态、优先级条件查询
        /// - 默认按优先级升序排序
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListTenantUpgradeStrategiesResponse> ListTenantUpgradeStrategiesAsync(ListTenantUpgradeStrategiesRequest listTenantUpgradeStrategiesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-strategies", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listTenantUpgradeStrategiesRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListTenantUpgradeStrategiesResponse>(response);
        }

        public AsyncInvoker<ListTenantUpgradeStrategiesResponse> ListTenantUpgradeStrategiesAsyncInvoker(ListTenantUpgradeStrategiesRequest listTenantUpgradeStrategiesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-strategies", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listTenantUpgradeStrategiesRequest);
            return new AsyncInvoker<ListTenantUpgradeStrategiesResponse>(this, "GET", request, JsonUtils.DeSerialize<ListTenantUpgradeStrategiesResponse>);
        }
        
        /// <summary>
        /// 批量更新升级策略应用对象
        ///
        /// 批量操作指定策略关联的应用对象。
        /// - 支持批量删除和批量新增两种操作类型
        /// - operate_type为1时执行批量删除，operate_type为2时执行批量新增
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateStrategyApplyObjectsResponse> UpdateStrategyApplyObjectsAsync(UpdateStrategyApplyObjectsRequest updateStrategyApplyObjectsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateStrategyApplyObjectsRequest.StrategyId, out var valueOfStrategyId)) urlParam.Add("strategy_id", valueOfStrategyId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-strategy/{strategy_id}/apply-objects", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateStrategyApplyObjectsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<UpdateStrategyApplyObjectsResponse>(response);
        }

        public AsyncInvoker<UpdateStrategyApplyObjectsResponse> UpdateStrategyApplyObjectsAsyncInvoker(UpdateStrategyApplyObjectsRequest updateStrategyApplyObjectsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateStrategyApplyObjectsRequest.StrategyId, out var valueOfStrategyId)) urlParam.Add("strategy_id", valueOfStrategyId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-strategy/{strategy_id}/apply-objects", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateStrategyApplyObjectsRequest);
            return new AsyncInvoker<UpdateStrategyApplyObjectsResponse>(this, "POST", request, JsonUtils.DeSerialize<UpdateStrategyApplyObjectsResponse>);
        }
        
        /// <summary>
        /// 修改升级策略
        ///
        /// 修改升级策略，同时支持更新关联的应用对象信息。
        /// - 仅传入的字段会被更新，未传入的字段保持不变
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateTenantUpgradeStrategyResponse> UpdateTenantUpgradeStrategyAsync(UpdateTenantUpgradeStrategyRequest updateTenantUpgradeStrategyRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateTenantUpgradeStrategyRequest.StrategyId, out var valueOfStrategyId)) urlParam.Add("strategy_id", valueOfStrategyId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-strategy/{strategy_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateTenantUpgradeStrategyRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerialize<UpdateTenantUpgradeStrategyResponse>(response);
        }

        public AsyncInvoker<UpdateTenantUpgradeStrategyResponse> UpdateTenantUpgradeStrategyAsyncInvoker(UpdateTenantUpgradeStrategyRequest updateTenantUpgradeStrategyRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateTenantUpgradeStrategyRequest.StrategyId, out var valueOfStrategyId)) urlParam.Add("strategy_id", valueOfStrategyId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-strategy/{strategy_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateTenantUpgradeStrategyRequest);
            return new AsyncInvoker<UpdateTenantUpgradeStrategyResponse>(this, "PUT", request, JsonUtils.DeSerialize<UpdateTenantUpgradeStrategyResponse>);
        }
        
        /// <summary>
        /// 查询版本列表
        ///
        /// 查询版本列表，支持按版本类型、版本号、操作系统类型、发布时间段、版本状态、版本说明条件查询。版本说明模糊查询会同时搜索SRE配置的版本说明和租户自定义的版本说明。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListTenantVersionConfigResponse> ListTenantVersionConfigAsync(ListTenantVersionConfigRequest listTenantVersionConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/version-config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listTenantVersionConfigRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListTenantVersionConfigResponse>(response);
        }

        public AsyncInvoker<ListTenantVersionConfigResponse> ListTenantVersionConfigAsyncInvoker(ListTenantVersionConfigRequest listTenantVersionConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/version-config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listTenantVersionConfigRequest);
            return new AsyncInvoker<ListTenantVersionConfigResponse>(this, "GET", request, JsonUtils.DeSerialize<ListTenantVersionConfigResponse>);
        }
        
        /// <summary>
        /// 查询版本详情
        ///
        /// 查询版本详情
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowTenantVersionConfigResponse> ShowTenantVersionConfigAsync(ShowTenantVersionConfigRequest showTenantVersionConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showTenantVersionConfigRequest.VersionConfigId, out var valueOfVersionConfigId)) urlParam.Add("version_config_id", valueOfVersionConfigId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/version-config/{version_config_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showTenantVersionConfigRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowTenantVersionConfigResponse>(response);
        }

        public AsyncInvoker<ShowTenantVersionConfigResponse> ShowTenantVersionConfigAsyncInvoker(ShowTenantVersionConfigRequest showTenantVersionConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(showTenantVersionConfigRequest.VersionConfigId, out var valueOfVersionConfigId)) urlParam.Add("version_config_id", valueOfVersionConfigId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/version-config/{version_config_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showTenantVersionConfigRequest);
            return new AsyncInvoker<ShowTenantVersionConfigResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowTenantVersionConfigResponse>);
        }
        
        /// <summary>
        /// 自定义版本配置
        ///
        /// 自定义版本配置（租户自定义客户端版本的描述和下载地址）
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateCustomVersionConfigResponse> UpdateCustomVersionConfigAsync(UpdateCustomVersionConfigRequest updateCustomVersionConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateCustomVersionConfigRequest.VersionConfigId, out var valueOfVersionConfigId)) urlParam.Add("version_config_id", valueOfVersionConfigId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/version-config/{version_config_id}/customization", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateCustomVersionConfigRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerialize<UpdateCustomVersionConfigResponse>(response);
        }

        public AsyncInvoker<UpdateCustomVersionConfigResponse> UpdateCustomVersionConfigAsyncInvoker(UpdateCustomVersionConfigRequest updateCustomVersionConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateCustomVersionConfigRequest.VersionConfigId, out var valueOfVersionConfigId)) urlParam.Add("version_config_id", valueOfVersionConfigId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/version-config/{version_config_id}/customization", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateCustomVersionConfigRequest);
            return new AsyncInvoker<UpdateCustomVersionConfigResponse>(this, "PUT", request, JsonUtils.DeSerialize<UpdateCustomVersionConfigResponse>);
        }
        
        /// <summary>
        /// 增加终端与桌面绑定配置
        ///
        /// 增加终端与桌面绑定配置。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateTerminalsBindingDesktopsResponse> CreateTerminalsBindingDesktopsAsync(CreateTerminalsBindingDesktopsRequest createTerminalsBindingDesktopsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/terminals/binding-desktops", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createTerminalsBindingDesktopsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<CreateTerminalsBindingDesktopsResponse>(response);
        }

        public AsyncInvoker<CreateTerminalsBindingDesktopsResponse> CreateTerminalsBindingDesktopsAsyncInvoker(CreateTerminalsBindingDesktopsRequest createTerminalsBindingDesktopsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/terminals/binding-desktops", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createTerminalsBindingDesktopsRequest);
            return new AsyncInvoker<CreateTerminalsBindingDesktopsResponse>(this, "POST", request, JsonUtils.DeSerializeNull<CreateTerminalsBindingDesktopsResponse>);
        }
        
        /// <summary>
        /// 删除终端与桌面绑定配置
        ///
        /// 删除终端与桌面绑定配置。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteTerminalsBindingDesktopsResponse> DeleteTerminalsBindingDesktopsAsync(DeleteTerminalsBindingDesktopsRequest deleteTerminalsBindingDesktopsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/terminals/binding-desktops/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteTerminalsBindingDesktopsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<DeleteTerminalsBindingDesktopsResponse>(response);
        }

        public AsyncInvoker<DeleteTerminalsBindingDesktopsResponse> DeleteTerminalsBindingDesktopsAsyncInvoker(DeleteTerminalsBindingDesktopsRequest deleteTerminalsBindingDesktopsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/terminals/binding-desktops/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteTerminalsBindingDesktopsRequest);
            return new AsyncInvoker<DeleteTerminalsBindingDesktopsResponse>(this, "POST", request, JsonUtils.DeSerialize<DeleteTerminalsBindingDesktopsResponse>);
        }
        
        /// <summary>
        /// 下载终端与桌面绑定模板
        ///
        /// 下载终端与桌面绑定模板。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExportTerminalsBindingDesktopsTemplateResponse> ExportTerminalsBindingDesktopsTemplateAsync(ExportTerminalsBindingDesktopsTemplateRequest exportTerminalsBindingDesktopsTemplateRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/terminals/binding-desktops/template", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportTerminalsBindingDesktopsTemplateRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ExportTerminalsBindingDesktopsTemplateResponse>(response);
        }

        public AsyncInvoker<ExportTerminalsBindingDesktopsTemplateResponse> ExportTerminalsBindingDesktopsTemplateAsyncInvoker(ExportTerminalsBindingDesktopsTemplateRequest exportTerminalsBindingDesktopsTemplateRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/terminals/binding-desktops/template", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportTerminalsBindingDesktopsTemplateRequest);
            return new AsyncInvoker<ExportTerminalsBindingDesktopsTemplateResponse>(this, "GET", request, JsonUtils.DeSerialize<ExportTerminalsBindingDesktopsTemplateResponse>);
        }
        
        /// <summary>
        /// 查询终端与桌面绑定配置列表
        ///
        /// 查询终端与桌面绑定配置列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListTerminalsBindingDesktopsResponse> ListTerminalsBindingDesktopsAsync(ListTerminalsBindingDesktopsRequest listTerminalsBindingDesktopsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/terminals/binding-desktops", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listTerminalsBindingDesktopsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListTerminalsBindingDesktopsResponse>(response);
        }

        public AsyncInvoker<ListTerminalsBindingDesktopsResponse> ListTerminalsBindingDesktopsAsyncInvoker(ListTerminalsBindingDesktopsRequest listTerminalsBindingDesktopsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/terminals/binding-desktops", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listTerminalsBindingDesktopsRequest);
            return new AsyncInvoker<ListTerminalsBindingDesktopsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListTerminalsBindingDesktopsResponse>);
        }
        
        /// <summary>
        /// 查询终端与桌面绑定的开关配置信息
        ///
        /// 查询终端与桌面绑定的开关配置信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListTerminalsBindingDesktopsConfigResponse> ListTerminalsBindingDesktopsConfigAsync(ListTerminalsBindingDesktopsConfigRequest listTerminalsBindingDesktopsConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/terminals/binding-desktops/config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listTerminalsBindingDesktopsConfigRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListTerminalsBindingDesktopsConfigResponse>(response);
        }

        public AsyncInvoker<ListTerminalsBindingDesktopsConfigResponse> ListTerminalsBindingDesktopsConfigAsyncInvoker(ListTerminalsBindingDesktopsConfigRequest listTerminalsBindingDesktopsConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/terminals/binding-desktops/config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listTerminalsBindingDesktopsConfigRequest);
            return new AsyncInvoker<ListTerminalsBindingDesktopsConfigResponse>(this, "GET", request, JsonUtils.DeSerialize<ListTerminalsBindingDesktopsConfigResponse>);
        }
        
        /// <summary>
        /// 修改终端与桌面绑定配置
        ///
        /// 修改终端与桌面绑定配置。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateTerminalsBindingDesktopsResponse> UpdateTerminalsBindingDesktopsAsync(UpdateTerminalsBindingDesktopsRequest updateTerminalsBindingDesktopsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/terminals/binding-desktops", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateTerminalsBindingDesktopsRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerializeNull<UpdateTerminalsBindingDesktopsResponse>(response);
        }

        public AsyncInvoker<UpdateTerminalsBindingDesktopsResponse> UpdateTerminalsBindingDesktopsAsyncInvoker(UpdateTerminalsBindingDesktopsRequest updateTerminalsBindingDesktopsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/terminals/binding-desktops", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateTerminalsBindingDesktopsRequest);
            return new AsyncInvoker<UpdateTerminalsBindingDesktopsResponse>(this, "PUT", request, JsonUtils.DeSerializeNull<UpdateTerminalsBindingDesktopsResponse>);
        }
        
        /// <summary>
        /// 设置终端与桌面绑定的开关配置
        ///
        /// 设置终端与桌面绑定的开关配置。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateTerminalsBindingDesktopsConfigResponse> UpdateTerminalsBindingDesktopsConfigAsync(UpdateTerminalsBindingDesktopsConfigRequest updateTerminalsBindingDesktopsConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/terminals/binding-desktops/config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateTerminalsBindingDesktopsConfigRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<UpdateTerminalsBindingDesktopsConfigResponse>(response);
        }

        public AsyncInvoker<UpdateTerminalsBindingDesktopsConfigResponse> UpdateTerminalsBindingDesktopsConfigAsyncInvoker(UpdateTerminalsBindingDesktopsConfigRequest updateTerminalsBindingDesktopsConfigRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/terminals/binding-desktops/config", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateTerminalsBindingDesktopsConfigRequest);
            return new AsyncInvoker<UpdateTerminalsBindingDesktopsConfigResponse>(this, "POST", request, JsonUtils.DeSerializeNull<UpdateTerminalsBindingDesktopsConfigResponse>);
        }
        
        /// <summary>
        /// 导出终端与桌面绑定配置excel
        ///
        /// 导出终端与桌面绑定配置excel。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExportTerminalsBindingDesktopsInfoNewResponse> ExportTerminalsBindingDesktopsInfoNewAsync(ExportTerminalsBindingDesktopsInfoNewRequest exportTerminalsBindingDesktopsInfoNewRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/{project_id}/terminals/binding-desktops/template/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportTerminalsBindingDesktopsInfoNewRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ExportTerminalsBindingDesktopsInfoNewResponse>(response);
        }

        public AsyncInvoker<ExportTerminalsBindingDesktopsInfoNewResponse> ExportTerminalsBindingDesktopsInfoNewAsyncInvoker(ExportTerminalsBindingDesktopsInfoNewRequest exportTerminalsBindingDesktopsInfoNewRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/{project_id}/terminals/binding-desktops/template/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportTerminalsBindingDesktopsInfoNewRequest);
            return new AsyncInvoker<ExportTerminalsBindingDesktopsInfoNewResponse>(this, "GET", request, JsonUtils.DeSerialize<ExportTerminalsBindingDesktopsInfoNewResponse>);
        }
        
        /// <summary>
        /// 批量删除历史升级记录详情
        ///
        /// 批量删除历史升级记录详情
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteUpgradeRecordDetailsResponse> DeleteUpgradeRecordDetailsAsync(DeleteUpgradeRecordDetailsRequest deleteUpgradeRecordDetailsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-record-details/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteUpgradeRecordDetailsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<DeleteUpgradeRecordDetailsResponse>(response);
        }

        public AsyncInvoker<DeleteUpgradeRecordDetailsResponse> DeleteUpgradeRecordDetailsAsyncInvoker(DeleteUpgradeRecordDetailsRequest deleteUpgradeRecordDetailsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/upgrade-record-details/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteUpgradeRecordDetailsRequest);
            return new AsyncInvoker<DeleteUpgradeRecordDetailsResponse>(this, "POST", request, JsonUtils.DeSerialize<DeleteUpgradeRecordDetailsResponse>);
        }
        
        /// <summary>
        /// 批量创建用户
        ///
        /// 该接口用于批量创建用户。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchCreateUsersResponse> BatchCreateUsersAsync(BatchCreateUsersRequest batchCreateUsersRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/batch-create", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchCreateUsersRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<BatchCreateUsersResponse>(response);
        }

        public AsyncInvoker<BatchCreateUsersResponse> BatchCreateUsersAsyncInvoker(BatchCreateUsersRequest batchCreateUsersRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/batch-create", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchCreateUsersRequest);
            return new AsyncInvoker<BatchCreateUsersResponse>(this, "POST", request, JsonUtils.DeSerializeNull<BatchCreateUsersResponse>);
        }
        
        /// <summary>
        /// 解绑OTP设备
        ///
        /// 该接口用于解绑用户的OTP设备。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchDeleteOtpDevicesResponse> BatchDeleteOtpDevicesAsync(BatchDeleteOtpDevicesRequest batchDeleteOtpDevicesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(batchDeleteOtpDevicesRequest.UserId, out var valueOfUserId)) urlParam.Add("user_id", valueOfUserId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/{user_id}/otp-devices", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteOtpDevicesRequest);
            var response = await DoHttpRequestAsync("DELETE", request);
            return JsonUtils.DeSerializeNull<BatchDeleteOtpDevicesResponse>(response);
        }

        public AsyncInvoker<BatchDeleteOtpDevicesResponse> BatchDeleteOtpDevicesAsyncInvoker(BatchDeleteOtpDevicesRequest batchDeleteOtpDevicesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(batchDeleteOtpDevicesRequest.UserId, out var valueOfUserId)) urlParam.Add("user_id", valueOfUserId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/{user_id}/otp-devices", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteOtpDevicesRequest);
            return new AsyncInvoker<BatchDeleteOtpDevicesResponse>(this, "DELETE", request, JsonUtils.DeSerializeNull<BatchDeleteOtpDevicesResponse>);
        }
        
        /// <summary>
        /// 批量删除用户
        ///
        /// 该接口用于批量删除桌面用户。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchDeleteUserResponse> BatchDeleteUserAsync(BatchDeleteUserRequest batchDeleteUserRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteUserRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<BatchDeleteUserResponse>(response);
        }

        public AsyncInvoker<BatchDeleteUserResponse> BatchDeleteUserAsyncInvoker(BatchDeleteUserRequest batchDeleteUserRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchDeleteUserRequest);
            return new AsyncInvoker<BatchDeleteUserResponse>(this, "POST", request, JsonUtils.DeSerializeNull<BatchDeleteUserResponse>);
        }
        
        /// <summary>
        /// 操作用户
        ///
        /// 该接口用于操作用户，包含三种操作：锁定、解锁和重置密码（重置密码建议使用/v2/{project_id}/users/{user_id}/random-password接口，在没有通知方式的情况下必须使用/v2/{project_id}/users/{user_id}/random-password接口）。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ChangeUserStatusResponse> ChangeUserStatusAsync(ChangeUserStatusRequest changeUserStatusRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(changeUserStatusRequest.UserId, out var valueOfUserId)) urlParam.Add("user_id", valueOfUserId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/{user_id}/actions", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", changeUserStatusRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<ChangeUserStatusResponse>(response);
        }

        public AsyncInvoker<ChangeUserStatusResponse> ChangeUserStatusAsyncInvoker(ChangeUserStatusRequest changeUserStatusRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(changeUserStatusRequest.UserId, out var valueOfUserId)) urlParam.Add("user_id", valueOfUserId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/{user_id}/actions", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", changeUserStatusRequest);
            return new AsyncInvoker<ChangeUserStatusResponse>(this, "POST", request, JsonUtils.DeSerializeNull<ChangeUserStatusResponse>);
        }
        
        /// <summary>
        /// 创建用户
        ///
        /// 该接口用于创建桌面用户。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateDesktopUserResponse> CreateDesktopUserAsync(CreateDesktopUserRequest createDesktopUserRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createDesktopUserRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CreateDesktopUserResponse>(response);
        }

        public AsyncInvoker<CreateDesktopUserResponse> CreateDesktopUserAsyncInvoker(CreateDesktopUserRequest createDesktopUserRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createDesktopUserRequest);
            return new AsyncInvoker<CreateDesktopUserResponse>(this, "POST", request, JsonUtils.DeSerialize<CreateDesktopUserResponse>);
        }
        
        /// <summary>
        /// 删除指定用户
        ///
        /// 删除指定的桌面用户。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteUserResponse> DeleteUserAsync(DeleteUserRequest deleteUserRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteUserRequest.UserId, out var valueOfUserId)) urlParam.Add("user_id", valueOfUserId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/{user_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteUserRequest);
            var response = await DoHttpRequestAsync("DELETE", request);
            return JsonUtils.DeSerializeNull<DeleteUserResponse>(response);
        }

        public AsyncInvoker<DeleteUserResponse> DeleteUserAsyncInvoker(DeleteUserRequest deleteUserRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteUserRequest.UserId, out var valueOfUserId)) urlParam.Add("user_id", valueOfUserId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/{user_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteUserRequest);
            return new AsyncInvoker<DeleteUserResponse>(this, "DELETE", request, JsonUtils.DeSerializeNull<DeleteUserResponse>);
        }
        
        /// <summary>
        /// 用户模板下载
        ///
        /// 该接口用于用户模板下载。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExportUserListTemplateResponse> ExportUserListTemplateAsync(ExportUserListTemplateRequest exportUserListTemplateRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/desktop-users/template", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportUserListTemplateRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerializeNull<ExportUserListTemplateResponse>(response);
        }

        public AsyncInvoker<ExportUserListTemplateResponse> ExportUserListTemplateAsyncInvoker(ExportUserListTemplateRequest exportUserListTemplateRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/desktop-users/template", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportUserListTemplateRequest);
            return new AsyncInvoker<ExportUserListTemplateResponse>(this, "GET", request, JsonUtils.DeSerializeNull<ExportUserListTemplateResponse>);
        }
        
        /// <summary>
        /// 创建用户模板下载
        ///
        /// 该接口用于创建用户模板下载。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExportUsersTemplateResponse> ExportUsersTemplateAsync(ExportUsersTemplateRequest exportUsersTemplateRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/template/download", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportUsersTemplateRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerializeNull<ExportUsersTemplateResponse>(response);
        }

        public AsyncInvoker<ExportUsersTemplateResponse> ExportUsersTemplateAsyncInvoker(ExportUsersTemplateRequest exportUsersTemplateRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/template/download", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportUsersTemplateRequest);
            return new AsyncInvoker<ExportUsersTemplateResponse>(this, "GET", request, JsonUtils.DeSerializeNull<ExportUsersTemplateResponse>);
        }
        
        /// <summary>
        /// 导入用户列表
        ///
        /// 该接口用于导入用户列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ImportUserListResponse> ImportUserListAsync(ImportUserListRequest importUserListRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/desktop-users/action/import", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "multipart/form-data", importUserListRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ImportUserListResponse>(response);
        }

        public AsyncInvoker<ImportUserListResponse> ImportUserListAsyncInvoker(ImportUserListRequest importUserListRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/desktop-users/action/import", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "multipart/form-data", importUserListRequest);
            return new AsyncInvoker<ImportUserListResponse>(this, "POST", request, JsonUtils.DeSerialize<ImportUserListResponse>);
        }
        
        /// <summary>
        /// 查询通知拦截记录
        ///
        /// 查询通知拦截记录
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListNotificationRecordsResponse> ListNotificationRecordsAsync(ListNotificationRecordsRequest listNotificationRecordsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/notification-records", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listNotificationRecordsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListNotificationRecordsResponse>(response);
        }

        public AsyncInvoker<ListNotificationRecordsResponse> ListNotificationRecordsAsyncInvoker(ListNotificationRecordsRequest listNotificationRecordsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/notification-records", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listNotificationRecordsRequest);
            return new AsyncInvoker<ListNotificationRecordsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListNotificationRecordsResponse>);
        }
        
        /// <summary>
        /// 查询OTP设备
        ///
        /// 该接口用于查询相应用户下面的OTP设备。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListOtpDevicesByUserIdResponse> ListOtpDevicesByUserIdAsync(ListOtpDevicesByUserIdRequest listOtpDevicesByUserIdRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listOtpDevicesByUserIdRequest.UserId, out var valueOfUserId)) urlParam.Add("user_id", valueOfUserId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/{user_id}/otp-devices", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listOtpDevicesByUserIdRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListOtpDevicesByUserIdResponse>(response);
        }

        public AsyncInvoker<ListOtpDevicesByUserIdResponse> ListOtpDevicesByUserIdAsyncInvoker(ListOtpDevicesByUserIdRequest listOtpDevicesByUserIdRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listOtpDevicesByUserIdRequest.UserId, out var valueOfUserId)) urlParam.Add("user_id", valueOfUserId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/{user_id}/otp-devices", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listOtpDevicesByUserIdRequest);
            return new AsyncInvoker<ListOtpDevicesByUserIdResponse>(this, "GET", request, JsonUtils.DeSerialize<ListOtpDevicesByUserIdResponse>);
        }
        
        /// <summary>
        /// 查询用户详情信息
        ///
        /// 该接口用于查询指定的桌面用户详情。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListUserDetailResponse> ListUserDetailAsync(ListUserDetailRequest listUserDetailRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listUserDetailRequest.UserId, out var valueOfUserId)) urlParam.Add("user_id", valueOfUserId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/{user_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listUserDetailRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListUserDetailResponse>(response);
        }

        public AsyncInvoker<ListUserDetailResponse> ListUserDetailAsyncInvoker(ListUserDetailRequest listUserDetailRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(listUserDetailRequest.UserId, out var valueOfUserId)) urlParam.Add("user_id", valueOfUserId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/{user_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listUserDetailRequest);
            return new AsyncInvoker<ListUserDetailResponse>(this, "GET", request, JsonUtils.DeSerialize<ListUserDetailResponse>);
        }
        
        /// <summary>
        /// 查询用户列表
        ///
        /// 该接口用于查询桌面用户列表。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListUsersResponse> ListUsersAsync(ListUsersRequest listUsersRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listUsersRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListUsersResponse>(response);
        }

        public AsyncInvoker<ListUsersResponse> ListUsersAsyncInvoker(ListUsersRequest listUsersRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listUsersRequest);
            return new AsyncInvoker<ListUsersResponse>(this, "GET", request, JsonUtils.DeSerialize<ListUsersResponse>);
        }
        
        /// <summary>
        /// 给用户重置随机密码
        ///
        /// 该接口用于给用户重置一个密码。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ResetRandomPasswordResponse> ResetRandomPasswordAsync(ResetRandomPasswordRequest resetRandomPasswordRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(resetRandomPasswordRequest.UserId, out var valueOfUserId)) urlParam.Add("user_id", valueOfUserId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/{user_id}/random-password", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", resetRandomPasswordRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ResetRandomPasswordResponse>(response);
        }

        public AsyncInvoker<ResetRandomPasswordResponse> ResetRandomPasswordAsyncInvoker(ResetRandomPasswordRequest resetRandomPasswordRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(resetRandomPasswordRequest.UserId, out var valueOfUserId)) urlParam.Add("user_id", valueOfUserId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/{user_id}/random-password", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", resetRandomPasswordRequest);
            return new AsyncInvoker<ResetRandomPasswordResponse>(this, "GET", request, JsonUtils.DeSerialize<ResetRandomPasswordResponse>);
        }
        
        /// <summary>
        /// 重新发送邮件
        ///
        /// 该接口用于重新发送邮件。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<SendEmailResponse> SendEmailAsync(SendEmailRequest sendEmailRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(sendEmailRequest.UserId, out var valueOfUserId)) urlParam.Add("user_id", valueOfUserId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/{user_id}/resend-email", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", sendEmailRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<SendEmailResponse>(response);
        }

        public AsyncInvoker<SendEmailResponse> SendEmailAsyncInvoker(SendEmailRequest sendEmailRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(sendEmailRequest.UserId, out var valueOfUserId)) urlParam.Add("user_id", valueOfUserId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/{user_id}/resend-email", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", sendEmailRequest);
            return new AsyncInvoker<SendEmailResponse>(this, "POST", request, JsonUtils.DeSerializeNull<SendEmailResponse>);
        }
        
        /// <summary>
        /// 修改用户信息
        ///
        /// 该接口用于修改桌面用户信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateUserInfoResponse> UpdateUserInfoAsync(UpdateUserInfoRequest updateUserInfoRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateUserInfoRequest.UserId, out var valueOfUserId)) urlParam.Add("user_id", valueOfUserId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/{user_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateUserInfoRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerialize<UpdateUserInfoResponse>(response);
        }

        public AsyncInvoker<UpdateUserInfoResponse> UpdateUserInfoAsyncInvoker(UpdateUserInfoRequest updateUserInfoRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(updateUserInfoRequest.UserId, out var valueOfUserId)) urlParam.Add("user_id", valueOfUserId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/users/{user_id}", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateUserInfoRequest);
            return new AsyncInvoker<UpdateUserInfoResponse>(this, "PUT", request, JsonUtils.DeSerialize<UpdateUserInfoResponse>);
        }
        
        /// <summary>
        /// 查询用户事件
        ///
        /// 查询用户事件，一次最多查询30天，支持最近30天的数据查询。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListUserEventsResponse> ListUserEventsAsync(ListUserEventsRequest listUserEventsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/user-events", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listUserEventsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListUserEventsResponse>(response);
        }

        public AsyncInvoker<ListUserEventsResponse> ListUserEventsAsyncInvoker(ListUserEventsRequest listUserEventsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/user-events", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listUserEventsRequest);
            return new AsyncInvoker<ListUserEventsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListUserEventsResponse>);
        }
        
        /// <summary>
        /// 查询用户事件LTS配置
        ///
        /// 查询用户事件LTS配置。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListUserEventsLtsConfigurationsResponse> ListUserEventsLtsConfigurationsAsync(ListUserEventsLtsConfigurationsRequest listUserEventsLtsConfigurationsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/user-events/lts-configurations", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listUserEventsLtsConfigurationsRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListUserEventsLtsConfigurationsResponse>(response);
        }

        public AsyncInvoker<ListUserEventsLtsConfigurationsResponse> ListUserEventsLtsConfigurationsAsyncInvoker(ListUserEventsLtsConfigurationsRequest listUserEventsLtsConfigurationsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/user-events/lts-configurations", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listUserEventsLtsConfigurationsRequest);
            return new AsyncInvoker<ListUserEventsLtsConfigurationsResponse>(this, "GET", request, JsonUtils.DeSerialize<ListUserEventsLtsConfigurationsResponse>);
        }
        
        /// <summary>
        /// 配置用户事件LTS
        ///
        /// 配置用户事件LTS。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<SetUserEventsLtsConfigurationsResponse> SetUserEventsLtsConfigurationsAsync(SetUserEventsLtsConfigurationsRequest setUserEventsLtsConfigurationsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/user-events/lts-configurations", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json;charset=UTF-8", setUserEventsLtsConfigurationsRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<SetUserEventsLtsConfigurationsResponse>(response);
        }

        public AsyncInvoker<SetUserEventsLtsConfigurationsResponse> SetUserEventsLtsConfigurationsAsyncInvoker(SetUserEventsLtsConfigurationsRequest setUserEventsLtsConfigurationsRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/user-events/lts-configurations", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json;charset=UTF-8", setUserEventsLtsConfigurationsRequest);
            return new AsyncInvoker<SetUserEventsLtsConfigurationsResponse>(this, "POST", request, JsonUtils.DeSerializeNull<SetUserEventsLtsConfigurationsResponse>);
        }
        
        /// <summary>
        /// 导出用户组
        ///
        /// 以excel文件形式导出用户组。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExportUserGroupsNewResponse> ExportUserGroupsNewAsync(ExportUserGroupsNewRequest exportUserGroupsNewRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/{project_id}/groups/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportUserGroupsNewRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ExportUserGroupsNewResponse>(response);
        }

        public AsyncInvoker<ExportUserGroupsNewResponse> ExportUserGroupsNewAsyncInvoker(ExportUserGroupsNewRequest exportUserGroupsNewRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/{project_id}/groups/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportUserGroupsNewRequest);
            return new AsyncInvoker<ExportUserGroupsNewResponse>(this, "POST", request, JsonUtils.DeSerialize<ExportUserGroupsNewResponse>);
        }
        
        /// <summary>
        /// 导出用户
        ///
        /// 以excel文件形式导出用户。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExportUsersNewResponse> ExportUsersNewAsync(ExportUsersNewRequest exportUsersNewRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/{project_id}/users/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportUsersNewRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ExportUsersNewResponse>(response);
        }

        public AsyncInvoker<ExportUsersNewResponse> ExportUsersNewAsyncInvoker(ExportUsersNewRequest exportUsersNewRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/{project_id}/users/export", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", exportUsersNewRequest);
            return new AsyncInvoker<ExportUsersNewResponse>(this, "POST", request, JsonUtils.DeSerialize<ExportUsersNewResponse>);
        }
        
        /// <summary>
        /// 增加桌面磁盘
        ///
        /// 给单个桌面增加磁盘。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<AddDesktopVolumesResponse> AddDesktopVolumesAsync(AddDesktopVolumesRequest addDesktopVolumesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(addDesktopVolumesRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/volumes", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", addDesktopVolumesRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<AddDesktopVolumesResponse>(response);
        }

        public AsyncInvoker<AddDesktopVolumesResponse> AddDesktopVolumesAsyncInvoker(AddDesktopVolumesRequest addDesktopVolumesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(addDesktopVolumesRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/volumes", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", addDesktopVolumesRequest);
            return new AsyncInvoker<AddDesktopVolumesResponse>(this, "POST", request, JsonUtils.DeSerialize<AddDesktopVolumesResponse>);
        }
        
        /// <summary>
        /// 批量增加桌面磁盘
        ///
        /// 批量增加桌面磁盘。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<AddVolumesResponse> AddVolumesAsync(AddVolumesRequest addVolumesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/volumes", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", addVolumesRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<AddVolumesResponse>(response);
        }

        public AsyncInvoker<AddVolumesResponse> AddVolumesAsyncInvoker(AddVolumesRequest addVolumesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/volumes", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", addVolumesRequest);
            return new AsyncInvoker<AddVolumesResponse>(this, "POST", request, JsonUtils.DeSerialize<AddVolumesResponse>);
        }
        
        /// <summary>
        /// 批量修改磁盘QOS
        ///
        /// 批量修改磁盘QOS。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<BatchModifyQosVolumesResponse> BatchModifyQosVolumesAsync(BatchModifyQosVolumesRequest batchModifyQosVolumesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/volumes/batch-modify-qos", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchModifyQosVolumesRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerialize<BatchModifyQosVolumesResponse>(response);
        }

        public AsyncInvoker<BatchModifyQosVolumesResponse> BatchModifyQosVolumesAsyncInvoker(BatchModifyQosVolumesRequest batchModifyQosVolumesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/volumes/batch-modify-qos", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", batchModifyQosVolumesRequest);
            return new AsyncInvoker<BatchModifyQosVolumesResponse>(this, "PUT", request, JsonUtils.DeSerialize<BatchModifyQosVolumesResponse>);
        }
        
        /// <summary>
        /// 删除桌面数据盘
        ///
        /// 删除桌面数据盘，删除后无法恢复。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<DeleteDesktopVolumesResponse> DeleteDesktopVolumesAsync(DeleteDesktopVolumesRequest deleteDesktopVolumesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteDesktopVolumesRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/volumes/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteDesktopVolumesRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<DeleteDesktopVolumesResponse>(response);
        }

        public AsyncInvoker<DeleteDesktopVolumesResponse> DeleteDesktopVolumesAsyncInvoker(DeleteDesktopVolumesRequest deleteDesktopVolumesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(deleteDesktopVolumesRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/volumes/batch-delete", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", deleteDesktopVolumesRequest);
            return new AsyncInvoker<DeleteDesktopVolumesResponse>(this, "POST", request, JsonUtils.DeSerialize<DeleteDesktopVolumesResponse>);
        }
        
        /// <summary>
        /// 扩容磁盘
        ///
        /// 扩容磁盘。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExpandDesktopVolumeResponse> ExpandDesktopVolumeAsync(ExpandDesktopVolumeRequest expandDesktopVolumeRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(expandDesktopVolumeRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            if (StringUtils.TryConvertToNonEmptyString(expandDesktopVolumeRequest.VolumeId, out var valueOfVolumeId)) urlParam.Add("volume_id", valueOfVolumeId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/volumes/{volume_id}/expand", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", expandDesktopVolumeRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ExpandDesktopVolumeResponse>(response);
        }

        public AsyncInvoker<ExpandDesktopVolumeResponse> ExpandDesktopVolumeAsyncInvoker(ExpandDesktopVolumeRequest expandDesktopVolumeRequest)
        {
            var urlParam = new Dictionary<string, string>();
            if (StringUtils.TryConvertToNonEmptyString(expandDesktopVolumeRequest.DesktopId, out var valueOfDesktopId)) urlParam.Add("desktop_id", valueOfDesktopId);
            if (StringUtils.TryConvertToNonEmptyString(expandDesktopVolumeRequest.VolumeId, out var valueOfVolumeId)) urlParam.Add("volume_id", valueOfVolumeId);
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/desktops/{desktop_id}/volumes/{volume_id}/expand", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", expandDesktopVolumeRequest);
            return new AsyncInvoker<ExpandDesktopVolumeResponse>(this, "POST", request, JsonUtils.DeSerialize<ExpandDesktopVolumeResponse>);
        }
        
        /// <summary>
        /// 扩容桌面磁盘
        ///
        /// 扩容桌面磁盘。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ExpandVolumesResponse> ExpandVolumesAsync(ExpandVolumesRequest expandVolumesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/volumes/expand", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", expandVolumesRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ExpandVolumesResponse>(response);
        }

        public AsyncInvoker<ExpandVolumesResponse> ExpandVolumesAsyncInvoker(ExpandVolumesRequest expandVolumesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/volumes/expand", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", expandVolumesRequest);
            return new AsyncInvoker<ExpandVolumesResponse>(this, "POST", request, JsonUtils.DeSerialize<ExpandVolumesResponse>);
        }
        
        /// <summary>
        /// 查询磁盘产品信息
        ///
        /// 查询磁盘产品信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListVolumeProductInfoResponse> ListVolumeProductInfoAsync(ListVolumeProductInfoRequest listVolumeProductInfoRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/volume/products", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listVolumeProductInfoRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListVolumeProductInfoResponse>(response);
        }

        public AsyncInvoker<ListVolumeProductInfoResponse> ListVolumeProductInfoAsyncInvoker(ListVolumeProductInfoRequest listVolumeProductInfoRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/volume/products", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listVolumeProductInfoRequest);
            return new AsyncInvoker<ListVolumeProductInfoResponse>(this, "GET", request, JsonUtils.DeSerialize<ListVolumeProductInfoResponse>);
        }
        
        /// <summary>
        /// 开通云办公服务
        ///
        /// 该接口用于开通云办公服务。
        /// 
        /// 作为异步接口，调用成功说明云办公服务后台收到了开通请求，但服务是否开通成功需要通过任务查询接口(GET /v2/{project_id}/workspace-sub-jobs)查询该任务的执行状态。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ApplyWorkspaceResponse> ApplyWorkspaceAsync(ApplyWorkspaceRequest applyWorkspaceRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/workspaces", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", applyWorkspaceRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<ApplyWorkspaceResponse>(response);
        }

        public AsyncInvoker<ApplyWorkspaceResponse> ApplyWorkspaceAsyncInvoker(ApplyWorkspaceRequest applyWorkspaceRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/workspaces", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", applyWorkspaceRequest);
            return new AsyncInvoker<ApplyWorkspaceResponse>(this, "POST", request, JsonUtils.DeSerialize<ApplyWorkspaceResponse>);
        }
        
        /// <summary>
        /// 注销云办公服务
        ///
        /// 该接口用于注销云办公服务。注销前请确保当前用户下的云桌面已经删除，注销后无法恢复。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CancelWorkspaceResponse> CancelWorkspaceAsync(CancelWorkspaceRequest cancelWorkspaceRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/workspaces", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", cancelWorkspaceRequest);
            var response = await DoHttpRequestAsync("DELETE", request);
            return JsonUtils.DeSerialize<CancelWorkspaceResponse>(response);
        }

        public AsyncInvoker<CancelWorkspaceResponse> CancelWorkspaceAsyncInvoker(CancelWorkspaceRequest cancelWorkspaceRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/workspaces", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", cancelWorkspaceRequest);
            return new AsyncInvoker<CancelWorkspaceResponse>(this, "DELETE", request, JsonUtils.DeSerialize<CancelWorkspaceResponse>);
        }
        
        /// <summary>
        /// 检查企业ID是否已被使用
        ///
        /// 检查企业ID是否已被使用。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CheckEnterpriseIdResponse> CheckEnterpriseIdAsync(CheckEnterpriseIdRequest checkEnterpriseIdRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/workspaces/enterprise-ids/check", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", checkEnterpriseIdRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerialize<CheckEnterpriseIdResponse>(response);
        }

        public AsyncInvoker<CheckEnterpriseIdResponse> CheckEnterpriseIdAsyncInvoker(CheckEnterpriseIdRequest checkEnterpriseIdRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/workspaces/enterprise-ids/check", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", checkEnterpriseIdRequest);
            return new AsyncInvoker<CheckEnterpriseIdResponse>(this, "POST", request, JsonUtils.DeSerialize<CheckEnterpriseIdResponse>);
        }
        
        /// <summary>
        /// 查询云办公服务详情
        ///
        /// 该接口用于查询云办公服务详情。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ListWorkspacesResponse> ListWorkspacesAsync(ListWorkspacesRequest listWorkspacesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/workspaces", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listWorkspacesRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ListWorkspacesResponse>(response);
        }

        public AsyncInvoker<ListWorkspacesResponse> ListWorkspacesAsyncInvoker(ListWorkspacesRequest listWorkspacesRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/workspaces", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", listWorkspacesRequest);
            return new AsyncInvoker<ListWorkspacesResponse>(this, "GET", request, JsonUtils.DeSerialize<ListWorkspacesResponse>);
        }
        
        /// <summary>
        /// 查询云办公服务是否被锁定
        ///
        /// 查询云办公服务是否被锁定。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowWorkspaceLockResponse> ShowWorkspaceLockAsync(ShowWorkspaceLockRequest showWorkspaceLockRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/workspaces/lock-status", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showWorkspaceLockRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowWorkspaceLockResponse>(response);
        }

        public AsyncInvoker<ShowWorkspaceLockResponse> ShowWorkspaceLockAsyncInvoker(ShowWorkspaceLockRequest showWorkspaceLockRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/workspaces/lock-status", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showWorkspaceLockRequest);
            return new AsyncInvoker<ShowWorkspaceLockResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowWorkspaceLockResponse>);
        }
        
        /// <summary>
        /// 解除云办公服务锁定状态
        ///
        /// 该接口目前支持解除云办公服务锁定状态。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UnlockWorkspaceResponse> UnlockWorkspaceAsync(UnlockWorkspaceRequest unlockWorkspaceRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/workspaces/lock-status", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", unlockWorkspaceRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerialize<UnlockWorkspaceResponse>(response);
        }

        public AsyncInvoker<UnlockWorkspaceResponse> UnlockWorkspaceAsyncInvoker(UnlockWorkspaceRequest unlockWorkspaceRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/workspaces/lock-status", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", unlockWorkspaceRequest);
            return new AsyncInvoker<UnlockWorkspaceResponse>(this, "PUT", request, JsonUtils.DeSerialize<UnlockWorkspaceResponse>);
        }
        
        /// <summary>
        /// 修改企业ID
        ///
        /// 修改租户的企业ID。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateEnterpriseIdResponse> UpdateEnterpriseIdAsync(UpdateEnterpriseIdRequest updateEnterpriseIdRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/workspaces/enterprise-id", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateEnterpriseIdRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerialize<UpdateEnterpriseIdResponse>(response);
        }

        public AsyncInvoker<UpdateEnterpriseIdResponse> UpdateEnterpriseIdAsyncInvoker(UpdateEnterpriseIdRequest updateEnterpriseIdRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/workspaces/enterprise-id", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateEnterpriseIdRequest);
            return new AsyncInvoker<UpdateEnterpriseIdResponse>(this, "PUT", request, JsonUtils.DeSerialize<UpdateEnterpriseIdResponse>);
        }
        
        /// <summary>
        /// 修改云办公服务属性
        ///
        /// 该接口目前支持修改云办公服务属性。单次请求仅支持修改一种属性类型。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateWorkspaceResponse> UpdateWorkspaceAsync(UpdateWorkspaceRequest updateWorkspaceRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/workspaces", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateWorkspaceRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerialize<UpdateWorkspaceResponse>(response);
        }

        public AsyncInvoker<UpdateWorkspaceResponse> UpdateWorkspaceAsyncInvoker(UpdateWorkspaceRequest updateWorkspaceRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/workspaces", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateWorkspaceRequest);
            return new AsyncInvoker<UpdateWorkspaceResponse>(this, "PUT", request, JsonUtils.DeSerialize<UpdateWorkspaceResponse>);
        }
        
        /// <summary>
        /// 校验域控有效性
        ///
        /// 校验域控有效性。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ValidateDomainControllerResponse> ValidateDomainControllerAsync(ValidateDomainControllerRequest validateDomainControllerRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/domain-controllers/validation", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", validateDomainControllerRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<ValidateDomainControllerResponse>(response);
        }

        public AsyncInvoker<ValidateDomainControllerResponse> ValidateDomainControllerAsyncInvoker(ValidateDomainControllerRequest validateDomainControllerRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v2/{project_id}/domain-controllers/validation", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", validateDomainControllerRequest);
            return new AsyncInvoker<ValidateDomainControllerResponse>(this, "POST", request, JsonUtils.DeSerializeNull<ValidateDomainControllerResponse>);
        }
        
        /// <summary>
        /// 关闭域控的配置信息
        ///
        /// 关闭域控的配置信息。暂不支持关闭AD域控。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CloseDomainNewResponse> CloseDomainNewAsync(CloseDomainNewRequest closeDomainNewRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/{project_id}/domains", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", closeDomainNewRequest);
            var response = await DoHttpRequestAsync("DELETE", request);
            return JsonUtils.DeSerializeNull<CloseDomainNewResponse>(response);
        }

        public AsyncInvoker<CloseDomainNewResponse> CloseDomainNewAsyncInvoker(CloseDomainNewRequest closeDomainNewRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/{project_id}/domains", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", closeDomainNewRequest);
            return new AsyncInvoker<CloseDomainNewResponse>(this, "DELETE", request, JsonUtils.DeSerializeNull<CloseDomainNewResponse>);
        }
        
        /// <summary>
        /// 配置域控
        ///
        /// 配置域控。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<CreateDomainNewResponse> CreateDomainNewAsync(CreateDomainNewRequest createDomainNewRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/{project_id}/domains", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createDomainNewRequest);
            var response = await DoHttpRequestAsync("POST", request);
            return JsonUtils.DeSerializeNull<CreateDomainNewResponse>(response);
        }

        public AsyncInvoker<CreateDomainNewResponse> CreateDomainNewAsyncInvoker(CreateDomainNewRequest createDomainNewRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/{project_id}/domains", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", createDomainNewRequest);
            return new AsyncInvoker<CreateDomainNewResponse>(this, "POST", request, JsonUtils.DeSerializeNull<CreateDomainNewResponse>);
        }
        
        /// <summary>
        /// 查询域控的配置信息
        ///
        /// 查询域控的配置信息。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<ShowDomainsNewResponse> ShowDomainsNewAsync(ShowDomainsNewRequest showDomainsNewRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/{project_id}/domains", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showDomainsNewRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<ShowDomainsNewResponse>(response);
        }

        public AsyncInvoker<ShowDomainsNewResponse> ShowDomainsNewAsyncInvoker(ShowDomainsNewRequest showDomainsNewRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/{project_id}/domains", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", showDomainsNewRequest);
            return new AsyncInvoker<ShowDomainsNewResponse>(this, "GET", request, JsonUtils.DeSerialize<ShowDomainsNewResponse>);
        }
        
        /// <summary>
        /// 同步域控用户（组）
        ///
        /// 同步域控用户（组）。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<SyncExternalUserResponse> SyncExternalUserAsync(SyncExternalUserRequest syncExternalUserRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/{project_id}/domains/sync-external-user", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", syncExternalUserRequest);
            var response = await DoHttpRequestAsync("GET", request);
            return JsonUtils.DeSerialize<SyncExternalUserResponse>(response);
        }

        public AsyncInvoker<SyncExternalUserResponse> SyncExternalUserAsyncInvoker(SyncExternalUserRequest syncExternalUserRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/{project_id}/domains/sync-external-user", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", syncExternalUserRequest);
            return new AsyncInvoker<SyncExternalUserResponse>(this, "GET", request, JsonUtils.DeSerialize<SyncExternalUserResponse>);
        }
        
        /// <summary>
        /// 修改域控
        ///
        /// 修改域控。
        /// 
        /// Please refer to HUAWEI cloud API Explorer for details.
        /// </summary>
        public async Task<UpdateDomainNewResponse> UpdateDomainNewAsync(UpdateDomainNewRequest updateDomainNewRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/{project_id}/domains", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateDomainNewRequest);
            var response = await DoHttpRequestAsync("PUT", request);
            return JsonUtils.DeSerializeNull<UpdateDomainNewResponse>(response);
        }

        public AsyncInvoker<UpdateDomainNewResponse> UpdateDomainNewAsyncInvoker(UpdateDomainNewRequest updateDomainNewRequest)
        {
            var urlParam = new Dictionary<string, string>();
            var urlPath = HttpUtils.AddUrlPath("/v3/{project_id}/domains", urlParam);
            var request = HttpUtils.InitSdkRequest(urlPath, "application/json", updateDomainNewRequest);
            return new AsyncInvoker<UpdateDomainNewResponse>(this, "PUT", request, JsonUtils.DeSerializeNull<UpdateDomainNewResponse>);
        }
        
    }
}