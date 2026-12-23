using System;
using System.Drawing;
using System.Windows.Forms;
using TeamPanelCRM.Data;
using TeamPanelCRM.Models;
using TeamPanelCRM.UI;

namespace TeamPanelCRM.Forms
{
    public class AdminForm : Form
    {
        private ListView lvUsers;
        private TextBox txtNewName;

        public AdminForm()
        {
            Text = "مدیریت کاربران";
            AppTheme.StyleForm(this);
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(560, 440);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 52;
            header.BackColor = AppTheme.Primary;
            var title = new Label();
            title.Text = "مدیریت کاربران سیستم";
            title.ForeColor = Color.White;
            title.Font = AppTheme.FontHeader;
            title.AutoSize = true;
            title.Left = 16;
            title.Top = 14;
            header.Controls.Add(title);

            lvUsers = new ListView();
            AppTheme.StyleListView(lvUsers);
            lvUsers.Dock = DockStyle.Fill;
            lvUsers.Columns.Add("نام کاربر", 220);
            lvUsers.Columns.Add("شناسه", 100);
            lvUsers.Columns.Add("نقش", 100);
            lvUsers.Columns.Add("وضعیت", 100);

            var cms = new ContextMenuStrip();
            cms.Items.Add("ریست رمز به ۱۱۰", null, delegate { ResetPass(); });
            cms.Items.Add("حذف کاربر", null, delegate { DeleteUser(); });
            lvUsers.ContextMenuStrip = cms;

            var bottom = new Panel();
            bottom.Dock = DockStyle.Bottom;
            bottom.Height = 90;
            bottom.BackColor = Color.White;
            bottom.Padding = new Padding(16);

            var lbl = new Label();
            lbl.Text = "افزودن کاربر جدید (رمز اولیه: ۱۱۰)";
            lbl.AutoSize = true;
            lbl.Left = 16;
            lbl.Top = 12;
            lbl.ForeColor = AppTheme.TextMuted;
            lbl.Font = AppTheme.FontSmall;

            txtNewName = new TextBox();
            txtNewName.Width = 280;
            txtNewName.Left = 16;
            txtNewName.Top = 36;
            txtNewName.BorderStyle = BorderStyle.FixedSingle;
            txtNewName.Font = AppTheme.FontRegular;

            var btnAdd = AppTheme.PrimaryButton("افزودن کاربر", 120, 32);
            btnAdd.Left = 310;
            btnAdd.Top = 32;
            btnAdd.Click += delegate
            {
                string name = txtNewName.Text.Trim();
                if (name.Length == 0) return;
                try
                {
                    UserRepository.AddUser(name);
                    txtNewName.Clear();
                    LoadUsers();
                    MessageBox.Show("کاربر اضافه شد.\nرمز اولیه: ۱۱۰", "موفق", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطا: " + ex.Message);
                }
            };

            bottom.Controls.Add(lbl);
            bottom.Controls.Add(txtNewName);
            bottom.Controls.Add(btnAdd);

            Controls.Add(lvUsers);
            Controls.Add(bottom);
            Controls.Add(header);
            LoadUsers();
        }

        private void LoadUsers()
        {
            lvUsers.Items.Clear();
            foreach (var u in UserRepository.GetActiveUsers())
            {
                var item = new ListViewItem(new string[] {
                    u.Name,
                    u.Id,
                    u.IsAdmin ? "مدیر سیستم" : "کاربر",
                    "فعال"
                });
                item.Tag = u;
                if (u.IsAdmin) item.ForeColor = AppTheme.Primary;
                lvUsers.Items.Add(item);
            }
        }

        private void ResetPass()
        {
            if (lvUsers.SelectedItems.Count == 0) return;
            var u = lvUsers.SelectedItems[0].Tag as User;
            if (u == null || u.IsAdmin) return;
            UserRepository.ResetPassword(u.Id);
            MessageBox.Show("رمز کاربر به ۱۱۰ برگشت.", "انجام شد");
        }

        private void DeleteUser()
        {
            if (lvUsers.SelectedItems.Count == 0) return;
            var u = lvUsers.SelectedItems[0].Tag as User;
            if (u == null || u.IsAdmin)
            {
                MessageBox.Show("نمی‌توان مدیر را حذف کرد.");
                return;
            }
            if (MessageBox.Show("حذف کاربر و تمام وظایف/یادداشت‌های او؟", "تأیید", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                UserRepository.RemoveUser(u.Id);
                LoadUsers();
            }
        }
    }
}
