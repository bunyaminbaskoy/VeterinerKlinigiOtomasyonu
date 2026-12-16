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
            lblBaslik = new DevExpress.XtraEditors.LabelControl();
            lblAltBaslik = new DevExpress.XtraEditors.LabelControl();
            lblKullaniciAdi = new DevExpress.XtraEditors.LabelControl();
            txtKullaniciAdi = new DevExpress.XtraEditors.TextEdit();
            lblSifre = new DevExpress.XtraEditors.LabelControl();
            txtSifre = new DevExpress.XtraEditors.TextEdit();
            chkSifreGoster = new DevExpress.XtraEditors.CheckEdit();
            lblHata = new DevExpress.XtraEditors.LabelControl();
            btnGiris = new DevExpress.XtraEditors.SimpleButton();
            btnCikis = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)txtKullaniciAdi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtSifre.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chkSifreGoster.Properties).BeginInit();
            SuspendLayout();
            //
            // lblBaslik
            //
            lblBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblBaslik.Appearance.Options.UseFont = true;
            lblBaslik.Location = new System.Drawing.Point(30, 24);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new System.Drawing.Size(185, 30);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Veteriner Kliniği";
            //
            // lblAltBaslik
            //
            lblAltBaslik.Location = new System.Drawing.Point(30, 60);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new System.Drawing.Size(160, 13);
            lblAltBaslik.TabIndex = 1;
            lblAltBaslik.Text = "Devam etmek için giriş yapın.";
            //
            // lblKullaniciAdi
            //
            lblKullaniciAdi.Location = new System.Drawing.Point(30, 100);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new System.Drawing.Size(65, 13);
            lblKullaniciAdi.TabIndex = 2;
            lblKullaniciAdi.Text = "Kullanıcı Adı";
            //
            // txtKullaniciAdi
            //
            txtKullaniciAdi.Location = new System.Drawing.Point(30, 119);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Properties.MaxLength = 30;
            txtKullaniciAdi.Size = new System.Drawing.Size(300, 20);
            txtKullaniciAdi.TabIndex = 3;
            //
            // lblSifre
            //
            lblSifre.Location = new System.Drawing.Point(30, 154);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new System.Drawing.Size(24, 13);
            lblSifre.TabIndex = 4;
            lblSifre.Text = "Şifre";
            //
            // txtSifre
            //
            txtSifre.Location = new System.Drawing.Point(30, 173);
            txtSifre.Name = "txtSifre";
            txtSifre.Properties.UseSystemPasswordChar = true;
            txtSifre.Size = new System.Drawing.Size(300, 20);
            txtSifre.TabIndex = 5;
            //
            // chkSifreGoster
            //
            chkSifreGoster.Location = new System.Drawing.Point(28, 202);
            chkSifreGoster.Name = "chkSifreGoster";
            chkSifreGoster.Properties.Caption = "Şifreyi göster";
            chkSifreGoster.Size = new System.Drawing.Size(150, 20);
            chkSifreGoster.TabIndex = 6;
            chkSifreGoster.CheckedChanged += chkSifreGoster_CheckedChanged;
            //
            // lblHata
            //
            lblHata.Appearance.ForeColor = System.Drawing.Color.Firebrick;
            lblHata.Appearance.Options.UseForeColor = true;
            lblHata.Appearance.Options.UseTextOptions = true;
            lblHata.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblHata.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblHata.Location = new System.Drawing.Point(30, 232);
            lblHata.Name = "lblHata";
            lblHata.Size = new System.Drawing.Size(300, 30);
            lblHata.TabIndex = 7;
            lblHata.Visible = false;
            //
            // btnGiris
            //
            btnGiris.Appearance.BackColor = DevExpress.LookAndFeel.DXSkinColors.FillColors.Primary;
            btnGiris.Appearance.Options.UseBackColor = true;
            btnGiris.Location = new System.Drawing.Point(230, 272);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new System.Drawing.Size(100, 30);
            btnGiris.TabIndex = 8;
            btnGiris.Text = "Giriş Yap";
            btnGiris.Click += btnGiris_Click;
            //
            // btnCikis
            //
            btnCikis.Location = new System.Drawing.Point(120, 272);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new System.Drawing.Size(100, 30);
            btnCikis.TabIndex = 9;
            btnCikis.Text = "Çıkış";
            btnCikis.Click += btnCikis_Click;
            //
            // GirisForm
            //
            AcceptButton = btnGiris;
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            CancelButton = btnCikis;
            ClientSize = new System.Drawing.Size(360, 325);
            Controls.Add(btnCikis);
            Controls.Add(btnGiris);
            Controls.Add(lblHata);
            Controls.Add(chkSifreGoster);
            Controls.Add(txtSifre);
            Controls.Add(lblSifre);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(lblKullaniciAdi);
            Controls.Add(lblAltBaslik);
            Controls.Add(lblBaslik);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "GirisForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Giriş - Veteriner Kliniği Otomasyonu";
            Shown += GirisForm_Shown;
            ((System.ComponentModel.ISupportInitialize)txtKullaniciAdi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtSifre.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)chkSifreGoster.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblAltBaslik;
        private DevExpress.XtraEditors.LabelControl lblKullaniciAdi;
        private DevExpress.XtraEditors.TextEdit txtKullaniciAdi;
        private DevExpress.XtraEditors.LabelControl lblSifre;
        private DevExpress.XtraEditors.TextEdit txtSifre;
        private DevExpress.XtraEditors.CheckEdit chkSifreGoster;
        private DevExpress.XtraEditors.LabelControl lblHata;
        private DevExpress.XtraEditors.SimpleButton btnGiris;
        private DevExpress.XtraEditors.SimpleButton btnCikis;
    }
}
