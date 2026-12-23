-- Crea la base de datos AudiSoftNotasDB y sus tablas. Se puede ejecutar varias veces.
-- Equivale a la migración CreacionInicial de Entity Framework.
IF DB_ID(N'AudiSoftNotasDB') IS NULL
    CREATE DATABASE AudiSoftNotasDB;
GO

USE AudiSoftNotasDB;
GO

IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223004140_CreacionInicial'
)
BEGIN
    CREATE TABLE [Estudiante] (
        [id] int NOT NULL IDENTITY,
        [nombre] nvarchar(100) COLLATE Modern_Spanish_CI_AI NOT NULL,
        CONSTRAINT [PK_Estudiante] PRIMARY KEY ([id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223004140_CreacionInicial'
)
BEGIN
    CREATE TABLE [Profesor] (
        [id] int NOT NULL IDENTITY,
        [nombre] nvarchar(100) COLLATE Modern_Spanish_CI_AI NOT NULL,
        CONSTRAINT [PK_Profesor] PRIMARY KEY ([id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223004140_CreacionInicial'
)
BEGIN
    CREATE TABLE [Nota] (
        [id] int NOT NULL IDENTITY,
        [nombre] nvarchar(100) COLLATE Modern_Spanish_CI_AI NOT NULL,
        [idProfesor] int NOT NULL,
        [idEstudiante] int NOT NULL,
        [valor] decimal(3,2) NOT NULL,
        CONSTRAINT [PK_Nota] PRIMARY KEY ([id]),
        CONSTRAINT [CK_Nota_Valor] CHECK ([valor] BETWEEN 0 AND 5),
        CONSTRAINT [FK_Nota_Estudiante] FOREIGN KEY ([idEstudiante]) REFERENCES [Estudiante] ([id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Nota_Profesor] FOREIGN KEY ([idProfesor]) REFERENCES [Profesor] ([id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223004140_CreacionInicial'
)
BEGIN
    CREATE INDEX [IX_Nota_idEstudiante] ON [Nota] ([idEstudiante]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223004140_CreacionInicial'
)
BEGIN
    CREATE INDEX [IX_Nota_idProfesor] ON [Nota] ([idProfesor]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261223004140_CreacionInicial'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261223004140_CreacionInicial', N'10.0.16');
END;

COMMIT;
GO

