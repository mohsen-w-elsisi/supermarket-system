USE superMarketDatabase;

-- Creating employee, bonus, warehouse, branch and supplier tables with relationships
CREATE TABLE Employee(
    employeeID INT IDENTITY(1,1) PRIMARY KEY,
    basePay INT NOT NULL,
    isDeleted BIT NOT NULL DEFAULT 0,
    name VARCHAR(50) NOT NULL
);
CREATE TABLE Manager(
    employeeID INT NOT NULL,
    CONSTRAINT PK_Manager PRIMARY KEY (employeeID),
    CONSTRAINT FK_Manager_Employee FOREIGN KEY (employeeID) REFERENCES Employee(employeeID)
);
CREATE TABLE Staff(
    employeeID INT NOT NULL,
    CONSTRAINT PK_Staff PRIMARY KEY (employeeID),
    CONSTRAINT FK_Staff_Employee FOREIGN KEY (employeeID) REFERENCES Employee(employeeID)
);
CREATE TABLE DeliveryMan(
    employeeID INT NOT NULL,
    vehicle VARCHAR(50) NOT NULL,
    CONSTRAINT PK_DeliveryMan PRIMARY KEY (employeeID),
    CONSTRAINT FK_DeliveryMan_Employee FOREIGN KEY (employeeID) REFERENCES Employee(employeeID)
);

CREATE TABLE Bonus(
    employeeID INT NOT NULL,
    date DATETIME2 NOT NULL,
    amount DECIMAL(7, 2) NOT NULL CHECK (amount >= 0.00),
    CONSTRAINT PK_Bonus PRIMARY KEY (employeeID, date),
    CONSTRAINT FK_Bonus_Employee FOREIGN KEY (employeeID) REFERENCES Employee(employeeID)
);

CREATE TABLE Warehouse(
    warehouseID INT IDENTITY(1,1) PRIMARY KEY,
    location VARCHAR(50) NOT NULL,
    managerID INT NOT NULL,
    isDeleted BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Warehouse_Manager FOREIGN KEY (managerID) REFERENCES Manager(employeeID)
);
CREATE TABLE Branch(
    branchID INT IDENTITY(1,1) PRIMARY KEY,
    location VARCHAR(50) NOT NULL,
    managerID INT NOT NULL,
    isDeleted BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Branch_Manager FOREIGN KEY (managerID) REFERENCES Manager(employeeID)
);
CREATE TABLE Supplier(
    supplierID INT IDENTITY(1,1) PRIMARY KEY,
    name VARCHAR(50) NOT NULL,
    isDeleted BIT NOT NULL DEFAULT 0
);

-- Adding branch and warehouse foreign keys to Employee table
ALTER TABLE Employee ADD branchID INT NULL;
ALTER TABLE Employee ADD CONSTRAINT FK_Employee_Branch FOREIGN KEY (branchID) REFERENCES Branch(branchID);

ALTER TABLE Employee ADD warehouseID INT NULL;
ALTER TABLE Employee ADD CONSTRAINT FK_Employee_Warehouse FOREIGN KEY (warehouseID) REFERENCES Warehouse(warehouseID);

ALTER TABLE Employee ADD CONSTRAINT Employee_OneLocation CHECK (branchID IS NULL OR warehouseID IS NULL);

