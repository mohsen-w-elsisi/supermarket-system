CREATE PROCEDURE dbo.AddSupplier(@name VARCHAR(50))
AS
BEGIN
    INSERT INTO Supplier(Name)
    VALUES (@name);
END;
