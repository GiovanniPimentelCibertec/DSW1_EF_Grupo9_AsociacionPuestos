USE master
GO

IF DB_ID('BDASOCIACION2026') IS NOT NULL
BEGIN
    ALTER DATABASE BDASOCIACION2026 SET SINGLE_USER WITH ROLLBACK IMMEDIATE
    DROP DATABASE BDASOCIACION2026
END
GO

CREATE DATABASE BDASOCIACION2026
GO

USE BDASOCIACION2026
GO

-- Tablas

CREATE TABLE dbo.Usuario
(
    IdUsuario INT IDENTITY(1,1) PRIMARY KEY,
    Login     VARCHAR(30)  NOT NULL UNIQUE,
    Clave     VARBINARY(32) NOT NULL,
    Nombre    VARCHAR(80)  NOT NULL,
    Perfil    VARCHAR(20)  NOT NULL CHECK (Perfil IN ('Administrador', 'Cajero')),
    Activo    BIT NOT NULL DEFAULT 1
)
GO

CREATE TABLE dbo.Socio
(
    IdSocio   INT IDENTITY(1,1) PRIMARY KEY,
    Dni       CHAR(8)      NOT NULL UNIQUE,
    Nombres   VARCHAR(60)  NOT NULL,
    Apellidos VARCHAR(60)  NOT NULL,
    Telefono  VARCHAR(15)  NULL,
    Direccion VARCHAR(120) NULL,
    Activo    BIT NOT NULL DEFAULT 1
)
GO

-- Si IdSocio es NULL el puesto es de la asociación
CREATE TABLE dbo.Puesto
(
    IdPuesto  INT IDENTITY(1,1) PRIMARY KEY,
    Codigo    VARCHAR(10)  NOT NULL UNIQUE,
    Ubicacion VARCHAR(80)  NOT NULL,
    Giro      VARCHAR(60)  NOT NULL,
    IdSocio   INT NULL REFERENCES dbo.Socio(IdSocio),
    Activo    BIT NOT NULL DEFAULT 1
)
GO

CREATE TABLE dbo.Concepto
(
    IdConcepto INT IDENTITY(1,1) PRIMARY KEY,
    Nombre     VARCHAR(60)   NOT NULL UNIQUE,
    Importe    DECIMAL(10,2) NOT NULL CHECK (Importe > 0),
    Activo     BIT NOT NULL DEFAULT 1
)
GO

CREATE TABLE dbo.Deuda
(
    IdDeuda      INT IDENTITY(1,1) PRIMARY KEY,
    IdPuesto     INT NOT NULL REFERENCES dbo.Puesto(IdPuesto),
    IdConcepto   INT NOT NULL REFERENCES dbo.Concepto(IdConcepto),
    Periodo      CHAR(7)       NOT NULL,
    Importe      DECIMAL(10,2) NOT NULL CHECK (Importe > 0),
    FechaEmision DATETIME NOT NULL DEFAULT GETDATE(),
    Estado       VARCHAR(10)   NOT NULL DEFAULT 'Pendiente' CHECK (Estado IN ('Pendiente', 'Pagado')),
    CONSTRAINT UQ_Deuda UNIQUE (IdPuesto, IdConcepto, Periodo)
)
GO

CREATE TABLE dbo.Pago
(
    IdPago    INT IDENTITY(1,1) PRIMARY KEY,
    Fecha     DATETIME NOT NULL DEFAULT GETDATE(),
    IdUsuario INT NOT NULL REFERENCES dbo.Usuario(IdUsuario),
    Total     DECIMAL(10,2) NOT NULL
)
GO

-- El UNIQUE en IdDeuda impide pagar dos veces el mismo ítem
CREATE TABLE dbo.PagoDetalle
(
    IdPagoDetalle INT IDENTITY(1,1) PRIMARY KEY,
    IdPago        INT NOT NULL REFERENCES dbo.Pago(IdPago),
    IdDeuda       INT NOT NULL UNIQUE REFERENCES dbo.Deuda(IdDeuda),
    Importe       DECIMAL(10,2) NOT NULL
)
GO

-- Usuarios

