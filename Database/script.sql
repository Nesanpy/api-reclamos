IF DB_ID(N'ReclamosDB') IS NULL
    CREATE DATABASE ReclamosDB;
GO

USE ReclamosDB;
GO

IF OBJECT_ID(N'dbo.CategoriasReclamos', N'U') IS NULL
    CREATE TABLE dbo.CategoriasReclamos (
        CategoriaID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Nombre      NVARCHAR(100) NOT NULL,
        Descripcion NVARCHAR(100) NULL,
        Estado      BIT           NOT NULL DEFAULT 1
    );
GO

IF OBJECT_ID(N'dbo.EstadosReclamos', N'U') IS NULL
    CREATE TABLE dbo.EstadosReclamos (
        EstadoID    INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Descripcion NVARCHAR(100) NOT NULL
    );
GO

IF OBJECT_ID(N'dbo.Reclamos', N'U') IS NULL
    CREATE TABLE dbo.Reclamos (
        ReclamoID         INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        NumeroReclamo     NVARCHAR(30)  NOT NULL,
        NombreSolicitante NVARCHAR(150) NOT NULL,
        Documento         NVARCHAR(30)  NOT NULL,
        Asunto            NVARCHAR(150) NOT NULL,
        CategoriaID       INT           NOT NULL,
        Descripcion       NVARCHAR(MAX) NOT NULL,
        EstadoID          INT           NOT NULL,
        FechaRegistro     DATETIME      NOT NULL DEFAULT GETDATE(),
        CONSTRAINT UQ_Reclamos_NumeroReclamo UNIQUE (NumeroReclamo),
        CONSTRAINT FK_Reclamos_CategoriasReclamos FOREIGN KEY (CategoriaID) REFERENCES dbo.CategoriasReclamos (CategoriaID),
        CONSTRAINT FK_Reclamos_EstadosReclamos FOREIGN KEY (EstadoID) REFERENCES dbo.EstadosReclamos (EstadoID)
    );
GO

IF NOT EXISTS (SELECT 1 FROM dbo.EstadosReclamos)
    INSERT INTO dbo.EstadosReclamos (Descripcion) VALUES
        (N'Pendiente'),
        (N'En proceso'),
        (N'Resuelto'),
        (N'Rechazado');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.CategoriasReclamos)
    INSERT INTO dbo.CategoriasReclamos (Nombre, Descripcion, Estado) VALUES
        (N'Servicio al cliente', N'Atención y trato recibido', 1),
        (N'Facturación', N'Cobros y facturas', 1),
        (N'Soporte técnico', N'Fallas del servicio', 1),
        (N'Otros', N'Categoría desactivada', 0);
GO
