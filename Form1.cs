namespace CarpimTablosuSorucu
{
    public partial class Form1 : Form
    {
        private Button[] number_keys;
        string sol_carpan, sag_carpan;
        System.Windows.Forms.Timer timer;

        public Form1()
        {
            InitializeComponent();
            timer = new System.Windows.Forms.Timer();
            timer.Tick += timer_Tick;// Timer'ýn Tick olayýna bir iþlem ekleyin
            timer.Interval = 3000;
            label_dogru_yanlis.Text = "";
            number_keys = new Button[] { btn_0, btn_1, btn_2, btn_3, btn_4, btn_5, btn_6, btn_7, btn_8, btn_9 };
            bind_btn_clicks();
            soru_olustur();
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

        private void btn_sil_tum_Click(object sender, EventArgs e)
        {
            tbox_sonuc_girdi.Text = "";
        }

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

        private void btn_kontrol_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(sol_carpan) * Convert.ToInt32(sag_carpan) == Convert.ToInt32(tbox_sonuc_girdi.Text))
            {
                sonuc_yazdir("doðru");
            }
            else
            {
                sonuc_yazdir("yanlýþ");
                string yanlis_yapýlan_soru = sol_carpan + "x" + sag_carpan;
                ListViewItem item = new ListViewItem(yanlis_yapýlan_soru);
                list_yanlislar.Items.Add(item);
                //MessageBox.Show("Yanlýþ");
            }

            tbox_sonuc_girdi.Text = "";
            soru_olustur();
        }

        #endregion       

        public static int randomRakam_1den9a()
        {
            return new Random().Next(1, 10);
        }

        public static int randomRakam_0dan9a()
        {
            return new Random().Next(0, 10);
        }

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

        private void timer_Tick(object sender, EventArgs e)
        {
            // Timer'ýn Tick olayý tetiklendiðinde, label'ýn içini temizleyin
            label_dogru_yanlis.Text = "";

            // Timer'ý durdurun
            timer.Stop();
        }

        private void soru_olustur()
        {
            label_sol_carpan.Text = sol_carpan = Convert.ToString(randomRakam_1den9a());
            label_sag_carpan.Text = sag_carpan = Convert.ToString(randomRakam_1den9a());
        }

       
    }
}