IF OBJECT_ID('InventoryMovements') IS NOT NULL DROP TABLE InventoryMovements;
IF OBJECT_ID('SaleHistories') IS NOT NULL DROP TABLE SaleHistories;
IF OBJECT_ID('InvoiceDetails') IS NOT NULL DROP TABLE InvoiceDetails;
IF OBJECT_ID('Invoices') IS NOT NULL DROP TABLE Invoices;
IF OBJECT_ID('PurchaseDetails') IS NOT NULL DROP TABLE PurchaseDetails;
IF OBJECT_ID('Purchases') IS NOT NULL DROP TABLE Purchases;
IF OBJECT_ID('Articles') IS NOT NULL DROP TABLE Articles;
IF OBJECT_ID('PaymentTypes') IS NOT NULL DROP TABLE PaymentTypes;
IF OBJECT_ID('ExchangeRates') IS NOT NULL DROP TABLE ExchangeRates;
IF OBJECT_ID('Currencies') IS NOT NULL DROP TABLE Currencies;
IF OBJECT_ID('Customers') IS NOT NULL DROP TABLE Customers;
IF OBJECT_ID('Providers') IS NOT NULL DROP TABLE Providers;
IF OBJECT_ID('Families') IS NOT NULL DROP TABLE Families;
IF OBJECT_ID('AppUsers') IS NOT NULL DROP TABLE AppUsers;
IF OBJECT_ID('Roles') IS NOT NULL DROP TABLE Roles;
IF OBJECT_ID('Enterprises') IS NOT NULL DROP TABLE Enterprises;

IF OBJECT_ID('EnterpriseCodeSeq') IS NOT NULL DROP SEQUENCE EnterpriseCodeSeq;
IF OBJECT_ID('RoleCodeSeq') IS NOT NULL DROP SEQUENCE RoleCodeSeq;
IF OBJECT_ID('UserCodeSeq') IS NOT NULL DROP SEQUENCE UserCodeSeq;
IF OBJECT_ID('FamilyCodeSeq') IS NOT NULL DROP SEQUENCE FamilyCodeSeq;
IF OBJECT_ID('ProviderCodeSeq') IS NOT NULL DROP SEQUENCE ProviderCodeSeq;
IF OBJECT_ID('CustomerCodeSeq') IS NOT NULL DROP SEQUENCE CustomerCodeSeq;
IF OBJECT_ID('CurrencyCodeSeq') IS NOT NULL DROP SEQUENCE CurrencyCodeSeq;
IF OBJECT_ID('ExchangeRateCodeSeq') IS NOT NULL DROP SEQUENCE ExchangeRateCodeSeq;
IF OBJECT_ID('PaymentTypeCodeSeq') IS NOT NULL DROP SEQUENCE PaymentTypeCodeSeq;
IF OBJECT_ID('ArticleCodeSeq') IS NOT NULL DROP SEQUENCE ArticleCodeSeq;
IF OBJECT_ID('InvoiceNumberSeq') IS NOT NULL DROP SEQUENCE InvoiceNumberSeq;
IF OBJECT_ID('PurchaseNumberSeq') IS NOT NULL DROP SEQUENCE PurchaseNumberSeq;
IF OBJECT_ID('SaleHistoryCodeSeq') IS NOT NULL DROP SEQUENCE SaleHistoryCodeSeq;
GO

CREATE SEQUENCE EnterpriseCodeSeq     START WITH 1000000  INCREMENT BY 1;
CREATE SEQUENCE RoleCodeSeq           START WITH 2000000  INCREMENT BY 1;
CREATE SEQUENCE UserCodeSeq           START WITH 3000000  INCREMENT BY 1;
CREATE SEQUENCE FamilyCodeSeq         START WITH 4000000  INCREMENT BY 1;
CREATE SEQUENCE ProviderCodeSeq       START WITH 5000000  INCREMENT BY 1;
CREATE SEQUENCE CustomerCodeSeq       START WITH 6000000  INCREMENT BY 1;
CREATE SEQUENCE CurrencyCodeSeq       START WITH 7000000  INCREMENT BY 1;
CREATE SEQUENCE ExchangeRateCodeSeq   START WITH 8000000  INCREMENT BY 1;
CREATE SEQUENCE PaymentTypeCodeSeq    START WITH 9000000  INCREMENT BY 1;
CREATE SEQUENCE ArticleCodeSeq        START WITH 10000000 INCREMENT BY 1;
CREATE SEQUENCE InvoiceNumberSeq      START WITH 11000000 INCREMENT BY 1;
CREATE SEQUENCE PurchaseNumberSeq     START WITH 12000000 INCREMENT BY 1;
CREATE SEQUENCE SaleHistoryCodeSeq    START WITH 13000000 INCREMENT BY 1;
GO

CREATE TABLE Enterprises (
    Id INT IDENTITY PRIMARY KEY,
    EnterpriseCode BIGINT NOT NULL,
    ComercialName NVARCHAR(100),
    FiscalName NVARCHAR(100),
    Slogan NVARCHAR(150),
    EnterpriseOwner NVARCHAR(100),
    FiscalIdentification NVARCHAR(50),
    Address NVARCHAR(200),
    Phone NVARCHAR(25),
    Email NVARCHAR(100),
    Website NVARCHAR(100)
);
GO

CREATE TABLE Roles (
    Id INT IDENTITY PRIMARY KEY,
    RoleCode BIGINT NOT NULL,
    Name NVARCHAR(50) NOT NULL
);
GO

CREATE TABLE AppUsers (
    Id INT IDENTITY PRIMARY KEY,
    UserCode BIGINT NOT NULL,
    FirstName NVARCHAR(50),
    LastName NVARCHAR(50),
    UserName NVARCHAR(50) NOT NULL,
    PasswordHash NVARCHAR(500) NOT NULL,
    Email NVARCHAR(100),
    Phone NVARCHAR(25),
    Address NVARCHAR(200),
    RoleId INT NOT NULL,
	CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
	LastLoginAt DATETIME NULL,
    CONSTRAINT FK_AppUsers_RoleId FOREIGN KEY (RoleId) REFERENCES Roles(Id)
);
GO

