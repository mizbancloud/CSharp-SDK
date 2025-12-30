using Xunit;
using System.Reflection;

namespace MizbanCloud.Tests;

public class CdnTests
{
    private readonly Type _cdnType = typeof(MizbanCloud.Modules.Cdn);

    [Fact]
    public void Cdn_Module_Exists()
    {
        using var client = new MizbanCloudClient();
        Assert.NotNull(client.Cdn);
    }

    [Fact]
    public void Cdn_Has_AtLeast_90_PublicMethods()
    {
        var methods = _cdnType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
        Assert.True(methods.Length >= 90, $"Expected at least 90 methods, found {methods.Length}");
    }

    // Domain Methods
    [Fact] public void ListDomainsAsync_Exists() => AssertMethodExists("ListDomainsAsync");
    [Fact] public void GetDomainAsync_Exists() => AssertMethodExists("GetDomainAsync");
    [Fact] public void AddDomainAsync_Exists() => AssertMethodExists("AddDomainAsync");
    [Fact] public void DeleteDomainAsync_Exists() => AssertMethodExists("DeleteDomainAsync");
    [Fact] public void SendDeleteConfirmCodeAsync_Exists() => AssertMethodExists("SendDeleteConfirmCodeAsync");
    [Fact] public void GetUsageAsync_Exists() => AssertMethodExists("GetUsageAsync");
    [Fact] public void GetWhoisAsync_Exists() => AssertMethodExists("GetWhoisAsync");
    [Fact] public void GetReportsAsync_Exists() => AssertMethodExists("GetReportsAsync");
    [Fact] public void SetRedirectModeAsync_Exists() => AssertMethodExists("SetRedirectModeAsync");

    // DNS Methods
    [Fact] public void ListDnsRecordsAsync_Exists() => AssertMethodExists("ListDnsRecordsAsync");
    [Fact] public void GetDnsRecordAsync_Exists() => AssertMethodExists("GetDnsRecordAsync");
    [Fact] public void AddDnsRecordAsync_Exists() => AssertMethodExists("AddDnsRecordAsync");
    [Fact] public void UpdateDnsRecordAsync_Exists() => AssertMethodExists("UpdateDnsRecordAsync");
    [Fact] public void DeleteDnsRecordAsync_Exists() => AssertMethodExists("DeleteDnsRecordAsync");
    [Fact] public void FetchRecordsAsync_Exists() => AssertMethodExists("FetchRecordsAsync");
    [Fact] public void ExportDnsRecordsAsync_Exists() => AssertMethodExists("ExportDnsRecordsAsync");
    [Fact] public void ImportDnsRecordsAsync_Exists() => AssertMethodExists("ImportDnsRecordsAsync");
    [Fact] public void GetProxiableRecordsAsync_Exists() => AssertMethodExists("GetProxiableRecordsAsync");
    [Fact] public void SetCustomNameserversAsync_Exists() => AssertMethodExists("SetCustomNameserversAsync");
    [Fact] public void SetDnssecAsync_Exists() => AssertMethodExists("SetDnssecAsync");

    // SSL Methods
    [Fact] public void ListSslAsync_Exists() => AssertMethodExists("ListSslAsync");
    [Fact] public void GetSslInfoAsync_Exists() => AssertMethodExists("GetSslInfoAsync");
    [Fact] public void GetSslConfigsAsync_Exists() => AssertMethodExists("GetSslConfigsAsync");
    [Fact] public void AddCustomSslAsync_Exists() => AssertMethodExists("AddCustomSslAsync");
    [Fact] public void RequestFreeSslAsync_Exists() => AssertMethodExists("RequestFreeSslAsync");
    [Fact] public void RemoveSslAsync_Exists() => AssertMethodExists("RemoveSslAsync");
    [Fact] public void AttachSslAsync_Exists() => AssertMethodExists("AttachSslAsync");
    [Fact] public void DetachSslAsync_Exists() => AssertMethodExists("DetachSslAsync");
    [Fact] public void AttachDefaultSslAsync_Exists() => AssertMethodExists("AttachDefaultSslAsync");
    [Fact] public void DetachDefaultSslAsync_Exists() => AssertMethodExists("DetachDefaultSslAsync");
    [Fact] public void SetTlsVersionAsync_Exists() => AssertMethodExists("SetTlsVersionAsync");
    [Fact] public void SetHstsAsync_Exists() => AssertMethodExists("SetHstsAsync");
    [Fact] public void SetHttpsRedirectAsync_Exists() => AssertMethodExists("SetHttpsRedirectAsync");
    [Fact] public void SetCspOverrideAsync_Exists() => AssertMethodExists("SetCspOverrideAsync");
    [Fact] public void SetBackendProtocolAsync_Exists() => AssertMethodExists("SetBackendProtocolAsync");
    [Fact] public void SetHttp3Async_Exists() => AssertMethodExists("SetHttp3Async");

