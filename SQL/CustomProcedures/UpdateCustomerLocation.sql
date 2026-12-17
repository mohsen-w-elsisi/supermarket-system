CREATE PROCEDURE dbo.UpdateCustomerLocation(@customerID INT, @newLocation VARCHAR(50))
AS
BEGIN
    UPDATE Customer c
    SET Location = @newLocation
    WHERE c.CustomerID = @customerID
END;