CREATE TABLE Families (
    Id INT IDENTITY PRIMARY KEY,
    FamilyCode BIGINT NOT NULL,
    Name NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE Providers (
    Id INT IDENTITY PRIMARY KEY,
    ProviderCode BIGINT NOT NULL,
    Name NVARCHAR(100),
    Address NVARCHAR(200),
    Phone NVARCHAR(25)
);
GO

CREATE TABLE Customers (
    Id INT IDENTITY PRIMARY KEY,
    CustomerCode BIGINT NOT NULL,
    FirstName NVARCHAR(50),
    LastName NVARCHAR(50),
    Address NVARCHAR(200),
    Phone NVARCHAR(25),
	IsDefault BIT NOT NULL DEFAULT 0
);
GO

CREATE TABLE Currencies (
    Id INT IDENTITY PRIMARY KEY,
    CurrencyCode BIGINT NOT NULL,
    Name NVARCHAR(20),
    IsPrimary BIT NOT NULL DEFAULT 0
);
GO

CREATE TABLE ExchangeRates (
    Id INT IDENTITY PRIMARY KEY,
    ExchangeRateCode BIGINT NOT NULL,
    CurrencyId INT NOT NULL,
    Rate DECIMAL(18,4) NOT NULL,
    Date DATE DEFAULT GETDATE(),
    CONSTRAINT FK_ExchangeRates_CurrencyId FOREIGN KEY (CurrencyId) REFERENCES Currencies(Id)
);
GO

CREATE TABLE PaymentTypes (
    Id INT IDENTITY PRIMARY KEY,
    PaymentTypeCode BIGINT NOT NULL,
    Name NVARCHAR(50) NOT NULL
);
GO

CREATE TABLE Articles (
    Id INT IDENTITY PRIMARY KEY,
    ArticleCode BIGINT NOT NULL,
    Name NVARCHAR(100),
    Description NVARCHAR(200),
    Price DECIMAL(18,2) NOT NULL,
    FamilyId INT NOT NULL,
    Stock INT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Articles_FamilyId FOREIGN KEY (FamilyId) REFERENCES Families(Id)
);
GO

CREATE TABLE Invoices (
    Id INT IDENTITY PRIMARY KEY,
    InvoiceNumber BIGINT NOT NULL,
    CustomerId INT NULL,
    UserId INT NOT NULL,
    InvoiceDate DATETIME DEFAULT GETDATE(),
    CurrencyId INT NOT NULL DEFAULT 1,
    PaymentTypeId INT NOT NULL DEFAULT 1,
    Subtotal DECIMAL(18,2) NOT NULL DEFAULT 0,
    Discount DECIMAL(18,2) NOT NULL DEFAULT 0,
    IVA DECIMAL(18,2) NOT NULL DEFAULT 0,
    Total DECIMAL(18,2) NOT NULL DEFAULT 0,
	Canceled BIT DEFAULT 0,
    CONSTRAINT FK_Invoices_CustomerId FOREIGN KEY (CustomerId) REFERENCES Customers(Id),
    CONSTRAINT FK_Invoices_UserId FOREIGN KEY (UserId) REFERENCES AppUsers(Id),
    CONSTRAINT FK_Invoices_CurrencyId FOREIGN KEY (CurrencyId) REFERENCES Currencies(Id),
    CONSTRAINT FK_Invoices_PaymentTypeId FOREIGN KEY (PaymentTypeId) REFERENCES PaymentTypes(Id)
);
GO

CREATE TABLE InvoiceDetails (
    Id INT IDENTITY PRIMARY KEY,
    InvoiceId INT NOT NULL,
    ArticleId INT NOT NULL,
    Quantity INT NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    Discount DECIMAL(18,2) NOT NULL DEFAULT 0,
    IVA DECIMAL(18,2) NOT NULL DEFAULT 0,
    LineTotal DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_InvoiceDetails_InvoiceId FOREIGN KEY (InvoiceId) REFERENCES Invoices(Id),
    CONSTRAINT FK_InvoiceDetails_ArticleId FOREIGN KEY (ArticleId) REFERENCES Articles(Id)
);
GO

CREATE TABLE Purchases (
    Id INT IDENTITY PRIMARY KEY,
    PurchaseNumber BIGINT NOT NULL,
    ProviderId INT NOT NULL,
    UserId INT NOT NULL,
    PurchaseDate DATETIME DEFAULT GETDATE(),
    CurrencyId INT NOT NULL DEFAULT 1,
    PaymentTypeId INT NOT NULL DEFAULT 1,
    Subtotal DECIMAL(18,2) NOT NULL DEFAULT 0,
    Discount DECIMAL(18,2) NOT NULL DEFAULT 0,
    IVA DECIMAL(18,2) NOT NULL DEFAULT 0,
    Total DECIMAL(18,2) NOT NULL DEFAULT 0,
	Canceled BIT DEFAULT 0,
    CONSTRAINT FK_Purchases_ProviderId FOREIGN KEY (ProviderId) REFERENCES Providers(Id),
    CONSTRAINT FK_Purchases_UserId FOREIGN KEY (UserId) REFERENCES AppUsers(Id),
	CONSTRAINT FK_Purchases_CurrencyId FOREIGN KEY (CurrencyId) REFERENCES Currencies(Id),
	CONSTRAINT FK_Purchases_PaymentTypeId FOREIGN KEY (PaymentTypeId) REFERENCES PaymentTypes(Id)
);
GO

CREATE TABLE PurchaseDetails (
    Id INT IDENTITY PRIMARY KEY,
    PurchaseId INT NOT NULL,
    ArticleId INT NOT NULL,
    Quantity INT NOT NULL,
    Price DECIMAL(18,2),
	Discount DECIMAL(18,2) NOT NULL DEFAULT 0,
	IVA DECIMAL(18,2) NOT NULL DEFAULT 0,
    LineTotal DECIMAL(18,2),
    CONSTRAINT FK_PurchaseDetails_PurchaseId FOREIGN KEY (PurchaseId) REFERENCES Purchases(Id),
    CONSTRAINT FK_PurchaseDetails_ArticleId FOREIGN KEY (ArticleId) REFERENCES Articles(Id)
);
GO

CREATE TABLE SaleHistories (
    Id INT IDENTITY PRIMARY KEY,
	SaleHistoryCode BIGINT NOT NULL,
    InvoiceId INT NOT NULL,
    Pending DECIMAL(18,2) NOT NULL,
    Paid CHAR(1) NOT NULL,
    RecordedDate DATETIME DEFAULT GETDATE(),
	Canceled BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_SaleHistories_InvoiceId FOREIGN KEY (InvoiceId) REFERENCES Invoices(Id)
);
GO

CREATE TABLE InventoryMovements (
    Id INT IDENTITY PRIMARY KEY,
    ArticleId INT NOT NULL,
    MovementType NVARCHAR(10) NOT NULL, -- 'IN' / 'OUT'
    Quantity INT NOT NULL,
    ReferenceId INT NULL,
    MovementDate DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_InventoryMovements_ArticleId FOREIGN KEY (ArticleId) REFERENCES Articles(Id)
);
GO

CREATE OR ALTER PROCEDURE GetAll_Enterprises
AS
BEGIN
    SELECT * FROM Enterprises;
END
GO

CREATE OR ALTER PROCEDURE Insert_Enterprise
    @EnterpriseCode BIGINT,
    @ComercialName NVARCHAR(100),
    @FiscalName NVARCHAR(100),
    @Slogan NVARCHAR(150),
    @EnterpriseOwner NVARCHAR(100),
    @FiscalIdentification NVARCHAR(50),
    @Address NVARCHAR(200),
    @Phone NVARCHAR(25),
    @Email NVARCHAR(100),
    @Website NVARCHAR(100)
AS
BEGIN
    INSERT INTO Enterprises (EnterpriseCode, ComercialName, FiscalName, Slogan, EnterpriseOwner, FiscalIdentification, Address, Phone, Email, Website)
    VALUES (@EnterpriseCode, @ComercialName, @FiscalName, @Slogan, @EnterpriseOwner, @FiscalIdentification, @Address, @Phone, @Email, @Website);
END
GO

CREATE OR ALTER PROCEDURE Update_Enterprise
    @EnterpriseCode BIGINT,
    @ComercialName NVARCHAR(100),
    @FiscalName NVARCHAR(100),
    @Slogan NVARCHAR(150),
    @EnterpriseOwner NVARCHAR(100),
    @FiscalIdentification NVARCHAR(50),
    @Address NVARCHAR(200),
    @Phone NVARCHAR(25),
    @Email NVARCHAR(100),
    @Website NVARCHAR(100)
AS
BEGIN
    UPDATE Enterprises
    SET ComercialName = @ComercialName,
        FiscalName = @FiscalName,
        Slogan = @Slogan,
        EnterpriseOwner = @EnterpriseOwner,
        FiscalIdentification = @FiscalIdentification,
        Address = @Address,
        Phone = @Phone,
        Email = @Email,
        Website = @Website
    WHERE EnterpriseCode = @EnterpriseCode;
END
GO

CREATE OR ALTER PROCEDURE Delete_Enterprise
    @EnterpriseCode BIGINT
AS
BEGIN
    DELETE FROM Enterprises WHERE EnterpriseCode = @EnterpriseCode;
END
GO

CREATE OR ALTER PROCEDURE GetAll_Roles
AS
BEGIN
    SELECT * FROM Roles;
END
GO

CREATE OR ALTER PROCEDURE Insert_Role
    @Name NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Roles (RoleCode, Name)
    VALUES (NEXT VALUE FOR RoleCodeSeq, @Name);
END
GO

CREATE OR ALTER PROCEDURE Update_Role
    @RoleCode BIGINT,
    @Name NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Roles
    SET Name = @Name
    WHERE RoleCode = @RoleCode;
END
GO

CREATE OR ALTER PROCEDURE Delete_Role
    @RoleCode BIGINT
AS
BEGIN
    DELETE FROM Roles WHERE RoleCode = @RoleCode;
END
GO

CREATE OR ALTER PROCEDURE Get_AppUser_ById
    @UserId INT
AS
BEGIN
    SELECT 
        Id,
        UserCode,
        FirstName,
        LastName,
        UserName,
        Email,
        Phone,
        Address,
        RoleId
    FROM AppUsers
    WHERE Id = @UserId;
END
GO

CREATE OR ALTER PROCEDURE GetAll_AppUsers
AS
BEGIN
    SELECT 
        U.Id,
        U.UserCode,
        U.FirstName,
        U.LastName,
        U.UserName,
        U.PasswordHash,
        U.Email,
        U.Phone,
        U.Address,
        U.RoleId,
        R.Name AS RoleName
    FROM AppUsers U
    INNER JOIN Roles R ON U.RoleId = R.Id;
END
GO

CREATE OR ALTER PROCEDURE Insert_AppUser
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50),
    @UserName NVARCHAR(50),
    @PasswordHash NVARCHAR(500),
    @Email NVARCHAR(100),
    @Phone NVARCHAR(25),
    @Address NVARCHAR(200),
    @RoleId INT
AS
BEGIN
    INSERT INTO AppUsers (UserCode, FirstName, LastName, UserName, PasswordHash, Email, Phone, Address, RoleId)
    VALUES (NEXT VALUE FOR UserCodeSeq, @FirstName, @LastName, @UserName, @PasswordHash, @Email, @Phone, @Address, @RoleId);
END
GO

