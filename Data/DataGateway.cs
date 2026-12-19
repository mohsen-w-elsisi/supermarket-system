namespace SupermarketSystem.Data;

using SupermarketSystem.Entities;
using SupermarketSystem.DTOs;
using SupermarketSystem.Auth;

// All DB operations are done through here

public class DataGateway : IDataGateway
{
    public Task<bool> ApplyDiscountInBranch(int branchId, int discountId)
    {
        throw new NotImplementedException();
    }

    public Task<bool> AssignBonus(Bonus bonus)
    {
        throw new NotImplementedException();
    }

    public Task<bool> CreateDiscount(DiscountCreationRequest request, out int discountId)
    {
        throw new NotImplementedException();
    }

    public Task<bool> CreateEmployee(AssignedEmployeeCreationRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<bool> CreateExternalStockRequest(StockRequestCreationRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<bool> CreateInternalStockRequest(StockRequestCreationRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteCustomer(int customerId)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteEmployee(int employeeId)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<DiscountSummary>> DiscountSummariesForBranch(int branchId)
    {
        throw new NotImplementedException();
    }

    public Task<Branch?> GetBranch(int branchId)
    {
        throw new NotImplementedException();
    }

    public Task<BranchOverview> GetBranchOverview(int branchId)
    {
        throw new NotImplementedException();
    }

    public Task<Customer> GetCustomer(int customerId)
    {
        throw new NotImplementedException();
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

    public Task<IReadOnlyList<EmployeeAndBonus>> GetEmployeesAndBonuses(EmploymentLocationId locationId)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<QuantisedItem>> GetInventoryOfBranch(int branchId)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<QuantisedItem>> GetInventoryOfWarehouse(int warehouseId)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Item>> GetItemCatalog()
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<QuantisedItem>> GetItemsInReceipt(int receiptId)
    {
        throw new NotImplementedException();
    }

    public Task<decimal> GetMonthlyPayroll(EmploymentLocationId locationId)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Receipt>> GetOnlinePurchasesBranch(int branchId)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Receipt>> GetOnSitePurchasesBranch(int branchId)
    {
        throw new NotImplementedException();
    }

    public Task<User?> GetUserByName(string username)
    {
        throw new NotImplementedException();
    }

    public Task<Warehouse?> GetWarehouse(int warehouseId)
    {
        throw new NotImplementedException();
    }

    public Task<WarehouseOverview> GetWarehouseOverview(int warehouseId)
    {
        throw new NotImplementedException();
    }

    public Task<bool> SetCustomerPassword(int customerId, string passwordHash)
    {
        throw new NotImplementedException();
    }

    public Task<bool> SetEmployeePassword(int employeeId, string passwordHash)
    {
        throw new NotImplementedException();
    }

    public Task<bool> UnapplyDiscountInBranch(int branchId, int discountId)
    {
        throw new NotImplementedException();
    }

    public Task<bool> UpdateDiscount(int discountId, DiscountCreationRequest request, out int newDiscountId)
    {
        throw new NotImplementedException();
    }
}