USE superMarketDatabase;

-- Creating employee, bonus, warehouse, branch and supplier tables with relationships
CREATE TABLE Employee (
    EmployeeID INT          IDENTITY (1, 1) PRIMARY KEY,
    Name       VARCHAR (50) NOT NULL
);

CREATE TABLE Manager (
    EmployeeID INT NOT NULL,
    CONSTRAINT PK_Manager PRIMARY KEY (EmployeeID),
    CONSTRAINT FK_Manager_Employee FOREIGN KEY (EmployeeID) REFERENCES Employee (EmployeeID)
);

CREATE TABLE Staff (
    EmployeeID INT NOT NULL,
    CONSTRAINT PK_Staff PRIMARY KEY (EmployeeID),
    CONSTRAINT FK_Staff_Employee FOREIGN KEY (EmployeeID) REFERENCES Employee (EmployeeID)
);

CREATE TABLE DeliveryMan (
    EmployeeID INT          NOT NULL,
    Vehicle    VARCHAR (50) NOT NULL,
    CONSTRAINT PK_DeliveryMan PRIMARY KEY (EmployeeID),
    CONSTRAINT FK_DeliveryMan_Employee FOREIGN KEY (EmployeeID) REFERENCES Employee (EmployeeID)
);

CREATE TABLE Bonus (
    EmployeeID INT            NOT NULL,
    Date       DATETIME2      NOT NULL,
    Amount     DECIMAL (7, 2) NOT NULL CHECK (Amount >= 0.00),
    CONSTRAINT PK_Bonus PRIMARY KEY (EmployeeID, Date),
    CONSTRAINT FK_Bonus_Employee FOREIGN KEY (EmployeeID) REFERENCES Employee (EmployeeID)
);

CREATE TABLE Warehouse (
    WarehouseID INT          IDENTITY (1, 1) PRIMARY KEY,
    Location    VARCHAR (50) NOT NULL,
    ManagerID   INT          NOT NULL,
    CONSTRAINT FK_Warehouse_Manager FOREIGN KEY (ManagerID) REFERENCES Manager (EmployeeID)
);

CREATE TABLE Branch (
    BranchID  INT          IDENTITY (1, 1) PRIMARY KEY,
    Location  VARCHAR (50) NOT NULL,
    ManagerID INT          NOT NULL,
    CONSTRAINT FK_Branch_Manager FOREIGN KEY (ManagerID) REFERENCES Manager (EmployeeID)
);

CREATE TABLE Supplier (
    SupplierID INT IDENTITY (1, 1) PRIMARY KEY
);

-- Adding branch and warehouse foreign keys to Employee table
ALTER TABLE Employee
    ADD BranchID INT NULL;

ALTER TABLE Employee
    ADD CONSTRAINT FK_Employee_Branch FOREIGN KEY (BranchID) REFERENCES Branch (BranchID);

ALTER TABLE Employee
    ADD WarehouseID INT NULL;

ALTER TABLE Employee
    ADD CONSTRAINT FK_Employee_Warehouse FOREIGN KEY (WarehouseID) REFERENCES Warehouse (WarehouseID);

ALTER TABLE Employee
    ADD CONSTRAINT Employee_OneLocation CHECK (BranchID IS NULL
                                               OR WarehouseID IS NULL);

-- Creating customer, payment method, receipt, in-store receipt, online receipt, item and discount tables with relationships
CREATE TABLE Customer (
    CustomerID INT          IDENTITY (1, 1) PRIMARY KEY,
    Name       VARCHAR (50) NOT NULL,
    Location   VARCHAR (50) NOT NULL,
    Points     INT          DEFAULT 0 NOT NULL CHECK (Points >= 0)
);

CREATE TABLE PaymentMethod (
    PaymentMethodID INT          IDENTITY (1, 1) PRIMARY KEY,
    Type            VARCHAR (20) NOT NULL,
    CustomerID      INT          NOT NULL,
    CONSTRAINT FK_PaymentMethod_Customer FOREIGN KEY (CustomerID) REFERENCES Customer (CustomerID)
);

CREATE TABLE Receipt (
    ReceiptID INT       IDENTITY (1, 1) PRIMARY KEY,
    Date      DATETIME2 NOT NULL
);