-- Creating customer, payment method, receipt, in-store receipt, online receipt, item and discount tables with relationships
CREATE TABLE PaymentMethod(
    paymentMethodID INT IDENTITY(1,1) PRIMARY KEY,
    type VARCHAR(20) NOT NULL,
    isDeleted BIT NOT NULL DEFAULT 0
);
CREATE TABLE Customer(
    customerID INT IDENTITY(1,1) PRIMARY KEY,
    name VARCHAR(50) NOT NULL,
    location VARCHAR(50) NOT NULL,
    paymentMethodID INT NOT NULL,
    isDeleted BIT NOT NULL DEFAULT 0,
    points INT NOT NULL DEFAULT 0 CHECK (points >= 0),
    CONSTRAINT FK_DefaultPaymentMethod_Customer FOREIGN KEY (paymentMethodID) REFERENCES PaymentMethod(paymentMethodID)
);
CREATE TABLE Receipt(
    receiptID INT IDENTITY(1,1) PRIMARY KEY,
    date DATETIME2 NOT NULL
);
CREATE TABLE InStoreReceipt(
    receiptID INT NOT NULL,
    customerID INT NULL,
    CONSTRAINT PK_InStoreReceipt PRIMARY KEY (receiptID),
    CONSTRAINT FK_InStoreReceipt_Customer FOREIGN KEY (customerID) REFERENCES Customer(customerID),
    CONSTRAINT FK_InStoreReceipt_Receipt FOREIGN KEY (receiptID) REFERENCES Receipt(receiptID)
);
CREATE TABLE OnlineReceipt(
    receiptID INT NOT NULL,
    customerID INT NOT NULL,
    status VARCHAR(20) NOT NULL CHECK (status IN ('Pending', 'Shipped', 'Delivered', 'Cancelled')),
    paidWith INT NOT NULL,
    deliveredBy INT NULL,
    CONSTRAINT PK_OnlineReceipt PRIMARY KEY (receiptID),
    CONSTRAINT FK_OnlineReceipt_Receipt FOREIGN KEY (receiptID) REFERENCES Receipt(receiptID),  
    CONSTRAINT FK_OnlineReceipt_Customer FOREIGN KEY (customerID) REFERENCES Customer(customerID),
    CONSTRAINT FK_OnlineReceipt_PaymentMethod FOREIGN KEY (paidWith) REFERENCES PaymentMethod(paymentMethodID),
    CONSTRAINT FK_OnlineReceipt_DeliveryMan FOREIGN KEY (deliveredBy) REFERENCES DeliveryMan(employeeID)
);
CREATE TABLE Item(
    itemID INT IDENTITY(1,1) PRIMARY KEY,
    name VARCHAR(50) NOT NULL,
    price DECIMAL(7, 2) NOT NULL CHECK (price >= 0.00),
    isDeleted BIT NOT NULL DEFAULT 0
);
CREATE TABLE Discount(
    discountID INT IDENTITY(1,1) PRIMARY KEY,
    startDate DATETIME2 NOT NULL,
    endDate DATETIME2 NOT NULL,
    amount DECIMAL(7, 2) NOT NULL,
    isDeleted BIT NOT NULL DEFAULT 0,
    CONSTRAINT CHECK_DATE CHECK (endDate >= startDate)
);

-- Creating stock request, internal stock request, external stock request and stock request content tables with relationships
CREATE TABLE StockRequest(
    requestID INT IDENTITY(1,1) PRIMARY KEY,
    status VARCHAR(20) NOT NULL,
    dateCreated DATETIME2 NOT NULL,
    dateDismissed DATETIME2 NULL, 
    CONSTRAINT CHECK_DISMISSED CHECK (dateDismissed IS NULL OR dateDismissed >= dateCreated),
    CONSTRAINT CHECK_STATUS CHECK (status IN ('Pending', 'Approved', 'Rejected', 'Completed'))
);
CREATE TABLE InternalStockRequest(
    requestID INT NOT NULL,
    source INT NOT NULL,
    destination INT NOT NULL,
    CONSTRAINT PK_InternalStockRequest PRIMARY KEY (requestID),
    CONSTRAINT FK_InternalStockRequest_StockRequest FOREIGN KEY (requestID) REFERENCES StockRequest(requestID),
    CONSTRAINT FK_InternalStockRequest_FromWarehouse FOREIGN KEY (source) REFERENCES Warehouse(warehouseID),
    CONSTRAINT FK_InternalStockRequest_ToBranch FOREIGN KEY (destination) REFERENCES Branch(branchID)
);
CREATE TABLE ExternalStockRequest(
    requestID INT NOT NULL,
    source INT NOT NULL,
    destination INT NOT NULL,
    CONSTRAINT PK_ExternalStockRequest PRIMARY KEY (requestID),
    CONSTRAINT FK_ExternalStockRequest_StockRequest FOREIGN KEY (requestID) REFERENCES StockRequest(requestID),
    CONSTRAINT FK_ExternalStockRequest_Supplier FOREIGN KEY (source) REFERENCES Supplier(supplierID),
    CONSTRAINT FK_ExternalStockRequest_ToWarehouse FOREIGN KEY (destination) REFERENCES Warehouse(warehouseID)
);

