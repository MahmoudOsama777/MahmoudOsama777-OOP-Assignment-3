namespace RefactoringLab;

public class Carrier
{

    public string Name { get; set; }
    public decimal WeightKg { get; set; }

    public Carrier(string name, decimal weightKg)
    {
        Name = name;
        WeightKg = weightKg;
    }

}

public interface IShippingCostStrategy
{
    decimal Calculate(Carrier carrier);
}

public class AramexShippingCostStrategy : IShippingCostStrategy
{
    public decimal Calculate(Carrier carrier) => carrier.WeightKg * 12m;
}

public class FedExShippingCostStrategy : IShippingCostStrategy
{
    public decimal Calculate(Carrier carrier) => carrier.WeightKg * 15m;
}

public class DHLShippingCostStrategy : IShippingCostStrategy
{
    public decimal Calculate(Carrier carrier) => carrier.WeightKg * 18m;
}

public class DSVShippingCostStrategy : IShippingCostStrategy
{
    public decimal Calculate(Carrier carrier) => carrier.WeightKg * 22m;
}

public class ShippingCostCalculator
{
    private readonly IShippingCostStrategy shippingCostStrategy;

    public ShippingCostCalculator(IShippingCostStrategy shippingCostStrategy)
    {
        this.shippingCostStrategy = shippingCostStrategy;
    }

    public decimal Calculate(Carrier carrier)
    {
        decimal cost = shippingCostStrategy.Calculate(carrier);
        return cost;
    }
}