CREATE TABLE InStoreReceipt (
    ReceiptID  INT NOT NULL,
    CustomerID INT NULL,
    CONSTRAINT PK_InStoreReceipt PRIMARY KEY (ReceiptID),
    CONSTRAINT FK_InStoreReceipt_Customer FOREIGN KEY (CustomerID) REFERENCES Customer (CustomerID),
    CONSTRAINT FK_InStoreReceipt_Receipt FOREIGN KEY (ReceiptID) REFERENCES Receipt (ReceiptID)
);

CREATE TABLE OnlineReceipt (
    ReceiptID   INT          NOT NULL,
    CustomerID  INT          NOT NULL,
    Status      VARCHAR (20) NOT NULL CHECK (Status IN ('Pending', 'Shipped', 'Delivered', 'Cancelled')),
    PaidWith    INT          NOT NULL,
    DeliveredBy INT          NULL,
    CONSTRAINT PK_OnlineReceipt PRIMARY KEY (ReceiptID),
    CONSTRAINT FK_OnlineReceipt_Receipt FOREIGN KEY (ReceiptID) REFERENCES Receipt (ReceiptID),
    CONSTRAINT FK_OnlineReceipt_Customer FOREIGN KEY (CustomerID) REFERENCES Customer (CustomerID),
    CONSTRAINT FK_OnlineReceipt_PaymentMethod FOREIGN KEY (PaidWith) REFERENCES PaymentMethod (PaymentMethodID),
    CONSTRAINT FK_OnlineReceipt_DeliveryMan FOREIGN KEY (DeliveredBy) REFERENCES DeliveryMan (EmployeeID)
);

CREATE TABLE Item (
    ItemID INT            IDENTITY (1, 1) PRIMARY KEY,
    Price  DECIMAL (7, 2) NOT NULL CHECK (Price >= 0.00)
);

CREATE TABLE Discount (
    DiscountID INT            IDENTITY (1, 1) PRIMARY KEY,
    StartDate  DATETIME2      NOT NULL,
    EndDate    DATETIME2      NOT NULL,
    Amount     DECIMAL (7, 2) NOT NULL,
    CONSTRAINT CHECK_DATE CHECK (EndDate >= StartDate)
);

-- Creating stock request, internal stock request, external stock request and stock request content tables with relationships
CREATE TABLE StockRequest (
    RequestID     INT          IDENTITY (1, 1) PRIMARY KEY,
    Status        VARCHAR (20) NOT NULL,
    DateCreated   DATETIME2    NOT NULL,
    DateDismissed DATETIME2    NULL,
    CONSTRAINT CHECK_DISMISSED CHECK (DateDismissed IS NULL
                                      OR DateDismissed >= DateCreated)
);

CREATE TABLE InternalStockRequest (
    RequestID   INT NOT NULL,
    Source      INT NOT NULL,
    Destination INT NOT NULL,
    CONSTRAINT PK_InternalStockRequest PRIMARY KEY (RequestID),
    CONSTRAINT FK_InternalStockRequest_StockRequest FOREIGN KEY (RequestID) REFERENCES StockRequest (RequestID),
    CONSTRAINT FK_InternalStockRequest_FromWarehouse FOREIGN KEY (Source) REFERENCES Warehouse (WarehouseID),
    CONSTRAINT FK_InternalStockRequest_ToBranch FOREIGN KEY (Destination) REFERENCES Branch (BranchID)
);

CREATE TABLE ExternalStockRequest (
    RequestID   INT NOT NULL,
    Source      INT NOT NULL,
    Destination INT NOT NULL,
    CONSTRAINT PK_ExternalStockRequest PRIMARY KEY (RequestID),
    CONSTRAINT FK_ExternalStockRequest_StockRequest FOREIGN KEY (RequestID) REFERENCES StockRequest (RequestID),
    CONSTRAINT FK_ExternalStockRequest_Supplier FOREIGN KEY (Source) REFERENCES Supplier (SupplierID),
    CONSTRAINT FK_ExternalStockRequest_ToWarehouse FOREIGN KEY (Destination) REFERENCES Warehouse (WarehouseID)
);

-- Creating tables for the relationships between pretty much all entities in the database
-- Act 1: Creating tables for the relationships of warehouse, branch, supplier and stock request entities
CREATE TABLE WarehouseHas (
    WarehouseID INT NOT NULL,
    ItemID      INT NOT NULL,
    Quantity    INT NOT NULL CHECK (Quantity >= 0),
    CONSTRAINT PK_WarehouseHas PRIMARY KEY (WarehouseID, ItemID),
    CONSTRAINT FK_WarehouseHas_Warehouse FOREIGN KEY (WarehouseID) REFERENCES Warehouse (WarehouseID),
    CONSTRAINT FK_WarehouseHas_Item FOREIGN KEY (ItemID) REFERENCES Item (ItemID)
);

