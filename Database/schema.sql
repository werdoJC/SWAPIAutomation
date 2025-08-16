-- SWAPI Automation Database Schema for SQL Server
-- Planet table for storing planet information from SWAPI

USE [SWAPIAutomation]
GO

-- Create Planet table
CREATE TABLE [dbo].[Planet] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(100) NOT NULL,
    [RotationPeriod] NVARCHAR(20) NULL,
    [OrbitalPeriod] NVARCHAR(20) NULL,
    [Diameter] NVARCHAR(20) NULL,
    [Climate] NVARCHAR(100) NULL,
    [Gravity] NVARCHAR(50) NULL,
    [Terrain] NVARCHAR(100) NULL,
    [SurfaceWater] NVARCHAR(20) NULL,
    [Population] NVARCHAR(20) NULL,
    [Residents] NVARCHAR(MAX) NULL, -- JSON array of resident URLs
    [Films] NVARCHAR(MAX) NULL, -- JSON array of film URLs
    [Created] DATETIME2 NULL,
    [Edited] DATETIME2 NULL,
    [Url] NVARCHAR(255) NULL,
    [DateImported] DATETIME2 NOT NULL DEFAULT GETDATE()
);

-- Bonus: Related entity tables (empty but structured for future use)

CREATE TABLE [dbo].[People] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(100) NULL,
    [Height] NVARCHAR(20) NULL,
    [Mass] NVARCHAR(20) NULL,
    [HairColor] NVARCHAR(50) NULL,
    [SkinColor] NVARCHAR(50) NULL,
    [EyeColor] NVARCHAR(50) NULL,
    [BirthYear] NVARCHAR(20) NULL,
    [Gender] NVARCHAR(20) NULL,
    [Homeworld] NVARCHAR(255) NULL, -- URL reference to planet
    [Films] NVARCHAR(MAX) NULL, -- JSON array
    [Species] NVARCHAR(MAX) NULL, -- JSON array
    [Vehicles] NVARCHAR(MAX) NULL, -- JSON array
    [Starships] NVARCHAR(MAX) NULL, -- JSON array
    [Created] DATETIME2 NULL,
    [Edited] DATETIME2 NULL,
    [Url] NVARCHAR(255) NULL
);

CREATE TABLE [dbo].[Films] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [Title] NVARCHAR(100) NULL,
    [EpisodeId] INT NULL,
    [OpeningCrawl] NVARCHAR(MAX) NULL,
    [Director] NVARCHAR(100) NULL,
    [Producer] NVARCHAR(200) NULL,
    [ReleaseDate] DATE NULL,
    [Characters] NVARCHAR(MAX) NULL, -- JSON array
    [Planets] NVARCHAR(MAX) NULL, -- JSON array
    [Starships] NVARCHAR(MAX) NULL, -- JSON array
    [Vehicles] NVARCHAR(MAX) NULL, -- JSON array
    [Species] NVARCHAR(MAX) NULL, -- JSON array
    [Created] DATETIME2 NULL,
    [Edited] DATETIME2 NULL,
    [Url] NVARCHAR(255) NULL
);

CREATE TABLE [dbo].[Species] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(100) NULL,
    [Classification] NVARCHAR(100) NULL,
    [Designation] NVARCHAR(100) NULL,
    [AverageHeight] NVARCHAR(20) NULL,
    [SkinColors] NVARCHAR(200) NULL,
    [HairColors] NVARCHAR(200) NULL,
    [EyeColors] NVARCHAR(200) NULL,
    [AverageLifespan] NVARCHAR(20) NULL,
    [Homeworld] NVARCHAR(255) NULL,
    [Language] NVARCHAR(100) NULL,
    [People] NVARCHAR(MAX) NULL, -- JSON array
    [Films] NVARCHAR(MAX) NULL, -- JSON array
    [Created] DATETIME2 NULL,
    [Edited] DATETIME2 NULL,
    [Url] NVARCHAR(255) NULL
);

CREATE TABLE [dbo].[Vehicles] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(100) NULL,
    [Model] NVARCHAR(100) NULL,
    [Manufacturer] NVARCHAR(200) NULL,
    [CostInCredits] NVARCHAR(50) NULL,
    [Length] NVARCHAR(20) NULL,
    [MaxAtmospheringSpeed] NVARCHAR(20) NULL,
    [Crew] NVARCHAR(20) NULL,
    [Passengers] NVARCHAR(20) NULL,
    [CargoCapacity] NVARCHAR(50) NULL,
    [Consumables] NVARCHAR(50) NULL,
    [VehicleClass] NVARCHAR(100) NULL,
    [Pilots] NVARCHAR(MAX) NULL, -- JSON array
    [Films] NVARCHAR(MAX) NULL, -- JSON array
    [Created] DATETIME2 NULL,
    [Edited] DATETIME2 NULL,
    [Url] NVARCHAR(255) NULL
);

CREATE TABLE [dbo].[Starships] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(100) NULL,
    [Model] NVARCHAR(100) NULL,
    [Manufacturer] NVARCHAR(200) NULL,
    [CostInCredits] NVARCHAR(50) NULL,
    [Length] NVARCHAR(20) NULL,
    [MaxAtmospheringSpeed] NVARCHAR(20) NULL,
    [Crew] NVARCHAR(20) NULL,
    [Passengers] NVARCHAR(20) NULL,
    [CargoCapacity] NVARCHAR(50) NULL,
    [Consumables] NVARCHAR(50) NULL,
    [HyperdriveRating] NVARCHAR(20) NULL,
    [MGLT] NVARCHAR(20) NULL,
    [StarshipClass] NVARCHAR(100) NULL,
    [Pilots] NVARCHAR(MAX) NULL, -- JSON array
    [Films] NVARCHAR(MAX) NULL, -- JSON array
    [Created] DATETIME2 NULL,
    [Edited] DATETIME2 NULL,
    [Url] NVARCHAR(255) NULL
);

-- Create indexes for better performance
CREATE INDEX IX_Planet_Name ON [dbo].[Planet] ([Name]);
CREATE INDEX IX_People_Name ON [dbo].[People] ([Name]);
CREATE INDEX IX_Films_Title ON [dbo].[Films] ([Title]);
CREATE INDEX IX_Species_Name ON [dbo].[Species] ([Name]);
CREATE INDEX IX_Vehicles_Name ON [dbo].[Vehicles] ([Name]);
CREATE INDEX IX_Starships_Name ON [dbo].[Starships] ([Name]);