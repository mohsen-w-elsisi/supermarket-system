
namespace SupermarketSystem.Entities;

public class Warehouse(int id)
{
    public int Id { get; set; } = id;
}

public class Branch(int id, string location, bool isOprational, int MangerId)
{
    public int Id { get; set; } = id;
    public string Location { get; set; } = location;
    public bool IsOprational { get; set; } = isOprational;
    public int MangerId { get; set; } = MangerId;
}

public class Supplier(int id)
{
    public int Id { get; set; } = id;
}

public class Employee(int id, string name, decimal salary, int WarehouseId, int BranchId)
{
    public int Id { get; set; } = id;
    public string Name { get; set; } = name;
    public decimal Salary { get; set; } = salary;
    public int WarehouseId { get; set; } = WarehouseId;
    public int BranchId { get; set; } = BranchId;
}

public class Bonus(int employeeId, DateTime date, decimal amount)
{
    public int EmployeeId { get; set; } = employeeId;
    public DateTime Date { get; set; } = date;
    public decimal Amount { get; set; } = amount;
}
public class Manger(int id, string name, decimal salary, int WarehouseId, int BranchId) : Employee(id, name, salary, WarehouseId, BranchId)
{

}

public class DeliveryMan(int id, string name, decimal salary, int WarehouseId, int BranchId, string vehicle) : Employee(id, name, salary, WarehouseId, BranchId)
{
    public string Vehicle { get; set; } = vehicle;
}

public class Otherstaff(int id, string name, decimal salary, int WarehouseId, int BranchId) : Employee(id, name, salary, WarehouseId, BranchId)
{

}

public class StockRequest(int id, string status, DateTime dateCreated, DateTime dateDismissed)
{
    public int Id { get; set; } = id;
    public string Status { get; set; } = status;
    public DateTime DateCreated { get; set; } = dateCreated;
    public DateTime DateDismissed { get; set; } = dateDismissed;
}

public class ExternalStockRequest(int id, string status, DateTime dateCreated, DateTime dateDismissed, int warehouseId, int supplierId)
    : StockRequest(id, status, dateCreated, dateDismissed)
{
    public int WarehouseId { get; set; } = warehouseId;
    public int SupplierId { get; set; } = supplierId;
}

public class InternalStockRequest(int id, string status, DateTime dateCreated, DateTime dateDismissed, int branchId, int warehouseId)
    : StockRequest(id, status, dateCreated, dateDismissed)
{
    public int BranchId { get; set; } = branchId;
    public int WarehouseId { get; set; } = warehouseId;
}

namespace SupermarketSystem.Entities;

public class Item(int id, decimal price)
{
    public int Id { get; set; } = id;
    public decimal Price { get; set; } = price;
}

public class Discount(int id, DateTime startDate, DateTime endDate, decimal amount)
{
    public int Id { get; set; } = id;
    public DateTime StartDate { get; set; } = startDate;
    public DateTime EndDate { get; set; } = endDate;
    public decimal Amount { get; set; } = amount;
}

public class Receipt(int id, DateTime date, decimal total, int branchId)
{
    public int Id { get; set; } = id;
    public DateTime Date { get; set; } = date;
    public decimal Total { get; set; } = total;
    public int BranchId { get; set; } = branchId;

}

public class OnlineOrder(int id, DateTime date, decimal total, int branchId, string status, int customerId, int deliveryManId, int paymentMethodId) : Receipt(id, date, total, branchId)
{
    public string Status { get; set; } = status;
    public int CustomerId { get; set; } = customerId;
    public int DeliveryManId { get; set; } = deliveryManId;
    public int PaymentMethodId { get; set; } = paymentMethodId;
}

public class InStoreReceipt(int id, DateTime date, decimal total, int branchId, int customerId)
    : Receipt(id, date, total, branchId)
{
    public int CustomerId { get; set; } = customerId;
}

public class Customer(int id, string name, string location, int points)
{
    public int Id { get; set; } = id;
    public string Name { get; set; } = name;
    public string Location { get; set; } = location;
    public int Points { get; set; } = points;
}

public class PaymentMethod(int id, string paymentType)
{
    public int Id { get; set; } = id;
    public string PaymentType { get; set; } = paymentType;
}

public class WarehouseItem(int warehouseId, int itemId, int Quantity)
{
    public int WarehouseId { get; set; } = warehouseId;
    public int ItemId { get; set; } = itemId;
    public int Quantity { get; set; } = quantity;
}

public class DiscountItem(int discountId, int itemId, decimal discountedPrice)
{
    public int DiscountId { get; set; } = discountId;
    public int ItemId { get; set; } = itemId;
    public decimal DiscountedPrice { get; set; } = discountedPrice;
}

public class ReceiptItem(int receiptId, int itemId, int quantity)
{
    public int ReceiptId { get; set; } = receiptId;
    public int ItemId { get; set; } = itemId;
    public int Quantity { get; set; } = quantity;
}

