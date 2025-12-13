
namespace CarpimTablosuSorucu
{
    partial class Form_Ana
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Ana));
            pnl_ana = new Panel();
            btn_yanlisKayit = new Button();
            pctrBx_TepkiYuz = new PictureBox();
            panel2 = new Panel();
            label_yuzdeIsareti = new Label();
            label_yazi_basari = new Label();
            label_basariYuzdesi = new Label();
            panel1 = new Panel();
            label_yanlis_sayisi = new Label();
            label_dogru_sayisi = new Label();
            label_yazi_yanlis_sayisi = new Label();
            label_yazi_dogru_sayisi = new Label();
            pnl_soru_sayilari = new Panel();
            label_cevaplanan_sayisi = new Label();
            label_toplam_soru_sayisi = new Label();
            label_yazi_soru_sayisi = new Label();
            label_yazi_cevaplanan = new Label();
            label_adSoyad = new Label();
            label_dogru_yanlis = new Label();
            grpbx_yanlislar = new GroupBox();
            list_yanlislar = new ListView();
            pnl_tuslar = new Panel();
            btn_sil_tum = new Button();
            btn_sil_son = new Button();
            btn_9 = new Button();
            btn_8 = new Button();
            btn_5 = new Button();
            btn_7 = new Button();
            btn_4 = new Button();
            btn_2 = new Button();
            btn_6 = new Button();
            btn_1 = new Button();
            btn_3 = new Button();
            btn_0 = new Button();
            btn_kontrol = new Button();
            pnl_soru_alani = new Panel();
            tbox_sonuc_girdi = new TextBox();
            label_sol_carpan = new Label();
            label_esittir_isaret = new Label();
            label_sag_carpan = new Label();
            label_x_isaret = new Label();
            mStrp_ana = new MenuStrip();
            yeniToolStripMenuItem = new ToolStripMenuItem();
            yeniTurBaşlatToolStripMenuItem = new ToolStripMenuItem();
            sinifToolStripMenuItem = new ToolStripMenuItem();
            sinifListesiToolStripMenuItem = new ToolStripMenuItem();
            ogrenciDurumToolStripMenuItem = new ToolStripMenuItem();
            pnl_ana.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pctrBx_TepkiYuz).BeginInit();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            pnl_soru_sayilari.SuspendLayout();
            grpbx_yanlislar.SuspendLayout();
            pnl_tuslar.SuspendLayout();
            pnl_soru_alani.SuspendLayout();
            mStrp_ana.SuspendLayout();
            SuspendLayout();
            // 
            // pnl_ana
            // 
            pnl_ana.Controls.Add(btn_yanlisKayit);
            pnl_ana.Controls.Add(pctrBx_TepkiYuz);
            pnl_ana.Controls.Add(panel2);
            pnl_ana.Controls.Add(panel1);
            pnl_ana.Controls.Add(pnl_soru_sayilari);
            pnl_ana.Controls.Add(label_adSoyad);
            pnl_ana.Controls.Add(label_dogru_yanlis);
            pnl_ana.Controls.Add(grpbx_yanlislar);
            pnl_ana.Controls.Add(pnl_tuslar);
            pnl_ana.Controls.Add(btn_kontrol);
            pnl_ana.Controls.Add(pnl_soru_alani);
            pnl_ana.Location = new Point(10, 30);
            pnl_ana.Margin = new Padding(2);
            pnl_ana.Name = "pnl_ana";
            pnl_ana.Size = new Size(766, 466);
            pnl_ana.TabIndex = 0;
            // 
            // btn_yanlisKayit
            // 
            btn_yanlisKayit.AutoSize = true;
            btn_yanlisKayit.Font = new Font("Calibri", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            btn_yanlisKayit.Image = Properties.Resources.save;
            btn_yanlisKayit.Location = new Point(498, 242);
            btn_yanlisKayit.Margin = new Padding(2);
            btn_yanlisKayit.Name = "btn_yanlisKayit";
            btn_yanlisKayit.Size = new Size(38, 38);
            btn_yanlisKayit.TabIndex = 0;
            btn_yanlisKayit.TabStop = false;
            btn_yanlisKayit.UseVisualStyleBackColor = true;
            btn_yanlisKayit.Click += btn_yanlisKayit_Click;
            // 
            // pctrBx_TepkiYuz
            // 
            pctrBx_TepkiYuz.Image = Properties.Resources.bekleme_yuz;
            pctrBx_TepkiYuz.InitialImage = null;
            pctrBx_TepkiYuz.Location = new Point(381, 300);
            pctrBx_TepkiYuz.Name = "pctrBx_TepkiYuz";
            pctrBx_TepkiYuz.Size = new Size(144, 144);
            pctrBx_TepkiYuz.SizeMode = PictureBoxSizeMode.Zoom;
            pctrBx_TepkiYuz.TabIndex = 9;
            pctrBx_TepkiYuz.TabStop = false;
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(label_yuzdeIsareti);
            panel2.Controls.Add(label_yazi_basari);
            panel2.Controls.Add(label_basariYuzdesi);
            panel2.Location = new Point(19, 400);
            panel2.Margin = new Padding(2);
            panel2.Name = "panel2";
            panel2.Size = new Size(165, 40);
            panel2.TabIndex = 8;
            // 
            // label_yuzdeIsareti
            // 
            label_yuzdeIsareti.AutoSize = true;
            label_yuzdeIsareti.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_yuzdeIsareti.Location = new Point(129, 9);
            label_yuzdeIsareti.Margin = new Padding(2, 0, 2, 0);
            label_yuzdeIsareti.Name = "label_yuzdeIsareti";
            label_yuzdeIsareti.Size = new Size(28, 18);
            label_yuzdeIsareti.TabIndex = 0;
            label_yuzdeIsareti.Text = "%";
            // 
            // label_yazi_basari
            // 
            label_yazi_basari.AutoSize = true;
            label_yazi_basari.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_yazi_basari.Location = new Point(6, 9);
            label_yazi_basari.Margin = new Padding(2, 0, 2, 0);
            label_yazi_basari.Name = "label_yazi_basari";
            label_yazi_basari.Size = new Size(68, 18);
            label_yazi_basari.TabIndex = 0;
            label_yazi_basari.Text = "başarı:";
            // 
            // label_basariYuzdesi
            // 
            label_basariYuzdesi.BackColor = SystemColors.ControlLightLight;
            label_basariYuzdesi.BorderStyle = BorderStyle.FixedSingle;
            label_basariYuzdesi.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_basariYuzdesi.Location = new Point(78, 6);
            label_basariYuzdesi.Margin = new Padding(0);
            label_basariYuzdesi.Name = "label_basariYuzdesi";
            label_basariYuzdesi.Size = new Size(45, 25);
            label_basariYuzdesi.TabIndex = 0;
            label_basariYuzdesi.Text = "100";
            label_basariYuzdesi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label_yanlis_sayisi);
            panel1.Controls.Add(label_dogru_sayisi);
            panel1.Controls.Add(label_yazi_yanlis_sayisi);
            panel1.Controls.Add(label_yazi_dogru_sayisi);
            panel1.Location = new Point(19, 350);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Size = new Size(236, 40);
            panel1.TabIndex = 8;
            // 
            // label_yanlis_sayisi
            // 
            label_yanlis_sayisi.AutoSize = true;
            label_yanlis_sayisi.BackColor = SystemColors.ControlLightLight;
            label_yanlis_sayisi.BorderStyle = BorderStyle.FixedSingle;
            label_yanlis_sayisi.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_yanlis_sayisi.Location = new Point(190, 9);
            label_yanlis_sayisi.Margin = new Padding(0);
            label_yanlis_sayisi.Name = "label_yanlis_sayisi";
            label_yanlis_sayisi.Size = new Size(32, 20);
            label_yanlis_sayisi.TabIndex = 0;
            label_yanlis_sayisi.Text = "99";
            label_yanlis_sayisi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label_dogru_sayisi
            // 
            label_dogru_sayisi.AutoSize = true;
            label_dogru_sayisi.BackColor = SystemColors.ControlLightLight;
            label_dogru_sayisi.BorderStyle = BorderStyle.FixedSingle;
            label_dogru_sayisi.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_dogru_sayisi.Location = new Point(82, 9);
            label_dogru_sayisi.Margin = new Padding(0);
            label_dogru_sayisi.Name = "label_dogru_sayisi";
            label_dogru_sayisi.Size = new Size(32, 20);
            label_dogru_sayisi.TabIndex = 0;
            label_dogru_sayisi.Text = "99";
            label_dogru_sayisi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label_yazi_yanlis_sayisi
            // 
            label_yazi_yanlis_sayisi.AutoSize = true;
            label_yazi_yanlis_sayisi.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_yazi_yanlis_sayisi.Location = new Point(118, 10);
            label_yazi_yanlis_sayisi.Margin = new Padding(2, 0, 2, 0);
            label_yazi_yanlis_sayisi.Name = "label_yazi_yanlis_sayisi";
            label_yazi_yanlis_sayisi.Size = new Size(63, 18);
            label_yazi_yanlis_sayisi.TabIndex = 0;
            label_yazi_yanlis_sayisi.Text = "yanlış:";
            // 
            // label_yazi_dogru_sayisi
            // 
            label_yazi_dogru_sayisi.AutoSize = true;
            label_yazi_dogru_sayisi.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_yazi_dogru_sayisi.Location = new Point(10, 10);
            label_yazi_dogru_sayisi.Margin = new Padding(2, 0, 2, 0);
            label_yazi_dogru_sayisi.Name = "label_yazi_dogru_sayisi";
            label_yazi_dogru_sayisi.Size = new Size(66, 18);
            label_yazi_dogru_sayisi.TabIndex = 0;
            label_yazi_dogru_sayisi.Text = "doğru:";
            // 
            // pnl_soru_sayilari
            // 
            pnl_soru_sayilari.BorderStyle = BorderStyle.FixedSingle;
            pnl_soru_sayilari.Controls.Add(label_cevaplanan_sayisi);
            pnl_soru_sayilari.Controls.Add(label_toplam_soru_sayisi);
            pnl_soru_sayilari.Controls.Add(label_yazi_soru_sayisi);
            pnl_soru_sayilari.Controls.Add(label_yazi_cevaplanan);
            pnl_soru_sayilari.Location = new Point(19, 301);
            pnl_soru_sayilari.Margin = new Padding(2);
            pnl_soru_sayilari.Name = "pnl_soru_sayilari";
            pnl_soru_sayilari.Size = new Size(326, 40);
            pnl_soru_sayilari.TabIndex = 7;
            // 
            // label_cevaplanan_sayisi
            // 
            label_cevaplanan_sayisi.AutoSize = true;
            label_cevaplanan_sayisi.BackColor = SystemColors.ControlLightLight;
            label_cevaplanan_sayisi.BorderStyle = BorderStyle.FixedSingle;
            label_cevaplanan_sayisi.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_cevaplanan_sayisi.Location = new Point(130, 9);
            label_cevaplanan_sayisi.Margin = new Padding(0);
            label_cevaplanan_sayisi.Name = "label_cevaplanan_sayisi";
            label_cevaplanan_sayisi.Size = new Size(32, 20);
            label_cevaplanan_sayisi.TabIndex = 0;
            label_cevaplanan_sayisi.Text = "99";
            label_cevaplanan_sayisi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label_toplam_soru_sayisi
            // 
            label_toplam_soru_sayisi.AutoSize = true;
            label_toplam_soru_sayisi.BackColor = SystemColors.ControlLightLight;
            label_toplam_soru_sayisi.BorderStyle = BorderStyle.FixedSingle;
            label_toplam_soru_sayisi.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_toplam_soru_sayisi.Location = new Point(259, 9);
            label_toplam_soru_sayisi.Margin = new Padding(0);
            label_toplam_soru_sayisi.Name = "label_toplam_soru_sayisi";
            label_toplam_soru_sayisi.Size = new Size(43, 20);
            label_toplam_soru_sayisi.TabIndex = 0;
            label_toplam_soru_sayisi.Text = "100";
            label_toplam_soru_sayisi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label_yazi_soru_sayisi
            // 
            label_yazi_soru_sayisi.AutoSize = true;
            label_yazi_soru_sayisi.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_yazi_soru_sayisi.Location = new Point(175, 10);
            label_yazi_soru_sayisi.Margin = new Padding(2, 0, 2, 0);
            label_yazi_soru_sayisi.Name = "label_yazi_soru_sayisi";
            label_yazi_soru_sayisi.Size = new Size(74, 18);
            label_yazi_soru_sayisi.TabIndex = 0;
            label_yazi_soru_sayisi.Text = "toplam:";
            // 
            // label_yazi_cevaplanan
            // 
            label_yazi_cevaplanan.AutoSize = true;
            label_yazi_cevaplanan.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_yazi_cevaplanan.Location = new Point(11, 10);
            label_yazi_cevaplanan.Margin = new Padding(2, 0, 2, 0);
            label_yazi_cevaplanan.Name = "label_yazi_cevaplanan";
            label_yazi_cevaplanan.Size = new Size(114, 18);
            label_yazi_cevaplanan.TabIndex = 0;
            label_yazi_cevaplanan.Text = "cevaplanan:";
            // 
            // label_adSoyad
            // 
            label_adSoyad.AutoSize = true;
            label_adSoyad.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_adSoyad.Location = new Point(299, 38);
            label_adSoyad.Margin = new Padding(2, 0, 2, 0);
            label_adSoyad.Name = "label_adSoyad";
            label_adSoyad.Size = new Size(107, 18);
            label_adSoyad.TabIndex = 6;
            label_adSoyad.Text = "Serbest tur";
            label_adSoyad.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label_dogru_yanlis
            // 
            label_dogru_yanlis.AutoSize = true;
            label_dogru_yanlis.Font = new Font("Verdana", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label_dogru_yanlis.Location = new Point(588, 346);
            label_dogru_yanlis.Margin = new Padding(2, 0, 2, 0);
            label_dogru_yanlis.Name = "label_dogru_yanlis";
            label_dogru_yanlis.Size = new Size(110, 29);
            label_dogru_yanlis.TabIndex = 6;
            label_dogru_yanlis.Text = "DOĞRU";
            label_dogru_yanlis.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpbx_yanlislar
            // 
            grpbx_yanlislar.Controls.Add(list_yanlislar);
            grpbx_yanlislar.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point);
            grpbx_yanlislar.Location = new Point(538, 12);
            grpbx_yanlislar.Margin = new Padding(2);
            grpbx_yanlislar.Name = "grpbx_yanlislar";
            grpbx_yanlislar.Padding = new Padding(2);
            grpbx_yanlislar.Size = new Size(206, 268);
            grpbx_yanlislar.TabIndex = 5;
            grpbx_yanlislar.TabStop = false;
            grpbx_yanlislar.Text = "Yanlışlar";
            // 
            // list_yanlislar
            // 
            list_yanlislar.Alignment = ListViewAlignment.Default;
            list_yanlislar.Font = new Font("Calibri", 13.8F, FontStyle.Bold, GraphicsUnit.Point);
            list_yanlislar.LabelWrap = false;
            list_yanlislar.Location = new Point(10, 26);
            list_yanlislar.Margin = new Padding(2);
            list_yanlislar.Name = "list_yanlislar";
            list_yanlislar.Size = new Size(186, 230);
            list_yanlislar.TabIndex = 0;
            list_yanlislar.UseCompatibleStateImageBehavior = false;
            list_yanlislar.View = View.List;
            // 
            // pnl_tuslar
            // 
            pnl_tuslar.BorderStyle = BorderStyle.FixedSingle;
            pnl_tuslar.Controls.Add(btn_sil_tum);
            pnl_tuslar.Controls.Add(btn_sil_son);
            pnl_tuslar.Controls.Add(btn_9);
            pnl_tuslar.Controls.Add(btn_8);
            pnl_tuslar.Controls.Add(btn_5);
            pnl_tuslar.Controls.Add(btn_7);
            pnl_tuslar.Controls.Add(btn_4);
            pnl_tuslar.Controls.Add(btn_2);
            pnl_tuslar.Controls.Add(btn_6);
            pnl_tuslar.Controls.Add(btn_1);
            pnl_tuslar.Controls.Add(btn_3);
            pnl_tuslar.Controls.Add(btn_0);
            pnl_tuslar.Location = new Point(19, 38);
            pnl_tuslar.Margin = new Padding(2);
            pnl_tuslar.Name = "pnl_tuslar";
            pnl_tuslar.Size = new Size(156, 204);
            pnl_tuslar.TabIndex = 4;
            // 
            // btn_sil_tum
            // 
            btn_sil_tum.Font = new Font("Calibri", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            btn_sil_tum.Location = new Point(102, 149);
            btn_sil_tum.Margin = new Padding(2);
            btn_sil_tum.Name = "btn_sil_tum";
            btn_sil_tum.Size = new Size(40, 40);
            btn_sil_tum.TabIndex = 0;
            btn_sil_tum.Text = "C";
            btn_sil_tum.UseVisualStyleBackColor = true;
            btn_sil_tum.Click += btn_sil_tum_Click;
            // 
            // btn_sil_son
            // 
            btn_sil_son.Font = new Font("Calibri", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            btn_sil_son.Location = new Point(57, 149);
            btn_sil_son.Margin = new Padding(2);
            btn_sil_son.Name = "btn_sil_son";
            btn_sil_son.Size = new Size(40, 40);
            btn_sil_son.TabIndex = 0;
            btn_sil_son.Text = "<";
            btn_sil_son.UseVisualStyleBackColor = true;
            btn_sil_son.Click += btn_sil_son_Click;
            // 
            // btn_9
            // 
            btn_9.Font = new Font("Calibri", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            btn_9.Location = new Point(12, 149);
            btn_9.Margin = new Padding(2);
            btn_9.Name = "btn_9";
            btn_9.Size = new Size(40, 40);
            btn_9.TabIndex = 0;
            btn_9.Text = "9";
            btn_9.UseVisualStyleBackColor = true;
            // 
            // btn_8
            // 
            btn_8.Font = new Font("Calibri", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            btn_8.Location = new Point(102, 104);
            btn_8.Margin = new Padding(2);
            btn_8.Name = "btn_8";
            btn_8.Size = new Size(40, 40);
            btn_8.TabIndex = 0;
            btn_8.Text = "8";
            btn_8.UseVisualStyleBackColor = true;
            // 
            // btn_5
            // 
            btn_5.Font = new Font("Calibri", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            btn_5.Location = new Point(102, 59);
            btn_5.Margin = new Padding(2);
            btn_5.Name = "btn_5";
            btn_5.Size = new Size(40, 40);
            btn_5.TabIndex = 0;
            btn_5.Text = "5";
            btn_5.UseVisualStyleBackColor = true;
            // 
            // btn_7
            // 
            btn_7.Font = new Font("Calibri", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            btn_7.Location = new Point(57, 104);
            btn_7.Margin = new Padding(2);
            btn_7.Name = "btn_7";
            btn_7.Size = new Size(40, 40);
            btn_7.TabIndex = 0;
            btn_7.Text = "7";
            btn_7.UseVisualStyleBackColor = true;
            // 
            // btn_4
            // 
            btn_4.Font = new Font("Calibri", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            btn_4.Location = new Point(57, 59);
            btn_4.Margin = new Padding(2);
            btn_4.Name = "btn_4";
            btn_4.Size = new Size(40, 40);
            btn_4.TabIndex = 0;
            btn_4.Text = "4";
            btn_4.UseVisualStyleBackColor = true;
            // 
            // btn_2
            // 
            btn_2.Font = new Font("Calibri", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            btn_2.Location = new Point(102, 14);
            btn_2.Margin = new Padding(2);
            btn_2.Name = "btn_2";
            btn_2.Size = new Size(40, 40);
            btn_2.TabIndex = 0;
            btn_2.Text = "2";
            btn_2.UseVisualStyleBackColor = true;
            // 
            // btn_6
            // 
            btn_6.Font = new Font("Calibri", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            btn_6.Location = new Point(12, 104);
            btn_6.Margin = new Padding(2);
            btn_6.Name = "btn_6";
            btn_6.Size = new Size(40, 40);
            btn_6.TabIndex = 0;
            btn_6.Text = "6";
            btn_6.UseVisualStyleBackColor = true;
            // 
            // btn_1
            // 
            btn_1.Font = new Font("Calibri", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            btn_1.Location = new Point(57, 14);
            btn_1.Margin = new Padding(2);
            btn_1.Name = "btn_1";
            btn_1.Size = new Size(40, 40);
            btn_1.TabIndex = 0;
            btn_1.Text = "1";
            btn_1.UseVisualStyleBackColor = true;
            // 
            // btn_3
            // 
            btn_3.Font = new Font("Calibri", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            btn_3.Location = new Point(12, 59);
            btn_3.Margin = new Padding(2);
            btn_3.Name = "btn_3";
            btn_3.Size = new Size(40, 40);
            btn_3.TabIndex = 0;
            btn_3.Text = "3";
            btn_3.UseVisualStyleBackColor = true;
            // 
            // btn_0
            // 
            btn_0.Font = new Font("Calibri", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            btn_0.Location = new Point(12, 14);
            btn_0.Margin = new Padding(2);
            btn_0.Name = "btn_0";
            btn_0.Size = new Size(40, 40);
            btn_0.TabIndex = 0;
            btn_0.Text = "0";
            btn_0.UseVisualStyleBackColor = true;
            // 
            // btn_kontrol
            // 
            btn_kontrol.Font = new Font("Calibri", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            btn_kontrol.Location = new Point(285, 188);
            btn_kontrol.Margin = new Padding(2);
            btn_kontrol.Name = "btn_kontrol";
            btn_kontrol.Size = new Size(130, 42);
            btn_kontrol.TabIndex = 3;
            btn_kontrol.Text = "Kontrol Et";
            btn_kontrol.UseVisualStyleBackColor = true;
            btn_kontrol.Click += btn_kontrol_Click;
            // 
            // pnl_soru_alani
            // 
            pnl_soru_alani.BorderStyle = BorderStyle.FixedSingle;
            pnl_soru_alani.Controls.Add(tbox_sonuc_girdi);
            pnl_soru_alani.Controls.Add(label_sol_carpan);
            pnl_soru_alani.Controls.Add(label_esittir_isaret);
            pnl_soru_alani.Controls.Add(label_sag_carpan);
            pnl_soru_alani.Controls.Add(label_x_isaret);
            pnl_soru_alani.Location = new Point(192, 72);
            pnl_soru_alani.Margin = new Padding(2);
            pnl_soru_alani.Name = "pnl_soru_alani";
            pnl_soru_alani.Size = new Size(330, 98);
            pnl_soru_alani.TabIndex = 2;
            // 
            // tbox_sonuc_girdi
            // 
            tbox_sonuc_girdi.Font = new Font("Calibri", 42F, FontStyle.Bold, GraphicsUnit.Point);
            tbox_sonuc_girdi.Location = new Point(202, 13);
            tbox_sonuc_girdi.Margin = new Padding(2);
            tbox_sonuc_girdi.MaxLength = 2;
            tbox_sonuc_girdi.Name = "tbox_sonuc_girdi";
            tbox_sonuc_girdi.PlaceholderText = "?";
            tbox_sonuc_girdi.Size = new Size(117, 76);
            tbox_sonuc_girdi.TabIndex = 1;
            tbox_sonuc_girdi.TextAlign = HorizontalAlignment.Center;
            // 
            // label_sol_carpan
            // 
            label_sol_carpan.AutoSize = true;
            label_sol_carpan.Font = new Font("Calibri", 48F, FontStyle.Bold, GraphicsUnit.Point);
            label_sol_carpan.Location = new Point(5, 10);
            label_sol_carpan.Margin = new Padding(2, 0, 2, 0);
            label_sol_carpan.Name = "label_sol_carpan";
            label_sol_carpan.Size = new Size(65, 78);
            label_sol_carpan.TabIndex = 0;
            label_sol_carpan.Text = "9";
            // 
            // label_esittir_isaret
            // 
            label_esittir_isaret.AutoSize = true;
            label_esittir_isaret.Font = new Font("Calibri", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            label_esittir_isaret.Location = new Point(163, 26);
            label_esittir_isaret.Margin = new Padding(2, 0, 2, 0);
            label_esittir_isaret.Name = "label_esittir_isaret";
            label_esittir_isaret.Size = new Size(35, 42);
            label_esittir_isaret.TabIndex = 0;
            label_esittir_isaret.Text = "=";
            // 
            // label_sag_carpan
            // 
            label_sag_carpan.AutoSize = true;
            label_sag_carpan.Font = new Font("Calibri", 48F, FontStyle.Bold, GraphicsUnit.Point);
            label_sag_carpan.Location = new Point(99, 10);
            label_sag_carpan.Margin = new Padding(2, 0, 2, 0);
            label_sag_carpan.Name = "label_sag_carpan";
            label_sag_carpan.Size = new Size(65, 78);
            label_sag_carpan.TabIndex = 0;
            label_sag_carpan.Text = "9";
            // 
            // label_x_isaret
            // 
            label_x_isaret.AutoSize = true;
            label_x_isaret.Font = new Font("Calibri", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            label_x_isaret.Location = new Point(66, 26);
            label_x_isaret.Margin = new Padding(2, 0, 2, 0);
            label_x_isaret.Name = "label_x_isaret";
            label_x_isaret.Size = new Size(34, 42);
            label_x_isaret.TabIndex = 0;
            label_x_isaret.Text = "x";
            // 
            // mStrp_ana
            // 
            mStrp_ana.ImageScalingSize = new Size(20, 20);
            mStrp_ana.Items.AddRange(new ToolStripItem[] { yeniToolStripMenuItem, sinifToolStripMenuItem });
            mStrp_ana.Location = new Point(0, 0);
            mStrp_ana.Name = "mStrp_ana";
            mStrp_ana.Padding = new Padding(5, 2, 0, 2);
            mStrp_ana.Size = new Size(787, 24);
            mStrp_ana.TabIndex = 1;
            mStrp_ana.Text = "Menu";
            // 
            // yeniToolStripMenuItem
            // 
            yeniToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { yeniTurBaşlatToolStripMenuItem });
            yeniToolStripMenuItem.Name = "yeniToolStripMenuItem";
            yeniToolStripMenuItem.Size = new Size(41, 20);
            yeniToolStripMenuItem.Text = "Yeni";
            // 
            // yeniTurBaşlatToolStripMenuItem
            // 
            yeniTurBaşlatToolStripMenuItem.Name = "yeniTurBaşlatToolStripMenuItem";
            yeniTurBaşlatToolStripMenuItem.Size = new Size(150, 22);
            yeniTurBaşlatToolStripMenuItem.Text = "Yeni Tur Başlat";
            yeniTurBaşlatToolStripMenuItem.Click += YeniTurBaslatToolStripMenuItem_Click;
            // 
            // sinifToolStripMenuItem
            // 
            sinifToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { sinifListesiToolStripMenuItem, ogrenciDurumToolStripMenuItem });
            sinifToolStripMenuItem.Name = "sinifToolStripMenuItem";
            sinifToolStripMenuItem.Size = new Size(42, 20);
            sinifToolStripMenuItem.Text = "Sınıf";
            // 
            // sinifListesiToolStripMenuItem
            // 
            sinifListesiToolStripMenuItem.Name = "sinifListesiToolStripMenuItem";
            sinifListesiToolStripMenuItem.Size = new Size(156, 22);
            sinifListesiToolStripMenuItem.Text = "Sınıf Listesi";
            sinifListesiToolStripMenuItem.Click += SinifListesiToolStripMenuItem_Click;
            // 
            // ogrenciDurumToolStripMenuItem
            // 
            ogrenciDurumToolStripMenuItem.Name = "ogrenciDurumToolStripMenuItem";
            ogrenciDurumToolStripMenuItem.Size = new Size(156, 22);
            ogrenciDurumToolStripMenuItem.Text = "Öğrenci Durum";
            ogrenciDurumToolStripMenuItem.Click += ogrenciDurumToolStripMenuItem_Click;
            // 
            // Form_Ana
            // 
            AcceptButton = btn_kontrol;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(787, 507);
            Controls.Add(pnl_ana);
            Controls.Add(mStrp_ana);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = mStrp_ana;
            Margin = new Padding(2);
            MaximumSize = new Size(1000, 598);
            MinimumSize = new Size(802, 426);
            Name = "Form_Ana";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Çarpma İşlemi Sorucu";
            pnl_ana.ResumeLayout(false);
            pnl_ana.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pctrBx_TepkiYuz).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnl_soru_sayilari.ResumeLayout(false);
            pnl_soru_sayilari.PerformLayout();
            grpbx_yanlislar.ResumeLayout(false);
            pnl_tuslar.ResumeLayout(false);
            pnl_soru_alani.ResumeLayout(false);
            pnl_soru_alani.PerformLayout();
            mStrp_ana.ResumeLayout(false);
            mStrp_ana.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private void birlerden4lereKadarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Panel pnl_ana;
        private Label label_sol_carpan;
        private TextBox tbox_sonuc_girdi;
        private Label label_esittir_isaret;
        private Label label_x_isaret;
        private Label label_sag_carpan;
        private Button btn_kontrol;
        private Panel pnl_soru_alani;
        private Panel pnl_tuslar;
        private Button btn_9;
        private Button btn_8;
        private Button btn_5;
        private Button btn_7;
        private Button btn_4;
        private Button btn_2;
        private Button btn_6;
        private Button btn_1;
        private Button btn_3;
        private Button btn_0;
        private Button btn_sil_tum;
        private Button btn_sil_son;
        private GroupBox grpbx_yanlislar;
        private ListView list_yanlislar;
        private MenuStrip mStrp_ana;
        private ToolStripMenuItem yeniToolStripMenuItem;
        private Label label_dogru_yanlis;
        private Panel pnl_soru_sayilari;
        private Label label_toplam_soru_sayisi;
        private Label label_yazi_soru_sayisi;
        private Label label_cevaplanan_sayisi;
        private Label label_yazi_cevaplanan;
        private Panel panel1;
        private Label label_dogru_sayisi;
        private Label label_yazi_dogru_sayisi;
        private Label label_yanlis_sayisi;
        private Label label_yazi_yanlis_sayisi;
        private ToolStripMenuItem sinifToolStripMenuItem;
        private ToolStripMenuItem sinifListesiToolStripMenuItem;
        private ToolStripMenuItem ogrenciDurumToolStripMenuItem;
        private Label label_adSoyad;
        private Panel panel2;
        private Label label_yuzdeIsareti;
        private Label label_yazi_basari;
        private Label label_basariYuzdesi;
        private PictureBox pctrBx_TepkiYuz;
        private ToolStripMenuItem yeniTurBaşlatToolStripMenuItem;
        private Button btn_yanlisKayit;
    }
}