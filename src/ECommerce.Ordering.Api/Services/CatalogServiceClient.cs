using System.Net.Http.Json;

namespace ECommerce.Ordering.Api.Services;

public sealed class CatalogServiceClient(HttpClient http)
{
    public async Task<ProductDto?> GetProductAsync(int productId, CancellationToken ct = default)
        => await http.GetFromJsonAsync<ProductDto>($"/api/products/{productId}", ct);
}

public record ProductDto(int Id, string Name, decimal Price);
