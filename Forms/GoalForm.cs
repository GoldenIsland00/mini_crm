using System;
using System.Drawing;
using System.Windows.Forms;
using TeamPanelCRM.Data;
using TeamPanelCRM.Models;
using TeamPanelCRM.UI;

namespace TeamPanelCRM.Forms
{
    /// <summary>
    /// فرم تعیین هدف ماهانه — فروش فقط بر اساس تعداد
    /// </summary>
    public class GoalForm : Form
    {
        private readonly string _userId;
        private readonly int _year;
        private readonly int _month;
        private TextBox txtSalesCount, txtSupportAmount, txtSupportCount;

        public bool Saved { get; private set; }

        private static readonly string[] MonthNames = new string[]
        {
            "فروردین", "اردیبهشت", "خرداد", "تیر", "مرداد", "شهریور",
            "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند"
        };

        public GoalForm(string userId, int year, int month, MonthlyGoal existing)
        {
            _userId = userId;
            _year = year;
            _month = month;

            Text = "هدف ماهانه";
            AppTheme.StyleForm(this);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(440, 380);
            MaximizeBox = false;
            MinimizeBox = false;

            string monthName = (month >= 1 && month <= 12) ? MonthNames[month - 1] : month.ToString();

            var header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 70;
            header.BackColor = AppTheme.Primary;

            var t1 = new Label();
            t1.Text = "تعیین هدف ماه " + monthName + " " + year;
            t1.ForeColor = Color.White;
            t1.Font = AppTheme.FontHeader;
            t1.AutoSize = true;
            t1.Left = 16;
            t1.Top = 12;

            var t2 = new Label();
            t2.Text = "هدف فروش فقط با تعداد تعریف می‌شود";
            t2.ForeColor = Color.FromArgb(220, 220, 255);
            t2.Font = AppTheme.FontSmall;
            t2.AutoSize = true;
            t2.Left = 16;
            t2.Top = 42;
            header.Controls.Add(t1);
            header.Controls.Add(t2);

            var body = new Panel();
            body.Dock = DockStyle.Fill;
            body.Padding = new Padding(20);
            body.BackColor = Color.White;

            int y = 20;
            AddSection(body, "هدف فروش (تعداد)", ref y);
            txtSalesCount = AddField(body, "تعداد فروش هدف این ماه", ref y);

            y += 8;
            AddSection(body, "هدف پشتیبانی", ref y);
            txtSupportAmount = AddField(body, "مبلغ هدف پشتیبانی (تومان)", ref y);
            txtSupportCount = AddField(body, "تعداد مورد پشتیبانی هدف", ref y);

            if (existing != null)
            {
                txtSalesCount.Text = existing.SalesTargetCount.ToString();
                txtSupportAmount.Text = existing.SupportTargetAmount.ToString("0");
                txtSupportCount.Text = existing.SupportTargetCount.ToString();
            }

            var btnSave = AppTheme.PrimaryButton("ذخیره هدف ماه", 160, 36);
            btnSave.Left = 140;
            btnSave.Top = y + 16;
            btnSave.Click += BtnSave_Click;
            body.Controls.Add(btnSave);

            Controls.Add(body);
            Controls.Add(header);
        }

        private void AddSection(Panel p, string text, ref int y)
        {
            var l = new Label();
            l.Text = text;
            l.Font = AppTheme.FontBold;
            l.ForeColor = AppTheme.Primary;
            l.AutoSize = true;
            l.Left = 20;
            l.Top = y;
            p.Controls.Add(l);
            y += 26;
        }

        private TextBox AddField(Panel p, string label, ref int y)
        {
            var l = new Label();
            l.Text = label;
            l.Font = AppTheme.FontSmall;
            l.ForeColor = AppTheme.TextMuted;
            l.AutoSize = true;
            l.Left = 20;
            l.Top = y;
            p.Controls.Add(l);
            y += 18;

            var t = new TextBox();
            t.Left = 20;
            t.Top = y;
            t.Width = 380;
            t.BorderStyle = BorderStyle.FixedSingle;
            t.Font = AppTheme.FontRegular;
            p.Controls.Add(t);
            y += 32;
            return t;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            decimal spa = 0;
            int sc = 0, spc = 0;
            decimal.TryParse((txtSupportAmount.Text ?? "").Replace(",", ""), out spa);
            int.TryParse(txtSalesCount.Text, out sc);
            int.TryParse(txtSupportCount.Text, out spc);

            if (sc <= 0 && spa <= 0 && spc <= 0)
            {
                MessageBox.Show("حداقل یک هدف را وارد کنید.", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var g = new MonthlyGoal();
            g.UserId = _userId;
            g.ShamsiYear = _year;
            g.ShamsiMonth = _month;
            g.SalesTargetAmount = 0; // فروش فقط تعداد
            g.SalesTargetCount = sc;
            g.SupportTargetAmount = spa;
            g.SupportTargetCount = spc;
            GoalRepository.SaveGoal(g);
            Saved = true;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
