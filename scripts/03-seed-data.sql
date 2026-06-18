-- Restaurant
INSERT INTO dbo.Restaurant (Name, Phone, Email, ApiKeyHash, WebhookUrl, ImageUrl)
VALUES
    ('Pizzi Flitzi', '456789123', 'pflitzi@test.at', 'stdwBkJ8ehY9rbDO5dqd3HRZOmegI9ibDpf/ERSbrtg=', 'https://webhook.site/775009cd-6f04-4ec0-b568-012d5ceced21', 'ImageUrltest'),
    ('Hubers Salat', '12233445', 'huber@salat.at', 'FHVdzhnJs7f3X1hQ3+dGShRGXH18vGs67XP81LGKtcI=', 'huberWebhooktest', NULL),
    ('Restaurant Max', '3568744454', 'restaurant@max.at', 'EQTfWBsy8UMQIhpXgHUzzhk3DO+CHJU/4hUVO9NpUMI=', 'Maxhooktest', NULL);

-- Address
INSERT INTO dbo.Address (RestaurantId, Country, Street, StreetNumber, City, PostalCode, Latitude, Longitude)
VALUES
    (1, 'Austria', N'Schnellstraße', '10', 'Enns', "4470", 69.420000, 67.670000),
    (2, 'Austria', N'Nebenstraße', '60', 'Enns', "4470", 10.100000, 35.350000),
    (3, 'Austria', N'Maximilian-Gut-Straße', '1', 'Linz', "4020", 30.010000, 51.600000);

-- Menu
INSERT INTO dbo.Menu (Title, RestaurantId)
VALUES
    (N'1er Menü', 1),
    (N'Hauptmenü', 2),
    (N'Abendmenü', 2),
    (N'Brunch', 3),
    (N'Lunch', 3);

-- Category
INSERT INTO dbo.Category (RestaurantId, Name)
VALUES
    (1, N'Pizza'),
    (1, N'Getränke'),

    (2, N'Getränke'),
    (2, N'Vorspeisen'),
    (2, N'Hauptspeisen'),
    (2, N'Nachspeisen'),

    (3, N'Getränke'),
    (3, N'Vorspeisen'),
    (3, N'Hauptspeisen');
	
-- MenuItem
INSERT INTO dbo.MenuItem (Name, Price, MenuId, Description)
VALUES
    ('Pizza Marghi', 16.69, 1, 'Tomate, Mozzarella'),
    ('Pizza Salami', 42.42, 1, 'Salami, Annanas'),

    ('Wasser', 1.20, 1, '0.2L'),
    ('Cola', 4.20, 1, '0.5L'),
    ('Tee', 2.50, 1, '0.33L'),

    ('Wasser', 1.20, 2, '0.2L'),
    ('Karotten-Saft', 4.70, 2, '0.5L'),
    ('Pago-Erdbeere', 3.90, 2, '0.33L'),
    (N'Freistätter', 5.10, 2, '0.5L'),

    ('Rinder-Carpaccio', 14.50, 2, 'Bio-Rind vom Maier-Hof'),
    ('Nudelsuppe', 5.10, 2, NULL),
    (N'Rote Beete meets Walnüsse', 12.10, 4, 'Vegan'),

    ('Thunfischsalat', 12.10, 2, 'Mit Thunfisch'),
    ('Caesars Salad', 12.10, 2, N'Mit Hühnchen'),
    ('Gemischter Salat', 12.10, 2, 'Vegan'),
    ('Summer Dreams Salad', 12.10, 2, 'Beste wo gibt'),

    ('Wasser', 1.20, 3, '0.2L'),
    ('Karotten-Saft', 4.70, 3, '0.5L'),
    ('Pago-Erdbeere', 3.90, 3, '0.33L'),
    (N'Freistätter', 5.10, 3, '0.5L'),
    ('Rotwein', 6.20, 3, '0.33L'),

    ('Rinder-Carpaccio', 14.50, 3, 'Bio-Rind vom Maier-Hof'),
    ('Nudelsuppe', 5.10, 3, NULL),
    (N'Rote Beete meets Walnüsse', 12.10, 3, 'Vegan'),
    ('Zwiebelsuppe', 6.80, 3, 'Im Brotlaib'),

    ('Thunfischsalat', 12.10, 3, 'Mit Thunfisch'),
    ('Caesars Salad', 12.10, 3, N'Mit Hühnchen'),
    ('Gemischter Salat', 12.10, 3, 'Vegan'),
    ('Summer Dreams Salad', 12.10, 3, 'Beste wo gibt'),
    ('Rinder Spitzen Salat', 12.10, 3, 'Bio-Rind vom Maier-Hof'),
    ('Kleiner Beilagensalat', 5.90, 3, NULL),

    ('Marillenkuchen', 6.20, 3, 'Marillen vom Garten'),
    ('Tiramisu', 12.10, 3, NULL),

    ('Wasser', 0.0, 4, NULL),
    ('Cola', 5.10, 4, '0.5L'),
    ('Fanta', 4.90, 4, '0.5L'),
    ('Soda', 2.50, 4, NULL),

    (N'Käsetoast', 7.50, 4, NULL),
    ('Bauern Toast', 10.10, 4, 'Mit Speck'),
    ('Spezial Toast', 12.60, 4, N'Mit Speck und Ei, Spezialgewürz'),

    ('Wasser', 0.0, 5, NULL),
    ('Cola', 5.10, 5, '0.5L'),
    ('Fanta', 4.90, 5, '0.5L'),
    ('Soda', 2.50, 5, NULL),
    ('Selbstgemachte Limonade', 7.50, 5, '0,5L'),

    (N'Käsetoast', 7.50, 5, NULL),
    ('Bauern Toast', 10.10, 5, 'Mit Speck'),
    ('Spezial Toast', 12.60, 5, N'Mit Speck und Ei, Spezialgewürz'),
    ('Wiener Schnitzel', 14.10, 5, 'Mit Pommes');

