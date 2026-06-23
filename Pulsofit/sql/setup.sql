-- =============================================
-- Pulsofit - Script de configuración de BD
-- Ejecutar en SQL Server Management Studio
-- =============================================

-- 1. Crear base de datos
CREATE DATABASE PulsofitDB;
GO

USE PulsofitDB;
GO

-- 2. Tabla de Roles
CREATE TABLE Roles (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Nombre      NVARCHAR(50)  NOT NULL,
    Descripcion NVARCHAR(200) NULL
);
GO

-- 3. Tabla de Usuarios (Contrasena guarda hash BCrypt)
CREATE TABLE Usuarios (
    Id         INT IDENTITY(1,1) PRIMARY KEY,
    Usuario    NVARCHAR(100) NOT NULL UNIQUE,
    Contrasena NVARCHAR(200) NOT NULL,
    RolId      INT NULL,
    CONSTRAINT FK_Usuarios_Roles FOREIGN KEY (RolId) REFERENCES Roles(Id)
);
GO

-- 4. Tabla de Vehiculos
CREATE TABLE Vehiculos (
    Id      INT IDENTITY(1,1) PRIMARY KEY,
    Marca   NVARCHAR(50)   NOT NULL,
    Modelo  NVARCHAR(50)   NOT NULL,
    Anio    INT            NOT NULL,
    Patente NVARCHAR(20)   NOT NULL UNIQUE,
    Precio  DECIMAL(18,2)  NOT NULL
);
GO

-- =============================================
-- Seeds iniciales
-- =============================================

-- Roles base
INSERT INTO Roles (Nombre, Descripcion)
VALUES ('Admin', 'Administrador del sistema');

INSERT INTO Roles (Nombre, Descripcion)
VALUES ('Usuario', 'Usuario estándar');

-- Usuario admin (contraseña: admin123, hasheada con BCrypt)
INSERT INTO Usuarios (Usuario, Contrasena, RolId)
VALUES ('admin', '$2a$11$R9q3LZ/lVNC7vYM/DXoxwOnAuIvBwYTIwcWnyQwY7pF1ot0b2rwzy', 1);

-- Vehículos de ejemplo
INSERT INTO Vehiculos (Marca, Modelo, Anio, Patente, Precio)
VALUES ('Toyota', 'Corolla', 2022, 'AB123CD', 18500000.00);

INSERT INTO Vehiculos (Marca, Modelo, Anio, Patente, Precio)
VALUES ('Ford', 'Focus', 2021, 'EF456GH', 14200000.00);

INSERT INTO Vehiculos (Marca, Modelo, Anio, Patente, Precio)
VALUES ('Volkswagen', 'Golf', 2023, 'IJ789KL', 21000000.00);
GO

-- Verificación
SELECT 'Roles:'    AS Tabla, COUNT(*) AS Total FROM Roles
UNION ALL
SELECT 'Usuarios:', COUNT(*) FROM Usuarios
UNION ALL
SELECT 'Vehiculos:', COUNT(*) FROM Vehiculos;
GO
