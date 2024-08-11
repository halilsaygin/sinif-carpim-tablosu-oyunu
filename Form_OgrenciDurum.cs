namespace CarpimTablosuSorucu
{
    public partial class Form_OgrenciDurum : Form
    {
        string[]? ogrenciAdlari;
        string? ogrenciYanlislari;
        int secilenOgrenciNo;
        bool ogrenciBelirliMi;

        public Form_OgrenciDurum()
        {
            InitializeComponent();
            ogrenciAdlari = null;
            ogrenciYanlislari = null;
            secilenOgrenciNo = 0;
            ogrenciBelirliMi = false;
            OgrenciAdSoyadComboDoldur();
        }

        /// <summary>
        /// Öğrenci ad soyad combobox isimlerini 
        /// veritabanından alır ve atar.
        /// </summary>
        private void OgrenciAdSoyadComboDoldur()
        {
            if (OgrenciVeriTabani.VeriTabaniBosMu()) { MessageBox.Show("Hiç Öğrenci Yok Önce Öğrenci Ekleyin.\nAçılacak pencereyi kapatın ve menü çubuğunda Sınıf > Sınıf Listesi yolunu takip edin", "UYARI"); return; }
            ogrenciAdlari = OgrenciVeriTabani.TumOgrenciIsimleriniGetir();
            cmbx_adSoyad.Items.Clear();
            cmbx_adSoyad.Items.AddRange(ogrenciAdlari);
        }


        /// <summary>
        /// seçilen öğrencinin yanlışlarını ve yanlışlarının çarpan  
        /// listelerini listboxlarda gösterir.
        /// </summary>
        private void btn_bilgiGetir_Click(object sender, EventArgs e)
        {
            string adSoyad = cmbx_adSoyad.SelectedItem?.ToString() ?? "";

            if (string.IsNullOrEmpty(adSoyad)) { MessageBox.Show("Öğrenci seçilmedi!", "UYARI"); return; }

            secilenOgrenciNo = OgrenciVeriTabani.OgrenciAdSoyadaGoreNoAl(adSoyad);

            if (secilenOgrenciNo == 0) { MessageBox.Show("Öğrenci numarası bulunumadı!", "UYARI"); return; }

            ogrenciYanlislari = OgrenciYanlislariGetir(secilenOgrenciNo);

            ogrenciBelirliMi = true;

            if (string.IsNullOrEmpty(ogrenciYanlislari)) { MessageBox.Show("Öğrencinin yanlışı yok!", "UYARI"); return; }

            ListBoxYanlislariGoster(ogrenciYanlislari);

            ListBoxYanlisCarpanLisleriGoster(ogrenciYanlislari);

        }

        /// <summary>
        /// Öğrenci yanlışlarını listbox içinde gösterir.
        /// </summary>
        /// <param name="ogrenciYanlislari"></param>
        private void ListBoxYanlislariGoster(string ogrenciYanlislari)
        {
            string[] yanlisListesi = ogrenciYanlislari.Split(",");
            listbx_yanlislar.Items.Clear();
            listbx_yanlislar.Items.AddRange(yanlisListesi.Select(yanlis => yanlis.Contains("G") ? yanlis.Substring(0, 3) : yanlis).ToArray());
        }

        /// <summary>
        /// Öğrenci yanlışları çarpan listelerini listbox içinde gösterir.
        /// </summary>
        /// <param name="ogrenciYanlislari"></param>
        private void ListBoxYanlisCarpanLisleriGoster(string ogrenciYanlislari)
        {
            string[] ogrenciYanlisCarpanListeleri = ogrenciYanlislariCarpanListesiGetir(ogrenciYanlislari);
            listbx_eksikCarpanlar.Items.Clear();
            listbx_eksikCarpanlar.Items.AddRange(ogrenciYanlisCarpanListeleri);

        }

        /// <summary>
        /// Öğrenci yanlışları stirngi alır ve yanlış çarpan listelerini döndürür. 
        /// </summary>
        /// <param name="ogrenciYanlislari"></param>
        /// <returns>öğrenci yanlışları carpan listeleri</returns>
        private string[] ogrenciYanlislariCarpanListesiGetir(string ogrenciYanlislari)
        {
            // Çarpanları içeren küme
            HashSet<string> carpanlarKumesi = new HashSet<string>();

            // Hata içeren çarpım işlemlerini virgüllerle ayır
            string[] islemler = ogrenciYanlislari.Split(',');

            foreach (string islem in islemler)
            {
                // Eşitlik işaretini ve sonucu atla
                string islemParcalari = islem.Split('=')[0];

                // Çarpanları ayır
                string[] carpanlar = islemParcalari.Split('x');

                // Her çarpanı kümeye ekle
                foreach (string carpan in carpanlar)
                {
                    switch (carpan)
                    {
                        case "1":
                        case "2":
                        case "3":
                        case "4":
                        case "5":
                        case "7":
                        case "8":
                            carpanlarKumesi.Add($"{carpan}'ler"); break;
                        case "6":
                        case "9":
                            carpanlarKumesi.Add($"{carpan}'lar"); break;
                    }
                }
            }

            // Kümeyi diziye dönüştür, sırala ve döndür
            return carpanlarKumesi.OrderBy(x => x[0]).ToArray();
        }

        /// <summary>
        /// Veritabanından öğrenci yanlışlarını alır.
        /// </summary>
        /// <param name="secilenOgrenciNo"></param>
        /// <returns>öğrenci yanlışlarını stirng olarak</returns>
        private string OgrenciYanlislariGetir(int secilenOgrenciNo)
        {
            string ogrenciYanlislari = OgrenciVeriTabani.YanlisCevaplariAl(secilenOgrenciNo);

            return ogrenciYanlislari;
        }

        /// <summary>
        /// İki listbox'ı da temizler.
        /// </summary>
        private void ListBoxlariTemizle()
        {
            listbx_yanlislar.Items.Clear();
            listbx_eksikCarpanlar.Items.Clear();
        }

        private void cmbx_adSoyad_SelectedIndexChanged(object sender, EventArgs e)
        {
            ListBoxlariTemizle();
        }

        /// <summary>
        ///  Kullanıcı tarafından yanlış eklemesi yapar.
        /// </summary>
        private void btn_yanlisEkle_Click(object sender, EventArgs e)
        {
            try
            {
                string eklenenYanlislar = tbx_yanlisEkle.Text;

                if (ogrenciBelirliMi == false) { MessageBox.Show("Önce öğrenci bilgilerini getirin!\nÖğrenci seçin ve butona basın.", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; };

                if (string.IsNullOrEmpty(eklenenYanlislar)) { MessageBox.Show("Hiç Yanlış Girilmedi!", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

                // textbox dan girilen yanlışları string olarak al,ayır, listeye ata.
                List<string> list_eklenenYanlislar = YanlislarListesiAyarla.StringdenListeOlustur(eklenenYanlislar, true);

                // listeyi sonuna öğretmen girdisi anlamında "=G" ekle veya olduğu gibi bırak, tekrar string çevir.
                if (string.IsNullOrEmpty(ogrenciYanlislari)) { ogrenciYanlislari = ""; }
                // öğrenci yanlışları arrray olarak al.
                string[] ogrenciYanlislariArray = YanlislarListesiAyarla.StringdenArrayOlustur(ogrenciYanlislari);
                // sonradan girilen yanlışları "6x7" -> "6x7=G" formatına çevir metin olarak birleştir.
                string ayarlananOgrenciYanlislari = YanlislarListesiAyarla.OgretmenGirdisi_ArraydenStrOlustur(list_eklenenYanlislar.ToArray());
                // ayarlanmış yanlışları arraye çevir.
                string[] eklenenYanlislarArray = YanlislarListesiAyarla.StringdenArrayOlustur(ayarlananOgrenciYanlislari);

                // önceki ve sonraki yanlışları birleştir ve bu yeni oluşan yeni arrayi bir hashset içine ekle
                HashSet<string> guncelYanlislarSet = YanlislarListesiAyarla.ArrayleriHashSetteBirlestir(ogrenciYanlislariArray, eklenenYanlislarArray);

                // seti son durumda bir string haline getir
                string[] guncelYanlislar_array = guncelYanlislarSet.ToArray();

                string guncelYanlislar_str = YanlislarListesiAyarla.ArraydenStringOlustur(guncelYanlislar_array);

                // Veritabanını bu string ile güncelle ve yanlışları tekrar al.
                OgrenciVeriTabani.YanlisCevaplariKaydet(secilenOgrenciNo, guncelYanlislar_str);
                ogrenciYanlislari = OgrenciYanlislariGetir(secilenOgrenciNo);

                //listboxları güncelle.
                ListBoxYanlislariGoster(ogrenciYanlislari);
                ListBoxYanlisCarpanLisleriGoster(ogrenciYanlislari);

                // textbox içini sil
                tbx_yanlisEkle.Clear();

                // "Başarılı" MessageBox göster.
                MessageBox.Show("Yeni Hatalar Başarıyla Eklendi.", "BAŞARILI", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Girdiniz Hatalı!\n" + ex.Message, "HATA", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void pbox_info_Click(object sender, EventArgs e)
        {
            string bilgi = "Dışarıdan yanlış girebilirsiniz\n" +
                           "Varsa önceki yanlışlarla birleştirilir." +
                           "Örneğin: 7x8 veya 7x8=54 formatında girin.\n" +
                           "Arada virgül(,) kullanın.";

            MessageBox.Show(bilgi, "BİLGİ", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
