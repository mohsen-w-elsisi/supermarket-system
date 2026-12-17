using SupermarketSystem.Entities;

namespace SupermarketSystem.Auth;

public class User(UserId id, string name, string passwordHash)
{
    public UserId Id { get; set; } = id;
    public string Name { get; set; } = name;
    public string PassowrdHash { get; set; } = passwordHash;

    public UserType Type => Id.Type;

    public static User FromEmployee(Employee employee, string passwordHash) => new(
        new UserId(UserType.Employee, employee.Id),
        employee.Name,
        passwordHash
    );

    public static User FromCustomer(Customer customer, string passwordHash) => new(
        new UserId(UserType.Customer, customer.Id),
        customer.Name,
        passwordHash
    );
}


public record struct UserId(UserType Type, int Id)
{
    public override readonly string ToString()
    {
        var typeString = Type switch
        {
            UserType.Employee => "EMP",
            UserType.Customer => "CUS",
            _ => throw new ArgumentOutOfRangeException("Invalid UserType")
        };

        return $"{typeString}-{Id}";
    }

    public static UserId FromString(string userId)
    {
        var parts = userId.Split('-');
        if (parts.Length != 2)
            throw new ArgumentException("Invalid UserId format");

        var type = parts[0] switch
        {
            "EMP" => UserType.Employee,
            "CUS" => UserType.Customer,
            _ => throw new ArgumentOutOfRangeException("Invalid UserType")
        };

        if (!int.TryParse(parts[1], out var id))
            throw new ArgumentException("Invalid UserId format");

        return new UserId(type, id);
    }
}

public enum UserType
{
    Employee,
    Customer
}