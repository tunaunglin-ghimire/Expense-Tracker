IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Categories
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Categories PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL CONSTRAINT UQ_Categories_Name UNIQUE
    );
END;

IF OBJECT_ID(N'dbo.Expenses', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Expenses
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Expenses PRIMARY KEY,
        ExpenseDate DATETIME2(0) NOT NULL,
        Amount DECIMAL(18,2) NOT NULL CONSTRAINT CK_Expenses_Amount CHECK (Amount > 0),
        CategoryId INT NULL,
        Description NVARCHAR(500) NULL,
        PaymentMethod NVARCHAR(100) NULL,
        CreatedAt DATETIME2(0) NOT NULL CONSTRAINT DF_Expenses_CreatedAt DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_Expenses_Categories FOREIGN KEY (CategoryId) REFERENCES dbo.Categories(Id) ON DELETE SET NULL
    );
END;

IF OBJECT_ID(N'dbo.Budgets', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Budgets
    (
        Month INT NOT NULL CONSTRAINT CK_Budgets_Month CHECK (Month BETWEEN 1 AND 12),
        Year INT NOT NULL CONSTRAINT CK_Budgets_Year CHECK (Year BETWEEN 2000 AND 9999),
        Amount DECIMAL(18,2) NOT NULL CONSTRAINT CK_Budgets_Amount CHECK (Amount >= 0),
        CONSTRAINT PK_Budgets PRIMARY KEY (Year, Month)
    );
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE Name = N'Food & dining')
    INSERT INTO dbo.Categories (Name) VALUES (N'Food & dining');
IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE Name = N'Transport')
    INSERT INTO dbo.Categories (Name) VALUES (N'Transport');
IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE Name = N'Housing')
    INSERT INTO dbo.Categories (Name) VALUES (N'Housing');
IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE Name = N'Shopping')
    INSERT INTO dbo.Categories (Name) VALUES (N'Shopping');
IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE Name = N'Utilities')
    INSERT INTO dbo.Categories (Name) VALUES (N'Utilities');
IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE Name = N'Health')
    INSERT INTO dbo.Categories (Name) VALUES (N'Health');
IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE Name = N'Entertainment')
    INSERT INTO dbo.Categories (Name) VALUES (N'Entertainment');
IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE Name = N'Other')
    INSERT INTO dbo.Categories (Name) VALUES (N'Other');
