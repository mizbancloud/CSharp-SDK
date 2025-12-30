# MizbanCloud C# SDK

Official C# SDK for interacting with MizbanCloud CDN and Cloud APIs.

## Requirements

- .NET 6.0 or higher

## Installation

### NuGet Package Manager

```bash
dotnet add package MizbanCloud
```

### Package Manager Console

```powershell
Install-Package MizbanCloud
```

## Quick Start

```csharp
using MizbanCloud;

// Create client instance
using var client = new MizbanCloudClient(new MizbanCloudConfig
{
    BaseUrl = "https://auth.mizbancloud.com"
});

// Set API token
client.SetToken("your-api-token");

// List CDN domains
var domains = await client.Cdn.ListDomainsAsync();

// List cloud servers
var servers = await client.Cloud.ListServersAsync();
```

## Configuration

```csharp
var config = new MizbanCloudConfig
{
    BaseUrl = "https://auth.mizbancloud.com", // API base URL
    Timeout = 30,                              // Request timeout in seconds
    Language = "en",                           // Response language: "en" or "fa"
    Headers = new Dictionary<string, string>   // Additional headers
    {
        ["X-Custom-Header"] = "value"
    }
};

using var client = new MizbanCloudClient(config);
```

## Modules

### Auth Module

Token management and wallet operations.

```csharp
// Set API token
client.Auth.SetApiToken("your-token");

// Get current token
var token = client.Auth.GetApiToken();

// Clear token
client.Auth.ClearApiToken();

// Get wallet balance
var wallet = await client.Auth.GetWalletAsync();
```

### CDN Module

Complete CDN management: domains, DNS, SSL, cache, security, WAF, page rules, and more.

#### Domains

```csharp
// List all domains
var domains = await client.Cdn.ListDomainsAsync();

// Get domain details
var domain = await client.Cdn.GetDomainAsync(domainId);

// Add a new domain
var result = await client.Cdn.AddDomainAsync(new Dictionary<string, object>
{
    ["domain"] = "example.com"
});

// Delete domain (requires SMS confirmation)
await client.Cdn.SendDeleteConfirmCodeAsync(domainId);
await client.Cdn.DeleteDomainAsync(domainId, confirmCode);

// Get domain usage/analytics
var usage = await client.Cdn.GetUsageAsync(domainId);
```

#### DNS Records

```csharp
// List DNS records
var records = await client.Cdn.ListDnsRecordsAsync(domainId);

// Add DNS record
var record = await client.Cdn.AddDnsRecordAsync(domainId, new Dictionary<string, object>
{
    ["type"] = "A",
    ["name"] = "www",
    ["value"] = "1.2.3.4",
    ["ttl"] = 3600,
    ["proxied"] = true
});

// Update DNS record
await client.Cdn.UpdateDnsRecordAsync(domainId, recordId, new Dictionary<string, object>
{
    ["value"] = "5.6.7.8"
});

// Delete DNS record
await client.Cdn.DeleteDnsRecordAsync(domainId, recordId);

// Enable DNSSEC
await client.Cdn.SetDnssecAsync(domainId, true);
```

#### SSL/HTTPS

```csharp
// List SSL certificates
var certs = await client.Cdn.ListSslAsync(domainId);

// Request free SSL (Let's Encrypt)
await client.Cdn.RequestFreeSslAsync(domainId);

// Add custom SSL certificate
await client.Cdn.AddCustomSslAsync(domainId, new Dictionary<string, object>
{
    ["certificate"] = "-----BEGIN CERTIFICATE-----...",
    ["private_key"] = "-----BEGIN PRIVATE KEY-----..."
});

// Configure HSTS
await client.Cdn.SetHstsAsync(domainId, new Dictionary<string, object>
{
    ["enabled"] = true,
    ["max_age"] = 31536000,
    ["include_subdomains"] = true
});

// Enable HTTPS redirect
await client.Cdn.SetHttpsRedirectAsync(domainId, true);
```

#### Cache

```csharp
// Get cache settings
var settings = await client.Cdn.GetCacheSettingsAsync(domainId);

// Set cache mode
await client.Cdn.SetCacheModeAsync(domainId, "aggressive");

// Set cache TTL
await client.Cdn.SetCacheTtlAsync(domainId, 86400);

// Enable developer mode (bypass cache)
await client.Cdn.SetDeveloperModeAsync(domainId, true);

// Purge all cache
await client.Cdn.PurgeCacheAsync(domainId, new Dictionary<string, object>
{
    ["purge_all"] = true
});
```

#### DDoS Protection

