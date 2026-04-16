-- Restaurant
INSERT INTO dbo.Restaurant (Name, Phone, Email)
VALUES ('Pizzi Flitzi', '456789123', 'pflitzi@test.at'),
       ('Hubers Salat', '12233445', 'huber@salat.at'),
       ('Restaurant Max', '3568744454', 'restaurant@max.at');

-- Address
INSERT INTO dbo.Address (RestaurantId, Country, Street, StreetNumber, City, PostalCode, Latitude, Longitude)
VALUES (1, 'Austria', N'Schnellstraße', 10, 'Enns', 4470, 69.420, 67.67),
       (2, 'Austria', N'Nebenstraße', 60, 'Enns', 4470, 10.10, 35.35),
       (3, 'Austria', N'Maximilian-Gut-Straße', 1, 'Linz', 4020, 30.01, 51.60);

-- Menu
INSERT INTO dbo.Menu (Title, RestaurantId)
VALUES (N'1er Menü', 1),

       (N'Hauptmenü', 2),
       (N'Abendmenü', 2),

       (N'Brunch', 3),
       (N'Lunch', 3);

-- Category
INSERT INTO dbo.Category (Name, MenuId)
VALUES ('Pizza', 1),
       (N'Getränke', 1),

       (N'Getränke', 2),
       (N'Vorspeisen', 2),
       (N'Hauptspeisen', 2),

       (N'Getränke', 3),
       (N'Vorspeisen', 3),
       (N'Hauptspeisen', 3),
       (N'Nachspeisen', 3),

       (N'Getränke', 4),
       (N'Brunchspeisen', 4),

       (N'Getränke', 5),
       (N'Lunchspeisen', 5);

-- MenuItem
INSERT INTO dbo.MenuItem (Name, Price, CategoryId, Description)
VALUES ('Pizza Marghi', 16.69, 1, 'Tomate, Mozzarella'),
       ('Pizza Salami', 42.42, 1, 'Salami, Annanas'),

       ('Wasser', 1.20, 2, '0.2L'),
       ('Cola', 4.20, 2, '0.5L'),
       ('Tee', 2.50, 2, '0.33L'),


       ('Wasser', 1.20, 3, '0.2L'),
       ('Karotten-Saft', 4.70, 3, '0.5L'),
       ('Pago-Erdbeere', 3.90, 3, '0.33L'),
       (N'Freistätter', 5.10,3, '0.5L'),

       ('Rinder-Carpaccio', 14.50,4, 'Bio-Rind vom Maier-Hof'),
       ('Nudelsuppe', 5.10,4, NULL),
       (N'Rote Beete meets Walnüsse', 12.10,4, 'Vegan'),

       ('Thunfischsalat', 12.10,5, 'Mit Thunfisch'),
       ('Caesars Salad', 12.10,5, N'Mit Hühnchen'),
       ('Gemischter Salat', 12.10,5, 'Vegan'),
       ('Summer Dreams Salad', 12.10,5, 'Beste wo gibt'),


       ('Wasser', 1.20, 6, '0.2L'),
       ('Karotten-Saft', 4.70, 6, '0.5L'),
       ('Pago-Erdbeere', 3.90, 6, '0.33L'),
       (N'Freistätter', 5.10,6, '0.5L'),
       ('Rotwein', 6.20,6, '0.33L'),

       ('Rinder-Carpaccio', 14.50,7, 'Bio-Rind vom Maier-Hof'),
       ('Nudelsuppe', 5.10,7, NULL),
       (N'Rote Beete meets Walnüsse', 12.10,7, 'Vegan'),
       ('Zwiebelsuppe', 6.80,7, 'Im Brotlaib'),

       ('Thunfischsalat', 12.10,8, 'Mit Thunfisch'),
       ('Caesars Salad', 12.10,8, N'Mit Hühnchen'),
       ('Gemischter Salat', 12.10,8, 'Vegan'),
       ('Summer Dreams Salad', 12.10,8, 'Beste wo gibt'),
       ('Rinder Spitzen Salat', 12.10,8, 'Bio-Rind vom Maier-Hof'),
       ('Kleiner Beilagensalat', 5.90,8, NULL),

       ('Marillenkuchen', 6.20,9, 'Marillen vom Garten'),
       ('Tiramisu', 12.10,9, NULL),


       ('Wasser', 0.0,10, NULL),
       ('Cola', 5.10,10, '0.5L'),
       ('Fanta', 4.90,10, '0.5L'),
       ('Soda', 2.50,10, NULL),

       (N'Käsetoast', 7.50,11, NULL),
       ('Bauern Toast', 10.10,11, 'Mit Speck'),
       ('Spezial Toast', 12.60,11, N'Mit Speck und Ei, Spezialgewürz'),

       ('Wasser', 0.0,12, NULL),
       ('Cola', 5.10,12, '0.5L'),
       ('Fanta', 4.90,12, '0.5L'),
       ('Soda', 2.50,12, NULL),
       ('Selbstgemachte Limonade', 7.50,12, '0,5L'),

       (N'Käsetoast', 7.50,13, NULL),
       ('Bauern Toast', 10.10,13, 'Mit Speck'),
       ('Spezial Toast', 12.60,13, N'Mit Speck und Ei, Spezialgewürz'),
       ('Wiener Schnitzel', 14.10,13, 'Mit Pommes');

-- OpeningTimes
INSERT INTO dbo.OpeningTimes (DayOfWeek, OpenFrom, OpenTo, RestaurantId)
VALUES (1, '08:00', '22:00', 1),
       (2, '08:00', '22:00', 1),
       (3, '08:00', '22:00', 1),
       (4, '08:00', '22:00', 1),
       (5, '08:00', '22:00', 1),
       (6, '08:00', '22:00', 1),
       (7, '08:00', '22:00', 1),

       (1, '10:00', '14:00', 2),
       (1, '17:00', '22:00', 2),
       (2, '10:00', '14:00', 2),
       (2, '17:00', '22:00', 2),
       (3, '10:00', '14:00', 2),
       (3, '17:00', '22:00', 2),
       (4, '10:00', '14:00', 2),
       (4, '17:00', '22:00', 2),
       (5, '10:00', '14:00', 2),
       (5, '17:00', '22:00', 2),

       (1, '10:00', '20:00', 3),
       (2, '10:00', '20:00', 3),
       (4, '10:00', '20:00', 3),
       (5, '11:00', '23:00', 3),
       (6, '11:00', '23:00', 3);

-- DeliveryTerms
INSERT INTO dbo.DeliveryTerms (RestaurantId, MinDistance, MaxDistance, DeliveryFee)
VALUES (1, 0, 3, 2.50),
       (1, 3, 6, 4.00),

       (2, 5, 10, 3.50),
       (2, 10, 20, 6.00),

       (3, 0, 5, 3.80);

-- Orders
INSERT INTO dbo.Orders (Status, RestaurantId, TotalPrice, Street, City, ZipCode)
VALUES (0, 1, 11.00, N'Teststraße', 'Linz', '4020');

-- OrderItems
INSERT INTO dbo.OrderItems (OrderId, MenuItemId, Quantity, UnitPrice)
VALUES (1, 1, 1, 8.50),
       (1, 3, 1, 2.50);