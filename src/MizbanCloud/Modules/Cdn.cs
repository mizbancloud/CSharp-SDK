namespace MizbanCloud.Modules;

/// <summary>
/// CDN Module
/// Complete CDN management: domains, DNS, SSL, cache, security, page rules, clusters.
/// </summary>
public class Cdn
{
    private readonly MizbanCloudHttpClient _client;

    internal Cdn(MizbanCloudHttpClient client)
    {
        _client = client;
    }

    #region Domains

    /// <summary>
    /// List all domains
    /// </summary>
    public async Task<Dictionary<string, object?>> ListDomainsAsync()
    {
        return await _client.GetAsync("/api/v1/cdn/ng/domains");
    }

    /// <summary>
    /// Get domain details
    /// </summary>
    public async Task<Dictionary<string, object?>> GetDomainAsync(int domainId)
    {
        return await _client.GetAsync($"/api/v1/cdn/ng/domains/{domainId}");
    }

    /// <summary>
    /// Add a new domain
    /// </summary>
    public async Task<Dictionary<string, object?>> AddDomainAsync(Dictionary<string, object> data)
    {
        return await _client.PostAsync("/api/v1/cdn/ng/domains", data);
    }

    /// <summary>
    /// Delete a domain (requires confirmation code)
    /// </summary>
    public async Task<Dictionary<string, object?>> DeleteDomainAsync(int domainId, string confirmCode)
    {
        return await _client.DeleteAsync($"/api/v1/cdn/ng/domains/{domainId}", new Dictionary<string, object>
        {
            ["confirm_code"] = confirmCode
        });
    }

    /// <summary>
    /// Send delete confirmation code via SMS
    /// </summary>
    public async Task<Dictionary<string, object?>> SendDeleteConfirmCodeAsync(int domainId)
    {
        return await _client.GetAsync($"/api/v1/cdn/ng/domains/{domainId}/send-confirm-code");
    }

    /// <summary>
    /// Get domain usage/analytics
    /// </summary>
    public async Task<Dictionary<string, object?>> GetUsageAsync(int domainId)
    {
        return await _client.GetAsync($"/api/v1/cdn/ng/domains/{domainId}/usage");
    }

    /// <summary>
    /// Get domain WHOIS data
    /// </summary>
    public async Task<Dictionary<string, object?>> GetWhoisAsync(int domainId)
    {
        return await _client.GetAsync($"/api/v1/cdn/ng/domains/{domainId}/whois");
    }

