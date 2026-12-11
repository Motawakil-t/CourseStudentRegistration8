using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CourseStudentRegistration.Data;
using CourseStudentRegistration.Services;

namespace CourseStudentRegistration.UI
{
    /// <summary>Base class of every page shown in the main window.</summary>
    public abstract class Page : UserControl
    {
        public event Action<int> NavigateRequested;
        public event Action RebuildRequested;

        protected Page()
        {
            DoubleBuffered = true;
            Dock = DockStyle.Fill;
            AutoScroll = true;
            AutoScrollMinSize = new Size(820, 560);
            BackColor = Color.Transparent;
        }

        protected override void OnPaintBackground(PaintEventArgs e) { Backdrop.Paint(e.Graphics, this); }
        public abstract void Reload();
        protected void GoTo(int index) { if (NavigateRequested != null) NavigateRequested(index); }
        protected void RebuildAll() { if (RebuildRequested != null) RebuildRequested(); }
        protected IWin32Window Owner { get { return FindForm(); } }
    }

    public class MainForm : Form
    {
        public const int PageDashboard = 0, PageEnroll = 1, PageStudents = 2, PageCourses = 3, PagePayments = 4, PageReports = 5, PageSettings = 6;

        private SidebarPanel _side;
        private BackdropPanel _content;
        private SideFooter _footer;
        private readonly List<NavItem> _items = new List<NavItem>();
        private readonly List<Page> _pages = new List<Page>();
        private int _current = -1;

        public MainForm()
        {
            Text = L.T("app_name");
            MinimumSize = new Size(1060, 680);
            Size = new Size(1360, 820);
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = true;
            DoubleBuffered = true;
            Icon ic = Logo.WindowIcon(); if (ic != null) Icon = ic;
            Build(PageDashboard);
            KeyDown += OnShortcut;
            Resize += delegate { Invalidate(true); };
            FormClosing += delegate { try { BackupService.AutoBackup(); } catch { /* never block closing */ } };
        }

        private void OnShortcut(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode >= Keys.D1 && e.KeyCode <= Keys.D7) { Navigate(e.KeyCode - Keys.D1); e.Handled = true; }
        }

        private void Build(int pageIndex)
        {
            SuspendLayout();
            Control[] old = new Control[Controls.Count]; Controls.CopyTo(old, 0);
            foreach (Control c in old) { Controls.Remove(c); c.Dispose(); }
            _items.Clear(); _pages.Clear(); _current = -1;

            bool rtl = L.IsRtl;
            RightToLeft = rtl ? RightToLeft.Yes : RightToLeft.No;
            RightToLeftLayout = false;
            Font = FontManager.Regular(10.5f);
            Text = L.T("app_name");
            BackColor = Theme.Background;

            _content = new BackdropPanel { Dock = DockStyle.Fill, Padding = new Padding(28, 20, 28, 12) };
            _side = new SidebarPanel { Dock = rtl ? DockStyle.Right : DockStyle.Left, Width = (int)(268 * Math.Min(1.12f, FontManager.Scale)) };
            Controls.Add(_content);
            Controls.Add(_side);

            BrandHeader brand = new BrandHeader { Title = L.T("app_name"), Tagline = L.T("tagline"), Dock = DockStyle.Top };
            _footer = new SideFooter { Caption = L.T("dash_rate"), Value = "", Version = L.T("version") + " " + AppConfig.Version, Dock = DockStyle.Bottom };

            string[] names = { "nav_dashboard", "nav_enroll", "nav_students", "nav_courses", "nav_payments", "nav_reports", "nav_settings" };
            IconKind[] icons = { IconKind.Dashboard, IconKind.Enroll, IconKind.Students, IconKind.Courses, IconKind.Payments, IconKind.Reports, IconKind.Settings };
            Page[] pages = { new DashboardPage(), new EnrollPage(), new StudentsPage(), new CoursesPage(), new PaymentsPage(), new ReportsPage(), new SettingsPage() };

            for (int i = names.Length - 1; i >= 0; i--)
            {
                int idx = i;
                NavItem it = new NavItem { Text = L.T(names[i]), Icon = icons[i], Dock = DockStyle.Top, Height = (int)(54 * Math.Max(1f, FontManager.Scale)), RightToLeft = RightToLeft };
                it.Click += delegate { Navigate(idx); };
                _side.Controls.Add(it);
                _items.Insert(0, it);
            }
            _side.Controls.Add(_footer);
            _side.Controls.Add(brand);

            for (int i = 0; i < pages.Length; i++)
            {
                pages[i].Visible = false;
                pages[i].NavigateRequested += Navigate;
                pages[i].RebuildRequested += OnRebuild;
                _content.Controls.Add(pages[i]);
                _pages.Add(pages[i]);
            }
            ResumeLayout(true);
            Navigate(pageIndex);
        }

        private void OnRebuild()
        {
            int keep = _current;
            BeginInvoke(new Action(delegate { Build(keep < 0 ? PageDashboard : keep); }));
        }

        public void Navigate(int index)
        {
            if (index < 0 || index >= _pages.Count) return;
            for (int i = 0; i < _pages.Count; i++)
            {
                _pages[i].Visible = i == index;
                _items[i].Active = i == index;
                _items[i].Invalidate();
            }
            _current = index;
            try { _footer.Value = Money.RateText(Database.GetRate()); _footer.Invalidate(); _pages[index].Reload(); }
            catch (Exception ex) { Msg.Error(this, ex.Message); }
            _pages[index].Invalidate(true);
            _pages[index].Focus();
        }
    }
}
