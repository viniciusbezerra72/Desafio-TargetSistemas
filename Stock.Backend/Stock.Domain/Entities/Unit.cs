namespace Stock.Domain.Entities;

public class Unit
{
    public string Code { get; private set; } = "";
    public int Factor { get; private set; }

    private Unit() { }
    public Unit(string code, int factor)
    {
        Code = code;
        Factor = factor;
    }
}
