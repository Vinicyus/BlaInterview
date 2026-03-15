-- =============================================
-- BlaInterview Database Schema
-- Run this against SQL Server to create the DB
-- =============================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'BlaInterview')
    CREATE DATABASE BlaInterview;
GO

USE BlaInterview;
GO

-- Users table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[Users] (
        [Id]           UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID() PRIMARY KEY,
        [Username]     NVARCHAR(100)    NOT NULL UNIQUE,
        [Email]        NVARCHAR(254)    NOT NULL UNIQUE,
        [PasswordHash] NVARCHAR(256)    NOT NULL,
        [CreatedAt]    DATETIME2        NOT NULL DEFAULT GETUTCDATE()
    );
END
GO

-- Tasks table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Tasks]') AND type = 'U')
BEGIN
    CREATE TABLE [dbo].[Tasks] (
        [Id]          UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID() PRIMARY KEY,
        [Title]       NVARCHAR(200)    NOT NULL,
        [Description] NVARCHAR(2000)   NOT NULL DEFAULT '',
        [Status]      INT              NOT NULL DEFAULT 0,  -- 0=Pending 1=InProgress 2=Completed 3=Cancelled
        [DueDate]     DATETIME2        NOT NULL,
        [UserId]      UNIQUEIDENTIFIER NOT NULL,
        [CreatedAt]   DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
        [UpdatedAt]   DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT [FK_Tasks_Users] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([Id]) ON DELETE CASCADE
    );

    CREATE INDEX [IX_Tasks_UserId] ON [dbo].[Tasks]([UserId]);
END
GO
