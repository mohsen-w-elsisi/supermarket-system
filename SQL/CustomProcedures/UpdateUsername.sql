CREATE PROCEDURE dbo.UpdateUsername(@userID INT, @newUsername VARCHAR(50))
AS
BEGIN
    UPDATE Users
    SET UserName = @newUsername
    WHERE UserID = @userID;
END;
