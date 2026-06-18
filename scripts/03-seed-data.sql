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
	
	
	
-- 30 zusätzliche Orders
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
    (0, 25.09, '06601000001', 'kunde01@test.at', N'Bitte heiß liefern', 1, 'seed_order_token_0004_a8F3kLm9Qz'),
    (1, 19.60, '06601000002', 'kunde02@test.at', NULL, 2, 'seed_order_token_0005_B7xLmP92aa'),
    (2, 19.20, '06601000003', 'kunde03@test.at', N'Kontaktlos zustellen', 3, 'seed_order_token_0006_Kk39sPwQ12'),
    (3, 46.02, '06601000004', 'kunde04@test.at', NULL, 1, 'seed_order_token_0007_Zx72LmN0qa'),
    (4, 27.50, '06601000005', 'kunde05@test.at', N'Bitte Besteck beilegen', 2, 'seed_order_token_0008_Pq82LsX19m'),
    (5, 22.50, '06601000006', 'kunde06@test.at', NULL, 3, 'seed_order_token_0009_Qw73NsL22p'),
    (6, 35.88, '06601000007', 'kunde07@test.at', N'Keine Werbung beilegen', 1, 'seed_order_token_0010_Rt64KaY77x'),
    (7, 17.20, '06601000008', 'kunde08@test.at', NULL, 2, 'seed_order_token_0011_Gh82PnT65q'),
    (0, 15.10, '06601000009', 'kunde09@test.at', N'An der Tür läuten', 3, 'seed_order_token_0012_Yu91VmD44c'),
    (1, 49.12, '06601000010', 'kunde10@test.at', NULL, 1, 'seed_order_token_0013_Lp50XcB88v'),

    (2, 18.30, '06601000011', 'kunde11@test.at', N'Nachspeise extra verpacken', 2, 'seed_order_token_0014_Nm33QaZ71d'),
    (3, 21.60, '06601000012', 'kunde12@test.at', NULL, 3, 'seed_order_token_0015_Er91BtK25h'),
    (4, 22.09, '06601000013', 'kunde13@test.at', N'Cola gekühlt', 1, 'seed_order_token_0016_Tz29LsP86j'),
    (5, 16.00, '06601000014', 'kunde14@test.at', NULL, 2, 'seed_order_token_0017_Jk53PoM14s'),
    (6, 22.70, '06601000015', 'kunde15@test.at', N'Bitte bei Nachbar abgeben', 3, 'seed_order_token_0018_Vb40NrC93w'),
    (7, 59.11, '06601000016', 'kunde16@test.at', NULL, 1, 'seed_order_token_0019_Hy78XdQ10n'),
    (0, 16.80, '06601000017', 'kunde17@test.at', N'Ohne Servietten', 2, 'seed_order_token_0020_Cv27MaL68t'),
    (1, 22.60, '06601000018', 'kunde18@test.at', NULL, 3, 'seed_order_token_0021_Wq69PnB37x'),
    (2, 19.09, '06601000019', 'kunde19@test.at', N'Pizza schneiden', 1, 'seed_order_token_0022_Az84KpD02q'),
    (3, 17.20, '06601000020', 'kunde20@test.at', NULL, 2, 'seed_order_token_0023_Mn45XyF81l'),

    (4, 7.50, '06601000021', 'kunde21@test.at', N'Wasser gratis dazu', 3, 'seed_order_token_0024_Lk90QaS55e'),
    (5, 50.82, '06601000022', 'kunde22@test.at', NULL, 1, 'seed_order_token_0025_Bn63RfG19u'),
    (6, 18.40, '06601000023', 'kunde23@test.at', N'Suppe gut verschließen', 2, 'seed_order_token_0026_Po21VxZ47m'),
    (7, 26.70, '06601000024', 'kunde24@test.at', NULL, 3, 'seed_order_token_0027_Xc76NtB04r'),
    (0, 21.69, '06601000025', 'kunde25@test.at', N'Tee ohne Zucker', 1, 'seed_order_token_0028_Qe39LmN66k'),
    (1, 18.00, '06601000026', 'kunde26@test.at', NULL, 2, 'seed_order_token_0029_Fg17WrT82p'),
    (2, 17.60, '06601000027', 'kunde27@test.at', N'Limonade extra kalt', 3, 'seed_order_token_0030_Zu58PlM31c'),
    (3, 43.62, '06601000028', 'kunde28@test.at', NULL, 1, 'seed_order_token_0031_Ds71HaQ93x'),
    (4, 12.40, '06601000029', 'kunde29@test.at', N'Dessert separat', 2, 'seed_order_token_0032_Nx26JkV78b'),
    (5, 14.90, '06601000030', 'kunde30@test.at', NULL, 3, 'seed_order_token_0033_Rm49PcL05z');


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
    (4,  N'Teststraße',        '11',  'Linz',       '4020', 'Austria', 48.306940, 14.285830),
    (5,  N'Hauptplatz',        '2',   'Wien',       '1010', 'Austria', 48.208490, 16.372080),
    (6,  N'Bahnhofstraße',     '23',  'Salzburg',   '5020', 'Austria', 47.809490, 13.055010),
    (7,  N'Kirchengasse',      '4',   'Enns',       '4470', 'Austria', 48.213310, 14.476120),
    (8,  N'Marktstraße',       '18',  'Wels',       '4600', 'Austria', 48.166670, 14.033330),
    (9,  N'Landstraße',        '40',  'Linz',       '4020', 'Austria', 48.300000, 14.291110),
    (10, N'Donauweg',          '7A',  'Enns',       '4470', 'Austria', 48.215000, 14.480000),
    (11, N'Schulstraße',       '9',   'Wien',       '1020', 'Austria', 48.216670, 16.400000),
    (12, N'Parkweg',           '15',  'Graz',       '8010', 'Austria', 47.070710, 15.439500),
    (13, N'Berggasse',         '3',   'Linz',       '4040', 'Austria', 48.320000, 14.280000),

    (14, N'Mühlweg',           '22',  'Steyr',      '4400', 'Austria', 48.050000, 14.416670),
    (15, N'Rosenweg',          '6',   'Salzburg',   '5020', 'Austria', 47.805000, 13.045000),
    (16, N'Feldstraße',        '31',  'Enns',       '4470', 'Austria', 48.210000, 14.470000),
    (17, N'Sonnenstraße',      '12',  'Wien',       '1030', 'Austria', 48.198000, 16.395000),
    (18, N'Industriezeile',    '5',   'Linz',       '4020', 'Austria', 48.290000, 14.305000),
    (19, N'Rathausplatz',      '1',   'Enns',       '4470', 'Austria', 48.214000, 14.476000),
    (20, N'Neue Straße',       '8',   'Wels',       '4600', 'Austria', 48.160000, 14.020000),
    (21, N'Graben',            '13',  'Wien',       '1010', 'Austria', 48.209000, 16.369000),
    (22, N'Blumenweg',         '17',  'Enns',       '4470', 'Austria', 48.211000, 14.482000),
    (23, N'Altstadt',          '20',  'Salzburg',   '5020', 'Austria', 47.800000, 13.043000),

    (24, N'Linzer Straße',     '55',  'Linz',       '4020', 'Austria', 48.301000, 14.287000),
    (25, N'Kaiserstraße',      '14',  'Enns',       '4470', 'Austria', 48.216000, 14.474000),
    (26, N'Mozartgasse',       '19',  'Wien',       '1040', 'Austria', 48.193000, 16.370000),
    (27, N'Stadtplatz',        '30',  'Steyr',      '4400', 'Austria', 48.042000, 14.421000),
    (28, N'Auwiesenstraße',    '2',   'Linz',       '4030', 'Austria', 48.270000, 14.310000),
    (29, N'Buchenweg',         '16',  'Wels',       '4600', 'Austria', 48.158000, 14.030000),
    (30, N'Gartenstraße',      '45',  'Graz',       '8010', 'Austria', 47.068000, 15.440000),
    (31, N'Schnellstraße',     '21',  'Enns',       '4470', 'Austria', 48.217000, 14.479000),
    (32, N'Nebenstraße',       '61',  'Enns',       '4470', 'Austria', 48.212000, 14.471000),
    (33, N'Maximilianstraße',  '10',  'Linz',       '4020', 'Austria', 48.306000, 14.289000);