CREATE OR ALTER PROCEDURE Update_AppUser
    @UserCode BIGINT,
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50),
    @UserName NVARCHAR(50),
    @PasswordHash NVARCHAR(500),
    @Email NVARCHAR(100),
    @Phone NVARCHAR(25),
    @Address NVARCHAR(200),
    @RoleId INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE AppUsers
    SET
        FirstName = @FirstName,
        LastName = @LastName,
        UserName = @UserName,
        PasswordHash = @PasswordHash,
        Email = @Email,
        Phone = @Phone,
        Address = @Address,
        RoleId = @RoleId
    WHERE UserCode = @UserCode;
END
GO

CREATE OR ALTER PROCEDURE Update_AppUser_Profile
    @UserId INT,
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50),
    @UserName NVARCHAR(50),
    @Email NVARCHAR(100),
    @Phone NVARCHAR(25),
    @Address NVARCHAR(200)
AS
BEGIN
    UPDATE AppUsers
    SET
        FirstName = @FirstName,
        LastName = @LastName,
        UserName = @UserName,
        Email = @Email,
        Phone = @Phone,
        Address = @Address
    WHERE Id = @UserId;
END
GO

CREATE OR ALTER PROCEDURE Update_AppUser_Password
    @UserId INT,
    @CurrentPasswordHash NVARCHAR(500),
    @NewPasswordHash NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1 FROM AppUsers
        WHERE Id = @UserId AND PasswordHash = @CurrentPasswordHash
    )
    BEGIN
        RAISERROR('Contraseña actual incorrecta.',16,1);
        RETURN;
    END

    UPDATE AppUsers
    SET PasswordHash = @NewPasswordHash
    WHERE Id = @UserId;
END
GO

CREATE OR ALTER PROCEDURE Delete_AppUser
    @UserCode BIGINT
AS
BEGIN
    DELETE FROM AppUsers WHERE UserCode = @UserCode;
END
GO

CREATE OR ALTER PROCEDURE SignUp_AppUser
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50),
    @UserName NVARCHAR(50),
    @PasswordHash NVARCHAR(500),
    @Email NVARCHAR(100),
    @Phone NVARCHAR(25),
    @Address NVARCHAR(200),
    @RoleId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1 FROM AppUsers 
        WHERE UserName = @UserName OR Email = @Email
    )
    BEGIN
        RAISERROR('El usuario o email ya existe.',16,1);
        RETURN;
    END

    INSERT INTO AppUsers
        (
            UserCode,
            FirstName,
            LastName,
            UserName,
            PasswordHash,
            Email,
            Phone,
            Address,
            RoleId
        )
    VALUES
        (
            NEXT VALUE FOR UserCodeSeq,
            @FirstName,
            @LastName,
            @UserName,
            @PasswordHash,
            @Email,
            @Phone,
            @Address,
            @RoleId
        );
END
GO

CREATE OR ALTER PROCEDURE Login_AppUser
    @UserOrEmail NVARCHAR(100),
    @PasswordHash NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @UserId INT;

    SELECT @UserId = Id
    FROM AppUsers
    WHERE 
        (UserName = @UserOrEmail OR Email = @UserOrEmail)
        AND PasswordHash = @PasswordHash;

    IF @UserId IS NULL
    BEGIN
        RAISERROR('Credenciales inválidas.',16,1);
        RETURN;
    END

    UPDATE AppUsers
    SET LastLoginAt = GETDATE()
    WHERE Id = @UserId;

    SELECT 
        U.Id,
        U.UserCode,
        U.FirstName,
        U.LastName,
        U.UserName,
        U.Email,
        U.RoleId,
        R.Name AS RoleName,
        U.CreatedAt,
        U.LastLoginAt
    FROM AppUsers U
    INNER JOIN Roles R ON U.RoleId = R.Id
    WHERE U.Id = @UserId;
END
GO

CREATE OR ALTER PROCEDURE GetAll_Families
AS
BEGIN
    SELECT * FROM Families;
END
GO

CREATE OR ALTER PROCEDURE Insert_Family
    @Name NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Families (FamilyCode, Name)
    VALUES (NEXT VALUE FOR FamilyCodeSeq, @Name);
END
GO

CREATE OR ALTER PROCEDURE Update_Family
    @FamilyCode BIGINT,
    @Name NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Families
    SET Name = @Name
    WHERE FamilyCode = @FamilyCode;
END
GO

CREATE OR ALTER PROCEDURE Delete_Family
    @FamilyCode BIGINT
AS
BEGIN
    DELETE FROM Families WHERE FamilyCode = @FamilyCode;
END
GO

CREATE OR ALTER PROCEDURE GetAll_Providers
AS
BEGIN
    SELECT * FROM Providers;
END
GO

CREATE OR ALTER PROCEDURE Insert_Provider
    @Name NVARCHAR(100),
    @Address NVARCHAR(200),
    @Phone NVARCHAR(25)
AS
BEGIN
    INSERT INTO Providers (ProviderCode, Name, Address, Phone)
    VALUES (NEXT VALUE FOR ProviderCodeSeq, @Name, @Address, @Phone);
END
GO

CREATE OR ALTER PROCEDURE Update_Provider
    @ProviderCode BIGINT,
    @Name NVARCHAR(100),
    @Address NVARCHAR(200),
    @Phone NVARCHAR(25)
AS
BEGIN
    UPDATE Providers
    SET Name = @Name,
        Address = @Address,
        Phone = @Phone
    WHERE ProviderCode = @ProviderCode;
END
GO

CREATE OR ALTER PROCEDURE Delete_Provider
    @ProviderCode BIGINT
AS
BEGIN
    DELETE FROM Providers WHERE ProviderCode = @ProviderCode;
END
GO

CREATE OR ALTER PROCEDURE GetAll_Customers
AS
BEGIN
    SELECT * FROM Customers;
END
GO

Create Or Alter Procedure Insert_Customer
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50),
    @Address NVARCHAR(200),
    @Phone NVARCHAR(25)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Customers (CustomerCode, FirstName, LastName, Address, Phone)
    VALUES (NEXT VALUE FOR CustomerCodeSeq, @FirstName, @LastName, @Address, @Phone);
END
GO

CREATE OR ALTER PROCEDURE Update_Customer
    @CustomerCode BIGINT,
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50),
    @Address NVARCHAR(200),
    @Phone NVARCHAR(25)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Customers
    SET FirstName = @FirstName,
        LastName = @LastName,
        Address = @Address,
        Phone = @Phone
    WHERE CustomerCode = @CustomerCode;
END
GO

CREATE OR ALTER PROCEDURE Delete_Customer
    @CustomerCode BIGINT
AS
BEGIN
    DELETE FROM Customers WHERE CustomerCode = @CustomerCode;
END
GO

CREATE OR ALTER TRIGGER trg_Customers_PreventDeleteDefault
ON Customers
INSTEAD OF DELETE
AS
BEGIN
    IF EXISTS (SELECT 1 FROM deleted WHERE IsDefault = 1)
    BEGIN
        RAISERROR('No se puede eliminar el cliente contado.',16,1);
        RETURN;
    END

    DELETE FROM Customers
    WHERE Id IN (SELECT Id FROM deleted);
END
GO

CREATE OR ALTER PROCEDURE GetAll_Currencies
AS
BEGIN
    SELECT * FROM Currencies;
END
GO

CREATE OR ALTER PROCEDURE Insert_Currency
    @Name NVARCHAR(20),
    @IsPrimary BIT
AS
BEGIN
    INSERT INTO Currencies (CurrencyCode, Name, IsPrimary)
    VALUES (NEXT VALUE FOR CurrencyCodeSeq, @Name, @IsPrimary);
END
GO

CREATE OR ALTER PROCEDURE Update_Currency
    @CurrencyCode BIGINT,
    @Name NVARCHAR(20),
    @IsPrimary BIT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Currencies
    SET Name = @Name,
        IsPrimary = @IsPrimary
    WHERE CurrencyCode = @CurrencyCode;
END
GO

CREATE OR ALTER PROCEDURE Delete_Currency
    @CurrencyCode BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM Currencies WHERE CurrencyCode = @CurrencyCode;
END
GO

CREATE OR ALTER PROCEDURE GetAll_ExchangeRates
AS
BEGIN
    SELECT
        ER.ExchangeRateCode,
        ER.CurrencyId,
        C.CurrencyCode,
        C.Name AS CurrencyName,
        ER.Rate,
        ER.Date
    FROM ExchangeRates ER
    INNER JOIN Currencies C ON ER.CurrencyId = C.Id
    ORDER BY ER.Date DESC;
END
GO

CREATE OR ALTER PROCEDURE Insert_ExchangeRate
    @CurrencyId INT,
    @Rate DECIMAL(18,4),
    @Date DATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO ExchangeRates(ExchangeRateCode, CurrencyId, Rate, Date)
	VALUES (NEXT VALUE FOR ExchangeRateCodeSeq, @CurrencyId, @Rate, @Date);
END
GO

