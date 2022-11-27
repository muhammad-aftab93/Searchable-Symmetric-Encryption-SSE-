CREATE TABLE SseCspKeywords (
	CspKeywordsId bigint IDENTITY(1,1) NOT NULL,
	CspKeywordsAddress nvarchar(120) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	CspKeywordValue nvarchar(120) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	CONSTRAINT PK_SseCspKeywords PRIMARY KEY (CspKeywordsId)
);

CREATE TABLE SseKeywords (
	SseKeywordsId bigint IDENTITY(1,1) NOT NULL,
	SseKeyword nvarchar(120) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	SseKeywordNumFiles nvarchar(120) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	SseKeywordNumSearch nvarchar(120) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	CONSTRAINT PK_SseKeywords PRIMARY KEY (SseKeywordsId)
);

CREATE TABLE [__EFMigrationsHistory] (
	MigrationId nvarchar(150) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	ProductVersion nvarchar(32) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	CONSTRAINT PK___EFMigrationsHistory PRIMARY KEY (MigrationId)
);


INSERT INTO SseScheme.dbo.[__EFMigrationsHistory] (MigrationId,ProductVersion) VALUES
	 (N'20221107130049_InitialCreate',N'6.0.10');


