namespace VeterinerKlinigiOtomasyonu
{
    partial class AnaForm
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
            components = new System.ComponentModel.Container();
            fluentDesignFormContainer = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer();
            menu = new DevExpress.XtraBars.Navigation.AccordionControl();
            aceAnaSayfa = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceKlinik = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceMusteriler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceHayvanlar = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceRandevular = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceMuayeneler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceAsilar = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceRaporlar = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceYonetim = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            acePersoneller = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceTurler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceHesabim = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceSifreDegistir = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceOturumuKapat = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            baslikCubugu = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl();
            bsiKullanici = new DevExpress.XtraBars.BarStaticItem();
            bbiTema = new DevExpress.XtraBars.BarButtonItem();
            fluentFormDefaultManager = new DevExpress.XtraBars.FluentDesignSystem.FluentFormDefaultManager(components);
            ((System.ComponentModel.ISupportInitialize)menu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)baslikCubugu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)fluentFormDefaultManager).BeginInit();
            SuspendLayout();
            //
            // fluentDesignFormContainer
            //
            fluentDesignFormContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            fluentDesignFormContainer.Location = new System.Drawing.Point(260, 39);
            fluentDesignFormContainer.Name = "fluentDesignFormContainer";
            fluentDesignFormContainer.Size = new System.Drawing.Size(1020, 761);
            fluentDesignFormContainer.TabIndex = 0;
            //
            // menu
            //
            menu.AllowItemSelection = true;
            menu.Dock = System.Windows.Forms.DockStyle.Left;
            menu.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] { aceAnaSayfa, aceKlinik, aceRaporlar, aceYonetim, aceHesabim });
            menu.Location = new System.Drawing.Point(0, 39);
            menu.Name = "menu";
            menu.ScrollBarMode = DevExpress.XtraBars.Navigation.ScrollBarMode.Touch;
            menu.ShowFilterControl = DevExpress.XtraBars.Navigation.ShowFilterControl.Always;
            menu.Size = new System.Drawing.Size(260, 761);
            menu.TabIndex = 1;
            menu.ViewType = DevExpress.XtraBars.Navigation.AccordionControlViewType.HamburgerMenu;
            //
            // aceAnaSayfa
            //
            aceAnaSayfa.Name = "aceAnaSayfa";
            aceAnaSayfa.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceAnaSayfa.Text = "Ana Sayfa";
            aceAnaSayfa.Click += aceAnaSayfa_Click;
            //
            // aceKlinik
            //
            aceKlinik.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] { aceMusteriler, aceHayvanlar, aceRandevular, aceMuayeneler, aceAsilar });
            aceKlinik.Expanded = true;
            aceKlinik.Name = "aceKlinik";
            aceKlinik.Text = "Klinik";
            //
            // aceMusteriler
            //
            aceMusteriler.Name = "aceMusteriler";
            aceMusteriler.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceMusteriler.Text = "Müşteriler";
            aceMusteriler.Click += aceMusteriler_Click;
            //
            // aceHayvanlar
            //
            aceHayvanlar.Name = "aceHayvanlar";
            aceHayvanlar.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceHayvanlar.Text = "Hayvanlar";
            aceHayvanlar.Click += aceHayvanlar_Click;
            //
            // aceRandevular
            //
            aceRandevular.Name = "aceRandevular";
            aceRandevular.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceRandevular.Text = "Randevular";
            aceRandevular.Click += aceRandevular_Click;
            //
            // aceMuayeneler
            //
            aceMuayeneler.Name = "aceMuayeneler";
            aceMuayeneler.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceMuayeneler.Text = "Muayeneler";
            aceMuayeneler.Click += aceMuayeneler_Click;
            //
            // aceAsilar
            //
            aceAsilar.Name = "aceAsilar";
            aceAsilar.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceAsilar.Text = "Aşılar";
            aceAsilar.Click += aceAsilar_Click;
            //
            // aceRaporlar
            //
            aceRaporlar.Name = "aceRaporlar";
            aceRaporlar.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceRaporlar.Text = "Raporlar";
            aceRaporlar.Click += aceRaporlar_Click;
            //
            // aceYonetim
            //
            aceYonetim.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] { acePersoneller, aceTurler });
            aceYonetim.Expanded = true;
            aceYonetim.Name = "aceYonetim";
            aceYonetim.Text = "Yönetim";
            //
            // acePersoneller
            //
            acePersoneller.Name = "acePersoneller";
            acePersoneller.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            acePersoneller.Text = "Personeller";
            acePersoneller.Click += acePersoneller_Click;
            //
            // aceTurler
            //
            aceTurler.Name = "aceTurler";
            aceTurler.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceTurler.Text = "Hayvan Türleri";
            aceTurler.Click += aceTurler_Click;
            //
            // aceHesabim
            //
            aceHesabim.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] { aceSifreDegistir, aceOturumuKapat });
            aceHesabim.Expanded = true;
            aceHesabim.Name = "aceHesabim";
            aceHesabim.Text = "Hesabım";
            //
            // aceSifreDegistir
            //
            aceSifreDegistir.Name = "aceSifreDegistir";
            aceSifreDegistir.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceSifreDegistir.Text = "Şifre Değiştir";
            aceSifreDegistir.Click += aceSifreDegistir_Click;
            //
            // aceOturumuKapat
            //
            aceOturumuKapat.Name = "aceOturumuKapat";
            aceOturumuKapat.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceOturumuKapat.Text = "Oturumu Kapat";
            aceOturumuKapat.Click += aceOturumuKapat_Click;
            //
            // baslikCubugu
            //
            baslikCubugu.FluentDesignForm = this;
            baslikCubugu.Items.AddRange(new DevExpress.XtraBars.BarItem[] { bsiKullanici, bbiTema });
            baslikCubugu.Location = new System.Drawing.Point(0, 0);
            baslikCubugu.Manager = fluentFormDefaultManager;
            baslikCubugu.Name = "baslikCubugu";
            baslikCubugu.Size = new System.Drawing.Size(1280, 39);
            baslikCubugu.TabIndex = 2;
            baslikCubugu.TabStop = false;
            baslikCubugu.TitleItemLinks.Add(bsiKullanici);
            baslikCubugu.TitleItemLinks.Add(bbiTema);
            //
            // bsiKullanici
            //
            bsiKullanici.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            bsiKullanici.Id = 0;
            bsiKullanici.Name = "bsiKullanici";
            bsiKullanici.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            //
            // bbiTema
            //
            bbiTema.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            bbiTema.Hint = "Açık / koyu tema";
            bbiTema.Id = 1;
            bbiTema.Name = "bbiTema";
            bbiTema.ItemClick += bbiTema_ItemClick;
            //
            // fluentFormDefaultManager
            //
            fluentFormDefaultManager.Form = this;
            fluentFormDefaultManager.Items.AddRange(new DevExpress.XtraBars.BarItem[] { bsiKullanici, bbiTema });
            fluentFormDefaultManager.MaxItemId = 2;
            //
            // AnaForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1280, 800);
            ControlContainer = fluentDesignFormContainer;
            Controls.Add(fluentDesignFormContainer);
            Controls.Add(menu);
            Controls.Add(baslikCubugu);
            FluentDesignFormControl = baslikCubugu;
            MinimumSize = new System.Drawing.Size(1000, 640);
            Name = "AnaForm";
            NavigationControl = menu;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Veteriner Kliniği Otomasyonu";
            Load += AnaForm_Load;
            ((System.ComponentModel.ISupportInitialize)menu).EndInit();
            ((System.ComponentModel.ISupportInitialize)baslikCubugu).EndInit();
            ((System.ComponentModel.ISupportInitialize)fluentFormDefaultManager).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer fluentDesignFormContainer;
        private DevExpress.XtraBars.Navigation.AccordionControl menu;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceAnaSayfa;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceKlinik;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceMusteriler;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceHayvanlar;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceRandevular;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceMuayeneler;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceAsilar;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceRaporlar;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceYonetim;
        private DevExpress.XtraBars.Navigation.AccordionControlElement acePersoneller;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceTurler;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceHesabim;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceSifreDegistir;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceOturumuKapat;
        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl baslikCubugu;
        private DevExpress.XtraBars.BarStaticItem bsiKullanici;
        private DevExpress.XtraBars.BarButtonItem bbiTema;
        private DevExpress.XtraBars.FluentDesignSystem.FluentFormDefaultManager fluentFormDefaultManager;
    }
}
