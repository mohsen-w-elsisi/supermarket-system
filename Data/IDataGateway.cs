namespace SupermarketSystem.Data;

using SupermarketSystem.Entities;
using SupermarketSystem.DTOs;
using SupermarketSystem.Auth;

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
    Task<int> GetEmployeeTotal(EmploymentLocationId locationId);
    Task<decimal> GetMonthlyPayroll(EmploymentLocationId locationId);

    // Warehouse
    Task<bool> CreateWarehouse(string location);
    Task<bool> DeleteWarehouse(int warehouseId);
    Task<Warehouse?> GetWarehouse(int warehouseId);
    Task<WarehouseOverview> GetWarehouseOverview(int warehouseId);
    Task<IReadOnlyList<WarehouseOverview>> GetWarehouseOverviews();
    Task<IReadOnlyList<QuantisedItem>> GetInventoryOfWarehouse(int warehouseId);
    Task<bool> SetWarehouseManager(int warehouseId, int managerId);

    // Branch
    Task<bool> CreateBranch(string location);
    Task<bool> CloseBranch(int branchId);
    Task<Branch?> GetBranch(int branchId);
    Task<BranchOverview> GetBranchOverview(int branchId);
    Task<IReadOnlyList<BranchOverview>> GetBranchesOverview();
    Task<IReadOnlyList<QuantisedItem>> GetInventoryOfBranch(int branchId);
    Task<int> GetItemStockInBranch(int branchId, int itemId);
    Task<IReadOnlyList<Receipt>> GetOnlinePurchasesBranch(int branchId);
    Task<IReadOnlyList<Receipt>> GetOnSitePurchasesBranch(int branchId);
    Task<int> GetBranchTotalReceipts(int branchId);
    Task<bool> SetBranchManager(int branchId, int managerId);

    // Discount
    Task<bool> CreateDiscount(DiscountCreationRequest request, out int discountId);
    Task<bool> UpdateDiscount(int discountId, DiscountCreationRequest request, out int newDiscountId);
    Task<bool> ApplyDiscountInBranch(int branchId, int discountId);
    Task<bool> UnapplyDiscountInBranch(int branchId, int discountId);
    Task<IReadOnlyList<Branch>> GetBranchesThatDiscount(int discountId);
    Task<IReadOnlyList<DiscountedItem>> GetDiscountedItems();
    Task<IReadOnlyList<DiscountSummary>> GetDiscountSummaries();
    Task<IReadOnlyList<DiscountSummary>> DiscountSummariesForBranch(int branchId);
    Task<IReadOnlyList<Discount>> GetExistingDiscounts();
    Task<bool> TerminateDiscount(int discountId);

    // Customer
    Task<bool> DeleteCustomer(int customerId);
    Task<Customer> GetCustomer(int customerId);
    Task<bool> UpdateCustomerLocation(int customerId, string newLocation);
    Task<bool> SetDefaultPaymentMethodForCustomer(int customerId, string newDefaultPaymentMethod);
    Task<bool> CartAddItem(int itemId, int customerId, int quantity);
    Task<bool> CartIncrement(int itemId, int customerId, int quantityIncrementation);
    Task<bool> RemoveItemFromCart(int itemId, int customerId);
    Task<IReadOnlyList<Item>> GetItemsCustomer(int customerId);
    Task<decimal> GetCartTotal(int customerId);
    Task<OnlineOrder?> GetActiveOnlineOrder(int customerId);

    // StockRequest
    Task<bool> CreateInternalStockRequest(StockRequestCreationRequest request);
    Task<bool> CreateExternalStockRequest(StockRequestCreationRequest request);
    Task<bool> FulfillInternalStockRequest(int requestId, int warehouse);
    Task<IReadOnlyList<InternalStockRequest>> GetActiveStockRequests(int branchId);
    Task<IReadOnlyList<FulfillableStockRequest>> GetFulfillableStockRequestsForWarehouse(int warehouseId);
    Task<IReadOnlyList<Item>> GetStockRequestItems(int requestId);

    // Supplier
    Task<bool> CreateSupplier(string name);
    Task<bool> RemoveSupplier(int supplierId);
    Task<IReadOnlyList<SupplierSummary>> GetSuppliers();

    // Item & Receipt
    Task<IReadOnlyList<Item>> GetItemCatalog();
    Task<IReadOnlyList<QuantisedItem>> GetItemsInReceipt(int receiptId);
    Task<bool> SetItemPrice(int itemId, decimal price);

    // User
    Task<string> GetUserType(string username);
    Task<bool> UpdateUsername(int userId, string newUsername);
    Task<string> GetPasswordHash(int userId);
    Task<bool> UpdatePasswordHash(int userId, string newPasswordHash);
}
