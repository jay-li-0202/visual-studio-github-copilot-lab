using System.Net;
using System.Text.Json;
using DataEntities;

namespace Store.Services;

public class ProductService
{
    private readonly HttpClient httpClient;

    public ProductService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    public async Task<List<Product>> GetProducts()
    {
        var response = await httpClient.GetAsync("/api/Product");
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync(ProductSerializerContext.Default.ListProduct)
            ?? throw new JsonException("The product service returned an empty response.");
    }

    public async Task<Product?> GetProduct(int id)
    {
        using var response = await httpClient.GetAsync($"/api/Product/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync(ProductSerializerContext.Default.Product)
            ?? throw new JsonException("The product service returned an empty response.");
    }

    public async Task<Product?> AddProduct(Product product)
    {
        var response = await httpClient.PostAsJsonAsync("/api/Product", product);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync(ProductSerializerContext.Default.Product);
    }

    public Task<Product?> CreateProduct(Product product) => AddProduct(product);

    public async Task<Product?> UpdateProduct(int id, Product product)
    {
        var response = await httpClient.PutAsJsonAsync($"/api/Product/{id}", product);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync(ProductSerializerContext.Default.Product);
    }

    public async Task<bool> DeleteProduct(int id)
    {
        var response = await httpClient.DeleteAsync($"/api/Product/{id}");
        return response.IsSuccessStatusCode;
    }
}
