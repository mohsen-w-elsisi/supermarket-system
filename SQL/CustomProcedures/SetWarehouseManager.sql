CREATE PROCEDURE dbo.SetWarehouseManager(@warehouseID INT, @managerID INT)
AS
BEGIN
    UPDATE Branch
    SET ManagerID = @managerID
    WHERE WarehouseID = @warehouseID;
END;
