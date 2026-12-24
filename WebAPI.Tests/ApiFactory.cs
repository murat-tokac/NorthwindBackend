using System.Net.Http.Headers;
using System.Net.Http.Json;
using Autofac;
using Core.Utilities.Security.Jwt;
using DataAccess.Abstract;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Hosting;

namespace WebAPI.Tests;

/// <summary>Runs the real API, including routing, validation and JWT checks, on in-memory data.</summary>
public class ApiFactory : WebApplicationFactory<Program>
{
    public const string Password = "correct-horse-1";

    public InMemoryUsers Users { get; } = new();
    public InMemoryProducts Products { get; } = new();

    protected override IHost CreateHost(IHostBuilder builder)
    {
        builder.ConfigureContainer<ContainerBuilder>(container =>
        {
            container.RegisterInstance(Users).As<IUserDal>();
            container.RegisterInstance(Products).As<IProductDal>();
        });
        return base.CreateHost(builder);
    }

    public HttpClient CreateHttpsClient() =>
        CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });

    public static object NewUser(string email, string password = Password) =>
        new { Email = email, Password = password, FirstName = "Test", LastName = "User" };

    /// <summary>Registers a user with the given roles and returns a client that sends their token.</summary>
    public async Task<HttpClient> SignInAsync(params string[] roles)
    {
        var email = $"{Guid.NewGuid():N}@example.com";
        Users.RolesByEmail[email] = roles;

        var client = CreateHttpsClient();
        var response = await client.PostAsJsonAsync("/api/auth/register", NewUser(email));
        response.EnsureSuccessStatusCode();
        var token = await response.Content.ReadFromJsonAsync<AccessToken>();

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token!.Token);
        return client;
    }
}
