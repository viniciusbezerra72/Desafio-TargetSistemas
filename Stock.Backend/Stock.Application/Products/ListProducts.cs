using Stock.Domain.Abstractions;
using Stock.Domain.Entities;

namespace Stock.Application.Products;

public record ListProductsQuery();

public class ListProductsHandler
{
    private readonly IProductRepository _products;
    public ListProductsHandler(IProductRepository products) => _products = products;

    public Task<List<Product>> Handle(ListProductsQuery _, CancellationToken ct)
        => _products.ListAsync(ct);
}
