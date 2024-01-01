namespace CarpimTablosuSorucu
{
    public partial class Form1 : Form
    {
        private Button[] number_keys;
        string sol_carpan, sag_carpan;
        System.Windows.Forms.Timer timer;
        private List<string> sorular;
        int dogru_sayisi, yanlis_sayisi;
        int toplam_soru_sayisi, cevaplanan_soru_sayisi;

        public Form1()
        {
            InitializeComponent();
            timer = new System.Windows.Forms.Timer();
            sorular = soruListesiOlustur(false);
            toplam_soru_sayisi = 81;
            soru_bilgiEtiketleri_duzenle(toplam_soru_sayisi); // soru bilgi etiketlerindeki sayýlarý baþlangýç durumuna ayarlar
            timer.Tick += timer_Tick;// Timer'ýn Tick olayýna bir iþlem ekleyin
            timer.Interval = 1000; // 1sn göster doðru yanlýþý
            label_dogru_yanlis.Text = "";
            number_keys = new Button[] { btn_0, btn_1, btn_2, btn_3, btn_4, btn_5, btn_6, btn_7, btn_8, btn_9 };
            bind_btn_clicks(); // rakam tuþlarýný tek bir click event'ine baðlar.
            soru_olustur(); // iki label'da yeni soru gösterir.
        }

        private void bind_btn_clicks()
        {
            foreach (Button button in number_keys)
            {
                button.Click += btn_Click;
            }
            /*
            btn_0.Click += btn_Click;
            btn_1.Click += btn_Click;
            btn_2.Click += btn_Click;
            btn_3.Click += btn_Click;
            btn_4.Click += btn_Click;
            btn_5.Click += btn_Click;
            btn_6.Click += btn_Click;
            btn_7.Click += btn_Click;
            btn_8.Click += btn_Click;
            btn_9.Click += btn_Click;
            */
        }

        #region Click Events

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
            if (Convert.ToInt32(sol_carpan) * Convert.ToInt32(sag_carpan) == Convert.ToInt32(tbox_sonuc_girdi.Text))
            {
                sonuc_yazdir("doðru");
                dogru_sayisi++;
            }
            else
            {
                sonuc_yazdir("yanlýþ");
                yanlis_sayisi++;
                string yanlis_yapýlan_soru = sol_carpan + "x" + sag_carpan;
                ListViewItem item = new ListViewItem(yanlis_yapýlan_soru);
                list_yanlislar.Items.Add(item);
            }
            yazdir_dogruSayisi_yanlisSayisi(dogru_sayisi, yanlis_sayisi);
            cevaplanan_soru_sayisi++;
            yazdir_tumSoru_cevaplananSoru(toplam_soru_sayisi, cevaplanan_soru_sayisi);
            tbox_sonuc_girdi.Text = "";
            if (sorular.Count != 0) soru_olustur(); else MessageBox.Show("Tüm Sorular Soruldu!", "BÝTTÝ");
        }

        // 0 dahil yeni 100 soruluk yeni seri oluþturur - menu click 
        private void dahilEt100SoruToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Yeni soru serisi oluþturuldu.\n0'lardan 9'lara 100 soru sorulacak.");
            sorular = soruListesiOlustur(true);
            list_yanlislar.Clear();
            toplam_soru_sayisi = 100;
            soru_bilgiEtiketleri_duzenle(toplam_soru_sayisi);
            soru_olustur();
        }

        // 1'lerden 9'lara 81 soruluk yeni seri oluþturur - menu click 
        private void sýfýr0DahilEtme81SoruToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Yeni soru serisi oluþturuldu.\n1'lerden 9'lara 81 soru sorulacak.");
            sorular = soruListesiOlustur(false);
            list_yanlislar.Clear();
            toplam_soru_sayisi = 81;
            soru_bilgiEtiketleri_duzenle(toplam_soru_sayisi);
            soru_olustur();
        }

        #endregion

        private void soru_bilgiEtiketleri_duzenle(int toplam_soru_sayisi)
        {
            cevaplanan_soru_sayisi = 0;
            dogru_sayisi = 0;
            yanlis_sayisi = 0;
            yazdir_tumSoru_cevaplananSoru(toplam_soru_sayisi, cevaplanan_soru_sayisi);
            yazdir_dogruSayisi_yanlisSayisi(dogru_sayisi, yanlis_sayisi);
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
        /// aldýðý sorular listesinden rastegele bir soru döndürürür 
        /// ve bu soruyu listeden çýkarýr.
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
                label_dogru_yanlis.Text = "YANLIÞ";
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

        /// <summary>
        /// soru listesi oluþturur. aldýðý parametreye göre
        /// 0'dahil 100 tane veya dahil deðil 81 tane
        /// </summary>
        /// <param name="sifirDahil"></param>
        /// <returns></returns>
        private List<string> soruListesiOlustur(bool sifirDahil)
        {
            int baslangic = sifirDahil ? 0 : 1;//0 dahil olma olmama durumu

            // Sorularý oluþtur
            sorular = new List<string>();

            for (int i = baslangic; i <= 9; i++)
            {
                for (int j = baslangic; j <= 9; j++)
                {
                    sorular.Add(i + "x" + j);
                }
            }
            return sorular;
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            // Timer'ýn Tick olayý tetiklendiðinde, label'ýn içini temizleyin
            label_dogru_yanlis.Text = "";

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

    }
}