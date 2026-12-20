using System;
using System.Drawing;
using System.Windows.Forms;
using BrightIdeasSoftware;

namespace BulkCrapUninstaller.Functions.Tools
{
    /// <summary>
    /// WinForms dark mode doesn't touch hard-coded white backgrounds from the designers.
    /// Call Apply(this) after InitializeComponent on forms that use them.
    /// </summary>
    internal static class DarkTheme
    {
        private static readonly Color Surface = Color.FromArgb(0x20, 0x20, 0x20);
        private static readonly Color Text = Color.FromArgb(0xF0, 0xF0, 0xF0);

        private static readonly System.Collections.Generic.HashSet<Control> Seen = new();

        public static void Apply(Control root)
        {
            if (!Application.IsDarkModeEnabled) return;
            Recolor(root);
        }

        /// <summary>Recolor every form (and controls added later) once; call after SetColorMode.</summary>
        public static void Install()
        {
            if (!Application.IsDarkModeEnabled) return;
            var timer = new Timer { Interval = 250 };
            timer.Tick += (_, _) =>
            {
                foreach (Form f in Application.OpenForms)
                    if (Seen.Add(f)) Safe(() => { Recolor(f); Watch(f); });
            };
            timer.Start();
        }

        // shortcut: theming is cosmetic, so a failure is swallowed instead of crashing the app; log it if this ever hides a real bug
        private static void Safe(Action action)
        {
            try { action(); }
            catch (Exception) { }
        }

        private static void Watch(Control c)
        {
            c.ControlAdded += (_, e) => Safe(() => { Recolor(e.Control); Watch(e.Control); });
            foreach (Control child in c.Controls) Watch(child);
        }

        /// <summary>Only lighten dark toolbar/menu icons, leave backgrounds alone.</summary>
        public static void ApplyIcons(Control root)
        {
            if (!Application.IsDarkModeEnabled) return;
            if (root is ToolStrip strip) RecolorItems(strip.Items);
            foreach (Control child in root.Controls) ApplyIcons(child);
        }

        private static void Recolor(Control c)
        {
            if (c is TabPage page)
            {
                page.UseVisualStyleBackColor = false; // themed page face is white and ignores BackColor
                page.BackColor = Surface;
                page.ForeColor = Text;
            }

            var back = c.BackColor.ToArgb();
            if (back == Color.White.ToArgb() || back == SystemColors.ControlLightLight.ToArgb() || back == SystemColors.Window.ToArgb())
            {
                c.BackColor = Surface;
                c.ForeColor = Text;
            }
            else if (c is not ObjectListView && c.ForeColor.GetBrightness() < 0.4f && c.BackColor.GetBrightness() < 0.4f)
            {
                c.ForeColor = Text; // dark text left over on a dark background
            }

            if (c is ObjectListView olv)
            {
                var header = new HeaderFormatStyle();
                header.SetForeColor(Color.FromArgb(0xD0, 0xD0, 0xD0));
                header.SetBackColor(Color.FromArgb(0x2B, 0x2B, 0x2B));
                header.Hot.BackColor = Color.FromArgb(0x3A, 0x3A, 0x3A);
                olv.HeaderFormatStyle = header;
                var links = olv.HyperlinkStyle ??= new HyperlinkStyle(); // null on lists that never set one
                links.Normal.ForeColor = Color.FromArgb(0x6C, 0xB6, 0xFF);
                links.Visited.ForeColor = Color.FromArgb(0xC5, 0x8A, 0xF8);
                olv.GridLines = false; // native grid lines are bright white
            }

            if (c is LinkLabel link)
            {
                link.LinkColor = Color.FromArgb(0x8A, 0xB4, 0xF8);
                link.ActiveLinkColor = Color.FromArgb(0xB5, 0xD0, 0xFA);
                link.VisitedLinkColor = Color.FromArgb(0xC5, 0x8A, 0xF8);
            }

            if (c is ToolStrip strip) RecolorItems(strip.Items);

            foreach (Control child in c.Controls) Recolor(child);
        }

        private static void RecolorItems(ToolStripItemCollection items)
        {
            foreach (ToolStripItem item in items)
            {
                if (item.Image is Bitmap bmp) item.Image = Lighten(bmp);
                if (item is ToolStripDropDownItem drop) RecolorItems(drop.DropDownItems);
            }
        }

        /// <summary>Copy of the icon where near-black/gray pixels become light; colored pixels are kept.</summary>
        private static Bitmap Lighten(Bitmap src)
        {
            var result = new Bitmap(src.Width, src.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            for (var y = 0; y < src.Height; y++)
            for (var x = 0; x < src.Width; x++)
            {
                var p = src.GetPixel(x, y);
                var max = Math.Max(p.R, Math.Max(p.G, p.B));
                var min = Math.Min(p.R, Math.Min(p.G, p.B));
                var darkGray = max < 140 && max - min < 50;
                result.SetPixel(x, y, darkGray ? Color.FromArgb(p.A, 255 - p.R, 255 - p.G, 255 - p.B) : p);
            }
            return result;
        }
    }
}
