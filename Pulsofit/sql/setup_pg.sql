-- =============================================
-- Pulsofit - Script PostgreSQL
-- 1. Crear la BD en pgAdmin: click derecho en
--    Databases → Create → Database → "PulsofitDB"
-- 2. Abrir Query Tool conectado a PulsofitDB
-- 3. Ejecutar este script completo
-- =============================================

CREATE TABLE roles (
    id          SERIAL PRIMARY KEY,
    nombre      VARCHAR(50)  NOT NULL,
    descripcion VARCHAR(200) NULL
);

CREATE TABLE usuarios (
    id         SERIAL PRIMARY KEY,
    usuario    VARCHAR(100) NOT NULL UNIQUE,
    contrasena VARCHAR(200) NOT NULL,
    rolid      INT NULL,
    CONSTRAINT fk_usuarios_roles FOREIGN KEY (rolid) REFERENCES roles(id)
);

CREATE TABLE vehiculos (
    id      SERIAL PRIMARY KEY,
    marca   VARCHAR(50)   NOT NULL,
    modelo  VARCHAR(50)   NOT NULL,
    anio    INT           NOT NULL,
    patente VARCHAR(20)   NOT NULL UNIQUE,
    precio  DECIMAL(18,2) NOT NULL
);

-- Seeds
INSERT INTO roles (nombre, descripcion) VALUES ('Admin', 'Administrador del sistema');
INSERT INTO roles (nombre, descripcion) VALUES ('Usuario', 'Usuario estándar');

-- admin / admin123  (hash BCrypt)
INSERT INTO usuarios (usuario, contrasena, rolid)
VALUES ('admin', '$2a$11$R9q3LZ/lVNC7vYM/DXoxwOnAuIvBwYTIwcWnyQwY7pF1ot0b2rwzy', 1);

INSERT INTO vehiculos (marca, modelo, anio, patente, precio) VALUES ('Toyota', 'Corolla', 2022, 'AB123CD', 18500000.00);
INSERT INTO vehiculos (marca, modelo, anio, patente, precio) VALUES ('Ford', 'Focus', 2021, 'EF456GH', 14200000.00);
INSERT INTO vehiculos (marca, modelo, anio, patente, precio) VALUES ('Volkswagen', 'Golf', 2023, 'IJ789KL', 21000000.00);

-- Verificación
SELECT 'roles'     AS tabla, COUNT(*) FROM roles
UNION ALL
SELECT 'usuarios',           COUNT(*) FROM usuarios
UNION ALL
SELECT 'vehiculos',          COUNT(*) FROM vehiculos;
