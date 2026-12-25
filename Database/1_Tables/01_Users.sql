-- FILE:      Database/1_Tables/01_Users.sql
-- PURPOSE:   Everyone who can sign in, and what each person may do.
-- LINKED BY: Sales, ServiceRecords
-- USED BY:   Lib/Queries/Users.cs

CREATE TABLE Users
(
    UserID    INT IDENTITY(1, 1) PRIMARY KEY,    -- counts up by itself
    UserName  NVARCHAR(30)  NOT NULL UNIQUE,
    Password  NVARCHAR(50)  NOT NULL,
    FullName  NVARCHAR(100) NOT NULL,
    IsAdmin   BIT NOT NULL DEFAULT 0,            -- 1 = yes, 0 = no
    CanRead   BIT NOT NULL DEFAULT 0,
    CanInsert BIT NOT NULL DEFAULT 0,
    CanUpdate BIT NOT NULL DEFAULT 0,
    CanDelete BIT NOT NULL DEFAULT 0,
    ImageUrl  NVARCHAR(200) NULL                 -- address of the picture
);
