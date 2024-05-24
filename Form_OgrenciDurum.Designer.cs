namespace CarpimTablosuSorucu
{
    partial class Form_OgrenciDurum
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
            cmbx_adSoyad = new ComboBox();
            btn_bilgiGetir = new Button();
            listbx_yanlislar = new ListBox();
            label_yazi_yanlislar = new Label();
            label_yazi_eksikCarpanlar = new Label();
            listbx_eksikCarpanlar = new ListBox();
            panel1 = new Panel();
            panel2 = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // label_yazi_adSoyad
            // 
            label_yazi_adSoyad.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_yazi_adSoyad.Location = new Point(8, 8);
            label_yazi_adSoyad.Margin = new Padding(3, 3, 1, 3);
            label_yazi_adSoyad.Name = "label_yazi_adSoyad";
            label_yazi_adSoyad.Size = new Size(170, 29);
            label_yazi_adSoyad.TabIndex = 3;
            label_yazi_adSoyad.Text = "Öğrenci Ad Soyad:";
            label_yazi_adSoyad.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cmbx_adSoyad
            // 
            cmbx_adSoyad.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            cmbx_adSoyad.FormattingEnabled = true;
            cmbx_adSoyad.Items.AddRange(new object[] { "Seçin" });
            cmbx_adSoyad.Location = new Point(182, 8);
            cmbx_adSoyad.Name = "cmbx_adSoyad";
            cmbx_adSoyad.Size = new Size(251, 29);
            cmbx_adSoyad.TabIndex = 4;
            cmbx_adSoyad.Text = "Seçin...";
            cmbx_adSoyad.SelectedIndexChanged += cmbx_adSoyad_SelectedIndexChanged;
            // 
            // btn_bilgiGetir
            // 
            btn_bilgiGetir.AutoSize = true;
            btn_bilgiGetir.BackColor = Color.FromArgb(192, 255, 255);
            btn_bilgiGetir.Cursor = Cursors.Hand;
            btn_bilgiGetir.FlatStyle = FlatStyle.Flat;
            btn_bilgiGetir.Font = new Font("Microsoft Sans Serif", 14.2499981F, FontStyle.Bold, GraphicsUnit.Point);
            btn_bilgiGetir.Location = new Point(127, 58);
            btn_bilgiGetir.Margin = new Padding(2);
            btn_bilgiGetir.Name = "btn_bilgiGetir";
            btn_bilgiGetir.Size = new Size(172, 44);
            btn_bilgiGetir.TabIndex = 6;
            btn_bilgiGetir.Text = "Bilgileri Getir";
            btn_bilgiGetir.UseVisualStyleBackColor = false;
            btn_bilgiGetir.Click += btn_bilgiGetir_Click;
            // 
            // listbx_yanlislar
            // 
            listbx_yanlislar.Font = new Font("Microsoft Sans Serif", 11.999999F, FontStyle.Bold, GraphicsUnit.Point);
            listbx_yanlislar.FormattingEnabled = true;
            listbx_yanlislar.ItemHeight = 20;
            listbx_yanlislar.Location = new Point(21, 38);
            listbx_yanlislar.Margin = new Padding(2, 3, 2, 3);
            listbx_yanlislar.Name = "listbx_yanlislar";
            listbx_yanlislar.SelectionMode = SelectionMode.None;
            listbx_yanlislar.Size = new Size(143, 224);
            listbx_yanlislar.TabIndex = 7;
            // 
            // label_yazi_yanlislar
            // 
            label_yazi_yanlislar.AutoSize = true;
            label_yazi_yanlislar.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_yazi_yanlislar.Location = new Point(56, 7);
            label_yazi_yanlislar.Margin = new Padding(2, 0, 2, 0);
            label_yazi_yanlislar.Name = "label_yazi_yanlislar";
            label_yazi_yanlislar.Size = new Size(78, 20);
            label_yazi_yanlislar.TabIndex = 3;
            label_yazi_yanlislar.Text = "Yanlışlar";
            // 
            // label_yazi_eksikCarpanlar
            // 
            label_yazi_eksikCarpanlar.AutoSize = true;
            label_yazi_eksikCarpanlar.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_yazi_eksikCarpanlar.Location = new Point(189, 10);
            label_yazi_eksikCarpanlar.Margin = new Padding(2, 0, 2, 0);
            label_yazi_eksikCarpanlar.Name = "label_yazi_eksikCarpanlar";
            label_yazi_eksikCarpanlar.Size = new Size(128, 20);
            label_yazi_eksikCarpanlar.TabIndex = 3;
            label_yazi_eksikCarpanlar.Text = "Kaçları bilmiyor";
            // 
            // listbx_eksikCarpanlar
            // 
            listbx_eksikCarpanlar.Font = new Font("Microsoft Sans Serif", 11.999999F, FontStyle.Bold, GraphicsUnit.Point);
            listbx_eksikCarpanlar.FormattingEnabled = true;
            listbx_eksikCarpanlar.ItemHeight = 20;
            listbx_eksikCarpanlar.Location = new Point(180, 38);
            listbx_eksikCarpanlar.Margin = new Padding(2, 3, 2, 3);
            listbx_eksikCarpanlar.Name = "listbx_eksikCarpanlar";
            listbx_eksikCarpanlar.SelectionMode = SelectionMode.None;
            listbx_eksikCarpanlar.Size = new Size(143, 224);
            listbx_eksikCarpanlar.TabIndex = 7;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(listbx_eksikCarpanlar);
            panel1.Controls.Add(label_yazi_yanlislar);
            panel1.Controls.Add(listbx_yanlislar);
            panel1.Controls.Add(label_yazi_eksikCarpanlar);
            panel1.Location = new Point(68, 139);
            panel1.Margin = new Padding(2, 3, 2, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(340, 281);
            panel1.TabIndex = 8;
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(flowLayoutPanel1);
            panel2.Controls.Add(btn_bilgiGetir);
            panel2.Location = new Point(11, 13);
            panel2.Margin = new Padding(2, 3, 2, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(455, 114);
            panel2.TabIndex = 9;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(label_yazi_adSoyad);
            flowLayoutPanel1.Controls.Add(cmbx_adSoyad);
            flowLayoutPanel1.Location = new Point(3, 3);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(5);
            flowLayoutPanel1.Size = new Size(449, 44);
            flowLayoutPanel1.TabIndex = 10;
            // 
            // Form_OgrenciDurum
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoSize = true;
            ClientSize = new Size(478, 441);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(2, 3, 2, 3);
            MaximumSize = new Size(494, 480);
            MinimumSize = new Size(494, 480);
            Name = "Form_OgrenciDurum";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Öğrenci Durumu Bilgileri";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label_yazi_adSoyad;
        private ComboBox cmbx_adSoyad;
        private Button btn_bilgiGetir;
        private ListBox listbx_yanlislar;
        private Label label_yazi_yanlislar;
        private Label label_yazi_eksikCarpanlar;
        private ListBox listbx_eksikCarpanlar;
        private Panel panel1;
        private Panel panel2;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}