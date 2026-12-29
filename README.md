# YemekhaneTakipSistemi

* **Projenin Adı:** Yemekhane Takip Sistemi
* **Projenin Amacı:** Öğrencilerin yemekhane kart bakiyelerini, günlük menüleri ve öğün bazlı geçişlerini takip eden bir sistem.
* **Üyeler:** Enes Demirörs
* **Pano Bağlantısı:** [https://github.com/users/enes432/projects/2](https://github.com/users/enes432/projects/2)

Öğrencilerin yemekhane kart bakiyelerini, günlük menüleri ve öğün bazlı geçişlerini takip etmek için geliştirilmiş C# (Windows Forms) ve MySQL tabanlı masaüstü uygulamasıdır.

## Özellikler
* Öğrenci ve yemekhane kartı yönetimi
* Kart bakiye takibi
* Günlük menü (öğle/akşam) ve ücret tanımlama
* Öğün bazlı geçiş kayıtları ve başarılı/başarısız geçiş kontrolü

## Proje Yapısı
```text
YemekhaneTakipSistemi/
├── BLL/                 # İş mantığı katmanı
├── DAL/                 # Veri erişim katmanı
├── Entities/            # Varlık (model) sınıfları
├── Properties/          # Proje özellikleri
├── database/
│   └── yemekhane_db.sql # Veritabanı şeması ve örnek veriler
├── App.config.example   # Örnek bağlantı yapılandırması
├── Form1.cs             # Ana arayüz formu
├── Program.cs           # Uygulama giriş noktası
├── nypproje.csproj      # Proje dosyası
└── packages.config      # NuGet paket yapılandırması
```

## Kurulum

1. **Veritabanı Kurulumu (MySQL)**
   MySQL sunucunuzun çalıştığından emin olun. `database/yemekhane_db.sql` dosyasını MySQL Workbench veya komut satırı üzerinden çalıştırın:
   ```sql
   SOURCE database/yemekhane_db.sql;
   ```
   Bu işlem `yemekhane_db` veritabanını ve aşağıdaki dört tabloyu örnek verilerle birlikte oluşturur:
   * `ogrenciler`
   * `yemekhane_kartlari`
   * `gunluk_menuler`
   * `gecis_kayitlari`

2. **Yapılandırma (`App.config`)**
   Güvenlik nedeniyle gerçek veritabanı bilgilerini içeren `App.config` dosyası depoda yer almaz. Proje kök dizinindeki `App.config.example` dosyasını kopyalayın. Kopyanın adını `App.config` olarak değiştirin. Dosya içindeki MySQL bağlantı bilgilerini (sunucu, kullanıcı adı, parola) kendi yerel ortamınıza göre güncelleyin.

3. **Uygulamayı Çalıştırma**
   `nypproje.csproj` dosyasını Visual Studio ile açın. Gerekli NuGet paketlerini geri yükleyin (**Restore NuGet Packages**). Projeyi derleyip çalıştırın (`F5`).

## Lisans
Bu proje MIT Lisansı kapsamında lisanslanmıştır.