CREATE PROCEDURE dbo.usp_ValidarUsuario
    @Login VARCHAR(30),
    @Clave VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON
    SELECT IdUsuario, Login, Nombre, Perfil
    FROM dbo.Usuario
    WHERE Login = @Login
      AND Clave = HASHBYTES('SHA2_256', @Clave)
      AND Activo = 1
END
GO

-- Socios

CREATE PROCEDURE dbo.usp_ListarSocios
    @Filtro VARCHAR(60) = ''
AS
BEGIN
    SET NOCOUNT ON
    SELECT s.IdSocio, s.Dni, s.Nombres, s.Apellidos, s.Telefono, s.Direccion, s.Activo,
           (SELECT COUNT(*) FROM dbo.Puesto p WHERE p.IdSocio = s.IdSocio) AS CantidadPuestos
    FROM dbo.Socio s
    WHERE @Filtro = ''
       OR s.Dni LIKE @Filtro + '%'
       OR s.Nombres LIKE '%' + @Filtro + '%'
       OR s.Apellidos LIKE '%' + @Filtro + '%'
    ORDER BY s.Apellidos, s.Nombres
END
GO

CREATE PROCEDURE dbo.usp_ObtenerSocio
    @IdSocio INT
AS
BEGIN
    SET NOCOUNT ON
    SELECT s.IdSocio, s.Dni, s.Nombres, s.Apellidos, s.Telefono, s.Direccion, s.Activo,
           (SELECT COUNT(*) FROM dbo.Puesto p WHERE p.IdSocio = s.IdSocio) AS CantidadPuestos
    FROM dbo.Socio s
    WHERE s.IdSocio = @IdSocio
END
GO

CREATE PROCEDURE dbo.usp_RegistrarSocio
    @Dni       CHAR(8),
    @Nombres   VARCHAR(60),
    @Apellidos VARCHAR(60),
    @Telefono  VARCHAR(15),
    @Direccion VARCHAR(120)
AS
BEGIN
    SET NOCOUNT ON
    IF EXISTS (SELECT 1 FROM dbo.Socio WHERE Dni = @Dni)
    BEGIN
        SELECT -1
        RETURN
    END
    INSERT INTO dbo.Socio (Dni, Nombres, Apellidos, Telefono, Direccion)
    VALUES (@Dni, @Nombres, @Apellidos, @Telefono, @Direccion)
    SELECT CAST(SCOPE_IDENTITY() AS INT)
END
GO

CREATE PROCEDURE dbo.usp_ActualizarSocio
    @IdSocio   INT,
    @Dni       CHAR(8),
    @Nombres   VARCHAR(60),
    @Apellidos VARCHAR(60),
    @Telefono  VARCHAR(15),
    @Direccion VARCHAR(120),
    @Activo    BIT
AS
BEGIN
    SET NOCOUNT ON
    IF EXISTS (SELECT 1 FROM dbo.Socio WHERE Dni = @Dni AND IdSocio <> @IdSocio)
    BEGIN
        SELECT -1
        RETURN
    END
    UPDATE dbo.Socio
    SET Dni = @Dni, Nombres = @Nombres, Apellidos = @Apellidos,
        Telefono = @Telefono, Direccion = @Direccion, Activo = @Activo
    WHERE IdSocio = @IdSocio
    SELECT @@ROWCOUNT
END
GO

-- Puestos

CREATE PROCEDURE dbo.usp_ListarPuestos
    @Filtro VARCHAR(60) = ''
AS
BEGIN
    SET NOCOUNT ON
    SELECT p.IdPuesto, p.Codigo, p.Ubicacion, p.Giro, p.IdSocio, p.Activo,
           ISNULL(s.Apellidos + ', ' + s.Nombres, 'Asociación') AS Propietario
    FROM dbo.Puesto p
    LEFT JOIN dbo.Socio s ON s.IdSocio = p.IdSocio
    WHERE @Filtro = ''
       OR p.Codigo LIKE @Filtro + '%'
       OR p.Giro LIKE '%' + @Filtro + '%'
       OR s.Apellidos LIKE '%' + @Filtro + '%'
       OR s.Nombres LIKE '%' + @Filtro + '%'
    ORDER BY p.Codigo
END
GO

CREATE PROCEDURE dbo.usp_ListarPuestosPorSocio
    @IdSocio INT
