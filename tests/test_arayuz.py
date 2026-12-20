"""Arayüz (GTK4) testleri — pencere gerçekten kurulur, düğmeler gerçekten basılır.

Görünür ekran gerekmez: `xvfb-run` ile sanal ekranda koşar.
    xvfb-run -a .venv/bin/python -m pytest tests/test_arayuz.py -v
"""

import sys
from pathlib import Path

import pytest

KOK = Path(__file__).resolve().parent.parent
sys.path.insert(0, str(KOK))

import gi  # noqa: E402

gi.require_version("Gtk", "4.0")
from gi.repository import Gtk  # noqa: E402

from data.ogrenci_veritabani import OgrenciVeriTabani  # noqa: E402
import ui.form_ana as form_ana  # noqa: E402


@pytest.fixture(autouse=True)
def gecici_veritabani(tmp_path, monkeypatch):
    monkeypatch.setenv("XDG_DATA_HOME", str(tmp_path))
    OgrenciVeriTabani.veritabani_olustur()
    yield


@pytest.fixture
def pencere(monkeypatch):
    """FormAnaWindow'u kur; modal pencere ve ses çağrılarını sustur."""
    Gtk.init()
    mesajlar = []
    monkeypatch.setattr(form_ana, "mesaj_goster", lambda *a, **k: mesajlar.append(a[:2]))
    monkeypatch.setattr(form_ana.SesOynatici, "dogru_cal", lambda self: None)
    monkeypatch.setattr(form_ana.SesOynatici, "yanlis_cal", lambda self: None)
    monkeypatch.setattr(form_ana, "pencereyi_ortala", lambda *a, **k: None)

    p = form_ana.FormAnaWindow(None)
    p._mesajlar = mesajlar
    yield p
    p.destroy()


def _soru_ayarla(p, sol: int, sag: int):
    p.sol_carpan, p.sag_carpan = str(sol), str(sag)


# ---------------------------------------------------------------- temel kurulum

def test_pencere_kurulur_ve_ilk_soru_hazir(pencere):
    p = pencere
    assert p.toplam_soru_sayisi == 81
    assert len(p.sorular) == 80, "ilk soru sorular listesinden çıkarılmış olmalı"
    assert p.sol_carpan.isdigit() and p.sag_carpan.isdigit()
    assert p.label_cevaplanan_sayisi.get_text() == "0"


# ------------------------------------------------------------ rakam tuş takımı

def test_rakam_dugmeleri_girisi_doldurur(pencere):
    p = pencere
    p._on_rakam_btn_clicked(None, "4")
    p._on_rakam_btn_clicked(None, "2")
    assert p.tbox_sonuc_girdi.get_text() == "42"


def test_ikiden_fazla_rakam_girilmez(pencere):
    p = pencere
    for r in ("1", "2", "3"):
        p._on_rakam_btn_clicked(None, r)
    assert p.tbox_sonuc_girdi.get_text() == "12"


def test_harf_ve_sembol_girisi_filtrelenir(pencere):
    p = pencere
    p.tbox_sonuc_girdi.set_text("a1b*2c3")
    assert p.tbox_sonuc_girdi.get_text() == "12"


def test_sil_son_ve_tumunu_sil(pencere):
    p = pencere
    p.tbox_sonuc_girdi.set_text("56")
    p._on_sil_son_clicked()
    assert p.tbox_sonuc_girdi.get_text() == "5"
    p._on_sil_tum_clicked()
    assert p.tbox_sonuc_girdi.get_text() == ""


# ------------------------------------------------------------- cevap denetimi

def test_dogru_cevap_sayaci_artirir(pencere):
    p = pencere
    _soru_ayarla(p, 3, 4)
    p.tbox_sonuc_girdi.set_text("12")
    p._on_kontrol_clicked()
    assert p.dogru_sayisi == 1
    assert p.yanlis_sayisi == 0
    assert p.cevaplanan_soru_sayisi == 1
    assert p.label_dogru_sayisi.get_text() == "1"
    assert p.label_cevaplanan_sayisi.get_text() == "1"
    assert p.tbox_sonuc_girdi.get_text() == "", "cevaptan sonra giriş temizlenmeli"


def test_yanlis_cevap_listeye_eklenir(pencere):
    p = pencere
    _soru_ayarla(p, 3, 4)
    p.tbox_sonuc_girdi.set_text("99")
    p._on_kontrol_clicked()
    assert p.yanlis_sayisi == 1
    assert p.dogru_sayisi == 0
    assert p.yanlislar_listesi_verisi == ["3x4=99"]
    assert p.label_yanlis_sayisi.get_text() == "1"


def test_bos_giris_sayaci_artirmaz(pencere):
    p = pencere
    _soru_ayarla(p, 5, 5)
    p.tbox_sonuc_girdi.set_text("")
    p._on_kontrol_clicked()
    assert p.cevaplanan_soru_sayisi == 0
    assert p.dogru_sayisi == 0
    assert p._mesajlar, "boş girişte kullanıcı uyarılmalı"


def test_yuzde_hesabi_dogru(pencere):
    p = pencere
    _soru_ayarla(p, 2, 2)
    p.tbox_sonuc_girdi.set_text("4")
    p._on_kontrol_clicked()
    assert p.basari_yuzdesi == 1, "1 doğru / 81 soru ≈ %1"


# ------------------------------------------------- öğrenciye yanlış kaydetme

def test_ayni_adli_ogrencide_dogru_kisiye_kaydedilir(pencere):
    """İki öğrencinin adı aynıysa yanlış, seçilen numaraya yazılmalı."""
    p = pencere
    OgrenciVeriTabani.ogrenci_ekle(1, "Ali Demir")
    OgrenciVeriTabani.ogrenci_ekle(2, "Ali Demir")
    p.tur_modu = "ogrenci"
    p.secili_ogrenci_no = 2
    p.label_ad_soyad.set_text("Ali Demir")
    p.cevaplanan_soru_sayisi = p.toplam_soru_sayisi
    p._yanlislara_ekle("7x8=54")
    p._on_yanlis_kayit_clicked(None)
    assert OgrenciVeriTabani.yanlis_cevaplari_al(2) == "7x8=54"
    assert OgrenciVeriTabani.yanlis_cevaplari_al(1) is None


def test_tur_bitmeden_yanlis_kaydedilmez(pencere):
    p = pencere
    OgrenciVeriTabani.ogrenci_ekle(5, "Veli Kaya")
    p.tur_modu = "ogrenci"
    p.secili_ogrenci_no = 5
    p.label_ad_soyad.set_text("Veli Kaya")
    p.cevaplanan_soru_sayisi = 10
    p._yanlislara_ekle("6x6=35")
    p._on_yanlis_kayit_clicked(None)
    assert OgrenciVeriTabani.yanlis_cevaplari_al(5) is None


def test_serbest_turda_yanlis_kaydedilmez(pencere):
    p = pencere
    p.tur_modu = "serbest"
    p.cevaplanan_soru_sayisi = p.toplam_soru_sayisi
    p._yanlislara_ekle("9x9=80")
    p._on_yanlis_kayit_clicked(None)
    assert p._mesajlar, "serbest turda uyarı verilmeli"
