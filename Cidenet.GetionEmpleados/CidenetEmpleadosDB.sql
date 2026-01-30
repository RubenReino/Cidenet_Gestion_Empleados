-- Crear la base de datos
CREATE DATABASE CidenetEmpleadosDB;
GO

-- Usar la base de datos
USE CidenetEmpleadosDB;
GO

-- Tabla de Países
CREATE TABLE Pais (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL
);
GO

-- Tabla de Áreas
CREATE TABLE Area (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL
);
GO

-- Tabla de Tipos de Identificación
CREATE TABLE TipoIdentificacion (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(50) NOT NULL
);
GO


-- Tabla de Empleados
CREATE TABLE Empleado (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PrimerApellido NVARCHAR(20) NOT NULL,
    SegundoApellido NVARCHAR(20) NULL,
    PrimerNombre NVARCHAR(20) NOT NULL,
    OtrosNombres NVARCHAR(50) NULL,
    PaisId INT NOT NULL,
    TipoIdentificacionId INT NOT NULL,
    NumeroIdentificacion NVARCHAR(20) NOT NULL UNIQUE,
    AreaId INT NOT NULL,
    Correo NVARCHAR(150) NOT NULL UNIQUE,
    FechaIngreso DATE NOT NULL,
    FechaRegistro DATETIME NOT NULL DEFAULT GETDATE(),
    FechaEdicion DATETIME NULL,
    Estado NVARCHAR(50) NOT NULL DEFAULT 'Activo',

    CONSTRAINT FK_Empleado_Pais FOREIGN KEY (PaisId) REFERENCES Pais(Id),
    CONSTRAINT FK_Empleado_Area FOREIGN KEY (AreaId) REFERENCES Area(Id),
    CONSTRAINT FK_Empleado_TipoIdent FOREIGN KEY (TipoIdentificacionId) REFERENCES TipoIdentificacion(Id)
);

INSERT INTO Pais (Nombre) VALUES ('Colombia'), ('Estados Unidos');

INSERT INTO Area (Nombre) VALUES 
('Administración'),
('Financiera'),
('Compras'),
('Infraestructura'),
('Operación'),
('Talento Humano'),
('Servicios Varios');

INSERT INTO TipoIdentificacion (Nombre) VALUES 
('Cédula de Ciudadanía'),
('Cédula de Extranjería'),
('Pasaporte'),
('Permiso Especial');



