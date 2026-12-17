namespace SupermarketSystem.Data;

using SupermarketSystem.Entities;
using SupermarketSystem.DTOs;

// All DB operations are done through here

public static class DataGateway
{
    public static bool AddSupplier(string name) => false;

    public static bool ApplyDiscountInBranch(int branchId, int discountId) => false;

    public static IReadOnlyList<BranchOverview> BranchExecutiveSummary() => [];

    public static bool CartAddItem(int itemId, int customerId, int quantity) => false;

    public static bool CartIncrementation(int itemId, int customerId, int quantityIncrementation) => false;

    public static bool CloseBranch(int branchId) => false;

    public static bool CreateBranch(string location) => false;

    public static bool CreateDiscountForBranch(int branchId, double amount, int id) => false;

    public static bool CreateInternalStockRequest(int destination, int id) => false;

    public static bool CreateWarehouse(string location) => false;

    public static bool DeleteCustomer(int customerId) => false;

    public static bool DeleteEmployee(int employeeId) => false;

    public static bool DeleteWarehouse(int warehouseId) => false;

    public static bool FulfillInternalStockRequest(int requestId, int warehouse) => false;

    public static IReadOnlyList<object> GetActiveOnlineOrder(int customerId) => [];

    public static IReadOnlyList<object> GetActiveStockRequests(int? branchId = null) => [];

    public static IReadOnlyList<BranchOverview> GetBranchesOverview() => [];

    public static IReadOnlyList<Branch> GetBranchesThatDiscount(int discountId) => [];

    public static IReadOnlyList<Branch> GetBranch(int branchId) => [];

    public static IReadOnlyList<Customer> GetCustomer(int customerId) => [];

    public static IReadOnlyList<DiscountedItem> GetDiscountedItems() => [];

    public static IReadOnlyList<DiscountSummary> GetDiscountsItems() => [];

    public static IReadOnlyList<object> GetEmployeesAndBonuses(int? branchId = null, int? warehouseId = null) => [];

    public static int GetEmployeeTotal(int branchId) => 0;

    public static IReadOnlyList<Discount> GetExistingDiscounts() => [];

    public static IReadOnlyList<object> GetFulfillableStockRequestsWarehouse(int warehouseId) => [];

    public static IReadOnlyList<Item> GetItemsCustomer(int customerId) => [];

    public static IReadOnlyList<Item> GetItemsInReceipt(int receiptId) => [];

    public static IReadOnlyList<object> GetItemsQuantityBranch(int? branchId = null) => [];

    public static IReadOnlyList<object> GetItemsQuantityWarehouse(int warehouseId) => [];

    public static IReadOnlyList<Item> GetItems() => [];

    public static int GetItemStockBranch(int? branchId = null, int? itemId = null) => 0;

    public static decimal GetItemsTotal(int customerId) => 0m;

    public static IReadOnlyList<object> GetMonthlyPayrollBranch(int branchId) => [];

    public static IReadOnlyList<Receipt> GetOnlinePurchasesBranch(int branchId) => [];

    public static IReadOnlyList<Receipt> GetOnSitePurchasesBranch(int branchId) => [];

    public static IReadOnlyList<Item> GetStockRequestItems(int requestId) => [];

    public static IReadOnlyList<SupplierSummary> GetSuppliers() => [];

    public static int GetTotalReceipts(int? branchId = null) => 0;

    public static string GetUserType(string username) => string.Empty;

    public static bool RemoveItemFromCart(int itemId, int customerId) => false;

    public static bool RemoveSupplier(int supplierId) => false;

    public static bool SetBranchManager(int branchId, int managerId) => false;

    public static bool SetDefaultPaymentMethodCustomer(int customerId, string newDefaultPaymentMethod) => false;

    public static bool SetDiscountDateToNow(int discountId) => false;

    public static bool SetPriceItem(int itemId, decimal price) => false;

    public static bool SetWarehouseManager(int warehouseId, int managerId) => false;

    public static bool UnapplyDiscountInBranch(int branchId, int discountId) => false;

    public static bool UpdateCustomerLocation(int customerId, string newLocation) => false;

    public static bool UpdateUsername(int userId, string newUsername) => false;

    public static IReadOnlyList<WarehouseOverview> WarehouseExecutiveSummary() => [];
}
