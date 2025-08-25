-- Cria o banco de dados
CREATE DATABASE CinemaDB;
GO

USE CinemaDB;
GO

-- Cria tabela Filmes
CREATE TABLE Filmes (
    IdFilme INT IDENTITY(1,1) PRIMARY KEY,
    Titulo NVARCHAR(100) NOT NULL,
    Genero NVARCHAR(50) NOT NULL,
    Ano INT NOT NULL
);
GO

-- Cria tabela Sessoes
CREATE TABLE Sessoes (
    IdSessao INT IDENTITY(1,1) PRIMARY KEY,
    IdFilme INT NOT NULL,
    DataFilme DATE NOT NULL,
    Hora TIME NOT NULL,
    FOREIGN KEY (IdFilme) REFERENCES Filmes(IdFilme)
);
GO

SELECT * FROM Filmes
SELECT * FROM Sessoes