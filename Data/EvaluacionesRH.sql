-- SOLO PARA LEER. La base EvaluacionesRH ya existe; no hace falta ejecutar este script.
-- Nunca se ejecuta sobre CatalogoMaestroISO (otro proyecto): la siguiente línea fuerza la base correcta.
USE [EvaluacionesRH];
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
    WHERE [MigrationId] = N'20261209212503_Inicial'
)
BEGIN
    CREATE TABLE [Evaluacion] (
        [Id] uniqueidentifier NOT NULL,
        [ColaboradorId] nvarchar(max) NULL,
        [Colaborador] nvarchar(max) NOT NULL,
        [Puesto] nvarchar(max) NOT NULL,
        [Departamento] nvarchar(max) NOT NULL,
        [JefeInmediato] nvarchar(max) NOT NULL,
        [FechaIngreso] datetime2 NULL,
        [FechaEvaluacion] datetime2 NOT NULL,
        [Evidencias] nvarchar(max) NOT NULL,
        [Logros] nvarchar(max) NOT NULL,
        [AreasOportunidad] nvarchar(max) NOT NULL,
        [Capacitacion] nvarchar(max) NOT NULL,
        [SueldoActual] decimal(18,2) NULL,
        [UltimoAjuste] datetime2 NULL,
        [Tabulador] nvarchar(max) NOT NULL,
        [EquidadRevisada] bit NULL,
        [IncrementoPct] decimal(9,2) NULL,
        [MontoPropuesto] decimal(18,2) NULL,
        [DisponibilidadPresupuestal] bit NULL,
        [Recomendacion] nvarchar(max) NOT NULL,
        [MesesRevaluar] int NULL,
        [Justificacion] nvarchar(max) NOT NULL,
        [Resolucion] nvarchar(max) NOT NULL,
        [IncrementoAutorizado] decimal(9,2) NULL,
        [FechaEfectiva] datetime2 NULL,
        [FechaRetroalimentacion] datetime2 NULL,
        [AcuseNombre] nvarchar(max) NOT NULL,
        [AcuseFecha] datetime2 NULL,
        [Observaciones] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Evaluacion] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209212503_Inicial'
)
BEGIN
    CREATE TABLE [EvaluacionFactor] (
        [Id] int NOT NULL IDENTITY,
        [Nombre] nvarchar(max) NOT NULL,
        [Peso] decimal(5,2) NOT NULL,
        [Indicadores] nvarchar(max) NOT NULL,
        [Calif] int NULL,
        [EvaluacionId] uniqueidentifier NULL,
        CONSTRAINT [PK_EvaluacionFactor] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_EvaluacionFactor_Evaluacion_EvaluacionId] FOREIGN KEY ([EvaluacionId]) REFERENCES [Evaluacion] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209212503_Inicial'
)
BEGIN
    CREATE TABLE [EvaluacionFirma] (
        [Id] int NOT NULL IDENTITY,
        [Rol] nvarchar(max) NOT NULL,
        [Nombre] nvarchar(max) NOT NULL,
        [Fecha] datetime2 NULL,
        [EvaluacionId] uniqueidentifier NULL,
        CONSTRAINT [PK_EvaluacionFirma] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_EvaluacionFirma_Evaluacion_EvaluacionId] FOREIGN KEY ([EvaluacionId]) REFERENCES [Evaluacion] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209212503_Inicial'
)
BEGIN
    CREATE TABLE [EvaluacionObjetivo] (
        [Id] int NOT NULL IDENTITY,
        [Descripcion] nvarchar(max) NOT NULL,
        [Meta] nvarchar(max) NOT NULL,
        [Fecha] datetime2 NULL,
        [EvaluacionId] uniqueidentifier NULL,
        CONSTRAINT [PK_EvaluacionObjetivo] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_EvaluacionObjetivo_Evaluacion_EvaluacionId] FOREIGN KEY ([EvaluacionId]) REFERENCES [Evaluacion] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209212503_Inicial'
)
BEGIN
    CREATE INDEX [IX_EvaluacionFactor_EvaluacionId] ON [EvaluacionFactor] ([EvaluacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209212503_Inicial'
)
BEGIN
    CREATE INDEX [IX_EvaluacionFirma_EvaluacionId] ON [EvaluacionFirma] ([EvaluacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209212503_Inicial'
)
BEGIN
    CREATE INDEX [IX_EvaluacionObjetivo_EvaluacionId] ON [EvaluacionObjetivo] ([EvaluacionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209212503_Inicial'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261209212503_Inicial', N'10.0.16');
END;

COMMIT;
GO

