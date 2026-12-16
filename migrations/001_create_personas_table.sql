-- Migracion inicial basada en WedPersonas/Models/PersonaModel.cs
-- Motor objetivo: Microsoft SQL Server (T-SQL)

IF OBJECT_ID(N'dbo.personas', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.personas
    (
        id BIGINT IDENTITY(1,1) NOT NULL,
        nombre NVARCHAR(250) NOT NULL,
        telefono NVARCHAR(50) NULL,
        CONSTRAINT PK_personas PRIMARY KEY CLUSTERED (id ASC)
    );
END;
GO
