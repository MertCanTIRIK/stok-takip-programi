# Stok Takip Sistemi

[Türkçe](#türkçe) | [English](#english)

![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET_Framework-4.7.2-512BD4?logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows_Forms-GUI-0078D6)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?logo=microsoftsqlserver&logoColor=white)

![Kısa tanıtım videosu / Short demo](docs/ekran-goruntuleri/tanitim.gif)

| | |
|---|---|
| ![Giriş](docs/ekran-goruntuleri/01-giris.png) Giriş ekranı / Login | ![Depolar](docs/ekran-goruntuleri/02-depolar.png) Depolar / Warehouses |
| ![Stok listesi](docs/ekran-goruntuleri/03-stok-listesi.png) Depodaki ürünler / Products | ![Ürün detayı](docs/ekran-goruntuleri/04-urun-detayi.png) Ürün detayı / Product details |

<sub>Görüntüler örnek verilerle, Linux üzerinde alınmıştır. Windows'ta yazı tipleri ve kenarlıklar biraz farklı görünür. / Captured on Linux with sample data; fonts and borders look slightly different on Windows.</sub>

---

## Türkçe

### Bu proje ne işe yarar?
Bir işletmenin depolarında hangi üründen kaç tane olduğunu ve bu ürünlerin toplam değerini takip eden bir Windows masaüstü programıdır. Kâğıda ya da Excel'e yazmak yerine ürünleri tek bir yerde görürsünüz. Birden fazla deponuz varsa her birini ayrı ayrı yönetebilirsiniz.

### Nasıl kullanılır?
1. Programı açıp bir hesap oluşturur ve giriş yaparsınız.
2. **Yeni depo ekle** kutusuna adını yazarak depo eklersiniz. Örnek: "Merkez Depo".
3. Depoyu seçip **Depoyu Aç** dersiniz ve ürünlerin listesi gelir.
4. **Ürün Ekle** ile ürünün adını, adedini, birim fiyatını ve isterseniz resmini girersiniz.
5. Program toplam ürün sayısını, toplam adedi ve toplam değeri kendisi hesaplar.

### Özellikler
- Kullanıcı kaydı ve girişi
- İstediğiniz kadar depo ekleme, açma, detayını görme ve silme
- Ürün ekleme, düzenleme, silme, detayını görme ve ürüne resim ekleme
- Ürün başına toplam değer (adet × birim fiyat) ve depo başına genel toplamlar
- Silinen kayıtlar tamamen yok olmaz, "silindi" diye işaretlenir. Böylece yanlış silinen bilgi veritabanında kalır.
- Şifreler okunabilir hâlde değil, geri çevrilemeyen bir özet (PBKDF2) olarak saklanır.

### Kullanılan teknolojiler
| Teknoloji | Ne için kullanıldı? |
|---|---|
| **C#** ve **.NET Framework 4.7.2** | Programın kendisi |
| **Windows Forms** | Pencereler, düğmeler ve tablolar |
| **Microsoft SQL Server** | Bilgilerin saklandığı veritabanı |
| **ADO.NET** (`System.Data.SqlClient`) | Program ile veritabanı arasındaki bağlantı |

### Veritabanı
Bilgiler SQL Server'da `StokTakipDB` adlı veritabanında durur. Tabloları elle oluşturmanız gerekmez, `veritabani/kurulum.sql` dosyası hepsini kurar.

| Tablo | İçinde ne var? |
|---|---|
| `Users` | Kullanıcı adı, şifre özeti, hesabın aktif olup olmadığı |
| `Warehouses` | Depo adı, oluşturulma tarihi, silindi bilgisi |
| `StockItems` | Ürün adı, adet, birim fiyat, resim yolu, tarihler, silindi bilgisi |

Her ürün `WarehouseId` alanıyla bir depoya bağlıdır.

### Kurulum
**1. Projeyi indirin.** İki yoldan biri yeterlidir:

- **Kolay yol:** Bu sayfanın üstündeki yeşil **Code** düğmesine basın, **Download ZIP** seçin ve inen dosyayı klasöre çıkarın.
- **Git ile:**
  ```bash
  git clone https://github.com/MertCanTIRIK/stok-takip-programi.git
  cd stok-takip-programi
  ```

