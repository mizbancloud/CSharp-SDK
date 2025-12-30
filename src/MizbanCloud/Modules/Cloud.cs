namespace MizbanCloud.Modules;

/// <summary>
/// Cloud Module
/// Complete IaaS management: servers, firewall, networks, volumes, snapshots, SSH keys.
/// </summary>
public class Cloud
{
    private readonly MizbanCloudHttpClient _client;

    internal Cloud(MizbanCloudHttpClient client)
    {
        _client = client;
    }

    #region Servers

    /// <summary>
    /// List all servers
    /// </summary>
    public async Task<Dictionary<string, object?>> ListServersAsync()
    {
        return await _client.GetAsync("/api/v1/cloud/servers");
    }

    /// <summary>
    /// Get server details
    /// </summary>
    public async Task<Dictionary<string, object?>> GetServerAsync(int serverId)
    {
        return await _client.GetAsync($"/api/v1/cloud/servers/{serverId}");
    }

    /// <summary>
    /// Long poll for server status changes
    /// </summary>
    public async Task<Dictionary<string, object?>> PollServerAsync(int serverId)
    {
        return await _client.GetAsync($"/api/v1/cloud/servers/{serverId}/poll");
    }

    /// <summary>
    /// Create a new server
    /// </summary>
    public async Task<Dictionary<string, object?>> CreateServerAsync(Dictionary<string, object> data)
    {
        return await _client.PostAsync("/api/v1/cloud/servers", data);
    }

    /// <summary>
    /// Delete a server
    /// </summary>
    public async Task<Dictionary<string, object?>> DeleteServerAsync(int serverId)
    {
        return await _client.DeleteAsync($"/api/v1/cloud/servers/{serverId}");
    }

    /// <summary>
    /// Rename a server
    /// </summary>
    public async Task<Dictionary<string, object?>> RenameServerAsync(int serverId, string name)
    {
        return await _client.PostAsync($"/api/v1/cloud/servers/{serverId}/rename", new Dictionary<string, object>
        {
            ["name"] = name
        });
    }

    /// <summary>
    /// Resize server (change CPU/RAM)
    /// </summary>
    public async Task<Dictionary<string, object?>> ResizeServerAsync(int serverId, Dictionary<string, object> data)
    {
        return await _client.PutAsync($"/api/v1/cloud/servers/{serverId}/rebuild/hardware", data);
    }

    /// <summary>
    /// Reload OS (reinstall)
    /// </summary>
    public async Task<Dictionary<string, object?>> ReloadOsAsync(int serverId, Dictionary<string, object> data)
    {
        return await _client.PutAsync($"/api/v1/cloud/servers/{serverId}/rebuild/software", data);
    }

    #endregion

    #region Power Management

    /// <summary>
    /// Power on server
    /// </summary>
    public async Task<Dictionary<string, object?>> PowerOnAsync(int serverId)
    {
        return await _client.PutAsync($"/api/v1/cloud/servers/{serverId}/power/on");
    }

    /// <summary>
    /// Power off server (hard)
    /// </summary>
    public async Task<Dictionary<string, object?>> PowerOffAsync(int serverId)
    {
        return await _client.PutAsync($"/api/v1/cloud/servers/{serverId}/power/off");
    }

    /// <summary>
    /// Reboot server (hard reboot)
    /// </summary>
    public async Task<Dictionary<string, object?>> RebootAsync(int serverId)
    {
        return await _client.PutAsync($"/api/v1/cloud/servers/{serverId}/power/reboot");
    }

    /// <summary>
    /// Restart server (soft/graceful reboot)
    /// </summary>
    public async Task<Dictionary<string, object?>> RestartAsync(int serverId)
    {
        return await _client.PutAsync($"/api/v1/cloud/servers/{serverId}/power/restart");
    }

    #endregion

    #region Access

    /// <summary>
    /// Get VNC console access
    /// </summary>
    public async Task<Dictionary<string, object?>> GetVncAsync(int serverId)
    {
        return await _client.GetAsync($"/api/v1/cloud/servers/{serverId}/access/vnc");
    }

