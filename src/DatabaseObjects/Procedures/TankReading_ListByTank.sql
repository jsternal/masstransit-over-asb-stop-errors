CREATE OR ALTER PROCEDURE dbo.TankReading_ListByTank
    @TankId INT,
    @Take   INT = 50
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (@Take)
            r.TankReadingId,
            r.TankId,
            r.LevelLitres,
            r.TakenUtc,
            r.TakenBy
    FROM    dbo.TankReading r
    WHERE   r.TankId = @TankId
    ORDER BY r.TakenUtc DESC;
END
GO
