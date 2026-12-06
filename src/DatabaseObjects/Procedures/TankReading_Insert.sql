CREATE OR ALTER PROCEDURE dbo.TankReading_Insert
    @TankId      INT,
    @LevelLitres DECIMAL(10,2),
    @TakenUtc    DATETIME2,
    @TakenBy     NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.TankReading (TankId, LevelLitres, TakenUtc, TakenBy)
    VALUES (@TankId, @LevelLitres, @TakenUtc, @TakenBy);

    SELECT CAST(SCOPE_IDENTITY() AS BIGINT) AS TankReadingId;
END
GO
