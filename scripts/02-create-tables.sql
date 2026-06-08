CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(100) NOT NULL,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    Role INT NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    OAuthProvider NVARCHAR(100) NULL,
    OAuthSubjectId NVARCHAR(255) NULL,

    CONSTRAINT UQ_Users_Username UNIQUE (Username),

    CONSTRAINT CK_Users_Role
        CHECK (Role BETWEEN 0 AND 1),

    CONSTRAINT CK_Users_Auth
        CHECK (
            (OAuthProvider IS NULL AND OAuthSubjectId IS NULL)
            OR
            (OAuthProvider IS NOT NULL AND OAuthSubjectId IS NOT NULL)
            )
);
GO

CREATE TABLE Restaurant (
    Id INT IDENTITY(1, 1) PRIMARY KEY,
    OwnerId INT NOT NULL,
    Name NVARCHAR(255) NOT NULL,
    Phone NVARCHAR(255) NULL,
    Email NVARCHAR(255) NULL,
    WebhookUrl NVARCHAR(255) NOT NULL,
    ImageUrl NVARCHAR(255) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_Restaurant_Users
        FOREIGN KEY (OwnerId)
        REFERENCES Users(Id)
);
GO

CREATE TABLE Address (
    Id INT IDENTITY(1, 1) PRIMARY KEY,
    RestaurantId INT NOT NULL,
    Country NVARCHAR(255) NOT NULL,
    Street NVARCHAR(255) NOT NULL,
    StreetNumber INT NOT NULL,
    City NVARCHAR(255) NOT NULL,
    PostalCode INT NOT NULL,
    Latitude DECIMAL(9,6) NOT NULL,
    Longitude DECIMAL(9,6) NOT NULL,

    CONSTRAINT FK_Address_Restaurant
            FOREIGN KEY (RestaurantId)
            REFERENCES Restaurant(Id)
            ON DELETE CASCADE,

    CONSTRAINT CK_Address_Coordinates
        CHECK (
            Latitude BETWEEN -90 AND 90 AND
            Longitude BETWEEN -180 AND 180
            )
);
GO

CREATE TABLE Menu (
    Id INT IDENTITY(1, 1) PRIMARY KEY,
    Title NVARCHAR(255) NOT NULL,
    RestaurantId INT NOT NULL,

    CONSTRAINT FK_Menu_Restaurant
            FOREIGN KEY (RestaurantId)
            REFERENCES Restaurant(Id)
            ON DELETE CASCADE
);
GO

CREATE TABLE Category (
    Id INT IDENTITY(1, 1) PRIMARY KEY,
    Name NVARCHAR(255) NOT NULL
);
GO

CREATE TABLE MenuItem (
    Id INT IDENTITY(1, 1) PRIMARY KEY,
    MenuId INT NOT NULL,
    Name NVARCHAR(255) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    Price DECIMAL(10,2) NOT NULL,

    CONSTRAINT FK_MenuItem_Menu
            FOREIGN KEY (MenuId)
            REFERENCES Menu(Id)
            ON DELETE CASCADE
);
GO

CREATE TABLE MenuItemCategory (
    MenuItemId INT NOT NULL,
    CategoryId INT NOT NULL,

    CONSTRAINT PK_MenuItemCategory
            PRIMARY KEY (MenuItemId, CategoryId),

    CONSTRAINT FK_MenuItemCategory_MenuItem
            FOREIGN KEY (MenuItemId)
            REFERENCES MenuItem(Id)
            ON DELETE CASCADE,

    CONSTRAINT FK_MenuItemCategory_Category
            FOREIGN KEY (CategoryId)
            REFERENCES Category(Id)
);
GO

CREATE TABLE Ingredient (
    Id INT IDENTITY PRIMARY KEY,
    MenuItemId INT NOT NULL,
    Name NVARCHAR(255) NOT NULL,

    CONSTRAINT FK_Ingredient_MenuItem
            FOREIGN KEY (MenuItemId)
            REFERENCES MenuItem(Id)
            ON DELETE CASCADE
);

CREATE TABLE Customer (
    Id INT IDENTITY(1, 1) PRIMARY KEY,
    Phone NVARCHAR(255) NOT NULL,
    Email NVARCHAR(255) NOT NULL
);
GO

