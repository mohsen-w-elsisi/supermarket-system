CREATE PROCEDURE dbo.DeleteCustomer(@customerID INT)
AS
BEGIN
    UPDATE Customer c
    SET IsDeleted = 1
    WHERE c.CustomerID = @customerID
END;
