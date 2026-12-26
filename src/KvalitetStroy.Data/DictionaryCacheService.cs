using System.Collections.Concurrent;

namespace KvalitetStroy.Data;

public class DictionaryCacheService
{
    private readonly ConcurrentDictionary<string, decimal> _coefficientsCache = new();

    public DictionaryCacheService()
    {
        _coefficientsCache["REG_UDM"] = 1.15m;
        _coefficientsCache["WINTER_STD"] = 1.08m;
        _coefficientsCache["OVERHEAD_BASE"] = 1.12m;
    }

    public decimal GetCoefficient(string code, decimal defaultValue = 1.0m)
    {
        return _coefficientsCache.TryGetValue(code, out var value) ? value : defaultValue;
    }

    public IReadOnlyDictionary<string, decimal> GetAll() => _coefficientsCache;
}
