using System.Data;
using System.Data.SQLite;

namespace CarpimTablosuSorucu
{
    internal class OgrenciVeriTabani
    {
        private static string veritabaniDosyasi = "OgrenciVeriTabani.db";

        /// <summary>
        /// Veritabanı bağlantısını açar ve açılan bağlantıyı döndürür.
        /// </summary>
        /// <param name="baglanti">SQLiteConnection nesnesi</param>
        public static SQLiteConnection BaglantiAc()
        {
            SQLiteConnection baglanti = new SQLiteConnection("Data Source=" + veritabaniDosyasi);
            baglanti.Open();
            return baglanti;
        }


        /// <summary>
        /// Veritabanı bağlantısını kapatır.
        /// </summary>
        /// <param name="baglanti">SQLiteConnection nesnesi</param>
        public static void BaglantiKapat(SQLiteConnection baglanti)
        {
            if (baglanti != null)
            {
                if (baglanti.State == ConnectionState.Open)
                {
                    baglanti.Close();
                }
            }
        }

        /// <summary>
        /// Veritabanını oluşturur ve "OGRENCILER" tablosunu ekler.
        /// </summary>
        public static void VeritabaniOlustur()
        {
            using (SQLiteConnection baglanti = new SQLiteConnection("Data Source=" + veritabaniDosyasi))
            {
                baglanti.Open();

                string sqlKomut = @"
                    CREATE TABLE IF NOT EXISTS OGRENCILER (
                        OgrenciNo INTEGER PRIMARY KEY,
                        AdSoyad TEXT NOT NULL,
                        Yanlislar TEXT
                    );
                ";

                using (SQLiteCommand komut = new SQLiteCommand(sqlKomut, baglanti))
                {
                    komut.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
          /// Öğrenci ekler ve işlem sonucunu döner.
          /// </summary>
          /// <param name="adSoyad">Öğrenci adı ve soyadı</param>
          /// <returns>İşlem başarılı ise true, değilse false</returns>
        public static bool OgrenciEkle(int ogrenciNo, string adSoyad)
        {
            using (SQLiteConnection baglanti = new SQLiteConnection("Data Source=" + veritabaniDosyasi))
            {
                baglanti.Open();

                string sqlKomut = "INSERT INTO OGRENCILER (OgrenciNo, AdSoyad) VALUES (@ogrenciNo, @adSoyad)";

                using (SQLiteCommand komut = new SQLiteCommand(sqlKomut, baglanti))
                {
                    komut.Parameters.AddWithValue("@ogrenciNo", ogrenciNo);
                    komut.Parameters.AddWithValue("@adSoyad", adSoyad);
                    int etkilenenSatirSayisi = komut.ExecuteNonQuery();
                    return etkilenenSatirSayisi > 0; // Başarılı ise true, değilse false
                }
            }
        }

        /// <summary>
          /// Öğrenci siler ve işlem sonucunu döner.
          /// </summary>
          /// <param name="ogrenciNo">Öğrenci numarası</param>
          /// <returns>İşlem başarılı ise true, değilse false</returns>
        public static bool OgrenciSil(int ogrenciNo)
        {
            using (SQLiteConnection baglanti = new SQLiteConnection("Data Source=" + veritabaniDosyasi))
            {
                baglanti.Open();

                string sqlKomut = "DELETE FROM OGRENCILER WHERE OgrenciNo = @ogrenciNo";

                using (SQLiteCommand komut = new SQLiteCommand(sqlKomut, baglanti))
                {
                    komut.Parameters.AddWithValue("@ogrenciNo", ogrenciNo);
                    int etkilenenSatirSayisi = komut.ExecuteNonQuery();
                    return etkilenenSatirSayisi > 0; // Başarılı ise true, değilse false
                }
            }
        }

        /// <summary>
          /// Tüm öğrencileri numara ve ad soyada göre artan sırada döndürür.
          /// </summary>
          /// <returns>Öğrenci numarası ve ad soyadını içeren `KeyValuePair` listesidir.</returns>
        public static SQLiteDataAdapter OgrenciListesiAdapter(SQLiteConnection baglanti)
        {
            string komut = "SELECT OgrenciNo,AdSoyad FROM OGRENCILER ORDER BY ogrenciNo ASC";
            SQLiteDataAdapter adapter = new SQLiteDataAdapter(komut, baglanti);
            return adapter;
        }

        /// <summary>
        /// Tüm öğrenci isimlerini stirng dizi olarak döndürür.
        /// </summary>
        /// <returns>öğrenci isimlerini içeren string dizi</returns>
        public static string[] TumOgrenciIsimleriniGetir()
        {
            List<string> ogrenciIsimleri = new();

            using (SQLiteConnection baglanti = BaglantiAc())
            {
                string sqlSorgu = "SELECT AdSoyad FROM OGRENCILER";

                using (SQLiteCommand komut = new SQLiteCommand(sqlSorgu, baglanti))
                {
                    using (SQLiteDataReader okuyucu = komut.ExecuteReader())
                    {
                        while (okuyucu.Read())
                        {
                            string isim = okuyucu["AdSoyad"].ToString();
                            ogrenciIsimleri.Add(isim);
                        }
                    }
                }
            }

            return ogrenciIsimleri.ToArray();
        }

        /// <summary>
        /// Veritabanında kayıt olup olmadığını kontrol eder.
        /// </summary>
        /// <returns>Veritabanında kayıt yoksa true, en az bir kayıt varsa false</returns>
        public static bool VeriTabaniBosMu()
        {
            bool bosMu = true;

            using (SQLiteConnection baglanti = new SQLiteConnection("Data Source=" + veritabaniDosyasi))
            {
                baglanti.Open();

                string sqlKomut = "SELECT COUNT(*) FROM OGRENCILER";

                using (SQLiteCommand komut = new SQLiteCommand(sqlKomut, baglanti))
                {
                    var kayitSayisi = (long)komut.ExecuteScalar();

                    if (kayitSayisi > 0)
                    {
                        bosMu = false;
                    }
                }
            }

            return bosMu;

        }

        /// <summary>
            /// Belirtilen öğrenci numarasına ait yanlış cevapları string dize şeklinde döndürür.
            /// </summary>
            /// <param name="ogrenciNo">Öğrenci numarası</param>
            /// <returns>Yanlış cevaplar içeren string dize veya null (kayıt bulunmazsa)</returns>
        public static string YanlisCevaplariAl(int ogrenciNo)
        {
            string? yanlisCevaplar = null;

            using (SQLiteConnection baglanti = new SQLiteConnection("Data Source=" + veritabaniDosyasi))
            {
                baglanti.Open();

                string sqlKomut = @"
                SELECT Yanlislar 
                FROM OGRENCILER 
                WHERE OgrenciNo = @ogrenciNo
                ";

                using (SQLiteCommand komut = new SQLiteCommand(sqlKomut, baglanti))
                {
                    komut.Parameters.AddWithValue("@ogrenciNo", ogrenciNo);

                    using (SQLiteDataReader reader = komut.ExecuteReader())
                    {
                        if (reader.Read()) // Bir sonraki kayda geç ve okunup okunmadığını kontrol et
                        {
                            yanlisCevaplar = reader.IsDBNull(0) ? null : reader.GetString(0);
                        }
                    }
                }
            }

            return yanlisCevaplar;
        }

        /// <summary>
        /// Aldığı öğrenci no ile yeni yanlışlar stringini günceller. 
        /// </summary>
        /// <param name="ogrenciNo">güncellenecek öğrenci no</param>
        /// <param name="yanlislar">yeni-güncel yanlışlar</param>
        public static void YanlisCevaplariKaydet(int ogrenciNo, string yanlislar)
        {
            // Veritabanı bağlantısını aç
            using (SQLiteConnection baglanti = new SQLiteConnection("Data Source=" + veritabaniDosyasi))
            {
                baglanti.Open();

                // Veritabanına kaydetme işlemi
                string sqlKomut = @"
                        UPDATE OGRENCILER
                        SET Yanlislar = @yanlislar
                        WHERE OgrenciNo = @ogrenciNo
                        ";

                using (SQLiteCommand komut = new SQLiteCommand(sqlKomut, baglanti))
                {
                    komut.Parameters.AddWithValue("@ogrenciNo", ogrenciNo);
                    komut.Parameters.AddWithValue("@yanlislar", yanlislar);

                    komut.ExecuteNonQuery(); // Kaydet işlemini gerçekleştir
                }
            }
        }

        /// <summary>
          /// Veritabanında belirtilen öğrenci numaralı öğrenci olup olmadığını kontrol eder.
          /// </summary>
          /// <param name="ogrenciNo">Öğrenci numarası</param>
          /// <returns>Öğrenci var ise true, yok ise false</returns>
        public static bool OgrenciVarMi(int ogrenciNo)
        {
            using (SQLiteConnection baglanti = new SQLiteConnection("Data Source=" + veritabaniDosyasi))
            {
                baglanti.Open();

                string sqlKomut = "SELECT COUNT(*) FROM OGRENCILER WHERE OgrenciNo = @ogrenciNo";

                using (SQLiteCommand komut = new SQLiteCommand(sqlKomut, baglanti))
                {
                    komut.Parameters.AddWithValue("@ogrenciNo", ogrenciNo);

                    using (SQLiteDataReader reader = komut.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return reader.GetInt32(0) > 0; // 0'dan büyükse var
                        }
                        else
                        {
                            return false; // Kayıt bulunamadı
                        }
                    }
                }
            }
        }

        /// <summary>
              /// Belirtilen ad soyada ait öğrenci numarasını döndürür.
              /// </summary>
              /// <param name="adSoyad">Öğrenci ad soyadı</param>
              /// <returns>Öğrenci numarası (int) veya 0 (kayıt bulunmazsa)</returns>
        public static int OgrenciAdSoyadaGoreNoAl(string adSoyad)
        {
            int ogrenciNo = 0;

            using (SQLiteConnection baglanti = new SQLiteConnection("Data Source=" + veritabaniDosyasi))
            {
                baglanti.Open();

                string sqlKomut = @"
                    SELECT OgrenciNo
                    FROM OGRENCILER
                    WHERE AdSoyad = @adSoyad
                    ";

                using (SQLiteCommand komut = new SQLiteCommand(sqlKomut, baglanti))
                {
                    komut.Parameters.AddWithValue("@adSoyad", adSoyad);

                    using (SQLiteDataReader reader = komut.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            ogrenciNo = reader.GetInt32(0);
                        }
                    }
                }
            }

            return ogrenciNo;
        }

    }
}
