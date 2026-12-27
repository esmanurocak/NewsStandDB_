USE master;
GO

IF DB_ID('NewsstandDB') IS NOT NULL
BEGIN
    ALTER DATABASE NewsstandDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE NewsstandDB;
END
GO

CREATE DATABASE NewsstandDB;
GO

USE NewsstandDB;
GO

CREATE TABLE Customers
(
    CustomerID  INT IDENTITY(1,1) NOT NULL,
    FirstName   NVARCHAR(50)      NOT NULL,
    LastName    NVARCHAR(50)      NOT NULL,
    Phone       VARCHAR(20)       NOT NULL,
    Email       NVARCHAR(100)     NULL,
    Address     NVARCHAR(250)     NOT NULL,

    CONSTRAINT PK_Customers PRIMARY KEY (CustomerID),
    CONSTRAINT UQ_Customers_Phone UNIQUE (Phone)
);
GO

CREATE INDEX IX_Customers_LastName_FirstName ON Customers (LastName, FirstName);
GO

CREATE TABLE Publications
(
    PublicationID    INT IDENTITY(1,1) NOT NULL,
    Title            NVARCHAR(100)     NOT NULL,
    PublicationType  NVARCHAR(20)      NOT NULL,
    Publisher        NVARCHAR(100)     NOT NULL,
    MonthlyPrice     DECIMAL(10,2)     NOT NULL,

    CONSTRAINT PK_Publications PRIMARY KEY (PublicationID),
    CONSTRAINT UQ_Publications_Title UNIQUE (Title),
    CONSTRAINT CK_Publications_PublicationType CHECK (PublicationType IN ('Newspaper', 'Magazine')),
    CONSTRAINT CK_Publications_MonthlyPrice CHECK (MonthlyPrice > 0)
);
GO

CREATE TABLE Subscriptions
(
    SubscriptionID  INT IDENTITY(1,1) NOT NULL,
    CustomerID      INT               NOT NULL,
    PublicationID   INT               NOT NULL,
    StartDate       DATE              NOT NULL,
    DurationMonths  INT               NOT NULL,
    EndDate         DATE              NOT NULL,
    TotalPrice      DECIMAL(10,2)     NOT NULL,
    Status          NVARCHAR(20)      NOT NULL CONSTRAINT DF_Subscriptions_Status DEFAULT ('Active'),
    PaymentStatus   NVARCHAR(20)      NOT NULL CONSTRAINT DF_Subscriptions_PaymentStatus DEFAULT ('Unpaid'),

    CONSTRAINT PK_Subscriptions PRIMARY KEY (SubscriptionID),
    CONSTRAINT FK_Subscriptions_Customers FOREIGN KEY (CustomerID) REFERENCES Customers (CustomerID),
    CONSTRAINT FK_Subscriptions_Publications FOREIGN KEY (PublicationID) REFERENCES Publications (PublicationID),
    CONSTRAINT CK_Subscriptions_DurationMonths CHECK (DurationMonths IN (1, 3, 6, 12)),
    CONSTRAINT CK_Subscriptions_Status CHECK (Status IN ('Active', 'Cancelled')),
    CONSTRAINT CK_Subscriptions_PaymentStatus CHECK (PaymentStatus IN ('Unpaid', 'Paid'))
);
GO

CREATE INDEX IX_Subscriptions_CustomerID ON Subscriptions (CustomerID);
GO

CREATE TABLE Users
(
    UserID     INT IDENTITY(1,1) NOT NULL,
    Username   NVARCHAR(50)      NOT NULL,
    Password   NVARCHAR(50)      NOT NULL,
    CanRead    BIT               NOT NULL CONSTRAINT DF_Users_CanRead   DEFAULT (1),
    CanInsert  BIT               NOT NULL CONSTRAINT DF_Users_CanInsert DEFAULT (0),
    CanUpdate  BIT               NOT NULL CONSTRAINT DF_Users_CanUpdate DEFAULT (0),
    CanDelete  BIT               NOT NULL CONSTRAINT DF_Users_CanDelete DEFAULT (0),

    CONSTRAINT PK_Users PRIMARY KEY (UserID),
    CONSTRAINT UQ_Users_Username UNIQUE (Username)
);
GO

CREATE TABLE DeletedCustomerRecords
(
    DeletedID    INT IDENTITY(1,1) NOT NULL,
    CustomerID   INT               NOT NULL,
    FirstName    NVARCHAR(50)      NOT NULL,
    LastName     NVARCHAR(50)      NOT NULL,
    Phone        VARCHAR(20)       NOT NULL,
    Email        NVARCHAR(100)     NULL,
    Address      NVARCHAR(250)     NOT NULL,
    DeletedDate  DATETIME          NOT NULL CONSTRAINT DF_DeletedCustomerRecords_DeletedDate DEFAULT (GETDATE()),

    CONSTRAINT PK_DeletedCustomerRecords PRIMARY KEY (DeletedID)
);
GO

CREATE TABLE DeletedSubscriptionRecords
(
    DeletedID       INT IDENTITY(1,1) NOT NULL,
    SubscriptionID  INT               NOT NULL,
    CustomerID      INT               NOT NULL,
    PublicationID   INT               NOT NULL,
    StartDate       DATE              NOT NULL,
    DurationMonths  INT               NOT NULL,
    EndDate         DATE              NOT NULL,
    TotalPrice      DECIMAL(10,2)     NOT NULL,
    Status          NVARCHAR(20)      NOT NULL,
    PaymentStatus   NVARCHAR(20)      NOT NULL,
    DeletedDate     DATETIME          NOT NULL CONSTRAINT DF_DeletedSubscriptionRecords_DeletedDate DEFAULT (GETDATE()),

    CONSTRAINT PK_DeletedSubscriptionRecords PRIMARY KEY (DeletedID)
);
GO
