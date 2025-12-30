using Xunit;
using System.Reflection;

namespace MizbanCloud.Tests;

public class CloudTests
{
    private readonly Type _cloudType = typeof(MizbanCloud.Modules.Cloud);

    [Fact]
    public void Cloud_Module_Exists()
    {
        using var client = new MizbanCloudClient();
        Assert.NotNull(client.Cloud);
    }

    [Fact]
    public void Cloud_Has_AtLeast_55_PublicMethods()
    {
        var methods = _cloudType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
        Assert.True(methods.Length >= 55, $"Expected at least 55 methods, found {methods.Length}");
    }

    // Server Methods
    [Fact] public void ListServersAsync_Exists() => AssertMethodExists("ListServersAsync");
    [Fact] public void GetServerAsync_Exists() => AssertMethodExists("GetServerAsync");
    [Fact] public void PollServerAsync_Exists() => AssertMethodExists("PollServerAsync");
    [Fact] public void CreateServerAsync_Exists() => AssertMethodExists("CreateServerAsync");
    [Fact] public void DeleteServerAsync_Exists() => AssertMethodExists("DeleteServerAsync");
    [Fact] public void RenameServerAsync_Exists() => AssertMethodExists("RenameServerAsync");
    [Fact] public void ResizeServerAsync_Exists() => AssertMethodExists("ResizeServerAsync");
    [Fact] public void ReloadOsAsync_Exists() => AssertMethodExists("ReloadOsAsync");

    // Power Management Methods
    [Fact] public void PowerOnAsync_Exists() => AssertMethodExists("PowerOnAsync");
    [Fact] public void PowerOffAsync_Exists() => AssertMethodExists("PowerOffAsync");
    [Fact] public void RebootAsync_Exists() => AssertMethodExists("RebootAsync");
    [Fact] public void RestartAsync_Exists() => AssertMethodExists("RestartAsync");

    // Access Methods
    [Fact] public void GetVncAsync_Exists() => AssertMethodExists("GetVncAsync");
    [Fact] public void ResetPasswordAsync_Exists() => AssertMethodExists("ResetPasswordAsync");
    [Fact] public void GetInitialPasswordAsync_Exists() => AssertMethodExists("GetInitialPasswordAsync");

    // Rescue Mode Methods
    [Fact] public void RescueAsync_Exists() => AssertMethodExists("RescueAsync");
    [Fact] public void UnrescueAsync_Exists() => AssertMethodExists("UnrescueAsync");

    // Autopilot Methods
    [Fact] public void EnableAutopilotAsync_Exists() => AssertMethodExists("EnableAutopilotAsync");
    [Fact] public void DisableAutopilotAsync_Exists() => AssertMethodExists("DisableAutopilotAsync");

    // Monitoring Methods
    [Fact] public void GetLogsAsync_Exists() => AssertMethodExists("GetLogsAsync");
    [Fact] public void GetChartsAsync_Exists() => AssertMethodExists("GetChartsAsync");
    [Fact] public void GetTrafficUsageAsync_Exists() => AssertMethodExists("GetTrafficUsageAsync");
    [Fact] public void GetTrafficsAsync_Exists() => AssertMethodExists("GetTrafficsAsync");

    // Test Server Methods
    [Fact] public void ConvertToPermanentAsync_Exists() => AssertMethodExists("ConvertToPermanentAsync");

    // Security Group Methods
    [Fact] public void ListSecurityGroupsAsync_Exists() => AssertMethodExists("ListSecurityGroupsAsync");
    [Fact] public void CreateSecurityGroupAsync_Exists() => AssertMethodExists("CreateSecurityGroupAsync");
    [Fact] public void DeleteSecurityGroupAsync_Exists() => AssertMethodExists("DeleteSecurityGroupAsync");
    [Fact] public void AddSecurityRuleAsync_Exists() => AssertMethodExists("AddSecurityRuleAsync");
    [Fact] public void RemoveSecurityRuleAsync_Exists() => AssertMethodExists("RemoveSecurityRuleAsync");
    [Fact] public void AttachFirewallAsync_Exists() => AssertMethodExists("AttachFirewallAsync");
    [Fact] public void DetachFirewallAsync_Exists() => AssertMethodExists("DetachFirewallAsync");