CREATE OR ALTER PROCEDURE Update_ExchangeRate
    @ExchangeRateCode BIGINT,
    @CurrencyId INT,
    @Rate DECIMAL(18,4),
    @Date DATE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE ExchangeRates
    SET
        CurrencyId = @CurrencyId,
        Rate = @Rate,
        Date = @Date
    WHERE ExchangeRateCode = @ExchangeRateCode;
END
GO

CREATE OR ALTER PROCEDURE Delete_ExchangeRate
    @ExchangeRateCode BIGINT
AS
BEGIN
    DELETE FROM ExchangeRates WHERE ExchangeRateCode = @ExchangeRateCode;
END
GO

CREATE OR ALTER PROCEDURE GetAll_PaymentTypes
AS
BEGIN
    SELECT * FROM PaymentTypes;
END
GO

CREATE OR ALTER PROCEDURE Insert_PaymentType
    @Name NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO PaymentTypes (PaymentTypeCode, Name)
    VALUES (NEXT VALUE FOR PaymentTypeCodeSeq, @Name);
END
GO

CREATE OR ALTER PROCEDURE Update_PaymentType
    @PaymentTypeCode BIGINT,
    @Name NVARCHAR(50)
AS
BEGIN
    UPDATE PaymentTypes
    SET Name = @Name
    WHERE PaymentTypeCode = @PaymentTypeCode;
END
GO

CREATE OR ALTER PROCEDURE Delete_PaymentType
    @PaymentTypeCode BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM Invoices I
        INNER JOIN PaymentTypes PT ON I.PaymentTypeId = PT.Id
        WHERE PT.PaymentTypeCode = @PaymentTypeCode
    )
    BEGIN
        RAISERROR('El tipo de pago está en uso.',16,1);
        RETURN;
    END

    IF EXISTS (
        SELECT 1
        FROM Purchases P
        INNER JOIN PaymentTypes PT ON P.PaymentTypeId = PT.Id
        WHERE PT.PaymentTypeCode = @PaymentTypeCode
    )
    BEGIN
        RAISERROR('El tipo de pago está en uso.',16,1);
        RETURN;
    END

    DELETE FROM PaymentTypes
    WHERE PaymentTypeCode = @PaymentTypeCode;
END
GO

CREATE OR ALTER PROCEDURE GetAll_Articles
AS
BEGIN
    SELECT 
        A.Id,
        A.ArticleCode,
        A.Name,
        A.Description,
        A.Price,
        A.FamilyId,
        F.Name AS FamilyName,
        A.Stock
    FROM Articles A
    INNER JOIN Families F ON A.FamilyId = F.Id;
END
GO

CREATE OR ALTER PROCEDURE Insert_Article
    @Name NVARCHAR(100),
    @Description NVARCHAR(200),
    @Price DECIMAL(18,2),
    @FamilyId INT,
    @Stock INT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Articles (ArticleCode, Name, Description, Price, FamilyId, Stock)
    VALUES (NEXT VALUE FOR ArticleCodeSeq, @Name, @Description, @Price, @FamilyId, @Stock);
END
GO

CREATE OR ALTER PROCEDURE Update_Article
    @ArticleCode BIGINT,
    @Name NVARCHAR(100),
    @Description NVARCHAR(200),
    @Price DECIMAL(18,2),
    @FamilyId INT,
    @Stock INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Articles
    SET 
        Name = @Name,
        Description = @Description,
        Price = @Price,
        FamilyId = @FamilyId,
        Stock = @Stock
    WHERE ArticleCode = @ArticleCode;
END
GO

CREATE OR ALTER PROCEDURE Delete_Article
    @ArticleCode BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM InvoiceDetails D
        INNER JOIN Articles A ON D.ArticleId = A.Id
        WHERE A.ArticleCode = @ArticleCode
    )
    BEGIN
        RAISERROR('El artículo se usa en ventas.',16,1);
        RETURN;
    END

    IF EXISTS (
        SELECT 1
        FROM PurchaseDetails D
        INNER JOIN Articles A ON D.ArticleId = A.Id
        WHERE A.ArticleCode = @ArticleCode
    )
    BEGIN
        RAISERROR('El artículo se usa en compras.',16,1);
        RETURN;
    END

    DELETE FROM Articles
    WHERE ArticleCode = @ArticleCode;
END
GO

CREATE OR ALTER PROCEDURE Get_Invoice_ById
    @Id INT
AS
BEGIN
    SELECT * FROM Invoices WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE GetAll_Invoices
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        I.Id,
        I.InvoiceNumber,
        I.InvoiceDate,
        C.FirstName + ' ' + ISNULL(C.LastName,'') AS CustomerName,
        U.UserName AS UserName,
        Cur.Name AS Currency,
        PT.Name AS PaymentType,
        I.Subtotal,
        I.Discount,
        I.IVA,
        I.Total,
        I.Canceled,
        STUFF((
            SELECT 
                ', ' + A.Name + ' x' + CAST(D.Quantity AS VARCHAR)
            FROM InvoiceDetails D
            INNER JOIN Articles A ON A.Id = D.ArticleId
            WHERE D.InvoiceId = I.Id
            FOR XML PATH(''), TYPE
        ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Articulos
    FROM Invoices I
    LEFT JOIN Customers C ON I.CustomerId = C.Id
    INNER JOIN AppUsers U ON I.UserId = U.Id
    INNER JOIN Currencies Cur ON I.CurrencyId = Cur.Id
    INNER JOIN PaymentTypes PT ON I.PaymentTypeId = PT.Id
    ORDER BY I.Id DESC;
END
GO

CREATE OR ALTER PROCEDURE GetAll_InvoiceDetails
    @InvoiceId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        D.Id,
        D.InvoiceId,
        D.ArticleId,
        A.Name AS ArticleName,
        D.Quantity,
        D.Price,
        D.Discount,
        D.IVA,
        D.LineTotal
    FROM InvoiceDetails D
    INNER JOIN Articles A ON D.ArticleId = A.Id
    WHERE D.InvoiceId = @InvoiceId;
END
GO

CREATE OR ALTER PROCEDURE Insert_Invoice
    @InvoiceNumber BIGINT = NULL,
    @CustomerId INT = NULL,
    @UserId INT,
    @CurrencyId INT,
    @PaymentTypeId INT,
    @Subtotal DECIMAL(18,2),
    @Discount DECIMAL(18,2),
    @IVA DECIMAL(18,2),
    @Total DECIMAL(18,2),
    @NewId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @InvoiceNumber IS NULL
            SET @InvoiceNumber = NEXT VALUE FOR InvoiceNumberSeq;

        IF @CustomerId IS NULL
        BEGIN
            SELECT @CustomerId = Id
            FROM Customers
            WHERE IsDefault = 1;
        END

        INSERT INTO Invoices
            (InvoiceNumber, CustomerId, UserId, CurrencyId, PaymentTypeId, Subtotal, Discount, IVA, Total)
        VALUES
            (@InvoiceNumber, @CustomerId, @UserId, @CurrencyId, @PaymentTypeId,
             @Subtotal, @Discount, @IVA, @Total);

        SET @NewId = SCOPE_IDENTITY();

        COMMIT TRANSACTION;
    END TRY
	BEGIN CATCH
		IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;

		DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
		RAISERROR(@ErrMsg, 16, 1);
	END CATCH
END
GO

CREATE OR ALTER PROCEDURE Insert_InvoiceDetail
    @InvoiceId INT,
    @ArticleId INT,
    @Quantity INT,
    @DiscountPct DECIMAL(5,2)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM Invoices WHERE Id = @InvoiceId)
            THROW 50011, 'Factura no existe.', 1;

        IF EXISTS (SELECT 1 FROM Invoices WHERE Id = @InvoiceId AND Canceled = 1)
            THROW 50012, 'Factura cancelada.', 1;

        IF NOT EXISTS (SELECT 1 FROM Articles WHERE Id = @ArticleId)
            THROW 50013, 'Artículo no existe.', 1;

        DECLARE @CurrentStock INT;
        SELECT @CurrentStock = Stock FROM Articles WHERE Id = @ArticleId;

        IF @CurrentStock < @Quantity
            THROW 50014, 'Stock insuficiente.', 1;

        DECLARE @Price DECIMAL(18,2);
        SELECT @Price = Price FROM Articles WHERE Id = @ArticleId;

        DECLARE @Subtotal DECIMAL(18,2) = @Price * @Quantity;
        DECLARE @DiscountAmount DECIMAL(18,2)
            = ROUND(@Subtotal * (@DiscountPct / 100.0), 2);

        DECLARE @Base DECIMAL(18,2) = @Subtotal - @DiscountAmount;
        DECLARE @IVA DECIMAL(18,2) = ROUND(@Base * 0.13, 2);
        DECLARE @LineTotal DECIMAL(18,2) = @Base + @IVA;

        INSERT INTO InvoiceDetails
            (InvoiceId, ArticleId, Quantity, Price, Discount, IVA, LineTotal)
        VALUES
            (@InvoiceId, @ArticleId, @Quantity,
             @Price, @DiscountAmount, @IVA, @LineTotal);

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER TRIGGER trg_InvoiceDetails_AfterInsert
ON InvoiceDetails
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        INSERT INTO InventoryMovements (ArticleId, MovementType, Quantity, ReferenceId)
        SELECT i.ArticleId, 'OUT', i.Quantity, i.InvoiceId
        FROM inserted i;

        UPDATE a
        SET a.Stock = a.Stock - d.Quantity
        FROM Articles a
        INNER JOIN inserted d ON a.Id = d.ArticleId;

        IF EXISTS (SELECT 1 FROM Articles WHERE Stock < 0)
        BEGIN
            RAISERROR('Operación inválida: stock negativo detectado tras venta.',16,1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;

        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrMsg,16,1);
        RETURN;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE Update_Invoice
    @Id INT,
    @CustomerId INT = NULL,
    @UserId INT,
    @CurrencyId INT,
    @PaymentTypeId INT,
    @Subtotal DECIMAL(18,2),
    @Discount DECIMAL(18,2),
    @IVA DECIMAL(18,2),
    @Total DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM Invoices WHERE Id = @Id AND Canceled = 1)
        THROW 50010, 'No se puede modificar una factura cancelada.', 1;

    IF @CustomerId IS NULL
    BEGIN
        SELECT @CustomerId = Id
        FROM Customers
        WHERE IsDefault = 1;
    END

    UPDATE Invoices
    SET
        CustomerId = @CustomerId,
        UserId = @UserId,
        CurrencyId = @CurrencyId,
        PaymentTypeId = @PaymentTypeId,
        Subtotal = @Subtotal,
        Discount = @Discount,
        IVA = @IVA,
        Total = @Total
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE Update_InvoiceDetail
    @Id INT,
    @Quantity INT,
    @Price DECIMAL(18,2),
    @Discount DECIMAL(18,2),
    @IVA DECIMAL(18,2),
    @LineTotal DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM InvoiceDetails d
        INNER JOIN Invoices i ON i.Id = d.InvoiceId
        WHERE d.Id = @Id AND i.Canceled = 1
    )
        THROW 50015, 'No se puede editar una factura cancelada.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE InvoiceDetails
        SET
            Quantity = @Quantity,
            Price = @Price,
            Discount = @Discount,
            IVA = @IVA,
            LineTotal = @LineTotal
        WHERE Id = @Id;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE Delete_InvoiceDetail
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM InvoiceDetails d
        INNER JOIN Invoices i ON i.Id = d.InvoiceId
        WHERE d.Id = @Id AND i.Canceled = 1
    )
        THROW 50016, 'No se pueden eliminar líneas de una factura cancelada.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        DELETE FROM InvoiceDetails WHERE Id = @Id;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE Recalculate_InvoiceTotals
    @InvoiceId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM Invoices WHERE Id = @InvoiceId AND Canceled = 1)
        THROW 50017, 'No se pueden recalcular totales de una factura cancelada.', 1;

    UPDATE Invoices
    SET
        Subtotal = ISNULL(
            (SELECT SUM(Price * Quantity) FROM InvoiceDetails WHERE InvoiceId=@InvoiceId),0),
        Discount = ISNULL(
            (SELECT SUM(Discount) FROM InvoiceDetails WHERE InvoiceId=@InvoiceId),0),
        IVA = ISNULL(
            (SELECT SUM(IVA) FROM InvoiceDetails WHERE InvoiceId=@InvoiceId),0),
        Total = ISNULL(
            (SELECT SUM(LineTotal) FROM InvoiceDetails WHERE InvoiceId=@InvoiceId),0)
    WHERE Id = @InvoiceId;
