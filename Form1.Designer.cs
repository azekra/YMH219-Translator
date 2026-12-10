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
            lblKaynakDil = new Label();
            cmbKaynakDil = new ComboBox();
            btnDegistir = new Button();
            lblHedefDil = new Label();
            cmbHedefDil = new ComboBox();
            lblKaynakMetin = new Label();
            txtKaynakMetin = new TextBox();
            lblCeviri = new Label();
            txtCeviriSonucu = new TextBox();
            btnCevir = new Button();
            btnTemizle = new Button();
            lblDurum = new Label();
            SuspendLayout();
            // 
            // lblKaynakDil
            // 
            lblKaynakDil.AutoSize = true;
            lblKaynakDil.Location = new Point(12, 16);
            lblKaynakDil.Name = "lblKaynakDil";
            lblKaynakDil.Size = new Size(70, 20);
            lblKaynakDil.TabIndex = 0;
            lblKaynakDil.Text = "Kaynak Dil:";
            // 
            // cmbKaynakDil
            // 
            cmbKaynakDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynakDil.FormattingEnabled = true;
            cmbKaynakDil.Location = new Point(90, 12);
            cmbKaynakDil.Name = "cmbKaynakDil";
            cmbKaynakDil.Size = new Size(190, 28);
            cmbKaynakDil.TabIndex = 1;
            // 
            // btnDegistir
            // 
            btnDegistir.Location = new Point(290, 11);
            btnDegistir.Name = "btnDegistir";
            btnDegistir.Size = new Size(40, 30);
            btnDegistir.TabIndex = 2;
            btnDegistir.Text = "⇄";
            btnDegistir.UseVisualStyleBackColor = true;
            btnDegistir.Click += btnDegistir_Click;
            // 
            // lblHedefDil
            // 
            lblHedefDil.AutoSize = true;
            lblHedefDil.Location = new Point(340, 16);
            lblHedefDil.Name = "lblHedefDil";
            lblHedefDil.Size = new Size(63, 20);
            lblHedefDil.TabIndex = 3;
            lblHedefDil.Text = "Hedef Dil:";
            // 
            // cmbHedefDil
            // 
            cmbHedefDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedefDil.FormattingEnabled = true;
            cmbHedefDil.Location = new Point(410, 12);
            cmbHedefDil.Name = "cmbHedefDil";
            cmbHedefDil.Size = new Size(190, 28);
            cmbHedefDil.TabIndex = 4;
            // 
            // lblKaynakMetin
            // 
            lblKaynakMetin.AutoSize = true;
            lblKaynakMetin.Location = new Point(12, 58);
            lblKaynakMetin.Name = "lblKaynakMetin";
            lblKaynakMetin.Size = new Size(47, 20);
            lblKaynakMetin.TabIndex = 5;
            lblKaynakMetin.Text = "Metin:";
            // 
            // txtKaynakMetin
            // 
            txtKaynakMetin.AcceptsReturn = true;
            txtKaynakMetin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtKaynakMetin.Location = new Point(90, 55);
            txtKaynakMetin.Multiline = true;
            txtKaynakMetin.Name = "txtKaynakMetin";
            txtKaynakMetin.ScrollBars = ScrollBars.Vertical;
            txtKaynakMetin.Size = new Size(515, 150);
            txtKaynakMetin.TabIndex = 6;
            // 
            // lblCeviri
            // 
            lblCeviri.AutoSize = true;
            lblCeviri.Location = new Point(12, 225);
            lblCeviri.Name = "lblCeviri";
            lblCeviri.Size = new Size(44, 20);
            lblCeviri.TabIndex = 8;
            lblCeviri.Text = "Çeviri:";
            // 
            // txtCeviriSonucu
            // 
            txtCeviriSonucu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtCeviriSonucu.BackColor = SystemColors.Control;
            txtCeviriSonucu.Location = new Point(90, 222);
            txtCeviriSonucu.Multiline = true;
            txtCeviriSonucu.Name = "txtCeviriSonucu";
            txtCeviriSonucu.ReadOnly = true;
            txtCeviriSonucu.ScrollBars = ScrollBars.Vertical;
            txtCeviriSonucu.Size = new Size(515, 160);
            txtCeviriSonucu.TabIndex = 9;
            // 
            // btnCevir
            // 
            btnCevir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCevir.Location = new Point(620, 55);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(195, 45);
            btnCevir.TabIndex = 7;
            btnCevir.Text = "Çevir";
            btnCevir.UseVisualStyleBackColor = true;
            btnCevir.Click += btnCevir_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTemizle.Location = new Point(620, 108);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(195, 34);
            btnTemizle.TabIndex = 10;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // lblDurum
            // 
            lblDurum.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblDurum.ForeColor = Color.DimGray;
            lblDurum.Location = new Point(12, 390);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(803, 22);
            lblDurum.TabIndex = 11;
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Form1
            // 
            AcceptButton = btnCevir;
            AutoScaleDimensions = new SizeF(7F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(830, 425);
            Controls.Add(lblDurum);
            Controls.Add(btnTemizle);
            Controls.Add(btnCevir);
            Controls.Add(txtCeviriSonucu);
            Controls.Add(lblCeviri);
            Controls.Add(txtKaynakMetin);
            Controls.Add(lblKaynakMetin);
            Controls.Add(cmbHedefDil);
            Controls.Add(lblHedefDil);
            Controls.Add(btnDegistir);
            Controls.Add(cmbKaynakDil);
            Controls.Add(lblKaynakDil);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(720, 420);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 - Çok Dilli Sözlük & Çeviri";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKaynakDil;
        private ComboBox cmbKaynakDil;
        private Button btnDegistir;
        private Label lblHedefDil;
        private ComboBox cmbHedefDil;
        private Label lblKaynakMetin;
        private TextBox txtKaynakMetin;
        private Label lblCeviri;
        private TextBox txtCeviriSonucu;
        private Button btnCevir;
        private Button btnTemizle;
        private Label lblDurum;
    }
}
