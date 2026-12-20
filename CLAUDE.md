# sinif-carpim-tablosu-oyunu

## Amaç
Öğrencilerin çarpım tablosunda pratik yapmasını ve eksikliklerini gidermesini sağlayan, **Pardus ETAP (Etkileşimli Tahta)** ve Linux masaüstü için **PyGTK4** ile geliştirilmiş eğitim uygulaması.

## Komutlar
- Çalıştır: `python "main.py"`
- Test (WSL): `cd '/mnt/d/projeler/FAAL_PROJELER/PardusETAP_masaustu_Projeleri/sinif-carpim-tablosu-oyunu' && xvfb-run -a .venv/bin/python -m pytest tests -q`
- Kontrol kaydı: `.claude/kontrol.json`

## Yığın
Python · venv

## Düzen kuralları
- Projeye ait betikler `temp/scripts/`, loglar `temp/logs/` altında; `temp/` git dışındadır.
- Kökte yalnız giriş dosyaları durur (`baslat.cmd`, `ac.bat`, `server.js`, `app.py`, `build_deb.sh`).
- `CLAUDE.md` ve `graphify-out/` proje kökünde; `graphify-out/` yeniden üretilebilir çıktıdır.
- Yeni yardımcı betik kökte bırakılmaz, `temp/scripts/` altına yazılır.

## Bitmiş sayılma ölçütü
- Test komutu geçmeden iş bitmiş sayılmaz; kullanıcıya dosya yolu + çıktı kanıtı verilir.

## Paketleme kuralları (Pardus ETAP .deb)
- Kurulan dosyanın adı daima paket adıdır: `usr/share/pixmaps/<paket>.png`, `usr/share/icons/hicolor/<boyut>/apps/<paket>.png`, `usr/share/applications/<paket>.desktop`. Kaynak dosyanın adı `app_icon.png` olsa bile hedef ad paket adına çevrilir.
- Ortak adlı dosya kurulmaz (`usr/share/pixmaps/app_icon.png`, `usr/share/applications/app.desktop`). İki paket aynı yola yazarsa dpkg "... dosyasının üzerine yazılmaya çalışılıyor" hatasıyla kurulumu düşürür (yaşandı: rastgele-dort-islem-olusturucu ile ritmik-saymalar-sor).
- Uygulamanın kendi dosyaları `usr/share/<paket>/` altında durur; `.venv`, `tests/`, `__pycache__`, `*.pyc` pakete girmez.
- `build_deb.sh` ve `debian/install` aynı adlandırmayı kullanır. Derleme sonrası `dpkg-deb -c <paket>.deb | grep -E 'pixmaps|applications|icons'` çıktısında yalnız paket adıyla eşleşen dosyalar görünmelidir.