CREATE TABLE Orders (
    Id INT IDENTITY(1, 1) PRIMARY KEY,
    OrderDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    Status INT NOT NULL,
    TotalPrice DECIMAL(10, 2) NOT NULL,
    Note NVARCHAR(255) NULL,
    RestaurantId INT NOT NULL,
    CustomerId INT NOT NULL,
    PaymentMethod INT NOT NULL,
    PaymentStatus INT NOT NULL,

    CONSTRAINT FK_Orders_Restaurant
            FOREIGN KEY (RestaurantId)
            REFERENCES Restaurant(Id),

    CONSTRAINT FK_Orders_Customer
            FOREIGN KEY (CustomerId)
            REFERENCES Customer(Id),

    CONSTRAINT CK_Orders_Status
            CHECK (Status BETWEEN 0 AND 7),

    CONSTRAINT CK_Orders_TotalPrice
            CHECK (TotalPrice >= 0),

    CONSTRAINT CK_Orders_PaymentMethod
            CHECK (PaymentMethod BETWEEN 0 AND 4),

    CONSTRAINT CK_Orders_PaymentStatus
            CHECK (PaymentStatus BETWEEN 0 AND 2)
);
GO

CREATE TABLE DeliveryAddressSnapshot (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL UNIQUE,
    Street NVARCHAR(255) NOT NULL,
    StreetNumber NVARCHAR(50) NOT NULL,
    City NVARCHAR(255) NOT NULL,
    PostalCode NVARCHAR(50) NOT NULL,
    Country NVARCHAR(255) NOT NULL,

    CONSTRAINT FK_DeliveryAddressSnapshot_Order
            FOREIGN KEY (OrderId)
            REFERENCES Orders(Id)
            ON DELETE CASCADE
);
GO

CREATE TABLE OrderItems (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL,
    MenuItemId INT NOT NULL,
    Quantity INT NOT NULL,
    Price DECIMAL(10,2) NOT NULL,

    CONSTRAINT FK_OrderItems_Order
            FOREIGN KEY (OrderId)
            REFERENCES Orders(Id)
            ON DELETE CASCADE,

    CONSTRAINT FK_OrderItems_MenuItem
            FOREIGN KEY (MenuItemId)
            REFERENCES MenuItem(Id),

    CONSTRAINT CK_OrderItems_Quantity
            CHECK (Quantity > 0),

    CONSTRAINT CK_OrderItems_Price
            CHECK (Price >= 0)
);
GO

CREATE TABLE OpeningTimes (
    Id INT IDENTITY(1, 1) PRIMARY KEY,
    DayOfWeek INT NULL,
    OpenFrom TIME NULL,
    OpenTo TIME NULL,
    RestaurantId INT NOT NULL,
    Date DATE NULL,
    IsClosed BIT NOT NULL DEFAULT 0,

    CONSTRAINT FK_OpeningTimes_Restaurant
            FOREIGN KEY (RestaurantId)
            REFERENCES Restaurant(Id)
            ON DELETE CASCADE,

    CONSTRAINT CK_OpeningTimes_DayOfWeek
            CHECK (DayOfWeek IS NULL OR DayOfWeek BETWEEN 0 AND 6),

    CONSTRAINT CK_OpeningTimes_TimeRange
            CHECK (
                OpenFrom IS NULL
                OR OpenTo IS NULL
                OR OpenFrom < OpenTo
            ),

    CONSTRAINT CK_OpeningTimes_EitherDayOrDate
            CHECK (
                (Date IS NOT NULL AND DayOfWeek IS NULL) OR
                (Date IS NULL AND DayOfWeek IS NOT NULL)
            ),

    CONSTRAINT CK_OpeningTimes_ClosedLogic
                CHECK (
                (IsClosed = 1 AND OpenFrom IS NULL AND OpenTo IS NULL)
                OR
                (IsClosed = 0 AND OpenFrom IS NOT NULL AND OpenTo IS NOT NULL)
                )
);
GO

CREATE TABLE DeliveryTerms (
    Id INT IDENTITY(1, 1) PRIMARY KEY,
    RestaurantId INT NOT NULL,
    DeliveryCosts DECIMAL(10, 2) NOT NULL,
    MinimumValue DECIMAL(10, 2) NOT NULL,
    MaxDistanceInKm DECIMAL(5, 2) NOT NULL,

    CONSTRAINT FK_DeliveryTerms_Restaurant
            FOREIGN KEY (RestaurantId)
            REFERENCES Restaurant(Id)
            ON DELETE CASCADE,

    CONSTRAINT CK_DeliveryTerms_DeliveryCosts_Positive
            CHECK (DeliveryCosts >= 0),

    CONSTRAINT CK_DeliveryTerms_MinimumValue_Positive
            CHECK (MinimumValue >= 0),

    CONSTRAINT CK_DeliveryTerms_MaxDistance_Positive
            CHECK (MaxDistanceInKm > 0)
);
GO
