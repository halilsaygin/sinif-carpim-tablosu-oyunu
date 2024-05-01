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
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label_yazi_adSoyad
            // 
            label_yazi_adSoyad.AutoSize = true;
            label_yazi_adSoyad.Font = new Font("Outfit SemiBold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_yazi_adSoyad.Location = new Point(7, 16);
            label_yazi_adSoyad.Name = "label_yazi_adSoyad";
            label_yazi_adSoyad.Size = new Size(179, 25);
            label_yazi_adSoyad.TabIndex = 3;
            label_yazi_adSoyad.Text = "Öğrenci Ad Soyad:";
            // 
            // cmbx_adSoyad
            // 
            cmbx_adSoyad.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            cmbx_adSoyad.FormattingEnabled = true;
            cmbx_adSoyad.Items.AddRange(new object[] { "Seçin" });
            cmbx_adSoyad.Location = new Point(194, 11);
            cmbx_adSoyad.Margin = new Padding(3, 4, 3, 4);
            cmbx_adSoyad.Name = "cmbx_adSoyad";
            cmbx_adSoyad.Size = new Size(313, 36);
            cmbx_adSoyad.TabIndex = 4;
            cmbx_adSoyad.Text = "Seçin...";
            // 
            // btn_bilgiGetir
            // 
            btn_bilgiGetir.BackColor = Color.FromArgb(192, 255, 255);
            btn_bilgiGetir.Cursor = Cursors.Hand;
            btn_bilgiGetir.FlatStyle = FlatStyle.Flat;
            btn_bilgiGetir.Font = new Font("Outfit", 13.8F, FontStyle.Bold, GraphicsUnit.Point);
            btn_bilgiGetir.Location = new Point(172, 70);
            btn_bilgiGetir.Name = "btn_bilgiGetir";
            btn_bilgiGetir.Size = new Size(173, 55);
            btn_bilgiGetir.TabIndex = 6;
            btn_bilgiGetir.Text = "Bilgileri Getir";
            btn_bilgiGetir.UseVisualStyleBackColor = false;
            // 
            // listbx_yanlislar
            // 
            listbx_yanlislar.Font = new Font("Outfit Medium", 11.999999F, FontStyle.Bold, GraphicsUnit.Point);
            listbx_yanlislar.FormattingEnabled = true;
            listbx_yanlislar.ItemHeight = 25;
            listbx_yanlislar.Location = new Point(26, 48);
            listbx_yanlislar.Margin = new Padding(3, 4, 3, 4);
            listbx_yanlislar.Name = "listbx_yanlislar";
            listbx_yanlislar.SelectionMode = SelectionMode.None;
            listbx_yanlislar.Size = new Size(178, 279);
            listbx_yanlislar.TabIndex = 7;
            // 
            // label_yazi_yanlislar
            // 
            label_yazi_yanlislar.AutoSize = true;
            label_yazi_yanlislar.Font = new Font("Outfit SemiBold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_yazi_yanlislar.Location = new Point(70, 9);
            label_yazi_yanlislar.Name = "label_yazi_yanlislar";
            label_yazi_yanlislar.Size = new Size(91, 25);
            label_yazi_yanlislar.TabIndex = 3;
            label_yazi_yanlislar.Text = "Yanlışlar";
            // 
            // label_yazi_eksikCarpanlar
            // 
            label_yazi_eksikCarpanlar.AutoSize = true;
            label_yazi_eksikCarpanlar.Font = new Font("Outfit SemiBold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label_yazi_eksikCarpanlar.Location = new Point(236, 12);
            label_yazi_eksikCarpanlar.Name = "label_yazi_eksikCarpanlar";
            label_yazi_eksikCarpanlar.Size = new Size(156, 25);
            label_yazi_eksikCarpanlar.TabIndex = 3;
            label_yazi_eksikCarpanlar.Text = "Kaçları bilmiyor";
            // 
            // listbx_eksikCarpanlar
            // 
            listbx_eksikCarpanlar.Font = new Font("Outfit Medium", 11.999999F, FontStyle.Bold, GraphicsUnit.Point);
            listbx_eksikCarpanlar.FormattingEnabled = true;
            listbx_eksikCarpanlar.ItemHeight = 25;
            listbx_eksikCarpanlar.Location = new Point(225, 48);
            listbx_eksikCarpanlar.Margin = new Padding(3, 4, 3, 4);
            listbx_eksikCarpanlar.Name = "listbx_eksikCarpanlar";
            listbx_eksikCarpanlar.SelectionMode = SelectionMode.None;
            listbx_eksikCarpanlar.Size = new Size(178, 279);
            listbx_eksikCarpanlar.TabIndex = 7;
            // 
            // panel1
            // 
            panel1.Controls.Add(listbx_eksikCarpanlar);
            panel1.Controls.Add(label_yazi_yanlislar);
            panel1.Controls.Add(listbx_yanlislar);
            panel1.Controls.Add(label_yazi_eksikCarpanlar);
            panel1.Location = new Point(64, 174);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(425, 351);
            panel1.TabIndex = 8;
            // 
            // panel2
            // 
            panel2.Controls.Add(btn_bilgiGetir);
            panel2.Controls.Add(label_yazi_adSoyad);
            panel2.Controls.Add(cmbx_adSoyad);
            panel2.Location = new Point(14, 16);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(525, 142);
            panel2.TabIndex = 9;
            // 
            // Form_OgrenciDurum
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(562, 543);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximumSize = new Size(580, 590);
            MinimumSize = new Size(580, 590);
            Name = "Form_OgrenciDurum";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Öğrenci Durumu Bilgileri";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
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
    }
}