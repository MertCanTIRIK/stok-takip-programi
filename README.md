# Stok Takip Sistemi

[Türkçe](#türkçe) | [English](#english)

![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET_Framework-4.7.2-512BD4?logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows_Forms-GUI-0078D6)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?logo=microsoftsqlserver&logoColor=white)

| | | |
|---|---|---|
| ![Giriş](docs/ekran-goruntuleri/01-giris.png) | ![Depolar](docs/ekran-goruntuleri/02-depolar.png) | ![Stok listesi](docs/ekran-goruntuleri/03-stok-listesi.png) |
| Giriş ekranı | Depolar | Depodaki ürünler |

<sub>Ekran görüntüleri örnek verilerle alınmıştır. Windows'ta yazı tipleri ve kenarlıklar biraz farklı görünür.</sub>

---

## Türkçe

### Hakkında
Birden fazla deponun ürünlerini, adetlerini ve değerlerini takip etmek için geliştirilmiş bir Windows masaüstü uygulamasıdır.

### Özellikler
- Kullanıcı kaydı ve girişi
- Depo ekleme, açma, detay görme ve silme
- Depodaki ürünleri ekleme, düzenleme, silme ve detay görme
- Ürüne resim ekleme
- Ürün başına toplam değer (adet × birim fiyat), depo başına toplam ürün, adet ve değer
- Silinen kayıtlar veritabanından silinmez, silindi olarak işaretlenir (soft delete)
- Yuvarlatılmış köşeli, modern görünümlü arayüz

### Kullanılan teknolojiler
- **C#**, **.NET Framework 4.7.2**
- **Windows Forms** (masaüstü arayüz)
- **ADO.NET** (`System.Data.SqlClient`) ve **Microsoft SQL Server**

### Veritabanı
SQL Server üzerinde `StokTakipDB` veritabanı kullanılır. Tabloları oluşturmak için `veritabani/kurulum.sql` dosyası hazırdır.

| Tablo | İçerik |
|---|---|
| `Users` | Kullanıcı adı, şifre, aktiflik |
| `Warehouses` | Depo adı, oluşturulma tarihi, silindi bilgisi |
| `StockItems` | Ürün adı, adet, birim fiyat, resim yolu, tarihler, silindi bilgisi |

### Kurulum
1. **Visual Studio** (".NET masaüstü geliştirme" iş yükü) ve **SQL Server** (Express sürümü yeterli) kurun.
2. **SQL Server Management Studio** ile `veritabani/kurulum.sql` dosyasını açıp çalıştırın.
3. `App.config` içindeki bağlantı cümlesi varsayılan olarak `localhost\SQLEXPRESS` sunucusuna bağlanır. SQL Server'ınızın adı farklıysa `Server=` kısmını değiştirin:
   ```xml
   <add name="DefaultConnection"
        connectionString="Server=localhost\SQLEXPRESS;Database=StokTakipDB;Trusted_Connection=True;TrustServerCertificate=True;" />
   ```
4. `mert_can_stok_takip_sistemi.csproj` dosyasını Visual Studio ile açın ve **F5** ile çalıştırın.
5. Giriş ekranında **Hesabım yok, kayıt olun** ile hesap oluşturun.

### Kendinize uyarlama
- **Veritabanı sunucusu:** Sadece `App.config` içindeki bağlantı cümlesini değiştirmeniz yeterli.
- **Ürün alanları:** `StockItems` tablosuna sütun ekleyip `Models.cs` içindeki `StockItem` sınıfına ve `StockItemDialog.cs` formuna karşılık gelen alanı ekleyin.
- **Renkler ve görünüm:** Tüm renkler ve yazı tipleri `ThemeHelper.cs` dosyasındadır.
- **Para birimi:** Fiyat biçimi `StockForm.cs` içindeki tablo sütunlarında ayarlanır.

---

## English

### About
A Windows desktop application for tracking products, quantities and values across multiple warehouses.

### Features
- User registration and login
- Create, open, view and delete warehouses
- Add, edit, delete and view products, with an optional product image
- Total value per product and totals per warehouse
- Soft delete: deleted records are flagged, not removed
- Modern interface with rounded controls

### Tech stack
C#, .NET Framework 4.7.2, Windows Forms, ADO.NET and Microsoft SQL Server.

### Database
Uses a SQL Server database named `StokTakipDB` with `Users`, `Warehouses` and `StockItems` tables. The schema script is in `veritabani/kurulum.sql`.

### Getting started
1. Install **Visual Studio** (.NET desktop development) and **SQL Server** (Express is enough).
2. Run `veritabani/kurulum.sql` in SQL Server Management Studio.
3. The connection string in `App.config` uses `localhost\SQLEXPRESS` by default; change `Server=` if your server name is different.
4. Open `mert_can_stok_takip_sistemi.csproj` and press **F5**.
5. Create an account from the login screen.

### Customizing
- Change only the connection string in `App.config` to use another server.
- Add columns to `StockItems`, then to the `StockItem` class in `Models.cs` and the `StockItemDialog.cs` form.
- Colors and fonts are in `ThemeHelper.cs`.

---

**Geliştirici / Developer:** Mert Can Tırık

Tüm hakları saklıdır. Bu depo portföy amacıyla paylaşılmıştır. / All rights reserved. Shared for portfolio purposes.
