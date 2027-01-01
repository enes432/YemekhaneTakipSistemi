# Yemekhane Takip Sistemi
- **Projenin Adı:** Yemekhane Takip Sistemi
- **Projenin Amacı:** Öğrencilerin yemekhane kart bakiyelerini, günlük menüleri ve öğün bazlı geçişlerini takip eden bir sistem.
- **Üyeler:** Enes Demirörs
- **Pano Bağlantısı:** https://github.com/users/enes432/projects/2

Öğrencilerin yemekhane kart bakiyelerini, günlük menüleri ve öğün bazlı geçişlerini takip etmek için geliştirilmiş **C# (Windows Forms)** ve **MySQL** tabanlı masaüstü uygulamasıdır.

## Özellikler

- Katmanlı mimari (`Entities`, `DAL`, `BLL`, `Form1`)
- Öğrenci ve yemekhane kartı yönetimi
- Kart bakiye takibi ve bakiye yükleme
- Günlük menü (`Sabah`, `Ogle`, `Aksam`) ve ücret tanımlama
- Öğün bazlı geçiş kontrolü:
  - Yetersiz bakiye reddi
  - Aynı gün/öğün mükerrer geçiş engeli
  - Başarılı ve başarısız geçiş kayıtlarının tarihçesi
- Kullanıcı dostu arayüz (`"Öğrenci No giriniz"` yer tutucu davranışı ve odaktan çıkınca otomatik bakiye/geçmiş güncellemesi)

## Proje Yapısı

```text
YemekhaneTakipSistemi/
├── BLL/                 # İş mantığı katmanı (YemekhaneServisi.cs)
├── DAL/                 # Veri erişim katmanı (IYemekhaneDeposu.cs, YemekhaneDeposu.cs)
├── Entities/            # Varlık (model) sınıfları (Ogrenci, YemekhaneKarti, GunlukMenu, GecisKaydi)
├── Properties/          # Proje özellikleri
├── database/
│   └── yemekhane_db.sql # Veritabanı şeması ve örnek veriler
├── App.config.example   # Örnek bağlantı yapılandırması
├── Form1.cs             # Ana arayüz formu
├── Form1.Designer.cs    # Form tasarım dosyası
├── Program.cs           # Uygulama giriş noktası
├── nypproje.csproj      # Proje dosyası
└── packages.config      # NuGet paket yapılandırması
Kurulum
1. Hazır Sürümü İndirme (Releases)
Uygulamayı kaynak koddan derlemeden denemek isterseniz sağ sütundaki Releases bölümünden en güncel .zip paketini indirebilirsiniz. İndirdiğiniz klasördeki nyproje.exe.config (veya App.config) dosyasındaki MySQL bağlantı bilgilerini kendi ortamınıza göre düzenlemeniz gerekir.

2. Veritabanı Kurulumu (MySQL)
MySQL sunucunuzun çalıştığından emin olun. database/yemekhane_db.sql dosyasını MySQL Workbench veya komut satırı üzerinden çalıştırın:

SQL
SOURCE database/yemekhane_db.sql;
Bu işlem yemekhane_db veritabanını ve aşağıdaki dört tabloyu örnek verilerle birlikte oluşturur:

ogrenciler

yemekhane_kartlari

gunluk_menuler

gecis_kayitlari

Not: Uygulama, günün tarihine (DateTime.Today) göre menü arar. Test öncesinde gunluk_menuler tablosunda bugünün tarihi için Sabah, Ogle ve Aksam kayıtlarının bulunduğundan emin olun:

SQL
INSERT INTO `yemekhane_db`.`gunluk_menuler` (tarih, ogun_turu, yemekler, ucret)
VALUES
    (CURDATE(), 'Sabah', 'Peynir, Zeytin, Cay', 50.00),
    (CURDATE(), 'Ogle', 'Mercimek, Tavuk, Pilav', 75.00),
    (CURDATE(), 'Aksam', 'Ezogelin, Kofte, Makarna', 85.00);
3. Yapılandırma (App.config)
Güvenlik nedeniyle gerçek veritabanı bilgilerini içeren App.config dosyası depoda yer almaz.

Proje kök dizinindeki App.config.example dosyasını kopyalayın.

Kopyanın adını App.config olarak değiştirin.

Dosya içindeki MySQL bağlantı bilgilerini (sunucu, kullanıcı adı, parola) kendi yerel ortamınıza göre güncelleyin.

4. Uygulamayı Çalıştırma
nypproje.csproj dosyasını Visual Studio ile açın.

Gerekli NuGet paketlerini geri yükleyin (Restore NuGet Packages).

Projeyi derleyip çalıştırın (F5).

Test Bilgileri ve Bakım Sorguları
Örnek Test Öğrenci No: 2025000001

Geçiş kayıtlarını temizleme:

SQL
TRUNCATE TABLE `yemekhane_db`.`gecis_kayitlari`;
Test kartı bakiyesini sıfırlama:

SQL
UPDATE `yemekhane_db`.`yemekhane_kartlari`
SET bakiye = 0.00
WHERE ogrenci_id = 1;
Lisans
Bu proje MIT Lisansı kapsamında lisanslanmıştır.


> **Küçük kontrol:** Depodaki proje dosyasının adı ekran görüntülerinde `nyproje.csproj` değil `nypproje.csproj` olarak görünüyor;
üstteki metinde mevcut `README`'deki gibi `nypproje.csproj` bıraktım.
Eğer GitHub'daki gerçek dosya adı farklıysa o tek satırı eşitlemen yeterli.
