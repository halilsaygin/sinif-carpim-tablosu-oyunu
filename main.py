#!/usr/bin/env python3
"""
Sınıf Çarpım Tablosu Oyunu - Pardus ETAP (PyGTK4) Ana Giriş Noktası
"""

import os
import sys
from pathlib import Path

# Pencerenin ekran ortasında açılması ve açılır menülerin (Popover/DropDown)
# WSLg ve masaüstü ortamlarında sorunsuz çalışması için X11 backend tercih edilir.
if "GDK_BACKEND" not in os.environ and os.environ.get("DISPLAY"):
    os.environ["GDK_BACKEND"] = "x11"

import gi

gi.require_version("Gtk", "4.0")
gi.require_version("Gdk", "4.0")
from gi.repository import Gdk, Gio, GLib, Gtk

from ui.form_ana import FormAnaWindow
from utils.paths import APP_TITLE, get_base_dir


class SinifCarpimTablosuApp(Gtk.Application):
    """Pardus ETAP uyumlu PyGTK4 uygulaması."""

    def __init__(self) -> None:
        super().__init__(
            application_id="com.halilsaygin.sinif_carpim_tablosu_oyunu",
            flags=Gio.ApplicationFlags.DEFAULT_FLAGS,
        )
        GLib.set_application_name(APP_TITLE)
        self._window = None

    def do_startup(self) -> None:
        Gtk.Application.do_startup(self)
        self._stilleri_yukle()

    def _stilleri_yukle(self) -> None:
        css_path = Path(get_base_dir()) / "ui" / "style.css"
        if css_path.exists():
            css_provider = Gtk.CssProvider()
            css_provider.load_from_path(str(css_path))
            display = Gdk.Display.get_default()
            if display is not None:
                Gtk.StyleContext.add_provider_for_display(
                    display,
                    css_provider,
                    Gtk.STYLE_PROVIDER_PRIORITY_APPLICATION,
                )

    def do_activate(self) -> None:
        if self._window is None:
            self._window = FormAnaWindow(self)
        self._window.present()


def main() -> int:
    app = SinifCarpimTablosuApp()
    return app.run(sys.argv)


if __name__ == "__main__":
    sys.exit(main())
