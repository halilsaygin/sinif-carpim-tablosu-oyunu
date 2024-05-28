namespace CarpimTablosuSorucu
{
    public partial class Form_TurAyarla : Form
    {
        public string modSecimi;
        public string? secilenOgrenci;
        public string? ogrenciYanlislari;
        public bool sadeceYanlislarMi;
        public bool kullaniciKapatma;
        private bool islemGecerliMi;
        string[] modlar = { "serbest", "ogrenci" };
        string[] birincilSecenekler = { "Tüm Tablo Sor", "Belirli Bir Aralık Sor" };
        string[] ikincilTümTabloSecenekler = { "0'lardan 9'lara", "1'lerden 9'lara" };
        string[] ikincilAralikSecenekler_serbestMod = { "1'lerden 4'lere", "5'lerden 9'lara", "Özel Aralık Seç" };
        string[] ikincilAralikSecenekler_ogrenciMod = { "1'lerden 4'lere", "5'lerden 9'lara", "Özel Aralık Seç", "Yanlışları Sor", "Yanlışları İçeren Çarpan Listelerini Sor" };
        public int[] carpanListesi;

        public Form_TurAyarla()
        {
            InitializeComponent();
            modSecimi = modlar[0];// serbest tur varsayılan
            secilenOgrenci = null;
            ogrenciYanlislari = null;
            sadeceYanlislarMi = false;
            kullaniciKapatma = true;
            islemGecerliMi = true;
            cmbx_birincilSecenek.Items.AddRange(birincilSecenekler);
            carpanListesi = new int[0];
        }

        // Tercihlere göre yeni tur başlat
        private void btn_tamam_Click(object sender, EventArgs e)
        {

            if (modSecimi.Equals(modlar[0])) // Serbest Tur Seçildi
            {
                SerbestModAyarla();
            }
            else // Öğrenci Modu seçildi.
            {
                OgrenciModuAyarla();
            }

            if (islemGecerliMi)
            {
                kullaniciKapatma = false;
                this.Close();
            }
        }

        /// <summary>
        /// Serbest Modu seçeneklerini ayarlar
        /// </summary>
        private void SerbestModAyarla()
        {
            // Birincil seçeneği al
            string birincilSecenek = cmbx_birincilSecenek.SelectedItem?.ToString() ?? "";

            if (String.IsNullOrEmpty(birincilSecenek)) { MessageBox.Show("Birincil Kapsam seçilmedi!", "UYARI"); islemGecerliMi = false; return; }

            string ikincilSecenek = cmbx_ikincilSecenek.SelectedItem?.ToString() ?? "";

            if (String.IsNullOrEmpty(ikincilSecenek)) { MessageBox.Show("İkincil Kapsam seçilmedi!", "UYARI"); islemGecerliMi = false; return; }

            // İkincil seçeneğe göre listeyi doldur
            if (birincilSecenek.Equals(birincilSecenekler[0])) // Tüm Tablo Sor
            {

                if (ikincilSecenek.Equals(ikincilTümTabloSecenekler[0])) // 0'lardan 9'lara
                {
                    carpanListesi = new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
                }
                else // 1'lerden 9'lara
                {
                    carpanListesi = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
                }
                islemGecerliMi = true;
            }
            else // Belirli Bir Aralık Sor
            {
                if (ikincilSecenek.Equals(ikincilAralikSecenekler_serbestMod[0])) // 1'lerden 4'lere
                {
                    carpanListesi = new int[] { 1, 2, 3, 4 };
                }
                else if (ikincilSecenek.Equals(ikincilAralikSecenekler_serbestMod[1])) // 5'lerden 9'lara
                {
                    carpanListesi = new int[] { 5, 6, 7, 8, 9 };
                }
                else // Özel Aralık Seç
                {
                    // "CarpanListesiAyarla.cs" formunu aç
                    Carpan_Listesi_Ayarla form_carpan_liste = new Carpan_Listesi_Ayarla();
                    form_carpan_liste.ShowDialog();

                    if (form_carpan_liste.carpan_liste.Length != 0)
                    {
                        carpanListesi = form_carpan_liste.carpan_liste;
                    }
                    else
                    {
                        islemGecerliMi = false; return;
                    }
                }
                islemGecerliMi = true;
            }

        }

        private void SerbestModAyarla(string birincilSecenek, string ikincilSecenek)
        {
            if (String.IsNullOrEmpty(birincilSecenek)) { MessageBox.Show("Birincil Kapsam seçilmedi!", "UYARI"); islemGecerliMi = false; return; }

            if (String.IsNullOrEmpty(ikincilSecenek)) { MessageBox.Show("İkincil Kapsam seçilmedi!", "UYARI"); islemGecerliMi = false; return; }

            // İkincil seçeneğe göre listeyi doldur
            if (birincilSecenek.Equals(birincilSecenekler[0])) // Tüm Tablo Sor
            {
                if (ikincilSecenek.Equals(ikincilTümTabloSecenekler[0])) // 0'lardan 9'lara
                {
                    carpanListesi = new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
                }
                else // 1'lerden 9'lara
                {
                    carpanListesi = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
                }
                islemGecerliMi = true;
            }
            else // Belirli Bir Aralık Sor
            {
                if (ikincilSecenek.Equals(ikincilAralikSecenekler_serbestMod[0])) // 1'lerden 4'lere
                {
                    carpanListesi = new int[] { 1, 2, 3, 4 };
                }
                else if (ikincilSecenek.Equals(ikincilAralikSecenekler_serbestMod[1])) // 5'lerden 9'lara
                {
                    carpanListesi = new int[] { 5, 6, 7, 8, 9 };
                }
                else // Özel Aralık Seç
                {
                    // "CarpanListesiAyarla.cs" formunu aç
                    Carpan_Listesi_Ayarla form_carpan_liste = new Carpan_Listesi_Ayarla();
                    form_carpan_liste.ShowDialog();

                    if (form_carpan_liste.carpan_liste.Length != 0)
                    {
                        carpanListesi = form_carpan_liste.carpan_liste;
                    }
                    else
                    {
                        islemGecerliMi = false; return;
                    }
                }
                islemGecerliMi = true;
            }

        }

        /// <summary>
        /// Öğrenci Modu seçeneklerini ayarlar
        /// </summary>
        private void OgrenciModuAyarla()
        {
            // Birincil seçeneği al
            string birincilSecenek = cmbx_birincilSecenek.SelectedItem?.ToString() ?? "";

            if (string.IsNullOrEmpty(birincilSecenek)) { MessageBox.Show("Birincil Kapsam seçilmedi!", "UYARI"); islemGecerliMi = false; return; }

            string ikincilSecenek = cmbx_ikincilSecenek.SelectedItem?.ToString() ?? "";

            if (string.IsNullOrEmpty(ikincilSecenek)) { MessageBox.Show("İkincil Kapsam seçilmedi!", "UYARI"); islemGecerliMi = false; return; }

            string secilenOgrenci = cmbx_ogrenciSec.SelectedItem?.ToString() ?? "";

            if (string.IsNullOrEmpty(secilenOgrenci)) { MessageBox.Show("Öğrenci seçmediniz!", "UYARI"); islemGecerliMi = false; return; }

            // "Yanlışları Sor" veya "Yanlışların olduğu çarpan listesi sor" ise
            if (ikincilSecenek.Equals(ikincilAralikSecenekler_ogrenciMod[3]) || ikincilSecenek.Equals(ikincilAralikSecenekler_ogrenciMod[4]))
            {
                int secilenOgrenciNo = OgrenciVeriTabani.OgrenciAdSoyadaGoreNoAl(secilenOgrenci);

                if (secilenOgrenciNo == 0) { MessageBox.Show("Öğrenci numarası bulunumadı!", "UYARI"); islemGecerliMi = false; return; }

                ogrenciYanlislari = OgrenciVeriTabani.YanlisCevaplariAl(secilenOgrenciNo);

                if (string.IsNullOrEmpty(ogrenciYanlislari)) { MessageBox.Show("Öğrencinin yanlışı yok!\nLütfen farklı bir tur modu deneyin.", "UYARI"); islemGecerliMi = false; return; }

                if (ikincilSecenek.Equals(ikincilAralikSecenekler_ogrenciMod[3]))
                {
                    sadeceYanlislarMi = true;
                }


                if (ikincilSecenek.Equals(ikincilAralikSecenekler_ogrenciMod[4]))
                {
                    carpanListesi = ogrenciYanlislariCarpanListesiGetir(ogrenciYanlislari);
                }
            }
            else // Serbest Mod Seçenekleri ile aynı
            {
                SerbestModAyarla(birincilSecenek, ikincilSecenek);
            }
        }

        private int[] ogrenciYanlislariCarpanListesiGetir(string ogrenciYanlislari)
        {

            // Çarpanları içeren küme
            HashSet<int> carpanlarKumesi = new HashSet<int>();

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
                    int carpana = int.Parse(carpan); // Çarpanı int'e dönüştür
                    carpanlarKumesi.Add(carpana); // Kümeye ekle
                }
            }

            // Kümeyi diziye dönüştür ve döndür
            return carpanlarKumesi.ToArray();
        }

        private void rdbtn_serbestTur_CheckedChanged(object sender, EventArgs e)
        {
            TemizleComboboxlari();
            modSecimi = modlar[0]; //serbest tur modu ayarlandı.
            cmbx_ogrenciSec.Visible = false;
        }

        private void rdbtn_ogrenciBazli_CheckedChanged(object sender, EventArgs e)
        {
            TemizleComboboxlari();
            modSecimi = modlar[1]; // öğrenci bazlı mod ayarlandı.
            cmbx_ogrenciSec.Visible = true;
            if (OgrenciVeriTabani.VeriTabaniBosMu()) { MessageBox.Show("Hiç Öğrenci Yok Önce Öğrenci Ekleyin.\nBu formu kapatın ve menü çubuğunda Sınıf > Sınıf Listesi yolunu takip edin", "UYARI"); return; }
            string[] ogrenciAdlari = OgrenciVeriTabani.TumOgrenciIsimleriniGetir();
            cmbx_ogrenciSec.Items.Clear();
            cmbx_ogrenciSec.Items.AddRange(ogrenciAdlari);
        }

        private void cmbx_birincilSecenek_SelectedIndexChanged(object sender, EventArgs e)
        {
            String secilen = cmbx_birincilSecenek.SelectedItem.ToString();

            if (secilen.Equals("Tüm Tablo Sor"))
            {
                cmbx_ikincilSecenek.Items.Clear();
                cmbx_ikincilSecenek.Items.AddRange(ikincilTümTabloSecenekler);
            }
            else
            {
                if (modSecimi.Equals(modlar[0])) // serbest mod ise
                {
                    cmbx_ikincilSecenek.Items.Clear();
                    cmbx_ikincilSecenek.Items.AddRange(ikincilAralikSecenekler_serbestMod);
                }
                else
                {
                    cmbx_ikincilSecenek.Items.Clear();
                    cmbx_ikincilSecenek.Items.AddRange(ikincilAralikSecenekler_ogrenciMod);
                }

            }

        }

        private void cmbx_ogrenciSec_SelectedIndexChanged(object sender, EventArgs e)
        {
            secilenOgrenci = cmbx_ogrenciSec.SelectedItem.ToString();
        }

        private void TemizleComboboxlari()
        {
            cmbx_birincilSecenek.Text = "Seçin...";
            cmbx_ikincilSecenek.Items.Clear();
            cmbx_ikincilSecenek.Text = "Seçin...";
            cmbx_ogrenciSec.Items.Clear();
            cmbx_ogrenciSec.Text = "Seçin...";
        }

    }
}
