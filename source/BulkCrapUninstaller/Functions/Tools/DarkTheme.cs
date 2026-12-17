using System;
using System.Drawing;
using System.Windows.Forms;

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

        public static void Apply(Control root)
        {
            if (!Application.IsDarkModeEnabled) return;
            Recolor(root);
        }

        [System.Runtime.InteropServices.DllImport("uxtheme.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hwnd, string subAppName, string subIdList);

        /// <summary>Native dark list theme: light group headers (letters) and dark scrollbars.</summary>
        public static void ApplyListTheme(Control list)
        {
            if (!Application.IsDarkModeEnabled) return;
            void Set() => SetWindowTheme(list.Handle, "DarkMode_Explorer", null);
            if (list.IsHandleCreated) Set();
            list.HandleCreated += (_, _) => Set();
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
            var back = c.BackColor.ToArgb();
            if (back == Color.White.ToArgb() || back == SystemColors.ControlLightLight.ToArgb())
            {
                c.BackColor = Surface;
                c.ForeColor = Text;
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