-- OrderItems
INSERT INTO dbo.OrderItems (
    OrderId,
    MenuItemId,
    Name,
    Description,
    Quantity,
    Price
)
VALUES
    (4,  1,  N'Pizza Marghi',              N'Tomate, Mozzarella',                 1, 16.69),
    (4,  4,  N'Cola',                      N'0.5L',                               2, 4.20),

    (5,  10, N'Rinder-Carpaccio',          N'Bio-Rind vom Maier-Hof',             1, 14.50),
    (5,  6,  N'Wasser',                    N'0.2L',                               1, 1.20),
    (5,  8,  N'Pago-Erdbeere',             N'0.33L',                              1, 3.90),

    (6,  49, N'Wiener Schnitzel',          N'Mit Pommes',                         1, 14.10),
    (6,  42, N'Cola',                      N'0.5L',                               1, 5.10),

    (7,  2,  N'Pizza Salami',              N'Salami, Annanas',                    1, 42.42),
    (7,  3,  N'Wasser',                    N'0.2L',                               3, 1.20),

    (8,  22, N'Rinder-Carpaccio',          N'Bio-Rind vom Maier-Hof',             1, 14.50),
    (8,  25, N'Zwiebelsuppe',              N'Im Brotlaib',                        1, 6.80),
    (8,  21, N'Rotwein',                   N'0.33L',                              1, 6.20),

    (9,  38, N'Käsetoast',                 NULL,                                  1, 7.50),
    (9,  39, N'Bauern Toast',              N'Mit Speck',                          1, 10.10),
    (9,  36, N'Fanta',                     N'0.5L',                               1, 4.90),

    (10, 1,  N'Pizza Marghi',              N'Tomate, Mozzarella',                 2, 16.69),
    (10, 5,  N'Tee',                       N'0.33L',                              1, 2.50),

    (11, 14, N'Caesars Salad',             N'Mit Hühnchen',                       1, 12.10),
    (11, 11, N'Nudelsuppe',                NULL,                                  1, 5.10),

    (12, 40, N'Spezial Toast',             N'Mit Speck und Ei, Spezialgewürz',    1, 12.60),
    (12, 37, N'Soda',                      NULL,                                  1, 2.50),

    (13, 2,  N'Pizza Salami',              N'Salami, Annanas',                    1, 42.42),
    (13, 4,  N'Cola',                      N'0.5L',                               1, 4.20),
    (13, 5,  N'Tee',                       N'0.33L',                              1, 2.50),

    (14, 33, N'Tiramisu',                  NULL,                                  1, 12.10),
    (14, 32, N'Marillenkuchen',            N'Marillen vom Garten',                1, 6.20),

    (15, 45, N'Selbstgemachte Limonade',   N'0,5L',                               1, 7.50),
    (15, 49, N'Wiener Schnitzel',          N'Mit Pommes',                         1, 14.10),

    (16, 1,  N'Pizza Marghi',              N'Tomate, Mozzarella',                 1, 16.69),
    (16, 3,  N'Wasser',                    N'0.2L',                               1, 1.20),
    (16, 4,  N'Cola',                      N'0.5L',                               1, 4.20),

    (17, 13, N'Thunfischsalat',            N'Mit Thunfisch',                      1, 12.10),
    (17, 8,  N'Pago-Erdbeere',             N'0.33L',                              1, 3.90),

    (18, 39, N'Bauern Toast',              N'Mit Speck',                          2, 10.10),
    (18, 37, N'Soda',                      NULL,                                  1, 2.50),

    (19, 2,  N'Pizza Salami',              N'Salami, Annanas',                    1, 42.42),
    (19, 1,  N'Pizza Marghi',              N'Tomate, Mozzarella',                 1, 16.69),

    (20, 15, N'Gemischter Salat',          N'Vegan',                              1, 12.10),
    (20, 7,  N'Karotten-Saft',             N'0.5L',                               1, 4.70),

    (21, 40, N'Spezial Toast',             N'Mit Speck und Ei, Spezialgewürz',    1, 12.60),
    (21, 42, N'Cola',                      N'0.5L',                               1, 5.10),
    (21, 43, N'Fanta',                     N'0.5L',                               1, 4.90),

    (22, 1,  N'Pizza Marghi',              N'Tomate, Mozzarella',                 1, 16.69),
    (22, 3,  N'Wasser',                    N'0.2L',                               2, 1.20),

    (23, 24, N'Rote Beete meets Walnüsse', N'Vegan',                              1, 12.10),
    (23, 20, N'Freistätter',               N'0.5L',                               1, 5.10),

    (24, 38, N'Käsetoast',                 NULL,                                  1, 7.50),
    (24, 34, N'Wasser',                    NULL,                                  1, 0.00),

    (25, 2,  N'Pizza Salami',              N'Salami, Annanas',                    1, 42.42),
    (25, 4,  N'Cola',                      N'0.5L',                               2, 4.20),

    (26, 16, N'Summer Dreams Salad',       N'Beste wo gibt',                      1, 12.10),
    (26, 11, N'Nudelsuppe',                NULL,                                  1, 5.10),
    (26, 6,  N'Wasser',                    N'0.2L',                               1, 1.20),

    (27, 49, N'Wiener Schnitzel',          N'Mit Pommes',                         1, 14.10),
    (27, 48, N'Spezial Toast',             N'Mit Speck und Ei, Spezialgewürz',    1, 12.60),

    (28, 1,  N'Pizza Marghi',              N'Tomate, Mozzarella',                 1, 16.69),
    (28, 5,  N'Tee',                       N'0.33L',                              2, 2.50),

    (29, 30, N'Rinder Spitzen Salat',      N'Bio-Rind vom Maier-Hof',             1, 12.10),
    (29, 31, N'Kleiner Beilagensalat',     NULL,                                  1, 5.90),

    (30, 47, N'Bauern Toast',              N'Mit Speck',                          1, 10.10),
    (30, 45, N'Selbstgemachte Limonade',   N'0,5L',                               1, 7.50),

    (31, 2,  N'Pizza Salami',              N'Salami, Annanas',                    1, 42.42),
    (31, 3,  N'Wasser',                    N'0.2L',                               1, 1.20),

    (32, 32, N'Marillenkuchen',            N'Marillen vom Garten',                1, 6.20),
    (32, 21, N'Rotwein',                   N'0.33L',                              1, 6.20),

    (33, 38, N'Käsetoast',                 NULL,                                  1, 7.50),
    (33, 37, N'Soda',                      NULL,                                  1, 2.50),
    (33, 36, N'Fanta',                     N'0.5L',                               1, 4.90);