    // Cache Methods
    [Fact] public void GetCacheSettingsAsync_Exists() => AssertMethodExists("GetCacheSettingsAsync");
    [Fact] public void SetCacheModeAsync_Exists() => AssertMethodExists("SetCacheModeAsync");
    [Fact] public void SetCacheTtlAsync_Exists() => AssertMethodExists("SetCacheTtlAsync");
    [Fact] public void SetDeveloperModeAsync_Exists() => AssertMethodExists("SetDeveloperModeAsync");
    [Fact] public void SetAlwaysOnlineAsync_Exists() => AssertMethodExists("SetAlwaysOnlineAsync");
    [Fact] public void SetCacheCookiesAsync_Exists() => AssertMethodExists("SetCacheCookiesAsync");
    [Fact] public void SetBrowserCacheModeAsync_Exists() => AssertMethodExists("SetBrowserCacheModeAsync");
    [Fact] public void SetBrowserCacheTtlAsync_Exists() => AssertMethodExists("SetBrowserCacheTtlAsync");
    [Fact] public void SetErrorCacheTtlAsync_Exists() => AssertMethodExists("SetErrorCacheTtlAsync");
    [Fact] public void PurgeCacheAsync_Exists() => AssertMethodExists("PurgeCacheAsync");

    // Acceleration Methods
    [Fact] public void SetMinifyAsync_Exists() => AssertMethodExists("SetMinifyAsync");
    [Fact] public void SetImageOptimizationAsync_Exists() => AssertMethodExists("SetImageOptimizationAsync");
    [Fact] public void SetImageResizeAsync_Exists() => AssertMethodExists("SetImageResizeAsync");

    // DDoS Methods
    [Fact] public void GetDdosSettingsAsync_Exists() => AssertMethodExists("GetDdosSettingsAsync");
    [Fact] public void SetDdosSettingsAsync_Exists() => AssertMethodExists("SetDdosSettingsAsync");
    [Fact] public void SetCaptchaModuleAsync_Exists() => AssertMethodExists("SetCaptchaModuleAsync");
    [Fact] public void SetCaptchaTtlAsync_Exists() => AssertMethodExists("SetCaptchaTtlAsync");
    [Fact] public void SetCookieChallengeTtlAsync_Exists() => AssertMethodExists("SetCookieChallengeTtlAsync");
    [Fact] public void SetJsChallengeTtlAsync_Exists() => AssertMethodExists("SetJsChallengeTtlAsync");

    // Firewall Methods
    [Fact] public void GetFirewallConfigsAsync_Exists() => AssertMethodExists("GetFirewallConfigsAsync");
    [Fact] public void SetFirewallConfigsAsync_Exists() => AssertMethodExists("SetFirewallConfigsAsync");

