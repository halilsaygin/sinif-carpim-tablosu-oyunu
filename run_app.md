# Sınıf Çarpım Tablosu Oyunu - Çalıştırma ve Paketleme Kılavuzu (`run_app.md`)

Bu belge, **Sınıf Çarpım Tablosu Oyunu (v2.0.0 - PyGTK4)** uygulamasının **Windows 11 (WSL2 / WSLg)** ve **Linux (Pardus ETAP / Debian / Ubuntu)** ortamlarında nasıl kurulacağını, `.venv` sanal ortamı ile nasıl çalıştırılacağını ve `.deb` paketinin nasıl oluşturulacağını açıklar.

---

## 1. Linux (Pardus ETAP / Debian / Ubuntu) Üzerinde Çalıştırma

### 1.1. Sistem Bağımlılıklarının Kurulumu
PyGTK4 (`PyGObject` ve `GTK 4.0`) sistem kütüphanelerini kullanır. Terminalde aşağıdaki komutu çalıştırarak gerekli paketleri yükleyin:

```bash
sudo apt update
sudo apt install -y python3 python3-venv python3-gi python3-gi-cairo gir1.2-gtk-4.0 \
    gir1.2-gstreamer-1.0 libgtk-4-media-gstreamer pulseaudio-utils alsa-utils
```

### 1.2. `.venv` Sanal Ortamını Oluşturma ve Bağlama
PyGTK4 sistem bağlamalarını (`python3-gi`) sanal ortam içerisinden kullanabilmek için `.venv` ortamını `--system-site-packages` parametresi ile oluşturun:

```bash
python3 -m venv --system-site-packages .venv
source .venv/bin/activate
```

### 1.3. Uygulamayı Çalıştırma
Sanal ortam aktifken:

```bash
python main.py
```

Veya sanal ortamı aktif etmeden doğrudan `.venv` yorumlayıcısı ile:

```bash
./.venv/bin/python main.py
```

---

## 2. Windows 11 (WSL2 + WSLg) Üzerinde Çalıştırma

Windows 11, yerleşik **WSLg** desteği sayesinde Linux GTK4 grafik arayüzlü uygulamaları ve ses efektlerini doğrudan Windows masaüstünde pencere olarak çalıştırabilir.

### 2.1. WSL Kurulumu (Yoksa)
Eğer WSL kurulu değilse Windows PowerShell'de:

```powershell
wsl --install -d Debian
# veya Ubuntu için: wsl --install -d Ubuntu
```

### 2.2. WSL Terminali İçinde Proje Dizinine Geçiş ve `.venv` Kurulumu
WSL (Debian/Ubuntu) terminalini açın ve Windows `D:` sürücüsündeki proje dizinine `/mnt/d/...` yolu üzerinden gidin:

```bash
cd /mnt/d/PROJELER/Python_Projeler/sinif-carpim-tablosu-oyunu
```

Gerekli sistem paketlerini kurun ve `.venv` sanal ortamını oluşturun:

```bash
sudo apt update
sudo apt install -y python3 python3-venv python3-gi python3-gi-cairo gir1.2-gtk-4.0 \
    gir1.2-gstreamer-1.0 libgtk-4-media-gstreamer pulseaudio-utils alsa-utils

python3 -m venv --system-site-packages .venv
```

### 2.3. Uygulamayı Başlatma

- **WSL Terminalinden:**
  ```bash
  cd /mnt/d/PROJELER/Python_Projeler/sinif-carpim-tablosu-oyunu
  source .venv/bin/activate
  python main.py
  ```
- **Windows PowerShell'den Tek Komutla:**
  ```powershell
  wsl --cd "D:\PROJELER\Python_Projeler\sinif-carpim-tablosu-oyunu" -e ./.venv/bin/python main.py
  ```

---

## 3. `.deb` Paketi Oluşturma ve Kurma (Pardus ETAP / Debian)

Proje kök dizininde hem `build_deb.sh` betiği hem de standart `debian/` paketleme yapılandırması bulunmaktadır.

### Yöntem A: `build_deb.sh` ile Hızlı Paketleme
WSL veya Linux terminalinde:

```bash
chmod +x build_deb.sh
./build_deb.sh
```
Bu komut `dist/sinif-carpim-tablosu-oyunu_2.0.0_all.deb` dosyasını üretir.

### Yöntem B: `dpkg-buildpackage` ile Standart Debian Paketleme
```bash
sudo apt install -y build-essential debhelper fakeroot
dpkg-buildpackage -us -uc -b
```

### `.deb` Paketini Kurma ve Kaldırma
```bash
# Kurulum
sudo apt install ./dist/sinif-carpim-tablosu-oyunu_2.0.0_all.deb
# veya
sudo dpkg -i dist/sinif-carpim-tablosu-oyunu_2.0.0_all.deb
sudo apt-get install -f

# Kurulum sonrası çalıştırma
sinif-carpim-tablosu-oyunu

# Kaldırma
sudo apt remove sinif-carpim-tablosu-oyunu
```

---

## 4. Veritabanı Konumu
Uygulama, öğrenci listesini ve yanlış yapılan soruları kullanıcı bazlı olarak aşağıdaki yolda saklar:
- **Linux / Pardus / WSL:** `~/.local/share/sinif-carpim-tablosu-oyunu/OgrenciVeriTabani.db`
