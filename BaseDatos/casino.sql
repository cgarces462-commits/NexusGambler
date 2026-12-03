IF DB_ID('NexusGambler') IS NULL
    CREATE DATABASE NexusGambler;
GO
USE NexusGambler;
GO

IF OBJECT_ID('dbo.jugador','U') IS NULL
CREATE TABLE jugador(
  id_jugador nvarchar(10) PRIMARY KEY,
  tip_doc nvarchar(20) NOT NULL,
  nom_jugador nvarchar(50) NOT NULL,
  correo nvarchar(80) NOT NULL,
  telefono nvarchar(15) NOT NULL,
  saldo decimal(12,2) NOT NULL DEFAULT 0,
  activo bit NOT NULL DEFAULT 1
);

IF OBJECT_ID('dbo.juego','U') IS NULL
CREATE TABLE juego(
  id_juego nvarchar(10) PRIMARY KEY,
  nom_juego nvarchar(50) NOT NULL,
  categoria nvarchar(30) NOT NULL,
  apuesta_min decimal(10,2) NOT NULL,
  apuesta_max decimal(10,2) NOT NULL,
  activo bit NOT NULL DEFAULT 1
);

IF OBJECT_ID('dbo.apuesta','U') IS NULL
CREATE TABLE apuesta(
  cod_apuesta nvarchar(10) PRIMARY KEY,
  fecha date NOT NULL,
  hora time(7) NOT NULL,
  id_jugador nvarchar(10) NOT NULL,
  id_juego nvarchar(10) NOT NULL,
  monto_apostado decimal(10,2) NOT NULL,
  resultado nvarchar(20) NOT NULL,
  premio decimal(10,2) NOT NULL DEFAULT 0,
  activo bit NOT NULL DEFAULT 1,
  CONSTRAINT FK_apuesta_jugador FOREIGN KEY (id_jugador) REFERENCES jugador(id_jugador),
  CONSTRAINT FK_apuesta_juego   FOREIGN KEY (id_juego)   REFERENCES juego(id_juego)
);
GO