    // Private Network Methods
    [Fact] public void ListPrivateNetworksAsync_Exists() => AssertMethodExists("ListPrivateNetworksAsync");
    [Fact] public void CreatePrivateNetworkAsync_Exists() => AssertMethodExists("CreatePrivateNetworkAsync");
    [Fact] public void UpdatePrivateNetworkAsync_Exists() => AssertMethodExists("UpdatePrivateNetworkAsync");
    [Fact] public void DeletePrivateNetworkAsync_Exists() => AssertMethodExists("DeletePrivateNetworkAsync");
    [Fact] public void AttachToPrivateNetworkAsync_Exists() => AssertMethodExists("AttachToPrivateNetworkAsync");
    [Fact] public void DetachFromPrivateNetworkAsync_Exists() => AssertMethodExists("DetachFromPrivateNetworkAsync");
    [Fact] public void PurgeNetworkAttachmentsAsync_Exists() => AssertMethodExists("PurgeNetworkAttachmentsAsync");

    // Public Network Methods
    [Fact] public void AttachPublicNetworkAsync_Exists() => AssertMethodExists("AttachPublicNetworkAsync");
    [Fact] public void DetachPublicNetworkAsync_Exists() => AssertMethodExists("DetachPublicNetworkAsync");

    // Volume Methods
    [Fact] public void ListVolumesAsync_Exists() => AssertMethodExists("ListVolumesAsync");
    [Fact] public void GetVolumeAsync_Exists() => AssertMethodExists("GetVolumeAsync");
    [Fact] public void CreateVolumeAsync_Exists() => AssertMethodExists("CreateVolumeAsync");
    [Fact] public void UpdateVolumeAsync_Exists() => AssertMethodExists("UpdateVolumeAsync");
    [Fact] public void DeleteVolumeAsync_Exists() => AssertMethodExists("DeleteVolumeAsync");
    [Fact] public void AttachVolumeAsync_Exists() => AssertMethodExists("AttachVolumeAsync");
    [Fact] public void DetachVolumeAsync_Exists() => AssertMethodExists("DetachVolumeAsync");
    [Fact] public void SyncVolumesAsync_Exists() => AssertMethodExists("SyncVolumesAsync");

    // Snapshot Methods
    [Fact] public void ListSnapshotsAsync_Exists() => AssertMethodExists("ListSnapshotsAsync");
    [Fact] public void GetSnapshotAsync_Exists() => AssertMethodExists("GetSnapshotAsync");
    [Fact] public void CreateSnapshotAsync_Exists() => AssertMethodExists("CreateSnapshotAsync");
    [Fact] public void DeleteSnapshotAsync_Exists() => AssertMethodExists("DeleteSnapshotAsync");
    [Fact] public void SyncSnapshotsAsync_Exists() => AssertMethodExists("SyncSnapshotsAsync");

    // SSH Key Methods
    [Fact] public void ListSshKeysAsync_Exists() => AssertMethodExists("ListSshKeysAsync");
    [Fact] public void GetSshKeyAsync_Exists() => AssertMethodExists("GetSshKeyAsync");
    [Fact] public void CreateSshKeyAsync_Exists() => AssertMethodExists("CreateSshKeyAsync");
    [Fact] public void DeleteSshKeyAsync_Exists() => AssertMethodExists("DeleteSshKeyAsync");
    [Fact] public void GenerateRandomSshKeyAsync_Exists() => AssertMethodExists("GenerateRandomSshKeyAsync");

    private void AssertMethodExists(string methodName)
    {
        var method = _cloudType.GetMethod(methodName);
        Assert.NotNull(method);
    }
}