AS
BEGIN
    SET NOCOUNT ON
    SELECT p.IdPuesto, p.Codigo, p.Ubicacion, p.Giro, p.IdSocio, p.Activo,
           s.Apellidos + ', ' + s.Nombres AS Propietario
    FROM dbo.Puesto p
    INNER JOIN dbo.Socio s ON s.IdSocio = p.IdSocio
    WHERE p.IdSocio = @IdSocio
    ORDER BY p.Codigo
END
GO

CREATE PROCEDURE dbo.usp_ObtenerPuesto
    @IdPuesto INT
AS
BEGIN
    SET NOCOUNT ON
    SELECT p.IdPuesto, p.Codigo, p.Ubicacion, p.Giro, p.IdSocio, p.Activo,
           ISNULL(s.Apellidos + ', ' + s.Nombres, 'Asociación') AS Propietario
    FROM dbo.Puesto p
    LEFT JOIN dbo.Socio s ON s.IdSocio = p.IdSocio
    WHERE p.IdPuesto = @IdPuesto
END
GO

CREATE PROCEDURE dbo.usp_RegistrarPuesto
    @Codigo    VARCHAR(10),
    @Ubicacion VARCHAR(80),
    @Giro      VARCHAR(60),
    @IdSocio   INT
AS
BEGIN
    SET NOCOUNT ON
    IF EXISTS (SELECT 1 FROM dbo.Puesto WHERE Codigo = @Codigo)
    BEGIN
        SELECT -1
        RETURN
    END
    INSERT INTO dbo.Puesto (Codigo, Ubicacion, Giro, IdSocio)
    VALUES (@Codigo, @Ubicacion, @Giro, @IdSocio)
    SELECT CAST(SCOPE_IDENTITY() AS INT)
END
GO

CREATE PROCEDURE dbo.usp_ActualizarPuesto
    @IdPuesto  INT,
    @Codigo    VARCHAR(10),
    @Ubicacion VARCHAR(80),
    @Giro      VARCHAR(60),
    @IdSocio   INT,
    @Activo    BIT
AS
BEGIN
    SET NOCOUNT ON
    IF EXISTS (SELECT 1 FROM dbo.Puesto WHERE Codigo = @Codigo AND IdPuesto <> @IdPuesto)
    BEGIN
        SELECT -1
        RETURN
    END
    UPDATE dbo.Puesto
    SET Codigo = @Codigo, Ubicacion = @Ubicacion, Giro = @Giro,
        IdSocio = @IdSocio, Activo = @Activo
    WHERE IdPuesto = @IdPuesto
    SELECT @@ROWCOUNT
END
GO

-- Conceptos de cobro

CREATE PROCEDURE dbo.usp_ListarConceptos
    @SoloActivos BIT = 0
AS
BEGIN
    SET NOCOUNT ON
    SELECT IdConcepto, Nombre, Importe, Activo
    FROM dbo.Concepto
    WHERE @SoloActivos = 0 OR Activo = 1
    ORDER BY Nombre
END
GO

CREATE PROCEDURE dbo.usp_ObtenerConcepto
    @IdConcepto INT
AS
BEGIN
    SET NOCOUNT ON
    SELECT IdConcepto, Nombre, Importe, Activo
    FROM dbo.Concepto
    WHERE IdConcepto = @IdConcepto
END
GO

CREATE PROCEDURE dbo.usp_RegistrarConcepto
    @Nombre  VARCHAR(60),
    @Importe DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON
    IF EXISTS (SELECT 1 FROM dbo.Concepto WHERE Nombre = @Nombre)
    BEGIN
        SELECT -1
        RETURN
    END
    INSERT INTO dbo.Concepto (Nombre, Importe) VALUES (@Nombre, @Importe)
    SELECT CAST(SCOPE_IDENTITY() AS INT)
END
GO

CREATE PROCEDURE dbo.usp_ActualizarConcepto
    @IdConcepto INT,
    @Nombre     VARCHAR(60),
    @Importe    DECIMAL(10,2),
    @Activo     BIT
AS
BEGIN
    SET NOCOUNT ON
    IF EXISTS (SELECT 1 FROM dbo.Concepto WHERE Nombre = @Nombre AND IdConcepto <> @IdConcepto)
    BEGIN
        SELECT -1
        RETURN
    END
    UPDATE dbo.Concepto
    SET Nombre = @Nombre, Importe = @Importe, Activo = @Activo
    WHERE IdConcepto = @IdConcepto
    SELECT @@ROWCOUNT
