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
    public partial class Carpan_Listesi_Ayarla : Form
    {
        private const int StartIndex = 0;
        private CheckBox[] kutular;
        public List<string> secilen_kutular;
        public int[] carpan_liste;
        public Carpan_Listesi_Ayarla()
        {
            InitializeComponent();
            kutular = new CheckBox[] { chck_0_lar, chck_1_ler, chck_2_ler,
                                       chck_3_ler, chck_4_ler, chck_5_ler,
                                       chck_6_lar, chck_7_ler, chck_8_ler,chck_9_lar};

            secilen_kutular = new List<string> { };
            carpan_liste = Array.Empty<int>();
        }

        private void btn_tamam_Click(object sender, EventArgs e)
        {
            foreach (CheckBox kutu in kutular)
            {
                if (kutu.Checked)
                {
                    secilen_kutular.Add(kutu.Text);
                }
            }

            if (secilen_kutular.Count != 0)
            {
                carpan_liste = olustur_carpan_liste(secilen_kutular);
            }
            else
            {
                MessageBox.Show("Hiçbir çarpan seçmediniz!", "UYARI");
                return;
            }

            this.Close();

        }

        private int[] olustur_carpan_liste(List<string> liste)
        {
            int[] carpan_liste = new int[liste.Count];

            for (int i = 0; i < liste.Count; i++)
            {

                carpan_liste[i] = Convert.ToInt32(liste.ElementAt(i).Substring(StartIndex, 1));
            }
            return carpan_liste;
        }

    }
}