**2. Gerekli programları kurun** (Windows gerekir, ikisi de ücretsizdir):
- [Visual Studio Community](https://visualstudio.microsoft.com/tr/vs/community/). Kurarken **".NET masaüstü geliştirme"** seçeneğini işaretleyin.
- [SQL Server Express](https://www.microsoft.com/tr-tr/sql-server/sql-server-downloads) ve SQL Server Management Studio (SSMS).

**3. Veritabanını oluşturun.** SSMS'i açıp sunucunuza bağlanın, `veritabani/kurulum.sql` dosyasını açın ve **F5** ile çalıştırın.

**4. Bağlantıyı kontrol edin.** Program varsayılan olarak `localhost\SQLEXPRESS` sunucusuna bağlanır. Sizin sunucunuzun adı farklıysa `App.config` dosyasında `Server=` kısmını değiştirin:
```xml
<add name="DefaultConnection"
     connectionString="Server=localhost\SQLEXPRESS;Database=StokTakipDB;Trusted_Connection=True;TrustServerCertificate=True;" />
```

**5. Çalıştırın.** `mert_can_stok_takip_sistemi.csproj` dosyasını Visual Studio ile açıp **F5** tuşuna basın.

**6. Hesap açın.** Giriş ekranındaki **Hesabım yok, kayıt olun** yazısına tıklayın.

### Sık karşılaşılan sorunlar
| Sorun | Çözüm |
|---|---|
| "Veritabanı hatası" çıkıyor | SQL Server'ın çalıştığından ve `App.config` içindeki sunucu adının doğru olduğundan emin olun. |
| `StokTakipDB` bulunamadı | 3. adımdaki `kurulum.sql` dosyasını çalıştırın. |
| Visual Studio projeyi açmıyor | Visual Studio Installer'dan ".NET masaüstü geliştirme" seçeneğini ve .NET Framework 4.7.2 paketini ekleyin. |

### Kendinize uyarlama
- **Veritabanı sunucusu:** `App.config` içindeki bağlantı satırı.
- **Yeni ürün alanı:** `StockItems` tablosuna sütun ekleyin, sonra `Models.cs` içindeki `StockItem` sınıfına, `Database.cs` sorgularına ve `StockItemDialog.cs` formuna aynı alanı ekleyin.
- **Renkler ve yazı tipleri:** `ThemeHelper.cs`.
- **Para biçimi:** `StockForm.cs` içindeki tablo sütunları.

---

## English

### What does this project do?
It is a Windows desktop program that keeps track of how many of each product a business has in its warehouses and what they are worth. Instead of paper or spreadsheets, you see everything in one place. If you have more than one warehouse, you can manage each of them separately.

### How do you use it?
1. Open the program, create an account and log in.
2. Add a warehouse by typing its name into the **Yeni depo ekle** (Add warehouse) box.
3. Select it and press **Depoyu Aç** (Open warehouse) to see its products.
4. Press **Ürün Ekle** (Add product) and enter the name, quantity, unit price and, if you like, a picture.
5. The program calculates the number of products, total quantity and total value for you.

### Features
- User registration and login
- Add, open, view and delete as many warehouses as you need
- Add, edit, delete and view products, with an optional picture
- Total value per product (quantity × unit price) and totals per warehouse
- Deleted records are not erased, only marked as deleted, so the data stays in the database
- Passwords are stored as one-way PBKDF2 hashes, never as readable text

The interface is in Turkish.

### Tech stack
| Technology | Used for |
|---|---|
| **C#** and **.NET Framework 4.7.2** | The program itself |
| **Windows Forms** | Windows, buttons and tables |
| **Microsoft SQL Server** | The database |
| **ADO.NET** (`System.Data.SqlClient`) | Connecting the program to the database |

### Database
Data is stored in a SQL Server database named `StokTakipDB`. You do not need to create the tables by hand; `veritabani/kurulum.sql` does it for you.

| Table | Contents |
|---|---|
| `Users` | User name, password hash, active flag |
| `Warehouses` | Warehouse name, creation date, deleted flag |
| `StockItems` | Product name, quantity, unit price, image path, dates, deleted flag |

Each product belongs to a warehouse through its `WarehouseId`.

### Installation
**1. Download the project.** Either way works:

- **Easy way:** press the green **Code** button at the top of this page, choose **Download ZIP** and extract the file.
- **With Git:**
  ```bash
  git clone https://github.com/MertCanTIRIK/stok-takip-programi.git
  cd stok-takip-programi
  ```

**2. Install the required programs** (Windows only, both are free):
- [Visual Studio Community](https://visualstudio.microsoft.com/vs/community/) with the **".NET desktop development"** workload.
- [SQL Server Express](https://www.microsoft.com/sql-server/sql-server-downloads) and SQL Server Management Studio (SSMS).

**3. Create the database.** Open SSMS, connect to your server, open `veritabani/kurulum.sql` and run it with **F5**.

**4. Check the connection.** The program connects to `localhost\SQLEXPRESS` by default. If your server has another name, change the `Server=` part in `App.config`.

**5. Run it.** Open `mert_can_stok_takip_sistemi.csproj` in Visual Studio and press **F5**.

**6. Create an account** with the **Hesabım yok, kayıt olun** (Sign up) link on the login screen.

### Common problems
| Problem | Solution |
|---|---|
| "Veritabanı hatası" (database error) | Make sure SQL Server is running and the server name in `App.config` is correct. |
| `StokTakipDB` not found | Run `kurulum.sql` as described in step 3. |
| Visual Studio cannot open the project | Add the ".NET desktop development" workload and the .NET Framework 4.7.2 pack in Visual Studio Installer. |

### Customizing
- **Database server:** the connection string in `App.config`.
- **New product field:** add a column to `StockItems`, then the same field to `StockItem` in `Models.cs`, the queries in `Database.cs` and the form in `StockItemDialog.cs`.
- **Colors and fonts:** `ThemeHelper.cs`.
- **Money format:** the table columns in `StockForm.cs`.

---

**Geliştirici / Developer:** Mert Can Tırık

Tüm hakları saklıdır. Bu depo portföy amacıyla paylaşılmıştır. / All rights reserved. Shared for portfolio purposes.