CREATE TABLE BranchHas (
    BranchID INT NOT NULL,
    ItemID   INT NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity >= 0),
    CONSTRAINT PK_BranchHas PRIMARY KEY (BranchID, ItemID),
    CONSTRAINT FK_BranchHas_Branch FOREIGN KEY (BranchID) REFERENCES Branch (BranchID),
    CONSTRAINT FK_BranchHas_Item FOREIGN KEY (ItemID) REFERENCES Item (ItemID)
);

CREATE TABLE SupplierSupplies (
    SupplierID INT NOT NULL,
    ItemID     INT NOT NULL,
    CONSTRAINT PK_SupplierSupplies PRIMARY KEY (SupplierID, ItemID),
    CONSTRAINT FK_SupplierSupplies_Supplier FOREIGN KEY (SupplierID) REFERENCES Supplier (SupplierID),
    CONSTRAINT FK_SupplierSupplies_Item FOREIGN KEY (ItemID) REFERENCES Item (ItemID)
);

CREATE TABLE RequestContains (
    RequestID INT NOT NULL,
    ItemID    INT NOT NULL,
    Amount    INT NOT NULL CHECK (Amount > 0),
    CONSTRAINT PK_RequestContains PRIMARY KEY (RequestID, ItemID),
    CONSTRAINT FK_RequestContains_StockRequest FOREIGN KEY (RequestID) REFERENCES StockRequest (RequestID),
    CONSTRAINT FK_RequestContains_Item FOREIGN KEY (ItemID) REFERENCES Item (ItemID)
);

-- Act 2: Creating tables for the relationships of item, discount and receipt entities
CREATE TABLE DiscountValidIn (
    DiscountID INT NOT NULL,
    BranchID   INT NOT NULL,
    CONSTRAINT PK_DiscountValidIn PRIMARY KEY (DiscountID, BranchID),
    CONSTRAINT FK_DiscountValidIn_Discount FOREIGN KEY (DiscountID) REFERENCES Discount (DiscountID),
    CONSTRAINT FK_DiscountValidIn_Branch FOREIGN KEY (BranchID) REFERENCES Branch (BranchID)
);

CREATE TABLE DiscountAffects (
    DiscountID INT NOT NULL,
    ItemID     INT NOT NULL,
    CONSTRAINT PK_DiscountAffects PRIMARY KEY (DiscountID, ItemID),
    CONSTRAINT FK_DiscountAffects_Discount FOREIGN KEY (DiscountID) REFERENCES Discount (DiscountID),
    CONSTRAINT FK_DiscountAffects_Item FOREIGN KEY (ItemID) REFERENCES Item (ItemID)
);

CREATE TABLE DiscountUsedIn (
    DiscountID INT NOT NULL,
    ReceiptID  INT NOT NULL,
    CONSTRAINT PK_DiscountUsedIn PRIMARY KEY (DiscountID, ReceiptID),
    CONSTRAINT FK_DiscountUsedIn_Discount FOREIGN KEY (DiscountID) REFERENCES Discount (DiscountID),
    CONSTRAINT FK_DiscountUsedIn_Receipt FOREIGN KEY (ReceiptID) REFERENCES Receipt (ReceiptID)
);

CREATE TABLE ReceiptHas (
    ReceiptID INT NOT NULL,
    ItemID    INT NOT NULL,
    Quantity  INT NOT NULL CHECK (Quantity > 0),
    CONSTRAINT PK_ReceiptHas PRIMARY KEY (ReceiptID, ItemID),
    CONSTRAINT FK_ReceiptHas_Receipt FOREIGN KEY (ReceiptID) REFERENCES Receipt (ReceiptID),
    CONSTRAINT FK_ReceiptHas_Item FOREIGN KEY (ItemID) REFERENCES Item (ItemID)
);

CREATE TABLE SourcedFrom (
    BranchID  INT NOT NULL,
    ReceiptID INT NOT NULL,
    CONSTRAINT PK_SourcedFrom PRIMARY KEY (BranchID, ReceiptID),
    CONSTRAINT FK_SourcedFrom_Branch FOREIGN KEY (BranchID) REFERENCES Branch (BranchID),
    CONSTRAINT FK_SourcedFrom_Receipt FOREIGN KEY (ReceiptID) REFERENCES Receipt (ReceiptID)
);