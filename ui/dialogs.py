"""Pardus ETAP uyumlu GTK4 modal mesaj diyaloğu, pencere ortalama ve dropdown yardımcıları."""

import ctypes
from typing import Callable, Optional
import warnings
import gi

gi.require_version("Gtk", "4.0")
from gi.repository import Gdk, GLib, Gtk


def pencereyi_ortala(
    window: Gtk.Window,
    genislik: int = 0,
    yukseklik: int = 0,
) -> None:
    """
    Verilen Gtk.Window penceresini aktif (fare imlecinin bulunduğu veya birincil)
    ekranın tam ortasına konumlandırır.
    """

    def _x11_ortala() -> bool:
        try:
            with warnings.catch_warnings():
                warnings.simplefilter("ignore", DeprecationWarning)
                surface = window.get_surface()
                if surface is None or not hasattr(surface, "get_xid"):
                    return False
                xid = surface.get_xid()

            if not xid:
                return False

            libX11 = ctypes.cdll.LoadLibrary("libX11.so.6")
            libX11.XOpenDisplay.restype = ctypes.c_void_p
            libX11.XDefaultRootWindow.argtypes = [ctypes.c_void_p]
            libX11.XDefaultRootWindow.restype = ctypes.c_ulong
            libX11.XQueryPointer.argtypes = [
                ctypes.c_void_p,
                ctypes.c_ulong,
                ctypes.POINTER(ctypes.c_ulong),
                ctypes.POINTER(ctypes.c_ulong),
                ctypes.POINTER(ctypes.c_int),
                ctypes.POINTER(ctypes.c_int),
                ctypes.POINTER(ctypes.c_int),
                ctypes.POINTER(ctypes.c_int),
                ctypes.POINTER(ctypes.c_uint),
            ]
            libX11.XMoveWindow.argtypes = [
                ctypes.c_void_p,
                ctypes.c_ulong,
                ctypes.c_int,
                ctypes.c_int,
            ]
            libX11.XFlush.argtypes = [ctypes.c_void_p]
            libX11.XCloseDisplay.argtypes = [ctypes.c_void_p]

            dpy = libX11.XOpenDisplay(None)
            if not dpy:
                return False

            try:
                root = libX11.XDefaultRootWindow(dpy)
                root_ret = ctypes.c_ulong()
                child_ret = ctypes.c_ulong()
                rx, ry = ctypes.c_int(0), ctypes.c_int(0)
                wx, wy = ctypes.c_int(0), ctypes.c_int(0)
                mask = ctypes.c_uint(0)
                libX11.XQueryPointer(
                    dpy,
                    root,
                    ctypes.byref(root_ret),
                    ctypes.byref(child_ret),
                    ctypes.byref(rx),
                    ctypes.byref(ry),
                    ctypes.byref(wx),
                    ctypes.byref(wy),
                    ctypes.byref(mask),
                )
                pointer_x, pointer_y = rx.value, ry.value

                display = Gdk.Display.get_default()
                mon_x, mon_y, mon_w, mon_h = 0, 0, 1920, 1080
                if display is not None:
                    monitors = display.get_monitors()
                    n_mons = monitors.get_n_items()
                    chosen_geom = None
                    for i in range(n_mons):
                        m = monitors.get_item(i)
                        g = m.get_geometry()
                        if (
                            g.x <= pointer_x < g.x + g.width
                            and g.y <= pointer_y < g.y + g.height
                        ):
                            chosen_geom = g
                            break
                    if chosen_geom is None and n_mons > 0:
                        chosen_geom = monitors.get_item(0).get_geometry()
                    if chosen_geom is not None:
                        mon_x = chosen_geom.x
                        mon_y = chosen_geom.y
                        mon_w = chosen_geom.width
                        mon_h = chosen_geom.height

                w = window.get_width() or genislik or window.get_default_size()[0] or 450
                h = window.get_height() or yukseklik or window.get_default_size()[1] or 300

                hedef_x = mon_x + max(0, (mon_w - w) // 2)
                hedef_y = mon_y + max(0, (mon_h - h) // 2)

                libX11.XMoveWindow(dpy, xid, hedef_x, hedef_y)
                libX11.XFlush(dpy)
            finally:
                libX11.XCloseDisplay(dpy)
        except Exception:
            pass
        return False

    def _on_map(*_args) -> None:
        GLib.idle_add(_x11_ortala)
        GLib.timeout_add(40, _x11_ortala)

    window.connect("map", _on_map)
    if window.get_mapped():
        _on_map()


def dropdown_otomatik_kapat(dropdown: Gtk.DropDown) -> None:
    """
    Gtk.DropDown içindeki bir seçenek tıklandığında/seçildiğinde açılır
    menünün (Popover) anında kapanmasını garanti eder.
    """
    toggle_btn = dropdown.get_first_child()
    popover = dropdown.get_last_child()
    if not isinstance(popover, Gtk.Popover):
        return

    popover.set_autohide(True)

    def _kapat() -> bool:
        if popover.get_visible():
            popover.popdown()
        if isinstance(toggle_btn, Gtk.ToggleButton) and toggle_btn.get_active():
            toggle_btn.set_active(False)
        return False

    def _hemen_ve_idle_kapat(*_a) -> None:
        _kapat()
        GLib.idle_add(_kapat)

    dropdown.connect("notify::selected", _hemen_ve_idle_kapat)

    # Popover içindeki ListView tıklamalarını yakala
    try:
        box = popover.get_child()
        sw = box.get_last_child() if box is not None else None
        lv = sw.get_child() if isinstance(sw, Gtk.ScrolledWindow) else None
        if isinstance(lv, Gtk.ListView):
            sel_model = lv.get_model()

            def _sec_ve_kapat() -> bool:
                if isinstance(sel_model, Gtk.SingleSelection):
                    idx = sel_model.get_selected()
                    if idx != Gtk.INVALID_LIST_POSITION and dropdown.get_selected() != idx:
                        dropdown.set_selected(idx)
                _kapat()
                return False

            lv.connect("activate", _hemen_ve_idle_kapat)

            click_ctrl = Gtk.GestureClick()
            click_ctrl.set_propagation_phase(Gtk.PropagationPhase.CAPTURE)
            click_ctrl.connect(
                "released", lambda *_a: GLib.idle_add(_sec_ve_kapat)
            )
            click_ctrl.connect(
                "pressed", lambda *_a: GLib.timeout_add(60, _sec_ve_kapat)
            )
            lv.add_controller(click_ctrl)
    except Exception:
        pass


def menubar_popdown(menubar: Gtk.PopoverMenuBar) -> None:
    """Üst menü çubuğundaki açık olan tüm Popover menülerini kapatır."""
    child = menubar.get_first_child()
    while child is not None:
        sub = child.get_first_child()
        while sub is not None:
            if isinstance(sub, Gtk.Popover) and sub.get_visible():
                sub.popdown()
            sub = sub.get_next_sibling()
        child = child.get_next_sibling()


def mesaj_goster(
    parent: Optional[Gtk.Window],
    mesaj: str,
    baslik: str = "BİLGİ",
    tip: str = "info",
    on_close: Optional[Callable[[], None]] = None,
) -> None:
    """
    Kullanıcıya bilgi, uyarı veya hata mesajı gösteren GTK4 modal pencere.
    """
    dialog = Gtk.Window(
        title=baslik,
        transient_for=parent,
        modal=True,
        resizable=False,
        default_width=380,
    )
    dialog.add_css_class("dialog-window")
    pencereyi_ortala(dialog, 380, 170)

    outer_box = Gtk.Box(orientation=Gtk.Orientation.VERTICAL, spacing=16)
    outer_box.set_margin_top(20)
    outer_box.set_margin_bottom(20)
    outer_box.set_margin_start(24)
    outer_box.set_margin_end(24)

    content_box = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL, spacing=14)
    content_box.set_valign(Gtk.Align.CENTER)

    icon_map = {
        "info": "dialog-information-symbolic",
        "warning": "dialog-warning-symbolic",
        "error": "dialog-error-symbolic",
    }
    icon_name = icon_map.get(tip, "dialog-information-symbolic")
    icon = Gtk.Image.new_from_icon_name(icon_name)
    icon.set_pixel_size(36)
    if tip == "error":
        icon.add_css_class("error-icon")
    elif tip == "warning":
        icon.add_css_class("warning-icon")
    else:
        icon.add_css_class("info-icon")

    lbl_mesaj = Gtk.Label(label=mesaj)
    lbl_mesaj.set_wrap(True)
    lbl_mesaj.set_max_width_chars(42)
    lbl_mesaj.set_xalign(0.0)
    lbl_mesaj.add_css_class("dialog-message")

    content_box.append(icon)
    content_box.append(lbl_mesaj)

    btn_box = Gtk.Box(orientation=Gtk.Orientation.HORIZONTAL, spacing=8)
    btn_box.set_halign(Gtk.Align.END)

    btn_tamam = Gtk.Button(label="Tamam")
    btn_tamam.add_css_class("btn-primary")
    btn_tamam.set_size_request(100, 38)

    called = {"done": False}

    def _finish(*_args) -> bool:
        if not called["done"]:
            called["done"] = True
            dialog.destroy()
            if on_close is not None:
                on_close()
        return False

    btn_tamam.connect("clicked", _finish)
    dialog.connect("close-request", _finish)

    btn_box.append(btn_tamam)
    outer_box.append(content_box)
    outer_box.append(btn_box)

    dialog.set_child(outer_box)
    dialog.set_default_widget(btn_tamam)
    dialog.present()
    btn_tamam.grab_focus()
