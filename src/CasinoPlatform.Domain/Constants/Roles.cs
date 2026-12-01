namespace CasinoPlatform.Domain.Constants;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Manager = "Manager";
    public const string Customer = "Customer";

    public const string AdminOrManager = Admin + "," + Manager;

    public static readonly IReadOnlyList<string> All = new[] { Admin, Manager, Customer };
}