    /// <summary>
    /// Reset root password
    /// </summary>
    public async Task<Dictionary<string, object?>> ResetPasswordAsync(int serverId, Dictionary<string, object> data)
    {
        return await _client.PutAsync($"/api/v1/cloud/servers/{serverId}/reset-password", data);
    }

    /// <summary>
    /// Get initial password (for newly created servers)
    /// </summary>
    public async Task<Dictionary<string, object?>> GetInitialPasswordAsync(int serverId)
    {
        return await _client.PostAsync($"/api/v1/cloud/servers/{serverId}/get-password");
    }

    #endregion

    #region Rescue Mode

    /// <summary>
    /// Boot into rescue mode
    /// </summary>
    public async Task<Dictionary<string, object?>> RescueAsync(int serverId, Dictionary<string, object> data)
    {
        return await _client.PostAsync($"/api/v1/cloud/servers/{serverId}/rescue", data);
    }

    /// <summary>
    /// Exit rescue mode
    /// </summary>
    public async Task<Dictionary<string, object?>> UnrescueAsync(int serverId)
    {
        return await _client.PostAsync($"/api/v1/cloud/servers/{serverId}/unrescue");
    }

    #endregion

    #region Autopilot (High Availability)

    /// <summary>
    /// Enable autopilot (HA)
    /// </summary>
    public async Task<Dictionary<string, object?>> EnableAutopilotAsync(int serverId)
    {
        return await _client.PostAsync($"/api/v1/cloud/servers/{serverId}/autopilot/enable");
    }

    /// <summary>
    /// Disable autopilot (HA)
    /// </summary>
    public async Task<Dictionary<string, object?>> DisableAutopilotAsync(int serverId)
    {
        return await _client.DeleteAsync($"/api/v1/cloud/servers/{serverId}/autopilot/disable");
    }

    #endregion

    #region Monitoring

    /// <summary>
    /// Get server action logs
    /// </summary>
    public async Task<Dictionary<string, object?>> GetLogsAsync(int serverId)
    {
        return await _client.GetAsync($"/api/v1/cloud/servers/{serverId}/logs");
    }

    /// <summary>
    /// Get server metrics/charts
    /// </summary>
    public async Task<Dictionary<string, object?>> GetChartsAsync(int serverId, Dictionary<string, object> data)
    {
        return await _client.GetAsync($"/api/v1/cloud/servers/{serverId}/reports", data);
    }

    /// <summary>
    /// Get traffic usage for all servers
    /// </summary>
    public async Task<Dictionary<string, object?>> GetTrafficUsageAsync()
    {
        return await _client.GetAsync("/api/v1/cloud/servers/traffics");
    }

    /// <summary>
    /// Get traffic usage (alternate endpoint)
    /// </summary>
    public async Task<Dictionary<string, object?>> GetTrafficsAsync()
    {
        return await _client.GetAsync("/api/v1/cloud/traffics");
    }

    #endregion

    #region Test Servers

    /// <summary>
    /// Convert test server to permanent
    /// </summary>
    public async Task<Dictionary<string, object?>> ConvertToPermanentAsync(int serverId)
    {
        return await _client.PostAsync($"/api/v1/cloud/servers/{serverId}/permenant");
    }

    #endregion

    #region Firewall / Security Groups

    /// <summary>
    /// List security groups
    /// </summary>
    public async Task<Dictionary<string, object?>> ListSecurityGroupsAsync()
    {
        return await _client.GetAsync("/api/v1/cloud/firewall");
    }

    /// <summary>
    /// Create security group
    /// </summary>
    public async Task<Dictionary<string, object?>> CreateSecurityGroupAsync(Dictionary<string, object> data)
    {
        return await _client.PostAsync("/api/v1/cloud/firewall", data);
    }

    /// <summary>
    /// Delete security group
    /// </summary>
    public async Task<Dictionary<string, object?>> DeleteSecurityGroupAsync(int firewallId)
    {
        return await _client.DeleteAsync($"/api/v1/cloud/firewall/{firewallId}");
    }

    /// <summary>
    /// Add security rule
    /// </summary>
    public async Task<Dictionary<string, object?>> AddSecurityRuleAsync(Dictionary<string, object> data)
    {
        return await _client.PostAsync("/api/v1/cloud/firewall/rule", data);
    }

