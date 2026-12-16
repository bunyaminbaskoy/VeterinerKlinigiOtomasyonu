namespace VeterinerKlinigiOtomasyonu
{
    partial class SifreDegistirForm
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
            lblEskiSifre = new DevExpress.XtraEditors.LabelControl();
            txtEskiSifre = new DevExpress.XtraEditors.TextEdit();
            lblYeniSifre = new DevExpress.XtraEditors.LabelControl();
            txtYeniSifre = new DevExpress.XtraEditors.TextEdit();
            lblYeniSifreTekrar = new DevExpress.XtraEditors.LabelControl();
            txtYeniSifreTekrar = new DevExpress.XtraEditors.TextEdit();
            lblKural = new DevExpress.XtraEditors.LabelControl();
            lblHata = new DevExpress.XtraEditors.LabelControl();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnIptal = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)txtEskiSifre.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtYeniSifre.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtYeniSifreTekrar.Properties).BeginInit();
            SuspendLayout();
            //
            // lblBaslik
            //
            lblBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            lblBaslik.Appearance.Options.UseFont = true;
            lblBaslik.Location = new System.Drawing.Point(24, 20);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new System.Drawing.Size(120, 25);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Şifre Değiştir";
            //
            // lblEskiSifre
            //
            lblEskiSifre.Location = new System.Drawing.Point(24, 62);
            lblEskiSifre.Name = "lblEskiSifre";
            lblEskiSifre.Size = new System.Drawing.Size(66, 13);
            lblEskiSifre.TabIndex = 1;
            lblEskiSifre.Text = "Mevcut şifre";
            //
            // txtEskiSifre
            //
            txtEskiSifre.Location = new System.Drawing.Point(24, 80);
            txtEskiSifre.Name = "txtEskiSifre";
            txtEskiSifre.Properties.UseSystemPasswordChar = true;
            txtEskiSifre.Size = new System.Drawing.Size(300, 20);
            txtEskiSifre.TabIndex = 2;
            //
            // lblYeniSifre
            //
            lblYeniSifre.Location = new System.Drawing.Point(24, 114);
            lblYeniSifre.Name = "lblYeniSifre";
            lblYeniSifre.Size = new System.Drawing.Size(49, 13);
            lblYeniSifre.TabIndex = 3;
            lblYeniSifre.Text = "Yeni şifre";
            //
            // txtYeniSifre
            //
            txtYeniSifre.Location = new System.Drawing.Point(24, 132);
            txtYeniSifre.Name = "txtYeniSifre";
            txtYeniSifre.Properties.UseSystemPasswordChar = true;
            txtYeniSifre.Size = new System.Drawing.Size(300, 20);
            txtYeniSifre.TabIndex = 4;
            //
            // lblYeniSifreTekrar
            //
            lblYeniSifreTekrar.Location = new System.Drawing.Point(24, 166);
            lblYeniSifreTekrar.Name = "lblYeniSifreTekrar";
            lblYeniSifreTekrar.Size = new System.Drawing.Size(92, 13);
            lblYeniSifreTekrar.TabIndex = 5;
            lblYeniSifreTekrar.Text = "Yeni şifre (tekrar)";
            //
            // txtYeniSifreTekrar
            //
            txtYeniSifreTekrar.Location = new System.Drawing.Point(24, 184);
            txtYeniSifreTekrar.Name = "txtYeniSifreTekrar";
            txtYeniSifreTekrar.Properties.UseSystemPasswordChar = true;
            txtYeniSifreTekrar.Size = new System.Drawing.Size(300, 20);
            txtYeniSifreTekrar.TabIndex = 6;
            //
            // lblKural
            //
            lblKural.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.DisabledText;
            lblKural.Appearance.Options.UseForeColor = true;
            lblKural.Location = new System.Drawing.Point(24, 210);
            lblKural.Name = "lblKural";
            lblKural.Size = new System.Drawing.Size(270, 13);
            lblKural.TabIndex = 7;
            lblKural.Text = "En az 6 karakter; en az bir harf ve bir rakam içermeli.";
            //
            // lblHata
            //
            lblHata.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.Critical;
            lblHata.Appearance.Options.UseForeColor = true;
            lblHata.Appearance.Options.UseTextOptions = true;
            lblHata.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblHata.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblHata.Location = new System.Drawing.Point(24, 234);
            lblHata.Name = "lblHata";
            lblHata.Size = new System.Drawing.Size(300, 30);
            lblHata.TabIndex = 8;
            lblHata.Visible = false;
            //
            // btnKaydet
            //
            btnKaydet.Appearance.BackColor = DevExpress.LookAndFeel.DXSkinColors.FillColors.Primary;
            btnKaydet.Appearance.Options.UseBackColor = true;
            btnKaydet.Location = new System.Drawing.Point(224, 274);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new System.Drawing.Size(100, 30);
            btnKaydet.TabIndex = 9;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            //
            // btnIptal
            //
            btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnIptal.Location = new System.Drawing.Point(116, 274);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new System.Drawing.Size(100, 30);
            btnIptal.TabIndex = 10;
            btnIptal.Text = "İptal";
            //
            // SifreDegistirForm
            //
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            CancelButton = btnIptal;
            ClientSize = new System.Drawing.Size(348, 324);
            Controls.Add(btnIptal);
            Controls.Add(btnKaydet);
            Controls.Add(lblHata);
            Controls.Add(lblKural);
            Controls.Add(txtYeniSifreTekrar);
            Controls.Add(lblYeniSifreTekrar);
            Controls.Add(txtYeniSifre);
            Controls.Add(lblYeniSifre);
            Controls.Add(txtEskiSifre);
            Controls.Add(lblEskiSifre);
            Controls.Add(lblBaslik);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SifreDegistirForm";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Şifre Değiştir";
            ((System.ComponentModel.ISupportInitialize)txtEskiSifre.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtYeniSifre.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtYeniSifreTekrar.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblEskiSifre;
        private DevExpress.XtraEditors.TextEdit txtEskiSifre;
        private DevExpress.XtraEditors.LabelControl lblYeniSifre;
        private DevExpress.XtraEditors.TextEdit txtYeniSifre;
        private DevExpress.XtraEditors.LabelControl lblYeniSifreTekrar;
        private DevExpress.XtraEditors.TextEdit txtYeniSifreTekrar;
        private DevExpress.XtraEditors.LabelControl lblKural;
        private DevExpress.XtraEditors.LabelControl lblHata;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
    }
}