END
GO

-- Deudas
-- Recibe los ids separados por comas. Crea un ítem por cada puesto y concepto.
-- Si ya existe la deuda de ese puesto, concepto y periodo, la salta.

CREATE PROCEDURE dbo.usp_GenerarDeudas
    @IdsPuestos   VARCHAR(MAX),
    @IdsConceptos VARCHAR(MAX),
    @Periodo      CHAR(7)
AS
BEGIN
    SET NOCOUNT ON
    BEGIN TRY
        BEGIN TRAN
        INSERT INTO dbo.Deuda (IdPuesto, IdConcepto, Periodo, Importe)
        SELECT p.IdPuesto, c.IdConcepto, @Periodo, c.Importe
        FROM dbo.Puesto p
        CROSS JOIN dbo.Concepto c
        WHERE p.IdPuesto IN (SELECT CAST(value AS INT) FROM STRING_SPLIT(@IdsPuestos, ','))
          AND c.IdConcepto IN (SELECT CAST(value AS INT) FROM STRING_SPLIT(@IdsConceptos, ','))
          AND p.Activo = 1
          AND c.Activo = 1
          AND NOT EXISTS (SELECT 1 FROM dbo.Deuda d WITH (UPDLOCK, HOLDLOCK)
                          WHERE d.IdPuesto = p.IdPuesto
                            AND d.IdConcepto = c.IdConcepto
                            AND d.Periodo = @Periodo)
        DECLARE @Filas INT = @@ROWCOUNT
        COMMIT
        SELECT @Filas
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW
    END CATCH
END
GO

CREATE PROCEDURE dbo.usp_ListarDeudas
    @Estado  VARCHAR(10) = '',
    @Periodo VARCHAR(7)  = '',
    @Filtro  VARCHAR(60) = ''
AS
BEGIN
    SET NOCOUNT ON
    SELECT d.IdDeuda, d.IdPuesto, p.Codigo AS CodigoPuesto,
           ISNULL(s.Apellidos + ', ' + s.Nombres, 'Asociación') AS Propietario,
           c.Nombre AS Concepto, d.Periodo, d.Importe, d.FechaEmision, d.Estado
    FROM dbo.Deuda d
    INNER JOIN dbo.Puesto p   ON p.IdPuesto = d.IdPuesto
    INNER JOIN dbo.Concepto c ON c.IdConcepto = d.IdConcepto
    LEFT JOIN dbo.Socio s     ON s.IdSocio = p.IdSocio
    WHERE (@Estado = '' OR d.Estado = @Estado)
      AND (@Periodo = '' OR d.Periodo = @Periodo)
      AND (@Filtro = ''
           OR p.Codigo LIKE @Filtro + '%'
           OR s.Apellidos LIKE '%' + @Filtro + '%'
           OR s.Nombres LIKE '%' + @Filtro + '%')
    ORDER BY d.Periodo DESC, p.Codigo, c.Nombre
END
GO

CREATE PROCEDURE dbo.usp_ObtenerDeuda
    @IdDeuda INT
AS
BEGIN
    SET NOCOUNT ON
    SELECT d.IdDeuda, d.IdPuesto, p.Codigo AS CodigoPuesto,
           ISNULL(s.Apellidos + ', ' + s.Nombres, 'Asociación') AS Propietario,
           c.Nombre AS Concepto, d.Periodo, d.Importe, d.FechaEmision, d.Estado
    FROM dbo.Deuda d
    INNER JOIN dbo.Puesto p   ON p.IdPuesto = d.IdPuesto
    INNER JOIN dbo.Concepto c ON c.IdConcepto = d.IdConcepto
    LEFT JOIN dbo.Socio s     ON s.IdSocio = p.IdSocio
    WHERE d.IdDeuda = @IdDeuda
END
GO

CREATE PROCEDURE dbo.usp_DeudasPendientesPorPuesto
    @IdPuesto INT
