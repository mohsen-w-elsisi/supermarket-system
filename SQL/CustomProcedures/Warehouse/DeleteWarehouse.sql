CREATE PROCEDURE dbo.DeleteWarehouse(@warehouse INT)
AS
BEGIN
    DELETE FROM Warehouse
    WHERE WarehouseID = @warehouse;
END;
