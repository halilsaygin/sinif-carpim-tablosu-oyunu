"""Sınıf Çarpım Tablosu Oyunu — hesap ve veri katmanı testleri.

GUI (GTK4) açılmadan, doğrudan iş mantığı sınanır.
Her test kendi geçici veritabanında çalışır (XDG_DATA_HOME).
"""

import os
import sqlite3
import sys
from pathlib import Path

import pytest

KOK = Path(__file__).resolve().parent.parent
sys.path.insert(0, str(KOK))

from data.ogrenci_veritabani import OgrenciVeriTabani  # noqa: E402
from utils.yanlislar_listesi_ayarla import YanlislarListesiAyarla  # noqa: E402


@pytest.fixture(autouse=True)
def gecici_veritabani(tmp_path, monkeypatch):
    """Her testte boş, izole bir veritabanı kullan."""
    monkeypatch.setenv("XDG_DATA_HOME", str(tmp_path))
    OgrenciVeriTabani.veritabani_olustur()
    yield
    db = tmp_path / "sinif-carpim-tablosu-oyunu" / "OgrenciVeriTabani.db"
    if db.exists():
        db.unlink()


# ---------------------------------------------------------------- veritabanı

def test_bos_veritabani():
    assert OgrenciVeriTabani.veritabani_bos_mu() is True


def test_ogrenci_ekle_ve_sirali_listele():
    OgrenciVeriTabani.ogrenci_ekle(30, "Zeynep Kaya")
    OgrenciVeriTabani.ogrenci_ekle(10, "Ali Demir")
    OgrenciVeriTabani.ogrenci_ekle(20, "Ayşe Şahin")
    assert OgrenciVeriTabani.tum_ogrencileri_getir() == [
        (10, "Ali Demir"),
        (20, "Ayşe Şahin"),
        (30, "Zeynep Kaya"),
    ]
    assert OgrenciVeriTabani.veritabani_bos_mu() is False


def test_ayni_numaraya_ikinci_ogrenci_eklenemez():
    assert OgrenciVeriTabani.ogrenci_ekle(5, "Birinci") is True
    assert OgrenciVeriTabani.ogrenci_ekle(5, "İkinci") is False
    assert len(OgrenciVeriTabani.tum_ogrencileri_getir()) == 1


def test_turkce_karakterler_korunur():
    OgrenciVeriTabani.ogrenci_ekle(1, "Şükrü Çağlayan")
    OgrenciVeriTabani.ogrenci_ekle(2, "İsmail Öztürk")
    adlar = OgrenciVeriTabani.tum_ogrenci_isimlerini_getir()
    assert adlar == ["Şükrü Çağlayan", "İsmail Öztürk"]


def test_isimden_numara_bulma():
    OgrenciVeriTabani.ogrenci_ekle(7, "Mehmet Yılmaz")
    assert OgrenciVeriTabani.ogrenci_ad_soyada_gore_no_al("Mehmet Yılmaz") == 7
    assert OgrenciVeriTabani.ogrenci_ad_soyada_gore_no_al("Yok Böyle") == 0


def test_ogrenci_silme():
    OgrenciVeriTabani.ogrenci_ekle(3, "Silinecek")
    assert OgrenciVeriTabani.ogrenci_sil(3) is True
    assert OgrenciVeriTabani.ogrenci_sil(3) is False
    assert OgrenciVeriTabani.veritabani_bos_mu() is True


def test_yanlis_kaydet_ve_oku():
    OgrenciVeriTabani.ogrenci_ekle(11, "Deniz Ak")
    assert OgrenciVeriTabani.yanlis_cevaplari_al(11) is None
    OgrenciVeriTabani.yanlis_cevaplari_kaydet(11, "7x8=G,9x9=72")
    assert OgrenciVeriTabani.yanlis_cevaplari_al(11) == "7x8=G,9x9=72"


def test_bir_ogrencinin_yanlisi_digerini_etkilemez():
    OgrenciVeriTabani.ogrenci_ekle(1, "Bir")
    OgrenciVeriTabani.ogrenci_ekle(2, "İki")
    OgrenciVeriTabani.yanlis_cevaplari_kaydet(1, "6x7=G")
    assert OgrenciVeriTabani.yanlis_cevaplari_al(2) is None


def test_sql_enjeksiyonu_veri_olarak_saklanir():
    kotu = "'; DROP TABLE OGRENCILER; --"
    OgrenciVeriTabani.ogrenci_ekle(99, kotu)
    assert OgrenciVeriTabani.tum_ogrenci_isimlerini_getir() == [kotu]


