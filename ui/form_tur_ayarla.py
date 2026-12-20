"""Yeni tur ve soru serisi seçenekleri penceresi (Form_TurAyarla)."""

from typing import Callable, List, Optional
import gi

gi.require_version("Gtk", "4.0")
from gi.repository import Gtk

from data.ogrenci_veritabani import OgrenciVeriTabani
from ui.carpan_listesi_ayarla import CarpanListesiAyarlaWindow
from ui.dialogs import dropdown_otomatik_kapat, mesaj_goster, pencereyi_ortala


class FormTurAyarlaWindow(Gtk.Window):
    """
    Orijinal Form_TurAyarla sınıfının PyGTK4 karşılığı.
    Serbest Tur ve Öğrenci Bazlı modları, birincil ve ikincil kapsamları yönetir.
    """

    MODLAR = ("serbest", "ogrenci")
    BIRINCIL_SECENEKLER = ("Tüm Tablo Sor", "Belirli Bir Aralık Sor")
    IKINCIL_TUM_TABLO = ("0'lardan 9'lara", "1'lerden 9'lara")
    IKINCIL_ARALIK_SERBEST = ("1'lerden 4'lere", "5'lerden 9'lara", "Özel Aralık Seç")
    IKINCIL_ARALIK_OGRENCI = (
        "1'lerden 4'lere",
        "5'lerden 9'lara",
        "Özel Aralık Seç",
        "Yanlışları Sor",
        "Yanlışları İçeren Çarpan Listelerini Sor",
    )

    def __init__(
        self,
        parent: Optional[Gtk.Window] = None,
        on_complete: Optional[Callable[["FormTurAyarlaWindow"], None]] = None,
    ) -> None:
        super().__init__(
            title="Seçenek Ayarı",
            transient_for=parent,
            modal=True,
            resizable=False,
            default_width=360,
            default_height=410,
        )
        self._on_complete = on_complete
        self._callback_yapildi = False

        # Orijinal sınıf özellikleri
        self.mod_secimi: str = self.MODLAR[0]
        self.secilen_ogrenci: Optional[str] = None
        self.secilen_ogrenci_no: int = 0
        self.ogrenci_yanlislari: Optional[str] = None
        self.sadece_yanlislar_mi: bool = False
        self.kullanici_kapatma: bool = True
        self.carpan_listesi: List[int] = []

        self._ogrenci_listesi: List[str] = []
        self._ogrenci_nolar: List[int] = []
        self._ikincil_listesi: List[str] = []

        self._arayuz_olustur()
        pencereyi_ortala(self, 360, 410)
        self.connect("close-request", self._on_close_request)

    def _arayuz_olustur(self) -> None:
        ana_kutu = Gtk.Box(orientation=Gtk.Orientation.VERTICAL, spacing=14)
        ana_kutu.set_margin_top(16)
        ana_kutu.set_margin_bottom(18)
        ana_kutu.set_margin_start(18)
        ana_kutu.set_margin_end(18)

        lbl_baslik = Gtk.Label(label="Soru Serisi Seçenekleri")
        lbl_baslik.add_css_class("section-title")
        lbl_baslik.set_halign(Gtk.Align.CENTER)
        ana_kutu.append(lbl_baslik)

        # Tur Modu GroupBox
        grp_tur_mod = Gtk.Frame(label="Tur Modu")
        grp_tur_mod.add_css_class("card-panel")
        radio_kutu = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL, spacing=20)
        radio_kutu.set_margin_top(10)
        radio_kutu.set_margin_bottom(10)
        radio_kutu.set_margin_start(12)
        radio_kutu.set_margin_end(12)
        radio_kutu.set_halign(Gtk.Align.CENTER)

        self.rdbtn_serbest_tur = Gtk.CheckButton(label="Serbest Tur")
        self.rdbtn_serbest_tur.add_css_class("check-option")
        self.rdbtn_serbest_tur.set_active(True)

        self.rdbtn_ogrenci_bazli = Gtk.CheckButton(label="Öğrenci Bazlı")
        self.rdbtn_ogrenci_bazli.add_css_class("check-option")
        self.rdbtn_ogrenci_bazli.set_group(self.rdbtn_serbest_tur)

        self.rdbtn_serbest_tur.connect("toggled", self._on_serbest_tur_toggled)
        self.rdbtn_ogrenci_bazli.connect("toggled", self._on_ogrenci_bazli_toggled)

        radio_kutu.append(self.rdbtn_serbest_tur)
        radio_kutu.append(self.rdbtn_ogrenci_bazli)
        grp_tur_mod.set_child(radio_kutu)
        ana_kutu.append(grp_tur_mod)

        # Birincil Seçenek DropDown
        lbl_birincil = Gtk.Label(label="Birincil Kapsam:")
        lbl_birincil.add_css_class("field-label")
        lbl_birincil.set_halign(Gtk.Align.START)
        ana_kutu.append(lbl_birincil)

        self._birincil_model = Gtk.StringList.new(
            ["Seçin...", *self.BIRINCIL_SECENEKLER]
        )
        self.cmbx_birincil = Gtk.DropDown(model=self._birincil_model)
        self.cmbx_birincil.set_selected(0)
        dropdown_otomatik_kapat(self.cmbx_birincil)
        self.cmbx_birincil.connect(
            "notify::selected", self._on_birincil_secenek_changed
        )
        ana_kutu.append(self.cmbx_birincil)

        # İkincil Seçenek DropDown
        lbl_ikincil = Gtk.Label(label="İkincil Kapsam:")
        lbl_ikincil.add_css_class("field-label")
        lbl_ikincil.set_halign(Gtk.Align.START)
        ana_kutu.append(lbl_ikincil)

        self._ikincil_model = Gtk.StringList.new(["Seçin..."])
        self.cmbx_ikincil = Gtk.DropDown(model=self._ikincil_model)
        self.cmbx_ikincil.set_selected(0)
        dropdown_otomatik_kapat(self.cmbx_ikincil)
        ana_kutu.append(self.cmbx_ikincil)

        # Öğrenci Seçimi DropDown (başlangıçta gizli)
        self.kutu_ogrenci = Gtk.Box(orientation=Gtk.Orientation.VERTICAL, spacing=6)
        lbl_ogrenci = Gtk.Label(label="Öğrenci:")
        lbl_ogrenci.add_css_class("field-label")
        lbl_ogrenci.set_halign(Gtk.Align.START)
        self._ogrenci_model = Gtk.StringList.new(["Öğrenci Seçin..."])
        self.cmbx_ogrenci_sec = Gtk.DropDown(model=self._ogrenci_model)
        self.cmbx_ogrenci_sec.set_selected(0)
        dropdown_otomatik_kapat(self.cmbx_ogrenci_sec)
        self.cmbx_ogrenci_sec.connect(
            "notify::selected", self._on_ogrenci_sec_changed
        )
        self.kutu_ogrenci.append(lbl_ogrenci)
        self.kutu_ogrenci.append(self.cmbx_ogrenci_sec)
        self.kutu_ogrenci.set_visible(False)
        ana_kutu.append(self.kutu_ogrenci)

        # Tamam Butonu
        btn_tamam = Gtk.Button(label="Tamam")
        btn_tamam.add_css_class("btn-green")
        btn_tamam.set_size_request(130, 54)
        btn_tamam.set_halign(Gtk.Align.CENTER)
        btn_tamam.set_margin_top(8)
        btn_tamam.connect("clicked", self._on_tamam_clicked)
        ana_kutu.append(btn_tamam)

        self.set_child(ana_kutu)

    def _temizle_comboboxlari(self) -> None:
        self.cmbx_birincil.set_selected(0)
        self._ikincil_listesi = []
        self._ikincil_model.splice(0, self._ikincil_model.get_n_items(), ["Seçin..."])
        self.cmbx_ikincil.set_selected(0)

        self._ogrenci_listesi = []
        self._ogrenci_nolar = []
        self._ogrenci_model.splice(
            0, self._ogrenci_model.get_n_items(), ["Öğrenci Seçin..."]
        )
        self.cmbx_ogrenci_sec.set_selected(0)
        self.secilen_ogrenci = None
        self.secilen_ogrenci_no = 0

    def _on_serbest_tur_toggled(self, btn: Gtk.CheckButton) -> None:
        if not btn.get_active():
            return
        self._temizle_comboboxlari()
        self.mod_secimi = self.MODLAR[0]
        self.kutu_ogrenci.set_visible(False)

    def _on_ogrenci_bazli_toggled(self, btn: Gtk.CheckButton) -> None:
        if not btn.get_active():
            return
        self._temizle_comboboxlari()
        self.mod_secimi = self.MODLAR[1]
        self.kutu_ogrenci.set_visible(True)

        if OgrenciVeriTabani.veritabani_bos_mu():
            mesaj_goster(
                self,
                "Hiç Öğrenci Yok Önce Öğrenci Ekleyin.\nBu formu kapatın ve menü çubuğunda Sınıf > Sınıf Listesi yolunu takip edin",
                "UYARI",
                "warning",
            )
            return

        ogrenciler = OgrenciVeriTabani.tum_ogrencileri_getir()
        ogrenci_adlari = [ad for _no, ad in ogrenciler]
        self._ogrenci_listesi = ogrenci_adlari
        self._ogrenci_nolar = [no for no, _ad in ogrenciler]
        self._ogrenci_model.splice(
            0,
            self._ogrenci_model.get_n_items(),
            ["Öğrenci Seçin...", *ogrenci_adlari],
        )
        self.cmbx_ogrenci_sec.set_selected(0)

    def _on_birincil_secenek_changed(self, dropdown: Gtk.DropDown, _pspec) -> None:
        secilen_idx = dropdown.get_selected()
        if secilen_idx == 0 or secilen_idx == Gtk.INVALID_LIST_POSITION:
            self._ikincil_listesi = []
            self._ikincil_model.splice(
                0, self._ikincil_model.get_n_items(), ["Seçin..."]
            )
            self.cmbx_ikincil.set_selected(0)
            return

        secilen = self._birincil_model.get_string(secilen_idx)
        if secilen == self.BIRINCIL_SECENEKLER[0]:  # Tüm Tablo Sor
            secenekler = list(self.IKINCIL_TUM_TABLO)
        else:
            if self.mod_secimi == self.MODLAR[0]:
                secenekler = list(self.IKINCIL_ARALIK_SERBEST)
            else:
                secenekler = list(self.IKINCIL_ARALIK_OGRENCI)

        self._ikincil_listesi = secenekler
        self._ikincil_model.splice(
            0, self._ikincil_model.get_n_items(), ["Seçin...", *secenekler]
        )
        self.cmbx_ikincil.set_selected(0)

    def _on_ogrenci_sec_changed(self, dropdown: Gtk.DropDown, _pspec) -> None:
        idx = dropdown.get_selected()
        if idx == 0 or idx == Gtk.INVALID_LIST_POSITION:
            self.secilen_ogrenci = None
            self.secilen_ogrenci_no = 0
        else:
            self.secilen_ogrenci = self._ogrenci_model.get_string(idx)
            try:
                self.secilen_ogrenci_no = self._ogrenci_nolar[idx - 1]
            except (IndexError, TypeError):
                self.secilen_ogrenci_no = 0

    def _secili_metni_al(self, dropdown: Gtk.DropDown, model: Gtk.StringList) -> str:
        idx = dropdown.get_selected()
        if idx == 0 or idx == Gtk.INVALID_LIST_POSITION:
            return ""
        return model.get_string(idx) or ""

    def _on_tamam_clicked(self, _btn: Gtk.Button) -> None:
        self.sadece_yanlislar_mi = False
        if self.mod_secimi == self.MODLAR[0]:
            self._serbest_mod_ayarla()
        else:
            self._ogrenci_modu_ayarla()

    def _serbest_mod_ayarla(
        self,
        birincil_secenek: Optional[str] = None,
        ikincil_secenek: Optional[str] = None,
    ) -> None:
        if birincil_secenek is None:
            birincil_secenek = self._secili_metni_al(
                self.cmbx_birincil, self._birincil_model
            )
        if not birincil_secenek:
            mesaj_goster(self, "Birincil Kapsam seçilmedi!", "UYARI", "warning")
            return

        if ikincil_secenek is None:
            ikincil_secenek = self._secili_metni_al(
                self.cmbx_ikincil, self._ikincil_model
            )
        if not ikincil_secenek:
            mesaj_goster(self, "İkincil Kapsam seçilmedi!", "UYARI", "warning")
            return

        if birincil_secenek == self.BIRINCIL_SECENEKLER[0]:  # Tüm Tablo Sor
            if ikincil_secenek == self.IKINCIL_TUM_TABLO[0]:  # 0'lardan 9'lara
                self.carpan_listesi = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9]
            else:  # 1'lerden 9'lara
                self.carpan_listesi = [1, 2, 3, 4, 5, 6, 7, 8, 9]
            self._basariyla_kapat()
        else:  # Belirli Bir Aralık Sor
            if ikincil_secenek == self.IKINCIL_ARALIK_SERBEST[0]:  # 1'lerden 4'lere
                self.carpan_listesi = [1, 2, 3, 4]
                self._basariyla_kapat()
            elif ikincil_secenek == self.IKINCIL_ARALIK_SERBEST[1]:  # 5'lerden 9'lara
                self.carpan_listesi = [5, 6, 7, 8, 9]
                self._basariyla_kapat()
            else:  # Özel Aralık Seç
                def _ozel_aralik_secildi(secilen_carpanlar: List[int]) -> None:
                    if secilen_carpanlar:
                        self.carpan_listesi = secilen_carpanlar
                        self._basariyla_kapat()

                pencere = CarpanListesiAyarlaWindow(
                    parent=self, on_complete=_ozel_aralik_secildi
                )
                pencere.present()

    def _ogrenci_modu_ayarla(self) -> None:
        birincil_secenek = self._secili_metni_al(
            self.cmbx_birincil, self._birincil_model
        )
        if not birincil_secenek:
            mesaj_goster(self, "Birincil Kapsam seçilmedi!", "UYARI", "warning")
            return

        ikincil_secenek = self._secili_metni_al(self.cmbx_ikincil, self._ikincil_model)
        if not ikincil_secenek:
            mesaj_goster(self, "İkincil Kapsam seçilmedi!", "UYARI", "warning")
            return

        secilen_ogrenci = self._secili_metni_al(
            self.cmbx_ogrenci_sec, self._ogrenci_model
        )
        if not secilen_ogrenci:
            mesaj_goster(self, "Öğrenci seçmediniz!", "UYARI", "warning")
            return

        self.secilen_ogrenci = secilen_ogrenci

        # "Yanlışları Sor" veya "Yanlışları İçeren Çarpan Listelerini Sor"
        if ikincil_secenek in (
            self.IKINCIL_ARALIK_OGRENCI[3],
            self.IKINCIL_ARALIK_OGRENCI[4],
        ):
            secilen_ogrenci_no = OgrenciVeriTabani.ogrenci_ad_soyada_gore_no_al(
                secilen_ogrenci
            )
            if secilen_ogrenci_no == 0:
                mesaj_goster(self, "Öğrenci numarası bulunamadı!", "UYARI", "warning")
                return

            self.ogrenci_yanlislari = OgrenciVeriTabani.yanlis_cevaplari_al(
                secilen_ogrenci_no
            )
            if not self.ogrenci_yanlislari or not self.ogrenci_yanlislari.strip():
                mesaj_goster(
                    self,
                    "Öğrencinin yanlışı yok!\nLütfen farklı bir tur modu deneyin.",
                    "UYARI",
                    "warning",
                )
                return

            if ikincil_secenek == self.IKINCIL_ARALIK_OGRENCI[3]:
                self.sadece_yanlislar_mi = True
            else:
                self.carpan_listesi = self._ogrenci_yanlislari_carpan_listesi_getir(
                    self.ogrenci_yanlislari
                )
            self._basariyla_kapat()
        else:
            self._serbest_mod_ayarla(birincil_secenek, ikincil_secenek)

    @staticmethod
    def _ogrenci_yanlislari_carpan_listesi_getir(ogrenci_yanlislari: str) -> List[int]:
        carpanlar_kumesi = set()
        islemler = [i.strip() for i in ogrenci_yanlislari.split(",") if i.strip()]
        for islem in islemler:
            islem_parcalari = islem.split("=")[0]
            carpanlar = islem_parcalari.split("x")
            for carpan in carpanlar:
                carpan_str = carpan.strip()
                if carpan_str.isdigit():
                    carpanlar_kumesi.add(int(carpan_str))
        return sorted(carpanlar_kumesi)

    def _basariyla_kapat(self) -> None:
        self.kullanici_kapatma = False
        self._callback_yapildi = True
        self.destroy()
        if self._on_complete is not None:
            self._on_complete(self)

    def _on_close_request(self, *_args) -> bool:
        if not self._callback_yapildi and self._on_complete is not None:
            self._callback_yapildi = True
            self.kullanici_kapatma = True
            self._on_complete(self)
        return False
