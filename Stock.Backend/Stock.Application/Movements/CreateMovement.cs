using Stock.Domain.Abstractions;
using Stock.Domain.Entities;

namespace Stock.Application.Movements;

public record CreateMovementCommand(int ProductCode, string Description, DateTime Date, int Quantity);

public class CreateMovementHandler
{
    private readonly IProductRepository _products;
    private readonly IMovementRepository _movements;
    private readonly IUnitOfWork _uow;

    public CreateMovementHandler(IProductRepository products, IMovementRepository movements, IUnitOfWork uow)
        => (_products, _movements, _uow) = (products, movements, uow);

    public async Task<Guid> Handle(CreateMovementCommand cmd, CancellationToken ct)
    {
        var product = await _products.GetAsync(cmd.ProductCode, ct)
                      ?? throw new ApplicationException("Product not found.");

        var movement = new Movement(cmd.ProductCode, cmd.Description, cmd.Date, cmd.Quantity);
        product.Apply(movement);

        await _movements.AddAsync(movement, ct);
        await _uow.SaveChangesAsync(ct);
        return movement.Id;
    }
}
