using System.Net;
using System.Net.Http.Json;
using Entities.Concrete;

namespace WebAPI.Tests;

public class ProductTests : IDisposable
{
    private readonly ApiFactory _api = new();

    public ProductTests() => _api.Products.Add(new Product { ProductName = "Chai", CategoryId = 1, UnitPrice = 18 });

    public void Dispose() => _api.Dispose();

    [Theory]
    [InlineData("add")]
    [InlineData("update")]
    [InlineData("delete")]
    public async Task Writing_requires_a_token(string action)
    {
        var response = await _api.CreateHttpsClient().PostAsJsonAsync($"/api/products/{action}", Chai(1));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("add", "Product.Update")]
    [InlineData("update", "Product.Delete")]
    [InlineData("delete", "Product.Add")]
    public async Task Writing_requires_the_matching_role(string action, string otherRole)
    {
        var client = await _api.SignInAsync(otherRole);

        var response = await client.PostAsJsonAsync($"/api/products/{action}", Chai(1));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Single(_api.Products.GetList());
    }

    [Fact]
    public async Task A_changed_token_is_rejected()
    {
        var client = await _api.SignInAsync("Product.List");
        var parts = client.DefaultRequestHeaders.Authorization!.Parameter!.Split('.');
        parts[2] = new string(parts[2].Reverse().ToArray());
        client.DefaultRequestHeaders.Authorization = new("Bearer", string.Join('.', parts));

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/products/getall")).StatusCode);
    }

    [Fact]
    public async Task Products_can_be_added_updated_and_deleted()
    {
        var client = await _api.SignInAsync("Product.Add", "Product.Update", "Product.Delete");

        await client.PostAsJsonAsync("/api/products/add", new { ProductName = "Tofu", CategoryId = 7, UnitPrice = 23.25 });
        Assert.Equal("Tofu", _api.Products.Get(p => p.ProductID == 2).ProductName);

        await client.PostAsJsonAsync("/api/products/update", new { ProductID = 2, ProductName = "Smoked tofu" });
        Assert.Equal("Smoked tofu", _api.Products.Get(p => p.ProductID == 2).ProductName);

        await client.PostAsJsonAsync("/api/products/delete", new { ProductID = 2, ProductName = "Smoked tofu" });
        Assert.Single(_api.Products.GetList());
    }

    [Theory]
    [InlineData("", 1)]
    [InlineData("This product name is longer than the forty characters allowed", 1)]
    [InlineData("Tofu", -1)]
    public async Task Invalid_products_are_rejected(string name, double price)
    {
        var client = await _api.SignInAsync("Product.Add");

        var response = await client.PostAsJsonAsync("/api/products/add", new { ProductName = name, UnitPrice = price });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Single(_api.Products.GetList());
    }

    [Fact]
    public async Task Unknown_products_return_not_found()
    {
        var client = _api.CreateHttpsClient();

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/products/getById?productId=1")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/api/products/getById?productId=99")).StatusCode);
    }

    [Fact]
    public async Task Products_can_be_filtered_by_category()
    {
        _api.Products.Add(new Product { ProductName = "Tofu", CategoryId = 7 });

        var products = await _api.CreateHttpsClient()
            .GetFromJsonAsync<List<Product>>("/api/products/getlistbycategory?categoryId=7");

        Assert.Equal("Tofu", Assert.Single(products!).ProductName);
    }

    private static object Chai(int id) => new { ProductID = id, ProductName = "Chai" };
}
