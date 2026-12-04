-- Categories
CREATE TABLE Categories (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Name        NVARCHAR(50) NOT NULL UNIQUE
);

-- Expenses
CREATE TABLE Expenses (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    Amount        DECIMAL(18,2) NOT NULL CHECK (Amount > 0),
    CategoryId    INT NOT NULL,
    ExpenseDate   DATE NOT NULL,
    Description   NVARCHAR(200) NULL,
    PaymentMethod NVARCHAR(20) NOT NULL,
    CONSTRAINT FK_Expenses_Categories
        FOREIGN KEY (CategoryId) REFERENCES Categories(Id)
);

-- Incomes
CREATE TABLE Incomes (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Amount      DECIMAL(18,2) NOT NULL CHECK (Amount > 0),
    Source      NVARCHAR(50) NOT NULL,
    IncomeDate  DATE NOT NULL,
    Description NVARCHAR(200) NULL
);

-- Budgets
CREATE TABLE Budgets (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    CategoryId  INT NOT NULL,
    [Month]     INT NOT NULL CHECK ([Month] BETWEEN 1 AND 12),
    [Year]      INT NOT NULL,
    LimitAmount DECIMAL(18,2) NOT NULL CHECK (LimitAmount > 0),
    CONSTRAINT FK_Budgets_Categories
        FOREIGN KEY (CategoryId) REFERENCES Categories(Id),
    CONSTRAINT UQ_Budgets_Category_Month_Year
        UNIQUE (CategoryId, [Month], [Year])
);