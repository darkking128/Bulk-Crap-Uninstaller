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

            foreach (Control child in c.Controls) Recolor(child);
        }
    }
}