AS
BEGIN
    SET NOCOUNT ON
    SELECT d.IdDeuda, d.IdPuesto, p.Codigo AS CodigoPuesto,
           ISNULL(s.Apellidos + ', ' + s.Nombres, 'Asociación') AS Propietario,
           c.Nombre AS Concepto, d.Periodo, d.Importe, d.FechaEmision, d.Estado
    FROM dbo.Deuda d
    INNER JOIN dbo.Puesto p   ON p.IdPuesto = d.IdPuesto
    INNER JOIN dbo.Concepto c ON c.IdConcepto = d.IdConcepto
    LEFT JOIN dbo.Socio s     ON s.IdSocio = p.IdSocio
    WHERE d.IdPuesto = @IdPuesto AND d.Estado = 'Pendiente'
    ORDER BY d.Periodo, c.Nombre
END
GO

-- Pagos
-- Todo o nada: si algún ítem no existe o ya no está pendiente se cancela el pago completo.

CREATE PROCEDURE dbo.usp_RegistrarPago
    @IdUsuario INT,
    @IdsDeudas VARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON
    DECLARE @Items TABLE (IdDeuda INT PRIMARY KEY)
    INSERT INTO @Items (IdDeuda)
    SELECT DISTINCT CAST(value AS INT) FROM STRING_SPLIT(@IdsDeudas, ',') WHERE value <> ''

    DECLARE @Cantidad INT = (SELECT COUNT(*) FROM @Items)
    IF @Cantidad = 0
    BEGIN
        SELECT -2
        RETURN
    END

    BEGIN TRY
        BEGIN TRAN

        DECLARE @Pendientes INT, @Total DECIMAL(10,2)
        SELECT @Pendientes = COUNT(*), @Total = SUM(d.Importe)
        FROM dbo.Deuda d WITH (UPDLOCK, ROWLOCK)
        INNER JOIN @Items i ON i.IdDeuda = d.IdDeuda
        WHERE d.Estado = 'Pendiente'

        IF @Pendientes <> @Cantidad
        BEGIN
            ROLLBACK
            SELECT -1
            RETURN
        END

        INSERT INTO dbo.Pago (IdUsuario, Total) VALUES (@IdUsuario, @Total)
        DECLARE @IdPago INT = SCOPE_IDENTITY()

        INSERT INTO dbo.PagoDetalle (IdPago, IdDeuda, Importe)
        SELECT @IdPago, d.IdDeuda, d.Importe
        FROM dbo.Deuda d
        INNER JOIN @Items i ON i.IdDeuda = d.IdDeuda

        UPDATE d SET Estado = 'Pagado'
        FROM dbo.Deuda d
        INNER JOIN @Items i ON i.IdDeuda = d.IdDeuda
        WHERE d.Estado = 'Pendiente'

        IF @@ROWCOUNT <> @Cantidad
        BEGIN
            ROLLBACK
            SELECT -1
            RETURN
        END

        COMMIT
        SELECT @IdPago
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        -- 2627 y 2601: el ítem ya estaba en otro pago
        IF ERROR_NUMBER() IN (2627, 2601)
        BEGIN
            SELECT -1
            RETURN
        END;
        THROW
    END CATCH
END
GO

-- Reportes

CREATE PROCEDURE dbo.usp_ReporteCaja
    @Desde DATE,
    @Hasta DATE
AS
BEGIN
    SET NOCOUNT ON
    SELECT pg.IdPago, pg.Fecha, u.Nombre AS Cajero, p.Codigo AS CodigoPuesto,
           ISNULL(s.Apellidos + ', ' + s.Nombres, 'Asociación') AS Propietario,
           c.Nombre AS Concepto, d.Periodo, pd.Importe
    FROM dbo.Pago pg
    INNER JOIN dbo.Usuario u      ON u.IdUsuario = pg.IdUsuario
    INNER JOIN dbo.PagoDetalle pd ON pd.IdPago = pg.IdPago
    INNER JOIN dbo.Deuda d        ON d.IdDeuda = pd.IdDeuda
    INNER JOIN dbo.Puesto p       ON p.IdPuesto = d.IdPuesto
    INNER JOIN dbo.Concepto c     ON c.IdConcepto = d.IdConcepto
    LEFT JOIN dbo.Socio s         ON s.IdSocio = p.IdSocio
    WHERE CAST(pg.Fecha AS DATE) BETWEEN @Desde AND @Hasta
    ORDER BY pg.Fecha, pg.IdPago, p.Codigo
