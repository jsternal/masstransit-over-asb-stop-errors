CREATE OR ALTER PROCEDURE dbo.Tank_Get
    @TankId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  t.TankId,
            t.SerialNumber,
            t.CapacityLitres,
            t.SiteId,
            t.CreatedUtc
    FROM    dbo.Tank t
    WHERE   t.TankId = @TankId;
END
GO