```csharp
// Get DDoS settings
var settings = await client.Cdn.GetDdosSettingsAsync(domainId);

// Set DDoS settings
await client.Cdn.SetDdosSettingsAsync(domainId, new Dictionary<string, object>
{
    ["mode"] = "high"
});
```

#### Firewall & WAF

```csharp
// Get firewall configs
var configs = await client.Cdn.GetFirewallConfigsAsync(domainId);

// Get WAF settings
var waf = await client.Cdn.GetWafSettingsAsync(domainId);

// Set WAF settings
await client.Cdn.SetWafSettingsAsync(domainId, new Dictionary<string, object>
{
    ["enabled"] = true,
    ["mode"] = "block"
});
```

### Cloud Module

Complete IaaS management: servers, firewall, networks, volumes, snapshots, SSH keys.

#### Servers

```csharp
// List all servers
var servers = await client.Cloud.ListServersAsync();

// Get server details
var server = await client.Cloud.GetServerAsync(serverId);

// Create a new server
var newServer = await client.Cloud.CreateServerAsync(new Dictionary<string, object>
{
    ["name"] = "my-server",
    ["datacenter_id"] = 1,
    ["os_id"] = 1,
    ["cpu"] = 2,
    ["ram"] = 4096,
    ["disk"] = 50
});

// Rename server
await client.Cloud.RenameServerAsync(serverId, "new-name");

// Delete server
await client.Cloud.DeleteServerAsync(serverId);
```

#### Power Management

```csharp
// Power on
await client.Cloud.PowerOnAsync(serverId);

// Power off (hard)
await client.Cloud.PowerOffAsync(serverId);

// Reboot (hard)
await client.Cloud.RebootAsync(serverId);

// Restart (soft/graceful)
await client.Cloud.RestartAsync(serverId);
```

#### Security Groups (Firewall)

```csharp
// List security groups
var groups = await client.Cloud.ListSecurityGroupsAsync();

// Create security group
var group = await client.Cloud.CreateSecurityGroupAsync(new Dictionary<string, object>
{
    ["name"] = "web-servers"
});

// Add security rule
await client.Cloud.AddSecurityRuleAsync(new Dictionary<string, object>
{
    ["security_group_id"] = groupId,
    ["direction"] = "ingress",
    ["protocol"] = "tcp",
    ["port_range_min"] = 80,
    ["port_range_max"] = 80,
    ["remote_ip_prefix"] = "0.0.0.0/0"
});
```

#### Volumes

```csharp
// List volumes
var volumes = await client.Cloud.ListVolumesAsync();

// Create volume
var volume = await client.Cloud.CreateVolumeAsync(new Dictionary<string, object>
{
    ["name"] = "data-volume",
    ["size"] = 100,
    ["datacenter_id"] = 1
});

// Attach volume to server
await client.Cloud.AttachVolumeAsync(new Dictionary<string, object>
{
    ["volume_id"] = volumeId,
    ["server_id"] = serverId
});
```

#### SSH Keys

```csharp
// List SSH keys
var keys = await client.Cloud.ListSshKeysAsync();

// Create SSH key
var key = await client.Cloud.CreateSshKeyAsync(new Dictionary<string, object>
{
    ["name"] = "my-key",
    ["public_key"] = "ssh-rsa AAAA..."
});

// Generate random SSH key pair
var keyPair = await client.Cloud.GenerateRandomSshKeyAsync();
```

### Statics Module

Static catalog data for server creation.

```csharp
// List available datacenters
var datacenters = await client.Statics.ListDatacentersAsync();

// List available operating systems
var osList = await client.Statics.ListOperatingSystemsAsync();

// Get cache time options
var cacheTimes = await client.Statics.GetCacheTimesAsync();
```

## Error Handling

```csharp
using MizbanCloud.Exceptions;

try
{
    var domains = await client.Cdn.ListDomainsAsync();
}
catch (MizbanCloudException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
    Console.WriteLine($"Status Code: {ex.StatusCode}");

    // Get validation errors
    if (ex.Fields != null)
    {
        foreach (var field in ex.Fields)
        {
            Console.WriteLine($"  {field.Key}: {field.Value}");
        }
    }
}
```

## Language Support

```csharp
// Set language for API responses
client.SetLanguage("fa"); // Persian
client.SetLanguage("en"); // English (default)

// Get current language
var lang = client.GetLanguage();
```

## Authentication Status

```csharp
// Check if authenticated
if (client.IsAuthenticated())
{
    Console.WriteLine("Token is set");
}

// Get current token
var token = client.GetToken();
```

## Building from Source

```bash
# Restore dependencies
dotnet restore

# Build
dotnet build

# Run tests
dotnet test
```

## License

MIT License
