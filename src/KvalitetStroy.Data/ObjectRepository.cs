using KvalitetStroy.Core;

namespace KvalitetStroy.Data;

public class ObjectRepository
{
    private readonly List<UserAccount> _users = new()
    {
        new UserAccount { Id = 1, Login = "admin", Password = "123", FullName = "Кулагин Владимир Сергеевич", Role = UserRole.ProjectManager },
        new UserAccount { Id = 2, Login = "pto", Password = "123", FullName = "Иванов Алексей Петрович", Role = UserRole.PtoEngineer },
        new UserAccount { Id = 3, Login = "smeta", Password = "123", FullName = "Петрова Елена Сергеевна", Role = UserRole.Estimator }
    };

    private readonly List<ConstructionObject> _objects = new()
    {
        new ConstructionObject { Id = 1, Cipher = "КС-2026-01", Name = "ЖК «Северный квартал», корпус 2", Address = "г. Ижевск, ул. Архитектурная, д. 14", Stage = "Монтаж каркаса", Status = "В работе" },
        new ConstructionObject { Id = 2, Cipher = "КС-2026-02", Name = "Административно-складской комплекс", Address = "г. Ижевск, Воткинское шоссе, д. 178", Stage = "Отделочные работы", Status = "В работе" },
        new ConstructionObject { Id = 3, Cipher = "КС-2026-03", Name = "Бизнес-центр «Гранит»", Address = "г. Ижевск, ул. Пушкинская, д. 268", Stage = "Устройство фундамента", Status = "На проверке" }
    };

    private readonly List<EstimateItem> _items = new()
    {
        new EstimateItem { Id = 1, ObjectId = 1, WorkCode = "ГЭСН-06-01", WorkName = "Устройство монолитных железобетонных колонн", Unit = "м3", Volume = 45.5m, BasePrice = 8400.00m, Coefficient = 1.15m, TotalCost = 439530.00m },
        new EstimateItem { Id = 2, ObjectId = 1, WorkCode = "ГЭСН-08-02", WorkName = "Кирпичная кладка наружных стен", Unit = "м3", Volume = 120.0m, BasePrice = 5200.00m, Coefficient = 1.08m, TotalCost = 673920.00m },
        new EstimateItem { Id = 3, ObjectId = 2, WorkCode = "ГЭСН-15-04", WorkName = "Штукатурка внутренних стен цементно-известковым раствором", Unit = "м2", Volume = 850.0m, BasePrice = 620.00m, Coefficient = 1.12m, TotalCost = 590240.00m }
    };

    public UserAccount? Authenticate(string login, string password) =>
        _users.FirstOrDefault(u => u.Login.Equals(login.Trim(), StringComparison.OrdinalIgnoreCase) && u.Password == password);

    public IReadOnlyList<ConstructionObject> GetAllObjects() => _objects.AsReadOnly();

    public int SaveObject(ConstructionObject obj)
    {
        if (obj.Id == 0)
        {
            if (_objects.Any(o => o.Cipher.Equals(obj.Cipher, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Объект с шифром «{obj.Cipher}» уже существует в реестре.");

            obj.Id = _objects.Count > 0 ? _objects.Max(o => o.Id) + 1 : 1;
            _objects.Add(obj);
        }
        return obj.Id;
    }

    public void AddEstimateItem(EstimateItem item)
    {
        item.Id = _items.Count > 0 ? _items.Max(i => i.Id) + 1 : 1;
        _items.Add(item);
    }

    public void SaveEstimateItems(int objectId, IEnumerable<EstimateItem> items)
    {
        foreach (var item in items)
        {
            item.ObjectId = objectId;
            AddEstimateItem(item);
        }
    }

    public List<EstimateItem> GetItemsByObject(int objectId) =>
        _items.Where(i => i.ObjectId == objectId).ToList();
}
