# Çalışma notları

Bu dosya sözlü sınavda anlatmak içindir. Ekranlar, sütunlar ve kurallar projedeki kod ile `Database` klasöründeki scriptlerden alınmıştır.

## Dosyalar ne işe yarar

`Program.cs` uygulamayı açar. Önce giriş penceresi gelir. Giriş başarılıysa ana menü açılır. Çıkış düğmesi ana menüyü `Retry` ile kapatır. Program o zaman girişi yeniden gösterir. Başka bir kapanışta program biter. Ana menü kapanınca `Session.Clear()` çalışır.

`App.config` bağlantı cümlesini tutar. Adı `ComputerShopDB` olan satır şudur: `Server=localhost;Database=ComputerShopDB;Integrated Security=True;TrustServerCertificate=True`.

`ComputerShop.csproj` projeyi .NET Framework 4.8 ve Windows Forms olarak derler. Excel için tek paket ClosedXML'dir. Ekranlar kodla kurulur. Designer dosyası yoktur.

`Data/Db.cs` veritabanı kapısını tek yerde toplar. `GetConnection` bağlantı cümlesini okur. `GetTable` bir `SELECT` sonucunu `DataTable` olarak getirir. `Execute` ekleme, güncelleme ve silme gibi komutları çalıştırır. `ExecuteScalar` tek değer döndürür. Parametreler komuta tek tek eklenir. Kullanıcının yazdığı metin SQL cümlesinin içine yapıştırılmaz.

`Helpers/Session.cs` giriş yapan kişiyi tutar: `UserID`, `UserName`, `FullName` ve `IsAdmin`. Dört yetki biti de burada durur. `Can` metodu yöneticiye her iş için true döner. Yönetici değilse ilgili bite bakar. `LoadPermissions` bu bitleri her form açılışında `Users` tablosundan yeniden okur.

`Helpers/UiHelper.cs` etiket, kutu ve düğmeyi panele koyar. Izgarayı doldurur ve mesaj kutularını gösterir. Hata numarası 2627 veya 2601 ise "This record already exists." der. 547 ise kural veya kullanım hatası der. 3154 ise yedek başka veritabanına aittir. Bağlantı hatalarında veritabanına bağlanılamadığını söyler.

`Forms/LoginForm.cs` kullanıcı adı ve şifreyi sorar. Şifre kutusu yıldızlıdır. Enter tuşu giriş düğmesine bağlıdır. Sorgu `Password = @Password` kullanır. Şifre düz metindir. Kullanıcı pasifse satır gelmez ve "Wrong user name or password." görünür.

`Forms/MainForm.cs` dokuz modül düğmesi ve Log Out gösterir. Okuma yetkisi Customers, Products, Sales, Service, Reports ve Data Transfer düğmelerini açar. Deleted Records silme yetkisi ister. Users ve Backup yalnız yöneticiye açıktır.

`Forms/CustomersForm.cs` müşteri ekler, ad ve telefon gibi alanları günceller, kaydı pasif yapar ve yeniden açar. Telefon 11 haneli olmalı ve 0 ile başlamalıdır. Metin alanlarında noktalı virgül yasaktır. Boş e-posta ve boş şehir veritabanında null olur. Silme `DELETE` değildir. `IsActive` 0 yapılır.

`Forms/ProductsForm.cs` aynı pasif etme mantığını üründe kullanır. Yeni kayıtta fiyat 1, stok 0, garanti 24 aydır. Kategori Desktop, Laptop, Component veya Peripheral olur. Aynı marka ve ürün adı ikinci kez yazılamaz.

`Forms/SalesForm.cs` satış ekler, günceller ve siler. Açılışta satır seçili değildir. Müşteri ve ürün listesi önce aktiftir. Düzenlenen satışın pasif müşterisi veya ürünü listede yine görünür. Birim fiyat kutusu salt okunurdur. Aynı ürün güncellenirse eski birim fiyat kalır. Ürün değişirse yeni ürünün güncel fiyatı yazılır. Ekrandaki toplam, adet çarpı birim fiyattır. Stok yetmezse kayıt gitmez. Satışı yapan kişi yalnız eklemede `UserID` olarak yazılır. Güncelleme bu kişiyi değiştirmez.

