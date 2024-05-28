using System.Media;
using Button = System.Windows.Forms.Button;
namespace CarpimTablosuSorucu
{
    public partial class Form_Ana : Form
    {
        private Button[] number_keys;
        private string turModu;
        string sol_carpan, sag_carpan, carpim;
        System.Windows.Forms.Timer timer;
        private List<string> sorular;
        private SoundPlayer dogruSesi;
        private SoundPlayer yanlisSesi;
        int dogru_sayisi, yanlis_sayisi;
        int toplam_soru_sayisi, cevaplanan_soru_sayisi;
        int basariYuzdesi;

        public Form_Ana()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;// Formu ekranýn ortasýna konumlandýrýn
            VeritabaniKontrol();
            dogruSesi = new SoundPlayer(Properties.Resources.dogruSesi);
            yanlisSesi = new SoundPlayer(Properties.Resources.yanlisSesi);
            timer = new System.Windows.Forms.Timer();
            sorular = SoruListesiOlustur_carpanListe(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 });
            toplam_soru_sayisi = 81;
            basariYuzdesi = 0;
            turModu = "serbest";
            soru_bilgiEtiketleri_duzenle(toplam_soru_sayisi); // soru bilgi etiketlerindeki sayýlarý baþlangýç durumuna ayarlar
            timer.Tick += timer_Tick;// Timer'ýn Tick olayýna bir iþlem ekleyin
            timer.Interval = 2000; // 2sn göster doðru yanlýþý
            label_dogru_yanlis.Text = "";
            number_keys = new Button[] { btn_0, btn_1, btn_2, btn_3, btn_4, btn_5, btn_6, btn_7, btn_8, btn_9 };
            bind_btn_clicks(); // rakam tuþlarýný tek bir click event'ine baðlar.
            soru_olustur(); // iki label'da yeni soru gösterir.
        }

        /// <summary>
        /// Eðer yoksa veritabaný oluþturur ve içine tablo ekler.
        /// </summary>
        private void VeritabaniKontrol()
        {
            // Mevcut veritabaný dosyasýnýn yolunu belirleyin
            string dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "OgrenciVeritabani.db");

            // Dosya var mý diye kontrol edin
            if (!File.Exists(dbPath))
            {
                // Dosya yoksa veritabanýný oluþturun
                OgrenciVeriTabani.VeritabaniOlustur();
            }
        }

        // sayý butonlarýnýn click eventlerini tek bir click event metoduna baðlar
        private void bind_btn_clicks()
        {
            foreach (Button button in number_keys)
            {
                button.Click += btn_Click;
            }
        }

        #region Click Events

        private void Form_Ana_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsDigit(e.KeyChar)) // Basýlan tuþ bir rakam tuþuysa
            {
                int buttonIndex = e.KeyChar - '0'; // Rakam düðmesinin dizinini al
                if (buttonIndex >= 0 && buttonIndex < number_keys.Length)
                {
                    number_keys[buttonIndex].PerformClick(); // Düðmeye týkla
                }
            }
        }

        /// Bu metod, basýlan tuþun numarasýný tbox_sonuc_girdi kutusuna yazar.
        private void btn_Click(object sender, EventArgs e)
        {
            // Tuþa basýldýðýnda hangi tuþun basýldýðýný kontrol et
            Button btn = (Button)sender;
            string btnText = btn.Text;

            // Tuþa göre iþlem yap
            switch (btnText)
            {
                case "0": tbox_sonuc_girdi.Text += "0"; break;
                case "1": tbox_sonuc_girdi.Text += "1"; break;
                case "2": tbox_sonuc_girdi.Text += "2"; break;
                case "3": tbox_sonuc_girdi.Text += "3"; break;
                case "4": tbox_sonuc_girdi.Text += "4"; break;
                case "5": tbox_sonuc_girdi.Text += "5"; break;
                case "6": tbox_sonuc_girdi.Text += "6"; break;
                case "7": tbox_sonuc_girdi.Text += "7"; break;
                case "8": tbox_sonuc_girdi.Text += "8"; break;
                case "9": tbox_sonuc_girdi.Text += "9"; break;
            }
            btn_kontrol.Focus();
        }

        /// Bu metod, tbox_sonuc_girdi kutusunun içini temizler 
        private void btn_sil_tum_Click(object sender, EventArgs e)
        {
            tbox_sonuc_girdi.Text = "";
        }

        /// Bu metod, tbox_sonuc_girdi kutusunun içindeki son karakteri siler 
        private void btn_sil_son_Click(object sender, EventArgs e)
        {
            // Textbox boþsa, hiçbir þey yapma
            if (tbox_sonuc_girdi.Text.Length == 0)
            {
                return;
            }

            // Textbox'taki metnin son karakterini sil
            tbox_sonuc_girdi.Text = tbox_sonuc_girdi.Text.Substring(0, tbox_sonuc_girdi.Text.Length - 1);
        }

        /// tbox_sonuc_girdi kutusunun içndeki girdiyi kontrol eder.
        /// "label_dogru_yanlis" içinde doðru veya yanlýþ yazýsý gösterir. 
        private void btn_kontrol_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbox_sonuc_girdi.Text))
            {
                MessageBox.Show("Sonuç Girin!", "UYARI");
                return;
            }
            string sonuc_girdi = tbox_sonuc_girdi.Text;
            carpim = Convert.ToString(Convert.ToInt32(sol_carpan) * Convert.ToInt32(sag_carpan));
            if (Convert.ToInt32(carpim) == Convert.ToInt32(sonuc_girdi))
            {
                sonuc_yazdir("doðru");
                dogru_sayisi++;
                pctrBx_TepkiYuz.Image = Properties.Resources.basarili_yuz;
                dogruSesi.Play();
            }
            else
            {
                sonuc_yazdir("yanlýþ");
                yanlis_sayisi++;
                pctrBx_TepkiYuz.Image = Properties.Resources.basarisiz_yuz;
                yanlisSesi.Play();
                string yanlis_yapýlan_soru = sol_carpan + "x" + sag_carpan + "=" + sonuc_girdi;
                ListViewItem item = new ListViewItem(yanlis_yapýlan_soru);
                list_yanlislar.Items.Add(item);
            }
            yazdir_dogruSayisi_yanlisSayisi(dogru_sayisi, yanlis_sayisi);
            cevaplanan_soru_sayisi++;
            yazdir_tumSoru_cevaplananSoru(toplam_soru_sayisi, cevaplanan_soru_sayisi);
            yazdir_basariYuzdesi(dogru_sayisi, toplam_soru_sayisi);
            tbox_sonuc_girdi.Text = "";
            if (sorular.Count != 0) soru_olustur(); else MessageBox.Show("Tüm Sorular Soruldu!", "BÝTTÝ");
            tbox_sonuc_girdi.Focus();
        }

        // listview içidneki veriler veritanýna kaydedilir.
        private void btn_yanlisKayit_Click(object sender, EventArgs e)
        {
            if (turModu.Equals("ogrenci"))
            {
                if (cevaplanan_soru_sayisi == toplam_soru_sayisi)
                {
                    // Kaydet
                    // Boþ bir String listesi oluþturun
                    List<string> liste = new List<string>();

                    // Her bir öðeyi listeye ekleyin
                    foreach (ListViewItem item in list_yanlislar.Items)
                    {
                        liste.Add(item.Text);
                    }

                    string[] yanlislar_dizisi = liste.ToArray();

                    string yanlislarMetin = yanlislarStrOlustur(yanlislar_dizisi); // örn: {2x6=45,8x6=71} -> "2x6=45,8x6=71"

                    int ogrenciNo = OgrenciVeriTabani.OgrenciAdSoyadaGoreNoAl(label_adSoyad.Text);

                    OgrenciVeriTabani.YanlisCevaplariKaydet(ogrenciNo, yanlislarMetin);

                    MessageBox.Show("Yanlýþlar baþarýyla kaydedildi.", "BÝLGÝ");
                }
                else
                {
                    // "Tur henüz bitmedi" de  ve kaydetme
                    MessageBox.Show("Tur bitmeden yanlýþlar kaydedilemez!", "UYARI");
                }
            }
            else
            {
                MessageBox.Show("Serbest turda öðrenci yanlýþlarý kaydedilemez!", "UYARI");
            }
            tbox_sonuc_girdi.Focus();

        }

        // Yeni tur baþlatma için seçenek ayarlama penceresini açar.
        private void YeniTurBaslatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form_TurAyarla form_TurAyarla = new();
            form_TurAyarla.ShowDialog();

            if (form_TurAyarla.kullaniciKapatma == true)
            {
                MessageBox.Show("Yeni Tur BAÞLATILMADI!", "UYARI");
                return;
            }

            if (form_TurAyarla.modSecimi.Equals("serbest")) // serbest tur seçimi
            {
                turModu = "serbest";
                label_adSoyad.Text = "Serbest Tur";
                Seri_Baslat_carpanListe(form_TurAyarla.carpanListesi);
            }
            else // ogrenci seçimi
            {
                turModu = "ogrenci";

                if (form_TurAyarla.sadeceYanlislarMi) // SADECE ÖÐRENCÝNÝN YANLIÞLARI
                {
                    label_adSoyad.Text = form_TurAyarla.secilenOgrenci;
                    Seri_Baslat_yanlislar(yanlislar: form_TurAyarla.ogrenciYanlislari);
                }
                else // ÖÐRENCÝNÝN YANLIÞLARI OLAN ÇARPAN LÝSTESÝ
                {
                    label_adSoyad.Text = form_TurAyarla.secilenOgrenci;
                    Seri_Baslat_carpanListe(form_TurAyarla.carpanListesi);
                }

            }
        }

        // Sýnýf Listesi penceresini açar.
        private void SinifListesiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form_SinifListesi form_SinifListesi = new();
            form_SinifListesi.ShowDialog();
        }

        // Öðrenci Durum penceresini açar
        private void ogrenciDurumToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form_OgrenciDurum form_OgrenciDurum = new();
            form_OgrenciDurum.ShowDialog();
        }

        #endregion

        // Alýnan çarpan listesine göre Seri baþlatýr.
        private void Seri_Baslat_carpanListe(int[] carpanListe)
        {
            string carpanlar_str_liste = Carpanlarin_Str_Listesi_Al(carpanListe);
            MessageBox.Show("Yeni soru serisi oluþturuldu\n" +
                "Sorulacak Çarpanlar -> " + carpanlar_str_liste, "BÝLGÝ");
            sorular = SoruListesiOlustur_carpanListe(carpanListe);
            list_yanlislar.Clear();
            toplam_soru_sayisi = carpanListe.Length * 9;
            soru_bilgiEtiketleri_duzenle(toplam_soru_sayisi);
            soru_olustur();
        }

        // Alýnan çarpan listesine göre Seri baþlatýr.
        private void Seri_Baslat_yanlislar(string yanlislar)
        {
            sorular = SoruListesiOlustur_yanlislar(yanlislar);
            MessageBox.Show("Yeni soru turu oluþturuldu\n" +
                "Sorulacak Yanlýþlar -> " + string.Join(", ", sorular), "BÝLGÝ");
            list_yanlislar.Clear();
            toplam_soru_sayisi = sorular.Count;
            soru_bilgiEtiketleri_duzenle(toplam_soru_sayisi);
            soru_olustur();
        }

        /// <summary>
        /// tamsayý halindeki çarpanlarý string bir deðiþken içine yazar.
        /// </summary>
        /// <param name="carpanListe"></param>
        /// <returns></returns>
        private string Carpanlarin_Str_Listesi_Al(int[] carpanListe)
        {
            string liste = "";
            foreach (int carpan in carpanListe)
            {
                switch (carpan)
                {
                    case 1:
                    case 2:
                    case 3:
                    case 4:
                    case 5:
                    case 7:
                    case 8:
                        liste += Convert.ToString(carpan) + "'ler" + " ,"; break;
                    case 6:
                    case 9:
                        liste += Convert.ToString(carpan) + "'lar" + " ,"; break;
                }
            }
            return liste;
        }

        /// <summary>
        /// soru bilgi etiketlerini sýfýrlar, baþlangýç durumuna getirir.
        /// </summary>
        /// <param name="toplam_soru_sayisi"></param>
        private void soru_bilgiEtiketleri_duzenle(int toplam_soru_sayisi)
        {
            cevaplanan_soru_sayisi = 0;
            dogru_sayisi = 0;
            yanlis_sayisi = 0;
            basariYuzdesi = 0;
            yazdir_tumSoru_cevaplananSoru(toplam_soru_sayisi, cevaplanan_soru_sayisi);
            yazdir_dogruSayisi_yanlisSayisi(dogru_sayisi, yanlis_sayisi);
            yazdir_basariYuzdesi(dogru_sayisi, toplam_soru_sayisi);
        }

        /// <summary>
        /// Rastgele soru oluþturur ve sol ve sað çarpanlara yazar
        /// </summary>
        private void soru_olustur()
        {
            // Rastgele bir soru seçin
            string rastgeleSoru = rastgeleSoruGetir(sorular);
            label_sol_carpan.Text = sol_carpan = rastgeleSoru.Substring(0, 1);
            label_sag_carpan.Text = sag_carpan = rastgeleSoru.Substring(2, 1);
        }

        /// <summary>
        /// Aldýðý sorular listesinden rastegele bir soru döndürürür ve bu soruyu listeden çýkarýr.
        /// </summary>
        /// <param name="sorular"></param>
        /// <returns></returns>
        private string rastgeleSoruGetir(List<string> sorular)
        {
            int randomIndex = new Random().Next(sorular.Count);
            string randomElement = sorular[randomIndex];
            sorular.RemoveAt(randomIndex);

            return randomElement;
        }

        /// <summary>
        /// sonucu (doðru-yanlýþ) alýr ve ilgili labelda gösterir-yazdýrýr.
        /// </summary>
        /// <param name="sonuc"></param>
        private void sonuc_yazdir(string sonuc)
        {
            if (sonuc == "doðru")
            {
                label_dogru_yanlis.ForeColor = Color.Green;
                label_dogru_yanlis.Text = "DOÐRU";
            }
            else
            {
                label_dogru_yanlis.ForeColor = Color.Red;
                label_dogru_yanlis.Text = "YANLIÞ\n" + sol_carpan + "x" + sag_carpan + "=" + carpim;
            }

            // Timer'ý baþlatýn
            timer.Start();



        }

        /// <summary>
        /// 1den 9'a rastgele rakam oluþturur.
        /// </summary>
        /// <returns></returns>
        public static int randomRakam_1den9a()
        {
            return new Random().Next(1, 10);
        }

        /// <summary>
        /// 0'dan 9'a rastgele rakam oluþturur.
        /// </summary>
        /// <returns></returns>
        public static int randomRakam_0dan9a()
        {
            return new Random().Next(0, 10);
        }

        //Aldýðý çarpan listesi parametresine göre "x" iþaretli soru listesi oluþturur.
        private List<string> SoruListesiOlustur_carpanListe(int[] carpanListe)
        {
            // Sorularý saklamak için bir liste oluþtur
            List<string> sorular = new List<string>();

            // Her çarpan için
            foreach (int carpan in carpanListe)
            {
                // 1'den 9'a kadar her sayý ile çarp
                for (int i = 1; i <= 9; i++)
                {
                    // Çarpým sonucunu soru formatýnda listeye ekle
                    sorular.Add($"{carpan}x{i}");
                }
            }
            // Oluþturulan soru listesini döndür
            return sorular;
        }

        //Aldýðý yanlýþlara göre soru listesi oluþturur.
        private List<string> SoruListesiOlustur_yanlislar(string yanlislar)
        {
            // Sorularý saklamak için bir liste oluþtur
            List<string> sorular = new List<string>();

            string[] yanlisListesi = yanlislar.Split(",");

            foreach (string yanlis in yanlisListesi)
            {
                sorular.Add(yanlis[..3]);
            }

            // Oluþturulan soru listesini döndür
            return sorular;
        }

        // yanlýþlarý alýr ve birleþik string oluþturur.
        private string yanlislarStrOlustur(string[] yanlisListesi)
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

        private void timer_Tick(object sender, EventArgs e)
        {
            // Timer'ýn Tick olayý tetiklendiðinde, label'ýn içini temizleyin
            label_dogru_yanlis.Text = "";

            // tepki yüzü varsayýlan hale döndür
            pctrBx_TepkiYuz.Image = Properties.Resources.bekleme_yuz;

            // Timer'ý durdurun
            timer.Stop();
        }

        /// <summary>
        /// toplam soru ve cevaplanan soru yazdýrýr.
        /// </summary>
        /// <param name="toplam_soru_sayisi"></param>
        /// <param name="cevaplanan_soru_sayisi"></param>
        private void yazdir_tumSoru_cevaplananSoru(int toplam_soru_sayisi, int cevaplanan_soru_sayisi)
        {
            label_toplam_soru_sayisi.Text = Convert.ToString(toplam_soru_sayisi);
            label_cevaplanan_sayisi.Text = Convert.ToString(cevaplanan_soru_sayisi);
        }

        /// <summary>
        /// doðru ve yanlýþ sayýsýný ilgili label'a yazdýrýr
        /// </summary>
        /// <param name="dogru_sayisi"></param>
        /// <param name="yanlis_sayisi"></param>
        private void yazdir_dogruSayisi_yanlisSayisi(int dogru_sayisi, int yanlis_sayisi)
        {
            label_dogru_sayisi.Text = Convert.ToString(dogru_sayisi);
            label_yanlis_sayisi.Text = Convert.ToString(yanlis_sayisi);
        }

        private void yazdir_basariYuzdesi(int dogru_sayisi, int toplam_soru_sayisi)
        {
            basariYuzdesi = dogru_sayisi * 100 / toplam_soru_sayisi;
            label_basariYuzdesi.Text = Convert.ToString(basariYuzdesi);
        }

        private void Form_Ana_KeyDown(object sender, KeyEventArgs e)
        {
            tbox_sonuc_girdi.Focus();
            if (e.KeyCode == Keys.Enter)
            {
                btn_kontrol.PerformClick(); // Týklanmasýný istediðiniz butonun adýný deðiþtirin
            }
        }
    }
}