END
GO

CREATE OR ALTER PROCEDURE Cancel_Invoice
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @Already BIT = (SELECT Canceled FROM Invoices WHERE Id = @Id);
        IF @Already = 1
        BEGIN
            RAISERROR('La factura ya está cancelada.',16,1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        UPDATE Invoices SET Canceled = 1 WHERE Id = @Id;

        INSERT INTO InventoryMovements (ArticleId, MovementType, Quantity, ReferenceId)
        SELECT ArticleId, 'IN', Quantity, InvoiceId
        FROM InvoiceDetails WHERE InvoiceId = @Id;

        UPDATE A
        SET A.Stock = A.Stock + D.Quantity
        FROM Articles A
        INNER JOIN InvoiceDetails D ON A.Id = D.ArticleId
        WHERE D.InvoiceId = @Id;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        DECLARE @Err NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@Err,16,1);
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE Restore_Invoice
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM Invoices WHERE Id = @Id AND Canceled = 1)
            THROW 50020, 'La factura no está cancelada.', 1;

        IF EXISTS (
            SELECT 1
            FROM InvoiceDetails d
            JOIN Articles a ON a.Id = d.ArticleId
            WHERE d.InvoiceId = @Id
              AND a.Stock < d.Quantity
        )
            THROW 50021, 'Stock insuficiente para restaurar la factura.', 1;

        UPDATE Invoices SET Canceled = 0 WHERE Id = @Id;

        INSERT INTO InventoryMovements (ArticleId, MovementType, Quantity, ReferenceId)
        SELECT ArticleId, 'OUT', Quantity, InvoiceId
        FROM InvoiceDetails
        WHERE InvoiceId = @Id;

        UPDATE A
        SET A.Stock = A.Stock - D.Quantity
        FROM Articles A
        JOIN InvoiceDetails D ON A.Id = D.ArticleId
        WHERE D.InvoiceId = @Id;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER TRIGGER trg_InvoiceDetails_AfterUpdate
ON InvoiceDetails
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        INSERT INTO InventoryMovements (ArticleId, MovementType, Quantity, ReferenceId)
        SELECT 
            i.ArticleId,
            CASE WHEN (i.Quantity - d.Quantity) > 0 THEN 'OUT' ELSE 'IN' END,
            ABS(i.Quantity - d.Quantity),
            i.InvoiceId
        FROM inserted AS i
        INNER JOIN deleted AS d ON i.Id = d.Id
        WHERE i.Quantity <> d.Quantity;

        UPDATE A
        SET A.Stock = A.Stock - Diff.DiffQty
        FROM Articles AS A
        INNER JOIN (
            SELECT 
                i.ArticleId,
                SUM(CASE 
                        WHEN (i.Quantity - d.Quantity) > 0 THEN (i.Quantity - d.Quantity) 
                        ELSE -(i.Quantity - d.Quantity) 
                    END) AS DiffQty
            FROM inserted i
            INNER JOIN deleted d ON i.Id = d.Id
            GROUP BY i.ArticleId
        ) AS Diff ON A.Id = Diff.ArticleId;

        IF EXISTS (SELECT 1 FROM Articles WHERE Stock < 0)
        BEGIN
            RAISERROR('Stock negativo detectado tras editar una línea',16,1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        DECLARE @Err NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@Err,16,1);
    END CATCH
END
GO

CREATE OR ALTER TRIGGER trg_InvoiceDetails_AfterDelete
ON InvoiceDetails
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        INSERT INTO InventoryMovements (ArticleId, MovementType, Quantity, ReferenceId)
        SELECT ArticleId, 'IN', Quantity, InvoiceId
        FROM deleted;

        UPDATE A
        SET A.Stock = A.Stock + D.Quantity
        FROM Articles A
        INNER JOIN deleted D ON A.Id = D.ArticleId;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        DECLARE @Err NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@Err,16,1);
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE Get_Purchase_ById
    @Id INT
AS
BEGIN
    SELECT * FROM Purchases WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE Update_Purchase
    @Id INT,
    @ProviderId INT,
    @UserId INT,
    @CurrencyId INT,
    @PaymentTypeId INT,
    @Subtotal DECIMAL(18,2),
    @Discount DECIMAL(18,2),
    @IVA DECIMAL(18,2),
    @Total DECIMAL(18,2)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Purchases WHERE Id=@Id AND Canceled=1)
        THROW 60010,'No se puede modificar una compra cancelada.',1;

    UPDATE Purchases
    SET
        ProviderId = @ProviderId,
        UserId = @UserId,
        CurrencyId = @CurrencyId,
        PaymentTypeId = @PaymentTypeId,
        Subtotal = @Subtotal,
        Discount = @Discount,
        IVA = @IVA,
        Total = @Total
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE Cancel_Purchase
    @PurchaseId INT
