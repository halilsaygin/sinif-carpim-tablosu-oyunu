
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
            tumTabloSorToolStripMenuItem = new ToolStripMenuItem();
            dahilEt100SoruToolStripMenuItem = new ToolStripMenuItem();
            sıfır0DahilEtme81SoruToolStripMenuItem = new ToolStripMenuItem();
            ayarlanmisSeriSorToolStripMenuItem = new ToolStripMenuItem();
            sadece1lerden4lereKadarToolStripMenuItem = new ToolStripMenuItem();
            sadece5lerden9laraKadarToolStripMenuItem = new ToolStripMenuItem();
            ozelSeriSecToolStripMenuItem = new ToolStripMenuItem();
            pnl_ana.SuspendLayout();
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
            pnl_ana.Controls.Add(panel1);
            pnl_ana.Controls.Add(pnl_soru_sayilari);
            pnl_ana.Controls.Add(label_dogru_yanlis);
            pnl_ana.Controls.Add(grpbx_yanlislar);
            pnl_ana.Controls.Add(pnl_tuslar);
            pnl_ana.Controls.Add(btn_kontrol);
            pnl_ana.Controls.Add(pnl_soru_alani);
            pnl_ana.Location = new Point(13, 37);
            pnl_ana.Name = "pnl_ana";
            pnl_ana.Size = new Size(958, 428);
            pnl_ana.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(label_yanlis_sayisi);
            panel1.Controls.Add(label_dogru_sayisi);
            panel1.Controls.Add(label_yazi_yanlis_sayisi);
            panel1.Controls.Add(label_yazi_dogru_sayisi);
            panel1.Location = new Point(21, 356);
            panel1.Name = "panel1";
            panel1.Size = new Size(295, 53);
            panel1.TabIndex = 8;
            // 
            // label_yanlis_sayisi
            // 
            label_yanlis_sayisi.AutoSize = true;
            label_yanlis_sayisi.BackColor = SystemColors.ControlLightLight;
            label_yanlis_sayisi.BorderStyle = BorderStyle.FixedSingle;
            label_yanlis_sayisi.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_yanlis_sayisi.Location = new Point(237, 14);
            label_yanlis_sayisi.Name = "label_yanlis_sayisi";
            label_yanlis_sayisi.Size = new Size(42, 27);
            label_yanlis_sayisi.TabIndex = 0;
            label_yanlis_sayisi.Text = "99";
            // 
            // label_dogru_sayisi
            // 
            label_dogru_sayisi.AutoSize = true;
            label_dogru_sayisi.BackColor = SystemColors.ControlLightLight;
            label_dogru_sayisi.BorderStyle = BorderStyle.FixedSingle;
            label_dogru_sayisi.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_dogru_sayisi.Location = new Point(102, 14);
            label_dogru_sayisi.Name = "label_dogru_sayisi";
            label_dogru_sayisi.Size = new Size(42, 27);
            label_dogru_sayisi.TabIndex = 0;
            label_dogru_sayisi.Text = "99";
            // 
            // label_yazi_yanlis_sayisi
            // 
            label_yazi_yanlis_sayisi.AutoSize = true;
            label_yazi_yanlis_sayisi.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_yazi_yanlis_sayisi.Location = new Point(147, 14);
            label_yazi_yanlis_sayisi.Name = "label_yazi_yanlis_sayisi";
            label_yazi_yanlis_sayisi.Size = new Size(86, 25);
            label_yazi_yanlis_sayisi.TabIndex = 0;
            label_yazi_yanlis_sayisi.Text = "yanlış:";
            // 
            // label_yazi_dogru_sayisi
            // 
            label_yazi_dogru_sayisi.AutoSize = true;
            label_yazi_dogru_sayisi.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_yazi_dogru_sayisi.Location = new Point(12, 14);
            label_yazi_dogru_sayisi.Name = "label_yazi_dogru_sayisi";
            label_yazi_dogru_sayisi.Size = new Size(86, 25);
            label_yazi_dogru_sayisi.TabIndex = 0;
            label_yazi_dogru_sayisi.Text = "doğru:";
            // 
            // pnl_soru_sayilari
            // 
            pnl_soru_sayilari.Controls.Add(label_cevaplanan_sayisi);
            pnl_soru_sayilari.Controls.Add(label_toplam_soru_sayisi);
            pnl_soru_sayilari.Controls.Add(label_yazi_soru_sayisi);
            pnl_soru_sayilari.Controls.Add(label_yazi_cevaplanan);
            pnl_soru_sayilari.Location = new Point(340, 356);
            pnl_soru_sayilari.Name = "pnl_soru_sayilari";
            pnl_soru_sayilari.Size = new Size(407, 53);
            pnl_soru_sayilari.TabIndex = 7;
            // 
            // label_cevaplanan_sayisi
            // 
            label_cevaplanan_sayisi.AutoSize = true;
            label_cevaplanan_sayisi.BackColor = SystemColors.ControlLightLight;
            label_cevaplanan_sayisi.BorderStyle = BorderStyle.FixedSingle;
            label_cevaplanan_sayisi.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_cevaplanan_sayisi.Location = new Point(162, 14);
            label_cevaplanan_sayisi.Name = "label_cevaplanan_sayisi";
            label_cevaplanan_sayisi.Size = new Size(42, 27);
            label_cevaplanan_sayisi.TabIndex = 0;
            label_cevaplanan_sayisi.Text = "99";
            // 
            // label_toplam_soru_sayisi
            // 
            label_toplam_soru_sayisi.AutoSize = true;
            label_toplam_soru_sayisi.BackColor = SystemColors.ControlLightLight;
            label_toplam_soru_sayisi.BorderStyle = BorderStyle.FixedSingle;
            label_toplam_soru_sayisi.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_toplam_soru_sayisi.Location = new Point(324, 14);
            label_toplam_soru_sayisi.Name = "label_toplam_soru_sayisi";
            label_toplam_soru_sayisi.Size = new Size(56, 27);
            label_toplam_soru_sayisi.TabIndex = 0;
            label_toplam_soru_sayisi.Text = "100";
            // 
            // label_yazi_soru_sayisi
            // 
            label_yazi_soru_sayisi.AutoSize = true;
            label_yazi_soru_sayisi.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_yazi_soru_sayisi.Location = new Point(219, 14);
            label_yazi_soru_sayisi.Name = "label_yazi_soru_sayisi";
            label_yazi_soru_sayisi.Size = new Size(98, 25);
            label_yazi_soru_sayisi.TabIndex = 0;
            label_yazi_soru_sayisi.Text = "toplam:";
            // 
            // label_yazi_cevaplanan
            // 
            label_yazi_cevaplanan.AutoSize = true;
            label_yazi_cevaplanan.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_yazi_cevaplanan.Location = new Point(14, 14);
            label_yazi_cevaplanan.Name = "label_yazi_cevaplanan";
            label_yazi_cevaplanan.Size = new Size(146, 25);
            label_yazi_cevaplanan.TabIndex = 0;
            label_yazi_cevaplanan.Text = "cevaplanan:";
            // 
            // label_dogru_yanlis
            // 
            label_dogru_yanlis.AutoSize = true;
            label_dogru_yanlis.Font = new Font("Verdana", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label_dogru_yanlis.Location = new Point(127, 273);
            label_dogru_yanlis.Name = "label_dogru_yanlis";
            label_dogru_yanlis.Size = new Size(137, 36);
            label_dogru_yanlis.TabIndex = 6;
            label_dogru_yanlis.Text = "DOĞRU";
            label_dogru_yanlis.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpbx_yanlislar
            // 
            grpbx_yanlislar.Controls.Add(list_yanlislar);
            grpbx_yanlislar.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point);
            grpbx_yanlislar.Location = new Point(672, 15);
            grpbx_yanlislar.Name = "grpbx_yanlislar";
            grpbx_yanlislar.Size = new Size(257, 335);
            grpbx_yanlislar.TabIndex = 5;
            grpbx_yanlislar.TabStop = false;
            grpbx_yanlislar.Text = "Yanlışlar";
            // 
            // list_yanlislar
            // 
            list_yanlislar.Font = new Font("Calibri", 13.8F, FontStyle.Bold, GraphicsUnit.Point);
            list_yanlislar.Location = new Point(13, 33);
            list_yanlislar.Name = "list_yanlislar";
            list_yanlislar.Size = new Size(231, 286);
            list_yanlislar.TabIndex = 0;
            list_yanlislar.UseCompatibleStateImageBehavior = false;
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
            pnl_tuslar.Location = new Point(447, 27);
            pnl_tuslar.Name = "pnl_tuslar";
            pnl_tuslar.Size = new Size(194, 255);
            pnl_tuslar.TabIndex = 4;
            // 
            // btn_sil_tum
            // 
            btn_sil_tum.Font = new Font("Calibri", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            btn_sil_tum.Location = new Point(127, 186);
            btn_sil_tum.Name = "btn_sil_tum";
            btn_sil_tum.Size = new Size(50, 50);
            btn_sil_tum.TabIndex = 0;
            btn_sil_tum.Text = "C";
            btn_sil_tum.UseVisualStyleBackColor = true;
            btn_sil_tum.Click += btn_sil_tum_Click;
            // 
            // btn_sil_son
            // 
            btn_sil_son.Font = new Font("Calibri", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            btn_sil_son.Location = new Point(71, 186);
            btn_sil_son.Name = "btn_sil_son";
            btn_sil_son.Size = new Size(50, 50);
            btn_sil_son.TabIndex = 0;
            btn_sil_son.Text = "<";
            btn_sil_son.UseVisualStyleBackColor = true;
            btn_sil_son.Click += btn_sil_son_Click;
            // 
            // btn_9
            // 
            btn_9.Font = new Font("Calibri", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            btn_9.Location = new Point(15, 186);
            btn_9.Name = "btn_9";
            btn_9.Size = new Size(50, 50);
            btn_9.TabIndex = 0;
            btn_9.Text = "9";
            btn_9.UseVisualStyleBackColor = true;
            // 
            // btn_8
            // 
            btn_8.Font = new Font("Calibri", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            btn_8.Location = new Point(127, 130);
            btn_8.Name = "btn_8";
            btn_8.Size = new Size(50, 50);
            btn_8.TabIndex = 0;
            btn_8.Text = "8";
            btn_8.UseVisualStyleBackColor = true;
            // 
            // btn_5
            // 
            btn_5.Font = new Font("Calibri", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            btn_5.Location = new Point(127, 74);
            btn_5.Name = "btn_5";
            btn_5.Size = new Size(50, 50);
            btn_5.TabIndex = 0;
            btn_5.Text = "5";
            btn_5.UseVisualStyleBackColor = true;
            // 
            // btn_7
            // 
            btn_7.Font = new Font("Calibri", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            btn_7.Location = new Point(71, 130);
            btn_7.Name = "btn_7";
            btn_7.Size = new Size(50, 50);
            btn_7.TabIndex = 0;
            btn_7.Text = "7";
            btn_7.UseVisualStyleBackColor = true;
            // 
            // btn_4
            // 
            btn_4.Font = new Font("Calibri", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            btn_4.Location = new Point(71, 74);
            btn_4.Name = "btn_4";
            btn_4.Size = new Size(50, 50);
            btn_4.TabIndex = 0;
            btn_4.Text = "4";
            btn_4.UseVisualStyleBackColor = true;
            // 
            // btn_2
            // 
            btn_2.Font = new Font("Calibri", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            btn_2.Location = new Point(127, 18);
            btn_2.Name = "btn_2";
            btn_2.Size = new Size(50, 50);
            btn_2.TabIndex = 0;
            btn_2.Text = "2";
            btn_2.UseVisualStyleBackColor = true;
            // 
            // btn_6
            // 
            btn_6.Font = new Font("Calibri", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            btn_6.Location = new Point(15, 130);
            btn_6.Name = "btn_6";
            btn_6.Size = new Size(50, 50);
            btn_6.TabIndex = 0;
            btn_6.Text = "6";
            btn_6.UseVisualStyleBackColor = true;
            // 
            // btn_1
            // 
            btn_1.Font = new Font("Calibri", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            btn_1.Location = new Point(71, 18);
            btn_1.Name = "btn_1";
            btn_1.Size = new Size(50, 50);
            btn_1.TabIndex = 0;
            btn_1.Text = "1";
            btn_1.UseVisualStyleBackColor = true;
            // 
            // btn_3
            // 
            btn_3.Font = new Font("Calibri", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            btn_3.Location = new Point(15, 74);
            btn_3.Name = "btn_3";
            btn_3.Size = new Size(50, 50);
            btn_3.TabIndex = 0;
            btn_3.Text = "3";
            btn_3.UseVisualStyleBackColor = true;
            // 
            // btn_0
            // 
            btn_0.Font = new Font("Calibri", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            btn_0.Location = new Point(15, 18);
            btn_0.Name = "btn_0";
            btn_0.Size = new Size(50, 50);
            btn_0.TabIndex = 0;
            btn_0.Text = "0";
            btn_0.UseVisualStyleBackColor = true;
            // 
            // btn_kontrol
            // 
            btn_kontrol.Font = new Font("Calibri", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            btn_kontrol.Location = new Point(112, 179);
            btn_kontrol.Name = "btn_kontrol";
            btn_kontrol.Size = new Size(162, 53);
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
            pnl_soru_alani.Location = new Point(21, 27);
            pnl_soru_alani.Name = "pnl_soru_alani";
            pnl_soru_alani.Size = new Size(406, 122);
            pnl_soru_alani.TabIndex = 2;
            // 
            // tbox_sonuc_girdi
            // 
            tbox_sonuc_girdi.Font = new Font("Calibri", 28.2F, FontStyle.Bold, GraphicsUnit.Point);
            tbox_sonuc_girdi.Location = new Point(255, 27);
            tbox_sonuc_girdi.MaxLength = 2;
            tbox_sonuc_girdi.Name = "tbox_sonuc_girdi";
            tbox_sonuc_girdi.PlaceholderText = "Sonuç";
            tbox_sonuc_girdi.Size = new Size(123, 65);
            tbox_sonuc_girdi.TabIndex = 1;
            tbox_sonuc_girdi.TextAlign = HorizontalAlignment.Center;
            // 
            // label_sol_carpan
            // 
            label_sol_carpan.AutoSize = true;
            label_sol_carpan.Font = new Font("Calibri", 36F, FontStyle.Bold, GraphicsUnit.Point);
            label_sol_carpan.Location = new Point(19, 18);
            label_sol_carpan.Name = "label_sol_carpan";
            label_sol_carpan.Size = new Size(62, 73);
            label_sol_carpan.TabIndex = 0;
            label_sol_carpan.Text = "9";
            // 
            // label_esittir_isaret
            // 
            label_esittir_isaret.AutoSize = true;
            label_esittir_isaret.Font = new Font("Calibri", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            label_esittir_isaret.Location = new Point(204, 28);
            label_esittir_isaret.Name = "label_esittir_isaret";
            label_esittir_isaret.Size = new Size(45, 54);
            label_esittir_isaret.TabIndex = 0;
            label_esittir_isaret.Text = "=";
            // 
            // label_sag_carpan
            // 
            label_sag_carpan.AutoSize = true;
            label_sag_carpan.Font = new Font("Calibri", 36F, FontStyle.Bold, GraphicsUnit.Point);
            label_sag_carpan.Location = new Point(136, 18);
            label_sag_carpan.Name = "label_sag_carpan";
            label_sag_carpan.Size = new Size(62, 73);
            label_sag_carpan.TabIndex = 0;
            label_sag_carpan.Text = "9";
            // 
            // label_x_isaret
            // 
            label_x_isaret.AutoSize = true;
            label_x_isaret.Font = new Font("Calibri", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            label_x_isaret.Location = new Point(87, 24);
            label_x_isaret.Name = "label_x_isaret";
            label_x_isaret.Size = new Size(43, 54);
            label_x_isaret.TabIndex = 0;
            label_x_isaret.Text = "x";
            // 
            // mStrp_ana
            // 
            mStrp_ana.ImageScalingSize = new Size(20, 20);
            mStrp_ana.Items.AddRange(new ToolStripItem[] { yeniToolStripMenuItem });
            mStrp_ana.Location = new Point(0, 0);
            mStrp_ana.Name = "mStrp_ana";
            mStrp_ana.Size = new Size(982, 28);
            mStrp_ana.TabIndex = 1;
            mStrp_ana.Text = "Menu";
            // 
            // yeniToolStripMenuItem
            // 
            yeniToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { tumTabloSorToolStripMenuItem, ayarlanmisSeriSorToolStripMenuItem });
            yeniToolStripMenuItem.Name = "yeniToolStripMenuItem";
            yeniToolStripMenuItem.Size = new Size(50, 24);
            yeniToolStripMenuItem.Text = "Yeni";
            // 
            // tumTabloSorToolStripMenuItem
            // 
            tumTabloSorToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { dahilEt100SoruToolStripMenuItem, sıfır0DahilEtme81SoruToolStripMenuItem });
            tumTabloSorToolStripMenuItem.Name = "tumTabloSorToolStripMenuItem";
            tumTabloSorToolStripMenuItem.Size = new Size(220, 26);
            tumTabloSorToolStripMenuItem.Text = "Tüm Tablo Seri Sor ";
            // 
            // dahilEt100SoruToolStripMenuItem
            // 
            dahilEt100SoruToolStripMenuItem.Name = "dahilEt100SoruToolStripMenuItem";
            dahilEt100SoruToolStripMenuItem.Size = new Size(279, 26);
            dahilEt100SoruToolStripMenuItem.Text = "Sıfır (0) dahil et (90 soru)";
            dahilEt100SoruToolStripMenuItem.Click += dahilEt100SoruToolStripMenuItem_Click;
            // 
            // sıfır0DahilEtme81SoruToolStripMenuItem
            // 
            sıfır0DahilEtme81SoruToolStripMenuItem.Name = "sıfır0DahilEtme81SoruToolStripMenuItem";
            sıfır0DahilEtme81SoruToolStripMenuItem.Size = new Size(279, 26);
            sıfır0DahilEtme81SoruToolStripMenuItem.Text = "Sıfır (0) dahil etme (81 Soru)";
            sıfır0DahilEtme81SoruToolStripMenuItem.Click += sıfır0DahilEtme81SoruToolStripMenuItem_Click;
            // 
            // ayarlanmisSeriSorToolStripMenuItem
            // 
            ayarlanmisSeriSorToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { sadece1lerden4lereKadarToolStripMenuItem, sadece5lerden9laraKadarToolStripMenuItem, ozelSeriSecToolStripMenuItem });
            ayarlanmisSeriSorToolStripMenuItem.Name = "ayarlanmisSeriSorToolStripMenuItem";
            ayarlanmisSeriSorToolStripMenuItem.Size = new Size(220, 26);
            ayarlanmisSeriSorToolStripMenuItem.Text = "Ayarlanmış Seri Sor";
            // 
            // sadece1lerden4lereKadarToolStripMenuItem
            // 
            sadece1lerden4lereKadarToolStripMenuItem.Name = "sadece1lerden4lereKadarToolStripMenuItem";
            sadece1lerden4lereKadarToolStripMenuItem.Size = new Size(278, 26);
            sadece1lerden4lereKadarToolStripMenuItem.Text = "Sadece 1'lerden 4'lere kadar";
            sadece1lerden4lereKadarToolStripMenuItem.Click += sadece1lerden4lereKadarToolStripMenuItem_Click;
            // 
            // sadece5lerden9laraKadarToolStripMenuItem
            // 
            sadece5lerden9laraKadarToolStripMenuItem.Name = "sadece5lerden9laraKadarToolStripMenuItem";
            sadece5lerden9laraKadarToolStripMenuItem.Size = new Size(278, 26);
            sadece5lerden9laraKadarToolStripMenuItem.Text = "Sadece 5'lerden 9'lara kadar";
            sadece5lerden9laraKadarToolStripMenuItem.Click += sadece5lerden9laraKadarToolStripMenuItem_Click;
            // 
            // ozelSeriSecToolStripMenuItem
            // 
            ozelSeriSecToolStripMenuItem.Name = "ozelSeriSecToolStripMenuItem";
            ozelSeriSecToolStripMenuItem.Size = new Size(278, 26);
            ozelSeriSecToolStripMenuItem.Text = "Özel Seri Seç";
            ozelSeriSecToolStripMenuItem.Click += ozelSeriSecToolStripMenuItem_Click;
            // 
            // Form_Ana
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(982, 478);
            Controls.Add(pnl_ana);
            Controls.Add(mStrp_ana);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = mStrp_ana;
            MaximumSize = new Size(1000, 525);
            MinimumSize = new Size(1000, 525);
            Name = "Form_Ana";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Çarpma İşlemi Sorucu";
            pnl_ana.ResumeLayout(false);
            pnl_ana.PerformLayout();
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
        private ToolStripMenuItem tumTabloSorToolStripMenuItem;
        private ToolStripMenuItem dahilEt100SoruToolStripMenuItem;
        private ToolStripMenuItem sıfır0DahilEtme81SoruToolStripMenuItem;
        private ToolStripMenuItem ayarlanmisSeriSorToolStripMenuItem;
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
        private ToolStripItem birlerden4lereKadarToolStripMenuItem;
        private ToolStripItem beslerden9laraKadarToolStripMenuItem;
        private ToolStripMenuItem sadece1lerden4lereKadarToolStripMenuItem;
        private ToolStripMenuItem sadece5lerden9laraKadarToolStripMenuItem;
        private ToolStripMenuItem özelSeriSeçToolStripMenuItem;
        private ToolStripMenuItem ozelSeriSecToolStripMenuItem;
    }
}