-- Creating tables for the relationships between pretty much all entities in the database
-- Act 1: Creating tables for the relationships of warehouse, branch, supplier and stock request entities
CREATE TABLE WarehouseHas(
    warehouseID INT NOT NULL,
    itemID INT NOT NULL,
    quantity INT NOT NULL CHECK (quantity >= 0),
    CONSTRAINT PK_WarehouseHas PRIMARY KEY (warehouseID, itemID),
    CONSTRAINT FK_WarehouseHas_Warehouse FOREIGN KEY (warehouseID) REFERENCES Warehouse(warehouseID),
    CONSTRAINT FK_WarehouseHas_Item FOREIGN KEY (itemID) REFERENCES Item(itemID)
);
CREATE TABLE BranchHas(
    branchID INT NOT NULL,
    itemID INT NOT NULL,
    quantity INT NOT NULL CHECK (quantity >= 0),
    CONSTRAINT PK_BranchHas PRIMARY KEY (branchID, itemID),
    CONSTRAINT FK_BranchHas_Branch FOREIGN KEY (branchID) REFERENCES Branch(branchID),
    CONSTRAINT FK_BranchHas_Item FOREIGN KEY (itemID) REFERENCES Item(itemID)
);
CREATE TABLE SupplierSupplies(
    supplierID INT NOT NULL,
    itemID INT NOT NULL,
    CONSTRAINT PK_SupplierSupplies PRIMARY KEY (supplierID, itemID),
    CONSTRAINT FK_SupplierSupplies_Supplier FOREIGN KEY (supplierID) REFERENCES Supplier(supplierID),
    CONSTRAINT FK_SupplierSupplies_Item FOREIGN KEY (itemID) REFERENCES Item(itemID)
);
CREATE TABLE RequestContains(
    requestID INT NOT NULL,
    itemID INT NOT NULL,
    amount INT NOT NULL CHECK (amount > 0),
    CONSTRAINT PK_RequestContains PRIMARY KEY (requestID, itemID),
    CONSTRAINT FK_RequestContains_StockRequest FOREIGN KEY (requestID) REFERENCES StockRequest(requestID),
    CONSTRAINT FK_RequestContains_Item FOREIGN KEY (itemID) REFERENCES Item(itemID)
);

-- Act 2: Creating tables for the relationships of item, discount and receipt entities
CREATE TABLE DiscountValidIn(
    discountID INT NOT NULL,
    branchID INT NOT NULL,
    CONSTRAINT PK_DiscountValidIn PRIMARY KEY (discountID, branchID),
    CONSTRAINT FK_DiscountValidIn_Discount FOREIGN KEY (discountID) REFERENCES Discount(discountID),
    CONSTRAINT FK_DiscountValidIn_Branch FOREIGN KEY (branchID) REFERENCES Branch(branchID)
);
CREATE TABLE DiscountAffects(
    discountID INT NOT NULL,
    itemID INT NOT NULL,
    CONSTRAINT PK_DiscountAffects PRIMARY KEY (discountID, itemID),
    CONSTRAINT FK_DiscountAffects_Discount FOREIGN KEY (discountID) REFERENCES Discount(discountID),
    CONSTRAINT FK_DiscountAffects_Item FOREIGN KEY (itemID) REFERENCES Item(itemID)
);
CREATE TABLE DiscountUsedIn(
    discountID INT NOT NULL,
    receiptID INT NOT NULL,
    CONSTRAINT PK_DiscountUsedIn PRIMARY KEY (discountID, receiptID),
    CONSTRAINT FK_DiscountUsedIn_Discount FOREIGN KEY (discountID) REFERENCES Discount(discountID),
    CONSTRAINT FK_DiscountUsedIn_Receipt FOREIGN KEY (receiptID) REFERENCES Receipt(receiptID)
);
CREATE TABLE ReceiptHas(
    receiptID INT NOT NULL,
    itemID INT NOT NULL,
    quantity INT NOT NULL CHECK (quantity > 0),
    CONSTRAINT PK_ReceiptHas PRIMARY KEY (receiptID, itemID),
    CONSTRAINT FK_ReceiptHas_Receipt FOREIGN KEY (receiptID) REFERENCES Receipt(receiptID),
    CONSTRAINT FK_ReceiptHas_Item FOREIGN KEY (itemID) REFERENCES Item(itemID)
);
CREATE TABLE SourcedFrom(
    branchID INT NOT NULL,
    receiptID INT NOT NULL,
    CONSTRAINT PK_SourcedFrom PRIMARY KEY (branchID, receiptID),
    CONSTRAINT FK_SourcedFrom_Branch FOREIGN KEY (branchID) REFERENCES Branch(branchID),
    CONSTRAINT FK_SourcedFrom_Receipt FOREIGN KEY (receiptID) REFERENCES Receipt(receiptID)
);
CREATE TABLE CartItems(
    customerID INT NOT NULL,
    itemID INT NOT NULL,
    quantity INT NOT NULL CHECK (quantity > 0),
    CONSTRAINT PK_CartItems PRIMARY KEY (customerID, itemID),
    CONSTRAINT FK_CartItems_Customer FOREIGN KEY (customerID) REFERENCES Customer(customerID),
    CONSTRAINT FK_CartItems_Item FOREIGN KEY (itemID) REFERENCES Item(itemID)
);

CREATE TABLE Users(
    userID INT IDENTITY(1,1) PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    passwordHash VARBINARY(64) NOT NULL,
    passwordSalt VARBINARY(128) NOT NULL,
    userType VARCHAR(20) NOT NULL CHECK (userType IN ('Manager', 'Staff', 'DeliveryMan', 'Customer'))
);

