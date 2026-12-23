using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using TeamPanelCRM.Data;
using TeamPanelCRM.Models;
using TeamPanelCRM.UI;

namespace TeamPanelCRM.Forms
{
    public class LoginForm : Form
    {
        private ComboBox cmbUsers;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblError;
        private Panel card;
        private Panel pnlServer;
        private TextBox txtServer, txtDbUser, txtDbPass;
        private Label lblConnStatus;
        private bool _serverPanelVisible;

        public User LoggedInUser { get; private set; }
        public string ServerIpFilePath { get; private set; }

        public LoginForm()
        {
            Text = "ورود | پنل مدیریت تیم";
            AppTheme.StyleForm(this);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            ClientSize = new Size(480, 580);
            BackColor = AppTheme.PrimaryDark;
            DoubleBuffered = true;

            BuildUi();
            TryLoadUsers();
            AcceptButton = btnLogin;
        }

        private void BuildUi()
        {
            Paint += delegate(object s, PaintEventArgs e)
            {
                using (var br = new LinearGradientBrush(ClientRectangle, AppTheme.PrimaryDark, AppTheme.Primary, 90f))
                    e.Graphics.FillRectangle(br, ClientRectangle);
            };

            card = new Panel();
            card.Width = 400;
            card.Height = 500;
            card.BackColor = Color.White;
            card.Left = (ClientSize.Width - 400) / 2;
            card.Top = 30;

            var logo = new Panel();
            logo.Size = new Size(64, 64);
            logo.Left = (card.Width - 64) / 2;
            logo.Top = 20;
            logo.Paint += delegate(object s, PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var br = new SolidBrush(AppTheme.Primary))
                    e.Graphics.FillEllipse(br, 0, 0, 63, 63);
                using (var f = new Font("Segoe UI", 18f, FontStyle.Bold))
                using (var sf = new StringFormat())
                {
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    e.Graphics.DrawString("TP", f, Brushes.White, new RectangleF(0, 0, 64, 64), sf);
                }
            };

            var lblTitle = new Label();
            lblTitle.Text = "پنل مدیریت تیم و CRM";
            lblTitle.Font = AppTheme.FontTitle;
            lblTitle.ForeColor = AppTheme.TextMain;
            lblTitle.AutoSize = false;
            lblTitle.Width = card.Width;
            lblTitle.Height = 28;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Top = 92;

            var lblSub = new Label();
            lblSub.Text = "برای ادامه وارد حساب کاربری شوید";
            lblSub.Font = AppTheme.FontSmall;
            lblSub.ForeColor = AppTheme.TextMuted;
            lblSub.AutoSize = false;
            lblSub.Width = card.Width;
            lblSub.Height = 20;
            lblSub.TextAlign = ContentAlignment.MiddleCenter;
            lblSub.Top = 120;

            var lblUser = new Label();
            lblUser.Text = "انتخاب کاربر";
            lblUser.Font = AppTheme.FontBold;
            lblUser.ForeColor = AppTheme.TextMain;
            lblUser.AutoSize = true;
            lblUser.Left = 40;
            lblUser.Top = 150;

            cmbUsers = new ComboBox();
            cmbUsers.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUsers.Font = AppTheme.FontRegular;
            cmbUsers.Left = 40;
            cmbUsers.Top = 172;
            cmbUsers.Width = 320;
            cmbUsers.FlatStyle = FlatStyle.Flat;

            var lblPass = new Label();
            lblPass.Text = "رمز عبور";
            lblPass.Font = AppTheme.FontBold;
            lblPass.ForeColor = AppTheme.TextMain;
            lblPass.AutoSize = true;
            lblPass.Left = 40;
            lblPass.Top = 210;

