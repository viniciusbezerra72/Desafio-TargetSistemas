using Stock.Domain.Entities;

namespace Stock.Domain.Abstractions
{
    public interface IProductRepository
    {
        Task<Product?> GetAsync(int code, CancellationToken ct);
        Task<List<Product>> ListAsync(CancellationToken ct);
    }

    public interface IMovementRepository
    {
        Task<Movement?> GetAsync(Guid id, CancellationToken ct);
        Task AddAsync(Movement movement, CancellationToken ct);
        Task<bool> AnyReversalAsync(Guid originalId, CancellationToken ct);

        // listagem para filtros
        Task<List<Movement>> ListAsync(
            int? productCode, string? text, DateTime? from, DateTime? to,
            CancellationToken ct);
    }

    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken ct);
    }
}
