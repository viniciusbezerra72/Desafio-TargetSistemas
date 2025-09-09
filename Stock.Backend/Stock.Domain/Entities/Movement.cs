using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Stock.Domain.Entities;

public class Movement
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public int ProductCode { get; private set; }
    public string Description { get; private set; } = "";
    public DateTime Date { get; private set; } = DateTime.UtcNow;
    public int Quantity { get; private set; }
    public Guid? ReversedFrom { get; private set; }
    public Movement() { } 
    public Movement(int productCode, string description, DateTime date, int quantity)
    {
        if (quantity == 0)
            throw new DomainException("Quantity cannot be zero.");


        ProductCode = productCode;
        Description = description;
        Date = date;
        Quantity = quantity;

    }    

    public Movement Reverse() =>
        new Movement
        {
            ProductCode = ProductCode,
            Description = $"Reversal of {Id}",
            Date = DateTime.UtcNow,
            Quantity = -Quantity,
            ReversedFrom = Id
        };
}
