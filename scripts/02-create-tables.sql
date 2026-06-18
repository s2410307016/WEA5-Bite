CREATE TABLE Restaurant (
                            Id INT IDENTITY(1, 1) PRIMARY KEY,
                            Name NVARCHAR(255) NOT NULL,
                            Phone NVARCHAR(255) NULL,
                            Email NVARCHAR(255) NOT NULL,
                            ApiKeyHash NVARCHAR(255) NOT NULL,
                            WebhookUrl NVARCHAR(255) NOT NULL,
                            ImageUrl NVARCHAR(255) NULL,
                            CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),

                            CONSTRAINT UQ_Restaurant_Email UNIQUE (Email),
                            CONSTRAINT UQ_Restaurant_ApiKeyHash UNIQUE (ApiKeyHash)
);
GO

CREATE TABLE Address (
                         Id INT IDENTITY(1, 1) PRIMARY KEY,
                         RestaurantId INT NOT NULL,
                         Country NVARCHAR(255) NOT NULL,
                         Street NVARCHAR(255) NOT NULL,
                         StreetNumber NVARCHAR(50) NOT NULL,
                         City NVARCHAR(255) NOT NULL,
                         PostalCode NVARCHAR(50) NOT NULL,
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
                                 ),

                         CONSTRAINT UQ_Address_RestaurantId UNIQUE (RestaurantId)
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
                          RestaurantId INT NOT NULL,
                          Name NVARCHAR(255) NOT NULL,

                          CONSTRAINT FK_Category_Restaurant
                              FOREIGN KEY (RestaurantId)
                                  REFERENCES Restaurant(Id)
                                  ON DELETE CASCADE,

                          CONSTRAINT UQ_Category_Restaurant_Name UNIQUE (RestaurantId, Name)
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

CREATE TABLE Orders (
                        Id INT IDENTITY(1, 1) PRIMARY KEY,
                        OrderDate DATETIME2 NOT NULL DEFAULT GETDATE(),
                        OrderStatus INT NOT NULL,
                        TotalPrice DECIMAL(10, 2) NOT NULL,
                        Phone NVARCHAR(255) NOT NULL,
                        Email NVARCHAR(255) NOT NULL,
                        Note NVARCHAR(255) NULL,
                        RestaurantId INT NOT NULL,
                        CustomerOrderToken NVARCHAR(255) NOT NULL UNIQUE,

                        CONSTRAINT FK_Orders_Restaurant
                            FOREIGN KEY (RestaurantId)
                                REFERENCES Restaurant(Id),

                        CONSTRAINT CK_Orders_Status
                            CHECK (OrderStatus BETWEEN 0 AND 7),

                        CONSTRAINT CK_Orders_TotalPrice
                            CHECK (TotalPrice >= 0)
);
GO

CREATE TABLE DeliveryAddress (
                                 Id INT IDENTITY(1,1) PRIMARY KEY,
                                 OrderId INT NOT NULL UNIQUE,
                                 Street NVARCHAR(255) NOT NULL,
                                 StreetNumber NVARCHAR(50) NOT NULL,
                                 City NVARCHAR(255) NOT NULL,
                                 PostalCode NVARCHAR(50) NOT NULL,
                                 Country NVARCHAR(255) NOT NULL,
                                 Latitude DECIMAL(9,6) NOT NULL,
                                 Longitude DECIMAL(9,6) NOT NULL,

                                 CONSTRAINT FK_DeliveryAddress_Order
                                     FOREIGN KEY (OrderId)
                                         REFERENCES Orders(Id)
                                         ON DELETE CASCADE,

                                 CONSTRAINT CK_DeliveryAddress_Coordinates
                                     CHECK (
                                         Latitude BETWEEN -90 AND 90 AND
                                         Longitude BETWEEN -180 AND 180
                                         )
);
GO

CREATE TABLE OrderItems (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            OrderId INT NOT NULL,
                            MenuItemId INT NULL,
                            Name NVARCHAR(255) NOT NULL,
                            Description NVARCHAR(255) NULL,
                            Quantity INT NOT NULL,
                            Price DECIMAL(10,2) NOT NULL,

                            CONSTRAINT FK_OrderItems_Order
                                FOREIGN KEY (OrderId)
                                    REFERENCES Orders(Id)
                                    ON DELETE CASCADE,

                            CONSTRAINT FK_OrderItems_MenuItem
                                FOREIGN KEY (MenuItemId)
                                    REFERENCES MenuItem(Id)
                                    ON DELETE SET NULL,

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

CREATE TABLE OrderStatusToken (
                                  Id INT IDENTITY(1,1) PRIMARY KEY,
                                  OrderId INT NOT NULL,
                                  Token NVARCHAR(255) NOT NULL UNIQUE,
                                  TargetStatus INT NOT NULL,
                                  ExpiresAt DATETIME2 NOT NULL,
                                  CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
                                  UsedAt DATETIME2 NULL,

                                  CONSTRAINT FK_OrderStatusToken_Order
                                      FOREIGN KEY (OrderId)
                                          REFERENCES Orders(Id)
                                          ON DELETE CASCADE
);
GO

CREATE TABLE WebhookDelivery (
                                 Id INT IDENTITY(1,1) PRIMARY KEY,
                                 OrderId INT NOT NULL,
                                 RestaurantId INT NOT NULL,
                                 WebhookUrl NVARCHAR(500) NOT NULL,
                                 Payload NVARCHAR(MAX) NOT NULL,
                                 Attempts INT NOT NULL DEFAULT 0,
                                 LastError NVARCHAR(MAX) NULL,
                                 SentAt DATETIME2 NULL,
                                 CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),

                                 CONSTRAINT FK_WebhookDelivery_Order
                                     FOREIGN KEY (OrderId) REFERENCES Orders(Id)
                                         ON DELETE CASCADE,

                                 CONSTRAINT FK_WebhookDelivery_Restaurant
                                     FOREIGN KEY (RestaurantId)
                                         REFERENCES Restaurant(Id),

                                 CONSTRAINT UQ_WebhookDelivery_OrderId UNIQUE (OrderId)
);
GO