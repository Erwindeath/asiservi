# CREAR BASE DE DATOS ControlTemperaturas;

CREATE TABLE FormularioControl (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Destino NVARCHAR(200) NOT NULL,
    FechaDescongelacion DATE NOT NULL,
    FechaProduccion DATE NOT NULL,
    RealizadoPor NVARCHAR(100),
    RevisadoPor NVARCHAR(100),
    FechaCreacion DATETIME DEFAULT GETDATE(),
    FechaActualizacion DATETIME DEFAULT GETDATE()
);


CREATE TABLE RegistroProducto (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FormularioId INT NOT NULL,
    NumeroCoche INT NOT NULL,
    CodigoProducto NVARCHAR(50) NOT NULL,
    HoraInicioDescongelado TIME NOT NULL,
    TemperaturaProducto DECIMAL(5,2) NOT NULL,
    TemperaturaDuranteProceso DECIMAL(5,2) NOT NULL
    HoraInicioConsumo TIME,
    HoraFinalConsumo TIME,
    Observaciones NVARCHAR(500),
    FechaCreacion DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_Registro_Formulario FOREIGN KEY (FormularioId) 
        REFERENCES FormularioControl(Id) ON DELETE CASCADE
);



CREATE INDEX IX_RegistroProducto_FormularioId ON RegistroProducto(FormularioId);
CREATE INDEX IX_FormularioControl_FechaProduccion ON FormularioControl(FechaProduccion);



CREATE VIEW VW_FormularioCompleto AS
SELECT 
    f.Id AS FormularioId,
    f.Destino,
    f.FechaDescongelacion,
    f.FechaProduccion,
    f.RealizadoPor,
    f.RevisadoPor,
    f.FechaCreacion AS FormularioFechaCreacion,
    r.Id AS RegistroId,
    r.NumeroCoche,
    r.CodigoProducto,
    r.HoraInicioDescongelado,
    r.TemperaturaProducto,
    r.TemperaturaDuranteProceso,
    r.HoraInicioConsumo,
    r.HoraFinalConsumo,
    r.Observaciones
FROM FormularioControl f
LEFT JOIN RegistroProducto r ON f.Id = r.FormularioId;

CREATE PROCEDURE SP_ObtenerFormularios
    @FechaInicio DATE = NULL,
    @FechaFin DATE = NULL,
    @Destino NVARCHAR(200) = NULL
AS
BEGIN
    SELECT 
        f.Id,
        f.Destino,
        f.FechaDescongelacion,
        f.FechaProduccion,
        f.RealizadoPor,
        f.RevisadoPor,
        COUNT(r.Id) AS TotalRegistros
    FROM FormularioControl f
    LEFT JOIN RegistroProducto r ON f.Id = r.FormularioId
    WHERE 
        (@FechaInicio IS NULL OR f.FechaProduccion >= @FechaInicio)
        AND (@FechaFin IS NULL OR f.FechaProduccion <= @FechaFin)
        AND (@Destino IS NULL OR f.Destino LIKE '%' + @Destino + '%')
    GROUP BY f.Id, f.Destino, f.FechaDescongelacion, f.FechaProduccion, 
             f.RealizadoPor, f.RevisadoPor
    ORDER BY f.FechaProduccion DESC;
END;


CREATE PROCEDURE SP_ObtenerFormularioDetalle
    @FormularioId INT
AS
BEGIN
    SELECT * FROM FormularioControl WHERE Id = @FormularioId;
    
    SELECT * FROM RegistroProducto 
    WHERE FormularioId = @FormularioId
    ORDER BY NumeroCoche;
END;