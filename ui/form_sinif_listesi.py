"""Sınıf listesi (öğrenci ekleme/silme) penceresi (Form_SinifListesi)."""

from typing import Optional
import gi

gi.require_version("Gtk", "4.0")
from gi.repository import Gtk

from data.ogrenci_veritabani import OgrenciVeriTabani
from ui.dialogs import mesaj_goster, pencereyi_ortala


class _OgrenciSatiri(Gtk.ListBoxRow):
    """Öğrenci numarası ve ad soyad bilgilerini taşıyan liste satırı."""

    def __init__(self, ogrenci_no: int, ad_soyad: str) -> None:
        super().__init__()
        self.ogrenci_no = ogrenci_no
        self.ad_soyad = ad_soyad

        kutu = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL, spacing=12)
        lbl_no = Gtk.Label(label=str(ogrenci_no))
        lbl_no.set_size_request(110, -1)
        lbl_no.set_xalign(0.0)
        lbl_no.add_css_class("table-row-label")

        lbl_ad = Gtk.Label(label=ad_soyad)
        lbl_ad.set_hexpand(True)
        lbl_ad.set_xalign(0.0)
        lbl_ad.add_css_class("table-row-label")

        kutu.append(lbl_no)
        kutu.append(lbl_ad)
        self.set_child(kutu)


