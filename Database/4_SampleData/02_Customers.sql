-- FILE:      Database/4_SampleData/02_Customers.sql
-- PURPOSE:   Eight customers.
-- WHEN:      Install.ps1 runs this folder only while the table Users is empty.

INSERT INTO Customers (FirstName, LastName, Phone, Email, City) VALUES
(N'Ahmet',  N'Yılmaz', N'05321110001', N'ahmet.yilmaz@mail.com', N'İstanbul'),
(N'Ayşe',   N'Demir',  N'05332220002', N'ayse.demir@mail.com',   N'Ankara'),
(N'Mehmet', N'Özkan',  N'05343330003', N'mehmet.ozkan@mail.com', N'İzmir'),
(N'Fatma',  N'Şahin',  N'05354440004', N'fatma.sahin@mail.com',  N'Bursa'),
(N'Ali',    N'Çelik',  N'05365550005', NULL,                     N'Antalya'),
(N'Zeynep', N'Işık',   N'05376660006', N'zeynep.isik@mail.com',  N'Eskişehir'),
(N'İsmail', N'Kaya',   N'05387770007', N'ismail.kaya@mail.com',  N'Konya'),
(N'Elif',   N'Aydın',  N'05398880008', N'elif.aydin@mail.com',   N'Trabzon');
GO
