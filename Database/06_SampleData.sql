USE NewsstandDB;
GO

DECLARE @Today DATE = GETDATE();

INSERT INTO Users (Username, Password, CanRead, CanInsert, CanUpdate, CanDelete)
VALUES
    ('Admin',   'Admin123', 1, 1, 1, 1),
    ('selda',   '1234',     1, 1, 1, 0),
    ('kerem',   '1234',     1, 1, 0, 0),
    ('stajyer', '1234',     1, 0, 0, 0);

INSERT INTO Publications (Title, PublicationType, Publisher, MonthlyPrice)
VALUES
    (N'Günaydın Haber',    'Newspaper', N'Anadolu Basın Yayın',       600.00),
    (N'Akşam Postası',     'Newspaper', N'Marmara Medya',             540.00),
    (N'Spor Gündemi',      'Newspaper', N'Spor Dünyası Yayıncılık',   480.00),
    (N'Bilim Penceresi',   'Magazine',  N'Bilim Kitaplığı Yayınları', 180.00),
    (N'Teknoloji Dünyası', 'Magazine',  N'Bilim Kitaplığı Yayınları', 200.00),
    (N'Minik Kâşifler',    'Magazine',  N'Çocuk Gelişim Yayınları',   150.00);

INSERT INTO Customers (FirstName, LastName, Phone, Email, Address)
VALUES
    (N'Ayşe',    N'Yılmaz', '0532 101 11 11', N'ayse.yilmaz@example.com', N'Cedidiye Mah. İstanbul Cad. No:12, Düzce'),
    (N'Mehmet',  N'Yılmaz', '0533 102 12 12', NULL,                       N'Kültür Mah. Kalıcı Konutlar B Blok D:4, Düzce'),
    (N'Ayşe',    N'Demir',  '0542 103 13 13', N'aysedemir@example.com',   N'Camikebir Mah. Ankara Cad. No:45, Düzce'),
    (N'Mustafa', N'Kaya',   '0505 104 14 14', NULL,                       N'Uzunmustafa Mah. Okul Sok. No:7, Düzce'),
    (N'Zeynep',  N'Şahin',  '0536 105 15 15', N'zeynep.sahin@example.com', N'Azmimilli Mah. Yıldız Sok. No:3, Düzce'),
    (N'Emre',    N'Çelik',  '0544 106 16 16', N'emre.celik@example.com',  N'Bahçelievler Mah. Çınar Sok. No:21, Düzce'),
    (N'Elif',    N'Öztürk', '0555 107 17 17', NULL,                       N'Aziziye Mah. Atatürk Bulvarı No:88, Bolu'),
    (N'Burak',   N'Aydın',  '0507 108 18 18', N'burak.aydin@example.com', N'Fevzi Çakmak Mah. Gül Sok. No:15, Düzce');

INSERT INTO Subscriptions (CustomerID, PublicationID, StartDate, DurationMonths) VALUES (1, 1, DATEADD(DAY, -60, @Today), 3);
INSERT INTO Subscriptions (CustomerID, PublicationID, StartDate, DurationMonths) VALUES (1, 6, DATEADD(DAY, -30, @Today), 3);
INSERT INTO Subscriptions (CustomerID, PublicationID, StartDate, DurationMonths) VALUES (2, 3, DATEADD(DAY, -170, @Today), 6);
INSERT INTO Subscriptions (CustomerID, PublicationID, StartDate, DurationMonths) VALUES (2, 4, DATEADD(DAY, -25, @Today), 1);
INSERT INTO Subscriptions (CustomerID, PublicationID, StartDate, DurationMonths) VALUES (3, 6, DATEADD(DAY, -300, @Today), 12);
INSERT INTO Subscriptions (CustomerID, PublicationID, StartDate, DurationMonths) VALUES (3, 4, DATEADD(DAY, -150, @Today), 3);
INSERT INTO Subscriptions (CustomerID, PublicationID, StartDate, DurationMonths) VALUES (4, 2, DATEADD(DAY, -340, @Today), 12);
INSERT INTO Subscriptions (CustomerID, PublicationID, StartDate, DurationMonths) VALUES (5, 5, DATEADD(DAY, -90, @Today), 6);
INSERT INTO Subscriptions (CustomerID, PublicationID, StartDate, DurationMonths) VALUES (6, 3, DATEADD(DAY, -95, @Today), 3);
INSERT INTO Subscriptions (CustomerID, PublicationID, StartDate, DurationMonths) VALUES (6, 1, DATEADD(DAY, -10, @Today), 6);
INSERT INTO Subscriptions (CustomerID, PublicationID, StartDate, DurationMonths) VALUES (7, 4, DATEADD(DAY, -45, @Today), 1);
INSERT INTO Subscriptions (CustomerID, PublicationID, StartDate, DurationMonths) VALUES (8, 2, DATEADD(DAY, -120, @Today), 12);

UPDATE Subscriptions SET PaymentStatus = 'Paid' WHERE SubscriptionID IN (1, 3, 5, 6, 7, 8, 10);
UPDATE Subscriptions SET Status = 'Cancelled' WHERE SubscriptionID = 9;
GO
