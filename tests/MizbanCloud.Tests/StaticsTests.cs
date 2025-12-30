using Xunit;

namespace MizbanCloud.Tests;

public class StaticsTests
{
    [Fact]
    public void Statics_Module_Exists()
    {
        using var client = new MizbanCloudClient();
        Assert.NotNull(client.Statics);
    }

    [Fact]
    public void ListDatacentersAsync_MethodExists()
    {
        var method = typeof(MizbanCloud.Modules.Statics).GetMethod("ListDatacentersAsync");
        Assert.NotNull(method);
    }

    [Fact]
    public void ListOperatingSystemsAsync_MethodExists()
    {
        var method = typeof(MizbanCloud.Modules.Statics).GetMethod("ListOperatingSystemsAsync");
        Assert.NotNull(method);
    }

    [Fact]
    public void GetCacheTimesAsync_MethodExists()
    {
        var method = typeof(MizbanCloud.Modules.Statics).GetMethod("GetCacheTimesAsync");
        Assert.NotNull(method);
    }

    [Fact]
    public void GetSlidersAsync_MethodExists()
    {
        var method = typeof(MizbanCloud.Modules.Statics).GetMethod("GetSlidersAsync");
        Assert.NotNull(method);
    }

    [Fact]
    public void Statics_Has_4_PublicMethods()
    {
        var methods = typeof(MizbanCloud.Modules.Statics)
            .GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.DeclaredOnly);

        Assert.Equal(4, methods.Length);
    }
}