    /// <summary>
    /// Remove security rule
    /// </summary>
    public async Task<Dictionary<string, object?>> RemoveSecurityRuleAsync(int ruleId)
    {
        return await _client.DeleteAsync($"/api/v1/cloud/firewall/rule/{ruleId}");
    }

    /// <summary>
    /// Attach firewall to server
    /// </summary>
    public async Task<Dictionary<string, object?>> AttachFirewallAsync(Dictionary<string, object> data)
    {
        return await _client.PostAsync("/api/v1/cloud/firewall/attach", data);
    }

    /// <summary>
    /// Detach firewall from server
    /// </summary>
    public async Task<Dictionary<string, object?>> DetachFirewallAsync(Dictionary<string, object> data)
    {
        return await _client.PostAsync("/api/v1/cloud/firewall/detach", data);
    }

    #endregion

    #region Private Networks

    /// <summary>
    /// List private networks
    /// </summary>
    public async Task<Dictionary<string, object?>> ListPrivateNetworksAsync()
    {
        return await _client.GetAsync("/api/v1/cloud/private-networks");
    }

    /// <summary>
    /// Create private network
    /// </summary>
    public async Task<Dictionary<string, object?>> CreatePrivateNetworkAsync(Dictionary<string, object> data)
    {
        return await _client.PostAsync("/api/v1/cloud/private-networks", data);
    }

    /// <summary>
    /// Update private network
    /// </summary>
    public async Task<Dictionary<string, object?>> UpdatePrivateNetworkAsync(int networkId, Dictionary<string, object> data)
    {
        return await _client.PutAsync($"/api/v1/cloud/private-networks/{networkId}", data);
    }

    /// <summary>
    /// Delete private network
    /// </summary>
    public async Task<Dictionary<string, object?>> DeletePrivateNetworkAsync(int networkId)
    {
        return await _client.DeleteAsync($"/api/v1/cloud/private-networks/{networkId}");
    }

    /// <summary>
    /// Attach server to private network
    /// </summary>
    public async Task<Dictionary<string, object?>> AttachToPrivateNetworkAsync(Dictionary<string, object> data)
    {
        return await _client.PostAsync("/api/v1/cloud/private-networks/attach", data);
    }

    /// <summary>
    /// Detach server from private network
    /// </summary>
    public async Task<Dictionary<string, object?>> DetachFromPrivateNetworkAsync(Dictionary<string, object> data)
    {
        return await _client.PostAsync("/api/v1/cloud/private-networks/detach", data);
    }

    /// <summary>
    /// Purge all attachments from a network
    /// </summary>
    public async Task<Dictionary<string, object?>> PurgeNetworkAttachmentsAsync(int networkId)
    {
        return await _client.PostAsync($"/api/v1/cloud/private-networks/{networkId}/purge-attachments");
    }

    #endregion

    #region Public Networks

    /// <summary>
    /// Attach public network to server
    /// </summary>
    public async Task<Dictionary<string, object?>> AttachPublicNetworkAsync(int serverId)
    {
        return await _client.PostAsync("/api/v1/cloud/public-networks/attach", new Dictionary<string, object>
        {
            ["server_id"] = serverId
        });
    }

    /// <summary>
    /// Detach public network from server
    /// </summary>
    public async Task<Dictionary<string, object?>> DetachPublicNetworkAsync(int serverId)
    {
        return await _client.PostAsync("/api/v1/cloud/public-networks/detach", new Dictionary<string, object>
        {
            ["server_id"] = serverId
        });
    }

    #endregion

    #region Volumes

    /// <summary>
    /// List volumes
    /// </summary>
    public async Task<Dictionary<string, object?>> ListVolumesAsync()
    {
        return await _client.GetAsync("/api/v1/cloud/volumes");
    }

    /// <summary>
    /// Get volume details
    /// </summary>
    public async Task<Dictionary<string, object?>> GetVolumeAsync(int volumeId)
    {
        return await _client.GetAsync($"/api/v1/cloud/volumes/{volumeId}");
    }

    /// <summary>
    /// Create volume
    /// </summary>
    public async Task<Dictionary<string, object?>> CreateVolumeAsync(Dictionary<string, object> data)
    {
        return await _client.PostAsync("/api/v1/cloud/volumes", data);
    }

