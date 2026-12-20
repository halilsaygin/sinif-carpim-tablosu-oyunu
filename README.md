# Sınıf Çarpım Tablosu Oyunu

Öğrencilerin çarpım tablosunda pratik yapmasını ve eksikliklerini gidermesini sağlayan, **Pardus ETAP (Etkileşimli Tahta)** ve Linux masaüstü için **PyGTK4** ile geliştirilmiş eğitim uygulaması.

## 📋 Genel Bakış

**Sınıf Çarpım Tablosu Oyunu (v2.0.0)**, öğrencilerin çarpım tablosunu öğrenmelerine ve eksik oldukları konularda pratik yapmalarına yardımcı olan interaktif bir eğitim yazılımıdır. Uygulama, öğretmenlerin öğrenci performansını takip etmesine ve öğrencilerin yanlış yaptıkları soruları tekrar çalışmasına olanak tanır.

## ✨ Özellikler

### Kullanıcı Özellikleri

- **İki Farklı Mod:**
  - **Serbest Tur:** Herhangi bir öğrenci kaydı olmadan pratik yapma
  - **Öğrenci Modu:** Öğrenci bazlı takip ve yanlış analizi

- **Esnek Soru Seçenekleri:**
  - Tüm çarpım tablosu (`0'lardan 9'lara` veya `1'lerden 9'lara`)
  - Belirli aralıklar (`1'lerden 4'lere`, `5'lerden 9'lara`)
  - Özel çarpan seçimi (`0'lar` - `9'lar` arası istenen çarpanlar)
  - Sadece yanlış yapılan soruları tekrar çalışma (`Yanlışları Sor`)
  - Yanlış yapılan çarpanların tüm kombinasyonlarını çalışma (`Yanlışları İçeren Çarpan Listelerini Sor`)

- **Gerçek Zamanlı Geri Bildirim:**
  - Görsel (tepki yüzleri) ve sesli doğru/yanlış bildirimleri
  - Anlık başarı yüzdesi hesaplama
  - Doğru ve yanlış sayısı takibi
  - Cevaplanan/toplam soru gösterimi

- **Öğrenci Yönetimi:**
  - Öğrenci ekleme ve silme (`Sınıf > Sınıf Listesi`)
  - Öğrenci bazlı yanlış kayıtları
  - Öğrenci durum raporları (`Sınıf > Öğrenci Durum`: yanlışlar ve kaçları bilmediği)
  - Öğretmen tarafından dışarıdan manuel yanlış ekleme (`8x7,9x8=64` vb.)

- **Pardus ETAP ve Akıllı Tahta Uyumlu Arayüz:**
  - Dokunmatik ekran uyumlu ekran klavyesi ile sayı girişi
  - Fiziksel klavye ve Numpad desteği (`Enter` ile hızlı cevap kontrolü)
  - Tepki yüzleri ile eğlenceli geri bildirim

### Teknik Özellikler

- **Framework / UI:** Python 3 & PyGTK4 (`gi.repository.Gtk` 4.0)
- **Veritabanı:** SQLite3 (`~/.local/share/sinif-carpim-tablosu-oyunu/OgrenciVeriTabani.db`)
- **Paketleme:** Debian / Pardus `.deb` paketi (`v2.0.0`)

## 📁 Proje Yapısı

```text
sinif-carpim-tablosu-oyunu/
├── main.py                           # Uygulama giriş noktası (Gtk.Application)
├── data/
│   └── ogrenci_veritabani.py         # SQLite veritabanı işlemleri (OgrenciVeriTabani)
├── ui/
│   ├── style.css                     # Pardus ETAP uyumlu GTK4 CSS stilleri
│   ├── dialogs.py                    # Modal mesaj/uyarı diyaloğu yardımcısı
│   ├── form_ana.py                   # Ana uygulama penceresi
│   ├── form_tur_ayarla.py            # Yeni tur ve soru serisi seçenekleri
│   ├── carpan_listesi_ayarla.py      # Özel çarpan seçimi penceresi
│   ├── form_sinif_listesi.py         # Sınıf listesi (öğrenci ekleme/silme)
│   └── form_ogrenci_durum.py         # Öğrenci durum raporu ve yanlış ekleme
├── utils/
│   ├── paths.py                      # Kaynak ve XDG veritabanı dosya yolu yardımcıları
│   ├── ses_oynatici.py               # Ses efektleri oynatıcı
│   └── yanlislar_listesi_ayarla.py   # Yanlış cevap yönetimi ve birleştirme
├── Resources/                        # Ses ve görsel kaynaklar
├── debian/                           # Debian / Pardus .deb paketleme yapılandırması
├── packaging/                        # /usr/bin başlatıcı betiği
├── sinif-carpim-tablosu-oyunu.desktop # Masaüstü başlatıcı dosyası
├── build_deb.sh                      # .deb paket oluşturma betiği
└── run_app.md                        # Win11 WSL ve Linux çalıştırma kılavuzu
```

## 🚀 Kurulum ve Çalıştırma

Detaylı Windows 11 (WSL) ve Linux (Pardus / Debian / Ubuntu) çalıştırma ve `.deb` paketleme komutları için **[run_app.md](run_app.md)** dosyasına bakabilirsiniz.

Hızlı başlangıç:

```bash
python3 -m venv --system-site-packages .venv
source .venv/bin/activate
python main.py
```

## 📦 Debian / Pardus Paket Bilgileri

- **Package:** `sinif-carpim-tablosu-oyunu`
- **Version:** `2.0.0`
- **Section:** `education`
- **Maintainer:** `halilsaygin <hllsygn357@hotmail.com>`
- **Homepage:** `https://github.com/halilsaygin/sinif-carpim-tablosu-oyunu`
