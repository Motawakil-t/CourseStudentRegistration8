using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using CourseStudentRegistration.Services;

namespace CourseStudentRegistration.UI
{
    public enum BtnKind { Primary, Secondary, Danger }

    /// <summary>Base for controls that have no own background: they show whatever the parent paints (glass or backdrop).</summary>
    public abstract class SeeThrough : Control
    {
        protected SeeThrough()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }
        protected bool Rtl { get { return RightToLeft == RightToLeft.Yes; } }
    }

    public class RoundButton : Button
    {
        public BtnKind Kind { get; set; }
        private bool _hover, _down;

        public RoundButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Height = 44; MinimumSize = new Size(96, 44);
            Cursor = Cursors.Hand;
            Margin = new Padding(0, 0, 10, 0);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        protected override void OnPaint(PaintEventArgs pe)
        {
            Graphics g = pe.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(1, 1, Width - 3, Height - 6 + (_down ? 1 : 0));
            if (_down) r.Y += 1;
            Color text;
            using (GraphicsPath path = GfxUtil.Round(r, Theme.InnerRadius))
            {
                if (!Enabled)
                {
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(150, 226, 232, 240))) g.FillPath(b, path);
                    text = Color.FromArgb(130, 140, 156);
                }
                else if (Kind == BtnKind.Primary)
                {
                    Rectangle sh = new Rectangle(r.X + 2, r.Y + 4, r.Width - 4, r.Height);
                    using (GraphicsPath sp = GfxUtil.Round(sh, Theme.InnerRadius)) using (SolidBrush sb = new SolidBrush(Color.FromArgb(_hover ? 70 : 48, Theme.Primary))) g.FillPath(sb, sp);
                    Color top = _down ? Theme.Primary : GfxUtil.Mix(Theme.Primary, Theme.Light, _hover ? 0.55 : 0.32);
                    Color bot = _down ? Theme.Dark : (_hover ? Theme.Primary : GfxUtil.Mix(Theme.Primary, Theme.Dark, 0.18));
                    using (LinearGradientBrush b = new LinearGradientBrush(r, top, bot, 90f)) g.FillPath(b, path);
                    using (Pen hi = new Pen(Color.FromArgb(110, 255, 255, 255))) g.DrawLine(hi, r.X + Theme.InnerRadius, r.Y + 1, r.Right - Theme.InnerRadius, r.Y + 1);
                    text = Color.White;
                }
                else if (Kind == BtnKind.Danger)
                {
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(_hover ? 255 : 215, 255, 245, 244))) g.FillPath(b, path);
                    using (Pen p = new Pen(Color.FromArgb(200, Theme.Danger))) g.DrawPath(p, path);
                    text = Theme.Danger;
                }
                else
                {
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(_down ? 255 : (_hover ? 250 : 205), _down ? 214 : 255, _down ? 232 : 255, 255))) g.FillPath(b, path);
                    using (Pen p = new Pen(Color.FromArgb(_hover ? 255 : 190, _hover ? Theme.Light : Theme.Border))) g.DrawPath(p, path);
                    text = Theme.Dark;
                }
                if (Focused && ShowFocusCues && Enabled)
                    using (Pen fp = new Pen(Theme.Light, 2f)) g.DrawPath(fp, path);
            }
            TextFormatFlags f = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
            if (RightToLeft == RightToLeft.Yes) f |= TextFormatFlags.RightToLeft;
            TextRenderer.DrawText(g, Text, Font, new Rectangle(r.X + 6, r.Y, r.Width - 12, r.Height), text, f);
        }
    }

    /// <summary>Frosted glass panel.</summary>
    public class CardPanel : Panel
    {
        public CardPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            Padding = new Padding(18, 16, 18, 22);
        }

        protected override void OnPaintBackground(PaintEventArgs e) { Backdrop.Paint(e.Graphics, this); }
        protected override void OnPaint(PaintEventArgs e) { Glass.DrawCard(e.Graphics, ClientRectangle, Theme.Radius); }
    }

    /// <summary>The window scene behind everything: used by pages.</summary>
    public class BackdropPanel : Panel
    {
        public BackdropPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }
        protected override void OnPaintBackground(PaintEventArgs e) { Backdrop.Paint(e.Graphics, this); }
    }

    // ------------------------------------------------------------ side bar
    public class SidebarPanel : Panel
    {
        public SidebarPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (LinearGradientBrush b = new LinearGradientBrush(ClientRectangle, Theme.Dark, GfxUtil.Mix(Theme.Dark, Theme.Primary, 0.62), 70f)) g.FillRectangle(b, ClientRectangle);
            GfxUtil.Blob(g, Width * 0.9f, Height * 0.08f, Width * 0.9f, Theme.Light, 55);
            GfxUtil.Blob(g, Width * 0.05f, Height * 0.98f, Width * 1.1f, Theme.Light, 70);
            bool rtl = RightToLeft == RightToLeft.Yes;
            using (Pen p = new Pen(Color.FromArgb(40, 255, 255, 255))) g.DrawLine(p, rtl ? 0 : Width - 1, 0, rtl ? 0 : Width - 1, Height);
        }
    }

    public class BrandHeader : SeeThrough
    {
        public string Title = "", Tagline = "";
        public BrandHeader() { Height = 104; }
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int logo = 52;
            int y = (Height - logo) / 2 + 2;
            int x = Rtl ? Width - 22 - logo : 22;
            Logo.Draw(g, new Rectangle(x, y, logo, logo));
            Rectangle tr = Rtl ? new Rectangle(14, y - 2, Width - 22 - logo - 14 - 12, 28) : new Rectangle(x + logo + 12, y - 2, Width - x - logo - 12 - 12, 28);
            TextFormatFlags f = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | (Rtl ? TextFormatFlags.Right | TextFormatFlags.RightToLeft : 0);
            using (Font b = FontManager.Bold(12.5f)) TextRenderer.DrawText(g, Title, b, tr, Color.White, f | TextFormatFlags.VerticalCenter);
            tr.Y += 28; tr.Height = 24;
            using (Font s = FontManager.Regular(8.5f)) TextRenderer.DrawText(g, Tagline, s, tr, Color.FromArgb(200, 224, 244, 255), f | TextFormatFlags.Top);
        }
    }

    public class SideFooter : SeeThrough
    {
        public string Caption = "", Value = "", Version = "";
        public SideFooter() { Height = 118; }
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(14, 10, Width - 28, 74);
            using (GraphicsPath p = GfxUtil.Round(r, 12))
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(34, 255, 255, 255))) g.FillPath(b, p);
                using (Pen pen = new Pen(Color.FromArgb(70, 255, 255, 255))) g.DrawPath(pen, p);
            }
            TextFormatFlags f = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | (Rtl ? TextFormatFlags.Right | TextFormatFlags.RightToLeft : 0);
            using (Font s = FontManager.Regular(8.5f)) TextRenderer.DrawText(g, Caption, s, new Rectangle(r.X + 12, r.Y + 8, r.Width - 24, 20), Color.FromArgb(205, 228, 246, 255), f);
            using (Font b = FontManager.Bold(10.5f)) TextRenderer.DrawText(g, Value, b, new Rectangle(r.X + 12, r.Y + 32, r.Width - 24, 30), Color.White, f);
            using (Font s = FontManager.Regular(8.5f)) TextRenderer.DrawText(g, Version, s, new Rectangle(14, 92, Width - 28, 20), Color.FromArgb(190, 210, 235, 255), TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix);
        }
    }

    public class NavItem : SeeThrough
    {
        public IconKind Icon { get; set; }
        public bool Active { get; set; }
        private bool _hover;

        public NavItem()
        {
            SetStyle(ControlStyles.Selectable, true);
            Height = 54; Cursor = Cursors.Hand; TabStop = true;
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnKeyDown(KeyEventArgs e) { if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) OnClick(EventArgs.Empty); base.OnKeyDown(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(12, 4, Width - 24, Height - 8);
            if (Active || _hover)
                using (GraphicsPath p = GfxUtil.Round(r, 13))
                {
                    using (LinearGradientBrush b = new LinearGradientBrush(r, Color.FromArgb(Active ? 74 : 30, 255, 255, 255), Color.FromArgb(Active ? 34 : 14, 255, 255, 255), 90f)) g.FillPath(b, p);
                    using (Pen pen = new Pen(Color.FromArgb(Active ? 120 : 50, 255, 255, 255))) g.DrawPath(pen, p);
                }
            if (Active)
                using (SolidBrush b = new SolidBrush(Theme.Light))
                {
                    int bx = Rtl ? Width - 7 : 3;
                    using (GraphicsPath p = GfxUtil.Round(new Rectangle(bx, Height / 2 - 12, 4, 24), 2)) g.FillPath(b, p);
                }
            int tile = 34;
            Rectangle tr = new Rectangle(Rtl ? r.Right - 10 - tile : r.X + 10, (Height - tile) / 2, tile, tile);
            using (GraphicsPath tp = GfxUtil.Round(tr, 10))
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(Active ? 60 : 24, 255, 255, 255))) g.FillPath(b, tp);
            }
            Icons.Draw(g, Icon, new Rectangle(tr.X + 8, tr.Y + 8, 18, 18), Active ? Color.White : Color.FromArgb(225, 238, 252));
            Rectangle txt = Rtl ? new Rectangle(r.X + 8, 0, r.Width - tile - 28, Height) : new Rectangle(r.X + tile + 20, 0, r.Width - tile - 28, Height);
            TextFormatFlags f = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
            if (Rtl) f |= TextFormatFlags.RightToLeft | TextFormatFlags.Right;
            using (Font font = Active ? FontManager.Bold(10.5f) : FontManager.Regular(10.5f)) TextRenderer.DrawText(g, Text, font, txt, Active ? Color.White : Color.FromArgb(230, 241, 253), f);
            if (Focused) using (Pen fp = new Pen(Theme.Light, 1.5f) { DashStyle = DashStyle.Dot }) g.DrawRectangle(fp, r.X + 1, r.Y + 1, r.Width - 3, r.Height - 3);
        }
    }

    // ------------------------------------------------------------ dashboard parts
    public class StatTile : SeeThrough
    {
        public string Caption = "", Value = "0";
        public IconKind Icon;

        protected override void OnPaintBackground(PaintEventArgs e) { base.OnPaintBackground(e); }
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Glass.DrawCard(g, ClientRectangle, Theme.Radius);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int tile = 46;
            Rectangle br = new Rectangle(Rtl ? Width - 20 - tile : 20, 18, tile, tile);
            using (GraphicsPath p = GfxUtil.Round(br, 14))
            using (LinearGradientBrush b = new LinearGradientBrush(br, Theme.Light, Theme.Primary, 55f)) g.FillPath(b, p);
            Icons.Draw(g, Icon, new Rectangle(br.X + 12, br.Y + 12, 22, 22), Color.White);
            TextFormatFlags f = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | (Rtl ? TextFormatFlags.Right | TextFormatFlags.RightToLeft : 0);
            Rectangle area = new Rectangle(20, br.Bottom + 8, Width - 40, 32);
            using (Font b2 = FontManager.Bold(20f)) TextRenderer.DrawText(g, Value, b2, area, Theme.Dark, f | TextFormatFlags.VerticalCenter);
            area.Y += 34; area.Height = 24;
            using (Font s = FontManager.Regular(9.5f)) TextRenderer.DrawText(g, Caption, s, area, Theme.Muted, f);
        }
    }

    public class HeroCard : SeeThrough
    {
        public string Title = "", BigCaption = "", BigValue = "0", PctText = "";
        public double Pct;
        public List<KeyValuePair<string, string>> Rows = new List<KeyValuePair<string, string>>();

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(2, 1, Width - 5, Height - 6);
            for (int i = 4; i >= 1; i--)
                using (GraphicsPath sp = GfxUtil.Round(new Rectangle(r.X - i + 1, r.Y + 3 + i, r.Width + i * 2 - 2, r.Height), Theme.Radius + i))
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(14, Theme.Dark))) g.FillPath(sb, sp);
            using (GraphicsPath p = GfxUtil.Round(r, Theme.Radius))
            {
                using (LinearGradientBrush b = new LinearGradientBrush(r, Theme.Dark, Theme.Primary, 20f)) g.FillPath(b, p);
                g.SetClip(p);
                GfxUtil.Blob(g, r.Right - 40, r.Y + 10, r.Height * 1.1f, Theme.Light, 110);
                GfxUtil.Blob(g, r.X + 30, r.Bottom, r.Height * 0.9f, Theme.Light, 60);
                g.ResetClip();
                using (Pen pen = new Pen(Color.FromArgb(90, 255, 255, 255))) g.DrawPath(pen, p);
            }
            TextFormatFlags f = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | (Rtl ? TextFormatFlags.Right | TextFormatFlags.RightToLeft : 0);
            int x = r.X + 22, w = r.Width - 44;
            using (Font t = FontManager.Bold(10.5f)) TextRenderer.DrawText(g, Title, t, new Rectangle(x, r.Y + 14, w, 24), Color.FromArgb(225, 240, 255), f);
            using (Font big = FontManager.Bold(23f)) TextRenderer.DrawText(g, BigValue, big, new Rectangle(x, r.Y + 40, w, 44), Color.White, f | TextFormatFlags.VerticalCenter);
            using (Font s = FontManager.Regular(9f)) TextRenderer.DrawText(g, BigCaption, s, new Rectangle(x, r.Y + 84, w, 20), Color.FromArgb(215, 232, 250), f);
            // progress
            Rectangle track = new Rectangle(x, r.Y + 112, w, 10);
            using (GraphicsPath tp = GfxUtil.Round(track, 5)) using (SolidBrush tb = new SolidBrush(Color.FromArgb(60, 255, 255, 255))) g.FillPath(tb, tp);
            int fw = (int)(track.Width * Math.Max(0, Math.Min(1, Pct)));
            if (fw >= 6)
            {
                Rectangle fr = new Rectangle(Rtl ? track.Right - fw : track.X, track.Y, fw, track.Height);
                using (GraphicsPath fp = GfxUtil.Round(fr, 5)) using (LinearGradientBrush fb = new LinearGradientBrush(fr, Color.White, Theme.Light, 0f)) g.FillPath(fb, fp);
            }
            using (Font s = FontManager.Regular(9f)) TextRenderer.DrawText(g, PctText, s, new Rectangle(x, r.Y + 126, w, 20), Color.FromArgb(225, 240, 255), f);
            // rows
            int rowW = Rows.Count > 0 ? w / Rows.Count : w;
            for (int i = 0; i < Rows.Count; i++)
            {
                int rx = Rtl ? x + w - (i + 1) * rowW : x + i * rowW;
                Rectangle rr = new Rectangle(rx, r.Y + 152, rowW - 8, 20);
                using (Font s = FontManager.Regular(8.5f)) TextRenderer.DrawText(g, Rows[i].Key, s, rr, Color.FromArgb(205, 224, 246), f);
                rr.Y += 18;
                using (Font b = FontManager.Bold(9.5f)) TextRenderer.DrawText(g, Rows[i].Value, b, rr, Color.White, f);
            }
        }
    }

    public class ActivityItem
    {
        public string Title, Subtitle, Amount, Date;
    }

    public class ActivityList : SeeThrough
    {
        public List<ActivityItem> Items = new List<ActivityItem>();
        public string EmptyText = "";

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            TextFormatFlags f = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter | (Rtl ? TextFormatFlags.Right | TextFormatFlags.RightToLeft : 0);
            if (Items.Count == 0)
            {
                using (Font s = FontManager.Regular(10f)) TextRenderer.DrawText(g, EmptyText, s, new Rectangle(0, 0, Width, Math.Min(Height, 80)), Theme.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }
            int rowH = (int)(56 * Math.Max(1f, FontManager.Scale));
            int av = 38;
            for (int i = 0; i < Items.Count && (i + 1) * rowH <= Height + 4; i++)
            {
                ActivityItem it = Items[i];
                int y = i * rowH;
                Rectangle a = new Rectangle(Rtl ? Width - av : 0, y + (rowH - av) / 2, av, av);
                using (LinearGradientBrush b = new LinearGradientBrush(a, GfxUtil.Mix(Theme.Light, Color.White, 0.55), GfxUtil.Mix(Theme.Primary, Color.White, 0.25), 60f)) g.FillEllipse(b, a);
                string initial = string.IsNullOrEmpty(it.Title) ? "?" : it.Title.Substring(0, 1).ToUpperInvariant();
                using (Font bf = FontManager.Bold(11f)) TextRenderer.DrawText(g, initial, bf, a, Theme.Dark, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                int amountW = Math.Min(130, Width / 2 - 20);
                int textX = Rtl ? amountW + 6 : av + 12;
                int textW = Width - av - 12 - amountW - 6;
                using (Font bf = FontManager.Bold(10f)) TextRenderer.DrawText(g, it.Title, bf, new Rectangle(textX, y + 6, textW, 24), Theme.Text, f);
                using (Font sf = FontManager.Regular(8.5f)) TextRenderer.DrawText(g, it.Subtitle, sf, new Rectangle(textX, y + 28, textW, 20), Theme.Muted, f);
                TextFormatFlags rf = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter | (Rtl ? 0 : TextFormatFlags.Right) | (Rtl ? TextFormatFlags.Left : 0);
                Rectangle ar = Rtl ? new Rectangle(0, y + 6, amountW, 24) : new Rectangle(Width - amountW, y + 6, amountW, 24);
                using (Font bf = FontManager.Bold(10f)) TextRenderer.DrawText(g, it.Amount, bf, ar, Theme.Primary, rf);
                ar.Y += 22;
                using (Font sf = FontManager.Regular(8.5f)) TextRenderer.DrawText(g, "\u200E" + it.Date + "\u200E", sf, ar, Theme.Muted, rf);
                if (i < Items.Count - 1 && (i + 2) * rowH <= Height + 4)
                    using (Pen p = new Pen(Color.FromArgb(70, Theme.Border))) g.DrawLine(p, 0, y + rowH - 1, Width, y + rowH - 1);
            }
        }
    }

    public class BarChart : SeeThrough
    {
        public List<KeyValuePair<string, decimal>> Points = new List<KeyValuePair<string, decimal>>();

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (Points.Count == 0) return;
            Rectangle area = new Rectangle(4, 22, Width - 8, Height - 22 - 28);
            decimal max = 0m;
            foreach (KeyValuePair<string, decimal> p in Points) if (p.Value > max) max = p.Value;
            using (Pen grid = new Pen(Color.FromArgb(110, Theme.Border)) { DashStyle = DashStyle.Dash })
                for (int i = 0; i <= 3; i++) g.DrawLine(grid, area.X, area.Bottom - i * area.Height / 3, area.Right, area.Bottom - i * area.Height / 3);
            int n = Points.Count;
            int slot = area.Width / n;
            int barW = Math.Max(16, Math.Min(46, slot * 5 / 9));
            for (int i = 0; i < n; i++)
            {
                int idx = Rtl ? n - 1 - i : i;
                KeyValuePair<string, decimal> p = Points[idx];
                int h = max > 0m ? (int)((double)(p.Value / max) * (area.Height - 10)) : 0;
                int x = area.X + i * slot + (slot - barW) / 2;
                bool last = idx == n - 1;
                if (h > 0)
                {
                    Rectangle bar = new Rectangle(x, area.Bottom - h, barW, h);
                    using (GraphicsPath bp = GfxUtil.Round(bar, Math.Min(8, barW / 2)))
                    using (LinearGradientBrush b = new LinearGradientBrush(bar, last ? Theme.Light : GfxUtil.Mix(Theme.Light, Color.White, 0.35), last ? Theme.Primary : Theme.Light, 90f)) g.FillPath(b, bp);
                }
                else
                {
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(120, Theme.Border))) g.FillRectangle(b, x, area.Bottom - 3, barW, 3);
                }
                Rectangle lab = new Rectangle(area.X + i * slot, area.Bottom + 6, slot, 22);
                using (Font s = FontManager.Regular(8.5f)) TextRenderer.DrawText(g, p.Key.Substring(Math.Max(0, p.Key.Length - 2)), s, lab, last ? Theme.Dark : Theme.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix);
                if (p.Value > 0m)
                    using (Font s = FontManager.Bold(8.5f)) TextRenderer.DrawText(g, Compact(p.Value), s, new Rectangle(area.X + i * slot - 6, area.Bottom - h - 20, slot + 12, 18), Theme.Dark, TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix);
            }
        }

        private static string Compact(decimal v)
        {
            if (v >= 1000000m) return (v / 1000000m).ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + "M";
            if (v >= 1000m) return (v / 1000m).ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + "K";
            return v.ToString("0", System.Globalization.CultureInfo.InvariantCulture);
        }
    }

    /// <summary>Small summary pills above a table: "Total payments: 4,672 AFN".</summary>
    public class ChipBar : FlowLayoutPanel
    {
        public ChipBar()
        {
            AutoSize = true; AutoSizeMode = AutoSizeMode.GrowAndShrink; WrapContents = true; BackColor = Color.Transparent; Margin = new Padding(0);
        }

        public void Set(string summary)
        {
            SuspendLayout();
            foreach (Control c in new List<Control>(Controls.OfType<Control>())) { Controls.Remove(c); c.Dispose(); }
            if (!string.IsNullOrEmpty(summary))
                foreach (string part in summary.Split('|'))
                {
                    string t = part.Trim();
                    if (t.Length == 0) continue;
                    int i = t.IndexOf(':');
                    Controls.Add(new Chip { Caption = i > 0 ? t.Substring(0, i).Trim() : "", Value = i > 0 ? t.Substring(i + 1).Trim() : t, Margin = new Padding(0, 0, 10, 8), RightToLeft = RightToLeft });
                }
            ResumeLayout();
        }
    }

    public class Chip : SeeThrough
    {
        private string _cap = "", _val = "";
        public string Caption { get { return _cap; } set { _cap = value; Fit(); } }
        public string Value { get { return _val; } set { _val = value; Fit(); } }

        private void Fit()
        {
            using (Font a = FontManager.Regular(9f)) using (Font b = FontManager.Bold(10.5f))
            {
                int w = TextRenderer.MeasureText(_cap, a).Width + TextRenderer.MeasureText(_val, b).Width + 44;
                Size = new Size(Math.Max(90, w), (int)(40 * Math.Max(1f, FontManager.Scale)));
            }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 3);
            using (GraphicsPath p = GfxUtil.Round(r, r.Height / 2))
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(185, 255, 255, 255))) g.FillPath(b, p);
                using (Pen pen = new Pen(Color.FromArgb(150, Theme.Border))) g.DrawPath(pen, p);
            }
            TextFormatFlags f = TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | (Rtl ? TextFormatFlags.RightToLeft : 0);
            using (Font a = FontManager.Regular(9f)) using (Font b = FontManager.Bold(10.5f))
            {
                int wc = TextRenderer.MeasureText(_cap, a).Width;
                int wv = TextRenderer.MeasureText(_val, b).Width;
                if (Rtl)
                {
                    TextRenderer.DrawText(g, _cap, a, new Rectangle(Width - 18 - wc - 4, 0, wc + 8, r.Height), Theme.Muted, f | TextFormatFlags.Right);
                    TextRenderer.DrawText(g, _val, b, new Rectangle(14, 0, Width - 18 - wc - 24, r.Height), Theme.Dark, f);
                }
                else
                {
                    TextRenderer.DrawText(g, _cap, a, new Rectangle(18, 0, wc + 8, r.Height), Theme.Muted, f);
                    TextRenderer.DrawText(g, _val, b, new Rectangle(18 + wc + 8, 0, wv + 12, r.Height), Theme.Dark, f);
                }
            }
        }
    }

    // ------------------------------------------------------------ inputs
    public class InputBox : Control
    {
        private readonly TextBox _tb = new TextBox();
        private bool _focused, _readOnly;

        public InputBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.Selectable, true);
            BackColor = Color.Transparent;
            _tb.BorderStyle = BorderStyle.None;
            _tb.BackColor = Theme.InputFill;
            _tb.ForeColor = Theme.Text;
            _tb.Font = FontManager.Regular(10.5f);
            _tb.TextChanged += delegate { OnTextChanged(EventArgs.Empty); };
            _tb.Enter += delegate { _focused = true; Invalidate(); };
            _tb.Leave += delegate { _focused = false; Invalidate(); };
            Controls.Add(_tb);
            Height = (int)(44 * Math.Max(1f, FontManager.Scale));
            DoLayout();
        }

        public override string Text { get { return _tb.Text; } set { _tb.Text = value; } }
        public void Clear() { _tb.Clear(); }
        public bool ReadOnly { get { return _readOnly; } set { _readOnly = value; _tb.ReadOnly = value; _tb.BackColor = value ? Color.FromArgb(238, 244, 252) : Theme.InputFill; Invalidate(); } }
        public bool Multiline { get { return _tb.Multiline; } set { _tb.Multiline = value; DoLayout(); } }
        public int MaxLength { get { return _tb.MaxLength; } set { _tb.MaxLength = value; } }
        public new bool Focus() { return _tb.Focus(); }
        protected override void OnGotFocus(EventArgs e) { _tb.Focus(); base.OnGotFocus(e); }
        protected override void OnResize(EventArgs e) { base.OnResize(e); DoLayout(); }
        protected override void OnRightToLeftChanged(EventArgs e) { base.OnRightToLeftChanged(e); _tb.RightToLeft = RightToLeft; DoLayout(); }

        private void DoLayout()
        {
            int pad = 14;
            if (_tb.Multiline) _tb.SetBounds(pad, 10, Math.Max(10, Width - pad * 2), Math.Max(10, Height - 24));
            else
            {
                int h = _tb.PreferredHeight;
                _tb.SetBounds(pad, Math.Max(2, (Height - 4 - h) / 2), Math.Max(10, Width - pad * 2), h);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(1, 1, Width - 3, Height - 5);
            using (GraphicsPath p = GfxUtil.Round(r, Theme.InnerRadius))
            {
                if (_focused) using (GraphicsPath gp = GfxUtil.Round(new Rectangle(r.X - 1, r.Y - 1, r.Width + 2, r.Height + 2), Theme.InnerRadius + 1)) using (Pen glow = new Pen(Color.FromArgb(90, Theme.Light), 3f)) g.DrawPath(glow, gp);
                using (SolidBrush b = new SolidBrush(_tb.BackColor)) g.FillPath(b, p);
                using (Pen pen = new Pen(_focused ? Theme.Primary : Theme.Border, _focused ? 1.6f : 1f)) g.DrawPath(pen, p);
            }
        }
    }

    public class SelectItems : List<object>
    {
        public new bool Contains(object o)
        {
            foreach (object x in this) if (string.Equals(Convert.ToString(x), Convert.ToString(o), StringComparison.Ordinal)) return true;
            return false;
        }
    }

    /// <summary>Drop-down list in the same glass style as the other inputs.</summary>
    public class SelectBox : Control
    {
        public readonly SelectItemsHost Items;
        private int _index = -1;
        private bool _hover, _open;
        private ToolStripDropDown _drop;
        public event EventHandler SelectedIndexChanged;
        public event EventHandler SelectionChangeCommitted;

        public class SelectItemsHost
        {
            private readonly SelectBox _o; internal readonly SelectItems List = new SelectItems();
            internal SelectItemsHost(SelectBox o) { _o = o; }
            public void Add(object item) { List.Add(item); }
            public void Clear() { List.Clear(); _o.SetIndex(-1, false); _o.Invalidate(); }
            public bool Contains(object item) { return List.Contains(item); }
            public int Count { get { return List.Count; } }
            public object this[int i] { get { return List[i]; } }
        }

        public SelectBox()
        {
            Items = new SelectItemsHost(this);
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.Selectable, true);
            BackColor = Color.Transparent; Cursor = Cursors.Hand; TabStop = true;
            Height = (int)(44 * Math.Max(1f, FontManager.Scale));
        }

        public int SelectedIndex { get { return _index; } set { SetIndex(value, false); } }
        public object SelectedItem
        {
            get { return _index >= 0 && _index < Items.Count ? Items[_index] : null; }
            set { for (int i = 0; i < Items.Count; i++) if (string.Equals(Convert.ToString(Items[i]), Convert.ToString(value), StringComparison.Ordinal)) { SetIndex(i, false); return; } SetIndex(-1, false); }
        }

        internal void SetIndex(int i, bool user)
        {
            if (i < -1 || i >= Items.Count) i = -1;
            bool changed = i != _index;
            _index = i;
            Invalidate();
            if (changed && SelectedIndexChanged != null) SelectedIndexChanged(this, EventArgs.Empty);
            if (user && SelectionChangeCommitted != null) SelectionChangeCommitted(this, EventArgs.Empty);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
        protected override void OnMouseDown(MouseEventArgs e) { Focus(); Toggle(); base.OnMouseDown(e); }
        protected override bool IsInputKey(Keys k) { return k == Keys.Up || k == Keys.Down || base.IsInputKey(k); }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down && _index < Items.Count - 1) SetIndex(_index + 1, true);
            else if (e.KeyCode == Keys.Up && _index > 0) SetIndex(_index - 1, true);
            else if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter) Toggle();
            base.OnKeyDown(e);
        }

        private void Toggle()
        {
            if (_open && _drop != null) { _drop.Close(); return; }
            if (Items.Count == 0) return;
            ListBox lb = new ListBox
            {
                BorderStyle = BorderStyle.None, DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = (int)(38 * Math.Max(1f, FontManager.Scale)),
                BackColor = Color.White, Font = FontManager.Regular(10.5f), IntegralHeight = false, RightToLeft = RightToLeft
            };
            foreach (object o in Items.List) lb.Items.Add(Convert.ToString(o));
            int hover = _index;
            lb.DrawItem += delegate (object s, DrawItemEventArgs ev)
            {
                if (ev.Index < 0) return;
                Graphics g = ev.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle rr = new Rectangle(ev.Bounds.X + 4, ev.Bounds.Y + 2, ev.Bounds.Width - 8, ev.Bounds.Height - 4);
                g.FillRectangle(Brushes.White, ev.Bounds);
                bool sel = ev.Index == hover;
                if (sel) using (GraphicsPath p = GfxUtil.Round(rr, 8)) using (SolidBrush b = new SolidBrush(ev.Index == _index ? Theme.Selection : Theme.RowHover)) g.FillPath(b, p);
                TextFormatFlags f = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | (Rtl ? TextFormatFlags.Right | TextFormatFlags.RightToLeft : 0);
                TextRenderer.DrawText(g, lb.Items[ev.Index].ToString(), lb.Font, new Rectangle(rr.X + 8, rr.Y, rr.Width - 16, rr.Height), ev.Index == _index ? Theme.Dark : Theme.Text, f);
            };
            lb.MouseMove += delegate (object s, MouseEventArgs ev) { int i = lb.IndexFromPoint(ev.Location); if (i != hover && i >= 0) { hover = i; lb.Invalidate(); } };
            lb.MouseUp += delegate (object s, MouseEventArgs ev)
            {
                int i = lb.IndexFromPoint(ev.Location);
                if (i >= 0) { if (_drop != null) _drop.Close(); SetIndex(i, true); }
            };
            if (_index >= 0) lb.SelectedIndex = _index;
            int rows = Math.Min(Items.Count, 8);
            Size size = new Size(Math.Max(Width, 160), rows * lb.ItemHeight + 6);
            lb.Size = new Size(size.Width, size.Height);
            ToolStripControlHost host = new ToolStripControlHost(lb) { Margin = Padding.Empty, Padding = Padding.Empty, AutoSize = false, Size = size };
            _drop = new ToolStripDropDown { Padding = Padding.Empty, DropShadowEnabled = true, BackColor = Color.White, RightToLeft = RightToLeft };
            _drop.Items.Add(host);
            _drop.Closed += delegate { _open = false; Invalidate(); };
            _open = true; Invalidate();
            _drop.Show(this, new Point(0, Height - 2));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(1, 1, Width - 3, Height - 5);
            bool focus = Focused || _open;
            using (GraphicsPath p = GfxUtil.Round(r, Theme.InnerRadius))
            {
                if (focus) using (GraphicsPath gp = GfxUtil.Round(new Rectangle(r.X - 1, r.Y - 1, r.Width + 2, r.Height + 2), Theme.InnerRadius + 1)) using (Pen glow = new Pen(Color.FromArgb(90, Theme.Light), 3f)) g.DrawPath(glow, gp);
                using (SolidBrush b = new SolidBrush(_hover ? Color.White : Theme.InputFill)) g.FillPath(b, p);
                using (Pen pen = new Pen(focus ? Theme.Primary : (_hover ? Theme.Light : Theme.Border), focus ? 1.6f : 1f)) g.DrawPath(pen, p);
            }
            int cx = Rtl ? r.X + 18 : r.Right - 18, cy = r.Y + r.Height / 2;
            using (Pen ch = new Pen(Theme.Primary, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                g.DrawLines(ch, new[] { new Point(cx - 5, cy - 2), new Point(cx, cy + 3), new Point(cx + 5, cy - 2) });
            string text = _index >= 0 && _index < Items.Count ? Convert.ToString(Items[_index]) : "";
            TextFormatFlags f = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | (Rtl ? TextFormatFlags.Right | TextFormatFlags.RightToLeft : 0);
            Rectangle tr = Rtl ? new Rectangle(r.X + 36, r.Y, r.Width - 50, r.Height) : new Rectangle(r.X + 14, r.Y, r.Width - 50, r.Height);
            TextRenderer.DrawText(g, text, Font, tr, Theme.Text, f);
        }

        private bool Rtl { get { return RightToLeft == RightToLeft.Yes; } }
        protected override void OnFontChanged(EventArgs e) { base.OnFontChanged(e); Invalidate(); }
    }

    /// <summary>Date field with a calendar drop-down. With ShowCheckBox it can also be empty (no date chosen).</summary>
    public class DateBox : Control
    {
        private DateTime _value = DateTime.Today;
        private bool _checked = true, _optional, _hover, _open;
        private ToolStripDropDown _drop;
        public event EventHandler ValueChanged;

        public DateBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.Selectable, true);
            BackColor = Color.Transparent; Cursor = Cursors.Hand; TabStop = true;
            Height = (int)(44 * Math.Max(1f, FontManager.Scale));
        }

        public DateTime Value { get { return _value; } set { _value = value.Date; _checked = true; Invalidate(); if (ValueChanged != null) ValueChanged(this, EventArgs.Empty); } }
        public bool ShowCheckBox { get { return _optional; } set { _optional = value; Invalidate(); } }
        public bool Checked { get { return _checked; } set { if (_checked == value) return; _checked = value; Invalidate(); if (ValueChanged != null) ValueChanged(this, EventArgs.Empty); } }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
        private bool Rtl { get { return RightToLeft == RightToLeft.Yes; } }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            Focus();
            bool onClear = _optional && _checked && (Rtl ? e.X < 44 : e.X > Width - 44);
            if (onClear) { Checked = false; return; }
            Open();
            base.OnMouseDown(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter) Open();
            else if (e.KeyCode == Keys.Delete && _optional) Checked = false;
            base.OnKeyDown(e);
        }

        private void Open()
        {
            if (_open && _drop != null) { _drop.Close(); return; }
            MonthCalendar mc = new MonthCalendar { MaxSelectionCount = 1, SelectionStart = _value, RightToLeft = RightToLeft, Font = FontManager.Regular(9.5f), CalendarDimensions = new Size(1, 1) };
            mc.DateSelected += delegate { if (_drop != null) _drop.Close(); Value = mc.SelectionStart; };
            ToolStripControlHost host = new ToolStripControlHost(mc) { Margin = Padding.Empty, Padding = new Padding(4), AutoSize = true };
            _drop = new ToolStripDropDown { Padding = Padding.Empty, DropShadowEnabled = true, BackColor = Color.White, RightToLeft = RightToLeft };
            _drop.Items.Add(host);
            _drop.Closed += delegate { _open = false; Invalidate(); };
            _open = true; Invalidate();
            _drop.Show(this, new Point(0, Height - 2));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(1, 1, Width - 3, Height - 5);
            bool focus = Focused || _open;
            using (GraphicsPath p = GfxUtil.Round(r, Theme.InnerRadius))
            {
                if (focus) using (GraphicsPath gp = GfxUtil.Round(new Rectangle(r.X - 1, r.Y - 1, r.Width + 2, r.Height + 2), Theme.InnerRadius + 1)) using (Pen glow = new Pen(Color.FromArgb(90, Theme.Light), 3f)) g.DrawPath(glow, gp);
                using (SolidBrush b = new SolidBrush(_hover ? Color.White : Theme.InputFill)) g.FillPath(b, p);
                using (Pen pen = new Pen(focus ? Theme.Primary : (_hover ? Theme.Light : Theme.Border), focus ? 1.6f : 1f)) g.DrawPath(pen, p);
            }
            // calendar icon
            int ix = Rtl ? r.X + 12 : r.Right - 30, iy = r.Y + (r.Height - 16) / 2;
            using (Pen ip = new Pen(Theme.Primary, 1.7f))
            {
                g.DrawRectangle(ip, ix, iy + 2, 16, 14);
                g.DrawLine(ip, ix, iy + 7, ix + 16, iy + 7);
                g.DrawLine(ip, ix + 4, iy, ix + 4, iy + 4); g.DrawLine(ip, ix + 12, iy, ix + 12, iy + 4);
            }
            string text = _checked || !_optional ? "\u200E" + _value.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) : "-";
            TextFormatFlags f = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | (Rtl ? TextFormatFlags.Right | TextFormatFlags.RightToLeft : 0);
            Rectangle tr = Rtl ? new Rectangle(r.X + 40, r.Y, r.Width - 54, r.Height) : new Rectangle(r.X + 14, r.Y, r.Width - 54, r.Height);
            TextRenderer.DrawText(g, text, Font, tr, _checked || !_optional ? Theme.Text : Theme.Muted, f);
            if (_optional && _checked)
            {
                int cx = Rtl ? r.X + 44 : r.Right - 44;
                using (Pen xp = new Pen(Theme.Muted, 1.5f)) { g.DrawLine(xp, cx - 4, r.Y + r.Height / 2 - 4, cx + 4, r.Y + r.Height / 2 + 4); g.DrawLine(xp, cx - 4, r.Y + r.Height / 2 + 4, cx + 4, r.Y + r.Height / 2 - 4); }
            }
        }
    }
}
