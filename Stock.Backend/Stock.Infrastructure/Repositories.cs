using Microsoft.EntityFrameworkCore;
using Stock.Domain.Abstractions;
using Stock.Domain.Entities;

namespace Stock.Infrastructure;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _db;
    public ProductRepository(AppDbContext db) => _db = db;

    public Task<Product?> GetAsync(int code, CancellationToken ct)
        => _db.Products.Include(p => p.Units)
                       .FirstOrDefaultAsync(p => p.ProductCode == code, ct);

    public Task<List<Product>> ListAsync(CancellationToken ct)
        => _db.Products.Include(p => p.Units)
                       .OrderBy(p => p.ProductCode)
                       .ToListAsync(ct);
}

public class MovementRepository : IMovementRepository
{
    private readonly AppDbContext _db;
    public MovementRepository(AppDbContext db) => _db = db;

    public Task<Movement?> GetAsync(Guid id, CancellationToken ct)
        => _db.Movements.FirstOrDefaultAsync(m => m.Id == id, ct);

    public Task AddAsync(Movement movement, CancellationToken ct)
    {
        _db.Movements.Add(movement);
        return Task.CompletedTask;
    }

    public Task<bool> AnyReversalAsync(Guid originalId, CancellationToken ct)
        => _db.Movements.AnyAsync(m => m.ReversedFrom == originalId, ct);

    public async Task<List<Movement>> ListAsync(int? productCode, string? text, DateTime? from, DateTime? to, CancellationToken ct)
    {
        var q = _db.Movements.AsQueryable();

        if (productCode is int c) q = q.Where(x => x.ProductCode == c);
        if (!string.IsNullOrWhiteSpace(text)) q = q.Where(x => x.Description.Contains(text));
        if (from is DateTime df) q = q.Where(x => x.Date >= df);
        if (to is DateTime dt) q = q.Where(x => x.Date <= dt);

        return await q.OrderByDescending(x => x.Date).ToListAsync(ct);
    }
}
