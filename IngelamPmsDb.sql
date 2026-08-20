CREATE DATABASE IngelamPmsDb; /* Name database */
GO

USE IngelamPmsDb;  /* Usamos la DB Creada*/
GO

 /* Creación de tablas */
CREATE TABLE RecibosMateriaPrima  /* Primer entidad */
(
    Id INT IDENTITY(1,1) NOT NULL,
    Proveedor NVARCHAR(150) NOT NULL,
    MateriaPrima NVARCHAR(150) NOT NULL,
    PlacaVehiculo NVARCHAR(20) NOT NULL,
    Cantidad DECIMAL(18,2) NOT NULL,
    FechaRecepcion DATETIME2 NOT NULL 
        CONSTRAINT DF_RecibosMateriaPrima_FechaRecepcion 
        DEFAULT GETDATE(),
    Estado INT NOT NULL 
        CONSTRAINT DF_RecibosMateriaPrima_Estado 
        DEFAULT 0,

    CONSTRAINT PK_RecibosMateriaPrima 
        PRIMARY KEY (Id),

    CONSTRAINT CK_RecibosMateriaPrima_Cantidad
        CHECK (Cantidad > 0),

    CONSTRAINT CK_RecibosMateriaPrima_Estado  /* Solo puede recibir alguno de esos valores. */
        CHECK (Estado IN (0, 1, 2))
);
GO

CREATE TABLE LotesInspeccion  /* Segunda entidad */
(
    Id INT IDENTITY(1,1) NOT NULL,
    ReciboId INT NOT NULL,
    Estado INT NOT NULL 
        CONSTRAINT DF_LotesInspeccion_Estado 
        DEFAULT 0,
    FechaCreacion DATETIME2 NOT NULL 
        CONSTRAINT DF_LotesInspeccion_FechaCreacion 
        DEFAULT GETDATE(),

    CONSTRAINT PK_LotesInspeccion 
        PRIMARY KEY (Id),

    CONSTRAINT FK_LotesInspeccion_RecibosMateriaPrima  /* Foranea al ReciboMateriaPrima */
        FOREIGN KEY (ReciboId)
        REFERENCES RecibosMateriaPrima(Id),

    CONSTRAINT UQ_LotesInspeccion_ReciboId
        UNIQUE (ReciboId),

    CONSTRAINT CK_LotesInspeccion_Estado  /* Estados solo reciben alguno de estos valores */
        CHECK (Estado IN (0, 1, 2))
);
GO

CREATE TABLE Muestreos  /* Última entidad */
(
    Id INT IDENTITY(1,1) NOT NULL,
    LoteInspeccionId INT NOT NULL,
    Descripcion NVARCHAR(1000) NOT NULL,

    CONSTRAINT PK_Muestreos
        PRIMARY KEY (Id),

    CONSTRAINT FK_Muestreos_LotesInspeccion  /* Foranea al lote de inspección */
        FOREIGN KEY (LoteInspeccionId)
        REFERENCES LotesInspeccion(Id),

    CONSTRAINT UQ_Muestreos_LoteInspeccionId
        UNIQUE (LoteInspeccionId)
);
GO

/* INICIO: Consulta para obtener los datos de un recibo, su lote de inspección y el muestreo asociado */
SELECT
    R.Id AS ReciboId,
    R.Proveedor,
    R.MateriaPrima,
    R.PlacaVehiculo,
    R.Cantidad,
    R.FechaRecepcion,
    R.Estado AS EstadoRecibo,

    L.Id AS LoteInspeccionId,
    L.Estado AS EstadoLote,
    L.FechaCreacion AS FechaCreacionLote,

    M.Id AS MuestreoId,
    M.Descripcion AS DescripcionMuestreo

FROM RecibosMateriaPrima R

LEFT JOIN LotesInspeccion L
    ON L.ReciboId = R.Id

LEFT JOIN Muestreos M
    ON M.LoteInspeccionId = L.Id

WHERE R.Id = 1;
/* FIN: Consulta para obtener los datos de un recibo, su lote de inspección y el muestreo asociado */

/* INICIO: CAMBIO EN REQUERIMIENTO DE MUESTREOS, MODIFICACIÓN DE TABLA */
/* Eliminamos el unique primero */
ALTER TABLE Muestreos
DROP CONSTRAINT UQ_Muestreos_LoteInspeccionId;
GO

-- Luego creamos el indice, al ser varios muestreos
CREATE INDEX IX_Muestreos_LoteInspeccionId
ON Muestreos (LoteInspeccionId);
GO
/* FIN: CAMBIO EN REQUERIMIENTO DE MUESTREOS, MODIFICACIÓN DE TABLA */
