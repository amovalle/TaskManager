USE TaskManager;
GO

IF OBJECT_ID('dbo.Tasks', 'U') IS NOT NULL
    DROP TABLE dbo.Tasks;
GO

IF OBJECT_ID('dbo.TaskStatus', 'U') IS NOT NULL
    DROP TABLE dbo.TaskStatus;
GO

IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL
    DROP TABLE dbo.Users;
GO

---------------------------------------
-- Usuarios
CREATE TABLE dbo.Users (
    IdUser BIGINT IDENTITY(1,1) NOT NULL,
    Username NVARCHAR(30) NOT NULL,
    FirstName NVARCHAR(50) NOT NULL,
	LastName NVARCHAR(50) NOT NULL,
	Email NVARCHAR(100) NOT NULL,
    CreateDate DATETIME NOT NULL,
    Active BIT NOT NULL
);
GO

ALTER TABLE dbo.Users ADD 
	CONSTRAINT PK_Users PRIMARY KEY CLUSTERED (IdUser),
	CONSTRAINT UQ_Users_Username UNIQUE (Username),
	CONSTRAINT DF_Users_CreateDate DEFAULT GETDATE() FOR CreateDate,
	CONSTRAINT DF_Users_Active DEFAULT 1 FOR Active;
GO
---------------------------------------

---------------------------------------
-- Estados de una tarea
CREATE TABLE dbo.TaskStatus (
    IdTaskStatus TINYINT NOT NULL,
	Code NVARCHAR(20) NOT NULL,
    Description NVARCHAR(30) NOT NULL,
	CreateDate DATETIME NOT NULL,
    Active BIT NOT NULL
);
GO

ALTER TABLE dbo.TaskStatus ADD 
	CONSTRAINT PK_TaskStatus PRIMARY KEY CLUSTERED (IdTaskStatus),
	CONSTRAINT UQ_TaskStatus_Code UNIQUE (Code),
	CONSTRAINT DF_IdTaskStatus_CreateDate DEFAULT GETDATE() FOR CreateDate,
	CONSTRAINT DF_IdTaskStatus_Active DEFAULT 1 FOR Active;
GO

INSERT INTO dbo.TaskStatus (IdTaskStatus, Code, Description)
VALUES 
(1, 'Pending', 'Pendiente'),
(2, 'InProgress', 'En progreso'),
(3, 'Done', 'Terminada');
---------------------------------------

---------------------------------------
-- Tareas
CREATE TABLE dbo.Tasks (
    IdTask BIGINT IDENTITY(1,1) NOT NULL,
	Title NVARCHAR(100) NOT NULL,
    Description NVARCHAR(255) NOT NULL,
	AdditionalData NVARCHAR(MAX) NULL,
	IdUser BIGINT NOT NULL,
	IdTaskStatus TINYINT NOT NULL,
	CreateDate DATETIME NOT NULL,
    Active BIT NOT NULL
);
GO

ALTER TABLE dbo.Tasks ADD 
	CONSTRAINT PK_Tasks PRIMARY KEY CLUSTERED (IdTask),
	CONSTRAINT FK_Tasks_IdUser FOREIGN KEY (IdUser) REFERENCES dbo.Users(IdUser) ON DELETE NO ACTION,
	CONSTRAINT FK_Tasks_IdTaskStatus FOREIGN KEY (IdTaskStatus) REFERENCES dbo.TaskStatus(IdTaskStatus) ON DELETE NO ACTION,
	CONSTRAINT DF_Tasks_CreateDate DEFAULT GETDATE() FOR CreateDate,
	CONSTRAINT DF_Tasks_Active DEFAULT 1 FOR Active;
GO

CREATE NONCLUSTERED INDEX IX_Tasks_User_Status_Date
ON dbo.Tasks (IdUser, IdTaskStatus, CreateDate DESC);
GO
---------------------------------------