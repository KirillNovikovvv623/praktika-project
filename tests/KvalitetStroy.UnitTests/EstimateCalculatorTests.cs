using KvalitetStroy.Core;

namespace KvalitetStroy.UnitTests;

public class EstimateCalculatorTests
{
    public void CalculateItemCost_ValidInputs_ReturnsExpectedResult()
    {
        var calc = new EstimateCalculator();
        decimal total = calc.CalculateItemCost(10m, 1000m, 1.15m);
        if (total != 11500.00m)
            throw new Exception($"Ожидалось 11500.00, получено {total}");
    }
}