class FormSinifListesiWindow(Gtk.Window):
    """
    Orijinal Form_SinifListesi sınıfının PyGTK4 karşılığı.
    Öğrenci ekleme, silme ve listeleme işlemlerini yürütür.
    """

    def __init__(self, parent: Optional[Gtk.Window] = None) -> None:
        super().__init__(
            title="Sınıf Listesi",
            transient_for=parent,
            modal=True,
            resizable=False,
            default_width=465,
            default_height=520,
        )
        OgrenciVeriTabani.veritabani_olustur()
        self._arayuz_olustur()
        pencereyi_ortala(self, 465, 520)
        self._verileri_goster()

    def _arayuz_olustur(self) -> None:
        ana_kutu = Gtk.Box(orientation=Gtk.Orientation.VERTICAL, spacing=14)
        ana_kutu.set_margin_top(16)
        ana_kutu.set_margin_bottom(16)
        ana_kutu.set_margin_start(20)
        ana_kutu.set_margin_end(20)

        # Giriş alanları paneli
        giris_grid = Gtk.Grid(column_spacing=12, row_spacing=10)
        giris_grid.add_css_class("card-panel")

        lbl_ad_soyad = Gtk.Label(label="Öğrenci Ad Soyad:")
        lbl_ad_soyad.add_css_class("field-label")
        lbl_ad_soyad.set_xalign(1.0)

        self.tbox_ogrenci_ad_soyad = Gtk.Entry()
        self.tbox_ogrenci_ad_soyad.set_hexpand(True)
        self.tbox_ogrenci_ad_soyad.set_placeholder_text("Örn: Ali Yılmaz")

        lbl_ogrenci_no = Gtk.Label(label="Öğrenci Nu:")
        lbl_ogrenci_no.add_css_class("field-label")
        lbl_ogrenci_no.set_xalign(1.0)

        self.tbox_ogrenci_no = Gtk.Entry()
        self.tbox_ogrenci_no.set_max_width_chars(10)
        self.tbox_ogrenci_no.set_width_chars(10)
        self.tbox_ogrenci_no.set_halign(Gtk.Align.START)
        self.tbox_ogrenci_no.set_placeholder_text("Örn: 101")

        giris_grid.attach(lbl_ad_soyad, 0, 0, 1, 1)
        giris_grid.attach(self.tbox_ogrenci_ad_soyad, 1, 0, 1, 1)
        giris_grid.attach(lbl_ogrenci_no, 0, 1, 1, 1)
        giris_grid.attach(self.tbox_ogrenci_no, 1, 1, 1, 1)
        ana_kutu.append(giris_grid)

        # Ekle / Sil butonları paneli
        buton_kutu = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL, spacing=24)
        buton_kutu.add_css_class("card-panel")
        buton_kutu.set_halign(Gtk.Align.CENTER)

        btn_ekle = Gtk.Button(label="Ekle")
        btn_ekle.add_css_class("btn-green")
        btn_ekle.set_size_request(110, 42)
        btn_ekle.connect("clicked", self._on_ekle_clicked)

        btn_sil = Gtk.Button(label="Sil")
        btn_sil.add_css_class("btn-red")
        btn_sil.set_size_request(110, 42)
        btn_sil.connect("clicked", self._on_sil_clicked)

        buton_kutu.append(btn_ekle)
        buton_kutu.append(btn_sil)
        ana_kutu.append(buton_kutu)

        # Öğrenci tablosu (başlık + kaydırılabilir liste)
        tablo_cerceve = Gtk.Box(orientation=Gtk.Orientation.VERTICAL, spacing=0)
        tablo_cerceve.add_css_class("card-panel")
        tablo_cerceve.set_vexpand(True)

        baslik_kutu = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL, spacing=12)
        lbl_baslik_no = Gtk.Label(label="Öğrenci No")
        lbl_baslik_no.set_size_request(110, -1)
        lbl_baslik_no.set_xalign(0.0)
        lbl_baslik_no.add_css_class("table-header-label")

        lbl_baslik_ad = Gtk.Label(label="Ad Soyad")
        lbl_baslik_ad.set_hexpand(True)
        lbl_baslik_ad.set_xalign(0.0)
        lbl_baslik_ad.add_css_class("table-header-label")

        baslik_kutu.append(lbl_baslik_no)
        baslik_kutu.append(lbl_baslik_ad)
        tablo_cerceve.append(baslik_kutu)
        tablo_cerceve.append(Gtk.Separator(orientation=Gtk.Orientation.HORIZONTAL))

        kaydirma = Gtk.ScrolledWindow()
        kaydirma.set_vexpand(True)
        kaydirma.set_policy(Gtk.PolicyType.NEVER, Gtk.PolicyType.AUTOMATIC)

        self.liste_ogrenciler = Gtk.ListBox()
        self.liste_ogrenciler.set_selection_mode(Gtk.SelectionMode.SINGLE)
        self.liste_ogrenciler.connect("row-selected", self._on_satir_secildi)

        kaydirma.set_child(self.liste_ogrenciler)
        tablo_cerceve.append(kaydirma)
        ana_kutu.append(tablo_cerceve)

        self.set_child(ana_kutu)

    def _verileri_goster(self) -> None:
        while True:
            satir = self.liste_ogrenciler.get_row_at_index(0)
            if satir is None:
                break
            self.liste_ogrenciler.remove(satir)

        for ogrenci_no, ad_soyad in OgrenciVeriTabani.tum_ogrencileri_getir():
            self.liste_ogrenciler.append(_OgrenciSatiri(ogrenci_no, ad_soyad))

    def _temizle(self) -> None:
        self.tbox_ogrenci_no.set_text("")
        self.tbox_ogrenci_ad_soyad.set_text("")

    def _on_satir_secildi(
        self, _listbox: Gtk.ListBox, satir: Optional[_OgrenciSatiri]
    ) -> None:
        if isinstance(satir, _OgrenciSatiri):
            self.tbox_ogrenci_no.set_text(str(satir.ogrenci_no))
            self.tbox_ogrenci_ad_soyad.set_text(satir.ad_soyad)

    def _on_ekle_clicked(self, _btn: Gtk.Button) -> None:
        ad_soyad = self.tbox_ogrenci_ad_soyad.get_text().strip()
        no_metin = self.tbox_ogrenci_no.get_text().strip()

        if not ad_soyad:
            mesaj_goster(self, "Öğrenci adı boş olamaz!", "Hata", "error")
            return

        try:
            ogrenci_no = int(no_metin)
        except ValueError:
            mesaj_goster(self, "Öğrenci numarası sayısal olmalı!", "Hata", "error")
            return

        if OgrenciVeriTabani.ogrenci_var_mi(ogrenci_no):
            mesaj_goster(self, "Bu öğrenci numarası zaten kayıtlı!", "Hata", "error")
            return

        if not OgrenciVeriTabani.ogrenci_ekle(ogrenci_no, ad_soyad):
            mesaj_goster(self, "Öğrenci ekleme işlemi başarısız!", "Hata", "error")
            return

        self._verileri_goster()
        mesaj_goster(self, "Öğrenci başarıyla eklendi!", "Başarılı", "info")
        self._temizle()

    def _on_sil_clicked(self, _btn: Gtk.Button) -> None:
        no_metin = self.tbox_ogrenci_no.get_text().strip()

        try:
            ogrenci_no = int(no_metin)
        except ValueError:
            mesaj_goster(self, "Öğrenci numarası sayısal olmalı!", "Hata", "error")
            return

        if not OgrenciVeriTabani.ogrenci_var_mi(ogrenci_no):
            mesaj_goster(self, "Bu öğrenci numarası kayıtlı değil!", "Hata", "error")
            return

        if not OgrenciVeriTabani.ogrenci_sil(ogrenci_no):
            mesaj_goster(self, "Öğrenci silme işlemi başarısız!", "Hata", "error")
            return

        self._verileri_goster()
        mesaj_goster(self, "Öğrenci başarıyla silindi!", "Başarılı", "info")
        self._temizle()
