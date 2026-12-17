CREATE PROCEDURE dbo.SetDefaultPaymentMethodCustomer(@customerID INT, @newDefaultPaymentMethod VARCHAR(50))
AS
BEGIN
    UPDATE Customer c
    SET PaymentMethodID = @newDefaultPaymentMethod
    WHERE c.CustomerID = @customerID
END;