            txtPassword = new TextBox();
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.Font = AppTheme.FontRegular;
            txtPassword.Left = 40;
            txtPassword.Top = 232;
            txtPassword.Width = 320;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    DoLogin();
                }
            };

            btnLogin = AppTheme.PrimaryButton("ورود به سامانه", 320, 42);
            btnLogin.Left = 40;
            btnLogin.Top = 280;
            btnLogin.Click += delegate(object s, EventArgs e) { DoLogin(); };

            lblError = new Label();
            lblError.ForeColor = AppTheme.Danger;
            lblError.Font = AppTheme.FontSmall;
            lblError.AutoSize = false;
            lblError.Width = 320;
            lblError.Height = 36;
            lblError.Left = 40;
            lblError.Top = 328;
            lblError.TextAlign = ContentAlignment.TopCenter;

            var btnToggleServer = AppTheme.SecondaryButton("تنظیمات اتصال به سرور", 320, 32);
            btnToggleServer.Left = 40;
            btnToggleServer.Top = 370;
            btnToggleServer.Click += delegate { ToggleServerPanel(); };

            // پنل تنظیمات سرور (پنهان)
            pnlServer = new Panel();
            pnlServer.Left = 30;
            pnlServer.Top = 408;
            pnlServer.Width = 340;
            pnlServer.Height = 0;
            pnlServer.Visible = false;
            pnlServer.BackColor = Color.FromArgb(248, 250, 252);

            var lblSrv = new Label();
            lblSrv.Text = "آدرس سرور (IP یا نام)";
            lblSrv.Font = AppTheme.FontSmall;
            lblSrv.ForeColor = AppTheme.TextMuted;
            lblSrv.AutoSize = true;
            lblSrv.Left = 10;
            lblSrv.Top = 8;

            txtServer = new TextBox();
            txtServer.Left = 10;
            txtServer.Top = 26;
            txtServer.Width = 320;
            txtServer.BorderStyle = BorderStyle.FixedSingle;
            txtServer.Text = ConnectionHelper.GetServerFromConfig();

            var lblDbU = new Label();
            lblDbU.Text = "کاربر SQL";
            lblDbU.Font = AppTheme.FontSmall;
            lblDbU.ForeColor = AppTheme.TextMuted;
            lblDbU.AutoSize = true;
            lblDbU.Left = 10;
            lblDbU.Top = 54;

            txtDbUser = new TextBox();
            txtDbUser.Left = 10;
            txtDbUser.Top = 72;
            txtDbUser.Width = 150;
            txtDbUser.BorderStyle = BorderStyle.FixedSingle;
            txtDbUser.Text = ConnectionHelper.GetUserIdFromConfig();

            var lblDbP = new Label();
            lblDbP.Text = "رمز SQL";
            lblDbP.Font = AppTheme.FontSmall;
            lblDbP.ForeColor = AppTheme.TextMuted;
            lblDbP.AutoSize = true;
            lblDbP.Left = 170;
            lblDbP.Top = 54;

            txtDbPass = new TextBox();
            txtDbPass.Left = 170;
            txtDbPass.Top = 72;
            txtDbPass.Width = 160;
            txtDbPass.BorderStyle = BorderStyle.FixedSingle;
            txtDbPass.UseSystemPasswordChar = true;
            txtDbPass.Text = ConnectionHelper.GetPasswordFromConfig();

            var btnTest = AppTheme.SecondaryButton("تست اتصال", 100, 28);
            btnTest.Left = 10;
            btnTest.Top = 108;
            btnTest.Click += BtnTest_Click;

            var btnSaveConn = AppTheme.PrimaryButton("ذخیره و بارگذاری کاربران", 200, 28);
            btnSaveConn.Left = 120;
            btnSaveConn.Top = 108;
            btnSaveConn.Click += BtnSaveConn_Click;

            lblConnStatus = new Label();
            lblConnStatus.Left = 10;
            lblConnStatus.Top = 142;
            lblConnStatus.Width = 320;
            lblConnStatus.Height = 36;
            lblConnStatus.Font = AppTheme.FontSmall;
            lblConnStatus.ForeColor = AppTheme.TextMuted;

            // پیشنهاد IP از فایل
            var suggested = ConnectionHelper.TryReadServerIpFile();
            if (!string.IsNullOrEmpty(suggested) && string.IsNullOrWhiteSpace(txtServer.Text))
                txtServer.Text = suggested;

            pnlServer.Controls.Add(lblSrv);
            pnlServer.Controls.Add(txtServer);
            pnlServer.Controls.Add(lblDbU);
            pnlServer.Controls.Add(txtDbUser);
            pnlServer.Controls.Add(lblDbP);
            pnlServer.Controls.Add(txtDbPass);
            pnlServer.Controls.Add(btnTest);
            pnlServer.Controls.Add(btnSaveConn);
            pnlServer.Controls.Add(lblConnStatus);

            card.Controls.Add(logo);
            card.Controls.Add(lblTitle);
            card.Controls.Add(lblSub);
            card.Controls.Add(lblUser);
            card.Controls.Add(cmbUsers);
            card.Controls.Add(lblPass);
            card.Controls.Add(txtPassword);
            card.Controls.Add(btnLogin);
            card.Controls.Add(lblError);
            card.Controls.Add(btnToggleServer);
            card.Controls.Add(pnlServer);
            Controls.Add(card);
        }

        private void ToggleServerPanel()
        {
            _serverPanelVisible = !_serverPanelVisible;
            if (_serverPanelVisible)
            {
                pnlServer.Visible = true;
                pnlServer.Height = 185;
                card.Height = 620;
                ClientSize = new Size(480, 700);
            }
            else
            {
                pnlServer.Visible = false;
                pnlServer.Height = 0;
                card.Height = 500;
                ClientSize = new Size(480, 580);
            }
            card.Left = (ClientSize.Width - card.Width) / 2;
        }

        private void BtnTest_Click(object sender, EventArgs e)
        {
            string msg;
            bool ok = ConnectionHelper.TestConnection(txtServer.Text, txtDbUser.Text, txtDbPass.Text, out msg);
            lblConnStatus.Text = msg;
            lblConnStatus.ForeColor = ok ? AppTheme.Accent : AppTheme.Danger;
        }

        private void BtnSaveConn_Click(object sender, EventArgs e)
        {
            string msg;
            if (!ConnectionHelper.SaveConnectionString(txtServer.Text, txtDbUser.Text, txtDbPass.Text, out msg))
            {
                lblConnStatus.Text = msg;
                lblConnStatus.ForeColor = AppTheme.Danger;
                return;
            }
            lblConnStatus.Text = msg;
            lblConnStatus.ForeColor = AppTheme.Accent;
            TryLoadUsers();
        }

        private void TryLoadUsers()
        {
            try
            {
                cmbUsers.Items.Clear();
                var users = UserRepository.GetActiveUsers();
                foreach (var u in users)
                    cmbUsers.Items.Add(u);
                cmbUsers.DisplayMember = "Name";
                cmbUsers.ValueMember = "Id";
                if (cmbUsers.Items.Count > 0)
                    cmbUsers.SelectedIndex = 0;
                btnLogin.Enabled = true;
                lblError.Text = "";
            }
            catch (Exception ex)
            {
                lblError.Text = "خطا در اتصال به سرور. تنظیمات اتصال را باز کنید.\n" + ex.Message;
                btnLogin.Enabled = false;
                if (!_serverPanelVisible)
                    ToggleServerPanel();
            }
        }

        private void DoLogin()
        {
            lblError.Text = "";
            var selected = cmbUsers.SelectedItem as User;
            if (selected == null)
            {
                lblError.Text = "لطفاً کاربر را انتخاب کنید.";
                return;
            }
            try
            {
                if (!UserRepository.ValidateLogin(selected.Id, txtPassword.Text))
                {
                    lblError.Text = "رمز عبور اشتباه است.";
                    txtPassword.SelectAll();
                    txtPassword.Focus();
                    return;
                }
                LoggedInUser = UserRepository.GetById(selected.Id);
                if (LoggedInUser != null && LoggedInUser.IsAdmin)
                {
                    try { ServerIpFilePath = ServerIpHelper.WriteServerIpFile(LoggedInUser.Name); }
                    catch { }
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                lblError.Text = "خطا: " + ex.Message;
                if (!_serverPanelVisible)
                    ToggleServerPanel();
            }
        }
    }
}
