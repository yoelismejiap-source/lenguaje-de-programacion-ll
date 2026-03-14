-- Crear la base de datos
CREATE DATABASE TiendaTelefonos;
GO

-- Usar la base de datos
USE TiendaTelefonos;
GO

-- Tabla: Categorias
CREATE TABLE Categorias (
    CategoriaID INT PRIMARY KEY NOT NULL,
    NombreCategoria VARCHAR(50) NOT NULL
);
GO

-- Tabla: Productos
CREATE TABLE Productos (
    ProductoID INT PRIMARY KEY NOT NULL,
    NombreProducto VARCHAR(100) NOT NULL,
    Descripcion VARCHAR(255) NULL,
    Precio DECIMAL(10, 2) NOT NULL,
    Stock INT NOT NULL DEFAULT 0,
    CategoriaID INT NULL,
    FOREIGN KEY (CategoriaID) REFERENCES Categorias(CategoriaID)
);
GO

-- Tabla: Clientes
CREATE TABLE Clientes (
    ClienteID INT PRIMARY KEY NOT NULL,
    NombreCompleto VARCHAR(150) NOT NULL,
    CorreoElectronico VARCHAR(100) NULL,
    Telefono VARCHAR(15) NULL,
    Direccion VARCHAR(255) NULL
);
GO