CREATE PROCEDURE dbo.FulfillInternalStockRequest(@requestID INT, @warehouse INT)
AS
BEGIN
    UPDATE StockRequest
    SET Status = 'completed', DateDismissed = GETDATE()
    WHERE RequestID = @requestID;
END;