-- MenuItemCategory
INSERT INTO dbo.MenuItemCategory (MenuItemId, CategoryId)
VALUES
    -- Restaurant 1 / Menu 1
    (1, 1),
    (2, 1),

    (3, 2),
    (4, 2),
    (5, 2),

    -- Restaurant 2 / Menu 2
    (6, 3),
    (7, 3),
    (8, 3),
    (9, 3),

    (10, 4),
    (11, 4),
    (12, 4),

    (13, 5),
    (14, 5),
    (15, 5),
    (16, 5),

    -- Restaurant 2 / Menu 3
    (17, 3),
    (18, 3),
    (19, 3),
    (20, 3),
    (21, 3),

    (22, 4),
    (23, 4),
    (24, 4),
    (25, 4),

    (26, 5),
    (27, 5),
    (28, 5),
    (29, 5),
    (30, 5),
    (31, 5),

    (32, 6),
    (33, 6),

    -- Restaurant 3 / Menu 4
    (34, 7),
    (35, 7),
    (36, 7),
    (37, 7),

    (38, 9),
    (39, 9),
    (40, 9),

    -- Restaurant 3 / Menu 5
    (41, 7),
    (42, 7),
    (43, 7),
    (44, 7),
    (45, 7),

    (46, 9),
    (47, 9),
    (48, 9),
    (49, 9);

-- Ingredient
INSERT INTO dbo.Ingredient (MenuItemId, Name)
VALUES
    (1, 'Mozzarella'),
    (1, 'Tomate'),
    (2, 'Salami'),
    (2, 'Ananas'),
    (10, 'Rind vom Hof'),
    (11, 'Nudeln'),
    (12, 'Rote Beete'),
    (12, N'Walnüsse'),
    (13, 'Thunfisch'),
    (13, 'Salat'),
    (14, N'Hühnchen'),
    (14, 'Dressing'),
    (14, 'Gurke'),
    (15, 'Tomate'),
    (15, N'Grüner Salat'),
    (15, 'Karotte'),
    (16, N'Hühnchen'),
    (16, 'Mozarella Sticks'),
    (16, 'Ananas'),
    (22, 'Rind'),
    (22, 'spezial Sauce'),
    (23, 'Nunus'),
    (24, 'Rote Beete'),
    (24, N'Walnüsse'),
    (25, 'Zwiebel'),
    (26, 'Thunfisch'),
    (27, N'Hühnchen'),
    (27, 'Dressing'),
    (27, 'Gurke'),
    (28, 'Tomate'),
    (28, N'Grüner Salat'),
    (28, 'Karotte'),
    (29, N'Hühnchen'),
    (29, 'Mozarella Sticks'),
    (29, 'Ananas'),
    (30, 'Rindvieh'),
    (31, 'gute kleine salat'),
    (32, N'marün'),
    (33, 'Kaffee'),
    (38, N'Käse'),
    (38, 'Toast'),
    (39, 'Speck'),
    (39, 'Toast'),
    (40, 'Speck'),
    (40, 'Toast'),
    (40, 'Ei'),
    (45, 'Erdbeere'),
    (46, N'Käse'),
    (46, 'Toast'),
    (47, 'Speck'),
    (47, 'Toast'),
    (48, 'Speck'),
    (48, 'Toast'),
    (48, 'Ei');

