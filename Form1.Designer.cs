namespace YMH219_Translator
{
    partial class Form1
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
            components = new System.ComponentModel.Container();
            pnlUst = new Panel();
            lblAltBaslik = new Label();
            lblBaslik = new Label();
            pnlDurum = new Panel();
            lblDurum = new Label();
            pnlGecmis = new Panel();
            btnGecmisTemizle = new Button();
            lstGecmis = new ListBox();
            lblGecmisBaslik = new Label();
            pnlAna = new Panel();
            btnSesliOku = new Button();
            btnTemizle = new Button();
            btnCevir = new Button();
            txtCeviriSonucu = new TextBox();
            lblCikti = new Label();
            txtKaynakMetin = new TextBox();
            lblGiris = new Label();
            cmbHedefDil = new ComboBox();
            lblHedefDil = new Label();
            btnDegistir = new Button();
            cmbKaynakDil = new ComboBox();
            lblKaynakDil = new Label();
            pnlUst.SuspendLayout();
            pnlDurum.SuspendLayout();
            pnlGecmis.SuspendLayout();
            pnlAna.SuspendLayout();
            SuspendLayout();
            // 
            // pnlUst  (üst başlık şeridi)
            // 
            pnlUst.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlUst.BackColor = Color.FromArgb(37, 99, 235);
            pnlUst.Controls.Add(lblAltBaslik);
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(1040, 66);
            pnlUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 15.5F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(20, 10);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(287, 30);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Çok Dilli Sözlük & Çeviri";
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.AutoSize = true;
            lblAltBaslik.Font = new Font("Segoe UI", 8.5F);
            lblAltBaslik.ForeColor = Color.FromArgb(191, 219, 254);
            lblAltBaslik.Location = new Point(22, 42);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(378, 15);
            lblAltBaslik.TabIndex = 1;
            lblAltBaslik.Text = "YMH 219 • Nesne Tabanlı Programlama • Çeviri kaynağı: MyMemory API";
            // 
            // pnlDurum  (alt durum çubuğu)
            // 
            pnlDurum.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlDurum.BackColor = Color.White;
            pnlDurum.Controls.Add(lblDurum);
            pnlDurum.Location = new Point(0, 628);
            pnlDurum.Name = "pnlDurum";
            pnlDurum.Size = new Size(1040, 32);
            pnlDurum.TabIndex = 3;
            // 
            // lblDurum
            // 
            lblDurum.Dock = DockStyle.Fill;
            lblDurum.Font = new Font("Segoe UI", 9F);
            lblDurum.ForeColor = Color.FromArgb(100, 116, 139);
            lblDurum.Location = new Point(0, 0);
            lblDurum.Name = "lblDurum";
            lblDurum.Padding = new Padding(14, 0, 0, 0);
            lblDurum.Size = new Size(1040, 32);
            lblDurum.TabIndex = 0;
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlGecmis  (sağ taraf: çeviri geçmişi)
            // 
            pnlGecmis.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            pnlGecmis.BackColor = Color.White;
            pnlGecmis.Controls.Add(btnGecmisTemizle);
            pnlGecmis.Controls.Add(lstGecmis);
            pnlGecmis.Controls.Add(lblGecmisBaslik);
            pnlGecmis.Location = new Point(710, 66);
            pnlGecmis.Name = "pnlGecmis";
            pnlGecmis.Size = new Size(330, 562);
            pnlGecmis.TabIndex = 2;
            // 
            // lblGecmisBaslik
            // 
            lblGecmisBaslik.AutoSize = true;
            lblGecmisBaslik.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblGecmisBaslik.ForeColor = Color.FromArgb(15, 23, 42);
            lblGecmisBaslik.Location = new Point(16, 16);
            lblGecmisBaslik.Name = "lblGecmisBaslik";
            lblGecmisBaslik.Size = new Size(120, 20);
            lblGecmisBaslik.TabIndex = 0;
            lblGecmisBaslik.Text = "Çeviri Geçmişi";
            // 
            // lstGecmis
            // 
            lstGecmis.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstGecmis.BackColor = Color.White;
            lstGecmis.BorderStyle = BorderStyle.FixedSingle;
            lstGecmis.Font = new Font("Segoe UI", 9F);
            lstGecmis.FormattingEnabled = true;
            lstGecmis.IntegralHeight = false;
            lstGecmis.ItemHeight = 15;
            lstGecmis.Location = new Point(16, 48);
            lstGecmis.Name = "lstGecmis";
            lstGecmis.Size = new Size(298, 454);
            lstGecmis.TabIndex = 1;
            lstGecmis.DoubleClick += lstGecmis_DoubleClick;
            // 
            // btnGecmisTemizle
            // 
            btnGecmisTemizle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnGecmisTemizle.BackColor = Color.White;
            btnGecmisTemizle.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnGecmisTemizle.FlatStyle = FlatStyle.Flat;
            btnGecmisTemizle.Font = new Font("Segoe UI", 9.5F);
            btnGecmisTemizle.ForeColor = Color.FromArgb(15, 23, 42);
            btnGecmisTemizle.Location = new Point(16, 514);
            btnGecmisTemizle.Name = "btnGecmisTemizle";
            btnGecmisTemizle.Size = new Size(298, 34);
            btnGecmisTemizle.TabIndex = 2;
            btnGecmisTemizle.Text = "Geçmişi Temizle";
            btnGecmisTemizle.UseVisualStyleBackColor = false;
            btnGecmisTemizle.Click += btnGecmisTemizle_Click;
            // 
            // pnlAna  (sol/orta alan: çeviri paneli)
            // 
            pnlAna.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlAna.BackColor = Color.FromArgb(241, 245, 249);
            pnlAna.Controls.Add(btnSesliOku);
            pnlAna.Controls.Add(btnTemizle);
            pnlAna.Controls.Add(btnCevir);
            pnlAna.Controls.Add(txtCeviriSonucu);
            pnlAna.Controls.Add(lblCikti);
            pnlAna.Controls.Add(txtKaynakMetin);
            pnlAna.Controls.Add(lblGiris);
            pnlAna.Controls.Add(cmbHedefDil);
            pnlAna.Controls.Add(lblHedefDil);
            pnlAna.Controls.Add(btnDegistir);
            pnlAna.Controls.Add(cmbKaynakDil);
            pnlAna.Controls.Add(lblKaynakDil);
            pnlAna.Location = new Point(0, 66);
            pnlAna.Name = "pnlAna";
            pnlAna.Size = new Size(710, 562);
            pnlAna.TabIndex = 1;
            // 
            // lblKaynakDil
            // 
            lblKaynakDil.AutoSize = true;
            lblKaynakDil.Font = new Font("Segoe UI", 9F);
            lblKaynakDil.ForeColor = Color.FromArgb(100, 116, 139);
            lblKaynakDil.Location = new Point(20, 22);
            lblKaynakDil.Name = "lblKaynakDil";
            lblKaynakDil.Size = new Size(66, 15);
            lblKaynakDil.TabIndex = 0;
            lblKaynakDil.Text = "Kaynak Dil";
            // 
            // cmbKaynakDil
            // 
            cmbKaynakDil.BackColor = Color.White;
            cmbKaynakDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynakDil.FlatStyle = FlatStyle.Flat;
            cmbKaynakDil.Font = new Font("Segoe UI", 10F);
            cmbKaynakDil.FormattingEnabled = true;
            cmbKaynakDil.Location = new Point(20, 44);
            cmbKaynakDil.Name = "cmbKaynakDil";
            cmbKaynakDil.Size = new Size(290, 25);
            cmbKaynakDil.TabIndex = 1;
            // 
            // btnDegistir
            // 
            btnDegistir.BackColor = Color.White;
            btnDegistir.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnDegistir.FlatStyle = FlatStyle.Flat;
            btnDegistir.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnDegistir.ForeColor = Color.FromArgb(37, 99, 235);
            btnDegistir.Location = new Point(320, 43);
            btnDegistir.Name = "btnDegistir";
            btnDegistir.Size = new Size(44, 27);
            btnDegistir.TabIndex = 2;
            btnDegistir.Text = "⇄";
            btnDegistir.UseVisualStyleBackColor = false;
            btnDegistir.Click += btnDegistir_Click;
            // 
            // lblHedefDil
            // 
            lblHedefDil.AutoSize = true;
            lblHedefDil.Font = new Font("Segoe UI", 9F);
            lblHedefDil.ForeColor = Color.FromArgb(100, 116, 139);
            lblHedefDil.Location = new Point(374, 22);
            lblHedefDil.Name = "lblHedefDil";
            lblHedefDil.Size = new Size(60, 15);
            lblHedefDil.TabIndex = 3;
            lblHedefDil.Text = "Hedef Dil";
            // 
            // cmbHedefDil
            // 
            cmbHedefDil.BackColor = Color.White;
            cmbHedefDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedefDil.FlatStyle = FlatStyle.Flat;
            cmbHedefDil.Font = new Font("Segoe UI", 10F);
            cmbHedefDil.FormattingEnabled = true;
            cmbHedefDil.Location = new Point(374, 44);
            cmbHedefDil.Name = "cmbHedefDil";
            cmbHedefDil.Size = new Size(290, 25);
            cmbHedefDil.TabIndex = 4;
            // 
            // lblGiris
            // 
            lblGiris.AutoSize = true;
            lblGiris.Font = new Font("Segoe UI", 9F);
            lblGiris.ForeColor = Color.FromArgb(100, 116, 139);
            lblGiris.Location = new Point(20, 92);
            lblGiris.Name = "lblGiris";
            lblGiris.Size = new Size(37, 15);
            lblGiris.TabIndex = 5;
            lblGiris.Text = "Metin";
            // 
            // txtKaynakMetin
            // 
            txtKaynakMetin.AcceptsReturn = true;
            txtKaynakMetin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtKaynakMetin.BackColor = Color.White;
            txtKaynakMetin.BorderStyle = BorderStyle.FixedSingle;
            txtKaynakMetin.Font = new Font("Segoe UI", 10F);
            txtKaynakMetin.Location = new Point(20, 114);
            txtKaynakMetin.Multiline = true;
            txtKaynakMetin.Name = "txtKaynakMetin";
            txtKaynakMetin.ScrollBars = ScrollBars.Vertical;
            txtKaynakMetin.Size = new Size(670, 140);
            txtKaynakMetin.TabIndex = 6;
            // 
            // lblCikti
            // 
            lblCikti.AutoSize = true;
            lblCikti.Font = new Font("Segoe UI", 9F);
            lblCikti.ForeColor = Color.FromArgb(100, 116, 139);
            lblCikti.Location = new Point(20, 268);
            lblCikti.Name = "lblCikti";
            lblCikti.Size = new Size(38, 15);
            lblCikti.TabIndex = 7;
            lblCikti.Text = "Çeviri";
            // 
            // txtCeviriSonucu
            // 
            txtCeviriSonucu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtCeviriSonucu.BackColor = Color.FromArgb(248, 250, 252);
            txtCeviriSonucu.BorderStyle = BorderStyle.FixedSingle;
            txtCeviriSonucu.Font = new Font("Segoe UI", 10F);
            txtCeviriSonucu.Location = new Point(20, 290);
            txtCeviriSonucu.Multiline = true;
            txtCeviriSonucu.Name = "txtCeviriSonucu";
            txtCeviriSonucu.ReadOnly = true;
            txtCeviriSonucu.ScrollBars = ScrollBars.Vertical;
            txtCeviriSonucu.Size = new Size(670, 130);
            txtCeviriSonucu.TabIndex = 8;
            // 
            // btnCevir
            // 
            btnCevir.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCevir.BackColor = Color.FromArgb(37, 99, 235);
            btnCevir.FlatAppearance.BorderSize = 0;
            btnCevir.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnCevir.FlatStyle = FlatStyle.Flat;
            btnCevir.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCevir.ForeColor = Color.White;
            btnCevir.Location = new Point(20, 446);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(160, 44);
            btnCevir.TabIndex = 9;
            btnCevir.Text = "Çevir";
            btnCevir.UseVisualStyleBackColor = false;
            btnCevir.Click += btnCevir_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnTemizle.BackColor = Color.White;
            btnTemizle.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.Font = new Font("Segoe UI", 9.5F);
            btnTemizle.ForeColor = Color.FromArgb(15, 23, 42);
            btnTemizle.Location = new Point(192, 446);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(130, 44);
            btnTemizle.TabIndex = 10;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = false;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // btnSesliOku
            // 
            btnSesliOku.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSesliOku.BackColor = Color.White;
            btnSesliOku.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnSesliOku.FlatStyle = FlatStyle.Flat;
            btnSesliOku.Font = new Font("Segoe UI", 9.5F);
            btnSesliOku.ForeColor = Color.FromArgb(15, 23, 42);
            btnSesliOku.Location = new Point(334, 446);
            btnSesliOku.Name = "btnSesliOku";
            btnSesliOku.Size = new Size(150, 44);
            btnSesliOku.TabIndex = 11;
            btnSesliOku.Text = "Sesli Oku";
            btnSesliOku.UseVisualStyleBackColor = false;
            btnSesliOku.Click += btnSesliOku_Click;
            // 
            // Form1
            // 
            AcceptButton = btnCevir;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1040, 660);
            Controls.Add(pnlAna);
            Controls.Add(pnlGecmis);
            Controls.Add(pnlDurum);
            Controls.Add(pnlUst);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(960, 620);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 - Çok Dilli Sözlük & Çeviri";
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlDurum.ResumeLayout(false);
            pnlGecmis.ResumeLayout(false);
            pnlGecmis.PerformLayout();
            pnlAna.ResumeLayout(false);
            pnlAna.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUst;
        private Label lblBaslik;
        private Label lblAltBaslik;
        private Panel pnlAna;
        private Label lblKaynakDil;
        private ComboBox cmbKaynakDil;
        private Button btnDegistir;
        private Label lblHedefDil;
        private ComboBox cmbHedefDil;
        private Label lblGiris;
        private TextBox txtKaynakMetin;
        private Label lblCikti;
        private TextBox txtCeviriSonucu;
        private Button btnCevir;
        private Button btnTemizle;
        private Button btnSesliOku;
        private Panel pnlGecmis;
        private Label lblGecmisBaslik;
        private ListBox lstGecmis;
        private Button btnGecmisTemizle;
        private Panel pnlDurum;
        private Label lblDurum;
    }
}
