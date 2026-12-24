using System.Net;
using System.Net.Http.Json;

namespace WebAPI.Tests;

public class AuthTests : IDisposable
{
    private readonly ApiFactory _api = new();
    private readonly HttpClient _client;

    public AuthTests() => _client = _api.CreateHttpsClient();

    public void Dispose() => _api.Dispose();

    [Fact]
    public async Task A_registered_user_can_log_in()
    {
        await _client.PostAsJsonAsync("/api/auth/register", ApiFactory.NewUser("a@example.com"));

        Assert.Equal(HttpStatusCode.OK, await LogIn("a@example.com", ApiFactory.Password));
    }

    [Fact]
    public async Task A_wrong_password_and_an_unknown_email_look_the_same()
    {
        await _client.PostAsJsonAsync("/api/auth/register", ApiFactory.NewUser("a@example.com"));

        var wrongPassword = await _client.PostAsJsonAsync("/api/auth/login", new { Email = "a@example.com", Password = "wrong-password" });
        var unknownEmail = await _client.PostAsJsonAsync("/api/auth/login", new { Email = "b@example.com", Password = "wrong-password" });

        Assert.Equal(HttpStatusCode.BadRequest, wrongPassword.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, unknownEmail.StatusCode);
        Assert.Equal(await wrongPassword.Content.ReadAsStringAsync(), await unknownEmail.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task A_disabled_user_cannot_log_in()
    {
        await _client.PostAsJsonAsync("/api/auth/register", ApiFactory.NewUser("a@example.com"));
        _api.Users.Get(u => u.Email == "a@example.com").Status = false;

        Assert.Equal(HttpStatusCode.BadRequest, await LogIn("a@example.com", ApiFactory.Password));
    }

    [Fact]
    public async Task An_email_can_be_registered_once()
    {
        await _client.PostAsJsonAsync("/api/auth/register", ApiFactory.NewUser("a@example.com"));
        var second = await _client.PostAsJsonAsync("/api/auth/register", ApiFactory.NewUser("a@example.com"));

        Assert.Equal(HttpStatusCode.BadRequest, second.StatusCode);
        Assert.Single(_api.Users.GetList());
    }

    [Theory]
    [InlineData("not-an-email", ApiFactory.Password)]
    [InlineData("a@example.com", "short")]
    public async Task Invalid_registrations_are_rejected(string email, string password)
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register", ApiFactory.NewUser(email, password));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(_api.Users.GetList());
    }

    [Fact]
    public async Task Passwords_are_stored_hashed_with_a_salt_per_user()
    {
        await _client.PostAsJsonAsync("/api/auth/register", ApiFactory.NewUser("a@example.com"));
        await _client.PostAsJsonAsync("/api/auth/register", ApiFactory.NewUser("b@example.com"));

        var users = _api.Users.GetList();
        Assert.NotEqual(users[0].PasswordSalt, users[1].PasswordSalt);
        Assert.NotEqual(users[0].PasswordHash, users[1].PasswordHash);
    }

    private async Task<HttpStatusCode> LogIn(string email, string password) =>
        (await _client.PostAsJsonAsync("/api/auth/login", new { Email = email, Password = password })).StatusCode;
}