    /// <summary>
    /// Update/resize volume
    /// </summary>
    public async Task<Dictionary<string, object?>> UpdateVolumeAsync(int volumeId, Dictionary<string, object> data)
    {
        return await _client.PutAsync($"/api/v1/cloud/volumes/{volumeId}", data);
    }

    /// <summary>
    /// Delete volume
    /// </summary>
    public async Task<Dictionary<string, object?>> DeleteVolumeAsync(int volumeId)
    {
        return await _client.DeleteAsync($"/api/v1/cloud/volumes/{volumeId}");
    }

    /// <summary>
    /// Attach volume to server
    /// </summary>
    public async Task<Dictionary<string, object?>> AttachVolumeAsync(Dictionary<string, object> data)
    {
        return await _client.PostAsync("/api/v1/cloud/volumes/attach", data);
    }

    /// <summary>
    /// Detach volume from server
    /// </summary>
    public async Task<Dictionary<string, object?>> DetachVolumeAsync(int volumeId)
    {
        return await _client.PostAsync("/api/v1/cloud/volumes/detach", new Dictionary<string, object>
        {
            ["volume_id"] = volumeId
        });
    }

    /// <summary>
    /// Sync volumes with OpenStack
    /// </summary>
    public async Task<Dictionary<string, object?>> SyncVolumesAsync()
    {
        return await _client.PostAsync("/api/v1/cloud/volumes/sync");
    }

    #endregion

    #region Snapshots

    /// <summary>
    /// List snapshots
    /// </summary>
    public async Task<Dictionary<string, object?>> ListSnapshotsAsync()
    {
        return await _client.GetAsync("/api/v1/cloud/snapshots");
    }

    /// <summary>
    /// Get snapshot details
    /// </summary>
    public async Task<Dictionary<string, object?>> GetSnapshotAsync(int snapshotId)
    {
        return await _client.GetAsync($"/api/v1/cloud/snapshots/{snapshotId}");
    }

    /// <summary>
    /// Create snapshot
    /// </summary>
    public async Task<Dictionary<string, object?>> CreateSnapshotAsync(Dictionary<string, object> data)
    {
        return await _client.PostAsync("/api/v1/cloud/snapshots", data);
    }

    /// <summary>
    /// Delete snapshot
    /// </summary>
    public async Task<Dictionary<string, object?>> DeleteSnapshotAsync(int snapshotId)
    {
        return await _client.DeleteAsync($"/api/v1/cloud/snapshots/{snapshotId}");
    }

    /// <summary>
    /// Sync snapshots with OpenStack
    /// </summary>
    public async Task<Dictionary<string, object?>> SyncSnapshotsAsync()
    {
        return await _client.PostAsync("/api/v1/cloud/snapshots/sync");
    }

    #endregion

    #region SSH Keys

    /// <summary>
    /// List SSH keys
    /// </summary>
    public async Task<Dictionary<string, object?>> ListSshKeysAsync()
    {
        return await _client.GetAsync("/api/v1/cloud/ssh");
    }

    /// <summary>
    /// Get SSH key details
    /// </summary>
    public async Task<Dictionary<string, object?>> GetSshKeyAsync(int keyId)
    {
        return await _client.GetAsync($"/api/v1/cloud/ssh/{keyId}");
    }

    /// <summary>
    /// Create SSH key
    /// </summary>
    public async Task<Dictionary<string, object?>> CreateSshKeyAsync(Dictionary<string, object> data)
    {
        return await _client.PostAsync("/api/v1/cloud/ssh", data);
    }

    /// <summary>
    /// Delete SSH key
    /// </summary>
    public async Task<Dictionary<string, object?>> DeleteSshKeyAsync(int keyId)
    {
        return await _client.DeleteAsync($"/api/v1/cloud/ssh/{keyId}");
    }

    /// <summary>
    /// Generate random SSH key pair
    /// </summary>
    public async Task<Dictionary<string, object?>> GenerateRandomSshKeyAsync()
    {
        return await _client.GetAsync("/api/v1/cloud/ssh/random");
    }

    #endregion
}
