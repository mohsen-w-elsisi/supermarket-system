namespace SupermarketSystem.Data;

using SupermarketSystem.Entities;
using SupermarketSystem.DTOs;
using SupermarketSystem.Auth;
using SupermarketSystem.Repositories;

// All DB operations are done through here
public class DataGateway : IDataGateway
{
    private readonly BackendRepository _repo;

    public DataGateway(BackendRepository repo)
    {
        _repo = repo;
    }

    public async Task<bool> ApplyDiscountInBranch(int branchId, int discountId)
    {
        return await _repo.ApplyDiscountInBranchAsync(branchId, discountId) > 0;
    }

    public Task<bool> AssignBonus(Bonus bonus)
    {
        throw new NotImplementedException();
    }

    public Task<bool> CreateDiscount(DiscountCreationRequest request, out int discountId)
    {
       
        discountId = 0;
        int rows = _repo.CreateDiscountForBranchAsync(request.BranchId, (double)request.Amount, discountId)
                        .GetAwaiter().GetResult();
        return Task.FromResult(rows > 0);
    }

    public Task<bool> CreateEmployee(AssignedEmployeeCreationRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<bool> CreateExternalStockRequest(StockRequestCreationRequest request)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> CreateInternalStockRequest(StockRequestCreationRequest request)
    {
        return await _repo.CreateInternalStockRequestAsync(request.Destination, request.Id) > 0;
    }

    public async Task<bool> DeleteCustomer(int customerId)
    {
        return await _repo.DeleteCustomerAsync(customerId) > 0;
    }

    public async Task<bool> DeleteEmployee(int employeeId)
    {
        return await _repo.DeleteEmployeeAsync(employeeId) > 0;
    }

    public Task<IReadOnlyList<DiscountSummary>> DiscountSummariesForBranch(int branchId)
    {
        throw new NotImplementedException();
    }

    public async Task<Branch?> GetBranch(int branchId)
    {
        return await _repo.GetBranchAsync(branchId);
    }

    public async Task<BranchOverview> GetBranchOverview(int branchId)
    {
        return await _repo.GetBranchOverviewAsync(branchId)
            ?? throw new KeyNotFoundException($"Branch {branchId} overview not found.");
    }

    public async Task<Customer> GetCustomer(int customerId)
    {
        return await _repo.GetCustomerAsync(customerId)
            ?? throw new KeyNotFoundException($"Customer {customerId} not found.");
    }

    public Task<string> GetCustomerPasswordHash(int customerId)
    {
        throw new NotImplementedException();
    }

    public Task<Employee?> GetEmployee(int employeeId)
    {
        throw new NotImplementedException();
    }

    public Task<string> GetEmployeePasswordHash(int employeeId)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Employee>> GetEmployees()
    {
        throw new NotImplementedException();
    }

    public async Task<IReadOnlyList<EmployeeAndBonus>> GetEmployeesAndBonuses(EmploymentLocationId locationId)
    {
        int? branchId = locationId.Type == EmploymentLocationType.Branch ? locationId.Id : null;
        int? warehouseId = locationId.Type == EmploymentLocationType.Warehouse ? locationId.Id : null;
        return await _repo.GetEmployeesAndBonusesAsync(branchId, warehouseId);
    }

    public async Task<IReadOnlyList<QuantisedItem>> GetInventoryOfBranch(int branchId)
    {
        var rows = await _repo.GetItemsQuantityBranchAsync(branchId);
        return rows.Select(r => new QuantisedItem(
            new Item((int)r.itemID, (decimal)r.price, (string)r.name),
            (int)r.quantity)).ToList();
    }

    public async Task<IReadOnlyList<QuantisedItem>> GetInventoryOfWarehouse(int warehouseId)
    {
        var rows = await _repo.GetItemsQuantityWarehouseAsync(warehouseId);
        return rows.Select(r => new QuantisedItem(
            new Item((int)r.itemID, (decimal)r.price, (string)r.name),
            (int)r.quantity)).ToList();
    }

    public async Task<IReadOnlyList<Item>> GetItemCatalog()
    {
        return (await _repo.GetItemsAsync()).ToList();
    }

    public async Task<IReadOnlyList<QuantisedItem>> GetItemsInReceipt(int receiptId)
    {
        return await _repo.GetItemsInReceiptAsync(receiptId);
    }

    public async Task<decimal> GetMonthlyPayroll(EmploymentLocationId locationId)
    {
        return await _repo.GetMonthlyPayrollAsync(locationId);
    }

    public async Task<IReadOnlyList<Receipt>> GetOnlinePurchasesBranch(int branchId)
    {
        var rows = await _repo.GetOnlinePurchasesBranchAsync(branchId);
        return rows.Cast<Receipt>().ToArray();
    }

    public async Task<IReadOnlyList<Receipt>> GetOnSitePurchasesBranch(int branchId)
    {
        var rows = await _repo.GetOnSitePurchasesBranchAsync(branchId);
        return rows.Cast<Receipt>().ToArray();
    }

    public async Task<User?> GetUserByName(string username)
    {
        string? userType = await _repo.GetUserTypeAsync(username);
        if (userType is null)
            return null;

        return new User
        {
            Username = username,
            UserType = userType
        };
    }

    public Task<Warehouse?> GetWarehouse(int warehouseId)
    {
        throw new NotImplementedException();
    }

    public async Task<WarehouseOverview> GetWarehouseOverview(int warehouseId)
    {
        return await _repo.GetWarehouseOverviewAsync(warehouseId)
            ?? throw new KeyNotFoundException($"Warehouse {warehouseId} overview not found.");
    }

    public Task<bool> SetCustomerPassword(int customerId, string passwordHash)
    {
        throw new NotImplementedException();
    }

    public Task<bool> SetEmployeePassword(int employeeId, string passwordHash)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> UnapplyDiscountInBranch(int branchId, int discountId)
    {
        return await _repo.UnapplyDiscountInBranchAsync(branchId, discountId) > 0;
    }

    public Task<bool> UpdateDiscount(int discountId, DiscountCreationRequest request, out int newDiscountId)
    {
        throw new NotImplementedException();
    }
}
