"""Öğrenci durum raporu ve manuel yanlış ekleme penceresi (Form_OgrenciDurum)."""

from typing import List, Optional
import gi

gi.require_version("Gtk", "4.0")
from gi.repository import GLib, Gtk

from data.ogrenci_veritabani import OgrenciVeriTabani
from ui.dialogs import dropdown_otomatik_kapat, mesaj_goster, pencereyi_ortala
from utils.paths import get_resource_path
from utils.yanlislar_listesi_ayarla import YanlislarListesiAyarla


class FormOgrenciDurumWindow(Gtk.Window):
    """
    Orijinal Form_OgrenciDurum sınıfının PyGTK4 karşılığı.
    Öğrencinin yanlışlarını, eksik olduğu çarpanları gösterir ve dışarıdan
    manuel yanlış eklenmesine olanak tanır.
    """

    def __init__(self, parent: Optional[Gtk.Window] = None) -> None:
        super().__init__(
            title="Öğrenci Durumu Bilgileri",
            transient_for=parent,
            modal=True,
            resizable=False,
            default_width=500,
            default_height=560,
        )
        self.ogrenci_adlari: List[str] = []
        self.ogrenci_yanlislari: Optional[str] = None
        self.secilen_ogrenci_no: int = 0
        self.ogrenci_belirli_mi: bool = False

        self._arayuz_olustur()
        pencereyi_ortala(self, 500, 560)
        GLib.idle_add(self._ogrenci_ad_soyad_combo_doldur)

    def _arayuz_olustur(self) -> None:
        ana_kutu = Gtk.Box(orientation=Gtk.Orientation.VERTICAL, spacing=12)
        ana_kutu.set_margin_top(14)
        ana_kutu.set_margin_bottom(14)
        ana_kutu.set_margin_start(16)
        ana_kutu.set_margin_end(16)

        # Üst Panel: Öğrenci Seçimi ve Bilgileri Getir Butonu
        ust_panel = Gtk.Box(orientation=Gtk.Orientation.VERTICAL, spacing=10)
        ust_panel.add_css_class("card-panel")

        secim_satiri = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL, spacing=10)
        secim_satiri.set_valign(Gtk.Align.CENTER)

        lbl_ad_soyad = Gtk.Label(label="Öğrenci Ad Soyad:")
        lbl_ad_soyad.add_css_class("field-label")

        self._ogrenci_model = Gtk.StringList.new(["Seçin..."])
        self.cmbx_ad_soyad = Gtk.DropDown(model=self._ogrenci_model)
        self.cmbx_ad_soyad.set_hexpand(True)
        self.cmbx_ad_soyad.set_selected(0)
        dropdown_otomatik_kapat(self.cmbx_ad_soyad)
        self.cmbx_ad_soyad.connect(
            "notify::selected", self._on_ad_soyad_secim_degisti
        )

        secim_satiri.append(lbl_ad_soyad)
        secim_satiri.append(self.cmbx_ad_soyad)

        btn_bilgi_getir = Gtk.Button(label="Bilgileri Getir")
        btn_bilgi_getir.add_css_class("btn-cyan")
        btn_bilgi_getir.set_size_request(190, 44)
        btn_bilgi_getir.set_halign(Gtk.Align.CENTER)
        btn_bilgi_getir.connect("clicked", self._on_bilgi_getir_clicked)

        ust_panel.append(secim_satiri)
        ust_panel.append(btn_bilgi_getir)
        ana_kutu.append(ust_panel)

        # Orta Panel: Yanlışlar ve Kaçları Bilmiyor listeleri
        orta_panel = Gtk.Grid(column_spacing=16, row_spacing=8)
        orta_panel.add_css_class("card-panel")
        orta_panel.set_vexpand(True)

        lbl_yanlislar = Gtk.Label(label="Yanlışlar")
        lbl_yanlislar.add_css_class("field-label")
        lbl_yanlislar.set_hexpand(True)

        lbl_eksik_carpanlar = Gtk.Label(label="Kaçları bilmiyor")
        lbl_eksik_carpanlar.add_css_class("field-label")
        lbl_eksik_carpanlar.set_hexpand(True)

        orta_panel.attach(lbl_yanlislar, 0, 0, 1, 1)
        orta_panel.attach(lbl_eksik_carpanlar, 1, 0, 1, 1)

        kaydir_yanlislar = Gtk.ScrolledWindow()
        kaydir_yanlislar.set_hexpand(True)
        kaydir_yanlislar.set_vexpand(True)
        kaydir_yanlislar.set_min_content_height(210)
        self.listbx_yanlislar = Gtk.ListBox()
        self.listbx_yanlislar.set_selection_mode(Gtk.SelectionMode.NONE)
        kaydir_yanlislar.set_child(self.listbx_yanlislar)

        kaydir_eksik = Gtk.ScrolledWindow()
        kaydir_eksik.set_hexpand(True)
        kaydir_eksik.set_vexpand(True)
        kaydir_eksik.set_min_content_height(210)
        self.listbx_eksik_carpanlar = Gtk.ListBox()
        self.listbx_eksik_carpanlar.set_selection_mode(Gtk.SelectionMode.NONE)
        kaydir_eksik.set_child(self.listbx_eksik_carpanlar)

        orta_panel.attach(kaydir_yanlislar, 0, 1, 1, 1)
        orta_panel.attach(kaydir_eksik, 1, 1, 1, 1)
        ana_kutu.append(orta_panel)

        # Bilgi ikonu satırı
        bilgi_satiri = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL, spacing=6)
        bilgi_satiri.set_halign(Gtk.Align.END)

        btn_info = Gtk.Button()
        btn_info.set_tooltip_text("Yanlış ekleme formatı hakkında bilgi")
        info_path = get_resource_path("info.png")
        img_info = Gtk.Image.new_from_file(info_path)
        img_info.set_pixel_size(26)
        btn_info.set_child(img_info)
        btn_info.connect("clicked", self._on_info_clicked)
        bilgi_satiri.append(btn_info)
        ana_kutu.append(bilgi_satiri)

        # Alt Panel: Yanlış Ekle
        grp_yanlis_ekle = Gtk.Frame(label="Yanlış Ekle")
        grp_yanlis_ekle.add_css_class("card-panel")

        ekle_kutu = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL, spacing=10)
        ekle_kutu.set_margin_top(8)
        ekle_kutu.set_margin_bottom(8)
        ekle_kutu.set_margin_start(8)
        ekle_kutu.set_margin_end(8)

        self.tbx_yanlis_ekle = Gtk.Entry()
        self.tbx_yanlis_ekle.set_hexpand(True)
        self.tbx_yanlis_ekle.set_placeholder_text("8x7,9x8=64,9x6,7x6=45, ...")

        btn_yanlis_ekle = Gtk.Button(label="Ekle")
        btn_yanlis_ekle.add_css_class("btn-primary")
        btn_yanlis_ekle.set_size_request(95, 36)
        btn_yanlis_ekle.connect("clicked", self._on_yanlis_ekle_clicked)

        ekle_kutu.append(self.tbx_yanlis_ekle)
        ekle_kutu.append(btn_yanlis_ekle)
        grp_yanlis_ekle.set_child(ekle_kutu)
        ana_kutu.append(grp_yanlis_ekle)

        self.set_child(ana_kutu)

    def _ogrenci_ad_soyad_combo_doldur(self) -> bool:
        if OgrenciVeriTabani.veritabani_bos_mu():
            mesaj_goster(
                self,
                "Hiç Öğrenci Yok Önce Öğrenci Ekleyin.\nAçılacak pencereyi kapatın ve menü çubuğunda Sınıf > Sınıf Listesi yolunu takip edin",
                "UYARI",
                "warning",
            )
            return False

        self.ogrenci_adlari = OgrenciVeriTabani.tum_ogrenci_isimlerini_getir()
        self._ogrenci_model.splice(
            0,
            self._ogrenci_model.get_n_items(),
            ["Seçin...", *self.ogrenci_adlari],
        )
        self.cmbx_ad_soyad.set_selected(0)
        return False

    def _listbox_temizle(self, listbox: Gtk.ListBox) -> None:
        while True:
            satir = listbox.get_row_at_index(0)
            if satir is None:
                break
            listbox.remove(satir)

    def _listboxlari_temizle(self) -> None:
        self._listbox_temizle(self.listbx_yanlislar)
        self._listbox_temizle(self.listbx_eksik_carpanlar)

    def _on_ad_soyad_secim_degisti(self, _dropdown: Gtk.DropDown, _pspec) -> None:
        self._listboxlari_temizle()
        self.ogrenci_belirli_mi = False

    def _on_bilgi_getir_clicked(self, _btn: Gtk.Button) -> None:
        idx = self.cmbx_ad_soyad.get_selected()
        if idx == 0 or idx == Gtk.INVALID_LIST_POSITION:
            mesaj_goster(self, "Öğrenci seçilmedi!", "UYARI", "warning")
            return

        ad_soyad = self._ogrenci_model.get_string(idx) or ""
        if not ad_soyad:
            mesaj_goster(self, "Öğrenci seçilmedi!", "UYARI", "warning")
            return

        self.secilen_ogrenci_no = OgrenciVeriTabani.ogrenci_ad_soyada_gore_no_al(
            ad_soyad
        )
        if self.secilen_ogrenci_no == 0:
            mesaj_goster(self, "Öğrenci numarası bulunamadı!", "UYARI", "warning")
            return

        self.ogrenci_yanlislari = OgrenciVeriTabani.yanlis_cevaplari_al(
            self.secilen_ogrenci_no
        )
        self.ogrenci_belirli_mi = True

        self._listboxlari_temizle()

        if not self.ogrenci_yanlislari or not self.ogrenci_yanlislari.strip():
            mesaj_goster(self, "Öğrencinin yanlışı yok!", "UYARI", "info")
            return

        self._listbox_yanlislari_goster(self.ogrenci_yanlislari)
        self._listbox_yanlis_carpan_listeleri_goster(self.ogrenci_yanlislari)

    def _listbox_yanlislari_goster(self, ogrenci_yanlislari: str) -> None:
        self._listbox_temizle(self.listbx_yanlislar)
        yanlis_listesi = [
            y.strip() for y in ogrenci_yanlislari.split(",") if y.strip()
        ]
        for yanlis in yanlis_listesi:
            gosterim = yanlis[:3] if "G" in yanlis else yanlis
            lbl = Gtk.Label(label=gosterim)
            lbl.set_xalign(0.0)
            lbl.add_css_class("wrong-list-item")
            self.listbx_yanlislar.append(lbl)

    def _listbox_yanlis_carpan_listeleri_goster(self, ogrenci_yanlislari: str) -> None:
        self._listbox_temizle(self.listbx_eksik_carpanlar)
        carpan_listeleri = self._ogrenci_yanlislari_carpan_listesi_getir(
            ogrenci_yanlislari
        )
        for item in carpan_listeleri:
            lbl = Gtk.Label(label=item)
            lbl.set_xalign(0.0)
            lbl.add_css_class("table-row-label")
            self.listbx_eksik_carpanlar.append(lbl)

    @staticmethod
    def _ogrenci_yanlislari_carpan_listesi_getir(ogrenci_yanlislari: str) -> List[str]:
        carpanlar_kumesi = set()
        islemler = [i.strip() for i in ogrenci_yanlislari.split(",") if i.strip()]

        for islem in islemler:
            islem_parcalari = islem.split("=")[0]
            carpanlar = islem_parcalari.split("x")
            for carpan in carpanlar:
                c = carpan.strip()
                if c in ("1", "2", "3", "4", "5", "7", "8"):
                    carpanlar_kumesi.add(f"{c}'ler")
                elif c in ("0", "6", "9"):
                    carpanlar_kumesi.add(f"{c}'lar")

        return sorted(carpanlar_kumesi, key=lambda x: x[0])

    def _on_yanlis_ekle_clicked(self, _btn: Gtk.Button) -> None:
        try:
            eklenen_yanlislar = self.tbx_yanlis_ekle.get_text().strip()

            if not self.ogrenci_belirli_mi:
                mesaj_goster(
                    self,
                    "Önce öğrenci bilgilerini getirin!\nÖğrenci seçin ve butona basın.",
                    "UYARI",
                    "warning",
                )
                return

            if not eklenen_yanlislar:
                mesaj_goster(self, "Hiç Yanlış Girilmedi!", "UYARI", "warning")
                return

            list_eklenen = YanlislarListesiAyarla.stringden_liste_olustur(
                eklenen_yanlislar, True
            )

            mevcut_yanlislar = self.ogrenci_yanlislari or ""
            ogrenci_yanlislari_array = YanlislarListesiAyarla.stringden_array_olustur(
                mevcut_yanlislar
            )
            ayarlanan_str = (
                YanlislarListesiAyarla.ogretmen_girdisi_arrayden_str_olustur(
                    list_eklenen
                )
            )
            eklenen_array = YanlislarListesiAyarla.stringden_array_olustur(
                ayarlanan_str
            )

            guncel_set = YanlislarListesiAyarla.arrayleri_hashsette_birlestir(
                ogrenci_yanlislari_array, eklenen_array
            )
            guncel_str = YanlislarListesiAyarla.arrayden_string_olustur(guncel_set)

            OgrenciVeriTabani.yanlis_cevaplari_kaydet(
                self.secilen_ogrenci_no, guncel_str
            )
            self.ogrenci_yanlislari = OgrenciVeriTabani.yanlis_cevaplari_al(
                self.secilen_ogrenci_no
            )

            if self.ogrenci_yanlislari:
                self._listbox_yanlislari_goster(self.ogrenci_yanlislari)
                self._listbox_yanlis_carpan_listeleri_goster(self.ogrenci_yanlislari)

            self.tbx_yanlis_ekle.set_text("")
            mesaj_goster(
                self, "Yeni Hatalar Başarıyla Eklendi.", "BAŞARILI", "info"
            )
        except Exception as ex:
            mesaj_goster(self, f"Girdiniz Hatalı!\n{ex}", "HATA", "error")

    def _on_info_clicked(self, _btn: Gtk.Button) -> None:
        bilgi = (
            "Dışarıdan yanlış girebilirsiniz\n"
            "Varsa önceki yanlışlarla birleştirilir.\n"
            "Örneğin: 7x8 veya 7x8=54 formatında girin.\n"
            "Arada virgül(,) kullanın."
        )
        mesaj_goster(self, bilgi, "BİLGİ", "info")
