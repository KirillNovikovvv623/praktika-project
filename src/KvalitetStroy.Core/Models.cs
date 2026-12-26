namespace KvalitetStroy.Core;

public enum UserRole
{
    PtoEngineer,
    Estimator,
    ProjectManager,
    Administrator
}

public class UserAccount
{
    public int Id { get; set; }
    public string Login { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public UserRole Role { get; set; }

    public string RoleDisplayName => Role switch
    {
        UserRole.PtoEngineer => "Инженер ПТО",
        UserRole.Estimator => "Специалист сметного отдела",
        UserRole.ProjectManager => "Руководитель проекта",
        UserRole.Administrator => "Администратор ИС",
        _ => "Сотрудник"
    };
}

public class ConstructionObject
{
    public int Id { get; set; }
    public string Cipher { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Stage { get; set; } = string.Empty;
    public string Status { get; set; } = "В работе";

    public override string ToString() => $"[{Cipher}] {Name}";
}

public class EstimateItem
{
    public int Id { get; set; }
    public int ObjectId { get; set; }
    public string WorkCode { get; set; } = string.Empty;
    public string WorkName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal Volume { get; set; }
    public decimal BasePrice { get; set; }
    public decimal Coefficient { get; set; } = 1.0m;
    public decimal TotalCost { get; set; }
}

public class ConstructionStatement
{
    public string ObjectCipher { get; set; } = string.Empty;
    public string ObjectName { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; } = DateTime.Now;
    public List<EstimateItem> Items { get; set; } = new();
    public decimal GrandTotal => Items.Sum(i => i.TotalCost);
}
