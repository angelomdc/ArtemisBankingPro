using System.Net;
using System.Text.Json;
using Xunit;

namespace ABP.IntegrationTests.Users;

public class UserIntegrationTests : ApiTestBase
{
    [Fact]
    public async Task AdminUserQueries_ShouldWork()
    {
        await AuthenticateAsync();

        var response = await Client.GetAsync("/api/users");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var data = json.RootElement
            .GetProperty("data");

        Assert.True(data.GetArrayLength() > 0);

        foreach (var user in data.EnumerateArray())
        {
            Assert.NotEqual(
                "Comercio",
                user.GetProperty("role").GetString());
        }

        var filteredResponse = await Client.GetAsync(
            "/api/users?role=cliente");

        filteredResponse.EnsureSuccessStatusCode();

        using var filtered = JsonDocument.Parse(
            await filteredResponse.Content.ReadAsStringAsync());

        foreach (var user in filtered.RootElement
            .GetProperty("data").EnumerateArray())
        {
            Assert.Equal(
                "Cliente",
                user.GetProperty("role").GetString());
        }

        var invalidPage = await Client.GetAsync(
            "/api/users?page=0");

        Assert.Equal(
            HttpStatusCode.BadRequest,
            invalidPage.StatusCode);

        var invalidPageSize = await Client.GetAsync(
            "/api/users?pageSize=21");

        Assert.Equal(
            HttpStatusCode.BadRequest,
            invalidPageSize.StatusCode);

        var invalidRole = await Client.GetAsync(
            "/api/users?role=invalido");

        Assert.Equal(
            HttpStatusCode.BadRequest,
            invalidRole.StatusCode);
    }

    [Fact]
    public async Task CommerceUsers_ShouldHaveMainAccount()
    {
        await AuthenticateAsync();

        var response = await Client.GetAsync(
            "/api/users/commerce");

        response.EnsureSuccessStatusCode();

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var users = json.RootElement.GetProperty("data");

        Assert.True(users.GetArrayLength() > 0);

        foreach (var user in users.EnumerateArray())
        {
            Assert.Equal(
                "Comercio",
                user.GetProperty("role").GetString());

            var id = user.GetProperty("id").GetString();

            var detail = await Client.GetAsync(
                $"/api/users/{id}");

            detail.EnsureSuccessStatusCode();

            using var detailJson = JsonDocument.Parse(
                await detail.Content.ReadAsStringAsync());

            var account = detailJson.RootElement
                .GetProperty("mainAccount");

            Assert.Equal(JsonValueKind.Object, account.ValueKind);

            Assert.True(
                account.GetProperty("isPrincipal").GetBoolean());

            Assert.Matches(
                @"^\d{9}$",
                account.GetProperty("accountNumber").GetString()!);
        }
    }

    [Fact]
    public async Task NonexistentUser_ShouldReturn404()
    {
        await AuthenticateAsync();

        var response = await Client.GetAsync(
            "/api/users/nonexistent-test-id");

        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);
    }
}
