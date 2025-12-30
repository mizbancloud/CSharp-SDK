using Xunit;

namespace MizbanCloud.Tests;

public class AuthTests
{
    [Fact]
    public void Auth_Module_Exists()
    {
        using var client = new MizbanCloudClient();
        Assert.NotNull(client.Auth);
    }

    [Fact]
    public void SetApiToken_SetsToken()
    {
        using var client = new MizbanCloudClient();

        Assert.Null(client.Auth.GetApiToken());

        client.Auth.SetApiToken("my-api-token");

        Assert.Equal("my-api-token", client.Auth.GetApiToken());
    }

    [Fact]
    public void ClearApiToken_ClearsToken()
    {
        using var client = new MizbanCloudClient();

        client.Auth.SetApiToken("token-to-clear");
        Assert.Equal("token-to-clear", client.Auth.GetApiToken());

        client.Auth.ClearApiToken();

        Assert.Null(client.Auth.GetApiToken());
    }

    [Fact]
    public void Token_Syncs_WithMainClient()
    {
        using var client = new MizbanCloudClient();

        // Set via auth module
        client.Auth.SetApiToken("auth-token");
        Assert.Equal("auth-token", client.GetToken());

        // Set via main client
        client.SetToken("main-token");
        Assert.Equal("main-token", client.Auth.GetApiToken());
    }

    [Fact]
    public void GetWalletAsync_MethodExists()
    {
        using var client = new MizbanCloudClient();

        var method = typeof(MizbanCloud.Modules.Auth).GetMethod("GetWalletAsync");
        Assert.NotNull(method);
    }
}
