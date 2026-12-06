CREATE TABLE dbo.Tank
(
    TankId          INT IDENTITY(1,1) NOT NULL,
    SerialNumber    NVARCHAR(50)      NOT NULL,
    CapacityLitres  DECIMAL(10,2)     NOT NULL,
    SiteId          INT               NOT NULL,
    Notes           NVARCHAR(400)     NULL,
    CreatedUtc      DATETIME2         NOT NULL CONSTRAINT DF_Tank_CreatedUtc DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT PK_Tank PRIMARY KEY CLUSTERED (TankId)
);
GO

CREATE UNIQUE INDEX UX_Tank_SerialNumber ON dbo.Tank (SerialNumber);
GO
