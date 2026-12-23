using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TeamPanelCRM.Data;
using TeamPanelCRM.Models;
using TeamPanelCRM.UI;

namespace TeamPanelCRM.Forms
{
    public class MainForm : Form
    {
        private readonly User _currentUser;
        private string _viewUserId;
        private string _noteFilter = "today";
        private string _activeModule = "work";
        private string _editingLeadId;

        private Panel pnlSidebar, pnlContent, pnlTop, pnlStats;
        private Panel pnlWork, pnlNotes, pnlSales, pnlReports;
        private Label lblWho, lblPageTitle, lblDate;
        private ComboBox cmbUsers;
        private ListView lvTasks, lvNotes, lvLeads, lvReport;
        private TextBox txtNewTask, txtLeadSearch;
        private ComboBox cmbLeadStageFilter;
        private TextBox txtLeadName, txtLeadCompany, txtLeadPhone, txtLeadEmail, txtLeadValue, txtLeadNotes;
        private ComboBox cmbLeadSource, cmbLeadStage, cmbLeadAssignee;
        private DateTimePicker dtpLeadFollowup;
        private TextBox txtNoteName, txtNotePhone, txtNotePkg, txtNoteText;
        private DateTimePicker dtpNote;
        private StatusStrip status;
        private ToolStripStatusLabel statusLbl;
        private Button btnNavWork, btnNavNotes, btnNavSales, btnNavReports, btnNavGoals, btnNavAdmin;
        private Panel pnlGoals;
        private Panel pnlReportCards;

        public MainForm(User currentUser)
        {
            _currentUser = currentUser;
            _viewUserId = currentUser.Id;

            Text = "پنل مدیریت تیم و CRM فروش";
            AppTheme.StyleForm(this);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1150, 720);
            DoubleBuffered = true;

            BuildShell();
            ShowModule("work");
            LoadAll();
        }

        private void BuildShell()
        {
            pnlSidebar = new Panel();
            pnlSidebar.Dock = DockStyle.Right;
            pnlSidebar.Width = 230;
            pnlSidebar.BackColor = AppTheme.Sidebar;

            var lblBrand = new Label();
            lblBrand.Text = "Team Panel";
            lblBrand.ForeColor = Color.White;
            lblBrand.Font = AppTheme.FontTitle;
            lblBrand.AutoSize = false;
            lblBrand.Width = 230;
            lblBrand.Height = 48;
            lblBrand.TextAlign = ContentAlignment.MiddleCenter;
            lblBrand.Top = 12;

            var lblBrandSub = new Label();
            lblBrandSub.Text = "مدیریت تیم و فروش";
            lblBrandSub.ForeColor = Color.FromArgb(180, 180, 220);
            lblBrandSub.Font = AppTheme.FontSmall;
            lblBrandSub.AutoSize = false;
            lblBrandSub.Width = 230;
            lblBrandSub.Height = 22;
            lblBrandSub.TextAlign = ContentAlignment.MiddleCenter;
            lblBrandSub.Top = 56;

            btnNavWork = MakeNavButton("وظایف روزانه", 95);
            btnNavNotes = MakeNavButton("یادداشت و یادآوری", 145);
            btnNavSales = MakeNavButton("قیف فروش (CRM)", 195);
            btnNavReports = MakeNavButton("گزارش و آمار", 245);
            btnNavGoals = MakeNavButton("اهداف ماهانه", 295);

            btnNavWork.Click += delegate { ShowModule("work"); };
            btnNavNotes.Click += delegate { ShowModule("notes"); };
            btnNavSales.Click += delegate { ShowModule("sales"); };
            btnNavReports.Click += delegate { ShowModule("reports"); };
            btnNavGoals.Click += delegate { ShowModule("goals"); };

            pnlSidebar.Controls.Add(lblBrand);
            pnlSidebar.Controls.Add(lblBrandSub);
            pnlSidebar.Controls.Add(btnNavWork);
            pnlSidebar.Controls.Add(btnNavNotes);
            pnlSidebar.Controls.Add(btnNavSales);
            pnlSidebar.Controls.Add(btnNavReports);
            pnlSidebar.Controls.Add(btnNavGoals);

            if (_currentUser.IsAdmin)
            {
                btnNavAdmin = MakeNavButton("مدیریت کاربران", 345);
                btnNavAdmin.Click += delegate
                {
                    using (var f = new AdminForm())
                    {
                        f.ShowDialog(this);
                        ReloadUserCombo();
                    }
                };
                pnlSidebar.Controls.Add(btnNavAdmin);
            }

            var btnLogout = AppTheme.DangerButton("خروج از حساب", 190, 36);
            btnLogout.Left = 20;
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogout.Click += delegate { Close(); };
            pnlSidebar.Resize += delegate { btnLogout.Top = pnlSidebar.Height - 60; };
            btnLogout.Top = 600;
            pnlSidebar.Controls.Add(btnLogout);

            pnlTop = new Panel();
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Height = 58;
            pnlTop.BackColor = Color.White;

            lblPageTitle = new Label();
            lblPageTitle.Text = "وظایف روزانه";
            lblPageTitle.Font = AppTheme.FontHeader;
            lblPageTitle.ForeColor = AppTheme.TextMain;
            lblPageTitle.AutoSize = true;
            lblPageTitle.Left = 20;
            lblPageTitle.Top = 8;

            lblDate = new Label();
            lblDate.Text = PersianDate.TodayLong();
            lblDate.Font = AppTheme.FontSmall;
            lblDate.ForeColor = AppTheme.TextMuted;
            lblDate.AutoSize = true;
            lblDate.Left = 20;
            lblDate.Top = 34;

            lblWho = new Label();
            lblWho.Text = _currentUser.Name + (_currentUser.IsAdmin ? "  |  مدیر" : "");
            lblWho.Font = AppTheme.FontBold;
            lblWho.ForeColor = AppTheme.Primary;
            lblWho.AutoSize = true;
            lblWho.Top = 20;

            var btnPass = AppTheme.SecondaryButton("تغییر رمز", 90, 30);
            btnPass.Top = 14;
            btnPass.Click += BtnChangePass_Click;

            pnlTop.Controls.Add(lblPageTitle);
            pnlTop.Controls.Add(lblDate);
            pnlTop.Controls.Add(lblWho);
            pnlTop.Controls.Add(btnPass);
            pnlTop.Resize += delegate
            {
                btnPass.Left = pnlTop.Width - 110;
                lblWho.Left = pnlTop.Width - 300;
            };

            pnlStats = new Panel();
            pnlStats.Dock = DockStyle.Top;
            pnlStats.Height = 96;
            pnlStats.BackColor = AppTheme.Bg;

            pnlWork = new Panel(); pnlWork.Dock = DockStyle.Fill; pnlWork.BackColor = AppTheme.Bg;
            pnlNotes = new Panel(); pnlNotes.Dock = DockStyle.Fill; pnlNotes.BackColor = AppTheme.Bg; pnlNotes.Visible = false;
            pnlSales = new Panel(); pnlSales.Dock = DockStyle.Fill; pnlSales.BackColor = AppTheme.Bg; pnlSales.Visible = false;
            pnlReports = new Panel(); pnlReports.Dock = DockStyle.Fill; pnlReports.BackColor = AppTheme.Bg; pnlReports.Visible = false;
            pnlGoals = new Panel(); pnlGoals.Dock = DockStyle.Fill; pnlGoals.BackColor = AppTheme.Bg; pnlGoals.Visible = false;

            BuildWorkUi(pnlWork);
            BuildNotesUi(pnlNotes);
            BuildSalesUi(pnlSales);
            BuildReportsUi(pnlReports);
            BuildGoalsUi(pnlGoals);

            status = new StatusStrip();
            status.BackColor = Color.White;
            status.SizingGrip = false;
            statusLbl = new ToolStripStatusLabel();
            statusLbl.Text = "آماده  |  " + PersianDate.TodayLong();
            statusLbl.ForeColor = AppTheme.TextMuted;
            status.Items.Add(statusLbl);

            pnlContent = new Panel();
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.BackColor = AppTheme.Bg;
            pnlContent.Controls.Add(pnlWork);
            pnlContent.Controls.Add(pnlNotes);
            pnlContent.Controls.Add(pnlSales);
            pnlContent.Controls.Add(pnlReports);
            pnlContent.Controls.Add(pnlGoals);
            pnlContent.Controls.Add(pnlStats);
            pnlContent.Controls.Add(pnlTop);

            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            Controls.Add(status);
        }

