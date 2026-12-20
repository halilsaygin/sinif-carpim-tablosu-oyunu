"""SQLite öğrenci veritabanı işlemleri (OgrenciVeriTabani)."""

import sqlite3
from typing import List, Optional, Tuple

from utils.paths import get_database_path


class OgrenciVeriTabani:
    """
    Orijinal C# OgrenciVeriTabani sınıfının tüm metotlarını ve SQL şemasını korur.
    Tablo: OGRENCILER (OgrenciNo INTEGER PRIMARY KEY, AdSoyad TEXT NOT NULL, Yanlislar TEXT)
    """

    @staticmethod
    def _baglanti_al() -> sqlite3.Connection:
        db_path = get_database_path()
        return sqlite3.connect(db_path)

    @classmethod
    def veritabani_olustur(cls) -> None:
        """Veritabanını oluşturur ve 'OGRENCILER' tablosunu ekler."""
        with cls._baglanti_al() as baglanti:
            baglanti.execute(
                """
                CREATE TABLE IF NOT EXISTS OGRENCILER (
                    OgrenciNo INTEGER PRIMARY KEY,
                    AdSoyad TEXT NOT NULL,
                    Yanlislar TEXT
                );
                """
            )
            baglanti.commit()

    @classmethod
    def ogrenci_ekle(cls, ogrenci_no: int, ad_soyad: str) -> bool:
        """Öğrenci ekler ve işlem sonucunu döner.

        Doğrulama: ad soyad boş olamaz, baş/son boşluklar temizlenir,
        en fazla 60 karakter; numara pozitif tam sayı olmalı.
        """
        ad_soyad = " ".join(str(ad_soyad or "").split())
        if not ad_soyad or len(ad_soyad) > 60:
            return False
        if isinstance(ogrenci_no, bool) or not isinstance(ogrenci_no, int) or ogrenci_no <= 0:
            return False
        cls.veritabani_olustur()
        try:
            with cls._baglanti_al() as baglanti:
                imlec = baglanti.execute(
                    "INSERT INTO OGRENCILER (OgrenciNo, AdSoyad) VALUES (?, ?)",
                    (ogrenci_no, ad_soyad),
                )
                baglanti.commit()
                return imlec.rowcount > 0
        except sqlite3.Error:
            return False

    @classmethod
    def ogrenci_sil(cls, ogrenci_no: int) -> bool:
        """Öğrenci siler ve işlem sonucunu döner."""
        cls.veritabani_olustur()
        try:
            with cls._baglanti_al() as baglanti:
                imlec = baglanti.execute(
                    "DELETE FROM OGRENCILER WHERE OgrenciNo = ?",
                    (ogrenci_no,),
                )
                baglanti.commit()
                return imlec.rowcount > 0
        except sqlite3.Error:
            return False

    @classmethod
    def tum_ogrencileri_getir(cls) -> List[Tuple[int, str]]:
        """Tüm öğrencileri numara ve ad soyada göre artan sırada döndürür."""
        cls.veritabani_olustur()
        with cls._baglanti_al() as baglanti:
            imlec = baglanti.execute(
                "SELECT OgrenciNo, AdSoyad FROM OGRENCILER ORDER BY OgrenciNo ASC"
            )
            return [( int(row[0]), str(row[1]) ) for row in imlec.fetchall()]

    @classmethod
    def tum_ogrenci_isimlerini_getir(cls) -> List[str]:
        """Tüm öğrenci isimlerini liste olarak döndürür."""
        cls.veritabani_olustur()
        with cls._baglanti_al() as baglanti:
            imlec = baglanti.execute(
                "SELECT AdSoyad FROM OGRENCILER ORDER BY OgrenciNo ASC"
            )
            return [str(row[0]) for row in imlec.fetchall()]

    @classmethod
    def veritabani_bos_mu(cls) -> bool:
        """Veritabanında kayıt olup olmadığını kontrol eder."""
        cls.veritabani_olustur()
        with cls._baglanti_al() as baglanti:
            imlec = baglanti.execute("SELECT COUNT(*) FROM OGRENCILER")
            row = imlec.fetchone()
            kayit_sayisi = int(row[0]) if row else 0
            return kayit_sayisi == 0

    @classmethod
    def yanlis_cevaplari_al(cls, ogrenci_no: int) -> Optional[str]:
        """Belirtilen öğrenci numarasına ait yanlış cevapları döndürür."""
        cls.veritabani_olustur()
        with cls._baglanti_al() as baglanti:
            imlec = baglanti.execute(
                "SELECT Yanlislar FROM OGRENCILER WHERE OgrenciNo = ?",
                (ogrenci_no,),
            )
            row = imlec.fetchone()
            if row is not None and row[0] is not None:
                return str(row[0])
            return None

    @classmethod
    def yanlis_cevaplari_kaydet(cls, ogrenci_no: int, yanlislar: str) -> bool:
        """Aldığı öğrenci no ile yeni yanlışlar metnini günceller.

        Kayıt bulunamazsa False döner (sessizce yutmaz).
        """
        cls.veritabani_olustur()
        with cls._baglanti_al() as baglanti:
            imlec = baglanti.execute(
                "UPDATE OGRENCILER SET Yanlislar = ? WHERE OgrenciNo = ?",
                (yanlislar, ogrenci_no),
            )
            baglanti.commit()
            return imlec.rowcount > 0

    @classmethod
    def ogrenci_var_mi(cls, ogrenci_no: int) -> bool:
        """Veritabanında belirtilen öğrenci numaralı öğrenci olup olmadığını kontrol eder."""
        cls.veritabani_olustur()
        with cls._baglanti_al() as baglanti:
            imlec = baglanti.execute(
                "SELECT COUNT(*) FROM OGRENCILER WHERE OgrenciNo = ?",
                (ogrenci_no,),
            )
            row = imlec.fetchone()
            return bool(row and int(row[0]) > 0)

    @classmethod
    def ogrenci_ad_soyada_gore_no_al(cls, ad_soyad: str) -> int:
        """Belirtilen ad soyada ait öğrenci numarasını döndürür (bulunamazsa 0)."""
        cls.veritabani_olustur()
        with cls._baglanti_al() as baglanti:
            imlec = baglanti.execute(
                "SELECT OgrenciNo FROM OGRENCILER WHERE AdSoyad = ?",
                (ad_soyad,),
            )
            row = imlec.fetchone()
            if row is not None and row[0] is not None:
                return int(row[0])
            return 0
