namespace SupermarketSystem.Data;

using SupermarketSystem.Entities;
using SupermarketSystem.DTOs;
using SupermarketSystem.Auth;

// All DB operations are done through here

public class DataGateway : IDataGateway
{
    // User Auth
    public Task<bool> SetEmployeePassword(int employeeId, string passwordHash)
    {
        throw new NotImplementedException();
    }

    public Task<bool> SetCustomerPassword(int customerId, string passwordHash)
    {
        throw new NotImplementedException();
    }

    public Task<string> GetEmployeePasswordHash(int employeeId)
    {
        throw new NotImplementedException();
    }

    public Task<string> GetCustomerPasswordHash(int customerId)
    {
        throw new NotImplementedException();
    }

    public Task<User?> GetUserByName(string username)
    {
        throw new NotImplementedException();
    }

    // Employee
    public Task<Employee?> GetEmployee(int employeeId)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Employee>> GetEmployees()
    {
        throw new NotImplementedException();
    }

    public Task<bool> CreateEmployee(AssignedEmployeeCreationRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteEmployee(int employeeId)
    {
        throw new NotImplementedException();
    }

    public Task<bool> AssignBonus(Bonus bonus)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<EmployeeAndBonus>> GetEmployeesAndBonuses(EmploymentLocationId locationId)
    {
        throw new NotImplementedException();
    }

    public Task<int> GetEmployeeTotal(EmploymentLocationId locationId)
    {
        throw new NotImplementedException();
    }

    public Task<decimal> GetMonthlyPayroll(EmploymentLocationId locationId)
    {
        throw new NotImplementedException();
    }

    // Warehouse
    public Task<bool> CreateWarehouse(string location)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteWarehouse(int warehouseId)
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

    public Task<IReadOnlyList<WarehouseOverview>> GetWarehouseOverviews()
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<QuantisedItem>> GetInventoryOfWarehouse(int warehouseId)
    {
        throw new NotImplementedException();
    }

    public Task<bool> SetWarehouseManager(int warehouseId, int managerId)
    {
        throw new NotImplementedException();
    }

    // Branch
    public Task<bool> CreateBranch(string location)
    {
        throw new NotImplementedException();
    }

    public Task<bool> CloseBranch(int branchId)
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

    public Task<IReadOnlyList<BranchOverview>> GetBranchesOverview()
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<QuantisedItem>> GetInventoryOfBranch(int branchId)
    {
        throw new NotImplementedException();
    }

    public Task<int> GetItemStockInBranch(int branchId, int itemId)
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

    public Task<int> GetBranchTotalReceipts(int branchId)
    {
        throw new NotImplementedException();
    }

    public Task<bool> SetBranchManager(int branchId, int managerId)
    {
        throw new NotImplementedException();
    }

    // Discount
    public Task<bool> CreateDiscount(DiscountCreationRequest request, out int discountId)
    {
        throw new NotImplementedException();
    }

    public Task<bool> UpdateDiscount(int discountId, DiscountCreationRequest request, out int newDiscountId)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ApplyDiscountInBranch(int branchId, int discountId)
    {
        throw new NotImplementedException();
    }

    public Task<bool> UnapplyDiscountInBranch(int branchId, int discountId)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Branch>> GetBranchesThatDiscount(int discountId)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<DiscountedItem>> GetDiscountedItems()
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<DiscountSummary>> GetDiscountSummaries()
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<DiscountSummary>> DiscountSummariesForBranch(int branchId)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Discount>> GetExistingDiscounts()
    {
        throw new NotImplementedException();
    }

    public Task<bool> TerminateDiscount(int discountId)
    {
        throw new NotImplementedException();
    }

    // Customer
    public Task<bool> DeleteCustomer(int customerId)
    {
        throw new NotImplementedException();
    }

    public Task<Customer> GetCustomer(int customerId)
    {
        throw new NotImplementedException();
    }

    public Task<bool> UpdateCustomerLocation(int customerId, string newLocation)
    {
        throw new NotImplementedException();
    }

    public Task<bool> SetDefaultPaymentMethodForCustomer(int customerId, string newDefaultPaymentMethod)
    {
        throw new NotImplementedException();
    }

    public Task<bool> CartAddItem(int itemId, int customerId, int quantity)
    {
        throw new NotImplementedException();
    }

    public Task<bool> CartIncrement(int itemId, int customerId, int quantityIncrementation)
    {
        throw new NotImplementedException();
    }

    public Task<bool> RemoveItemFromCart(int itemId, int customerId)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Item>> GetItemsCustomer(int customerId)
    {
        throw new NotImplementedException();
    }

    public Task<decimal> GetCartTotal(int customerId)
    {
        throw new NotImplementedException();
    }

    public Task<OnlineOrder?> GetActiveOnlineOrder(int customerId)
    {
        throw new NotImplementedException();
    }

    // StockRequest
    public Task<bool> CreateInternalStockRequest(StockRequestCreationRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<bool> CreateExternalStockRequest(StockRequestCreationRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<bool> FulfillInternalStockRequest(int requestId, int warehouse)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<InternalStockRequest>> GetActiveStockRequests(int branchId)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<FulfillableStockRequest>> GetFulfillableStockRequestsForWarehouse(int warehouseId)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Item>> GetStockRequestItems(int requestId)
    {
        throw new NotImplementedException();
    }

    // Supplier
    public Task<bool> CreateSupplier(string name)
    {
        throw new NotImplementedException();
    }

    public Task<bool> RemoveSupplier(int supplierId)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<SupplierSummary>> GetSuppliers()
    {
        throw new NotImplementedException();
    }

    // Item & Receipt
    public Task<IReadOnlyList<Item>> GetItemCatalog()
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<QuantisedItem>> GetItemsInReceipt(int receiptId)
    {
        throw new NotImplementedException();
    }

    public Task<bool> SetItemPrice(int itemId, decimal price)
    {
        throw new NotImplementedException();
    }

    // User
    public Task<string> GetUserType(string username)
    {
        throw new NotImplementedException();
    }

    public Task<bool> UpdateUsername(int userId, string newUsername)
    {
        throw new NotImplementedException();
    }

    public Task<string> GetPasswordHash(int userId)
    {
        throw new NotImplementedException();
    }

    public Task<bool> UpdatePasswordHash(int userId, string newPasswordHash)
    {
        throw new NotImplementedException();
    }
}
