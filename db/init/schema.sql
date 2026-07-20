IF NOT EXISTS (SELECT 1 FROM sys.databases WHERE name = N'sampleAPI_db')
BEGIN
    CREATE DATABASE sampleAPI_db;
END
GO

USE sampleAPI_db;
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.tables t
    JOIN sys.schemas s ON t.schema_id = s.schema_id
    WHERE s.name = 'dbo' AND t.name = 'CityTemps'
)
BEGIN
    CREATE TABLE dbo.CityTemps
    (
        Id                  INT             NOT NULL PRIMARY KEY,
        CityName            NVARCHAR(200)   NOT NULL,
        TemperatureCelsius  FLOAT           NOT NULL,
        RetrievedAt         DATETIME2       NOT NULL
    );
END
GO
