"""Pencere testleri — sınıf listesi (öğrenci ekleme/silme) ve tur ayarlama.

Sanal ekranda koşar:  xvfb-run -a .venv/bin/python -m pytest tests/test_pencereler.py -v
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
import ui.form_sinif_listesi as modul_liste  # noqa: E402
import ui.form_tur_ayarla as modul_tur  # noqa: E402


@pytest.fixture(autouse=True)
def hazirlik(tmp_path, monkeypatch):
    monkeypatch.setenv("XDG_DATA_HOME", str(tmp_path))
    OgrenciVeriTabani.veritabani_olustur()
    Gtk.init()
    yield


@pytest.fixture
def liste(monkeypatch):
    mesajlar = []
    monkeypatch.setattr(modul_liste, "mesaj_goster", lambda *a, **k: mesajlar.append(a[:2]))
    monkeypatch.setattr(modul_liste, "pencereyi_ortala", lambda *a, **k: None)
    w = modul_liste.FormSinifListesiWindow(parent=None)
    w._mesajlar = mesajlar
    yield w
    w.destroy()


@pytest.fixture
def tur(monkeypatch):
    mesajlar = []
    monkeypatch.setattr(modul_tur, "mesaj_goster", lambda *a, **k: mesajlar.append(a[:2]))
    monkeypatch.setattr(modul_tur, "pencereyi_ortala", lambda *a, **k: None)
    w = modul_tur.FormTurAyarlaWindow(parent=None, on_complete=None)
    w._mesajlar = mesajlar
    yield w
    w.destroy()


# ------------------------------------------------------------ sınıf listesi

def test_ogrenci_ekle_ve_listede_gorunur(liste):
    liste.tbox_ogrenci_no.set_text("101")
    liste.tbox_ogrenci_ad_soyad.set_text("Elif Yıldız")
    liste._on_ekle_clicked(None)

    assert OgrenciVeriTabani.tum_ogrencileri_getir() == [(101, "Elif Yıldız")]
    assert liste.liste_ogrenciler.get_row_at_index(0) is not None
    assert liste.tbox_ogrenci_no.get_text() == "", "ekleme sonrası alanlar temizlenmeli"
    assert liste._mesajlar, "kullanıcıya bilgi verilmeli"


def test_bos_isimle_ogrenci_eklenmez(liste):
    liste.tbox_ogrenci_no.set_text("5")
    liste.tbox_ogrenci_ad_soyad.set_text("   ")
    liste._on_ekle_clicked(None)
    assert OgrenciVeriTabani.veritabani_bos_mu() is True
    assert liste._mesajlar


def test_sayisal_olmayan_numara_reddedilir(liste):
    liste.tbox_ogrenci_no.set_text("abc")
    liste.tbox_ogrenci_ad_soyad.set_text("Ali")
    liste._on_ekle_clicked(None)
    assert OgrenciVeriTabani.veritabani_bos_mu() is True


def test_ayni_numara_ikinci_kez_eklenmez(liste):
    OgrenciVeriTabani.ogrenci_ekle(7, "Mevcut")
    liste._verileri_goster()
    liste.tbox_ogrenci_no.set_text("7")
    liste.tbox_ogrenci_ad_soyad.set_text("Yeni Kişi")
    liste._on_ekle_clicked(None)
    assert len(OgrenciVeriTabani.tum_ogrencileri_getir()) == 1


def test_ogrenci_sil_ve_liste_guncellenir(liste):
    OgrenciVeriTabani.ogrenci_ekle(9, "Silinecek")
    liste._verileri_goster()
    liste.tbox_ogrenci_no.set_text("9")
    liste._on_sil_clicked(None)
    assert OgrenciVeriTabani.veritabani_bos_mu() is True


# ------------------------------------------------------------- tur ayarlama

def test_ogrenci_modunda_dropdown_dolar(tur):
    OgrenciVeriTabani.ogrenci_ekle(3, "Ayşe")
    OgrenciVeriTabani.ogrenci_ekle(4, "Burak")
    kutu = Gtk.CheckButton()
    kutu.set_active(True)
    tur._on_ogrenci_bazli_toggled(kutu)
    assert tur._ogrenci_nolar == [3, 4]
    assert tur._ogrenci_model.get_n_items() == 3, "'Öğrenci Seçin...' + iki öğrenci"


def test_secilen_ogrencinin_numarasi_tasinir(tur):
    OgrenciVeriTabani.ogrenci_ekle(11, "Cem")
    kutu = Gtk.CheckButton()
    kutu.set_active(True)
    tur._on_ogrenci_bazli_toggled(kutu)
    tur.cmbx_ogrenci_sec.set_selected(1)
    assert tur.secilen_ogrenci == "Cem"
    assert tur.secilen_ogrenci_no == 11
