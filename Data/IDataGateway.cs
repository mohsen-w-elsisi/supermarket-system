using SupermarketSystem.Entities;
using SupermarketSystem.DTOs;
using SupermarketSystem.Auth;

namespace SupermarketSystem.Data;

public interface IDataGateway
{
    // User Auth
    Task<bool> SetEmployeePassword(int employeeId, string passwordHash);
    Task<bool> SetCustomerPassword(int customerId, string passwordHash);
    Task<string> GetEmployeePasswordHash(int employeeId);
    Task<string> GetCustomerPasswordHash(int customerId);
    Task<User?> GetUserByName(string username);

    // Employee
    Task<Employee?> GetEmployee(int employeeId);
    Task<IReadOnlyList<Employee>> GetEmployees();
    Task<bool> CreateEmployee(AssignedEmployeeCreationRequest request);
    Task<bool> DeleteEmployee(int employeeId);
    Task<bool> AssignBonus(Bonus bonus);
    Task<IReadOnlyList<EmployeeAndBonus>> GetEmployeesAndBonuses(EmploymentLocationId locationId);
    Task<decimal> GetMonthlyPayroll(EmploymentLocationId locationId);

    // Warehouse
    Task<Warehouse?> GetWarehouse(int warehouseId);
    Task<WarehouseOverview> GetWarehouseOverview(int warehouseId);
    Task<IReadOnlyList<QuantisedItem>> GetInventoryOfWarehouse(int warehouseId);

    // Branch
    Task<Branch?> GetBranch(int branchId);
    Task<BranchOverview> GetBranchOverview(int branchId);
    Task<IReadOnlyList<QuantisedItem>> GetInventoryOfBranch(int branchId);
    Task<IReadOnlyList<Receipt>> GetOnlinePurchasesBranch(int branchId);
    Task<IReadOnlyList<Receipt>> GetOnSitePurchasesBranch(int branchId);

    // Discount
    Task<bool> CreateDiscount(DiscountCreationRequest request, out int discountId);
    Task<bool> UpdateDiscount(int discountId, DiscountCreationRequest request, out int newDiscountId);
    Task<bool> ApplyDiscountInBranch(int branchId, int discountId);
    Task<bool> UnapplyDiscountInBranch(int branchId, int discountId);
    Task<IReadOnlyList<DiscountSummary>> DiscountSummariesForBranch(int branchId);


    // StockRequest
    Task<bool> CreateInternalStockRequest(StockRequestCreationRequest request);
    Task<bool> CreateExternalStockRequest(StockRequestCreationRequest request);

    // Item & Receipt
    Task<IReadOnlyList<Item>> GetItemCatalog();
    Task<IReadOnlyList<QuantisedItem>> GetItemsInReceipt(int receiptId);
}