`Forms/ServiceForm.cs` servis kaydı ekler ve günceller. Garanti işaretliyken ücret 0 olur ve kilitlenir. Yeni kayıt durumu Waiting olur. Durum listesi satıra tıklanınca açılır. Program `DeliveryDate` sütununa yazmaz. Teslim tarihi, durum Delivered olunca tetikleyiciden gelir. Başka bir duruma çekilince tetikleyici tarihi boşaltır.

`Forms/DeletedRecordsForm.cs` `DeletedRecords` tablosunu salt okunur gösterir. Ekleme ve silme düğmesi yoktur. Silme yetkisi yoksa pencere kapanır.

`Forms/UsersForm.cs` yalnız yöneticidedir. Kullanıcı ekler, ad soyadı günceller, şifre kutusuna yeni bir değer yazılırsa şifreyi değiştirir, kullanıcıyı pasif yapar ve açar. Dört kutu Read, Insert, Update ve Delete değerlerini tutar. Bunları `Save Permissions` yazar. Admin hesabı pasif yapılamaz. Kullanıcı adı ve yetkileri değişmez. Read kalkınca diğer üçü de kalkar. Diğerlerinden biri işaretlenince Read de gelir. Şifre 4 karakterden kısa olamaz.

`Forms/ReportsForm.cs` beş raporu bir kutudan seçtirir. Customer Search `sp_SearchCustomers` prosedürünü çağırır. Sales `sp_SalesReport` prosedürünü çağırır. Service, Low Stock ve Sales Summary formun içindeki `SELECT` cümleleridir. Excel yazımı da bu dosyadadır. Ayrı bir Excel sınıfı yoktur.

`Forms/DataTransferForm.cs` müşterileri CSV ile alır ve verir. Ayırıcı noktalı virgüldür. Dosya UTF-8 ve BOM ile yazılır. Başlık tam olarak `FirstName;LastName;Phone;Email;City` olmalıdır. İçe aktarma ekleme yetkisi ister. Dışa aktarma okuma yetkisi ister ve yalnız aktif müşterileri yazar.

`Forms/BackupForm.cs` yöneticiye yedek ve geri yükleme verir. Klasör `C:\SqlBackup` yoksa oluşturulur. Servis hesabı bu klasöre yazamazsa ekranda `NT Service\MSSQLSERVER cannot write to C:\SqlBackup.` yazar. Yedek dosyasının adında tarih ve saat vardır.

`Database/01_setup.sql` veritabanını, altı tabloyu, indeksleri, üç tetikleyiciyi ve iki prosedürü kurar. Kurtarma modeli SIMPLE olur.

`Database/02_seed.sql` Admin, staff, 8 müşteri, 10 ürün, 8 satış ve 6 servis kaydı ekler. Satış eklenince stok tetikleyicisi stoğu düşürür.

`SampleData/customers.csv` deneme dosyasıdır. Bir satır yeni ve geçerlidir. Bir satırın telefonu tablodaki `05321110001` değeridir. Bir satırın telefonu 0 ile başlamaz.

## Bir düğme veritabanına nasıl gider

Müşteri ekleme örneği:

1. Kullanıcı Customers ekranında Add düğmesine basar.
2. Düğme kapalıysa zaten basılamaz. Basılırsa metot `Session.Can("Insert")` ile yeniden bakar.
3. Form ad, soyad, telefon ve e-postayı kontrol eder.
4. Değerler `SqlParameter` nesnelerine konur. Telefon `VarChar(11)`, diğer metinler `NVarChar` olur.
5. `Db.Execute` bağlantıyı açar ve parametreli `INSERT` çalıştırır.
6. SQL Server telefonun tekil olup olmadığına ve telefon kuralına bakar.
7. Satır yazılırsa "Customer added." gelir. 2627 hatası gelirse kullanıcı "This record already exists." görür.

