namespace KvalitetStroy.Core;

public class EstimateCalculator
{
    public decimal CalculateItemCost(decimal volume, decimal basePrice, decimal regionalCoeff, decimal winterCoeff = 1.0m)
    {
        if (volume < 0)
            throw new ArgumentOutOfRangeException(nameof(volume), "Объем работ не может быть отрицательным.");
        if (basePrice < 0)
            throw new ArgumentOutOfRangeException(nameof(basePrice), "Базовая расценка не может быть отрицательной.");
        if (regionalCoeff <= 0 || winterCoeff <= 0)
            throw new ArgumentException("Поправочные коэффициенты должны быть больше нуля.");

        decimal rawTotal = volume * basePrice * regionalCoeff * winterCoeff;
        return Math.Round(rawTotal, 2, MidpointRounding.AwayFromZero);
    }

    public bool ValidateConstructionObject(ConstructionObject obj, out List<string> errors)
    {
        errors = new List<string>();
        if (string.IsNullOrWhiteSpace(obj.Cipher))
            errors.Add("Не указан шифр строительного объекта.");
        if (string.IsNullOrWhiteSpace(obj.Name))
            errors.Add("Не указано наименование строительного объекта.");
        if (string.IsNullOrWhiteSpace(obj.Address))
            errors.Add("Не указан адрес строительства.");
        if (string.IsNullOrWhiteSpace(obj.Stage))
            errors.Add("Не указан этап выполнения работ.");

        return errors.Count == 0;
    }
}
