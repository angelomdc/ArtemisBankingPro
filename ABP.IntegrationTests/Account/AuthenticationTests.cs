using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace ABP.IntegrationTests.Account;

public class AuthenticationTests : ApiTestBase
{
    [Fact]
    public async Task AdminLogin_ShouldReturnJwt()
    {
        var response = await Client.PostAsJsonAsync(
            "/account/login",
            new
            {
                userName = "admin",
                password = "Artemis@2026!"
            });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        Assert.False(string.IsNullOrWhiteSpace(
            json.RootElement.GetProperty("jwt").GetString()));
    }

    [Fact]
    public async Task CommerceLogin_ShouldReturnJwt()
    {
        await AuthenticateAsync("comercio");
    }

    [Fact]
    public async Task InvalidCredentials_ShouldReturn401()
    {
        var response = await Client.PostAsJsonAsync(
            "/account/login",
            new
            {
                userName = "nonexistent-test-user",
                password = "InvalidPassword!"
            });

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task EmptyCredentials_ShouldReturn400()
    {
        var response = await Client.PostAsJsonAsync(
            "/account/login",
            new
            {
                userName = "",
                password = ""
            });

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    [Fact]
    public async Task InvalidActivationToken_ShouldReturn400()
    {
        var response = await Client.PostAsJsonAsync(
            "/account/confirm",
            new
            {
                token = "invalid-token"
            });

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }
}