        private Button MakeNavButton(string text, int top)
        {
            var b = new Button();
            b.Text = "  " + text;
            b.Width = 210;
            b.Height = 42;
            b.Left = 10;
            b.Top = top;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = AppTheme.Sidebar;
            b.ForeColor = Color.FromArgb(200, 200, 230);
            b.Font = AppTheme.FontRegular;
            b.TextAlign = ContentAlignment.MiddleRight;
            b.Cursor = Cursors.Hand;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 48, 120);
            return b;
        }

        private void SetNavActive(Button active)
        {
            Button[] all = new Button[] { btnNavWork, btnNavNotes, btnNavSales, btnNavReports, btnNavGoals, btnNavAdmin };
            foreach (var b in all)
            {
                if (b == null) continue;
                b.BackColor = AppTheme.Sidebar;
                b.ForeColor = Color.FromArgb(200, 200, 230);
            }
            if (active != null)
            {
                active.BackColor = AppTheme.Primary;
                active.ForeColor = Color.White;
            }
        }

        private void ShowModule(string module)
        {
            _activeModule = module;
            pnlWork.Visible = module == "work";
            pnlNotes.Visible = module == "notes";
            pnlSales.Visible = module == "sales";
            pnlReports.Visible = module == "reports";
            pnlGoals.Visible = module == "goals";
            pnlStats.Visible = (module != "reports" && module != "goals");

            if (module == "work") { lblPageTitle.Text = "وظایف روزانه"; SetNavActive(btnNavWork); }
            else if (module == "notes") { lblPageTitle.Text = "یادداشت و یادآوری"; SetNavActive(btnNavNotes); RefreshNotes(); }
            else if (module == "sales") { lblPageTitle.Text = "قیف فروش و سرنخ‌ها"; SetNavActive(btnNavSales); RefreshLeads(); }
            else if (module == "reports") { lblPageTitle.Text = "گزارش و آمار تیم"; SetNavActive(btnNavReports); RefreshReports(); }
            else if (module == "goals") { lblPageTitle.Text = "اهداف ماهانه"; SetNavActive(btnNavGoals); RefreshGoals(); }

            lblDate.Text = PersianDate.TodayLong();
        }

        // ---------- WORK (Tasks) ----------
        private void BuildWorkUi(Panel parent)
        {
            var toolbar = new Panel();
            toolbar.Dock = DockStyle.Top;
            toolbar.Height = 52;
            toolbar.BackColor = AppTheme.Bg;

            var lblU = new Label();
            lblU.Text = "نمایش وظایف:";
            lblU.AutoSize = true;
            lblU.Top = 16;
            lblU.Left = 12;
            lblU.ForeColor = AppTheme.TextMuted;

            cmbUsers = new ComboBox();
            cmbUsers.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUsers.Width = 180;
            cmbUsers.Left = 110;
            cmbUsers.Top = 12;
            cmbUsers.Font = AppTheme.FontRegular;
            cmbUsers.SelectedIndexChanged += delegate
            {
                var u = cmbUsers.SelectedItem as User;
                if (u != null)
                {
                    _viewUserId = u.Id;
                    RefreshTasks();
                    RefreshStats();
                }
            };

            txtNewTask = new TextBox();
            txtNewTask.Width = 300;
            txtNewTask.Left = 310;
            txtNewTask.Top = 12;
            txtNewTask.BorderStyle = BorderStyle.FixedSingle;

            var btnAdd = AppTheme.PrimaryButton("افزودن وظیفه", 120, 30);
            btnAdd.Left = 620;
            btnAdd.Top = 10;
            btnAdd.Click += BtnAddTask_Click;

            toolbar.Controls.Add(lblU);
            toolbar.Controls.Add(cmbUsers);
            toolbar.Controls.Add(txtNewTask);
            toolbar.Controls.Add(btnAdd);

            var grp = new GroupBox();
            grp.Text = "فهرست وظایف";
            grp.Dock = DockStyle.Fill;
            grp.Font = AppTheme.FontBold;
            grp.Padding = new Padding(10);

            lvTasks = new ListView();
            AppTheme.StyleListView(lvTasks);
            lvTasks.Dock = DockStyle.Fill;
            lvTasks.Columns.Add("عنوان وظیفه", 450);
            lvTasks.Columns.Add("شمارش امروز", 130);
            lvTasks.Columns.Add("راهنما", 180);

            var cms = new ContextMenuStrip();
            cms.Items.Add("افزایش (+1)", null, delegate { TaskAction("inc"); });
            cms.Items.Add("کاهش (-1)", null, delegate { TaskAction("dec"); });
            cms.Items.Add("ویرایش عنوان", null, delegate { TaskAction("edit"); });
            cms.Items.Add(new ToolStripSeparator());
            cms.Items.Add("حذف وظیفه", null, delegate { TaskAction("del"); });
            lvTasks.ContextMenuStrip = cms;
            grp.Controls.Add(lvTasks);

            parent.Controls.Add(grp);
            parent.Controls.Add(toolbar);
        }

        // ---------- NOTES (separate module) ----------
        private void BuildNotesUi(Panel parent)
        {
            var form = new GroupBox();
            form.Text = "ثبت یادداشت / یادآوری جدید";
            form.Dock = DockStyle.Top;
            form.Height = 130;
            form.Font = AppTheme.FontBold;
            form.Padding = new Padding(12);

            txtNoteName = MkTb(140, 20, 28);
            txtNotePhone = MkTb(140, 170, 28);
            txtNotePkg = MkTb(120, 320, 28);
            dtpNote = new DateTimePicker();
            dtpNote.Left = 450;
            dtpNote.Top = 28;
            dtpNote.Width = 130;
            dtpNote.Format = DateTimePickerFormat.Short;

            txtNoteText = MkTb(420, 20, 70);
            txtNoteText.Width = 420;

            var btnSave = AppTheme.PrimaryButton("ذخیره یادآوری", 130, 32);
            btnSave.Left = 460;
            btnSave.Top = 68;
            btnSave.Click += BtnSaveNote_Click;

            AddLbl(form, "نام", 20, 12);
            AddLbl(form, "تلفن", 170, 12);
            AddLbl(form, "شماره بسته", 320, 12);
            AddLbl(form, "تاریخ", 450, 12);
            AddLbl(form, "متن یادداشت", 20, 54);

            form.Controls.Add(txtNoteName);
            form.Controls.Add(txtNotePhone);
            form.Controls.Add(txtNotePkg);
            form.Controls.Add(dtpNote);
            form.Controls.Add(txtNoteText);
            form.Controls.Add(btnSave);

            var filterBar = new Panel();
            filterBar.Dock = DockStyle.Top;
            filterBar.Height = 46;
            string[] fids = new string[] { "today", "all", "past", "future" };
            string[] flabels = new string[] { "امروز", "همه", "گذشته", "آینده" };
            for (int i = 0; i < fids.Length; i++)
            {
                var b = AppTheme.SecondaryButton(flabels[i], 90, 28);
                b.Left = 16 + i * 100;
                b.Top = 8;
                b.Tag = fids[i];
                b.Click += delegate(object s, EventArgs e)
                {
                    _noteFilter = (string)((Button)s).Tag;
                    RefreshNotes();
                };
                filterBar.Controls.Add(b);
            }

            lvNotes = new ListView();
            AppTheme.StyleListView(lvNotes);
            lvNotes.Dock = DockStyle.Fill;
            lvNotes.Columns.Add("تاریخ شمسی", 130);
            lvNotes.Columns.Add("اطلاعات", 220);
            lvNotes.Columns.Add("متن", 320);
            lvNotes.Columns.Add("مالک", 100);
            lvNotes.Columns.Add("وضعیت", 100);

            var cms = new ContextMenuStrip();
            cms.Items.Add("تغییر وضعیت انجام", null, delegate { NoteToggle(); });
            cms.Items.Add("حذف", null, delegate { NoteDelete(); });
            lvNotes.ContextMenuStrip = cms;

            parent.Controls.Add(lvNotes);
            parent.Controls.Add(filterBar);
            parent.Controls.Add(form);
        }

        // ---------- SALES ----------
        private void BuildSalesUi(Panel parent)
        {
            var formCard = new GroupBox();
            formCard.Text = "ثبت / ویرایش سرنخ فروش";
            formCard.Dock = DockStyle.Top;
            formCard.Height = 200;
            formCard.Font = AppTheme.FontBold;
            formCard.Padding = new Padding(12);

            txtLeadName = MkTb(150, 20, 28);
            txtLeadCompany = MkTb(150, 180, 28);
            txtLeadPhone = MkTb(130, 340, 28);
            txtLeadEmail = MkTb(160, 20, 70);
            cmbLeadSource = new ComboBox();
            cmbLeadSource.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLeadSource.Left = 190; cmbLeadSource.Top = 70; cmbLeadSource.Width = 140;
            cmbLeadSource.Items.AddRange(new object[] { "وب‌سایت", "تماس تلفنی", "معرفی مشتری", "شبکه‌های اجتماعی", "تبلیغات", "مراجعه حضوری", "سایر" });
            cmbLeadSource.SelectedIndex = 0;

            cmbLeadStage = new ComboBox();
            cmbLeadStage.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLeadStage.Left = 340; cmbLeadStage.Top = 70; cmbLeadStage.Width = 140;
            for (int i = 0; i < LeadStages.Labels.Length; i++)
                cmbLeadStage.Items.Add(LeadStages.Labels[i]);
            cmbLeadStage.SelectedIndex = 0;

            txtLeadValue = MkTb(120, 20, 112);
            dtpLeadFollowup = new DateTimePicker();
            dtpLeadFollowup.Left = 150; dtpLeadFollowup.Top = 112; dtpLeadFollowup.Width = 130;
            dtpLeadFollowup.Format = DateTimePickerFormat.Short;
            dtpLeadFollowup.ShowCheckBox = true;
            dtpLeadFollowup.Checked = false;

            cmbLeadAssignee = new ComboBox();
            cmbLeadAssignee.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLeadAssignee.Left = 300; cmbLeadAssignee.Top = 112; cmbLeadAssignee.Width = 140;

            txtLeadNotes = MkTb(420, 20, 148);
            txtLeadNotes.Width = 420;

            var btnSave = AppTheme.PrimaryButton("ثبت سرنخ", 110, 32);
            btnSave.Left = 460; btnSave.Top = 145;
            btnSave.Click += BtnSaveLead_Click;
            var btnCancel = AppTheme.SecondaryButton("لغو", 70, 32);
            btnCancel.Left = 580; btnCancel.Top = 145;
            btnCancel.Click += delegate { _editingLeadId = null; ClearLeadForm(); };

            AddLbl(formCard, "نام *", 20, 12);
            AddLbl(formCard, "شرکت", 180, 12);
            AddLbl(formCard, "تلفن", 340, 12);
            AddLbl(formCard, "ایمیل", 20, 54);
            AddLbl(formCard, "منبع", 190, 54);
            AddLbl(formCard, "مرحله", 340, 54);
            AddLbl(formCard, "ارزش", 20, 96);
            AddLbl(formCard, "پیگیری", 150, 96);
            AddLbl(formCard, "مسئول", 300, 96);
            AddLbl(formCard, "توضیحات", 20, 132);

            formCard.Controls.Add(txtLeadName);
            formCard.Controls.Add(txtLeadCompany);
            formCard.Controls.Add(txtLeadPhone);
            formCard.Controls.Add(txtLeadEmail);
            formCard.Controls.Add(cmbLeadSource);
            formCard.Controls.Add(cmbLeadStage);
            formCard.Controls.Add(txtLeadValue);
            formCard.Controls.Add(dtpLeadFollowup);
            formCard.Controls.Add(cmbLeadAssignee);
            formCard.Controls.Add(txtLeadNotes);
            formCard.Controls.Add(btnSave);
            formCard.Controls.Add(btnCancel);

            var filterBar = new Panel();
            filterBar.Dock = DockStyle.Top;
            filterBar.Height = 48;
            txtLeadSearch = new TextBox();
            txtLeadSearch.Width = 260;
            txtLeadSearch.Left = 12;
            txtLeadSearch.Top = 10;
            txtLeadSearch.BorderStyle = BorderStyle.FixedSingle;
            txtLeadSearch.TextChanged += delegate { RefreshLeads(); };
            cmbLeadStageFilter = new ComboBox();
            cmbLeadStageFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLeadStageFilter.Left = 290;
            cmbLeadStageFilter.Top = 10;
            cmbLeadStageFilter.Width = 160;
            cmbLeadStageFilter.Items.Add("همه مراحل");
            for (int i = 0; i < LeadStages.Labels.Length; i++)
                cmbLeadStageFilter.Items.Add(LeadStages.Labels[i]);
            cmbLeadStageFilter.SelectedIndex = 0;
            cmbLeadStageFilter.SelectedIndexChanged += delegate { RefreshLeads(); };
            filterBar.Controls.Add(txtLeadSearch);
            filterBar.Controls.Add(cmbLeadStageFilter);

            var btnExportLeads = AppTheme.AccentButton("خروجی اکسل", 110, 28);
            btnExportLeads.Left = 470;
            btnExportLeads.Top = 9;
            btnExportLeads.Click += BtnExportLeads_Click;
            filterBar.Controls.Add(btnExportLeads);

            lvLeads = new ListView();
            AppTheme.StyleListView(lvLeads);
            lvLeads.Dock = DockStyle.Fill;
            lvLeads.Columns.Add("نام", 130);
            lvLeads.Columns.Add("شرکت", 110);
            lvLeads.Columns.Add("تلفن", 100);
            lvLeads.Columns.Add("مرحله", 110);
            lvLeads.Columns.Add("ارزش", 90);
            lvLeads.Columns.Add("مسئول", 90);
            lvLeads.Columns.Add("پیگیری", 100);
            lvLeads.Columns.Add("منبع", 100);

            var cmsLead = new ContextMenuStrip();
            cmsLead.Items.Add("ویرایش", null, delegate { LeadEdit(); });
            cmsLead.Items.Add("حذف", null, delegate { LeadDelete(); });
            cmsLead.Items.Add("اشتراک‌گذاری با کاربر...", null, delegate { LeadShare(); });
            cmsLead.Items.Add(new ToolStripSeparator());
            for (int i = 0; i < LeadStages.Ids.Length; i++)
            {
                string sid = LeadStages.Ids[i];
                string slab = LeadStages.Labels[i];
                cmsLead.Items.Add("انتقال به: " + slab, null, delegate { LeadChangeStage(sid); });
            }
            lvLeads.ContextMenuStrip = cmsLead;

            parent.Controls.Add(lvLeads);
            parent.Controls.Add(filterBar);
            parent.Controls.Add(formCard);
        }

        // ---------- REPORTS ----------
        private void BuildReportsUi(Panel parent)
        {
            var top = new Panel();
            top.Dock = DockStyle.Top;
            top.Height = 50;
            top.BackColor = AppTheme.Bg;

            var lbl = new Label();
            lbl.Text = "آمار عملکرد اعضای تیم  |  " + PersianDate.TodayLong();
            lbl.Font = AppTheme.FontHeader;
            lbl.ForeColor = AppTheme.TextMain;
            lbl.AutoSize = true;
            lbl.Left = 16;
            lbl.Top = 14;
            top.Controls.Add(lbl);

            var btnRefresh = AppTheme.PrimaryButton("بروزرسانی گزارش", 140, 30);
            btnRefresh.Left = 480;
            btnRefresh.Top = 10;
            btnRefresh.Click += delegate { RefreshReports(); };
            top.Controls.Add(btnRefresh);

            var btnExportRep = AppTheme.AccentButton("خروجی اکسل", 110, 30);
            btnExportRep.Left = 630;
            btnExportRep.Top = 10;
            btnExportRep.Click += BtnExportReport_Click;
            top.Controls.Add(btnExportRep);

            pnlReportCards = new Panel();
            pnlReportCards.Dock = DockStyle.Top;
            pnlReportCards.Height = 100;
            pnlReportCards.BackColor = AppTheme.Bg;

            var grp = new GroupBox();
            grp.Text = "جزئیات به تفکیک کاربر";
            grp.Dock = DockStyle.Fill;
            grp.Font = AppTheme.FontBold;
            grp.Padding = new Padding(10);

            lvReport = new ListView();
            AppTheme.StyleListView(lvReport);
            lvReport.Dock = DockStyle.Fill;
            lvReport.Columns.Add("نام کاربر", 160);
            lvReport.Columns.Add("نقش", 90);
            lvReport.Columns.Add("کار امروز", 100);
            lvReport.Columns.Add("تعداد وظایف", 110);
            lvReport.Columns.Add("یادآوری امروز", 120);
            lvReport.Columns.Add("یادآوری باز", 110);
            lvReport.Columns.Add("سرنخ مسئول", 110);
            lvReport.Columns.Add("سرنخ موفق", 100);
            grp.Controls.Add(lvReport);

            parent.Controls.Add(grp);
            parent.Controls.Add(pnlReportCards);
            parent.Controls.Add(top);
        }

        private void RefreshReports()
        {
            lvReport.Items.Clear();
            pnlReportCards.Controls.Clear();

            var users = UserRepository.GetActiveUsers();
            var notes = NoteRepository.GetAll();
            var leads = LeadRepository.GetAll();
            DateTime today = DateTime.Today;

            int sumTodayWork = 0, sumTasks = 0, sumNotesToday = 0, sumLeadsWon = 0;

            foreach (var u in users)
            {
                int todayWork = TaskRepository.GetTodayTotal(u.Id);
                int taskCount = TaskRepository.GetByOwner(u.Id).Count;
                int notesToday = 0;
                int notesOpen = 0;
                foreach (var n in notes)
                {
                    if (n.OwnerId != u.Id) continue;
                    if (n.NoteDate.Date == today) notesToday++;
                    if (!n.IsDone) notesOpen++;
                }
                int leadAssigned = 0;
                int leadWon = 0;
                foreach (var l in leads)
                {
                    if (l.AssignedTo == u.Id || l.CreatedBy == u.Id)
                    {
                        leadAssigned++;
                        if (l.Stage == "won") leadWon++;
                    }
                }

                sumTodayWork += todayWork;
                sumTasks += taskCount;
                sumNotesToday += notesToday;
                sumLeadsWon += leadWon;

                var item = new ListViewItem(new string[] {
                    u.Name,
                    u.IsAdmin ? "مدیر" : "کاربر",
                    todayWork.ToString("N0"),
                    taskCount.ToString("N0"),
                    notesToday.ToString("N0"),
                    notesOpen.ToString("N0"),
                    leadAssigned.ToString("N0"),
                    leadWon.ToString("N0")
                });
                if (u.Id == _currentUser.Id) item.BackColor = AppTheme.PrimaryLight;
                if (u.IsAdmin) item.ForeColor = AppTheme.Primary;
                lvReport.Items.Add(item);
            }

            // summary cards
            string[] titles = new string[] { "جمع کار امروز تیم", "کل وظایف تعریف‌شده", "یادآوری‌های امروز", "فروش‌های موفق" };
            string[] values = new string[] {
                sumTodayWork.ToString("N0"),
                sumTasks.ToString("N0"),
                sumNotesToday.ToString("N0"),
                sumLeadsWon.ToString("N0")
            };
            Color[] colors = new Color[] { AppTheme.Primary, AppTheme.Accent, AppTheme.Warning, Color.FromArgb(14, 165, 233) };
            int x = 16;
            for (int i = 0; i < titles.Length; i++)
            {
                var card = MakeStatCard(titles[i], values[i], colors[i], x);
                pnlReportCards.Controls.Add(card);
                x += 200;
            }

            SetStatus("گزارش بروزرسانی شد  |  " + PersianDate.TodayLong());
        }

        private Panel MakeStatCard(string title, string value, Color color, int left)
        {
            var card = new Panel();
            card.Width = 185;
            card.Height = 78;
            card.Left = left;
            card.Top = 10;
            card.BackColor = Color.White;

            var bar = new Panel();
            bar.Width = 5;
            bar.Height = 78;
            bar.Dock = DockStyle.Right;
            bar.BackColor = color;

            var v = new Label();
            v.Text = value;
            v.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            v.ForeColor = color;
            v.AutoSize = true;
            v.Left = 12;
            v.Top = 12;

            var t = new Label();
            t.Text = title;
            t.Font = AppTheme.FontSmall;
            t.ForeColor = AppTheme.TextMuted;
            t.AutoSize = true;
            t.Left = 12;
            t.Top = 48;

            card.Controls.Add(v);
            card.Controls.Add(t);
            card.Controls.Add(bar);
            return card;
        }

        // ---------- shared helpers ----------
        private static TextBox MkTb(int w, int left, int top)
        {
            var t = new TextBox();
            t.Width = w;
            t.Left = left;
            t.Top = top;
            t.BorderStyle = BorderStyle.FixedSingle;
            t.Font = AppTheme.FontRegular;
            return t;
        }

        private static void AddLbl(Control parent, string text, int left, int top)
        {
            var l = new Label();
            l.Text = text;
            l.AutoSize = true;
            l.Left = left;
            l.Top = top;
            l.Font = AppTheme.FontSmall;
            l.ForeColor = AppTheme.TextMuted;
            parent.Controls.Add(l);
        }

        private void LoadAll()
        {
            try
            {
                TaskRepository.RolloverAll();
                ReloadUserCombo();
                RefreshStats();
                RefreshTasks();
                RefreshNotes();
                LoadAssigneeCombo();
                SetStatus("آماده  |  " + PersianDate.TodayLong());
                EnsureMonthlyGoal();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا در بارگذاری: " + ex.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ReloadUserCombo()
        {
            cmbUsers.Items.Clear();
            foreach (var u in UserRepository.GetActiveUsers())
                cmbUsers.Items.Add(u);
            cmbUsers.DisplayMember = "Name";
            for (int i = 0; i < cmbUsers.Items.Count; i++)
            {
                if (((User)cmbUsers.Items[i]).Id == _viewUserId)
                {
                    cmbUsers.SelectedIndex = i;
                    return;
                }
            }
            if (cmbUsers.Items.Count > 0) cmbUsers.SelectedIndex = 0;
        }

        private void LoadAssigneeCombo()
        {
            cmbLeadAssignee.Items.Clear();
            foreach (var u in UserRepository.GetActiveUsers())
                cmbLeadAssignee.Items.Add(u);
            cmbLeadAssignee.DisplayMember = "Name";
            if (cmbLeadAssignee.Items.Count > 0) cmbLeadAssignee.SelectedIndex = 0;
        }

        private void RefreshStats()
        {
            pnlStats.Controls.Clear();
            int todayTasks = TaskRepository.GetTodayTotal(_viewUserId);
            int taskCount = TaskRepository.GetByOwner(_viewUserId).Count;
            int notesToday = NoteRepository.CountToday();
            int leadsOpen = 0;
            try
            {
                foreach (var l in LeadRepository.GetAll())
                    if (l.Stage != "won" && l.Stage != "lost") leadsOpen++;
            }
            catch { }

            string[] titles = new string[] { "کار امروز", "تعداد وظایف", "یادآوری امروز", "سرنخ‌های باز" };
            string[] values = new string[] {
                todayTasks.ToString("N0"), taskCount.ToString("N0"),
                notesToday.ToString("N0"), leadsOpen.ToString("N0")
            };
            Color[] colors = new Color[] { AppTheme.Primary, AppTheme.Accent, AppTheme.Warning, Color.FromArgb(14, 165, 233) };
            int x = 16;
            for (int i = 0; i < titles.Length; i++)
            {
                pnlStats.Controls.Add(MakeStatCard(titles[i], values[i], colors[i], x));
                x += 200;
            }
        }

        private void RefreshTasks()
        {
            lvTasks.Items.Clear();
            var tasks = TaskRepository.GetByOwner(_viewUserId);
            bool isOwner = _viewUserId == _currentUser.Id;
            txtNewTask.Enabled = isOwner;
            foreach (var t in tasks)
            {
                int count = t.DayDate.Date == DateTime.Today ? t.CountValue : 0;
                var item = new ListViewItem(new string[] {
                    t.Title,
                    count.ToString("N0"),
                    isOwner ? "راست‌کلیک برای عملیات" : "فقط مشاهده"
                });
                item.Tag = t;
                if (count > 0) item.ForeColor = AppTheme.Primary;
                lvTasks.Items.Add(item);
            }
        }

        private void RefreshNotes()
        {
            lvNotes.Items.Clear();
            var notes = NoteRepository.GetByFilter(_noteFilter);
            var users = UserRepository.GetActiveUsers().ToDictionary(u => u.Id, u => u.Name);
            foreach (var n in notes)
            {
                var parts = new List<string>();
                if (!string.IsNullOrEmpty(n.Name)) parts.Add(n.Name);
                if (!string.IsNullOrEmpty(n.Phone)) parts.Add(n.Phone);
                if (!string.IsNullOrEmpty(n.PackageNo)) parts.Add(n.PackageNo);
                string meta = string.Join(" | ", parts.ToArray());
                string owner = users.ContainsKey(n.OwnerId) ? users[n.OwnerId] : n.OwnerId;
                var item = new ListViewItem(new string[] {
                    PersianDate.ToShamsi(n.NoteDate),
                    meta,
                    n.NoteText != null ? n.NoteText : "",
                    owner,
                    n.IsDone ? "انجام‌شده" : "باز"
                });
                item.Tag = n;
                if (n.IsDone) item.ForeColor = AppTheme.TextMuted;
                if (n.NoteDate.Date == DateTime.Today) item.BackColor = AppTheme.PrimaryLight;
                lvNotes.Items.Add(item);
            }
        }

        private void RefreshLeads()
        {
            lvLeads.Items.Clear();
            var leads = LeadRepository.GetAll();
            string q = (txtLeadSearch != null ? txtLeadSearch.Text : "").Trim().ToLower();
            int stageIdx = cmbLeadStageFilter != null ? cmbLeadStageFilter.SelectedIndex : 0;
            string stageFilter = stageIdx <= 0 ? null : LeadStages.Ids[stageIdx - 1];
            var users = UserRepository.GetActiveUsers().ToDictionary(u => u.Id, u => u.Name);

            foreach (var l in leads)
            {
                if (stageFilter != null && l.Stage != stageFilter) continue;
                if (q.Length > 0)
                {
                    string hay = string.Join(" ", new string[] {
                        l.Name,
                        l.Company != null ? l.Company : "",
                        l.Phone != null ? l.Phone : "",
                        l.Email != null ? l.Email : "",
                        l.Notes != null ? l.Notes : "",
                        l.Source != null ? l.Source : ""
                    }).ToLower();
                    if (hay.IndexOf(q) < 0) continue;
                }
                string assignee = (l.AssignedTo != null && users.ContainsKey(l.AssignedTo)) ? users[l.AssignedTo] : "-";
                var item = new ListViewItem(new string[] {
                    l.Name,
                    l.Company != null ? l.Company : "",
                    l.Phone != null ? l.Phone : "",
                    LeadStages.GetLabel(l.Stage),
                    l.ValueAmount.ToString("N0"),
                    assignee,
                    l.FollowupDate.HasValue ? PersianDate.ToShamsi(l.FollowupDate.Value) : "",
                    l.Source != null ? l.Source : ""
                });
                item.Tag = l;
                if (l.Stage == "won") item.ForeColor = AppTheme.Accent;
                if (l.Stage == "lost") item.ForeColor = AppTheme.Danger;
                lvLeads.Items.Add(item);
            }
            RefreshStats();
        }

        private void SetStatus(string text)
        {
            statusLbl.Text = text;
        }

        private void BtnAddTask_Click(object sender, EventArgs e)
        {
            if (_viewUserId != _currentUser.Id) return;
            string title = txtNewTask.Text.Trim();
            if (title.Length == 0) return;
            TaskRepository.Add(_currentUser.Id, title);
            txtNewTask.Clear();
            RefreshTasks();
            RefreshStats();
            SetStatus("وظیفه اضافه شد  |  " + PersianDate.TodayLong());
        }

        private void BtnSaveNote_Click(object sender, EventArgs e)
        {
            var n = new NoteItem();
            n.OwnerId = _currentUser.Id;
            n.Name = txtNoteName.Text.Trim();
            n.Phone = txtNotePhone.Text.Trim();
            n.PackageNo = txtNotePkg.Text.Trim();
            n.NoteText = txtNoteText.Text.Trim();
            n.NoteDate = dtpNote.Value.Date;
            n.IsDone = false;
            if (n.Name.Length == 0 && n.Phone.Length == 0 && n.PackageNo.Length == 0 && n.NoteText.Length == 0)
            {
                MessageBox.Show("حداقل یک فیلد را پر کنید.", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            NoteRepository.Add(n);
            txtNoteName.Clear();
            txtNotePhone.Clear();
            txtNotePkg.Clear();
            txtNoteText.Clear();
            RefreshNotes();
            RefreshStats();
            SetStatus("یادآوری ذخیره شد  |  " + PersianDate.ToShamsi(n.NoteDate));
        }

        private void TaskAction(string action)
        {
            if (lvTasks.SelectedItems.Count == 0) return;
            var t = lvTasks.SelectedItems[0].Tag as TaskItem;
            if (t == null || t.OwnerId != _currentUser.Id) return;
            if (action == "inc") TaskRepository.Increment(t.Id);
            else if (action == "dec") TaskRepository.Decrement(t.Id);
            else if (action == "edit")
            {
                string nt = Prompt("عنوان جدید:", t.Title, false);
                if (!string.IsNullOrEmpty(nt)) TaskRepository.UpdateTitle(t.Id, nt.Trim());
            }
            else if (action == "del")
            {
                if (MessageBox.Show("حذف این وظیفه؟", "تأیید", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    TaskRepository.Delete(t.Id);
            }
            RefreshTasks();
            RefreshStats();
        }

        private void NoteToggle()
        {
            if (lvNotes.SelectedItems.Count == 0) return;
            var n = lvNotes.SelectedItems[0].Tag as NoteItem;
            if (n == null || n.OwnerId != _currentUser.Id) return;
            NoteRepository.ToggleDone(n.Id);
            RefreshNotes();
        }

        private void NoteDelete()
        {
            if (lvNotes.SelectedItems.Count == 0) return;
            var n = lvNotes.SelectedItems[0].Tag as NoteItem;
            if (n == null || n.OwnerId != _currentUser.Id) return;
            if (MessageBox.Show("حذف این یادآوری؟", "تأیید", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                NoteRepository.Delete(n.Id);
                RefreshNotes();
                RefreshStats();
            }
        }

        private void BtnSaveLead_Click(object sender, EventArgs e)
        {
            string name = txtLeadName.Text.Trim();
            if (name.Length == 0)
            {
                MessageBox.Show("نام سرنخ الزامی است.", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            decimal val = 0;
            decimal.TryParse(txtLeadValue.Text.Replace(",", ""), out val);
            var assignee = cmbLeadAssignee.SelectedItem as User;

            var lead = new Lead();
            lead.Name = name;
            lead.Company = txtLeadCompany.Text.Trim();
            lead.Phone = txtLeadPhone.Text.Trim();
            lead.Email = txtLeadEmail.Text.Trim();
            lead.Source = cmbLeadSource.SelectedItem != null ? cmbLeadSource.SelectedItem.ToString() : null;
            lead.Stage = LeadStages.Ids[Math.Max(0, cmbLeadStage.SelectedIndex)];
            lead.ValueAmount = val;
            lead.FollowupDate = dtpLeadFollowup.Checked ? dtpLeadFollowup.Value.Date : (DateTime?)null;
            lead.AssignedTo = assignee != null ? assignee.Id : _currentUser.Id;
            lead.Notes = txtLeadNotes.Text.Trim();
            lead.UpdatedBy = _currentUser.Id;

            if (string.IsNullOrEmpty(_editingLeadId))
            {
                lead.CreatedBy = _currentUser.Id;
                LeadRepository.Add(lead);
            }
            else
            {
                lead.Id = _editingLeadId;
                LeadRepository.Update(lead);
                _editingLeadId = null;
            }
            ClearLeadForm();
            RefreshLeads();
            SetStatus("سرنخ ذخیره شد  |  " + PersianDate.TodayLong());
        }

        private void ClearLeadForm()
        {
            txtLeadName.Clear();
            txtLeadCompany.Clear();
            txtLeadPhone.Clear();
            txtLeadEmail.Clear();
            txtLeadValue.Clear();
            txtLeadNotes.Clear();
            cmbLeadSource.SelectedIndex = 0;
            cmbLeadStage.SelectedIndex = 0;
            dtpLeadFollowup.Checked = false;
        }

        private void LeadEdit()
        {
            if (lvLeads.SelectedItems.Count == 0) return;
            var l = lvLeads.SelectedItems[0].Tag as Lead;
            if (l == null) return;
            if (l.CreatedBy != _currentUser.Id && l.AssignedTo != _currentUser.Id && !_currentUser.IsAdmin)
            {
                MessageBox.Show("اجازه ویرایش ندارید.");
                return;
            }
            _editingLeadId = l.Id;
            txtLeadName.Text = l.Name;
            txtLeadCompany.Text = l.Company != null ? l.Company : "";
            txtLeadPhone.Text = l.Phone != null ? l.Phone : "";
            txtLeadEmail.Text = l.Email != null ? l.Email : "";
            txtLeadValue.Text = l.ValueAmount.ToString("0");
            txtLeadNotes.Text = l.Notes != null ? l.Notes : "";
            int srcIdx = cmbLeadSource.Items.IndexOf(l.Source != null ? l.Source : "");
            cmbLeadSource.SelectedIndex = srcIdx >= 0 ? srcIdx : 0;
            int stIdx = Array.IndexOf(LeadStages.Ids, l.Stage);
            cmbLeadStage.SelectedIndex = stIdx >= 0 ? stIdx : 0;
            if (l.FollowupDate.HasValue)
            {
                dtpLeadFollowup.Value = l.FollowupDate.Value;
                dtpLeadFollowup.Checked = true;
            }
            for (int i = 0; i < cmbLeadAssignee.Items.Count; i++)
            {
                if (((User)cmbLeadAssignee.Items[i]).Id == l.AssignedTo)
                {
                    cmbLeadAssignee.SelectedIndex = i;
                    break;
                }
            }
        }

        private void LeadDelete()
        {
            if (lvLeads.SelectedItems.Count == 0) return;
            var l = lvLeads.SelectedItems[0].Tag as Lead;
            if (l == null) return;
            if (l.CreatedBy != _currentUser.Id && l.AssignedTo != _currentUser.Id && !_currentUser.IsAdmin)
            {
                MessageBox.Show("اجازه حذف ندارید.");
                return;
            }
            if (MessageBox.Show("حذف این سرنخ؟", "تأیید", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                LeadRepository.Delete(l.Id);
                RefreshLeads();
            }
        }

        private void LeadChangeStage(string stageId)
        {
            if (lvLeads.SelectedItems.Count == 0) return;
            var l = lvLeads.SelectedItems[0].Tag as Lead;
            if (l == null) return;
            LeadRepository.UpdateStage(l.Id, stageId, _currentUser.Id);
            RefreshLeads();
        }

        private void BtnChangePass_Click(object sender, EventArgs e)
        {
            string oldP = Prompt("رمز فعلی:", "", true);
            if (oldP == null) return;
            if (!UserRepository.ValidateLogin(_currentUser.Id, oldP))
            {
                MessageBox.Show("رمز فعلی اشتباه است.");
                return;
            }
            string newP = Prompt("رمز جدید (حداقل ۳ کاراکتر):", "", true);
            if (string.IsNullOrEmpty(newP) || newP.Length < 3)
            {
                MessageBox.Show("رمز جدید نامعتبر است.");
                return;
            }
            UserRepository.ChangePassword(_currentUser.Id, newP);
            MessageBox.Show("رمز با موفقیت تغییر کرد.");
        }


        private Label lblGoalSalesInfo, lblGoalSupportInfo;
        private ListView lvSupport;
        private TextBox txtSupportTitle, txtSupportAmount;

        private void BuildGoalsUi(Panel parent)
        {
            var top = new Panel();
            top.Dock = DockStyle.Top;
            top.Height = 50;
            top.BackColor = AppTheme.Bg;

            var btnSet = AppTheme.PrimaryButton("تعیین / ویرایش هدف ماه", 180, 32);
            btnSet.Left = 16;
            btnSet.Top = 10;
            btnSet.Click += delegate
            {
                int y, m;
                GoalRepository.GetCurrentShamsi(out y, out m);
                var existing = GoalRepository.GetGoal(_currentUser.Id, y, m);
                using (var f = new GoalForm(_currentUser.Id, y, m, existing))
                {
                    if (f.ShowDialog(this) == DialogResult.OK)
                        RefreshGoals();
                }
            };

            top.Controls.Add(btnSet);

            var cards = new Panel();
            cards.Dock = DockStyle.Top;
            cards.Height = 150;
            cards.BackColor = AppTheme.Bg;

            lblGoalSalesInfo = new Label();
            lblGoalSalesInfo.AutoSize = false;
            lblGoalSalesInfo.Width = 420;
            lblGoalSalesInfo.Height = 130;
            lblGoalSalesInfo.Left = 16;
            lblGoalSalesInfo.Top = 10;
            lblGoalSalesInfo.BackColor = Color.White;
            lblGoalSalesInfo.Font = AppTheme.FontRegular;

            lblGoalSupportInfo = new Label();
            lblGoalSupportInfo.AutoSize = false;
            lblGoalSupportInfo.Width = 420;
            lblGoalSupportInfo.Height = 130;
            lblGoalSupportInfo.Left = 450;
            lblGoalSupportInfo.Top = 10;
            lblGoalSupportInfo.BackColor = Color.White;
            lblGoalSupportInfo.Font = AppTheme.FontRegular;

            cards.Controls.Add(lblGoalSalesInfo);
            cards.Controls.Add(lblGoalSupportInfo);

            var form = new GroupBox();
            form.Text = "ثبت مورد پشتیبانی (از هدف کم می شود)";
            form.Dock = DockStyle.Top;
            form.Height = 90;
            form.Font = AppTheme.FontBold;

            var hl = new Label();
            hl.Text = "عنوان مورد";
            hl.Left = 20; hl.Top = 14; hl.AutoSize = true; hl.Font = AppTheme.FontSmall; hl.ForeColor = AppTheme.TextMuted;
            var ha = new Label();
            ha.Text = "مبلغ";
            ha.Left = 310; ha.Top = 14; ha.AutoSize = true; ha.Font = AppTheme.FontSmall; ha.ForeColor = AppTheme.TextMuted;

            txtSupportTitle = new TextBox();
            txtSupportTitle.Left = 20;
            txtSupportTitle.Top = 32;
            txtSupportTitle.Width = 280;
            txtSupportTitle.BorderStyle = BorderStyle.FixedSingle;

            txtSupportAmount = new TextBox();
            txtSupportAmount.Left = 310;
            txtSupportAmount.Top = 32;
            txtSupportAmount.Width = 120;
            txtSupportAmount.BorderStyle = BorderStyle.FixedSingle;

            var btnLog = AppTheme.PrimaryButton("ثبت پشتیبانی", 120, 28);
            btnLog.Left = 450;
            btnLog.Top = 30;
            btnLog.Click += BtnAddSupport_Click;

            form.Controls.Add(hl);
            form.Controls.Add(ha);
            form.Controls.Add(txtSupportTitle);
            form.Controls.Add(txtSupportAmount);
            form.Controls.Add(btnLog);

            var grp = new GroupBox();
            grp.Text = "موارد پشتیبانی این ماه";
            grp.Dock = DockStyle.Fill;
            grp.Font = AppTheme.FontBold;
            grp.Padding = new Padding(10);

            lvSupport = new ListView();
            AppTheme.StyleListView(lvSupport);
            lvSupport.Dock = DockStyle.Fill;
            lvSupport.Columns.Add("تاریخ", 110);
            lvSupport.Columns.Add("عنوان", 320);
            lvSupport.Columns.Add("مبلغ", 120);
            grp.Controls.Add(lvSupport);

            parent.Controls.Add(grp);
            parent.Controls.Add(form);
            parent.Controls.Add(cards);
            parent.Controls.Add(top);
        }

        private void EnsureMonthlyGoal()
        {
            int y, m;
            GoalRepository.GetCurrentShamsi(out y, out m);
            var g = GoalRepository.GetGoal(_currentUser.Id, y, m);
            if (g != null) return;

            var r = MessageBox.Show(
                "برای این ماه هنوز هدفی تعریف نکرده‌اید.\n\nهدف فروش فقط با تعداد تعریف می‌شود.\nآیا می‌خواهید الان هدف را تعیین کنید؟",
                "هدف ماه جدید",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (r == DialogResult.Yes)
            {
                using (var f = new GoalForm(_currentUser.Id, y, m, null))
                {
                    f.ShowDialog(this);
                }
            }
        }

        private void RefreshGoals()
        {
            int y, m;
            GoalRepository.GetCurrentShamsi(out y, out m);
            var g = GoalRepository.GetGoal(_currentUser.Id, y, m);

            decimal salesDoneAmt; int salesDoneCnt;
            GoalRepository.GetSalesProgress(_currentUser.Id, y, m, out salesDoneAmt, out salesDoneCnt);
            decimal supDoneAmt; int supDoneCnt;
            GoalRepository.GetSupportProgress(_currentUser.Id, y, m, out supDoneAmt, out supDoneCnt);

            if (lblGoalSalesInfo == null) return;

            if (g == null)
            {
                lblGoalSalesInfo.Text = "  هدف فروش این ماه تنظیم نشده است.\n  از دکمه تعیین هدف ماه استفاده کنید.";
                lblGoalSupportInfo.Text = "  هدف پشتیبانی این ماه تنظیم نشده است.";
            }
            else
            {
                int salesRemCnt = g.SalesTargetCount - salesDoneCnt;
                if (salesRemCnt < 0) salesRemCnt = 0;
                double pct = g.SalesTargetCount > 0 ? (100.0 * salesDoneCnt / g.SalesTargetCount) : 0;

                lblGoalSalesInfo.Text =
                    "  هدف فروش ماه (تعداد)\n\n" +
                    "  تعداد هدف: " + g.SalesTargetCount.ToString("N0") + "\n" +
                    "  انجام شده: " + salesDoneCnt.ToString("N0") + "\n" +
                    "  مانده: " + salesRemCnt.ToString("N0") + "\n" +
                    "  پیشرفت: " + pct.ToString("0") + "%";

                decimal supRemAmt = g.SupportTargetAmount - supDoneAmt;
                int supRemCnt = g.SupportTargetCount - supDoneCnt;
                if (supRemAmt < 0) supRemAmt = 0;
                if (supRemCnt < 0) supRemCnt = 0;

                lblGoalSupportInfo.Text =
                    "  هدف پشتیبانی ماه\n\n" +
                    "  مبلغ هدف: " + g.SupportTargetAmount.ToString("N0") + " تومان\n" +
                    "  ثبت شده: " + supDoneAmt.ToString("N0") + "  |  مانده: " + supRemAmt.ToString("N0") + "\n\n" +
                    "  تعداد هدف: " + g.SupportTargetCount.ToString("N0") + "\n" +
                    "  ثبت شده: " + supDoneCnt.ToString("N0") + "  |  مانده: " + supRemCnt.ToString("N0");
            }

            lvSupport.Items.Clear();
            foreach (var e in GoalRepository.GetSupportEntries(_currentUser.Id, y, m))
            {
                var item = new ListViewItem(new string[] {
                    PersianDate.ToShamsi(e.EntryDate),
                    e.Title,
                    e.Amount.ToString("N0")
                });
                lvSupport.Items.Add(item);
            }
        }

        private void BtnAddSupport_Click(object sender, EventArgs e)
        {
            if (txtSupportAmount == null) return;
            decimal amt = 0;
            decimal.TryParse((txtSupportAmount.Text ?? "").Replace(",", ""), out amt);
            string title = txtSupportTitle != null ? txtSupportTitle.Text.Trim() : "";
            if (amt <= 0)
            {
                MessageBox.Show("مبلغ پشتیبانی را وارد کنید.", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (title.Length == 0) title = "پشتیبانی";
            GoalRepository.AddSupportEntry(_currentUser.Id, amt, title);
            if (txtSupportTitle != null) txtSupportTitle.Clear();
            if (txtSupportAmount != null) txtSupportAmount.Clear();
            RefreshGoals();
            SetStatus("مورد پشتیبانی ثبت شد  |  " + PersianDate.TodayLong());
        }


        private void BtnExportLeads_Click(object sender, EventArgs e)
        {
            try
            {
                var leads = LeadRepository.GetAll();
                // فیلتر مشابه لیست
                string q = (txtLeadSearch != null ? txtLeadSearch.Text : "").Trim().ToLower();
                int stageIdx = cmbLeadStageFilter != null ? cmbLeadStageFilter.SelectedIndex : 0;
                var filtered = new System.Collections.Generic.List<Lead>();
                foreach (var l in leads)
                {
                    if (stageIdx > 0)
                    {
                        string sid = LeadStages.Ids[stageIdx - 1];
                        if (l.Stage != sid) continue;
                    }
                    if (q.Length > 0)
                    {
                        string hay = ((l.Name ?? "") + " " + (l.Company ?? "") + " " + (l.Phone ?? "")).ToLower();
                        if (!hay.Contains(q)) continue;
                    }
                    filtered.Add(l);
                }
                if (ExcelExporter.ExportLeads(filtered))
                    SetStatus("خروجی اکسل سرنخ‌ها ذخیره شد  |  " + PersianDate.TodayLong());
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("خطا در خروجی اکسل:\n" + ex.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExportReport_Click(object sender, EventArgs e)
        {
            try
            {
                if (lvReport == null || lvReport.Items.Count == 0)
                {
                    MessageBox.Show("گزارشی برای خروجی وجود ندارد.", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                var headers = new string[lvReport.Columns.Count];
                for (int i = 0; i < lvReport.Columns.Count; i++)
                    headers[i] = lvReport.Columns[i].Text;

                var rows = new System.Collections.Generic.List<string[]>();
                foreach (ListViewItem it in lvReport.Items)
                {
                    var cells = new string[it.SubItems.Count];
                    for (int i = 0; i < it.SubItems.Count; i++)
                        cells[i] = it.SubItems[i].Text;
                    rows.Add(cells);
                }
                if (ExcelExporter.ExportTable("گزارش", headers, rows, "Report_" + System.DateTime.Now.ToString("yyyyMMdd") + ".csv"))
                    SetStatus("خروجی اکسل گزارش ذخیره شد  |  " + PersianDate.TodayLong());
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("خطا در خروجی اکسل:\n" + ex.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// اشتراک‌گذاری سرنخ با کاربر دیگر (تغییر مسئول)
        /// </summary>
        private void LeadShare()
        {
            if (lvLeads.SelectedItems.Count == 0) return;
            var l = lvLeads.SelectedItems[0].Tag as Lead;
            if (l == null) return;

            var users = UserRepository.GetActiveUsers();
            using (var f = new Form())
            {
                f.Text = "اشتراک‌گذاری سرنخ";
                AppTheme.StyleForm(f);
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.StartPosition = FormStartPosition.CenterParent;
                f.ClientSize = new Size(360, 200);
                f.MaximizeBox = false;
                f.MinimizeBox = false;

                var lbl = new Label();
                lbl.Text = "سرنخ «" + l.Name + "» را به کدام کاربر اختصاص دهید؟";
                lbl.Left = 16; lbl.Top = 16; lbl.Width = 320; lbl.Height = 40;
                lbl.Font = AppTheme.FontRegular;

                var cmb = new ComboBox();
                cmb.DropDownStyle = ComboBoxStyle.DropDownList;
                cmb.Left = 16; cmb.Top = 60; cmb.Width = 320;
                foreach (var u in users)
                    cmb.Items.Add(u);
                cmb.DisplayMember = "Name";
                cmb.ValueMember = "Id";
                if (cmb.Items.Count > 0) cmb.SelectedIndex = 0;

                var btnOk = AppTheme.PrimaryButton("اشتراک‌گذاری", 120, 32);
                btnOk.Left = 120; btnOk.Top = 120;
                btnOk.Click += delegate
                {
                    var u = cmb.SelectedItem as User;
                    if (u == null) return;
                    l.AssignedTo = u.Id;
                    l.UpdatedBy = _currentUser.Id;
                    LeadRepository.Update(l);
                    f.DialogResult = DialogResult.OK;
                    f.Close();
                };

                f.Controls.Add(lbl);
                f.Controls.Add(cmb);
                f.Controls.Add(btnOk);
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    RefreshLeads();
                    SetStatus("سرنخ با کاربر به اشتراک گذاشته شد  |  " + PersianDate.TodayLong());
                }
            }
        }


        private static string Prompt(string text, string defaultValue, bool password)
        {
            using (var f = new Form())
            {
                AppTheme.StyleForm(f);
                f.Text = "ورودی";
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.StartPosition = FormStartPosition.CenterParent;
                f.ClientSize = new Size(340, 140);
                f.MaximizeBox = false;
                f.MinimizeBox = false;
                var lbl = new Label();
                lbl.Text = text;
                lbl.Left = 20;
                lbl.Top = 18;
                lbl.AutoSize = true;
                var tb = new TextBox();
                tb.Text = defaultValue;
                tb.Left = 20;
                tb.Top = 48;
                tb.Width = 300;
                tb.UseSystemPasswordChar = password;
                tb.BorderStyle = BorderStyle.FixedSingle;
                var ok = AppTheme.PrimaryButton("تأیید", 80, 30);
                ok.Left = 160;
                ok.Top = 90;
                ok.DialogResult = DialogResult.OK;
                var cancel = AppTheme.SecondaryButton("لغو", 70, 30);
                cancel.Left = 80;
                cancel.Top = 90;
                cancel.DialogResult = DialogResult.Cancel;
                f.Controls.Add(lbl);
                f.Controls.Add(tb);
                f.Controls.Add(ok);
                f.Controls.Add(cancel);
                f.AcceptButton = ok;
                f.CancelButton = cancel;
                return f.ShowDialog() == DialogResult.OK ? tb.Text : null;
            }
        }
    }
}