# ------------------------------------- dışarıdan gelen hatalı girişler (boşluklar)

def test_bos_isim_reddedilir():
    """Öğretmen ad alanını boş bırakırsa kayıt oluşmamalı."""
    assert OgrenciVeriTabani.ogrenci_ekle(1, "") is False


def test_sadece_bosluk_olan_isim_reddedilir():
    assert OgrenciVeriTabani.ogrenci_ekle(2, "   ") is False


def test_sifir_veya_negatif_numara_reddedilir():
    assert OgrenciVeriTabani.ogrenci_ekle(0, "Sıfır") is False
    assert OgrenciVeriTabani.ogrenci_ekle(-5, "Eksi") is False


def test_olmayan_ogrenciye_yanlis_yazilirsa_false_doner():
    """Var olmayan numaraya yazma denemesi sessizce yutulmamalı."""
    assert OgrenciVeriTabani.yanlis_cevaplari_kaydet(404, "3x3=G") is False


def test_isim_bas_son_bosluklari_temizlenir():
    OgrenciVeriTabani.ogrenci_ekle(6, "   Zeynep   Kaya  ")
    assert OgrenciVeriTabani.tum_ogrenci_isimlerini_getir() == ["Zeynep Kaya"]


def test_cok_uzun_isim_reddedilir():
    assert OgrenciVeriTabani.ogrenci_ekle(7, "A" * 61) is False
    assert OgrenciVeriTabani.ogrenci_ekle(8, "A" * 60) is True


def test_metin_numara_reddedilir():
    assert OgrenciVeriTabani.ogrenci_ekle("12", "Ada") is False


# ------------------------------------------------------- yanlış listesi mantığı

def test_ogretmen_girdisi_kisa_yazim():
    assert YanlislarListesiAyarla.ogretmen_girdisi_arrayden_str_olustur(["7x8"]) == "7x8=G"


def test_ogretmen_girdisi_sonuclu():
    assert YanlislarListesiAyarla.ogretmen_girdisi_arrayden_str_olustur(["7x8=54"]) == "7x8=54"


def test_ogretmen_girdisi_buyuk_x_ve_yildiz_kabul_edilir():
    assert YanlislarListesiAyarla.ogretmen_girdisi_arrayden_str_olustur(["7X8", "6*9"]) == "7x8=G,6x9=G"


def test_ogretmen_girdisi_coklu_ve_bosluklu():
    sonuc = YanlislarListesiAyarla.ogretmen_girdisi_arrayden_str_olustur([" 8x9 ", "7x9=56"])
    assert sonuc == "8x9=G,7x9=56"


@pytest.mark.parametrize(
    "girdi",
    ["7x10", "10x7", "7x8=abc", "", "   ", "7x8=5=4", "axb", "7", "7x"],
)
def test_gecersiz_ogretmen_girdisi_reddedilir(girdi):
    with pytest.raises(ValueError):
        YanlislarListesiAyarla.ogretmen_girdisi_arrayden_str_olustur([girdi])


def test_stringden_liste_sonuc_dahil():
    assert YanlislarListesiAyarla.stringden_liste_olustur("7x8=G,9x9=72", True) == ["7x8=G", "9x9=72"]
    assert YanlislarListesiAyarla.stringden_liste_olustur("7x8=G,9x9=72", False) == ["7x8", "9x9"]


def test_bos_yanlis_metni_bos_liste_doner():
    assert YanlislarListesiAyarla.stringden_liste_olustur("", True) == []
    assert YanlislarListesiAyarla.stringden_array_olustur("  ") == []


def test_tekrarlayan_yanlis_iki_kez_eklenmez():
    mevcut = ["7x8=54"]
    yeni = ["7x8=G"]
    sonuc = YanlislarListesiAyarla.arrayleri_hashsette_birlestir(mevcut, yeni)
    assert sonuc == ["7x8=54"], f"aynı soru iki kez eklendi: {sonuc}"


def test_farkli_yanlislar_birlesir():
    sonuc = YanlislarListesiAyarla.arrayleri_hashsette_birlestir(["7x8=54"], ["9x9=G"])
    assert sonuc == ["7x8=54", "9x9=G"]


def test_arrayden_string_boslari_temizler():
    assert YanlislarListesiAyarla.arrayden_string_olustur(["7x8=G", "", "  ", "9x9=G"]) == "7x8=G,9x9=G"
