CREATE OR ALTER PROCEDURE dbo.Tank_Get
    @TankId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  t.TankId,
            t.SerialNumber,
            t.CapacityLitres,
            t.SiteId,
            t.CreatedUtc,
            (SELECT MAX(r.TakenUtc) FROM dbo.TankReading r WHERE r.TankId = t.TankId) AS LastReadingUtc
    FROM    dbo.Tank t
    WHERE   t.TankId = @TankId;
END
GO
