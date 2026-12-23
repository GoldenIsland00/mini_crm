using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace TeamPanelCRM.UI
{
    public static class AppTheme
    {
        // پالت مدرن‌تر
        public static readonly Color Primary = Color.FromArgb(79, 70, 229);
        public static readonly Color PrimaryDark = Color.FromArgb(49, 46, 129);
        public static readonly Color PrimaryLight = Color.FromArgb(224, 231, 255);
        public static readonly Color Accent = Color.FromArgb(16, 185, 129);
        public static readonly Color Danger = Color.FromArgb(239, 68, 68);
        public static readonly Color Warning = Color.FromArgb(245, 158, 11);
        public static readonly Color Bg = Color.FromArgb(241, 245, 249);
        public static readonly Color Card = Color.White;
        public static readonly Color Border = Color.FromArgb(226, 232, 240);
        public static readonly Color TextMain = Color.FromArgb(15, 23, 42);
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);
        public static readonly Color Sidebar = Color.FromArgb(15, 23, 42);
        public static readonly Color SidebarHover = Color.FromArgb(30, 41, 59);
        public static readonly Color CardShadow = Color.FromArgb(226, 232, 240);

        public static readonly Font FontRegular = new Font("Segoe UI", 9.75f, FontStyle.Regular);
        public static readonly Font FontBold = new Font("Segoe UI", 9.75f, FontStyle.Bold);
        public static readonly Font FontTitle = new Font("Segoe UI", 15f, FontStyle.Bold);
        public static readonly Font FontHeader = new Font("Segoe UI", 11.5f, FontStyle.Bold);
        public static readonly Font FontSmall = new Font("Segoe UI", 8.5f, FontStyle.Regular);

        public static void StyleForm(Form f)
        {
            f.Font = FontRegular;
            f.BackColor = Bg;
            f.ForeColor = TextMain;
            f.RightToLeft = RightToLeft.Yes;
            f.RightToLeftLayout = true;
        }

        public static Button PrimaryButton(string text, int width, int height)
        {
            var b = new Button();
            b.Text = text;
            b.Width = width;
            b.Height = height;
            b.FlatStyle = FlatStyle.Flat;
            b.BackColor = Primary;
            b.ForeColor = Color.White;
            b.Font = FontBold;
            b.Cursor = Cursors.Hand;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = PrimaryDark;
            b.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 48, 163);
            return b;
        }

        public static Button SecondaryButton(string text, int width, int height)
        {
            var b = new Button();
            b.Text = text;
            b.Width = width;
            b.Height = height;
            b.FlatStyle = FlatStyle.Flat;
            b.BackColor = Color.White;
            b.ForeColor = TextMain;
            b.Font = FontRegular;
            b.Cursor = Cursors.Hand;
            b.FlatAppearance.BorderColor = Border;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.MouseOverBackColor = PrimaryLight;
            return b;
        }

        public static Button DangerButton(string text, int width, int height)
        {
            var b = PrimaryButton(text, width, height);
            b.BackColor = Danger;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
            return b;
        }

        public static Button AccentButton(string text, int width, int height)
        {
            var b = PrimaryButton(text, width, height);
            b.BackColor = Accent;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(5, 150, 105);
            return b;
        }

        public static void StyleListView(ListView lv)
        {
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.GridLines = false;
            lv.BorderStyle = BorderStyle.FixedSingle;
            lv.Font = FontRegular;
            lv.BackColor = Color.White;
            lv.ForeColor = TextMain;
            lv.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            EnableDoubleBuffer(lv);
        }

        public static Panel MakeCard(int width, int height)
        {
            var p = new Panel();
            p.Width = width;
            p.Height = height;
            p.BackColor = Card;
            p.Padding = new Padding(12);
            return p;
        }

        public static void EnableDoubleBuffer(Control c)
        {
            try
            {
                typeof(Control).GetProperty("DoubleBuffered",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                    .SetValue(c, true, null);
            }
            catch { }
        }
    }
}
