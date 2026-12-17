CREATE PROCEDURE dbo.RemoveSupplier(@supplierID INT)
AS
BEGIN
    UPDATE Supplier
    SET IsDeleted = 1
    WHERE SupplierID = @supplierID
END;
