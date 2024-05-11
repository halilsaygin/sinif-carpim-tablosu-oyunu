using System.Data;
using System.Data.SQLite;

namespace CarpimTablosuSorucu
{
    public partial class Form_SinifListesi : Form
    {
        private SQLiteConnection baglanti;
        private DataTable table;

        public Form_SinifListesi()
        {
            InitializeComponent();

            // Eğer yoksa Veritabanı ve tablo oluştur 
            OgrenciVeriTabani.VeritabaniOlustur();

            // Bağlantı kur ve döndür.
            baglanti = OgrenciVeriTabani.BaglantiAc();

            // Verileri datagridview'e yükle
            table = new DataTable();
            VerileriGoster();
        }

        private void VerileriGoster()
        {
            SQLiteDataAdapter adapter = OgrenciVeriTabani.OgrenciListesiAdapter(baglanti);
            table.Rows.Clear();
            adapter.Fill(table);
            datagvw_liste.DataSource = table;
        }

        private void Form_SinifListesi_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Veritabanı bağlantısını kapat
            OgrenciVeriTabani.BaglantiKapat(baglanti);
        }

        // veritabanına öğrenci ekle ve datagridview güncelle
        private void btn_ekle_Click(object sender, EventArgs e)
        {
            // eğer "tbox_ogrenciAdSoyad" veya "tbox_ogrenciNo" boşsa uyar,çık
            // öğrenci daha önce eklenmişse uyar, çık
            // veritabanında işlem başarılı olmadıysa uyar,çık
            // değilse ekle 
            // 1. Ad ve Soyad Boş Kontrolü
            string adSoyad = tbox_ogrenciAdSoyad.Text.Trim();
            int ogrenciNo = 0;

            if (string.IsNullOrEmpty(adSoyad))
            {
                MessageBox.Show("Öğrenci adı boş olamaz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                ogrenciNo = int.Parse(tbox_ogrenciNo.Text.Trim());
            }
            catch (FormatException)
            {
                MessageBox.Show("Öğrenci numarası sayısal olmalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (OgrenciVeriTabani.OgrenciVarMi(ogrenciNo))
            {
                MessageBox.Show("Bu öğrenci numarası zaten kayıtlı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!OgrenciVeriTabani.OgrenciEkle(ogrenciNo, adSoyad))
            {
                MessageBox.Show("Öğrenci ekleme işlemi başarısız!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            VerileriGoster();
            MessageBox.Show("Öğrenci başarıyla eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Temizle();
        }

        // veritabanından öğrenci sil ve datagridview güncelle
        private void btn_sil_Click(object sender, EventArgs e)
        {
            // eğer "tbox_ogrenciAdSoyad" veya "tbox_ogrenciNo" boşsa uyar,çık
            // eğer öğrenci mevcut değilse uyar,çık
            // veritabanında işlem başarılı olmadıysa uyar,çık
            // değilse sil
            int ogrenciNo = 0;

            try
            {
                ogrenciNo = int.Parse(tbox_ogrenciNo.Text.Trim());
            }
            catch (FormatException)
            {
                MessageBox.Show("Öğrenci numarası sayısal olmalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!OgrenciVeriTabani.OgrenciVarMi(ogrenciNo))
            {
                MessageBox.Show("Bu öğrenci numarası kayıtlı değil!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!OgrenciVeriTabani.OgrenciSil(ogrenciNo))
            {
                MessageBox.Show("Öğrenci silme işlemi başarısız!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            VerileriGoster();
            MessageBox.Show("Öğrenci başarıyla silindi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Temizle();
        }

        // Form kontrollerini temizler
        private void Temizle()
        {
            tbox_ogrenciNo.Text = "";
            tbox_ogrenciAdSoyad.Text = "";
        }

        private void datagvw_liste_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Başlık satırını atla
            {
                // Tıklanan satırın indeksini al
                int satir = e.RowIndex;

                // Tıklanan satırın nesnesini al
                DataGridViewRow satirNesnesi = datagvw_liste.Rows[satir];

                // Öğrenci No değerini al
                string ogrenciNo = satirNesnesi.Cells[0].Value.ToString();

                // Ad Soyad değerini al
                string adSoyad = satirNesnesi.Cells[1].Value.ToString();

                // Öğrenci No değerini textbox'a yazdır
                tbox_ogrenciNo.Text = ogrenciNo;

                // Ad Soyad değerini textbox'a yazdır
                tbox_ogrenciAdSoyad.Text = adSoyad;


            }

        }
    }
}