    /// <summary>
    /// Get domain reports/analytics
    /// </summary>
    public async Task<Dictionary<string, object?>> GetReportsAsync(int domainId, Dictionary<string, object>? data = null)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/reports", data ?? new Dictionary<string, object>());
    }

    /// <summary>
    /// Set redirect mode (www to non-www or vice versa)
    /// </summary>
    public async Task<Dictionary<string, object?>> SetRedirectModeAsync(int domainId, string mode)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/redirect-mode", new Dictionary<string, object>
        {
            ["mode"] = mode
        });
    }

    #endregion

    #region DNS

    /// <summary>
    /// List DNS records
    /// </summary>
    public async Task<Dictionary<string, object?>> ListDnsRecordsAsync(int domainId)
    {
        return await _client.GetAsync($"/api/v1/cdn/ng/domains/{domainId}/dns");
    }

    /// <summary>
    /// Get a specific DNS record
    /// </summary>
    public async Task<Dictionary<string, object?>> GetDnsRecordAsync(int domainId, int recordId)
    {
        return await _client.GetAsync($"/api/v1/cdn/ng/domains/{domainId}/dns/{recordId}");
    }

    /// <summary>
    /// Add a DNS record
    /// </summary>
    public async Task<Dictionary<string, object?>> AddDnsRecordAsync(int domainId, Dictionary<string, object> data)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/dns", data);
    }

    /// <summary>
    /// Update a DNS record
    /// </summary>
    public async Task<Dictionary<string, object?>> UpdateDnsRecordAsync(int domainId, int recordId, Dictionary<string, object> data)
    {
        return await _client.PutAsync($"/api/v1/cdn/ng/domains/{domainId}/dns/{recordId}", data);
    }

    /// <summary>
    /// Delete a DNS record
    /// </summary>
    public async Task<Dictionary<string, object?>> DeleteDnsRecordAsync(int domainId, int recordId)
    {
        return await _client.DeleteAsync($"/api/v1/cdn/ng/domains/{domainId}/dns/{recordId}");
    }

    /// <summary>
    /// Auto-import DNS records from registrar
    /// </summary>
    public async Task<Dictionary<string, object?>> FetchRecordsAsync(int domainId)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/dns/fetch-records");
    }

    /// <summary>
    /// Export DNS records (BIND format)
    /// </summary>
    public async Task<Dictionary<string, object?>> ExportDnsRecordsAsync(int domainId)
    {
        return await _client.GetAsync($"/api/v1/cdn/ng/domains/{domainId}/dns/export");
    }

    /// <summary>
    /// Import DNS records from BIND file
    /// </summary>
    public async Task<Dictionary<string, object?>> ImportDnsRecordsAsync(int domainId, string records)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/dns/import", new Dictionary<string, object>
        {
            ["file"] = records
        });
    }

    /// <summary>
    /// Get proxiable records (including trashed)
    /// </summary>
    public async Task<Dictionary<string, object?>> GetProxiableRecordsAsync(int domainId)
    {
        return await _client.GetAsync($"/api/v1/cdn/ng/domains/{domainId}/dns/proxiable");
    }

    /// <summary>
    /// Set custom nameservers
    /// </summary>
    public async Task<Dictionary<string, object?>> SetCustomNameserversAsync(int domainId, List<string> nameservers)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/dns/custom-ns", new Dictionary<string, object>
        {
            ["nameservers"] = nameservers
        });
    }

    /// <summary>
    /// Enable/disable DNSSEC
    /// </summary>
    public async Task<Dictionary<string, object?>> SetDnssecAsync(int domainId, bool enabled)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/dns/dnssec", new Dictionary<string, object>
        {
            ["enabled"] = enabled ? 1 : 0
        });
    }

    #endregion

    #region SSL/HTTPS

    /// <summary>
    /// List SSL certificates
    /// </summary>
    public async Task<Dictionary<string, object?>> ListSslAsync(int domainId)
    {
        return await _client.GetAsync($"/api/v1/cdn/ng/domains/{domainId}/https/ssl");
    }

    /// <summary>
    /// Get SSL info (current active certificate)
    /// </summary>
    public async Task<Dictionary<string, object?>> GetSslInfoAsync(int domainId)
    {
        return await _client.GetAsync($"/api/v1/cdn/ng/domains/{domainId}/https/ssl/get-info");
    }

    /// <summary>
    /// Get SSL configurations
    /// </summary>
    public async Task<Dictionary<string, object?>> GetSslConfigsAsync(int domainId)
    {
        return await _client.GetAsync($"/api/v1/cdn/ng/domains/{domainId}/https/ssl/get-configs");
    }

    /// <summary>
    /// Add custom SSL certificate
    /// </summary>
    public async Task<Dictionary<string, object?>> AddCustomSslAsync(int domainId, Dictionary<string, object> data)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/https/ssl/add", data);
    }

    /// <summary>
    /// Request free SSL certificate (Let's Encrypt)
    /// </summary>
    public async Task<Dictionary<string, object?>> RequestFreeSslAsync(int domainId)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/https/ssl/free");
    }

    /// <summary>
    /// Remove SSL certificate
    /// </summary>
    public async Task<Dictionary<string, object?>> RemoveSslAsync(int domainId, int sslId)
    {
        return await _client.DeleteAsync($"/api/v1/cdn/ng/domains/{domainId}/https/ssl/{sslId}");
    }

    /// <summary>
    /// Attach SSL certificate to domain
    /// </summary>
    public async Task<Dictionary<string, object?>> AttachSslAsync(int domainId, int sslId)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/https/attach", new Dictionary<string, object>
        {
            ["ssl_id"] = sslId
        });
    }

    /// <summary>
    /// Detach SSL certificate from domain
    /// </summary>
    public async Task<Dictionary<string, object?>> DetachSslAsync(int domainId)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/https/detach");
    }

    /// <summary>
    /// Attach default (shared) SSL
    /// </summary>
    public async Task<Dictionary<string, object?>> AttachDefaultSslAsync(int domainId)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/https/attach-default");
    }

    /// <summary>
    /// Detach default SSL
    /// </summary>
    public async Task<Dictionary<string, object?>> DetachDefaultSslAsync(int domainId)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/https/detach-default");
    }

    /// <summary>
    /// Set minimum TLS version
    /// </summary>
    public async Task<Dictionary<string, object?>> SetTlsVersionAsync(int domainId, string version)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/https/ssl/tls-version", new Dictionary<string, object>
        {
            ["version"] = version
        });
    }

    /// <summary>
    /// Configure HSTS
    /// </summary>
    public async Task<Dictionary<string, object?>> SetHstsAsync(int domainId, Dictionary<string, object> data)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/https/hsts", data);
    }

    /// <summary>
    /// Enable/disable HTTPS redirect
    /// </summary>
    public async Task<Dictionary<string, object?>> SetHttpsRedirectAsync(int domainId, bool enabled)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/https/redirect", new Dictionary<string, object>
        {
            ["enabled"] = enabled ? 1 : 0
        });
    }

    /// <summary>
    /// Set Content Security Policy override
    /// </summary>
    public async Task<Dictionary<string, object?>> SetCspOverrideAsync(int domainId, string csp)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/https/csp-override", new Dictionary<string, object>
        {
            ["csp"] = csp
        });
    }

    /// <summary>
    /// Set backend protocol (origin)
    /// </summary>
    public async Task<Dictionary<string, object?>> SetBackendProtocolAsync(int domainId, string protocol)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/https/backend-protocol", new Dictionary<string, object>
        {
            ["protocol"] = protocol
        });
    }

    /// <summary>
    /// Enable/disable HTTP/3
    /// </summary>
    public async Task<Dictionary<string, object?>> SetHttp3Async(int domainId, bool enabled)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/https/h3", new Dictionary<string, object>
        {
            ["enabled"] = enabled ? 1 : 0
        });
    }

    #endregion

    #region Cache

    /// <summary>
    /// Get cache settings
    /// </summary>
    public async Task<Dictionary<string, object?>> GetCacheSettingsAsync(int domainId)
    {
        return await _client.GetAsync($"/api/v1/cdn/ng/domains/{domainId}/cache");
    }

    /// <summary>
    /// Set cache mode
    /// </summary>
    public async Task<Dictionary<string, object?>> SetCacheModeAsync(int domainId, string mode)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/cache/edge/change-mode", new Dictionary<string, object>
        {
            ["mode"] = mode
        });
    }

    /// <summary>
    /// Set cache TTL
    /// </summary>
    public async Task<Dictionary<string, object?>> SetCacheTtlAsync(int domainId, int ttl)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/cache/edge/change-ttl", new Dictionary<string, object>
        {
            ["ttl"] = ttl
        });
    }

    /// <summary>
    /// Enable/disable developer mode (bypass cache)
    /// </summary>
    public async Task<Dictionary<string, object?>> SetDeveloperModeAsync(int domainId, bool enabled)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/cache/edge/developer-mode", new Dictionary<string, object>
        {
            ["enabled"] = enabled ? 1 : 0
        });
    }

    /// <summary>
    /// Enable/disable always online mode
    /// </summary>
    public async Task<Dictionary<string, object?>> SetAlwaysOnlineAsync(int domainId, bool enabled)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/cache/edge/always-online", new Dictionary<string, object>
        {
            ["enabled"] = enabled ? 1 : 0
        });
    }

    /// <summary>
    /// Enable/disable cookie caching
    /// </summary>
    public async Task<Dictionary<string, object?>> SetCacheCookiesAsync(int domainId, bool enabled)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/cache/edge/cache-cookies", new Dictionary<string, object>
        {
            ["enabled"] = enabled ? 1 : 0
        });
    }

    /// <summary>
    /// Set browser cache mode
    /// </summary>
    public async Task<Dictionary<string, object?>> SetBrowserCacheModeAsync(int domainId, string mode)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/cache/browser/change-mode", new Dictionary<string, object>
        {
            ["mode"] = mode
        });
    }

    /// <summary>
    /// Set browser cache TTL
    /// </summary>
    public async Task<Dictionary<string, object?>> SetBrowserCacheTtlAsync(int domainId, int ttl)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/cache/browser/change-ttl", new Dictionary<string, object>
        {
            ["ttl"] = ttl
        });
    }

    /// <summary>
    /// Set error response cache TTL
    /// </summary>
    public async Task<Dictionary<string, object?>> SetErrorCacheTtlAsync(int domainId, int ttl)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/cache/errors/cache-ttl", new Dictionary<string, object>
        {
            ["ttl"] = ttl
        });
    }

    /// <summary>
    /// Purge cache
    /// </summary>
    public async Task<Dictionary<string, object?>> PurgeCacheAsync(int domainId, Dictionary<string, object>? data = null)
    {
        var requestData = new Dictionary<string, object>
        {
            ["purge_all"] = data?.ContainsKey("purge_all") == true && (bool)data["purge_all"] ? 1 : 0
        };

        if (data?.ContainsKey("urls") == true)
            requestData["urls"] = data["urls"];
        if (data?.ContainsKey("tags") == true)
            requestData["tags"] = data["tags"];
        if (data?.ContainsKey("prefixes") == true)
            requestData["prefixes"] = data["prefixes"];

        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/cache/edge/purge-cache", requestData);
    }

    #endregion

    #region Acceleration

    /// <summary>
    /// Set minification settings
    /// </summary>
    public async Task<Dictionary<string, object?>> SetMinifyAsync(int domainId, Dictionary<string, object> settings)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/acceleration/assets/minify", new Dictionary<string, object>
        {
            ["html"] = settings.ContainsKey("html") && (bool)settings["html"] ? 1 : 0,
            ["css"] = settings.ContainsKey("css") && (bool)settings["css"] ? 1 : 0,
            ["js"] = settings.ContainsKey("js") && (bool)settings["js"] ? 1 : 0
        });
    }

    /// <summary>
    /// Enable/disable image optimization (WebP conversion)
    /// </summary>
    public async Task<Dictionary<string, object?>> SetImageOptimizationAsync(int domainId, bool enabled)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/acceleration/images/optimize", new Dictionary<string, object>
        {
            ["enabled"] = enabled ? 1 : 0
        });
    }

    /// <summary>
    /// Enable/disable image resize
    /// </summary>
    public async Task<Dictionary<string, object?>> SetImageResizeAsync(int domainId, bool enabled)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/acceleration/images/resize", new Dictionary<string, object>
        {
            ["enabled"] = enabled ? 1 : 0
        });
    }

    #endregion

    #region DDoS Protection

    /// <summary>
    /// Get DDoS protection settings
    /// </summary>
    public async Task<Dictionary<string, object?>> GetDdosSettingsAsync(int domainId)
    {
        return await _client.GetAsync($"/api/v1/cdn/ng/domains/{domainId}/ddos");
    }

    /// <summary>
    /// Set DDoS protection settings
    /// </summary>
    public async Task<Dictionary<string, object?>> SetDdosSettingsAsync(int domainId, Dictionary<string, object> settings)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/ddos", settings);
    }

    /// <summary>
    /// Set captcha module
    /// </summary>
    public async Task<Dictionary<string, object?>> SetCaptchaModuleAsync(int domainId, string module)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/ddos/captcha-module", new Dictionary<string, object>
        {
            ["module"] = module
        });
    }

    /// <summary>
    /// Set captcha challenge TTL
    /// </summary>
    public async Task<Dictionary<string, object?>> SetCaptchaTtlAsync(int domainId, int ttl)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/ddos/set-ttl/captcha", new Dictionary<string, object>
        {
            ["ttl"] = ttl
        });
    }

    /// <summary>
    /// Set cookie challenge TTL
    /// </summary>
    public async Task<Dictionary<string, object?>> SetCookieChallengeTtlAsync(int domainId, int ttl)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/ddos/set-ttl/cookie", new Dictionary<string, object>
        {
            ["ttl"] = ttl
        });
    }

    /// <summary>
    /// Set JS challenge TTL
    /// </summary>
    public async Task<Dictionary<string, object?>> SetJsChallengeTtlAsync(int domainId, int ttl)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/ddos/set-ttl/js", new Dictionary<string, object>
        {
            ["ttl"] = ttl
        });
    }

    #endregion

    #region Firewall

    /// <summary>
    /// Get firewall configs
    /// </summary>
    public async Task<Dictionary<string, object?>> GetFirewallConfigsAsync(int domainId)
    {
        return await _client.GetAsync($"/api/v1/cdn/ng/domains/{domainId}/firewall");
    }

    /// <summary>
    /// Set firewall configs
    /// </summary>
    public async Task<Dictionary<string, object?>> SetFirewallConfigsAsync(int domainId, Dictionary<string, object> data)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/firewall", data);
    }

    #endregion

    #region WAF

    /// <summary>
    /// Get WAF settings
    /// </summary>
    public async Task<Dictionary<string, object?>> GetWafSettingsAsync(int domainId)
    {
        return await _client.GetAsync($"/api/v1/cdn/ng/domains/{domainId}/waf");
    }

    /// <summary>
    /// Set WAF settings
    /// </summary>
    public async Task<Dictionary<string, object?>> SetWafSettingsAsync(int domainId, Dictionary<string, object> settings)
    {
        return await _client.PutAsync($"/api/v1/cdn/ng/domains/{domainId}/waf", settings);
    }

    /// <summary>
    /// Get WAF layers (rulesets)
    /// </summary>
    public async Task<Dictionary<string, object?>> GetWafLayersAsync(int domainId)
    {
        return await _client.GetAsync($"/api/v1/cdn/ng/domains/{domainId}/waf/layers");
    }

    /// <summary>
    /// Get WAF rules list
    /// </summary>
    public async Task<Dictionary<string, object?>> GetWafRulesAsync(int domainId)
    {
        return await _client.GetAsync($"/api/v1/cdn/ng/domains/{domainId}/waf/rules");
    }

    /// <summary>
    /// Get disabled WAF rules
    /// </summary>
    public async Task<Dictionary<string, object?>> GetDisabledWafRulesAsync(int domainId)
    {
        return await _client.GetAsync($"/api/v1/cdn/ng/domains/{domainId}/waf/disabled-rules");
    }

    /// <summary>
    /// Enable/disable WAF rule group
    /// </summary>
    public async Task<Dictionary<string, object?>> SwitchWafGroupAsync(int domainId, string groupId, bool enabled)
    {
        return await _client.PutAsync($"/api/v1/cdn/ng/domains/{domainId}/waf/switch-group", new Dictionary<string, object>
        {
            ["group_id"] = groupId,
            ["enabled"] = enabled ? 1 : 0
        });
    }

    /// <summary>
    /// Enable/disable individual WAF rule
    /// </summary>
    public async Task<Dictionary<string, object?>> SwitchWafRuleAsync(int domainId, string ruleId, bool enabled)
    {
        return await _client.PutAsync($"/api/v1/cdn/ng/domains/{domainId}/waf/switch-rule", new Dictionary<string, object>
        {
            ["rule_id"] = ruleId,
            ["enabled"] = enabled ? 1 : 0
        });
    }

    #endregion

    #region Page Rules

    /// <summary>
    /// Get all page rules
    /// </summary>
    public async Task<Dictionary<string, object?>> GetPageRulesAsync(int domainId)
    {
        return await _client.GetAsync($"/api/v1/cdn/ng/domains/{domainId}/paths");
    }

    /// <summary>
    /// Get page rules for WAF section
    /// </summary>
    public async Task<Dictionary<string, object?>> GetPageRulesWafAsync(int domainId)
    {
        return await _client.GetAsync($"/api/v1/cdn/ng/domains/{domainId}/paths/waf");
    }

    /// <summary>
    /// Get page rules for Rate Limit section
    /// </summary>
    public async Task<Dictionary<string, object?>> GetPageRulesRatelimitAsync(int domainId)
    {
        return await _client.GetAsync($"/api/v1/cdn/ng/domains/{domainId}/paths/ratelimit");
    }

    /// <summary>
    /// Get page rules for DDoS section
    /// </summary>
    public async Task<Dictionary<string, object?>> GetPageRulesDdosAsync(int domainId)
    {
        return await _client.GetAsync($"/api/v1/cdn/ng/domains/{domainId}/paths/ddos");
    }

    /// <summary>
    /// Get page rules for Firewall section
    /// </summary>
    public async Task<Dictionary<string, object?>> GetPageRulesFirewallAsync(int domainId)
    {
        return await _client.GetAsync($"/api/v1/cdn/ng/domains/{domainId}/paths/firewall");
    }

    /// <summary>
    /// Create a page rule path
    /// </summary>
    public async Task<Dictionary<string, object?>> CreatePageRulePathAsync(int domainId, Dictionary<string, object> data)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/paths", data);
    }

    /// <summary>
    /// Update page rule priority
    /// </summary>
    public async Task<Dictionary<string, object?>> SetPageRulePriorityAsync(int domainId, int pathId, int priority)
    {
        return await _client.PutAsync($"/api/v1/cdn/ng/domains/{domainId}/paths/{pathId}", new Dictionary<string, object>
        {
            ["priority"] = priority
        });
    }

    /// <summary>
    /// Delete a page rule path
    /// </summary>
    public async Task<Dictionary<string, object?>> DeletePageRulePathAsync(int domainId, int pathId)
    {
        return await _client.DeleteAsync($"/api/v1/cdn/ng/domains/{domainId}/paths/{pathId}");
    }

    /// <summary>
    /// Create/set rule for a page rule path
    /// </summary>
    public async Task<Dictionary<string, object?>> CreateRuleAsync(int domainId, int pathId, Dictionary<string, object> data)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/paths/{pathId}/rules", data);
    }

    /// <summary>
    /// Delete rule from a page rule path
    /// </summary>
    public async Task<Dictionary<string, object?>> DeleteRuleAsync(int domainId, int pathId, string ruleType)
    {
        return await _client.DeleteAsync($"/api/v1/cdn/ng/domains/{domainId}/paths/{pathId}/rules/{ruleType}");
    }

    /// <summary>
    /// Set rule directly (without path)
    /// </summary>
    public async Task<Dictionary<string, object?>> SetDirectRuleAsync(int domainId, string section, Dictionary<string, object> settings)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/paths/direct-rule/{section}", settings);
    }

    #endregion

    #region Clusters

    /// <summary>
    /// Get clusters (origin pools)
    /// </summary>
    public async Task<Dictionary<string, object?>> GetClustersAsync(int domainId)
    {
        return await _client.GetAsync($"/api/v1/cdn/ng/domains/{domainId}/cluster");
    }

    /// <summary>
    /// Get cluster assignments (which paths use which clusters)
    /// </summary>
    public async Task<Dictionary<string, object?>> GetClusterAssignmentsAsync(int domainId)
    {
        return await _client.GetAsync($"/api/v1/cdn/ng/domains/{domainId}/cluster/assignments");
    }

    /// <summary>
    /// Add a cluster
    /// </summary>
    public async Task<Dictionary<string, object?>> AddClusterAsync(int domainId, Dictionary<string, object> data)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/cluster", data);
    }

    /// <summary>
    /// Update a cluster
    /// </summary>
    public async Task<Dictionary<string, object?>> UpdateClusterAsync(int domainId, int clusterId, Dictionary<string, object> data)
    {
        return await _client.PutAsync($"/api/v1/cdn/ng/domains/{domainId}/cluster/{clusterId}", data);
    }

    /// <summary>
    /// Delete a cluster
    /// </summary>
    public async Task<Dictionary<string, object?>> DeleteClusterAsync(int domainId, int clusterId)
    {
        return await _client.DeleteAsync($"/api/v1/cdn/ng/domains/{domainId}/cluster/{clusterId}");
    }

    /// <summary>
    /// Add server to cluster
    /// </summary>
    public async Task<Dictionary<string, object?>> AddServerToClusterAsync(int domainId, int clusterId, Dictionary<string, object> data)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/cluster/{clusterId}/servers", data);
    }

    /// <summary>
    /// Remove server from cluster
    /// </summary>
    public async Task<Dictionary<string, object?>> RemoveServerFromClusterAsync(int domainId, int clusterId, int serverId)
    {
        return await _client.DeleteAsync($"/api/v1/cdn/ng/domains/{domainId}/cluster/{clusterId}/servers/{serverId}");
    }

    #endregion

    #region Log Forwarders

    /// <summary>
    /// Get log forwarders
    /// </summary>
    public async Task<Dictionary<string, object?>> GetLogForwardersAsync(int domainId)
    {
        return await _client.GetAsync($"/api/v1/cdn/ng/domains/{domainId}/log-forwarders");
    }

    /// <summary>
    /// Add log forwarder
    /// </summary>
    public async Task<Dictionary<string, object?>> AddLogForwarderAsync(int domainId, Dictionary<string, object> data)
    {
        return await _client.PostAsync($"/api/v1/cdn/ng/domains/{domainId}/log-forwarders", data);
    }

    /// <summary>
    /// Update log forwarder
    /// </summary>
    public async Task<Dictionary<string, object?>> UpdateLogForwarderAsync(int domainId, int loggerId, Dictionary<string, object> data)
    {
        return await _client.PutAsync($"/api/v1/cdn/ng/domains/{domainId}/log-forwarders/{loggerId}", data);
    }

    /// <summary>
    /// Delete log forwarder
    /// </summary>
    public async Task<Dictionary<string, object?>> DeleteLogForwarderAsync(int domainId, int loggerId)
    {
        return await _client.DeleteAsync($"/api/v1/cdn/ng/domains/{domainId}/log-forwarders/{loggerId}");
    }

    #endregion

    #region Custom Pages

    /// <summary>
    /// Get custom error pages
    /// </summary>
    public async Task<Dictionary<string, object?>> GetCustomPagesAsync(int domainId)
    {
        return await _client.GetAsync($"/api/v1/cdn/ng/domains/{domainId}/custom-pages");
    }

    /// <summary>
    /// Set custom error pages
    /// </summary>
    public async Task<Dictionary<string, object?>> SetCustomPagesAsync(int domainId, Dictionary<string, object> pages)
    {
        return await _client.PutAsync($"/api/v1/cdn/ng/domains/{domainId}/custom-pages", pages);
    }

    /// <summary>
    /// Delete custom pages (reset to default)
    /// </summary>
    public async Task<Dictionary<string, object?>> DeleteCustomPagesAsync(int domainId)
    {
        return await _client.DeleteAsync($"/api/v1/cdn/ng/domains/{domainId}/custom-pages");
    }

    #endregion

    #region Plans

    /// <summary>
    /// Get available CDN plans
    /// </summary>
    public async Task<Dictionary<string, object?>> GetPlansAsync(int? domainId = null)
    {
        var data = domainId.HasValue
            ? new Dictionary<string, object> { ["domain_id"] = domainId.Value }
            : null;
        return await _client.GetAsync("/api/v1/cdn/ng/plans", data);
    }

    /// <summary>
    /// Change domain plan
    /// </summary>
    public async Task<Dictionary<string, object?>> ChangePlanAsync(int domainId, int planId)
    {
        return await _client.PostAsync("/api/v1/cdn/ng/plans", new Dictionary<string, object>
        {
            ["domain_id"] = domainId,
            ["plan_id"] = planId
        });
    }

    #endregion
}
