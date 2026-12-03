using Microsoft.Extensions.Diagnostics.Latency;
using Polly;
using ProductHub.Orders.Api.Exceptions;
using System.Net;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace ProductHub.Orders.Api.Clients;

public class CatalogClient(HttpClient http, ILogger<CatalogClient> logger) : ICatalogClient
{
    private const string Unavailable = "The catalog service is not available right now. Please try again later.";

    public async Task<CatalogProduct?> GetProductAsync(int productId, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await http.GetAsync($"api/products/{productId}", cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Catalog returned {StatusCode} for product {ProductId}",
                    (int)response.StatusCode, productId);
                throw new ServiceUnavailableException(Unavailable);
            }

            return await response.Content.ReadFromJsonAsync<CatalogProduct>(cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Could not reach the catalog service");
            throw new ServiceUnavailableException(Unavailable);
        }
        catch (ExecutionRejectedException ex)
        {
            // A timeout, an open circuit, or a rejected call
            logger.LogWarning("Catalog call rejected: {Reason}", ex.GetType().Name);
            throw new ServiceUnavailableException(Unavailable);
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogError("The catalog service did not answer in time");
            throw new ServiceUnavailableException(Unavailable);
        }
    }
}


