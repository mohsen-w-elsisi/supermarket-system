using Microsoft.AspNetCore.Identity;
using SupermarketSystem.Data;

namespace SupermarketSystem.Auth;

public class UserStore(IDataGateway dataGateway) : IUserPasswordStore<User>
{
    private readonly IDataGateway dataGateway = dataGateway;

    public async Task<IdentityResult> CreateAsync(User user, CancellationToken cancellationToken)
    {
        var passwordSetStatus = user.Type switch
        {
            UserType.Employee => await dataGateway.SetEmployeePassword(user.Id.Id, user.PassowrdHash),
            UserType.Customer => await dataGateway.SetCustomerPassword(user.Id.Id, user.PassowrdHash),
            _ => throw new ArgumentOutOfRangeException("Invalid UserType")
        };
        return passwordSetStatus ? IdentityResult.Success : IdentityResult.Failed();
    }

    public async Task<IdentityResult> DeleteAsync(User user, CancellationToken cancellationToken)
    {
        var deletionStatus = user.Type switch
        {
            UserType.Employee => await dataGateway.DeleteEmployee(user.Id.Id),
            UserType.Customer => await dataGateway.DeleteCustomer(user.Id.Id),
            _ => throw new ArgumentOutOfRangeException("Invalid UserType")
        };
        return deletionStatus ? IdentityResult.Success : IdentityResult.Failed();
    }

    public void Dispose() { }

    public async Task<User?> FindByIdAsync(string userId, CancellationToken cancellationToken)
    {
        var pareserdId = UserId.FromString(userId);
        switch (pareserdId.Type)
        {
            case UserType.Employee:
                var employee = await dataGateway.GetEmployee(pareserdId.Id);
                if (employee is null) return null;
                var employeePassword = await dataGateway.GetEmployeePasswordHash(pareserdId.Id);
                return User.FromEmployee(employee, employeePassword);

            case UserType.Customer:
                var customer = await dataGateway.GetCustomer(pareserdId.Id);
                if (customer is null) return null;
                var CustomerPassword = await dataGateway.GetCustomerPasswordHash(pareserdId.Id);
                return User.FromCustomer(customer, CustomerPassword);

            default:
                throw new ArgumentOutOfRangeException("Invalid UserType");
        }
    }

    public async Task<User?> FindByNameAsync(string normalizedUserName, CancellationToken cancellationToken)
    {
        var user = await dataGateway.GetUserByName(normalizedUserName);
        return user;
    }

    public Task<string?> GetNormalizedUserNameAsync(User user, CancellationToken cancellationToken)
    {
        return Task.FromResult<string?>(user.Name);
    }

    public Task<string?> GetPasswordHashAsync(User user, CancellationToken cancellationToken)
    {
        var passwordHash = user.Type switch
        {
            UserType.Employee => dataGateway.GetEmployeePasswordHash(user.Id.Id),
            UserType.Customer => dataGateway.GetCustomerPasswordHash(user.Id.Id),
            _ => throw new ArgumentOutOfRangeException(nameof(user), "Invalid UserType")
        };
        return passwordHash;
    }

    public Task<string> GetUserIdAsync(User user, CancellationToken cancellationToken)
    {
        return Task.FromResult(user.Id.ToString());
    }

    public Task<string?> GetUserNameAsync(User user, CancellationToken cancellationToken)
    {
        return Task.FromResult<string?>(user.Name);
    }

    public async Task<bool> HasPasswordAsync(User user, CancellationToken cancellationToken)
    {
        var passwordHash = user.Type switch
        {
            UserType.Employee => await dataGateway.GetEmployeePasswordHash(user.Id.Id),
            UserType.Customer => await dataGateway.GetCustomerPasswordHash(user.Id.Id),
            _ => throw new ArgumentOutOfRangeException(nameof(user), "Invalid UserType")
        };

        return !string.IsNullOrEmpty(passwordHash);
    }

    public Task SetNormalizedUserNameAsync(User user, string? normalizedName, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task SetPasswordHashAsync(User user, string? passwordHash, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task SetUserNameAsync(User user, string? userName, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IdentityResult> UpdateAsync(User user, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}