AS
BEGIN TRY
    SET NOCOUNT ON;
    BEGIN TRAN;

    IF EXISTS (SELECT 1 FROM Purchases WHERE Id=@PurchaseId AND Canceled=1)
        THROW 50004,'La compra ya está cancelada.',1;

    INSERT INTO InventoryMovements (ArticleId, MovementType, Quantity, ReferenceId)
    SELECT ArticleId,'OUT',Quantity,PurchaseId
    FROM PurchaseDetails
    WHERE PurchaseId=@PurchaseId;

    UPDATE A
    SET A.Stock = A.Stock - D.Quantity
    FROM Articles A
    JOIN PurchaseDetails D ON D.ArticleId=A.Id
    WHERE D.PurchaseId=@PurchaseId;

    IF EXISTS (SELECT 1 FROM Articles WHERE Stock < 0)
        THROW 50005,'Stock negativo al cancelar compra.',1;

    UPDATE Purchases SET Canceled=1 WHERE Id=@PurchaseId;

    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    THROW;
END CATCH;
GO

CREATE OR ALTER PROCEDURE Restore_Purchase
    @PurchaseId INT
AS
BEGIN TRY
    SET NOCOUNT ON;
    BEGIN TRAN;

    IF NOT EXISTS (
        SELECT 1
        FROM Purchases
        WHERE Id = @PurchaseId AND Canceled = 1
    )
        THROW 50008, 'La compra no está cancelada o no existe.', 1;

    IF EXISTS (
        SELECT 1
        FROM PurchaseDetails d
        JOIN Articles a ON a.Id = d.ArticleId
        WHERE d.PurchaseId = @PurchaseId
          AND a.Stock < d.Quantity
    )
        THROW 50009, 'Stock insuficiente para restaurar la compra.', 1;

    INSERT INTO InventoryMovements (ArticleId, MovementType, Quantity, ReferenceId)
    SELECT ArticleId, 'IN', Quantity, PurchaseId
    FROM PurchaseDetails
    WHERE PurchaseId = @PurchaseId;

    UPDATE A
    SET A.Stock = A.Stock + D.Quantity
    FROM Articles A
    JOIN PurchaseDetails D ON D.ArticleId = A.Id
    WHERE D.PurchaseId = @PurchaseId;

    UPDATE Purchases
    SET Canceled = 0
    WHERE Id = @PurchaseId;

    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    THROW;
END CATCH;
GO

CREATE OR ALTER PROCEDURE Update_PurchaseDetail
    @DetailId INT, @Quantity INT, @Price DECIMAL(18,2),
    @Discount DECIMAL(18,2), @IVA DECIMAL(18,2), @LineTotal DECIMAL(18,2)
AS
BEGIN TRY
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1 FROM PurchaseDetails d
        JOIN Purchases p ON p.Id=d.PurchaseId
        WHERE d.Id=@DetailId AND p.Canceled=1
    )
        THROW 50002,'No se puede modificar una compra cancelada.',1;

    UPDATE PurchaseDetails
    SET Quantity=@Quantity, Price=@Price, Discount=@Discount, IVA=@IVA, LineTotal=@LineTotal
    WHERE Id=@DetailId;
END TRY
BEGIN CATCH
    THROW;
END CATCH;
GO

CREATE OR ALTER PROCEDURE Delete_PurchaseDetail
    @DetailId INT
AS
BEGIN TRY
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1 FROM PurchaseDetails d
        JOIN Purchases p ON p.Id=d.PurchaseId
        WHERE d.Id=@DetailId AND p.Canceled=1
    )
        THROW 50003,'No se puede eliminar detalles de una compra cancelada.',1;

    DELETE FROM PurchaseDetails WHERE Id=@DetailId;
END TRY
BEGIN CATCH
    THROW;
END CATCH;
GO

CREATE OR ALTER TRIGGER trg_PurchaseDetails_AfterUpdate
ON PurchaseDetails
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO InventoryMovements (ArticleId, MovementType, Quantity, ReferenceId)
    SELECT
        i.ArticleId,
        CASE WHEN (i.Quantity - d.Quantity) > 0 THEN 'IN' ELSE 'OUT' END,
        ABS(i.Quantity - d.Quantity),
        i.PurchaseId
    FROM inserted i
    JOIN deleted d ON i.Id = d.Id
    WHERE i.Quantity <> d.Quantity;

    UPDATE A
    SET A.Stock = A.Stock + (i.Quantity - d.Quantity)
    FROM Articles A
    JOIN inserted i ON A.Id = i.ArticleId
    JOIN deleted d ON d.Id = i.Id;

    IF EXISTS (SELECT 1 FROM Articles WHERE Stock < 0)
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50006, 'Stock negativo tras actualizar compra.', 1;
    END
END;
GO

CREATE OR ALTER TRIGGER trg_PurchaseDetails_AfterDelete
ON PurchaseDetails
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO InventoryMovements (ArticleId, MovementType, Quantity, ReferenceId)
    SELECT ArticleId, 'OUT', Quantity, PurchaseId
    FROM deleted;

    UPDATE A
    SET A.Stock = A.Stock - d.Quantity
    FROM Articles A
    JOIN deleted d ON A.Id = d.ArticleId;

    IF EXISTS (SELECT 1 FROM Articles WHERE Stock < 0)
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50007, 'Stock negativo tras eliminar detalle de compra.', 1;
    END
END;
GO

CREATE OR ALTER PROCEDURE Recalculate_PurchaseTotals
    @PurchaseId INT
AS
BEGIN
    UPDATE Purchases
    SET
        Subtotal = ISNULL(
            (SELECT SUM(Price * Quantity) FROM PurchaseDetails WHERE PurchaseId=@PurchaseId),0),
        Discount = ISNULL(
            (SELECT SUM(Discount) FROM PurchaseDetails WHERE PurchaseId=@PurchaseId),0),
        IVA = ISNULL(
            (SELECT SUM(IVA) FROM PurchaseDetails WHERE PurchaseId=@PurchaseId),0),
        Total = ISNULL(
            (SELECT SUM(LineTotal) FROM PurchaseDetails WHERE PurchaseId=@PurchaseId),0)
    WHERE Id=@PurchaseId;
END
GO

