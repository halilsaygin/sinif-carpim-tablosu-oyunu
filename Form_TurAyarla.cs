using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarpimTablosuSorucu
{
    public partial class Form_TurAyarla : Form
    {
        String modSecimi;
        String[] modlar = { "serbest", "ogrenci" };
        String[] birincilSecenekler = { "Tüm Tablo Sor", "Belirli Bir Aralık Sor" };
        String[] ikincilTümTabloSecenekler = { "0'lardan 9'lara", "1'lerden 9'lara" };
        String[] ikincilAralikSecenekler = { "1'lerden 4'lere", "5'lerden 9'lara", "Özel Aralık Seç" };
        public int[] carpanListesi;

        public Form_TurAyarla()
        {
            InitializeComponent();
            modSecimi = modlar[0];// serbest tur varsayılan
            cmbx_birincilSecenek.Items.AddRange(birincilSecenekler);
            carpanListesi = new int[0];
        }

        // Tercihlere göre yeni tur başlat
        private void btn_tamam_Click(object sender, EventArgs e)
        {
            // Mod seçimini kontrol et
            if (modSecimi.Equals(modlar[0])) // Serbest mod
            {
                // Birincil seçeneği al
                String birincilSecenek = cmbx_birincilSecenek.SelectedItem.ToString();

                // İkincil seçeneğe göre listeyi doldur
                if (birincilSecenek.Equals(birincilSecenekler[0])) // Tüm Tablo Sor
                {
                    String ikincilSecenek = cmbx_ikincilSecenek.SelectedItem.ToString();
                    if (ikincilSecenek.Equals(ikincilTümTabloSecenekler[0])) // 0'lardan 9'lara
                    {
                        carpanListesi = new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
                    }
                    else if (ikincilSecenek.Equals(ikincilTümTabloSecenekler[1])) // 1'lerden 9'lara
                    {
                        carpanListesi = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
                    }
                }
                else if (birincilSecenek.Equals(birincilSecenekler[1])) // Belirli Bir Aralık Sor
                {
                    String ikincilSecenek = cmbx_ikincilSecenek.SelectedItem.ToString();
                    if (ikincilSecenek.Equals(ikincilAralikSecenekler[0])) // 1'lerden 4'lere
                    {
                        carpanListesi = new int[] { 1, 2, 3, 4 };
                    }
                    else if (ikincilSecenek.Equals(ikincilAralikSecenekler[1])) // 5'lerden 9'lara
                    {
                        carpanListesi = new int[] { 5, 6, 7, 8, 9 };
                    }
                    else if (ikincilSecenek.Equals(ikincilAralikSecenekler[2])) // Özel Aralık Seç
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
                }
            }
            else if (modSecimi.Equals(modlar[1])) // Öğrenci Bazlı (şimdilik boş)
            {
                // ... (Öğrenci Bazlı mod için kod ekle)
            }

            this.Close();
           
        }

        private void rdbtn_serbestTur_CheckedChanged(object sender, EventArgs e)
        {
            modSecimi = modlar[0]; //serbest tur modu ayarlandı.
        }

        private void rdbtn_ogrenciBazli_CheckedChanged(object sender, EventArgs e)
        {
            modSecimi = modlar[1]; // öğrenci bazlı mod ayarlandı.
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
                cmbx_ikincilSecenek.Items.Clear();
                cmbx_ikincilSecenek.Items.AddRange(ikincilAralikSecenekler);
            }

        }
    }
}
