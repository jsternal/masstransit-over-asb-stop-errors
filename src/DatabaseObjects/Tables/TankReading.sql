CREATE TABLE dbo.TankReading
(
    TankReadingId   BIGINT IDENTITY(1,1) NOT NULL,
    TankId          INT                  NOT NULL,
    LevelLitres     DECIMAL(10,2)        NOT NULL,
    TakenUtc        DATETIME2            NOT NULL,
    TakenBy         NVARCHAR(100)        NOT NULL,
    CONSTRAINT PK_TankReading PRIMARY KEY CLUSTERED (TankReadingId),
    CONSTRAINT FK_TankReading_Tank FOREIGN KEY (TankId) REFERENCES dbo.Tank (TankId)
);
GO

CREATE INDEX IX_TankReading_TankId_TakenUtc ON dbo.TankReading (TankId, TakenUtc DESC);
GO
