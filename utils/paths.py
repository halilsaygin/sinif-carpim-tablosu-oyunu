"""Uygulama kaynakları ve kullanıcı veritabanı için dosya yolu yardımcıları."""

import os
from pathlib import Path


APP_NAME = "sinif-carpim-tablosu-oyunu"
APP_TITLE = "Sınıf Çarpım Tablosu Oyunu"


def get_base_dir() -> Path:
    """Proje kök dizinini (veya kurulu olduğu /usr/share/... dizinini) döndürür."""
    return Path(__file__).resolve().parent.parent


def get_resource_path(filename: str) -> str:
    """Resources klasörü içindeki bir dosyanın tam yolunu döndürür."""
    base_dir = get_base_dir()
    candidates = [
        base_dir / "Resources" / filename,
        Path("/usr/share") / APP_NAME / "Resources" / filename,
    ]
    for candidate in candidates:
        if candidate.exists():
            return str(candidate)
    return str(base_dir / "Resources" / filename)


def get_database_path() -> str:
    """
    Kullanıcı veritabanı dosyasının (OgrenciVeriTabani.db) tam yolunu döndürür.
    Pardus/Linux ve paket kurulumlarında yazma izni sorunlarını önlemek için
    XDG_DATA_HOME (~/.local/share/sinif-carpim-tablosu-oyunu) altında saklanır.
    """
    xdg_data_home = os.environ.get("XDG_DATA_HOME")
    if xdg_data_home:
        data_dir = Path(xdg_data_home) / APP_NAME
    elif os.name == "nt":
        appdata = os.environ.get("APPDATA", str(Path.home()))
        data_dir = Path(appdata) / APP_NAME
    else:
        data_dir = Path.home() / ".local" / "share" / APP_NAME

    data_dir.mkdir(parents=True, exist_ok=True)
    return str(data_dir / "OgrenciVeriTabani.db")