IF OBJECT_ID('dbo.Actualizar_jugador','P') IS NULL
EXEC('CREATE PROCEDURE Actualizar_jugador
  @id_jugador nvarchar(10),
  @tip_doc nvarchar(20),
  @nom_jugador nvarchar(50),
  @correo nvarchar(80),
  @telefono nvarchar(15),
  @saldo decimal(12,2),
  @activo bit
AS
BEGIN
  IF EXISTS (SELECT 1 FROM jugador WHERE id_jugador = @id_jugador)
    UPDATE jugador
    SET tip_doc = @tip_doc, nom_jugador = @nom_jugador, correo = @correo,
        telefono = @telefono, saldo = @saldo, activo = @activo
    WHERE id_jugador = @id_jugador;
  ELSE
    INSERT INTO jugador (id_jugador, tip_doc, nom_jugador, correo, telefono, saldo, activo)
    VALUES (@id_jugador, @tip_doc, @nom_jugador, @correo, @telefono, @saldo, @activo);
END');
GO

IF OBJECT_ID('dbo.anula_jugador','P') IS NULL
EXEC('CREATE PROCEDURE anula_jugador @id_jugador nvarchar(10)
AS
BEGIN
  UPDATE jugador SET activo = 0 WHERE id_jugador = @id_jugador;
END');
GO

IF OBJECT_ID('dbo.consultar_jugador','P') IS NULL
EXEC('CREATE PROCEDURE consultar_jugador @id_jugador nvarchar(10)
AS
BEGIN
  SELECT * FROM jugador WHERE id_jugador = @id_jugador;
END');
GO

IF OBJECT_ID('dbo.listar_jugadores','P') IS NULL
EXEC('CREATE PROCEDURE listar_jugadores
AS
BEGIN
  SELECT * FROM jugador WHERE activo = 1;
END');
GO

IF OBJECT_ID('dbo.Actualizar_juego','P') IS NULL
EXEC('CREATE PROCEDURE Actualizar_juego
  @id_juego nvarchar(10),
  @nom_juego nvarchar(50),
  @categoria nvarchar(30),
  @apuesta_min decimal(10,2),
  @apuesta_max decimal(10,2),
  @activo bit
AS
BEGIN
  IF EXISTS (SELECT 1 FROM juego WHERE id_juego = @id_juego)
    UPDATE juego
    SET nom_juego = @nom_juego, categoria = @categoria,
        apuesta_min = @apuesta_min, apuesta_max = @apuesta_max, activo = @activo
    WHERE id_juego = @id_juego;
  ELSE
    INSERT INTO juego (id_juego, nom_juego, categoria, apuesta_min, apuesta_max, activo)
    VALUES (@id_juego, @nom_juego, @categoria, @apuesta_min, @apuesta_max, @activo);
END');
GO

IF OBJECT_ID('dbo.anula_juego','P') IS NULL
EXEC('CREATE PROCEDURE anula_juego @id_juego nvarchar(10)
AS
BEGIN
  UPDATE juego SET activo = 0 WHERE id_juego = @id_juego;
END');
GO

IF OBJECT_ID('dbo.consultar_juego','P') IS NULL
EXEC('CREATE PROCEDURE consultar_juego @id_juego nvarchar(10)
AS
BEGIN
  SELECT * FROM juego WHERE id_juego = @id_juego;
END');
GO

IF OBJECT_ID('dbo.listar_juegos','P') IS NULL
EXEC('CREATE PROCEDURE listar_juegos
AS
BEGIN
  SELECT * FROM juego WHERE activo = 1;
END');
GO

IF OBJECT_ID('dbo.Actualizar_apuesta','P') IS NULL
EXEC('CREATE PROCEDURE Actualizar_apuesta
  @cod_apuesta nvarchar(10),
  @fecha date,
  @hora time(7),
  @id_jugador nvarchar(10),
  @id_juego nvarchar(10),
  @monto_apostado decimal(10,2),
  @resultado nvarchar(20),
  @premio decimal(10,2),
  @activo bit
AS
BEGIN
  IF EXISTS (SELECT 1 FROM apuesta WHERE cod_apuesta = @cod_apuesta)
    UPDATE apuesta
    SET fecha = @fecha, hora = @hora, id_jugador = @id_jugador, id_juego = @id_juego,
        monto_apostado = @monto_apostado, resultado = @resultado, premio = @premio, activo = @activo
    WHERE cod_apuesta = @cod_apuesta;
  ELSE
    INSERT INTO apuesta (cod_apuesta, fecha, hora, id_jugador, id_juego, monto_apostado, resultado, premio, activo)
    VALUES (@cod_apuesta, @fecha, @hora, @id_jugador, @id_juego, @monto_apostado, @resultado, @premio, @activo);
END');
GO

IF OBJECT_ID('dbo.anula_apuesta','P') IS NULL
EXEC('CREATE PROCEDURE anula_apuesta @cod_apuesta nvarchar(10)
AS
BEGIN
  UPDATE apuesta SET activo = 0 WHERE cod_apuesta = @cod_apuesta;
END');
GO

IF OBJECT_ID('dbo.consultar_apuesta','P') IS NULL
EXEC('CREATE PROCEDURE consultar_apuesta @cod_apuesta nvarchar(10)
AS
BEGIN
  SELECT * FROM apuesta WHERE cod_apuesta = @cod_apuesta;
END');
GO

IF OBJECT_ID('dbo.consultar_apuestas_jugador','P') IS NULL
EXEC('CREATE PROCEDURE consultar_apuestas_jugador @id_jugador nvarchar(10)
AS
BEGIN
  SELECT a.cod_apuesta, a.fecha, a.hora, a.monto_apostado, a.resultado, a.premio,
         j.nom_jugador, g.nom_juego
  FROM apuesta a
  JOIN jugador j ON j.id_jugador = a.id_jugador
  JOIN juego   g ON g.id_juego   = a.id_juego
  WHERE a.id_jugador = @id_jugador AND a.activo = 1;
END');
GO


IF NOT EXISTS (SELECT 1 FROM dbo.juego WHERE id_juego = 'PINGPONG')
BEGIN
  INSERT INTO dbo.juego (id_juego, nom_juego, categoria, apuesta_min, apuesta_max, activo)
  VALUES ('PINGPONG', 'Ping Pong Space', 'Arcade', 10.00, 5000.00, 1);
END
IF NOT EXISTS (SELECT 1 FROM dbo.juego WHERE id_juego = 'RULETA')
BEGIN
  INSERT INTO dbo.juego (id_juego, nom_juego, categoria, apuesta_min, apuesta_max, activo)
  VALUES ('RULETA', 'Ruleta Cyber Neon', 'Ruleta', 10.00, 5000.00, 1);
END
IF NOT EXISTS (SELECT 1 FROM dbo.juego WHERE id_juego = 'RASCA')
BEGIN
  INSERT INTO dbo.juego (id_juego, nom_juego, categoria, apuesta_min, apuesta_max, activo)
  VALUES ('RASCA', 'Rasca y Gana Glitch', 'Instantaneo', 5.00, 2000.00, 1);
END
IF NOT EXISTS (SELECT 1 FROM dbo.juego WHERE id_juego = 'MAQUINITA')
BEGIN
  INSERT INTO dbo.juego (id_juego, nom_juego, categoria, apuesta_min, apuesta_max, activo)
  VALUES ('MAQUINITA', 'Pin-Pin-Pum Slots', 'Tragamonedas', 10.00, 3000.00, 1);
END
IF NOT EXISTS (SELECT 1 FROM dbo.juego WHERE id_juego = 'DADOS')
BEGIN
  INSERT INTO dbo.juego (id_juego, nom_juego, categoria, apuesta_min, apuesta_max, activo)
  VALUES ('DADOS', 'Dados Cuanticos', 'Dados', 10.00, 4000.00, 1);
END
IF NOT EXISTS (SELECT 1 FROM dbo.juego WHERE id_juego = 'PLINKO')
BEGIN
  INSERT INTO dbo.juego (id_juego, nom_juego, categoria, apuesta_min, apuesta_max, activo)
  VALUES ('PLINKO', 'Plinko Matrix', 'Arcade', 5.00, 2500.00, 1);
END
IF NOT EXISTS (SELECT 1 FROM dbo.juego WHERE id_juego = 'AVESTRUZ')
BEGIN
  INSERT INTO dbo.juego (id_juego, nom_juego, categoria, apuesta_min, apuesta_max, activo)
  VALUES ('AVESTRUZ', 'Carrera de Avestruces', 'Carreras', 20.00, 5000.00, 1);
END
GO
