"""Ana uygulama penceresi (Form_Ana)."""

import random
from typing import Dict, List, Optional
import gi

gi.require_version("Gtk", "4.0")
from gi.repository import Gdk, Gio, GLib, Gtk

from data.ogrenci_veritabani import OgrenciVeriTabani
from ui.dialogs import menubar_popdown, mesaj_goster, pencereyi_ortala
from ui.form_ogrenci_durum import FormOgrenciDurumWindow
from ui.form_sinif_listesi import FormSinifListesiWindow
from ui.form_tur_ayarla import FormTurAyarlaWindow
from utils.paths import APP_TITLE, get_resource_path
from utils.ses_oynatici import SesOynatici
from utils.yanlislar_listesi_ayarla import YanlislarListesiAyarla


class FormAnaWindow(Gtk.ApplicationWindow):
    """
    Orijinal Form_Ana sınıfının PyGTK4 karşılığı.
    Uygulama başlığı: 'Sınıf Çarpım Tablosu Oyunu'
    """

    def __init__(self, app: Gtk.Application) -> None:
        super().__init__(
            application=app,
            title=APP_TITLE,
            default_width=820,
            default_height=540,
            resizable=True,
        )
        self.set_size_request(800, 500)

        # Veritabanı kontrolü
        OgrenciVeriTabani.veritabani_olustur()

        # Ses oynatıcı
        self.ses_oynatici = SesOynatici()

        # Durum değişkenleri
        self.tur_modu: str = "serbest"
        self.secili_ogrenci_no: int = 0
        self.sol_carpan: str = "1"
        self.sag_carpan: str = "1"
        self.carpim: str = "1"
        self.sorular: List[str] = self._soru_listesi_olustur_carpan_liste(
            [1, 2, 3, 4, 5, 6, 7, 8, 9]
        )
        self.toplam_soru_sayisi: int = 81
        self.cevaplanan_soru_sayisi: int = 0
        self.dogru_sayisi: int = 0
        self.yanlis_sayisi: int = 0
        self.basari_yuzdesi: int = 0
        self.yanlislar_listesi_verisi: List[str] = []
        self._timer_id: Optional[int] = None
        self.number_keys: Dict[int, Gtk.Button] = {}

        # Görsel yolları
        self._resim_bekleme = get_resource_path("bekleme_yuz.png")
        self._resim_basarili = get_resource_path("basarili_yuz.png")
        self._resim_basarisiz = get_resource_path("basarisiz_yuz.png")

        self._aksiyonlari_olustur()
        self._arayuz_olustur()
        self._klavye_bagla()
        pencereyi_ortala(self, 820, 540)

        # Başlangıç değerlerini ayarla ve ilk soruyu oluştur
        self._soru_bilgi_etiketleri_duzenle(self.toplam_soru_sayisi)
        self._soru_olustur()

    def _aksiyonlari_olustur(self) -> None:
        act_yeni_tur = Gio.SimpleAction.new("yeni_tur_baslat", None)
        act_yeni_tur.connect("activate", self._on_yeni_tur_baslat_clicked)
        self.add_action(act_yeni_tur)

        act_sinif_listesi = Gio.SimpleAction.new("sinif_listesi", None)
        act_sinif_listesi.connect("activate", self._on_sinif_listesi_clicked)
        self.add_action(act_sinif_listesi)

        act_ogrenci_durum = Gio.SimpleAction.new("ogrenci_durum", None)
        act_ogrenci_durum.connect("activate", self._on_ogrenci_durum_clicked)
        self.add_action(act_ogrenci_durum)

    def _arayuz_olustur(self) -> None:
        ana_dikey = Gtk.Box(orientation=Gtk.Orientation.VERTICAL, spacing=0)

        # Üst Menü Çubuğu (Yeni -> Yeni Tur Başlat, Sınıf -> Sınıf Listesi / Öğrenci Durum)
        menu_model = Gio.Menu()

        menu_yeni = Gio.Menu()
        menu_yeni.append("Yeni Tur Başlat", "win.yeni_tur_baslat")
        menu_model.append_submenu("Yeni", menu_yeni)

        menu_sinif = Gio.Menu()
        menu_sinif.append("Sınıf Listesi", "win.sinif_listesi")
        menu_sinif.append("Öğrenci Durum", "win.ogrenci_durum")
        menu_model.append_submenu("Sınıf", menu_sinif)

        self.menubar = Gtk.PopoverMenuBar.new_from_model(menu_model)
        self.menubar.add_css_class("menubar-bar")
        ana_dikey.append(self.menubar)

        # Ana İçerik Alanı (Sol, Orta, Sağ Sütunlar)
        pnl_ana = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL, spacing=20)
        pnl_ana.set_margin_top(16)
        pnl_ana.set_margin_bottom(16)
        pnl_ana.set_margin_start(20)
        pnl_ana.set_margin_end(20)
        pnl_ana.set_hexpand(True)
        pnl_ana.set_vexpand(True)

        # ================= SOL SÜTUN (Tuş Takımı + İstatistik Panelleri) =================
        sol_sutun = Gtk.Box(orientation=Gtk.Orientation.VERTICAL, spacing=14)
        sol_sutun.set_valign(Gtk.Align.START)

        pnl_tuslar = Gtk.Grid(column_spacing=8, row_spacing=8)
        pnl_tuslar.add_css_class("keypad-panel")
        pnl_tuslar.set_halign(Gtk.Align.START)

        # Orijinal tuş dizilimi:
        # Satır 0: 0, 1, 2
        # Satır 1: 3, 4, 5
        # Satır 2: 6, 7, 8
        # Satır 3: 9, <, C
        tus_konumlari = [
            (0, 0, 0),
            (1, 1, 0),
            (2, 2, 0),
            (3, 0, 1),
            (4, 1, 1),
            (5, 2, 1),
            (6, 0, 2),
            (7, 1, 2),
            (8, 2, 2),
            (9, 0, 3),
        ]
        for rakam, sutun, satir in tus_konumlari:
            btn = Gtk.Button(label=str(rakam))
            btn.add_css_class("num-btn")
            btn.set_focusable(False)
            btn.connect("clicked", self._on_rakam_btn_clicked, str(rakam))
            self.number_keys[rakam] = btn
            pnl_tuslar.attach(btn, sutun, satir, 1, 1)

        btn_sil_son = Gtk.Button(label="<")
        btn_sil_son.add_css_class("num-btn-action")
        btn_sil_son.set_focusable(False)
        btn_sil_son.set_tooltip_text("Son rakamı sil")
        btn_sil_son.connect("clicked", self._on_sil_son_clicked)
        pnl_tuslar.attach(btn_sil_son, 1, 3, 1, 1)

        btn_sil_tum = Gtk.Button(label="C")
        btn_sil_tum.add_css_class("num-btn-action")
        btn_sil_tum.set_focusable(False)
        btn_sil_tum.set_tooltip_text("Tümünü temizle")
        btn_sil_tum.connect("clicked", self._on_sil_tum_clicked)
        pnl_tuslar.attach(btn_sil_tum, 2, 3, 1, 1)

        sol_sutun.append(pnl_tuslar)

        # İstatistik Panelleri
        istatistik_kutu = Gtk.Box(orientation=Gtk.Orientation.VERTICAL, spacing=10)
        istatistik_kutu.set_margin_top(16)

        # Panel 1: cevaplanan & toplam
        pnl_soru_sayilari = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL, spacing=8)
        pnl_soru_sayilari.add_css_class("stat-bar")

        lbl_yazi_cevaplanan = Gtk.Label(label="cevaplanan:")
        lbl_yazi_cevaplanan.add_css_class("stat-title")
        self.label_cevaplanan_sayisi = Gtk.Label(label="0")
        self.label_cevaplanan_sayisi.add_css_class("stat-value")

        lbl_yazi_toplam = Gtk.Label(label="toplam:")
        lbl_yazi_toplam.add_css_class("stat-title")
        lbl_yazi_toplam.set_margin_start(8)
        self.label_toplam_soru_sayisi = Gtk.Label(label="81")
        self.label_toplam_soru_sayisi.add_css_class("stat-value")

        pnl_soru_sayilari.append(lbl_yazi_cevaplanan)
        pnl_soru_sayilari.append(self.label_cevaplanan_sayisi)
        pnl_soru_sayilari.append(lbl_yazi_toplam)
        pnl_soru_sayilari.append(self.label_toplam_soru_sayisi)
        istatistik_kutu.append(pnl_soru_sayilari)

        # Panel 2: doğru & yanlış
        panel1 = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL, spacing=8)
        panel1.add_css_class("stat-bar")
        panel1.set_halign(Gtk.Align.START)

        lbl_yazi_dogru = Gtk.Label(label="doğru:")
        lbl_yazi_dogru.add_css_class("stat-title")
        self.label_dogru_sayisi = Gtk.Label(label="0")
        self.label_dogru_sayisi.add_css_class("stat-value")

        lbl_yazi_yanlis = Gtk.Label(label="yanlış:")
        lbl_yazi_yanlis.add_css_class("stat-title")
        lbl_yazi_yanlis.set_margin_start(8)
        self.label_yanlis_sayisi = Gtk.Label(label="0")
        self.label_yanlis_sayisi.add_css_class("stat-value")

        panel1.append(lbl_yazi_dogru)
        panel1.append(self.label_dogru_sayisi)
        panel1.append(lbl_yazi_yanlis)
        panel1.append(self.label_yanlis_sayisi)
        istatistik_kutu.append(panel1)

        # Panel 3: başarı %
        panel2 = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL, spacing=8)
        panel2.add_css_class("stat-bar")
        panel2.set_halign(Gtk.Align.START)

        lbl_yazi_basari = Gtk.Label(label="başarı:")
        lbl_yazi_basari.add_css_class("stat-title")
        self.label_basari_yuzdesi = Gtk.Label(label="0")
        self.label_basari_yuzdesi.add_css_class("stat-value")
        lbl_yuzde = Gtk.Label(label="%")
        lbl_yuzde.add_css_class("stat-title")

        panel2.append(lbl_yazi_basari)
        panel2.append(self.label_basari_yuzdesi)
        panel2.append(lbl_yuzde)
        istatistik_kutu.append(panel2)

        sol_sutun.append(istatistik_kutu)
        pnl_ana.append(sol_sutun)

        # ================= ORTA SÜTUN (Mod/Öğrenci Adı, Soru Alanı, Kontrol Et, Tepki Yüzü) =================
        orta_sutun = Gtk.Box(orientation=Gtk.Orientation.VERTICAL, spacing=16)
        orta_sutun.set_hexpand(True)
        orta_sutun.set_halign(Gtk.Align.CENTER)
        orta_sutun.set_valign(Gtk.Align.START)

        self.label_ad_soyad = Gtk.Label(label="Serbest Tur")
        self.label_ad_soyad.add_css_class("student-mode-label")
        self.label_ad_soyad.set_halign(Gtk.Align.CENTER)
        orta_sutun.append(self.label_ad_soyad)

        # Soru Alanı Paneli
        pnl_soru_alani = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL, spacing=12)
        pnl_soru_alani.add_css_class("question-panel")
        pnl_soru_alani.set_halign(Gtk.Align.CENTER)
        pnl_soru_alani.set_valign(Gtk.Align.CENTER)

        self.label_sol_carpan = Gtk.Label(label="9")
        self.label_sol_carpan.add_css_class("factor-label")

        label_x_isaret = Gtk.Label(label="x")
        label_x_isaret.add_css_class("operator-label")

        self.label_sag_carpan = Gtk.Label(label="9")
        self.label_sag_carpan.add_css_class("factor-label")

        label_esittir_isaret = Gtk.Label(label="=")
        label_esittir_isaret.add_css_class("operator-label")

        self.tbox_sonuc_girdi = Gtk.Entry()
        self.tbox_sonuc_girdi.add_css_class("answer-entry")
        # Filtre zaten 2 rakama indiriyor; ham metin sınırı geniş tutulur ki
        # "1a2" gibi yapıştırmalarda ikinci rakam kaybolmasın.
        self.tbox_sonuc_girdi.set_max_length(10)
        self.tbox_sonuc_girdi.set_width_chars(3)
        self.tbox_sonuc_girdi.set_max_width_chars(3)
        self.tbox_sonuc_girdi.set_alignment(0.5)
        self.tbox_sonuc_girdi.set_placeholder_text("?")
        self.tbox_sonuc_girdi.connect("changed", self._on_girdi_changed)
        self.tbox_sonuc_girdi.connect("activate", self._on_kontrol_clicked)

        focus_ctrl = Gtk.EventControllerFocus()
        focus_ctrl.connect(
            "enter", lambda *_a: self.tbox_sonuc_girdi.set_placeholder_text("")
        )
        focus_ctrl.connect(
            "leave", lambda *_a: self.tbox_sonuc_girdi.set_placeholder_text("?")
        )
        self.tbox_sonuc_girdi.add_controller(focus_ctrl)

        pnl_soru_alani.append(self.label_sol_carpan)
        pnl_soru_alani.append(label_x_isaret)
        pnl_soru_alani.append(self.label_sag_carpan)
        pnl_soru_alani.append(label_esittir_isaret)
        pnl_soru_alani.append(self.tbox_sonuc_girdi)
        orta_sutun.append(pnl_soru_alani)

        # Kontrol Et ve Kaydet Satırı
        kontrol_satiri = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL, spacing=14)
        kontrol_satiri.set_halign(Gtk.Align.CENTER)

        self.btn_kontrol = Gtk.Button(label="Kontrol Et")
        self.btn_kontrol.add_css_class("btn-kontrol")
        self.btn_kontrol.connect("clicked", self._on_kontrol_clicked)

        self.btn_yanlis_kayit = Gtk.Button()
        self.btn_yanlis_kayit.add_css_class("btn-save-icon")
        self.btn_yanlis_kayit.set_tooltip_text("Öğrenci yanlışlarını kaydet")
        save_img = Gtk.Image.new_from_file(get_resource_path("save.png"))
        save_img.set_pixel_size(28)
        self.btn_yanlis_kayit.set_child(save_img)
        self.btn_yanlis_kayit.connect("clicked", self._on_yanlis_kayit_clicked)

        kontrol_satiri.append(self.btn_kontrol)
        kontrol_satiri.append(self.btn_yanlis_kayit)
        orta_sutun.append(kontrol_satiri)

        # Tepki Yüzü Resmi
        self.pctr_tepki_yuz = Gtk.Picture.new_for_filename(self._resim_bekleme)
        self.pctr_tepki_yuz.set_size_request(144, 144)
        self.pctr_tepki_yuz.set_can_shrink(True)
        self.pctr_tepki_yuz.set_halign(Gtk.Align.CENTER)
        self.pctr_tepki_yuz.set_margin_top(10)
        orta_sutun.append(self.pctr_tepki_yuz)

        pnl_ana.append(orta_sutun)

        # ================= SAĞ SÜTUN (Yanlışlar Listesi + Doğru/Yanlış Sonuç Etiketi) =================
        sag_sutun = Gtk.Box(orientation=Gtk.Orientation.VERTICAL, spacing=18)
        sag_sutun.set_valign(Gtk.Align.START)

        grpbx_yanlislar = Gtk.Frame(label="Yanlışlar")
        grpbx_yanlislar.add_css_class("card-panel")
        grpbx_yanlislar.set_size_request(215, 280)

        kaydir_yanlislar = Gtk.ScrolledWindow()
        kaydir_yanlislar.set_vexpand(True)
        kaydir_yanlislar.set_hexpand(True)
        kaydir_yanlislar.set_min_content_height(235)
        kaydir_yanlislar.set_policy(Gtk.PolicyType.NEVER, Gtk.PolicyType.AUTOMATIC)

        self.list_yanlislar = Gtk.ListBox()
        self.list_yanlislar.set_selection_mode(Gtk.SelectionMode.NONE)
        kaydir_yanlislar.set_child(self.list_yanlislar)
        grpbx_yanlislar.set_child(kaydir_yanlislar)
        sag_sutun.append(grpbx_yanlislar)

        self.label_dogru_yanlis = Gtk.Label(label="")
        self.label_dogru_yanlis.set_justify(Gtk.Justification.CENTER)
        self.label_dogru_yanlis.set_halign(Gtk.Align.CENTER)
        self.label_dogru_yanlis.set_size_request(200, 70)
        sag_sutun.append(self.label_dogru_yanlis)

        pnl_ana.append(sag_sutun)

        ana_dikey.append(pnl_ana)
        self.set_child(ana_dikey)

    def _klavye_bagla(self) -> None:
        key_ctrl = Gtk.EventControllerKey()
        key_ctrl.set_propagation_phase(Gtk.PropagationPhase.CAPTURE)
        key_ctrl.connect("key-pressed", self._on_key_pressed)
        self.add_controller(key_ctrl)

    def _on_key_pressed(
        self,
        _controller: Gtk.EventControllerKey,
        keyval: int,
        _keycode: int,
        _state: Gdk.ModifierType,
    ) -> bool:
        # Enter veya Numpad Enter -> Kontrol Et
        if keyval in (Gdk.KEY_Return, Gdk.KEY_KP_Enter):
            self._on_kontrol_clicked()
            return True

        # Rakam tuşları (üst sıra ve numpad)
        rakam_map = {
            Gdk.KEY_0: "0",
            Gdk.KEY_1: "1",
            Gdk.KEY_2: "2",
            Gdk.KEY_3: "3",
            Gdk.KEY_4: "4",
            Gdk.KEY_5: "5",
            Gdk.KEY_6: "6",
            Gdk.KEY_7: "7",
            Gdk.KEY_8: "8",
            Gdk.KEY_9: "9",
            Gdk.KEY_KP_0: "0",
            Gdk.KEY_KP_1: "1",
            Gdk.KEY_KP_2: "2",
            Gdk.KEY_KP_3: "3",
            Gdk.KEY_KP_4: "4",
            Gdk.KEY_KP_5: "5",
            Gdk.KEY_KP_6: "6",
            Gdk.KEY_KP_7: "7",
            Gdk.KEY_KP_8: "8",
            Gdk.KEY_KP_9: "9",
        }
        if keyval in rakam_map:
            self._rakam_ekle(rakam_map[keyval])
            return True

        if keyval == Gdk.KEY_BackSpace:
            self._on_sil_son_clicked()
            return True

        if keyval == Gdk.KEY_Escape:
            self._on_sil_tum_clicked()
            return True

        return False

    def _on_girdi_changed(self, entry: Gtk.Entry) -> None:
        metin = entry.get_text()
        sadece_rakam = "".join(ch for ch in metin if ch.isdigit())[:2]
        if metin != sadece_rakam:
            entry.set_text(sadece_rakam)
            entry.set_position(-1)

    def _rakam_ekle(self, rakam: str) -> None:
        mevcut = self.tbox_sonuc_girdi.get_text()
        if len(mevcut) < 2:
            self.tbox_sonuc_girdi.set_text(mevcut + rakam)
            self.tbox_sonuc_girdi.set_position(-1)

    def _on_rakam_btn_clicked(self, _btn: Gtk.Button, rakam: str) -> None:
        self._rakam_ekle(rakam)

    def _on_sil_tum_clicked(self, *_args) -> None:
        self.tbox_sonuc_girdi.set_text("")

    def _on_sil_son_clicked(self, *_args) -> None:
        mevcut = self.tbox_sonuc_girdi.get_text()
        if mevcut:
            self.tbox_sonuc_girdi.set_text(mevcut[:-1])
            self.tbox_sonuc_girdi.set_position(-1)

    def _yanlislar_listesini_temizle(self) -> None:
        self.yanlislar_listesi_verisi.clear()
        while True:
            satir = self.list_yanlislar.get_row_at_index(0)
            if satir is None:
                break
            self.list_yanlislar.remove(satir)

    def _yanlislara_ekle(self, yanlis_ifade: str) -> None:
        self.yanlislar_listesi_verisi.append(yanlis_ifade)
        lbl = Gtk.Label(label=yanlis_ifade)
        lbl.set_xalign(0.0)
        lbl.add_css_class("wrong-list-item")
        self.list_yanlislar.append(lbl)

    def _on_kontrol_clicked(self, *_args) -> None:
        if self.cevaplanan_soru_sayisi >= self.toplam_soru_sayisi:
            mesaj_goster(self, "Tüm Sorular Soruldu!", "BİTTİ", "info")
            return

        sonuc_girdi = self.tbox_sonuc_girdi.get_text().strip()
        if not sonuc_girdi:
            mesaj_goster(self, "Sonuç Girin!", "UYARI", "warning")
            return

        carpim_int = int(self.sol_carpan) * int(self.sag_carpan)
        self.carpim = str(carpim_int)

        if carpim_int == int(sonuc_girdi):
            self._sonuc_yazdir("doğru")
            self.dogru_sayisi += 1
            self.pctr_tepki_yuz.set_filename(self._resim_basarili)
            self.ses_oynatici.dogru_cal()
        else:
            self._sonuc_yazdir("yanlış")
            self.yanlis_sayisi += 1
            self.pctr_tepki_yuz.set_filename(self._resim_basarisiz)
            self.ses_oynatici.yanlis_cal()
            yanlis_yapilan_soru = (
                f"{self.sol_carpan}x{self.sag_carpan}={sonuc_girdi}"
            )
            self._yanlislara_ekle(yanlis_yapilan_soru)

        self._yazdir_dogru_sayisi_yanlis_sayisi(
            self.dogru_sayisi, self.yanlis_sayisi
        )
        self.cevaplanan_soru_sayisi += 1
        self._yazdir_tum_soru_cevaplanan_soru(
            self.toplam_soru_sayisi, self.cevaplanan_soru_sayisi
        )
        self._yazdir_basari_yuzdesi(self.dogru_sayisi, self.toplam_soru_sayisi)
        self.tbox_sonuc_girdi.set_text("")

        if self.sorular:
            self._soru_olustur()
        else:
            mesaj_goster(self, "Tüm Sorular Soruldu!", "BİTTİ", "info")

    def _on_yanlis_kayit_clicked(self, _btn: Gtk.Button) -> None:
        if self.tur_modu == "ogrenci":
            if self.cevaplanan_soru_sayisi == self.toplam_soru_sayisi:
                yanlislar_metin = self._yanlislar_str_olustur(
                    self.yanlislar_listesi_verisi
                )
                ogrenci_no = self.secili_ogrenci_no or OgrenciVeriTabani.ogrenci_ad_soyada_gore_no_al(
                    self.label_ad_soyad.get_text()
                )
                kaydedildi = OgrenciVeriTabani.yanlis_cevaplari_kaydet(
                    ogrenci_no, yanlislar_metin
                )
                if kaydedildi:
                    mesaj_goster(
                        self, "Yanlışlar başarıyla kaydedildi.", "BİLGİ", "info"
                    )
                else:
                    mesaj_goster(
                        self, "Yanlışlar KAYDEDİLEMEDİ (öğrenci bulunamadı).", "HATA", "warning"
                    )
            else:
                mesaj_goster(
                    self,
                    "Tur bitmeden yanlışlar kaydedilemez!",
                    "UYARI",
                    "warning",
                )
        else:
            mesaj_goster(
                self,
                "Serbest turda öğrenci yanlışları kaydedilemez!",
                "UYARI",
                "warning",
            )

    def _on_yeni_tur_baslat_clicked(self, *_args) -> None:
        menubar_popdown(self.menubar)

        def _tur_ayarlandi(form_tur: FormTurAyarlaWindow) -> None:
            if form_tur.kullanici_kapatma:
                mesaj_goster(
                    self, "Yeni Tur BAŞLATILMADI!", "UYARI", "warning"
                )
                return

            if form_tur.mod_secimi == "serbest":
                self.tur_modu = "serbest"
                self.label_ad_soyad.set_text("Serbest Tur")
                self._seri_baslat_carpan_liste(form_tur.carpan_listesi)
            else:
                self.tur_modu = "ogrenci"
                secilen_isim = form_tur.secilen_ogrenci or ""
                self.secili_ogrenci_no = getattr(form_tur, "secilen_ogrenci_no", 0) or 0
                self.label_ad_soyad.set_text(secilen_isim)
                if form_tur.sadece_yanlislar_mi:
                    self._seri_baslat_yanlislar(
                        form_tur.ogrenci_yanlislari or ""
                    )
                else:
                    self._seri_baslat_carpan_liste(form_tur.carpan_listesi)

        def _ac() -> bool:
            pencere = FormTurAyarlaWindow(parent=self, on_complete=_tur_ayarlandi)
            pencere.present()
            return False

        GLib.idle_add(_ac)

    def _on_sinif_listesi_clicked(self, *_args) -> None:
        menubar_popdown(self.menubar)

        def _ac() -> bool:
            pencere = FormSinifListesiWindow(parent=self)
            pencere.present()
            return False

        GLib.idle_add(_ac)

    def _on_ogrenci_durum_clicked(self, *_args) -> None:
        menubar_popdown(self.menubar)

        def _ac() -> bool:
            pencere = FormOgrenciDurumWindow(parent=self)
            pencere.present()
            return False

        GLib.idle_add(_ac)

    def _seri_baslat_carpan_liste(self, carpan_liste: List[int]) -> None:
        carpanlar_str_liste = self._carpanlarin_str_listesi_al(carpan_liste)
        self.sorular = self._soru_listesi_olustur_carpan_liste(carpan_liste)
        self._yanlislar_listesini_temizle()
        self.toplam_soru_sayisi = len(carpan_liste) * 9
        self._soru_bilgi_etiketleri_duzenle(self.toplam_soru_sayisi)
        self._soru_olustur()
        mesaj_goster(
            self,
            f"Yeni soru serisi oluşturuldu\nSorulacak Çarpanlar -> {carpanlar_str_liste}",
            "BİLGİ",
            "info",
        )

    def _seri_baslat_yanlislar(self, yanlislar: str) -> None:
        self.sorular = self._soru_listesi_olustur_yanlislar(yanlislar)
        sorulacak_metin = ", ".join(self.sorular)
        self._yanlislar_listesini_temizle()
        self.toplam_soru_sayisi = len(self.sorular)
        self._soru_bilgi_etiketleri_duzenle(self.toplam_soru_sayisi)
        self._soru_olustur()
        mesaj_goster(
            self,
            f"Yeni soru turu oluşturuldu\nSorulacak Yanlışlar -> {sorulacak_metin}",
            "BİLGİ",
            "info",
        )

    @staticmethod
    def _carpanlarin_str_listesi_al(carpan_liste: List[int]) -> str:
        parcalar: List[str] = []
        for carpan in carpan_liste:
            if carpan in (1, 2, 3, 4, 5, 7, 8):
                parcalar.append(f"{carpan}'ler")
            elif carpan in (0, 6, 9):
                parcalar.append(f"{carpan}'lar")
        return " ,".join(parcalar)

    def _soru_bilgi_etiketleri_duzenle(self, toplam_soru_sayisi: int) -> None:
        self.cevaplanan_soru_sayisi = 0
        self.dogru_sayisi = 0
        self.yanlis_sayisi = 0
        self.basari_yuzdesi = 0
        self._yazdir_tum_soru_cevaplanan_soru(
            toplam_soru_sayisi, self.cevaplanan_soru_sayisi
        )
        self._yazdir_dogru_sayisi_yanlis_sayisi(
            self.dogru_sayisi, self.yanlis_sayisi
        )
        self._yazdir_basari_yuzdesi(self.dogru_sayisi, toplam_soru_sayisi)

    def _soru_olustur(self) -> None:
        if not self.sorular:
            return
        rastgele_soru = self._rastgele_soru_getir(self.sorular)
        temiz_soru = rastgele_soru.split("=")[0].strip()
        parcalar = temiz_soru.split("x")
        self.sol_carpan = parcalar[0]
        self.sag_carpan = parcalar[1]
        self.label_sol_carpan.set_text(self.sol_carpan)
        self.label_sag_carpan.set_text(self.sag_carpan)

    @staticmethod
    def _rastgele_soru_getir(sorular: List[str]) -> str:
        random_index = random.randrange(len(sorular))
        return sorular.pop(random_index)

    def _sonuc_yazdir(self, sonuc: str) -> None:
        self.label_dogru_yanlis.remove_css_class("feedback-correct")
        self.label_dogru_yanlis.remove_css_class("feedback-wrong")

        if sonuc == "doğru":
            self.label_dogru_yanlis.add_css_class("feedback-correct")
            self.label_dogru_yanlis.set_text("DOĞRU")
        else:
            self.label_dogru_yanlis.add_css_class("feedback-wrong")
            self.label_dogru_yanlis.set_text(
                f"YANLIŞ\n{self.sol_carpan}x{self.sag_carpan}={self.carpim}"
            )

        if self._timer_id is not None:
            GLib.source_remove(self._timer_id)
            self._timer_id = None

        self._timer_id = GLib.timeout_add(2000, self._timer_tick)

    def _timer_tick(self) -> bool:
        self.label_dogru_yanlis.set_text("")
        self.pctr_tepki_yuz.set_filename(self._resim_bekleme)
        self._timer_id = None
        return False

    @staticmethod
    def random_rakam_1den_9a() -> int:
        return random.randint(1, 9)

    @staticmethod
    def random_rakam_0dan_9a() -> int:
        return random.randint(0, 9)

    @staticmethod
    def _soru_listesi_olustur_carpan_liste(carpan_liste: List[int]) -> List[str]:
        sorular: List[str] = []
        for carpan in carpan_liste:
            for i in range(1, 10):
                sorular.append(f"{carpan}x{i}")
        return sorular

    @staticmethod
    def _soru_listesi_olustur_yanlislar(yanlislar: str) -> List[str]:
        return YanlislarListesiAyarla.stringden_liste_olustur(yanlislar, False)

    @staticmethod
    def _yanlislar_str_olustur(yanlis_listesi: List[str]) -> str:
        return YanlislarListesiAyarla.arrayden_string_olustur(yanlis_listesi)

    def _yazdir_tum_soru_cevaplanan_soru(
        self, toplam_soru_sayisi: int, cevaplanan_soru_sayisi: int
    ) -> None:
        self.label_toplam_soru_sayisi.set_text(str(toplam_soru_sayisi))
        self.label_cevaplanan_sayisi.set_text(str(cevaplanan_soru_sayisi))

    def _yazdir_dogru_sayisi_yanlis_sayisi(
        self, dogru_sayisi: int, yanlis_sayisi: int
    ) -> None:
        self.label_dogru_sayisi.set_text(str(dogru_sayisi))
        self.label_yanlis_sayisi.set_text(str(yanlis_sayisi))

    def _yazdir_basari_yuzdesi(
        self, dogru_sayisi: int, toplam_soru_sayisi: int
    ) -> None:
        if toplam_soru_sayisi > 0:
            self.basari_yuzdesi = (dogru_sayisi * 100) // toplam_soru_sayisi
        else:
            self.basari_yuzdesi = 0
        self.label_basari_yuzdesi.set_text(str(self.basari_yuzdesi))
