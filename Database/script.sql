CREATE DATABASE UsuarioDB;
GO

USE UsuarioDB;

CREATE TABLE Usuario (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100),
    FechaNacimiento DATE,
    Sexo CHAR(1)
);

GO

CREATE PROCEDURE SP_Usuario_CRUD
(
    @Accion VARCHAR(10),
    @Id INT = NULL,
    @Nombre VARCHAR(100) = NULL,
    @FechaNacimiento DATE = NULL,
    @Sexo CHAR(1) = NULL
)
AS
BEGIN

IF @Accion = 'INSERT'
INSERT INTO Usuario VALUES (@Nombre, @FechaNacimiento, @Sexo)

ELSE IF @Accion = 'SELECT'
SELECT * FROM Usuario

ELSE IF @Accion = 'DELETE'
DELETE FROM Usuario WHERE Id=@Id

ELSE IF @Accion = 'UPDATE'
    BEGIN
        UPDATE Usuario
        SET 
            Nombre = @Nombre,
            FechaNacimiento = @FechaNacimiento,
            Sexo = @Sexo
        WHERE Id = @Id
    END
END
