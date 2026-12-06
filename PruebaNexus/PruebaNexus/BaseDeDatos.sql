/* ============================================================
   NEXUS · Base de datos (SQL Server / LocalDB / Express)
   El juego ejecuta esto SOLO al abrirse (si no existe). Este archivo sirve para
   crearla a mano o para consultarla desde SSMS / Visual Studio.
   ============================================================ */
IF DB_ID('NexusDB') IS NULL CREATE DATABASE NexusDB;
GO
USE NexusDB;
GO

/* Un registro por caballero (jugador) */
IF OBJECT_ID('dbo.Jugadores') IS NULL
CREATE TABLE dbo.Jugadores(
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    Nombre        NVARCHAR(30) NOT NULL,
    Edad          INT          NOT NULL,
    FechaRegistro DATETIME     NOT NULL DEFAULT GETDATE(),
    UltimaPartida DATETIME     NOT NULL DEFAULT GETDATE(),
    NivelActual   INT          NOT NULL DEFAULT 1,   -- nivel máximo desbloqueado (1-4)
    Fragmentos    INT          NOT NULL DEFAULT 0,   -- fragmentos Nexus reunidos (0-4)
    Puntos        INT          NOT NULL DEFAULT 0,
    Completado    BIT          NOT NULL DEFAULT 0);  -- 1 = terminó el juego

/* Bestiario: una fila por (jugador, criatura) */
IF OBJECT_ID('dbo.Bestiario') IS NULL
CREATE TABLE dbo.Bestiario(
    JugadorId  INT          NOT NULL,
    Criatura   NVARCHAR(30) NOT NULL,   -- Bandido, Lobo, Centauro, Kaelthor, Arana, Troll, Minotauro, GorThak,
                                        -- Druida, Espectro, Sirena, Nyxara, Grifo, Gigante, Dragon, Ignarax
    Visto      INT NOT NULL DEFAULT 0,  -- veces que apareció ante el jugador
    Derrotadas INT NOT NULL DEFAULT 0,
    Capturadas INT NOT NULL DEFAULT 0,  -- capturadas vivas con la tecla C
    CONSTRAINT PK_Bestiario PRIMARY KEY(JugadorId, Criatura),
    CONSTRAINT FK_Best_Jug FOREIGN KEY(JugadorId) REFERENCES dbo.Jugadores(Id) ON DELETE CASCADE);

/* Puntajes del Modo Caza */
IF OBJECT_ID('dbo.RecordsCaza') IS NULL
CREATE TABLE dbo.RecordsCaza(
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    JugadorId INT NOT NULL,
    Nivel     INT NOT NULL,
    Puntaje   INT NOT NULL,
    Capturas  INT NOT NULL,
    Derrotas  INT NOT NULL,
    Fecha     DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Caza_Jug FOREIGN KEY(JugadorId) REFERENCES dbo.Jugadores(Id) ON DELETE CASCADE);
GO

/* ---------------- Consultas útiles ---------------- */
-- Jugadores y su progreso
-- SELECT Nombre, Edad, NivelActual, Fragmentos, Puntos, Completado, UltimaPartida FROM dbo.Jugadores ORDER BY UltimaPartida DESC;

-- Bestiario de todos los jugadores
-- SELECT J.Nombre, B.Criatura, B.Visto, B.Derrotadas, B.Capturadas FROM dbo.Bestiario B JOIN dbo.Jugadores J ON J.Id = B.JugadorId ORDER BY J.Nombre, B.Criatura;

-- Mejores puntajes de caza
-- SELECT TOP 10 J.Nombre, R.Nivel, R.Puntaje, R.Capturas, R.Derrotas, R.Fecha FROM dbo.RecordsCaza R JOIN dbo.Jugadores J ON J.Id = R.JugadorId ORDER BY R.Puntaje DESC;
