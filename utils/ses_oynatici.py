"""Pardus ETAP / Linux için WAV ses efektleri oynatıcı."""

import os
import shutil
import subprocess
from pathlib import Path

from utils.paths import get_resource_path


class SesOynatici:
    """Doğru ve yanlış cevap seslerini gecikmesiz oynatır."""

    def __init__(self) -> None:
        self.dogru_sesi_yolu = get_resource_path("dogruSesi.wav")
        self.yanlis_sesi_yolu = get_resource_path("yanlisSesi.wav")
        self._media_refs = []

    def dogru_cal(self) -> None:
        """Doğru cevap sesini oynatır."""
        self._ses_cal(self.dogru_sesi_yolu)

    def yanlis_cal(self) -> None:
        """Yanlış cevap sesini oynatır."""
        self._ses_cal(self.yanlis_sesi_yolu)

    def _ses_cal(self, dosya_yolu: str) -> None:
        if not dosya_yolu or not Path(dosya_yolu).exists():
            return

        # 1. Öncelik: Linux/Pardus üzerinde paplay veya aplay ile arka planda oynat
        for cmd in ("paplay", "aplay", "pw-play"):
            bin_path = shutil.which(cmd)
            if bin_path:
                try:
                    subprocess.Popen(
                        [bin_path, dosya_yolu],
                        stdout=subprocess.DEVNULL,
                        stderr=subprocess.DEVNULL,
                    )
                    return
                except Exception:
                    pass

        # 2. Yedek: GTK4 MediaFile (GStreamer backend)
        try:
            import gi

            gi.require_version("Gtk", "4.0")
            from gi.repository import Gtk

            media = Gtk.MediaFile.new_for_filename(dosya_yolu)
            media.set_volume(1.0)
            # Referansı koru ki çalarken GC tarafından silinmesin
            self._media_refs = [m for m in self._media_refs if m.get_playing()]
            self._media_refs.append(media)
            media.play()
        except Exception:
            pass
