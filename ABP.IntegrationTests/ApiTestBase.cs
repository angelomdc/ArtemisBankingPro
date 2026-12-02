using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace ABP.IntegrationTests;

public abstract class ApiTestBase : IDisposable
{
    protected readonly HttpClient Client;

    protected ApiTestBase()
    {
        Client = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5177"),
            Timeout = TimeSpan.FromSeconds(30)
        };
    }

    protected async Task AuthenticateAsync(
        string username = "admin",
        string password = "Artemis@2026!")
    {
        var response = await Client.PostAsJsonAsync(
            "/account/login",
            new
            {
                userName = username,
                password
            });

        response.EnsureSuccessStatusCode();

        var content =
            await response.Content.ReadAsStringAsync();

        using var document = JsonDocument.Parse(content);

        var token = document.RootElement
            .GetProperty("jwt").GetString();

        Assert.False(string.IsNullOrWhiteSpace(token));

        Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    public void Dispose()
    {
        Client.Dispose();
    }
}
