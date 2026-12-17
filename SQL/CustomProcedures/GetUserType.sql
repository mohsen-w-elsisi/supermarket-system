CREATE FUNCTION dbo.GetUserType (@username VARCHAR(50))
RETURNS VARCHAR(50)
AS BEGIN
    DECLARE @userType VARCHAR(20);
    SELECT @userType = UserType
    FROM dbo.Users
    WHERE UserName = @username;
    RETURN @userType;
END;