CREATE OR ALTER PROCEDURE GetAll_Purchases
AS
BEGIN
    SELECT 
        P.Id,
        P.PurchaseNumber,
        P.PurchaseDate,
        Prov.Name AS Provider,
        U.UserName,
		Cur.Name AS Currency,
		PT.Name AS PaymentType,
        P.Subtotal,
		P.Discount,
        P.IVA,
        P.Total,
		P.Canceled,
        STUFF((
            SELECT 
                ', ' + A.Name + ' x' + CAST(D.Quantity AS VARCHAR)
            FROM PurchaseDetails D
            INNER JOIN Articles A ON A.Id = D.ArticleId
            WHERE D.PurchaseId = P.Id
            FOR XML PATH(''), TYPE
        ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Articulos
    FROM Purchases P
    INNER JOIN Providers Prov ON P.ProviderId = Prov.Id
    INNER JOIN AppUsers U ON P.UserId = U.Id
    INNER JOIN Currencies Cur ON P.CurrencyId = Cur.Id
    INNER JOIN PaymentTypes PT ON P.PaymentTypeId = PT.Id
    ORDER BY P.Id DESC;
END
GO

CREATE OR ALTER PROCEDURE GetAll_PurchaseDetails
    @PurchaseId INT
AS
BEGIN
    SELECT 
        D.Id,
        D.PurchaseId,
        D.ArticleId,
        A.Name AS ArticleName,
        D.Quantity,
        D.Price,
		D.IVA,
        D.LineTotal
    FROM PurchaseDetails D
    INNER JOIN Articles A ON D.ArticleId = A.Id
    WHERE D.PurchaseId = @PurchaseId;
END
GO

CREATE OR ALTER PROCEDURE Insert_Purchase
    @PurchaseNumber BIGINT = NULL,
    @ProviderId INT,
    @UserId INT,
    @CurrencyId INT,
    @PaymentTypeId INT,
    @Subtotal DECIMAL(18,2),
    @Discount DECIMAL(18,2),
    @IVA DECIMAL(18,2),
    @Total DECIMAL(18,2),
    @NewId INT OUTPUT
AS
BEGIN TRY
    SET NOCOUNT ON;
    BEGIN TRANSACTION;

    IF @PurchaseNumber IS NULL
        SET @PurchaseNumber = NEXT VALUE FOR PurchaseNumberSeq;

    INSERT INTO Purchases(PurchaseNumber, PurchaseDate, ProviderId, UserId, CurrencyId, PaymentTypeId, Subtotal, Discount, IVA, Total, Canceled)
		VALUES (@PurchaseNumber, GETDATE(), @ProviderId, @UserId, @CurrencyId, @PaymentTypeId, @Subtotal, @Discount, @IVA, @Total, 0);

    SET @NewId = SCOPE_IDENTITY();

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
    RAISERROR(@ErrMsg, 16, 1);
END CATCH;
GO

CREATE OR ALTER PROCEDURE Insert_PurchaseDetail
    @PurchaseId INT,
    @ArticleId INT,
    @Quantity INT,
    @DiscountPct DECIMAL(5,2)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM Purchases WHERE Id = @PurchaseId)
            THROW 60001, 'Compra no existe.', 1;

        IF EXISTS (SELECT 1 FROM Purchases WHERE Id = @PurchaseId AND Canceled = 1)
            THROW 60002, 'Compra cancelada.', 1;

        IF NOT EXISTS (SELECT 1 FROM Articles WHERE Id = @ArticleId)
            THROW 60003, 'Artículo no existe.', 1;

        DECLARE @Price DECIMAL(18,2);
        SELECT @Price = Price FROM Articles WHERE Id = @ArticleId;

        DECLARE @Subtotal DECIMAL(18,2) = @Price * @Quantity;
        DECLARE @DiscountAmount DECIMAL(18,2)
            = ROUND(@Subtotal * (@DiscountPct / 100.0), 2);

        DECLARE @Base DECIMAL(18,2) = @Subtotal - @DiscountAmount;
        DECLARE @IVA DECIMAL(18,2) = ROUND(@Base * 0.13, 2);
        DECLARE @LineTotal DECIMAL(18,2) = @Base + @IVA;

        INSERT INTO PurchaseDetails
            (PurchaseId, ArticleId, Quantity, Price, Discount, IVA, LineTotal)
        VALUES
            (@PurchaseId, @ArticleId, @Quantity,
             @Price, @DiscountAmount, @IVA, @LineTotal);

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER TRIGGER trg_PurchaseDetails_AfterInsert
ON PurchaseDetails
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO InventoryMovements (ArticleId, MovementType, Quantity, ReferenceId)
    SELECT ArticleId, 'IN', Quantity, PurchaseId
    FROM inserted;

    UPDATE A
    SET A.Stock = A.Stock + I.Quantity
    FROM Articles A
    INNER JOIN inserted I ON A.Id = I.ArticleId;
END
GO

CREATE OR ALTER PROCEDURE GetAll_SaleHistories
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        SH.Id,
        SH.SaleHistoryCode,
        SH.RecordedDate,
        I.Id AS InvoiceId,
		I.InvoiceNumber,
        ISNULL(C.FirstName + ' ' + C.LastName, 'Cliente Contado') AS CustomerName,
        I.Total AS InvoiceTotal,
        SH.Pending,
        SH.Paid,
		SH.Canceled
    FROM SaleHistories SH
    INNER JOIN Invoices I ON SH.InvoiceId = I.Id
    LEFT JOIN Customers C ON I.CustomerId = C.Id
    ORDER BY SH.RecordedDate DESC;
END
GO

CREATE OR ALTER TRIGGER trg_Invoices_Sync_SaleHistory
ON Invoices
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE SH
    SET Canceled = 1
    FROM SaleHistories SH
    INNER JOIN inserted i ON i.Id = SH.InvoiceId
    INNER JOIN deleted d ON d.Id = i.Id
    WHERE d.Canceled = 0 AND i.Canceled = 1;

    UPDATE SH
    SET Canceled = 0
    FROM SaleHistories SH
    INNER JOIN inserted i ON i.Id = SH.InvoiceId
    INNER JOIN deleted d ON d.Id = i.Id
    WHERE d.Canceled = 1 AND i.Canceled = 0;
END
GO

CREATE OR ALTER PROCEDURE Insert_SaleHistory
    @SaleHistoryCode BIGINT = NULL,
    @InvoiceId INT,
    @Pending DECIMAL(18,2),
    @Paid CHAR(1)
AS
BEGIN
    SET NOCOUNT ON;

    IF @SaleHistoryCode IS NULL
        SET @SaleHistoryCode = NEXT VALUE FOR SaleHistoryCodeSeq;

    INSERT INTO SaleHistories
        (SaleHistoryCode, InvoiceId, Pending, Paid)
    VALUES
        (@SaleHistoryCode, @InvoiceId, @Pending, @Paid);
END
GO

CREATE OR ALTER PROCEDURE Update_SaleHistory
    @SaleHistoryCode BIGINT,
    @Pending DECIMAL(18,2),
    @Paid CHAR(1)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM SaleHistories
        WHERE SaleHistoryCode = @SaleHistoryCode
          AND Canceled = 1
    )
        THROW 70003, 'No se puede modificar un historial cancelado.', 1;

    UPDATE SaleHistories
    SET
        Pending = @Pending,
        Paid = @Paid
    WHERE SaleHistoryCode = @SaleHistoryCode;
END
GO

CREATE OR ALTER PROCEDURE Delete_SaleHistory
    @SaleHistoryCode BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM SaleHistories
        WHERE SaleHistoryCode = @SaleHistoryCode
          AND Canceled = 1
    )
        THROW 70004, 'No se puede eliminar un historial cancelado.', 1;

    DELETE FROM SaleHistories
    WHERE SaleHistoryCode = @SaleHistoryCode;
END
GO

CREATE OR ALTER PROCEDURE Cancel_SaleHistory
    @SaleHistoryCode BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM SaleHistories
        WHERE SaleHistoryCode = @SaleHistoryCode
          AND Canceled = 1
    )
        THROW 70001, 'El historial ya está cancelado.', 1;

    UPDATE SaleHistories
    SET Canceled = 1
    WHERE SaleHistoryCode = @SaleHistoryCode;
END
GO

CREATE OR ALTER PROCEDURE Restore_SaleHistory
    @SaleHistoryCode BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM SaleHistories
        WHERE SaleHistoryCode = @SaleHistoryCode
          AND Canceled = 1
    )
        THROW 70002, 'El historial no está cancelado.', 1;

    UPDATE SaleHistories
    SET Canceled = 0
    WHERE SaleHistoryCode = @SaleHistoryCode;
END
GO

CREATE OR ALTER PROCEDURE Get_SaleStatistics
    @DateFrom DATETIME = NULL,
    @DateTo   DATETIME = NULL,
    @TopOnly  BIT = 0,
    @FamilyId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (CASE WHEN @TopOnly = 1 THEN 10 ELSE 1000000 END)
        A.ArticleCode               AS StatisticCode,
        A.Name                      AS ArticleName,
        ISNULL(SUM(D.Quantity), 0)  AS UnitsSold,
        A.Stock                     AS CurrentStock,
        ISNULL(SUM(D.LineTotal), 0) AS GrossIncome
    FROM Articles A
    LEFT JOIN InvoiceDetails D
        ON D.ArticleId = A.Id
    LEFT JOIN Invoices I
        ON I.Id = D.InvoiceId
       AND I.Canceled = 0
       AND (@DateFrom IS NULL OR I.InvoiceDate >= @DateFrom)
       AND (@DateTo   IS NULL OR I.InvoiceDate <= @DateTo)
    WHERE
        (@FamilyId IS NULL OR A.FamilyId = @FamilyId)
    GROUP BY
        A.ArticleCode,
        A.Name,
        A.Stock
    ORDER BY
        UnitsSold DESC;
END
GO

INSERT INTO Enterprises (EnterpriseCode, ComercialName, FiscalName, Slogan, EnterpriseOwner, FiscalIdentification, Address, Phone, Email, Website)
VALUES
(NEXT VALUE FOR EnterpriseCodeSeq,'Terra Nova Café','Terra Nova S.A.','Un café diferente','Kevin Velez','301110222','San José','8888-1111','info@terranova.com','www.terranova.com'),
(NEXT VALUE FOR EnterpriseCodeSeq,'BrewMasters','BrewMasters S.A.','Pasión por el café','Luis Solano','301110223','Heredia','8888-2222','contacto@brewm.com','www.brewm.com'),
(NEXT VALUE FOR EnterpriseCodeSeq,'Cafe Norte','Cafe Norte S.A.','El sabor del norte','Maria Rojas','301110224','Alajuela','8888-3333','info@cafenorte.com','www.cafenorte.com'),
(NEXT VALUE FOR EnterpriseCodeSeq,'Tico Beans','Tico Beans S.A.','El mejor grano','Jose Ramirez','301110225','Cartago','8888-4444','support@ticobeans.com','www.ticobeans.com'),
(NEXT VALUE FOR EnterpriseCodeSeq,'Urban Café','Urban Café S.A.','Café moderno','Andrea Mora','301110226','San Pedro','8888-5555','hello@urbancafe.com','www.urbancafe.com');
GO

INSERT INTO Roles (RoleCode, Name) VALUES
(NEXT VALUE FOR RoleCodeSeq,'Admin'),
(NEXT VALUE FOR RoleCodeSeq,'Cajero'),
(NEXT VALUE FOR RoleCodeSeq,'Mesero'),
(NEXT VALUE FOR RoleCodeSeq,'Gerente'),
(NEXT VALUE FOR RoleCodeSeq,'Invitado');
GO

