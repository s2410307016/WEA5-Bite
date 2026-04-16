CREATE TABLE Restaurant (
    Id INT IDENTITY(1, 1) PRIMARY KEY,
    Name NVARCHAR(255) NOT NULL,
    Phone NVARCHAR(255),
    Email NVARCHAR(255),
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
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
    Latitude DECIMAL(9,6),
    Longitude DECIMAL(9,6),

    CONSTRAINT FK_Restaurant_Address
            FOREIGN KEY (RestaurantId)
            REFERENCES Restaurant(Id)
);
GO

CREATE TABLE Menu (
    Id INT IDENTITY(1, 1) PRIMARY KEY,
    Title NVARCHAR(255) NOT NULL,
    RestaurantId INT NOT NULL,

    CONSTRAINT FK_Menu_Restaurant
            FOREIGN KEY (RestaurantId)
            REFERENCES Restaurant(Id)
);
GO

CREATE TABLE Category (
    Id     INT IDENTITY (1, 1) PRIMARY KEY,
    Name   NVARCHAR(255) NOT NULL,
    MenuId INT          NOT NULL,

    CONSTRAINT FK_Restaurant_Address
            FOREIGN KEY (MenuId)
            REFERENCES Menu(Id)
);
GO

CREATE TABLE MenuItem (
    Id INT IDENTITY(1, 1) PRIMARY KEY,
    Name NVARCHAR(255) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    CategoryId INT NOT NULL,
    Description NVARCHAR(255),

    CONSTRAINT FK_MenuItem_Category
            FOREIGN KEY (CategoryId)
            REFERENCES Category(Id)
);
GO

CREATE TABLE Orders (
    Id INT IDENTITY(1, 1) PRIMARY KEY,
    OrderTime DATETIME2 NOT NULL DEFAULT GETDATE(),
    Status INT NOT NULL,
    RestaurantId INT NOT NULL,
    TotalPrice DECIMAL(10, 2) NOT NULL,
    Note NVARCHAR(255),
    Street NVARCHAR(200) NOT NULL,
    City NVARCHAR(100) NOT NULL,
    ZipCode NVARCHAR(20) NOT NULL

    CONSTRAINT FK_Orders_Restaurant
            FOREIGN KEY (RestaurantId)
            REFERENCES Restaurant(Id),

    CONSTRAINT CK_Orders_Status
            CHECK (Status BETWEEN 0 AND 6)
);
GO

CREATE TABLE OrderItems (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL,
    MenuItemId INT NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(10,2) NOT NULL,

    CONSTRAINT FK_OrderItems_Order
            FOREIGN KEY (OrderId)
            REFERENCES Orders(Id),

    CONSTRAINT FK_OrderItems_MenuItem
            FOREIGN KEY (MenuItemId)
            REFERENCES MenuItem(Id)
);
GO

CREATE TABLE OpeningTimes (
    Id INT IDENTITY(1, 1) PRIMARY KEY,
    DayOfWeek INT NOT NULL,
    OpenFrom TIME NOT NULL,
    OpenTo TIME NOT NULL,
    RestaurantId INT NOT NULL,

    CONSTRAINT FK_OpeningTimes_Restaurant
            FOREIGN KEY (RestaurantId)
            REFERENCES Restaurant(Id),

    CONSTRAINT CK_OpeningTimes_DayOfWeek
            CHECK (DayOfWeek BETWEEN 1 AND 7)
);
GO

CREATE TABLE DeliveryTerms (
    Id INT IDENTITY(1, 1) PRIMARY KEY,
    RestaurantId INT NOT NULL,
    MinDistance DECIMAL(5, 2) NOT NULL,
    MaxDistance DECIMAL(5, 2) NOT NULL,
    DeliveryFee DECIMAL(10,2) NOT NULL,

    CONSTRAINT FK_DeliveryTerms_Restaurant
            FOREIGN KEY (RestaurantId)
            REFERENCES Restaurant(Id),

    CONSTRAINT CK_MinDistance_MaxDistance
            CHECK (MinDistance < MaxDistance)
)
