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
            yanMenu = new YanMenu();
            baslikCubugu = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl();
            bbiTema = new DevExpress.XtraBars.BarButtonItem();
            fluentFormDefaultManager = new DevExpress.XtraBars.FluentDesignSystem.FluentFormDefaultManager(components);
            ((System.ComponentModel.ISupportInitialize)baslikCubugu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)fluentFormDefaultManager).BeginInit();
            SuspendLayout();
            //
            // fluentDesignFormContainer
            //
            fluentDesignFormContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            fluentDesignFormContainer.Location = new System.Drawing.Point(256, 39);
            fluentDesignFormContainer.Name = "fluentDesignFormContainer";
            fluentDesignFormContainer.Size = new System.Drawing.Size(1024, 761);
            fluentDesignFormContainer.TabIndex = 0;
            //
            // yanMenu
            //
            yanMenu.Dock = System.Windows.Forms.DockStyle.Left;
            yanMenu.Location = new System.Drawing.Point(0, 39);
            yanMenu.Name = "yanMenu";
            yanMenu.Size = new System.Drawing.Size(256, 761);
            yanMenu.TabIndex = 1;
            //
            // baslikCubugu
            //
            baslikCubugu.FluentDesignForm = this;
            baslikCubugu.Items.AddRange(new DevExpress.XtraBars.BarItem[] { bbiTema });
            baslikCubugu.Location = new System.Drawing.Point(0, 0);
            baslikCubugu.Manager = fluentFormDefaultManager;
            baslikCubugu.Name = "baslikCubugu";
            baslikCubugu.Size = new System.Drawing.Size(1280, 39);
            baslikCubugu.TabIndex = 2;
            baslikCubugu.TabStop = false;
            baslikCubugu.TitleItemLinks.Add(bbiTema);
            //
            // bbiTema
            //
            bbiTema.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            bbiTema.Hint = "Açık / koyu tema";
            bbiTema.Id = 0;
            bbiTema.Name = "bbiTema";
            bbiTema.ItemClick += bbiTema_ItemClick;
            //
            // fluentFormDefaultManager
            //
            fluentFormDefaultManager.Form = this;
            fluentFormDefaultManager.Items.AddRange(new DevExpress.XtraBars.BarItem[] { bbiTema });
            fluentFormDefaultManager.MaxItemId = 1;
            //
            // AnaForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1280, 800);
            ControlContainer = fluentDesignFormContainer;
            Controls.Add(fluentDesignFormContainer);
            Controls.Add(yanMenu);
            Controls.Add(baslikCubugu);
            FluentDesignFormControl = baslikCubugu;
            MinimumSize = new System.Drawing.Size(1000, 640);
            Name = "AnaForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "VetKlinik";
            Load += AnaForm_Load;
            ((System.ComponentModel.ISupportInitialize)baslikCubugu).EndInit();
            ((System.ComponentModel.ISupportInitialize)fluentFormDefaultManager).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer fluentDesignFormContainer;
        private YanMenu yanMenu;
        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl baslikCubugu;
        private DevExpress.XtraBars.BarButtonItem bbiTema;
        private DevExpress.XtraBars.FluentDesignSystem.FluentFormDefaultManager fluentFormDefaultManager;
    }
}