INSERT INTO AppUsers (UserCode, FirstName, LastName, UserName, PasswordHash, Email, Phone, Address, RoleId, CreatedAt, LastLoginAt) VALUES
(NEXT VALUE FOR UserCodeSeq,'Kevin','Velez','kvelez','7M2b2uzsm7iPCdUqBubapzfOnVA144yhfDF3Nawj4pU=','kevin@test.com','8888-1111','SJ',1, GETDATE(), GETDATE()),
(NEXT VALUE FOR UserCodeSeq,'Maria','Rojas','mrojas','ibzS0WWNURnxPMDYBCOJ3rCEHazpwdT1Jbdkopqs7xc=','maria@test.com','8888-2222','Cartago',2, GETDATE(), GETDATE()),
(NEXT VALUE FOR UserCodeSeq,'Luis','Solano','lsolano','BxQmMPDJ/EFyLLoWrnBBK3jGK8M/YAThQcSQ3zzfmzg=','luis@test.com','8888-3333','Heredia',3, GETDATE(), GETDATE()),
(NEXT VALUE FOR UserCodeSeq,'Ana','Mendez','amendez','AQXkLDhfu5cYOOcQLmeG9+EoxiQuUsQwWuMLw6DHKXA=','ana@test.com','8888-4444','Escazú',4, GETDATE(), GETDATE()),
(NEXT VALUE FOR UserCodeSeq,'Jose','Ramirez','jramirez','F7S6z97iiMPm6hiX+n51PHKWU4MluUZyBrZdGr3Xrd8=','jose@test.com','8888-5555','Alajuela',5, GETDATE(), GETDATE());
GO

INSERT INTO Families (FamilyCode, Name) VALUES
(NEXT VALUE FOR FamilyCodeSeq,'Café'),
(NEXT VALUE FOR FamilyCodeSeq,'Repostería'),
(NEXT VALUE FOR FamilyCodeSeq,'Bebidas Frías'),
(NEXT VALUE FOR FamilyCodeSeq,'Snacks'),
(NEXT VALUE FOR FamilyCodeSeq,'Sandwiches');
GO

INSERT INTO Providers (ProviderCode, Name, Address, Phone) VALUES
(NEXT VALUE FOR ProviderCodeSeq,'Café Oro','San José','7000-1111'),
(NEXT VALUE FOR ProviderCodeSeq,'DulcePan','Heredia','7000-2222'),
(NEXT VALUE FOR ProviderCodeSeq,'FríoMax','Cartago','7000-3333'),
(NEXT VALUE FOR ProviderCodeSeq,'SnackCorp','Escazú','7000-4444'),
(NEXT VALUE FOR ProviderCodeSeq,'FoodSupply','San Pedro','7000-5555');
GO

INSERT INTO Customers (CustomerCode, FirstName, LastName, Address, Phone, IsDefault) VALUES
(NEXT VALUE FOR CustomerCodeSeq,'Cliente','Contado','N/A','N/A',1),
(NEXT VALUE FOR CustomerCodeSeq,'Carlos','Soto','SJ','6000-1111',0),
(NEXT VALUE FOR CustomerCodeSeq,'Ana','Lopez','Heredia','6000-2222',0),
(NEXT VALUE FOR CustomerCodeSeq,'Pedro','Jimenez','Cartago','6000-3333',0),
(NEXT VALUE FOR CustomerCodeSeq,'Lucia','Castro','Alajuela','6000-4444',0),
(NEXT VALUE FOR CustomerCodeSeq,'Roberto','Vargas','SJ','6000-5555',0);
GO

INSERT INTO Currencies (CurrencyCode, Name, IsPrimary) VALUES
(NEXT VALUE FOR CurrencyCodeSeq,'CRC',1),
(NEXT VALUE FOR CurrencyCodeSeq,'USD',0),
(NEXT VALUE FOR CurrencyCodeSeq,'EUR',0),
(NEXT VALUE FOR CurrencyCodeSeq,'MXN',0),
(NEXT VALUE FOR CurrencyCodeSeq,'COP',0);
GO

INSERT INTO ExchangeRates (ExchangeRateCode, CurrencyId, Rate, Date) VALUES
(NEXT VALUE FOR ExchangeRateCodeSeq, 1, 1.0000, GETDATE()), -- CRC
(NEXT VALUE FOR ExchangeRateCodeSeq, 2, 540.5000, GETDATE()), -- USD
(NEXT VALUE FOR ExchangeRateCodeSeq, 3, 585.2500, GETDATE()), -- EUR
(NEXT VALUE FOR ExchangeRateCodeSeq, 4, 31.2500, GETDATE()), -- MXN
(NEXT VALUE FOR ExchangeRateCodeSeq, 5, 0.1350, GETDATE()); -- COP
GO

INSERT INTO Articles (ArticleCode, Name, Description, Price, FamilyId, Stock) VALUES
(NEXT VALUE FOR ArticleCodeSeq,'Café Negro','Taza de café negro',1200,1,50),
(NEXT VALUE FOR ArticleCodeSeq,'Capuchino','Café con leche espumosa',1800,1,40),
(NEXT VALUE FOR ArticleCodeSeq,'Brownie','Brownie de chocolate',1500,2,25),
(NEXT VALUE FOR ArticleCodeSeq,'Té Frío','Bebida fría de té',1300,3,30),
(NEXT VALUE FOR ArticleCodeSeq,'Sandwich Pollo','Sandwich de pollo',2500,5,20);
GO

INSERT INTO PaymentTypes (PaymentTypeCode, Name) VALUES
(NEXT VALUE FOR PaymentTypeCodeSeq,'Efectivo'),
(NEXT VALUE FOR PaymentTypeCodeSeq,'Tarjeta'),
(NEXT VALUE FOR PaymentTypeCodeSeq,'SINPE'),
(NEXT VALUE FOR PaymentTypeCodeSeq,'Transferencia'),
(NEXT VALUE FOR PaymentTypeCodeSeq,'Crédito');
GO

INSERT INTO Invoices (InvoiceNumber, CustomerId, UserId, CurrencyId, PaymentTypeId, Subtotal, Discount, IVA, Total) VALUES
(NEXT VALUE FOR InvoiceNumberSeq,1,1,1,1,5000,0,650,5650),
(NEXT VALUE FOR InvoiceNumberSeq,2,2,1,2,3500,200,429,3729),
(NEXT VALUE FOR InvoiceNumberSeq,3,3,1,3,2200,0,286,2486),
(NEXT VALUE FOR InvoiceNumberSeq,4,4,2,1,8000,500,988,8488),
(NEXT VALUE FOR InvoiceNumberSeq,5,5,1,4,1200,0,156,1356);
GO

INSERT INTO Purchases (PurchaseNumber, ProviderId, UserId, CurrencyId, PaymentTypeId, Subtotal, Discount, IVA, Total) VALUES
(NEXT VALUE FOR PurchaseNumberSeq,1,1,1,1,20000,0,2600,22600),
(NEXT VALUE FOR PurchaseNumberSeq,2,2,1,1,15000,0,1950,16950),
(NEXT VALUE FOR PurchaseNumberSeq,3,3,1,1,10000,0,1300,11300),
(NEXT VALUE FOR PurchaseNumberSeq,4,4,1,1,5000,0,650,5650),
(NEXT VALUE FOR PurchaseNumberSeq,5,5,1,1,8000,0,1040,9040);
GO

INSERT INTO SaleHistories (SaleHistoryCode, InvoiceId, Pending, Paid, Canceled) VALUES
(NEXT VALUE FOR SaleHistoryCodeSeq,1,0,'Y',0),
(NEXT VALUE FOR SaleHistoryCodeSeq,2,1000,'N',0),
(NEXT VALUE FOR SaleHistoryCodeSeq,3,0,'Y',0),
(NEXT VALUE FOR SaleHistoryCodeSeq,4,3000,'N',0),
(NEXT VALUE FOR SaleHistoryCodeSeq,5,0,'Y',0);
GO

INSERT INTO InvoiceDetails
(InvoiceId, ArticleId, Quantity, Price, Discount, IVA, LineTotal)
VALUES
(1,1,2,1200,0,312,2712),
(1,2,1,1800,0,234,2034),
(2,3,2,1500,200,338,2638),
(3,4,1,1300,0,169,1469),
(3,1,1,1200,0,156,1356),
(4,5,2,2500,500,585,4585),
(5,2,1,1800,0,234,2034);
GO

INSERT INTO PurchaseDetails
(PurchaseId, ArticleId, Quantity, Price, Discount, IVA, LineTotal)
VALUES
(1,1,30,900,0,3510,30510),
(1,2,20,1400,0,3640,31640),
(2,3,25,1000,0,3250,28250),
(2,5,15,2000,0,3900,33900),
(3,1,40,850,0,4420,37420),
(3,4,30,900,0,3510,30510),
(4,2,15,1500,0,2925,25425),
(4,3,10,1100,0,1430,12430),
(5,4,25,950,0,3087.5,26837.5),
(5,5,20,2100,0,5460,47460);
GO