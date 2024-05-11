namespace CarpimTablosuSorucu
{
    public partial class Form_TurAyarla : Form
    {
        public string modSecimi;
        public string? secilenOgrenci;
        public string? ogrenciYanlislari;
        public bool sadeceYanlislarMi;
        public bool islemIptalMi;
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
            islemIptalMi = true;
            cmbx_birincilSecenek.Items.AddRange(birincilSecenekler);
            carpanListesi = new int[0];
        }

        // Tercihlere göre yeni tur başlat
        private void btn_tamam_Click(object sender, EventArgs e)
        {
            islemIptalMi = false;

            // TODO: kullancı seçenekleri seçmeden butona basmış ise eylemleri gerçekleştirme

            // Birincil seçeneği al
            String birincilSecenek = cmbx_birincilSecenek.SelectedItem.ToString();

            // İkincil seçeneğe göre listeyi doldur
            if (birincilSecenek.Equals(birincilSecenekler[0])) // Tüm Tablo Sor
            {
                string ikincilSecenek = cmbx_ikincilSecenek.SelectedItem.ToString();

                if (ikincilSecenek.Equals(ikincilTümTabloSecenekler[0])) // 0'lardan 9'lara
                {
                    carpanListesi = new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
                }
                else if (ikincilSecenek.Equals(ikincilTümTabloSecenekler[1])) // 1'lerden 9'lara
                {
                    carpanListesi = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
                }
            }
            else // Belirli Bir Aralık Sor
            {
                string ikincilSecenek = cmbx_ikincilSecenek.SelectedItem.ToString();

                if (ikincilSecenek.Equals(ikincilAralikSecenekler_serbestMod[0])) // 1'lerden 4'lere
                {
                    carpanListesi = new int[] { 1, 2, 3, 4 };
                }
                else if (ikincilSecenek.Equals(ikincilAralikSecenekler_serbestMod[1])) // 5'lerden 9'lara
                {
                    carpanListesi = new int[] { 5, 6, 7, 8, 9 };
                }
                else if (ikincilSecenek.Equals(ikincilAralikSecenekler_serbestMod[2])) // Özel Aralık Seç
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
                        return;
                    }
                }
                else if (ikincilSecenek.Equals(ikincilAralikSecenekler_ogrenciMod[3])) // öğrenci Yanlışları Sor
                {
                    try
                    {
                        sadeceYanlislarMi = true;
                        secilenOgrenci = cmbx_ogrenciSec.SelectedItem.ToString();
                        if (secilenOgrenci == null) { MessageBox.Show("Öğrenci seçilmedi!", "UYARI"); return; }
                        int secilenOgrenciNo = OgrenciVeriTabani.OgrenciAdSoyadaGoreNoAl(secilenOgrenci);
                        if (secilenOgrenciNo == 0) { MessageBox.Show("Öğrenci numarası bulunumadı!", "UYARI"); return; }
                        ogrenciYanlislari = OgrenciVeriTabani.YanlisCevaplariAl(secilenOgrenciNo);
                        if (ogrenciYanlislari == null) { MessageBox.Show("Öğrencinin yanlışı yok!\nLütfen farklı bir tur modu deneyin.", "UYARI"); return; }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("İŞLEM BAŞARISIZ! Sebep:\n" + ex.Message, "UYARI");
                    }

                }
                else if (ikincilSecenek.Equals(ikincilAralikSecenekler_ogrenciMod[4])) // yanlışların olduğu çarpan listelerini Sor
                {
                    try
                    {
                        sadeceYanlislarMi = false;
                        secilenOgrenci = cmbx_ogrenciSec.SelectedItem.ToString();
                        if (secilenOgrenci == null) { MessageBox.Show("Öğrenci seçilmedi!", "UYARI"); return; }
                        int secilenOgrenciNo = OgrenciVeriTabani.OgrenciAdSoyadaGoreNoAl(secilenOgrenci);
                        if (secilenOgrenciNo == 0) { MessageBox.Show("Öğrenci numarası bulunumadı!", "UYARI"); return; }
                        ogrenciYanlislari = OgrenciVeriTabani.YanlisCevaplariAl(secilenOgrenciNo);
                        if (ogrenciYanlislari == null) { MessageBox.Show("Öğrencinin yanlışı yok!\nLütfen farklı bir tur modu deneyin.", "UYARI"); return; }
                        carpanListesi = ogrenciYanlislariCarpanListesiGetir(ogrenciYanlislari);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("İŞLEM BAŞARISIZ! Sebep:\n" + ex.Message, "UYARI");
                    }

                }
            }

            this.Close();

        }

        private int[] ogrenciYanlislariCarpanListesiGetir(string ogrenciYanlislari)
        {

            List<int> carpanlarListesi = new List<int>(); // Çarpanları içeren liste

            // Hata içeren çarpım işlemlerini virgüllerle ayır
            string[] islemler = ogrenciYanlislari.Split(',');

            foreach (string islem in islemler)
            {
                // Eşitlik işaretini ve sonucu atla
                string islemParcalari = islem.Split('=')[0];

                // Çarpanları ayır
                string[] carpanlar = islemParcalari.Split('x');

                // Her çarpanı listeye ekle
                foreach (string carpan in carpanlar)
                {
                    int carpana = int.Parse(carpan); // Çarpanı int'e dönüştür
                    carpanlarListesi.Add(carpana); // Listeye ekle
                }
            }

            // Çarpanları içeren diziyi döndür
            return carpanlarListesi.ToArray();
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
            if (OgrenciVeriTabani.VeriTabaniBosMu()) { MessageBox.Show("Hiç Öğrenci Yok Önce Öğrenci Ekleyin.", "UYARI"); return; }
            string[] ogrenciAdlari = OgrenciVeriTabani.TumOgrenciIsimleriniGetir();
            Console.WriteLine(ogrenciAdlari.ToString());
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
        }


    }
}
