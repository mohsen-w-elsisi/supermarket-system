CREATE PROCEDURE dbo.CreateWarehouse(@location NVARCHAR (100))
AS
BEGIN
    INSERT INTO Warehouse (Location, IsDeleted)
    VALUES (@location, 0);
END;
