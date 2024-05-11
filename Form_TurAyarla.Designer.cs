namespace CarpimTablosuSorucu
{
    partial class Form_TurAyarla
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
            label_baslik = new Label();
            cmbx_birincilSecenek = new ComboBox();
            grpbx_turMod = new GroupBox();
            rdbtn_ogrenciBazli = new RadioButton();
            rdbtn_serbestTur = new RadioButton();
            cmbx_ikincilSecenek = new ComboBox();
            btn_tamam = new Button();
            cmbx_ogrenciSec = new ComboBox();
            grpbx_turMod.SuspendLayout();
            SuspendLayout();
            // 
            // label_baslik
            // 
            label_baslik.AutoSize = true;
            label_baslik.Font = new Font("Outfit SemiBold", 14F, FontStyle.Bold, GraphicsUnit.Point);
            label_baslik.Location = new Point(59, 11);
            label_baslik.Margin = new Padding(4, 0, 4, 0);
            label_baslik.Name = "label_baslik";
            label_baslik.Size = new Size(260, 30);
            label_baslik.TabIndex = 1;
            label_baslik.Text = "Soru Serisi Seçenekleri";
            // 
            // cmbx_birincilSecenek
            // 
            cmbx_birincilSecenek.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            cmbx_birincilSecenek.Location = new Point(15, 182);
            cmbx_birincilSecenek.Margin = new Padding(4);
            cmbx_birincilSecenek.Name = "cmbx_birincilSecenek";
            cmbx_birincilSecenek.Size = new Size(342, 36);
            cmbx_birincilSecenek.TabIndex = 2;
            cmbx_birincilSecenek.TabStop = false;
            cmbx_birincilSecenek.Text = "Seçin...";
            cmbx_birincilSecenek.SelectedIndexChanged += cmbx_birincilSecenek_SelectedIndexChanged;
            // 
            // grpbx_turMod
            // 
            grpbx_turMod.Controls.Add(rdbtn_ogrenciBazli);
            grpbx_turMod.Controls.Add(rdbtn_serbestTur);
            grpbx_turMod.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            grpbx_turMod.Location = new Point(15, 58);
            grpbx_turMod.Margin = new Padding(4);
            grpbx_turMod.Name = "grpbx_turMod";
            grpbx_turMod.Padding = new Padding(4);
            grpbx_turMod.Size = new Size(342, 98);
            grpbx_turMod.TabIndex = 3;
            grpbx_turMod.TabStop = false;
            grpbx_turMod.Text = "Tur Modu";
            // 
            // rdbtn_ogrenciBazli
            // 
            rdbtn_ogrenciBazli.AutoSize = true;
            rdbtn_ogrenciBazli.Location = new Point(178, 38);
            rdbtn_ogrenciBazli.Margin = new Padding(4);
            rdbtn_ogrenciBazli.Name = "rdbtn_ogrenciBazli";
            rdbtn_ogrenciBazli.Size = new Size(151, 32);
            rdbtn_ogrenciBazli.TabIndex = 0;
            rdbtn_ogrenciBazli.Text = "Öğrenci Bazlı";
            rdbtn_ogrenciBazli.UseVisualStyleBackColor = true;
            rdbtn_ogrenciBazli.CheckedChanged += rdbtn_ogrenciBazli_CheckedChanged;
            // 
            // rdbtn_serbestTur
            // 
            rdbtn_serbestTur.AutoSize = true;
            rdbtn_serbestTur.Checked = true;
            rdbtn_serbestTur.Location = new Point(19, 38);
            rdbtn_serbestTur.Margin = new Padding(4);
            rdbtn_serbestTur.Name = "rdbtn_serbestTur";
            rdbtn_serbestTur.Size = new Size(135, 32);
            rdbtn_serbestTur.TabIndex = 0;
            rdbtn_serbestTur.TabStop = true;
            rdbtn_serbestTur.Text = "Serbest Tur";
            rdbtn_serbestTur.UseVisualStyleBackColor = true;
            rdbtn_serbestTur.CheckedChanged += rdbtn_serbestTur_CheckedChanged;
            // 
            // cmbx_ikincilSecenek
            // 
            cmbx_ikincilSecenek.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            cmbx_ikincilSecenek.Location = new Point(15, 244);
            cmbx_ikincilSecenek.Margin = new Padding(4);
            cmbx_ikincilSecenek.Name = "cmbx_ikincilSecenek";
            cmbx_ikincilSecenek.Size = new Size(342, 36);
            cmbx_ikincilSecenek.TabIndex = 2;
            cmbx_ikincilSecenek.TabStop = false;
            cmbx_ikincilSecenek.Text = "Seçin...";
            // 
            // btn_tamam
            // 
            btn_tamam.BackColor = Color.FromArgb(192, 255, 192);
            btn_tamam.Cursor = Cursors.Hand;
            btn_tamam.FlatStyle = FlatStyle.Flat;
            btn_tamam.Font = new Font("Outfit", 16.1999989F, FontStyle.Bold, GraphicsUnit.Point);
            btn_tamam.Location = new Point(124, 368);
            btn_tamam.Margin = new Padding(4, 2, 4, 2);
            btn_tamam.Name = "btn_tamam";
            btn_tamam.Size = new Size(125, 74);
            btn_tamam.TabIndex = 4;
            btn_tamam.Text = "Tamam";
            btn_tamam.TextAlign = ContentAlignment.MiddleRight;
            btn_tamam.UseVisualStyleBackColor = false;
            btn_tamam.Click += btn_tamam_Click;
            // 
            // cmbx_ogrenciSec
            // 
            cmbx_ogrenciSec.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            cmbx_ogrenciSec.Location = new Point(15, 306);
            cmbx_ogrenciSec.Margin = new Padding(4);
            cmbx_ogrenciSec.Name = "cmbx_ogrenciSec";
            cmbx_ogrenciSec.Size = new Size(342, 36);
            cmbx_ogrenciSec.TabIndex = 2;
            cmbx_ogrenciSec.TabStop = false;
            cmbx_ogrenciSec.Text = "Öğrenci Seçin...";
            cmbx_ogrenciSec.Visible = false;
            cmbx_ogrenciSec.SelectedIndexChanged += cmbx_ogrenciSec_SelectedIndexChanged;
            // 
            // Form_TurAyarla
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(382, 478);
            Controls.Add(btn_tamam);
            Controls.Add(grpbx_turMod);
            Controls.Add(cmbx_ikincilSecenek);
            Controls.Add(cmbx_ogrenciSec);
            Controls.Add(cmbx_birincilSecenek);
            Controls.Add(label_baslik);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4);
            MinimumSize = new Size(400, 460);
            Name = "Form_TurAyarla";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Seçenek Ayarı";
            grpbx_turMod.ResumeLayout(false);
            grpbx_turMod.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label_baslik;
        private ComboBox cmbx_birincilSecenek;
        private GroupBox grpbx_turMod;
        private RadioButton rdbtn_serbestTur;
        private RadioButton rdbtn_ogrenciBazli;
        private ComboBox cmbx_ikincilSecenek;
        private Button btn_tamam;
        private ComboBox cmbx_ogrenciSec;
    }
}