Satış ekleme aynı yolu kullanır, ama kayıttan önce program stok tablosunu okur. İstenen adet stoktan büyükse `INSERT` çalışmaz ve "Not enough stock." gelir. Kayıt olursa `trg_Sales_Stock` stoğu düşürür.

Satış silme de önce `DeletedRecords` tablosuna bir satır yazar. `TableName` değeri `Sales`, `DeletedBy` değeri giriş yapan kullanıcının adıdır. Sonra `DELETE FROM dbo.Sales` çalışır. `trg_Sales_Delete` bu silme yerine geçip stoğu geri koyar ve satışı siler. Tetikleyici arşiv satırını yazmaz. SSMS içinden yapılan düz silme de arşive düşmez. Servis silmede arşiv satırının tablo adı `ServiceRecords` olur. Servis silmenin stok etkisi yoktur.

Serviste durum güncellenince program `DeliveryDate` göndermez. `trg_Service_Status` durum gerçekten değiştiyse tarihi `GETDATE()` ile doldurur veya boşaltır.

Rapor düğmesi `Show`, seçilen rapora göre prosedür veya `SELECT` çalıştırır. Excel düğmesi ekrandaki `DataTable` tablosunu dosyaya yazar. Yeni bir sorgu çalıştırmaz.

Yedek düğmesi `BACKUP DATABASE ComputerShopDB TO DISK = @path WITH INIT` çalıştırır. Geri yükleme önce sorar, havuzları temizler, `master` veritabanına bağlanır, veritabanını tek kullanıcı yapar, `REPLACE` olmadan geri yükler ve en sonda çok kullanıcılı moda alır. Komut zaman aşımı 0'dır. İş bitince kullanıcıdan programı yeniden başlatması istenir.

## Sözlü sorular

Cevaplar kısa ve İngilizcedir.

### 1. Where is the connection string?

It is in `App.config`, under the name `ComputerShopDB`. `Db.GetConnection` reads it with `ConfigurationManager`. The database name is `ComputerShopDB`.

### 2. How does login check the password?

`LoginForm` runs one parameterized `SELECT`. The `WHERE` clause compares `Password` with `=` . The password is a normal `NVARCHAR` column. There is no separate password table.

### 3. Why can an inactive user not log in?

The login query also says `IsActive = 1`. If the user is inactive, the query returns no row, and the message is "Wrong user name or password."

### 4. What does Session.Can do when the user is an admin?

It returns true for Read, Insert, Update, and Delete. The admin does not depend on the four bits for that check. For any other user, `Can` returns the matching bit from `Users`.

### 5. What can the staff user do?

`staff` has `CanRead = 1` and `CanInsert = 1`. Update and Delete are 0. Add and Clear stay enabled. Update, Delete, and Activate stay disabled. Deleted Records, Users, and Backup stay disabled.

### 6. Why is the permission checked twice?

The button is disabled so the user can see the rule. The click handler checks again so a disabled action is not saved if the button is used anyway.

### 7. What does Delete mean for a customer or a product?

It sets `IsActive` to 0. The row stays, so old sales still have a customer and a product. Show inactive lists those rows. Activate sets `IsActive` back to 1 and needs update permission.

### 8. What is the phone rule?

The phone is exactly 11 digits and it starts with 0. The table has a `CHECK` for the same pattern, and the phone is unique.

### 9. Why is a semicolon rejected on the customer and product screens?

The character `;` is not allowed in those text fields. The CSV file also uses `;` as the separator, so a semicolon inside a name would break a row.

### 10. What does the user see when a phone or a user name already exists?

SQL Server raises 2627 or 2601. `UiHelper.ShowError` shows "This record already exists."

### 11. Why does Sales store UnitPrice?

It is the price of that sale. If the catalog price changes later, the old sale must keep the old price. This is a fact about the sale, so it fits third normal form.

### 12. How is the total calculated?

There is no `TotalPrice` column. The screen and `sp_SalesReport` use `Quantity * UnitPrice`. The sales summary uses `SUM` of that same product.

### 13. What happens if the quantity is greater than the stock?

