"""Özel çarpan seçimi penceresi (Carpan_Listesi_Ayarla)."""

from typing import Callable, Dict, List, Optional
import gi

gi.require_version("Gtk", "4.0")
from gi.repository import Gtk

from ui.dialogs import mesaj_goster, pencereyi_ortala


class CarpanListesiAyarlaWindow(Gtk.Window):
    """
    Orijinal Carpan_Listesi_Ayarla formunun PyGTK4 karşılığı.
    0'lar - 9'lar arası çarpanların işaretlenmesini sağlar.
    """

    SECENEKLER = [
        (0, "0'lar", 0, 0),
        (1, "1'ler", 1, 0),
        (2, "2'ler", 2, 0),
        (3, "3'ler", 0, 1),
        (4, "4'ler", 1, 1),
        (5, "5'ler", 2, 1),
        (6, "6'lar", 0, 2),
        (7, "7'ler", 1, 2),
        (8, "8'ler", 2, 2),
        (9, "9'lar", 0, 3),
    ]

    def __init__(
        self,
        parent: Optional[Gtk.Window] = None,
        on_complete: Optional[Callable[[List[int]], None]] = None,
    ) -> None:
        super().__init__(
            title="Çarpan Listesi Ayarla",
            transient_for=parent,
            modal=True,
            resizable=False,
            default_width=520,
            default_height=250,
        )
        self._on_complete = on_complete
        self._tamamlandi = False
        self.secilen_kutular: List[str] = []
        self.carpan_liste: List[int] = []
        self.kutular: Dict[int, Gtk.CheckButton] = {}

        ana_kutu = Gtk.Box(orientation=Gtk.Orientation.VERTICAL, spacing=16)
        ana_kutu.set_margin_top(18)
        ana_kutu.set_margin_bottom(18)
        ana_kutu.set_margin_start(22)
        ana_kutu.set_margin_end(22)

        lbl_baslik = Gtk.Label(label="Sorulmasını istediğiniz çarpanları işaretleyin")
        lbl_baslik.add_css_class("section-title")
        lbl_baslik.set_halign(Gtk.Align.START)
        ana_kutu.append(lbl_baslik)

        orta_kutu = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL, spacing=28)
        orta_kutu.set_valign(Gtk.Align.CENTER)

        panel_grid = Gtk.Grid(column_spacing=22, row_spacing=12)
        panel_grid.add_css_class("card-panel")

        for deger, etiket, sutun, satir in self.SECENEKLER:
            chk = Gtk.CheckButton(label=etiket)
            chk.add_css_class("check-option")
            self.kutular[deger] = chk
            panel_grid.attach(chk, sutun, satir, 1, 1)

        btn_tamam = Gtk.Button(label="Tamam")
        btn_tamam.add_css_class("btn-green")
        btn_tamam.set_size_request(130, 80)
        btn_tamam.set_valign(Gtk.Align.CENTER)
        btn_tamam.connect("clicked", self._on_tamam_clicked)

        orta_kutu.append(panel_grid)
        orta_kutu.append(btn_tamam)
        ana_kutu.append(orta_kutu)

        self.set_child(ana_kutu)
        pencereyi_ortala(self, 520, 250)
        self.connect("close-request", self._on_close_request)

    def _on_tamam_clicked(self, _btn: Gtk.Button) -> None:
        self.secilen_kutular.clear()
        secilen_sayilar: List[int] = []

        for deger in range(10):
            kutu = self.kutular[deger]
            if kutu.get_active():
                etiket = kutu.get_label() or f"{deger}"
                self.secilen_kutular.append(etiket)
                secilen_sayilar.append(int(etiket[0]))

        if not secilen_sayilar:
            mesaj_goster(self, "Hiçbir çarpan seçmediniz!", "UYARI", "warning")
            return

        self.carpan_liste = secilen_sayilar
        self._tamamlandi = True
        self.destroy()
        if self._on_complete is not None:
            self._on_complete(self.carpan_liste)

    def _on_close_request(self, *_args) -> bool:
        if not self._tamamlandi and self._on_complete is not None:
            self._tamamlandi = True
            self._on_complete([])
        return False
