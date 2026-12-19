CREATE PROCEDURE dbo.CreateBranch(@location VARCHAR (50))
AS
BEGIN
    INSERT INTO Branch (Location, IsDeleted)
    VALUES (@location, 0);
END;
