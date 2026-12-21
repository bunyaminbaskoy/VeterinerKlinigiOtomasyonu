using System.Drawing.Drawing2D;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace VeterinerKlinigiOtomasyonu
{
    /// <summary>
    /// Uygulamadaki bütün listelerin (GridControl) aynı modern görünümde olmasını sağlar.
    /// Ana Sayfa, Müşteriler, Hayvanlar... hepsi listeyi buradan oluşturur; görünümü
    /// değiştirmek için sadece burayı değiştirmek yeterlidir (kod tekrarı yok).
    /// </summary>
    public static class GridStili
    {
        /// <summary>Kenarlıksız, sade, salt okunur bir liste oluşturur.</summary>
        /// <param name="sahip">Ölçekleme (DPI) için listeyi barındıracak kontrol.</param>
        /// <param name="bosMesaj">Listede kayıt yokken ortada görünecek yazı.</param>
        public static GridControl ListeOlustur(Control sahip, string bosMesaj)
        {
            var grid = new GridControl();
            var view = new GridView(grid);
            grid.MainView = view;
            grid.LookAndFeel.UseDefaultLookAndFeel = true;

            view.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            view.OptionsBehavior.Editable = false;
            view.OptionsView.ShowGroupPanel = false;
            view.OptionsView.ShowIndicator = false;
            view.OptionsView.ShowVerticalLines = DefaultBoolean.False;
            view.OptionsView.ShowHorizontalLines = DefaultBoolean.True;
            view.OptionsCustomization.AllowGroup = false;
            view.OptionsSelection.EnableAppearanceFocusedCell = false;
            view.FocusRectStyle = DrawFocusRectStyle.None;
            view.RowHeight = sahip.Olcekle(40);
            view.ColumnPanelRowHeight = sahip.Olcekle(34);
            view.Appearance.HeaderPanel.Font = new Font("Segoe UI Semibold", 9F);
            view.Appearance.HeaderPanel.ForeColor = DXSkinColors.ForeColors.DisabledText;
            view.Appearance.Row.Font = new Font("Segoe UI", 9.75F);

            // Seçili satır gri yerine hafif turkuaz görünsün (temaya göre açık/koyu ton).
            view.RowStyle += (sender, e) =>
            {
                if (e.RowHandle != view.FocusedRowHandle || e.RowHandle < 0) return;
                e.Appearance.BackColor = Renkler.SeciliSatir;
                e.HighPriority = true;
            };

            // Liste boşken ortaya bilgilendirme yazısı çiz.
            view.CustomDrawEmptyForeground += (sender, e) =>
            {
                if (view.RowCount > 0) return;
                e.Appearance.Font = new Font("Segoe UI", 10F);
                e.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;
                e.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
                e.Appearance.TextOptions.VAlignment = VertAlignment.Center;
                e.Appearance.DrawString(e.Cache, bosMesaj, e.Bounds);
                e.Handled = true;
            };

            return grid;
        }

        /// <summary>
        /// Sütundaki metnin soluna baş harflerden oluşan yuvarlak bir avatar çizer (örn. "AY" Ali Yılmaz).
        /// </summary>
        public static void AvatarSutunu(GridView view, string alanAdi, Color renk)
        {
            view.CustomDrawCell += (sender, e) =>
            {
                if (e.Column.FieldName != alanAdi || string.IsNullOrEmpty(e.DisplayText)) return;

                Graphics g = e.Cache.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                e.Appearance.FillRectangle(e.Cache, e.Bounds);   // satırın arka planı (seçiliyse seçim rengi)

                int cap = Math.Min(e.Bounds.Height - 8, (int)(28 * g.DpiX / 96));
                var daire = new Rectangle(e.Bounds.X + 4, e.Bounds.Y + (e.Bounds.Height - cap) / 2, cap, cap);
                using (var firca = new SolidBrush(Color.FromArgb(40, renk)))
                    g.FillEllipse(firca, daire);

                using var harfFontu = new Font("Segoe UI Semibold", 8F);
                TextRenderer.DrawText(g, BasHarfler(e.DisplayText), harfFontu, daire, renk,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                var yaziAlani = new Rectangle(daire.Right + 10, e.Bounds.Y, e.Bounds.Right - daire.Right - 10, e.Bounds.Height);
                TextRenderer.DrawText(g, e.DisplayText, e.Appearance.Font, yaziAlani, e.Appearance.ForeColor,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                e.Handled = true;
            };
        }

        /// <summary>
        /// Hücre metnini renkli, köşeleri yuvarlak bir "etiket" (rozet) içinde gösterir.
        /// Rengi her hücre için renkSec fonksiyonu belirler (örn. türe göre farklı renk).
        /// </summary>
        public static void RozetSutunu(GridView view, string alanAdi, Func<object?, Color> renkSec)
        {
            view.CustomDrawCell += (sender, e) =>
            {
                if (e.Column.FieldName != alanAdi || string.IsNullOrEmpty(e.DisplayText)) return;

                Graphics g = e.Cache.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                e.Appearance.FillRectangle(e.Cache, e.Bounds);

                Color renk = renkSec(e.CellValue);
                using var font = new Font("Segoe UI Semibold", 8.75F);
                Size yazi = TextRenderer.MeasureText(g, e.DisplayText, font);
                int yukseklik = yazi.Height + 6;
                int genislik = Math.Min(yazi.Width + 14, e.Bounds.Width - 8);
                int x = e.Column.AppearanceCell.TextOptions.HAlignment == HorzAlignment.Center
                    ? e.Bounds.X + (e.Bounds.Width - genislik) / 2
                    : e.Bounds.X + 4;
                var rozet = new Rectangle(x, e.Bounds.Y + (e.Bounds.Height - yukseklik) / 2, genislik, yukseklik);

                using (var firca = new SolidBrush(Color.FromArgb(38, renk)))
                    g.YuvarlakDoldur(firca, rozet, yukseklik / 2);
                TextRenderer.DrawText(g, e.DisplayText, font, rozet, renk,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                e.Handled = true;
            };
        }

        /// <summary>"Ali Yılmaz" -> "AY"</summary>
        private static string BasHarfler(string metin)
        {
            // Sadece harfle başlayan kelimeler alınır: "Pamuk (Kedi)" -> "PK" değil "P" + "K", parantez atlanır.
            var parcalar = metin.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(k => k.TrimStart('(', '"', '\''))
                .Where(k => k.Length > 0 && char.IsLetter(k[0]))
                .ToArray();
            if (parcalar.Length == 0) return "";
            string harfler = parcalar[0][..1] + (parcalar.Length > 1 ? parcalar[^1][..1] : "");
            return harfler.ToUpper(new System.Globalization.CultureInfo("tr-TR"));
        }
    }
}
