namespace CarpimTablosuSorucu
{
    public partial class Form_OgrenciDurum : Form
    {
        string[] ogrenciAdlari;

        public Form_OgrenciDurum()
        {
            InitializeComponent();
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

            int secilenOgrenciNo = OgrenciVeriTabani.OgrenciAdSoyadaGoreNoAl(adSoyad);

            if (secilenOgrenciNo == 0) { MessageBox.Show("Öğrenci numarası bulunumadı!", "UYARI"); return; }

            string ogrenciYanlislari = OgrenciYanlislariGetir(secilenOgrenciNo);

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
            listbx_yanlislar.Items.AddRange(yanlisListesi);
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

            // Kümeyi diziye dönüştür ve döndür
            return carpanlarKumesi.ToArray();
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
    }
}
