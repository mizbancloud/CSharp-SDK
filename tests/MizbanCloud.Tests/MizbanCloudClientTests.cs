using Xunit;

namespace MizbanCloud.Tests;

public class MizbanCloudClientTests
{
    [Fact]
    public void Client_Initializes_WithDefaultConfig()
    {
        using var client = new MizbanCloudClient();

        Assert.NotNull(client);
        Assert.NotNull(client.Auth);
        Assert.NotNull(client.Cdn);
        Assert.NotNull(client.Cloud);
        Assert.NotNull(client.Statics);
    }

    [Fact]
    public void Client_Initializes_WithCustomConfig()
    {
        var config = new MizbanCloudConfig
        {
            BaseUrl = "https://custom.example.com",
            Timeout = 60,
            Language = "fa"
        };

        using var client = new MizbanCloudClient(config);

        Assert.NotNull(client);
        Assert.Equal("fa", client.GetLanguage());
    }

    [Fact]
    public void SetToken_SetsToken()
    {
        using var client = new MizbanCloudClient();

        Assert.Null(client.GetToken());
        Assert.False(client.IsAuthenticated());

        client.SetToken("test-token");

        Assert.Equal("test-token", client.GetToken());
        Assert.True(client.IsAuthenticated());
    }

    [Fact]
    public void SetLanguage_SetsLanguage()
    {
        using var client = new MizbanCloudClient();

        Assert.Equal("en", client.GetLanguage());

        client.SetLanguage("fa");

        Assert.Equal("fa", client.GetLanguage());
    }

    [Fact]
    public void IsAuthenticated_ReturnsFalse_WhenNoToken()
    {
        using var client = new MizbanCloudClient();

        Assert.False(client.IsAuthenticated());
    }

    [Fact]
    public void IsAuthenticated_ReturnsTrue_WhenTokenSet()
    {
        using var client = new MizbanCloudClient();

        client.SetToken("my-token");

        Assert.True(client.IsAuthenticated());
    }
}
