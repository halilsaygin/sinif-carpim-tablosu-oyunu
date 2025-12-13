namespace CarpimTablosuSorucu
{
    internal class YanlislarListesiAyarla
    {
        // yanlışların listesini alır ve birleşik string oluşturur.
        public static string ArraydenStringOlustur(string[] yanlisListesi)
        {
            string yanlislarMetin = "";
            foreach (string yanlis in yanlisListesi)
            {
                if (yanlis.Equals(yanlisListesi[0]))
                {
                    yanlislarMetin += yanlis;
                }
                else
                {
                    yanlislarMetin += "," + yanlis;
                }
            }
            return yanlislarMetin;
        }

        //Aldığı yanlışlara göre soru listesi oluşturur.
        public static List<string> StringdenListeOlustur(string yanlislar,bool sonucDahil)
        {
            // Soruları saklamak için bir liste oluştur
            List<string> sorular = new List<string>();

            string[] yanlisListesi = yanlislar.Split(",");// virgülden ayır ve array ata.

            if (sonucDahil )
            {
                foreach (string yanlis in yanlisListesi)
                {
                    sorular.Add(yanlis);
                }
            }
            else
            {
                foreach (string yanlis in yanlisListesi)
                {
                    if (yanlis.Contains("G"))
                    {
                        sorular.Add(yanlis[..3]);
                    }
                    else
                    {
                        sorular.Add(yanlis);
                    }
                }
            }
            
            

            // Oluşturulan soru listesini döndür
            return sorular;
        }

        //öğretmen tarafından girilen yanlışlar için listeden string oluşturur.
        // {8x9,7x9,7x9=56,6x7=45} -> "8x9=G,7x9=G,7x9=56,6x7=45"
        public static string OgretmenGirdisi_ArraydenStrOlustur(string[] yanlisListesi)
        {
            return string.Join(",", yanlisListesi.Select(yanlis => yanlis.Length == 3 ? $"{yanlis}=G" : yanlis));
        }

        /// <summary>
        /// Alınan Stringi String Array çevirir
        /// </summary>
        /// <param name="yanlisStr">(,) den ayrılacak str</param>
        /// <returns>(,) den ayrılmış string array</returns>
        public static string[] StringdenArrayOlustur(string yanlisStr)
        {
            return yanlisStr == "" ? new string[0] : yanlisStr.Split(",");
        }

        // Alınan string arrayi hashset ekler ve döndürür.
        public static HashSet<string> ArraydenHashSetOlustur(string[] yanlisStr)
        {
            HashSet<string> set_yanlislar = new HashSet<string>();
            foreach (string str in yanlisStr)
            {
                set_yanlislar.Add(str);
            }
            return set_yanlislar;
        }

        //Alinan iki string arrayi bir hashsette birleştirir ve hashseti döner
        public static HashSet<string> ArrayleriHashSetteBirlestir(string[] yanlislarOnceki, string[] yanlislarEklenen)
        {
            HashSet<string> set_yanlislarToplam = new HashSet<string>();

            // Add all strings from the first array
            foreach (string str in yanlislarOnceki)
            {
                set_yanlislarToplam.Add(str);
            }

            // Add strings from the second array, but only if they're not a substring of an existing string
            foreach (string str in yanlislarEklenen)
            {
                bool isSubstring = false;
                foreach (string existingStr in set_yanlislarToplam)
                {
                    if (str.Contains("G") && existingStr.Contains(str[..3]))
                    {
                        isSubstring = true;
                        break;
                    }
                }
                if (!isSubstring)
                {
                    set_yanlislarToplam.Add(str);
                }
            }

            return set_yanlislarToplam;
        }

    }

}

