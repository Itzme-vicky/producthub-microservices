namespace ProductHub.Orders.Api.Clients;

public interface ICatalogClient
{
    Task<CatalogProduct?> GetProductAsync(int productId, CancellationToken cancellationToken);
}