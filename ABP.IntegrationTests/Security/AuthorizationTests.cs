using System.Net;
using Xunit;

namespace ABP.IntegrationTests.Security;

public class AuthorizationTests : ApiTestBase
{
    [Theory]
    [InlineData("/api/users")]
    [InlineData("/api/users/commerce")]
    [InlineData("/api/security-test/admin")]
    [InlineData("/api/security-test/commerce")]
    public async Task ProtectedEndpointWithoutToken_ShouldReturn401(
        string endpoint)
    {
        var response = await Client.GetAsync(endpoint);

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task PublicEndpoint_ShouldReturn200()
    {
        var response = await Client.GetAsync(
            "/api/security-test/public");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    [Fact]
    public async Task AdminPermissions_ShouldBeCorrect()
    {
        await AuthenticateAsync();

        var adminResponse = await Client.GetAsync(
            "/api/security-test/admin");

        var commerceResponse = await Client.GetAsync(
            "/api/security-test/commerce");

        Assert.Equal(
            HttpStatusCode.OK,
            adminResponse.StatusCode);

        Assert.Equal(
            HttpStatusCode.Forbidden,
            commerceResponse.StatusCode);
    }

    [Fact]
    public async Task CommercePermissions_ShouldBeCorrect()
    {
        await AuthenticateAsync("comercio");

        var commerceResponse = await Client.GetAsync(
            "/api/security-test/commerce");

        var adminResponse = await Client.GetAsync(
            "/api/users");

        Assert.Equal(
            HttpStatusCode.OK,
            commerceResponse.StatusCode);

        Assert.Equal(
            HttpStatusCode.Forbidden,
            adminResponse.StatusCode);
    }
}
