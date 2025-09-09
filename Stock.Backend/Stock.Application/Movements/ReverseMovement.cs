using Stock.Domain.Abstractions;

namespace Stock.Application.Movements;

public record ReverseMovementCommand(Guid Id);

public class ReverseMovementHandler
{
    private readonly IMovementRepository _movements;
    private readonly IProductRepository _products;
    private readonly IUnitOfWork _uow;

    public ReverseMovementHandler(IMovementRepository movements, IProductRepository products, IUnitOfWork uow)
        => (_movements, _products, _uow) = (movements, products, uow);

    public async Task Handle(ReverseMovementCommand cmd, CancellationToken ct)
    {
        var movement = await _movements.GetAsync(cmd.Id, ct)
                       ?? throw new ApplicationException("Movement not found.");

        if (await _movements.AnyReversalAsync(cmd.Id, ct))
            throw new 
                ApplicationException("Movement already reversed.");

        var product = await _products.GetAsync(movement.ProductCode, ct)
                      ?? throw new ApplicationException("Product not found.");

        product.Remove(movement);

        await _movements.AddAsync(movement.Reverse(), ct);
        await _uow.SaveChangesAsync(ct);
    }
}
