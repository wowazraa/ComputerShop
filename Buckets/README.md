# Buckets

The pictures of the program. Each folder is one bucket.

| Bucket | Pictures of | Column with the address |
|---|---|---|
| `products` | Things the shop sells | `Products.ImageUrl` |
| `customers` | Customers | `Customers.ImageUrl` |
| `accounts` | Users, also shown in the menu | `Users.ImageUrl` |

The database only keeps an address such as `products/dell-optiplex-7090.jpg`.
`Lib/Adapters/BucketAdapter.cs` reads and writes the files. A new picture is saved
as a JPEG of at most 1000 pixels, with a small copy in `small` for the lists.

The program uses the folder `Buckets` next to `ComputerShop.exe`; building copies
the example pictures there. To use another folder, change `BucketFolder` in
`App.config`. If several computers use the same database, they need the same folder,
for example `\\server\shop\Buckets`.

## Where the example pictures come from

All are free to use (CC0 or public domain). Some show a similar model, not
exactly the product of the example.

| File | Original | By |
|---|---|---|
| dell-optiplex-7090.jpg | [DELL OPTIPLEX 790.JPG](https://commons.wikimedia.org/wiki/File:DELL_OPTIPLEX_790.JPG) | Tokumeigakarinoaoshima |
| asus-rog-strix-gt15.jpg | [TT VB5001 20090711.jpg](https://commons.wikimedia.org/wiki/File:TT_VB5001_20090711.jpg) | pietro.hu.sky |
| lenovo-thinkpad-e14.jpg | [Lenovo T440P.jpg](https://commons.wikimedia.org/wiki/File:Lenovo_T440P.jpg) | Yann Btx |
| hp-pavilion-15.jpg | [15.6" Ноутбук HP Laptop 15s-eq1319ur чёрный.jpg](https://commons.wikimedia.org/wiki/File:15.6%22_%D0%9D%D0%BE%D1%83%D1%82%D0%B1%D1%83%D0%BA_HP_Laptop_15s-eq1319ur_%D1%87%D1%91%D1%80%D0%BD%D1%8B%D0%B9.jpg) | Meeting with |
| kingston-16gb-ddr4-ram.jpg | [Computer Ram](https://stocksnap.io/photo/computer-ram-CK6OQK6JVN) | Tim Sullivan |
| samsung-970-evo-1tb.jpg | [MKNSSDHL1TB-D8.jpg](https://commons.wikimedia.org/wiki/File:MKNSSDHL1TB-D8.jpg) | User5515 |
| logitech-m185-mouse.jpg | [Kompyuter sichqonchasi.jpg](https://commons.wikimedia.org/wiki/File:Kompyuter_sichqonchasi.jpg) | Solijon Solayev |
| logitech-k380-keyboard.jpg | [Wireless keyboard in Chinese.jpg](https://commons.wikimedia.org/wiki/File:Wireless_keyboard_in_Chinese.jpg) | Cartonfox |
| lg-24mp60g-monitor.jpg | [Computer monitor remix transparent.png](https://commons.wikimedia.org/wiki/File:Computer_monitor_remix_transparent.png) | Zzubnik, AGreuet |
| msi-geforce-gtx-1650.jpg | [MSI GeForce GT 1030 2G LP OC Graphics Card 20200604-001.jpg](https://commons.wikimedia.org/wiki/File:MSI_GeForce_GT_1030_2G_LP_OC_Graphics_Card_20200604-001.jpg) | Gary Houston |
