IF DB_ID(N'NomiinSanDB') IS NULL
    CREATE DATABASE [NomiinSanDB];
GO

USE [NomiinSanDB];
GO

IF OBJECT_ID(N'dbo.Khereglegch', N'U') IS NULL
CREATE TABLE dbo.Khereglegch (
    Kod            INT IDENTITY(1,1) PRIMARY KEY,
    Ner            NVARCHAR(50)  NOT NULL UNIQUE,
    NuutsUgHash    NVARCHAR(100) NOT NULL,   -- (PBKDF2-SHA256)
    Davs           NVARCHAR(50)  NOT NULL,   --(salt)
    BurtgesenOgnoo DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

SELECT Kod, Ner, BurtgesenOgnoo FROM dbo.Khereglegch;
