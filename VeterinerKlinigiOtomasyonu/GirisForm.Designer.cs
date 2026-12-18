namespace VeterinerKlinigiOtomasyonu
{
    partial class GirisForm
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
            markaPaneli = new MarkaPaneli();
            btnKapat = new DevExpress.XtraEditors.SimpleButton();
            lblBaslik = new DevExpress.XtraEditors.LabelControl();
            lblAltBaslik = new DevExpress.XtraEditors.LabelControl();
            lblKullaniciAdi = new DevExpress.XtraEditors.LabelControl();
            txtKullaniciAdi = new DevExpress.XtraEditors.TextEdit();
            lblSifre = new DevExpress.XtraEditors.LabelControl();
            txtSifre = new DevExpress.XtraEditors.TextEdit();
            chkSifreGoster = new DevExpress.XtraEditors.CheckEdit();
            lblHata = new DevExpress.XtraEditors.LabelControl();
            btnGiris = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)txtKullaniciAdi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtSifre.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chkSifreGoster.Properties).BeginInit();
            SuspendLayout();
            //
            // markaPaneli
            //
            markaPaneli.Dock = System.Windows.Forms.DockStyle.Left;
            markaPaneli.Location = new System.Drawing.Point(0, 0);
            markaPaneli.Name = "markaPaneli";
            markaPaneli.Size = new System.Drawing.Size(380, 520);
            markaPaneli.TabIndex = 0;
            markaPaneli.MouseDown += Surukle_MouseDown;
            markaPaneli.MouseMove += Surukle_MouseMove;
            //
            // btnKapat
            //
            btnKapat.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnKapat.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            btnKapat.Appearance.Options.UseFont = true;
            btnKapat.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            btnKapat.Location = new System.Drawing.Point(812, 8);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new System.Drawing.Size(40, 34);
            btnKapat.TabIndex = 9;
            btnKapat.TabStop = false;
            btnKapat.Text = "✕";
            btnKapat.ToolTip = "Kapat";
            btnKapat.Click += btnKapat_Click;
            //
            // lblBaslik
            //
            lblBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 20F);
            lblBaslik.Appearance.Options.UseFont = true;
            lblBaslik.Location = new System.Drawing.Point(436, 72);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new System.Drawing.Size(162, 37);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Hoş geldiniz";
            //
            // lblAltBaslik
            //
            lblAltBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblAltBaslik.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.DisabledText;
            lblAltBaslik.Appearance.Options.UseFont = true;
            lblAltBaslik.Appearance.Options.UseForeColor = true;
            lblAltBaslik.Location = new System.Drawing.Point(438, 116);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new System.Drawing.Size(250, 19);
            lblAltBaslik.TabIndex = 1;
            lblAltBaslik.Text = "Devam etmek için hesabınıza giriş yapın.";
            //
            // lblKullaniciAdi
            //
            lblKullaniciAdi.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            lblKullaniciAdi.Appearance.Options.UseFont = true;
            lblKullaniciAdi.Location = new System.Drawing.Point(438, 168);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new System.Drawing.Size(80, 17);
            lblKullaniciAdi.TabIndex = 2;
            lblKullaniciAdi.Text = "Kullanıcı adı";
            //
            // txtKullaniciAdi
            //
            txtKullaniciAdi.Location = new System.Drawing.Point(436, 192);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            txtKullaniciAdi.Properties.Appearance.Options.UseFont = true;
            txtKullaniciAdi.Properties.AutoHeight = false;
            txtKullaniciAdi.Properties.MaxLength = 30;
            txtKullaniciAdi.Properties.NullValuePrompt = "Kullanıcı adınızı girin";
            txtKullaniciAdi.Size = new System.Drawing.Size(376, 42);
            txtKullaniciAdi.TabIndex = 3;
            //
            // lblSifre
            //
            lblSifre.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            lblSifre.Appearance.Options.UseFont = true;
            lblSifre.Location = new System.Drawing.Point(438, 252);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new System.Drawing.Size(28, 17);
            lblSifre.TabIndex = 4;
            lblSifre.Text = "Şifre";
            //
            // txtSifre
            //
            txtSifre.Location = new System.Drawing.Point(436, 276);
            txtSifre.Name = "txtSifre";
            txtSifre.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            txtSifre.Properties.Appearance.Options.UseFont = true;
            txtSifre.Properties.AutoHeight = false;
            txtSifre.Properties.NullValuePrompt = "Şifrenizi girin";
            txtSifre.Properties.UseSystemPasswordChar = true;
            txtSifre.Size = new System.Drawing.Size(376, 42);
            txtSifre.TabIndex = 5;
            //
            // chkSifreGoster
            //
            chkSifreGoster.Location = new System.Drawing.Point(434, 328);
            chkSifreGoster.Name = "chkSifreGoster";
            chkSifreGoster.Properties.Caption = "Şifreyi göster";
            chkSifreGoster.Size = new System.Drawing.Size(150, 22);
            chkSifreGoster.TabIndex = 6;
            chkSifreGoster.CheckedChanged += chkSifreGoster_CheckedChanged;
            //
            // lblHata
            //
            lblHata.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.Critical;
            lblHata.Appearance.Options.UseForeColor = true;
            lblHata.Appearance.Options.UseTextOptions = true;
            lblHata.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblHata.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblHata.Location = new System.Drawing.Point(438, 360);
            lblHata.Name = "lblHata";
            lblHata.Size = new System.Drawing.Size(374, 34);
            lblHata.TabIndex = 7;
            lblHata.Visible = false;
            //
            // btnGiris
            //
            btnGiris.Appearance.BackColor = DevExpress.LookAndFeel.DXSkinColors.FillColors.Primary;
            btnGiris.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            btnGiris.Appearance.Options.UseBackColor = true;
            btnGiris.Appearance.Options.UseFont = true;
            btnGiris.Location = new System.Drawing.Point(436, 404);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new System.Drawing.Size(376, 46);
            btnGiris.TabIndex = 8;
            btnGiris.Text = "Giriş Yap";
            btnGiris.Click += btnGiris_Click;
            //
            // GirisForm
            //
            AcceptButton = btnGiris;
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            CancelButton = btnKapat;
            ClientSize = new System.Drawing.Size(860, 520);
            Controls.Add(btnKapat);
            Controls.Add(btnGiris);
            Controls.Add(lblHata);
            Controls.Add(chkSifreGoster);
            Controls.Add(txtSifre);
            Controls.Add(lblSifre);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(lblKullaniciAdi);
            Controls.Add(lblAltBaslik);
            Controls.Add(lblBaslik);
            Controls.Add(markaPaneli);
            FormBorderEffect = DevExpress.XtraEditors.FormBorderEffect.Shadow;
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Name = "GirisForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Giriş · VetKlinik";
            Shown += GirisForm_Shown;
            MouseDown += Surukle_MouseDown;
            MouseMove += Surukle_MouseMove;
            ((System.ComponentModel.ISupportInitialize)txtKullaniciAdi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtSifre.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)chkSifreGoster.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MarkaPaneli markaPaneli;
        private DevExpress.XtraEditors.SimpleButton btnKapat;
        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblAltBaslik;
        private DevExpress.XtraEditors.LabelControl lblKullaniciAdi;
        private DevExpress.XtraEditors.TextEdit txtKullaniciAdi;
        private DevExpress.XtraEditors.LabelControl lblSifre;
        private DevExpress.XtraEditors.TextEdit txtSifre;
        private DevExpress.XtraEditors.CheckEdit chkSifreGoster;
        private DevExpress.XtraEditors.LabelControl lblHata;
        private DevExpress.XtraEditors.SimpleButton btnGiris;
    }
}
