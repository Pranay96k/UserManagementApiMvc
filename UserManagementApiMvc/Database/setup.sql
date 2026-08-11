IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'UserManagementDB')
BEGIN
    CREATE DATABASE [UserManagementDB];
END
GO

USE [UserManagementDB];
GO

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' and xtype='U')
BEGIN
    CREATE TABLE [Users] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [Name] NVARCHAR(100) NOT NULL,
        [Username] NVARCHAR(256) NOT NULL UNIQUE,
        [PasswordHash] NVARCHAR(500) NOT NULL,
        [Language] NVARCHAR(5) NOT NULL,
        [MobileNumber] NVARCHAR(20) NULL,
        [IsVerified] BIT DEFAULT 0,
        [IsEnabled] BIT DEFAULT 1,
        [VerificationToken] NVARCHAR(100) NULL,
        [Role] NVARCHAR(20) NOT NULL DEFAULT 'User',
        [CreatedDate] DATETIME DEFAULT GETDATE()
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM [Users] WHERE [Username] = 'admin@admin.com')
BEGIN
     -- UserName = 'admin@admin.com', password = 'Admin@123'
    INSERT INTO [Users] ([Name], [Username], [PasswordHash], [Language], [IsVerified], [IsEnabled], [Role])
    VALUES ('Admin', 'admin@admin.com', '$2a$11$UNzQWLRah0SdMW7QoWJpTuR4bDEsLjfE6LMqHizJ9wj04fQ2yHQVy', 'EN', 1, 1, 'Admin');
END
GO
