# Çarpım Tablosu Sorucu

Öğrencilerin çarpım tablosunda pratik yapmasını ve eksikliklerini gidermesini sağlayan eğitim amaçlı bir Windows Forms uygulaması.

## 📋 Genel Bakış

Çarpım Tablosu Sorucu, öğrencilerin çarpım tablosunu öğrenmelerine ve eksik oldukları konularda pratik yapmalarına yardımcı olan interaktif bir eğitim yazılımıdır. Uygulama, öğretmenlerin öğrenci performansını takip etmesine ve öğrencilerin yanlış yaptıkları soruları tekrar çalışmasına olanak tanır.

## ✨ Özellikler

### Kullanıcı Özellikleri

- **İki Farklı Mod:**
  - **Serbest Tur:** Herhangi bir öğrenci kaydı olmadan pratik yapma
  - **Öğrenci Modu:** Öğrenci bazlı takip ve yanlış analizi

- **Esnek Soru Seçenekleri:**
  - Tüm çarpım tablosu (0-9 veya 1-9)
  - Belirli aralıklar (1-4, 5-9)
  - Özel çarpan seçimi
  - Sadece yanlış yapılan soruları tekrar çalışma
  - Yanlış yapılan çarpanların tüm kombinasyonlarını çalışma

- **Gerçek Zamanlı Geri Bildirim:**
  - Görsel ve sesli doğru/yanlış bildirimleri
  - Anlık başarı yüzdesi hesaplama
  - Doğru ve yanlış sayısı takibi
  - Cevaplanan/toplam soru gösterimi

- **Öğrenci Yönetimi:**
  - Öğrenci ekleme/silme
  - Öğrenci bazlı yanlış kayıtları
  - Öğrenci durum raporları
  - Manuel yanlış ekleme (öğretmen tarafından)

- **Kullanıcı Dostu Arayüz:**
  - Ekran klavyesi ile sayı girişi
  - Fiziksel klavye desteği
  - Enter tuşu ile hızlı cevap kontrolü
  - Tepki yüzleri ile eğlenceli geri bildirim

### Teknik Özellikler

- SQLite veritabanı ile veri saklama
- Ses efektleri (doğru/yanlış cevap sesleri)
- Otomatik veritabanı oluşturma
- Yanlış cevap analizi ve raporlama
- Çarpan listesi özelleştirme

## 🚀 Kurulum ve Çalıştırma

### Gereksinimler

- Windows işletim sistemi
- .NET 6.0 Runtime veya üzeri

### Kullanıcılar İçin

1. Uygulamanın yayınlanmış sürümünü indirin
2. `CarpimTablosuSorucu.exe` dosyasını çalıştırın
3. İlk çalıştırmada veritabanı otomatik olarak oluşturulacaktır

### Geliştiriciler İçin

#### Gerekli Araçlar

- Visual Studio 2022 veya üzeri
- .NET 6.0 SDK
- Windows Forms geliştirme araçları

#### Projeyi Çalıştırma

1. Projeyi klonlayın:
```bash
git clone <repository-url>
cd CarpimTablosuSorucu
```

2. Bağımlılıkları yükleyin:
```bash
dotnet restore
```

3. Projeyi derleyin:
```bash
dotnet build
```

4. Uygulamayı çalıştırın:
```bash
dotnet run
```

#### Proje Yapısı

```
CarpimTablosuSorucu/
├── Forms/                           # Tüm form dosyaları
│   ├── Form_Ana.cs                  # Ana uygulama formu
│   ├── Form_SinifListesi.cs         # Öğrenci listesi yönetimi
│   ├── Form_OgrenciDurum.cs         # Öğrenci durum raporu
│   ├── Form_TurAyarla.cs            # Yeni tur ayarları
│   └── Carpan_Listesi_Ayarla.cs     # Özel çarpan seçimi
├── Data/                            # Veritabanı katmanı
│   └── OgrenciVeriTabani.cs         # Veritabanı işlemleri
├── Utils/                           # Yardımcı sınıflar
│   └── YanlislarListesiAyarla.cs    # Yanlış cevap yönetimi
├── Properties/                      # Proje özellikleri
│   └── Resources.resx               # Kaynak dosyaları
├── Resources/                       # Ses ve görsel kaynaklar
├── Program.cs                       # Uygulama giriş noktası
└── CarpimTablosuSorucu.csproj      # Proje yapılandırması
```

#### Kullanılan Teknolojiler

- **Framework:** .NET 6.0
- **UI:** Windows Forms
- **Veritabanı:** SQLite (System.Data.SQLite 1.0.118)
- **Dil:** C# 10.0

#### Veritabanı Şeması

```sql
CREATE TABLE OGRENCILER (
    OgrenciNo INTEGER PRIMARY KEY,
    AdSoyad TEXT NOT NULL,
    Yanlislar TEXT
);
```

Veritabanı dosyası: `%AppData%/OgrenciVeriTabani.db`

## 📖 Kullanım Kılavuzu

### Serbest Tur Başlatma

1. Menüden **Tur > Yeni Tur Başlat** seçin
2. **Serbest Tur** seçeneğini işaretleyin
3. Çalışmak istediğiniz çarpan aralığını seçin
4. **Tamam** butonuna tıklayın

### Öğrenci Bazlı Çalışma

1. **Sınıf > Sınıf Listesi** menüsünden öğrenci ekleyin
2. **Tur > Yeni Tur Başlat** seçin
3. **Öğrenci Bazlı** seçeneğini işaretleyin
4. Öğrenci seçin ve çalışma modunu belirleyin
5. Tur sonunda yanlışları kaydedin

### Öğrenci Durumu Görüntüleme

1. **Sınıf > Öğrenci Durum** menüsünü açın
2. Öğrenci seçin ve **Bilgi Getir** butonuna tıklayın
3. Yanlış yapılan soruları ve eksik çarpanları görüntüleyin
4. İsterseniz manuel olarak yanlış ekleyin

## 🤝 Katkıda Bulunma

Projeye katkıda bulunmak isterseniz:

1. Projeyi fork edin
2. Yeni bir branch oluşturun (`git checkout -b feature/yeniOzellik`)
3. Değişikliklerinizi commit edin (`git commit -am 'Yeni özellik eklendi'`)
4. Branch'inizi push edin (`git push origin feature/yeniOzellik`)
5. Pull Request oluşturun

## 📝 Lisans

Bu proje eğitim amaçlı geliştirilmiştir.

## 📧 İletişim

Sorularınız veya önerileriniz için issue açabilirsiniz.

---

**Not:** Uygulama Türkçe dilinde geliştirilmiştir ve Türk eğitim sistemine uygun olarak tasarlanmıştır.
