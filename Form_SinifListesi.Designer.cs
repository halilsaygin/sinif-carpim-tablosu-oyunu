namespace CarpimTablosuSorucu
{
    partial class Form_SinifListesi
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label_yazi_adSoyad = new Label();
            label_ogrenciNo = new Label();
            tbox_ogrenciAdSoyad = new TextBox();
            tbox_ogrenciNo = new TextBox();
            btn_ekle = new Button();
            btn_sil = new Button();
            datagvw_liste = new DataGridView();
            panel2 = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)datagvw_liste).BeginInit();
            panel2.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // label_yazi_adSoyad
            // 
            label_yazi_adSoyad.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_yazi_adSoyad.Location = new Point(6, 9);
            label_yazi_adSoyad.Margin = new Padding(3, 6, 3, 3);
            label_yazi_adSoyad.Name = "label_yazi_adSoyad";
            label_yazi_adSoyad.Size = new Size(170, 20);
            label_yazi_adSoyad.TabIndex = 2;
            label_yazi_adSoyad.Text = "Öğrenci Ad Soyad:";
            label_yazi_adSoyad.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label_ogrenciNo
            // 
            label_ogrenciNo.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_ogrenciNo.Location = new Point(6, 41);
            label_ogrenciNo.Margin = new Padding(3, 6, 3, 0);
            label_ogrenciNo.Name = "label_ogrenciNo";
            label_ogrenciNo.Size = new Size(170, 20);
            label_ogrenciNo.TabIndex = 2;
            label_ogrenciNo.Text = "Öğrenci Nu:";
            label_ogrenciNo.TextAlign = ContentAlignment.MiddleRight;
            // 
            // tbox_ogrenciAdSoyad
            // 
            tbox_ogrenciAdSoyad.Font = new Font("Microsoft Sans Serif", 11.999999F, FontStyle.Bold, GraphicsUnit.Point);
            tbox_ogrenciAdSoyad.Location = new Point(182, 6);
            tbox_ogrenciAdSoyad.Name = "tbox_ogrenciAdSoyad";
            tbox_ogrenciAdSoyad.Size = new Size(218, 26);
            tbox_ogrenciAdSoyad.TabIndex = 3;
            // 
            // tbox_ogrenciNo
            // 
            tbox_ogrenciNo.Font = new Font("Microsoft Sans Serif", 11.999999F, FontStyle.Bold, GraphicsUnit.Point);
            tbox_ogrenciNo.Location = new Point(182, 38);
            tbox_ogrenciNo.Name = "tbox_ogrenciNo";
            tbox_ogrenciNo.Size = new Size(61, 26);
            tbox_ogrenciNo.TabIndex = 3;
            // 
            // btn_ekle
            // 
            btn_ekle.BackColor = Color.FromArgb(192, 255, 192);
            btn_ekle.Cursor = Cursors.Hand;
            btn_ekle.FlatStyle = FlatStyle.Flat;
            btn_ekle.Font = new Font("Microsoft Sans Serif", 13.8F, FontStyle.Bold, GraphicsUnit.Point);
            btn_ekle.Location = new Point(16, 14);
            btn_ekle.Margin = new Padding(3, 2, 3, 2);
            btn_ekle.Name = "btn_ekle";
            btn_ekle.Size = new Size(95, 41);
            btn_ekle.TabIndex = 5;
            btn_ekle.Text = "Ekle";
            btn_ekle.UseVisualStyleBackColor = false;
            btn_ekle.Click += btn_ekle_Click;
            // 
            // btn_sil
            // 
            btn_sil.BackColor = Color.FromArgb(255, 192, 192);
            btn_sil.Cursor = Cursors.Hand;
            btn_sil.FlatStyle = FlatStyle.Flat;
            btn_sil.Font = new Font("Microsoft Sans Serif", 13.8F, FontStyle.Bold, GraphicsUnit.Point);
            btn_sil.Location = new Point(140, 14);
            btn_sil.Margin = new Padding(3, 2, 3, 2);
            btn_sil.Name = "btn_sil";
            btn_sil.Size = new Size(95, 41);
            btn_sil.TabIndex = 5;
            btn_sil.Text = "Sil";
            btn_sil.UseVisualStyleBackColor = false;
            btn_sil.Click += btn_sil_Click;
            // 
            // datagvw_liste
            // 
            datagvw_liste.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            datagvw_liste.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            datagvw_liste.Location = new Point(47, 192);
            datagvw_liste.MultiSelect = false;
            datagvw_liste.Name = "datagvw_liste";
            datagvw_liste.ReadOnly = true;
            datagvw_liste.RowHeadersWidth = 51;
            datagvw_liste.RowTemplate.Height = 25;
            datagvw_liste.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            datagvw_liste.Size = new Size(354, 261);
            datagvw_liste.TabIndex = 6;
            datagvw_liste.CellContentClick += datagvw_liste_CellContentClick;
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(btn_sil);
            panel2.Controls.Add(btn_ekle);
            panel2.Location = new Point(95, 104);
            panel2.Name = "panel2";
            panel2.Size = new Size(259, 70);
            panel2.TabIndex = 8;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackgroundImageLayout = ImageLayout.None;
            flowLayoutPanel1.BorderStyle = BorderStyle.FixedSingle;
            flowLayoutPanel1.Controls.Add(label_yazi_adSoyad);
            flowLayoutPanel1.Controls.Add(tbox_ogrenciAdSoyad);
            flowLayoutPanel1.Controls.Add(label_ogrenciNo);
            flowLayoutPanel1.Controls.Add(tbox_ogrenciNo);
            flowLayoutPanel1.Location = new Point(20, 12);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(3);
            flowLayoutPanel1.Size = new Size(409, 74);
            flowLayoutPanel1.TabIndex = 9;
            // 
            // Form_SinifListesi
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(449, 481);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(panel2);
            Controls.Add(datagvw_liste);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximumSize = new Size(465, 520);
            MinimumSize = new Size(465, 520);
            Name = "Form_SinifListesi";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sınıf Listesi";
            ((System.ComponentModel.ISupportInitialize)datagvw_liste).EndInit();
            panel2.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label_yazi_adSoyad;
        private Label label_ogrenciNo;
        private TextBox tbox_ogrenciAdSoyad;
        private TextBox tbox_ogrenciNo;
        private Button btn_ekle;
        private Button btn_sil;
        private DataGridView datagvw_liste;
        private Panel panel2;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}