The program shows "Not enough stock." and does not save. On an update of the same product, the allowed quantity is the current stock plus the quantity already saved on that sale. The stock check in the table still stops a negative stock.

### 14. What does trg_Sales_Stock do?

It runs after insert and after update. It subtracts the new quantity from the stock. On an update it first gives back the old quantity, because the net is new quantity minus old quantity. If the product changes, the old product gets its quantity back and the new product loses the new quantity.

### 15. What does trg_Sales_Delete do?

It is an `INSTEAD OF DELETE` trigger. It adds the sold quantity back to the product and then deletes the sale. It does not insert a row into `DeletedRecords`.

### 16. Who writes the archive row?

The C# delete code writes it. For a sale, `TableName` is `Sales`. For a service job, `TableName` is `ServiceRecords`. `DeletedBy` is `Session.UserName`. A direct delete in SSMS does not write this row.

### 17. When is DeliveryDate filled?

The service form does not send `DeliveryDate`. `trg_Service_Status` sets it to `GETDATE()` when the status changes to Delivered. If the status changes to another value, the trigger sets the date to null. The date changes only when the status actually changes.

### 18. What is the warranty rule?

If `IsUnderWarranty` is 1, `ServiceFee` must be 0. The screen sets the fee to 0 and disables the fee box. The table has the same `CHECK`.

### 19. Which reports use stored procedures?

Only two. Customer Search uses `sp_SearchCustomers`. Sales uses `sp_SalesReport`. Service, Low Stock, and Sales Summary are `SELECT` statements inside `ReportsForm`.

### 20. Why can a search for "ış" or "İs" work?

The name filters use `LIKE` with the typed text and `%`. The server collation treats Turkish letters as different letters, so `ış` can match `Işık` and `İs` can match `İsmail`. The parameters are `NVARCHAR`, so the Turkish characters are not lost.

### 21. Where is the Excel code?

It is the `ExportToExcel` method in `ReportsForm.cs`. It uses ClosedXML. The sheet has the column names and the rows that are already on the screen.

### 22. What does CSV import report?

It shows "X added, Y skipped" and then the line numbers and reasons. A bad row is skipped and the next row is still tried. A wrong header imports nothing. An empty email is stored as null. An existing phone is skipped.

### 23. Why should the sample CSV be edited in Notepad?

The file is UTF-8 with a BOM, and the phone starts with 0. Saving it from Excel can remove that 0, and the phone rule then rejects the row.

### 24. What is the backup statement?

`BACKUP DATABASE ComputerShopDB TO DISK = @path WITH INIT`. The path is a parameter. The file name contains the date and time. The folder is `C:\SqlBackup`.

### 25. Why does restore not need a log backup?

`01_setup.sql` sets the database to the SIMPLE recovery model. A full backup of this same database can be restored without a log backup.

### 26. Why is REPLACE not used, and what is error 3154?

The restore command has no `REPLACE`. If the backup belongs to another database, SQL Server returns 3154. The program shows "This backup belongs to another database."

### 27. What is the restore order?

The program asks for confirmation, calls `SqlConnection.ClearAllPools()`, connects to `master`, sets `ComputerShopDB` to single user with rollback immediate, restores from disk, and sets multi user in the final step. `CommandTimeout` is 0. After success the user must restart the application.

### 28. What cannot be changed on the Admin account?

The Admin account cannot be deactivated. Its user name and its four permission bits cannot be changed. The full name can be updated, and a new password can be saved when the password box is filled.

### 29. What do the three normal forms mean here?

First normal form: each column has one value, and a sale has one product id plus a quantity. Second normal form: each table has one primary key, so there is no partial dependency. Third normal form: city stays on the customer and the product name stays on the product. `Sales.UnitPrice` stays on the sale because it is the historical price of that sale.

### 30. What are the six tables, three triggers, and two procedures?

The tables are `Users`, `Customers`, `Products`, `Sales`, `ServiceRecords`, and `DeletedRecords`. The triggers are `trg_Sales_Stock`, `trg_Sales_Delete`, and `trg_Service_Status`. The procedures are `sp_SearchCustomers` and `sp_SalesReport`.
