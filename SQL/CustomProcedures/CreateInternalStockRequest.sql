CREATE PROCEDURE dbo.CreateInternalStockRequest(@destination INT, @id INT)
AS
BEGIN
    INSERT INTO StockRequest (RequestID, Status, DateCreated)
    VALUES (@id, 'Unassigned', DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), DAY(GETDATE())));

    INSERT INTO InternalStockRequest (RequestId, Destination)
    VALUES (@id, @destination);
END;