-- OpeningTimes
INSERT INTO dbo.OpeningTimes (DayOfWeek, OpenFrom, OpenTo, RestaurantId)
VALUES
    (0, '08:00', '22:00', 1),
    (1, '08:00', '22:00', 1),
    (2, '08:00', '22:00', 1),
    (3, '08:00', '22:00', 1),
    (4, '08:00', '22:00', 1),
    (5, '08:00', '22:00', 1),
    (6, '08:00', '22:00', 1),

    (0, '10:00', '14:00', 2),
    (0, '17:00', '22:00', 2),
    (1, '10:00', '14:00', 2),
    (1, '17:00', '22:00', 2),
    (2, '10:00', '14:00', 2),
    (2, '17:00', '22:00', 2),
    (3, '10:00', '14:00', 2),
    (3, '17:00', '22:00', 2),
    (4, '10:00', '14:00', 2),
    (4, '17:00', '22:00', 2),

    (0, '10:00', '20:00', 3),
    (1, '10:00', '20:00', 3),
    (3, '10:00', '20:00', 3),
    (4, '11:00', '23:00', 3),
    (5, '11:00', '23:00', 3);

INSERT INTO dbo.OpeningTimes (DayOfWeek, RestaurantId, IsClosed)
VALUES
    (6, 3, 1);

-- DeliveryTerms
INSERT INTO dbo.DeliveryTerms (RestaurantId, MinimumValue, MaxDistanceInKm, DeliveryCosts)
VALUES
    (1, 5, 3, 2.50),
    (1, 10, 6, 4.00),

    (2, 10, 10, 3.50),
    (2, 20, 20, 6.00),

    (3, 0, 5, 3.80);

INSERT INTO dbo.Orders (
    OrderStatus,
    TotalPrice,
    Phone,
    Email,
    Note,
    RestaurantId,
	CustomerOrderToken
)

VALUES
    (0, 25.09, '06601234567', 'max@test.at', N'Bitte ohne Zwiebeln', 1, "WmJ8dNZWdRXiZ5kgWAGc01-lckP3ZRPoD0DgRAA4mfI"),
    (1, 12.50, '06761234567', 'anna@test.at', NULL, 2,  "x_KBFhBEXB74FgkEkLp7bWCDg7RV_UlTUKgYRYf9kEU"),
    (2, 45.80, '06801234567', 'lukas@test.at', N'Lieferung schnell bitte', 3, "OGV46ZxU7yWUBxK23M6qL0xM9uMZFBaAKf2WVlVF-wE");

-- DeliveryAddress
INSERT INTO dbo.DeliveryAddress (
    OrderId,
    Street,
    StreetNumber,
    City,
    PostalCode,
    Country,
	Latitude,
	Longitude
)
VALUES
    (1, N'Teststraße', '10', 'Linz', '4020', 'Austria', 69.420000, 67.670000),
    (2, N'Hauptplatz', '1', 'Wien', '1010', 'Austria', 10.100000, 35.350000),
    (3, N'Bahnhofstraße', '22A', 'Salzburg', '5020', 'Austria', 30.010000, 51.600000);

-- OrderItems
INSERT INTO dbo.OrderItems (OrderId, MenuItemId, Name, Description, Quantity, Price)
VALUES
    (1, 1, N'Pizza Marghi', N'Tomate, Mozzarella', 2, 16.69),
    (1, 3, N'Wasser', N'0.2L', 1, 1.20),
    (1, 4, N'Cola', N'0.5L', 3, 4.20);