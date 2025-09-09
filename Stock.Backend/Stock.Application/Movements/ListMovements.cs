using Stock.Domain.Abstractions;
using Stock.Domain.Entities;

namespace Stock.Application.Movements;

public record ListMovementsQuery(int? ProductCode, string? Text, DateTime? DateFrom, DateTime? DateTo);

public class ListMovementsHandler
{
    private readonly IMovementRepository _movements;
    public ListMovementsHandler(IMovementRepository movements) => _movements = movements;

    public Task<List<Movement>> Handle(ListMovementsQuery q, CancellationToken ct)
        => _movements.ListAsync(q.ProductCode, q.Text, q.DateFrom, q.DateTo, ct);
}
