"""Yanlış yapılan çarpım tablosu sorularını işleme ve birleştirme yardımcısı."""

from typing import List


class YanlislarListesiAyarla:
    """
    Orijinal C# YanlislarListesiAyarla sınıfının tüm iş mantığını korur.
    """

    @staticmethod
    def arrayden_string_olustur(yanlis_listesi: List[str]) -> str:
        """Yanlışların listesini alır ve virgülle ayrılmış birleşik string oluşturur."""
        temiz = [y.strip() for y in yanlis_listesi if y and y.strip()]
        return ",".join(temiz)

    @staticmethod
    def stringden_liste_olustur(yanlislar: str, sonuc_dahil: bool) -> List[str]:
        """Aldığı yanlışlar metnine göre soru listesi oluşturur."""
        if not yanlislar or not yanlislar.strip():
            return []

        sorular: List[str] = []
        yanlis_listesi = [y.strip() for y in yanlislar.split(",") if y.strip()]

        if sonuc_dahil:
            for yanlis in yanlis_listesi:
                sorular.append(yanlis)
        else:
            for yanlis in yanlis_listesi:
                if "G" in yanlis:
                    sorular.append(yanlis[:3])
                elif "=" in yanlis:
                    sorular.append(yanlis.split("=")[0].strip())
                else:
                    sorular.append(yanlis)

        return sorular

    @staticmethod
    def ogretmen_girdisi_arrayden_str_olustur(yanlis_listesi: List[str]) -> str:
        """
        Öğretmen tarafından girilen yanlışlar için listeden string oluşturur.
        Örn: ["8x9", "7x9", "7x9=56", "6x7=45"] -> "8x9=G,7x9=G,7x9=56,6x7=45"
        Format doğrulaması da yapar.
        """
        sonuc: List[str] = []
        for raw in yanlis_listesi:
            yanlis = raw.strip().replace("X", "x").replace("*", "x")
            if not yanlis:
                continue

            # Format kontrolü: "AxB" veya "AxB=C"
            if "=" in yanlis:
                parcalar = yanlis.split("=")
                if len(parcalar) != 2:
                    raise ValueError(f"Geçersiz format: '{raw}' (Örn: 7x8 veya 7x8=54)")
                islem, cevap = parcalar[0].strip(), parcalar[1].strip()
                if cevap != "G" and not cevap.isdigit():
                    raise ValueError(f"Geçersiz sonuç: '{raw}'")
            else:
                islem = yanlis
                cevap = "G"

            carpanlar = islem.split("x")
            if (
                len(carpanlar) != 2
                or not carpanlar[0].isdigit()
                or not carpanlar[1].isdigit()
                or len(carpanlar[0]) != 1
                or len(carpanlar[1]) != 1
            ):
                raise ValueError(
                    f"Geçersiz çarpım ifadesi: '{raw}' (Rakamlar 0-9 arası olmalı, örn: 7x8)"
                )

            norm_islem = f"{carpanlar[0]}x{carpanlar[1]}"
            sonuc.append(f"{norm_islem}={cevap}")

        if not sonuc:
            raise ValueError("Geçerli hiçbir yanlış ifade girilmedi.")

        return ",".join(sonuc)

    @staticmethod
    def stringden_array_olustur(yanlis_str: str) -> List[str]:
        """Alınan stringi virgüllerden ayırarak liste olarak döndürür."""
        if not yanlis_str or not yanlis_str.strip():
            return []
        return [y.strip() for y in yanlis_str.split(",") if y.strip()]

    @staticmethod
    def arrayden_hashset_olustur(yanlis_str_list: List[str]) -> List[str]:
        """Tekrarlayan öğeleri kaldırarak sırayı koruyan benzersiz liste döndürür."""
        gorulen = set()
        sonuc = []
        for item in yanlis_str_list:
            if item not in gorulen:
                gorulen.add(item)
                sonuc.append(item)
        return sonuc

    @staticmethod
    def arrayleri_hashsette_birlestir(
        yanlislar_onceki: List[str], yanlislar_eklenen: List[str]
    ) -> List[str]:
        """
        İki yanlış listesini birleştirir.
        Eğer eklenen yanlış 'AxB=G' formatındaysa ve mevcut listede zaten 'AxB'
        içeren bir kayıt varsa tekrar eklemez.
        """
        toplam: List[str] = []

        for s in yanlislar_onceki:
            if s and s not in toplam:
                toplam.append(s)

        for s in yanlislar_eklenen:
            if not s:
                continue
            is_substring = False
            for existing in toplam:
                if "G" in s and s[:3] in existing:
                    is_substring = True
                    break
            if not is_substring and s not in toplam:
                toplam.append(s)

        return toplam
