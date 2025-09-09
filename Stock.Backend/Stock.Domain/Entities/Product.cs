namespace Stock.Domain.Entities;

public class Product
{
    public int ProductCode { get; private set; }
    public string ProductDescription { get; private set; } = "";
    public int CurrentStock { get; private set; }

   
    private readonly List<Unit> _units = new();
    public IReadOnlyCollection<Unit> Units => _units;

    private Product() { } 
    public Product(int code, string description, int currentStock = 0)
    {
        ProductCode = code;
        ProductDescription = description;
        CurrentStock = currentStock;
    }

    
    public void Apply(Movement movement)
    {
        CurrentStock += movement.Quantity;
    }

    public void Remove(Movement movement)
    {
        CurrentStock -= movement.Quantity;
    }

    public void AddUnit(string code, int factor)
    {
        _units.Add(new Unit(code, factor));
    }

}
