CREATE DATABASE PLANTASUH;
GO

CREATE TABLE Categorias (
    CategoriasId INT PRIMARY KEY IDENTITY(1,1),
    NombreCategoria NVARCHAR(100) NOT NULL
);

CREATE TABLE Plantas (
    PLantaId INT PRIMARY KEY IDENTITY(1,1),
    NombrePlanta NVARCHAR(100) NOT NULL,
    Especie NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(500),
    CategoriasId INT NOT NULL,
    FOREIGN KEY (CategoriasId) REFERENCES Categorias(CategoriasId)
);

SELECT c.NombreCategoria, COUNT(p.PLantaId) AS CantidadPlantas
FROM Categorias c
LEFT JOIN Plantas p ON c.CategoriasId = p.CategoriasId
GROUP BY c.NombreCategoria;