    // WAF Methods
    [Fact] public void GetWafSettingsAsync_Exists() => AssertMethodExists("GetWafSettingsAsync");
    [Fact] public void SetWafSettingsAsync_Exists() => AssertMethodExists("SetWafSettingsAsync");
    [Fact] public void GetWafLayersAsync_Exists() => AssertMethodExists("GetWafLayersAsync");
    [Fact] public void GetWafRulesAsync_Exists() => AssertMethodExists("GetWafRulesAsync");
    [Fact] public void GetDisabledWafRulesAsync_Exists() => AssertMethodExists("GetDisabledWafRulesAsync");
    [Fact] public void SwitchWafGroupAsync_Exists() => AssertMethodExists("SwitchWafGroupAsync");
    [Fact] public void SwitchWafRuleAsync_Exists() => AssertMethodExists("SwitchWafRuleAsync");

    // Page Rules Methods
    [Fact] public void GetPageRulesAsync_Exists() => AssertMethodExists("GetPageRulesAsync");
    [Fact] public void GetPageRulesWafAsync_Exists() => AssertMethodExists("GetPageRulesWafAsync");
    [Fact] public void GetPageRulesRatelimitAsync_Exists() => AssertMethodExists("GetPageRulesRatelimitAsync");
    [Fact] public void GetPageRulesDdosAsync_Exists() => AssertMethodExists("GetPageRulesDdosAsync");
    [Fact] public void GetPageRulesFirewallAsync_Exists() => AssertMethodExists("GetPageRulesFirewallAsync");
    [Fact] public void CreatePageRulePathAsync_Exists() => AssertMethodExists("CreatePageRulePathAsync");
    [Fact] public void SetPageRulePriorityAsync_Exists() => AssertMethodExists("SetPageRulePriorityAsync");
    [Fact] public void DeletePageRulePathAsync_Exists() => AssertMethodExists("DeletePageRulePathAsync");
    [Fact] public void CreateRuleAsync_Exists() => AssertMethodExists("CreateRuleAsync");
    [Fact] public void DeleteRuleAsync_Exists() => AssertMethodExists("DeleteRuleAsync");
    [Fact] public void SetDirectRuleAsync_Exists() => AssertMethodExists("SetDirectRuleAsync");

    // Cluster Methods
    [Fact] public void GetClustersAsync_Exists() => AssertMethodExists("GetClustersAsync");
    [Fact] public void GetClusterAssignmentsAsync_Exists() => AssertMethodExists("GetClusterAssignmentsAsync");
    [Fact] public void AddClusterAsync_Exists() => AssertMethodExists("AddClusterAsync");
    [Fact] public void UpdateClusterAsync_Exists() => AssertMethodExists("UpdateClusterAsync");
    [Fact] public void DeleteClusterAsync_Exists() => AssertMethodExists("DeleteClusterAsync");
    [Fact] public void AddServerToClusterAsync_Exists() => AssertMethodExists("AddServerToClusterAsync");
    [Fact] public void RemoveServerFromClusterAsync_Exists() => AssertMethodExists("RemoveServerFromClusterAsync");

    // Log Forwarder Methods
    [Fact] public void GetLogForwardersAsync_Exists() => AssertMethodExists("GetLogForwardersAsync");
    [Fact] public void AddLogForwarderAsync_Exists() => AssertMethodExists("AddLogForwarderAsync");
    [Fact] public void UpdateLogForwarderAsync_Exists() => AssertMethodExists("UpdateLogForwarderAsync");
    [Fact] public void DeleteLogForwarderAsync_Exists() => AssertMethodExists("DeleteLogForwarderAsync");

    // Custom Pages Methods
    [Fact] public void GetCustomPagesAsync_Exists() => AssertMethodExists("GetCustomPagesAsync");
    [Fact] public void SetCustomPagesAsync_Exists() => AssertMethodExists("SetCustomPagesAsync");
    [Fact] public void DeleteCustomPagesAsync_Exists() => AssertMethodExists("DeleteCustomPagesAsync");

    // Plan Methods
    [Fact] public void GetPlansAsync_Exists() => AssertMethodExists("GetPlansAsync");
    [Fact] public void ChangePlanAsync_Exists() => AssertMethodExists("ChangePlanAsync");

    private void AssertMethodExists(string methodName)
    {
        var method = _cdnType.GetMethod(methodName);
        Assert.NotNull(method);
    }
}