END
GO

CREATE PROCEDURE dbo.usp_ReporteDeudasSocio
    @IdSocio INT
AS
BEGIN
    SET NOCOUNT ON
    SELECT d.IdDeuda, p.Codigo AS CodigoPuesto, c.Nombre AS Concepto, d.Periodo,
           d.Importe, d.Estado, pg.IdPago, pg.Fecha AS FechaPago
    FROM dbo.Deuda d
    INNER JOIN dbo.Puesto p       ON p.IdPuesto = d.IdPuesto
    INNER JOIN dbo.Concepto c     ON c.IdConcepto = d.IdConcepto
    LEFT JOIN dbo.PagoDetalle pd  ON pd.IdDeuda = d.IdDeuda
    LEFT JOIN dbo.Pago pg         ON pg.IdPago = pd.IdPago
    WHERE p.IdSocio = @IdSocio
    ORDER BY d.Estado DESC, d.Periodo, p.Codigo, c.Nombre
END
GO

-- Datos de prueba

INSERT INTO dbo.Usuario (Login, Clave, Nombre, Perfil) VALUES
('admin',  HASHBYTES('SHA2_256', 'admin123'),  'Administrador General', 'Administrador'),
('cajero', HASHBYTES('SHA2_256', 'cajero123'), 'Rosa Quispe',          'Cajero')
GO

INSERT INTO dbo.Socio (Dni, Nombres, Apellidos, Telefono, Direccion) VALUES
('41234567', 'María',  'Huamán Torres',   '987654321', 'Jr. Los Pinos 120, Lima'),
('42345678', 'José',   'Ramírez Castillo', '976543210', 'Av. Perú 845, SMP'),
('43456789', 'Lucía',  'Ñahui Mendoza',   '965432109', 'Calle Las Flores 33, Comas'),
('44567890', 'Carlos', 'Paredes Ríos',    '954321098', 'Jr. Junín 410, Lima'),
('45678901', 'Ana',    'Gutiérrez Salas', '943210987', 'Av. Naranjal 1500, Los Olivos'),
('46789012', 'Pedro',  'Chávez León',     '932109876', 'Mz. B Lt. 7, Independencia')
GO

INSERT INTO dbo.Puesto (Codigo, Ubicacion, Giro, IdSocio) VALUES
('A-01', 'Pabellón A, pasillo 1', 'Abarrotes',       1),
('A-02', 'Pabellón A, pasillo 1', 'Frutas',          1),
('A-03', 'Pabellón A, pasillo 2', 'Carnes',          2),
('B-01', 'Pabellón B, pasillo 1', 'Pescados',        3),
('B-02', 'Pabellón B, pasillo 1', 'Verduras',        4),
('B-03', 'Pabellón B, pasillo 2', 'Ropa',            5),
('C-01', 'Pabellón C, pasillo 1', 'Juguería',        6),
('C-02', 'Pabellón C, pasillo 1', 'Bazar',           2),
('ADM-01', 'Entrada principal',   'Oficina',         NULL),
('ADM-02', 'Patio de carga',      'Almacén',         NULL)
GO

INSERT INTO dbo.Concepto (Nombre, Importe) VALUES
('Mantenimiento', 80.00),
('Agua',          25.00),
('Luz',           45.00),
('Seguridad',     30.00)
GO

EXEC dbo.usp_GenerarDeudas '1,2,3,4,5,6,7,8', '1,2,3,4', '2026-11'
EXEC dbo.usp_GenerarDeudas '1,2,3,4,5,6,7,8', '1,4',     '2026-12'
GO

DECLARE @Ids VARCHAR(MAX)

SELECT @Ids = STRING_AGG(CAST(IdDeuda AS VARCHAR(10)), ',')
FROM dbo.Deuda WHERE IdPuesto = 1 AND Periodo = '2026-11'
EXEC dbo.usp_RegistrarPago 2, @Ids

SELECT @Ids = STRING_AGG(CAST(IdDeuda AS VARCHAR(10)), ',')
FROM dbo.Deuda WHERE IdPuesto IN (3, 4) AND Periodo = '2026-11' AND IdConcepto IN (1, 2)
EXEC dbo.usp_RegistrarPago 2, @Ids
GO
