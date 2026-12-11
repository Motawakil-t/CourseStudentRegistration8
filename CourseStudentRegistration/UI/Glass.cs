using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace CourseStudentRegistration.UI
{
    public static class GfxUtil
    {
        public static GraphicsPath Round(Rectangle r, int radius)
        {
            int d = Math.Max(1, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
            GraphicsPath p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static Color Alpha(Color c, int a) { return Color.FromArgb(Math.Max(0, Math.Min(255, a)), c); }

        public static Color Mix(Color a, Color b, double t)
        {
            return Color.FromArgb((int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
        }

        public static void Blob(Graphics g, float cx, float cy, float radius, Color c, int alpha)
        {
            using (GraphicsPath gp = new GraphicsPath())
            {
                gp.AddEllipse(cx - radius, cy - radius, radius * 2, radius * 2);
                using (PathGradientBrush pg = new PathGradientBrush(gp))
                {
                    pg.CenterColor = Alpha(c, alpha);
                    pg.SurroundColors = new[] { Alpha(c, 0) };
                    g.FillPath(pg, gp);
                }
            }
        }
    }

    /// <summary>The soft blue scene behind all glass panels. Every glass control draws its own slice of it, so no corner is ever black.</summary>
    public static class Backdrop
    {
        private static Bitmap _bmp;
        private static Size _size;

        private static Bitmap Get(Size want)
        {
            Size s = new Size(((Math.Max(want.Width, 400) + 127) / 128) * 128, ((Math.Max(want.Height, 300) + 127) / 128) * 128);
            if (_bmp != null && _size == s) return _bmp;
            if (_bmp != null) _bmp.Dispose();
            _bmp = new Bitmap(s.Width, s.Height, PixelFormat.Format32bppPArgb);
            _size = s;
            using (Graphics g = Graphics.FromImage(_bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (LinearGradientBrush b = new LinearGradientBrush(new Rectangle(0, 0, s.Width, s.Height), ColorTranslator.FromHtml("#E4F0FF"), ColorTranslator.FromHtml("#F7FAFF"), 62f))
                    g.FillRectangle(b, 0, 0, s.Width, s.Height);
                GfxUtil.Blob(g, s.Width * 0.88f, s.Height * 0.08f, Math.Max(s.Width, s.Height) * 0.42f, Theme.Light, 120);
                GfxUtil.Blob(g, s.Width * 0.18f, s.Height * 0.95f, Math.Max(s.Width, s.Height) * 0.40f, Theme.Primary, 62);
                GfxUtil.Blob(g, s.Width * 0.55f, s.Height * 0.55f, Math.Max(s.Width, s.Height) * 0.30f, Theme.Light, 46);
            }
            return _bmp;
        }

        public static void Paint(Graphics g, Control c)
        {
            Form f = c.FindForm();
            if (f == null || f.ClientSize.Width <= 0 || f.ClientSize.Height <= 0 || c.Width <= 0 || c.Height <= 0) { g.Clear(Theme.Background); return; }
            Point o = f.PointToClient(c.PointToScreen(Point.Empty));
            Bitmap b = Get(f.ClientSize);
            g.DrawImage(b, new Rectangle(0, 0, c.Width, c.Height), new Rectangle(o.X, o.Y, c.Width, c.Height), GraphicsUnit.Pixel);
        }
    }

    public static class Glass
    {
        /// <summary>Frosted panel: translucent white, bright edge, soft shadow.</summary>
        public static void DrawCard(Graphics g, Rectangle bounds, int radius)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(bounds.X + 2, bounds.Y + 1, bounds.Width - 5, bounds.Height - 6);
            for (int i = 4; i >= 1; i--)
            {
                Rectangle s = new Rectangle(r.X - i + 1, r.Y + 2 + i / 2, r.Width + i * 2 - 2, r.Height + i);
                using (GraphicsPath sp = GfxUtil.Round(s, radius + i))
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(7, 13, 62, 124))) g.FillPath(sb, sp);
            }
            using (GraphicsPath p = GfxUtil.Round(r, radius))
            {
                using (LinearGradientBrush b = new LinearGradientBrush(r, Color.FromArgb(226, 255, 255, 255), Color.FromArgb(188, 250, 253, 255), 90f))
                    g.FillPath(b, p);
                using (Pen edge = new Pen(Color.FromArgb(120, 150, 186, 226))) g.DrawPath(edge, p);
                Rectangle inner = new Rectangle(r.X + 1, r.Y + 1, r.Width - 2, r.Height - 2);
                using (GraphicsPath ip = GfxUtil.Round(inner, Math.Max(1, radius - 1)))
                using (Pen hi = new Pen(Color.FromArgb(200, 255, 255, 255))) g.DrawPath(hi, ip);
            }
        }
    }

    /// <summary>The program logo, drawn with GDI+ (same shape as Resources/logo.png and app.ico).</summary>
    public static class Logo
    {
        public static void Draw(Graphics g, Rectangle r)
        {
            SmoothingMode old = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float S = Math.Min(r.Width, r.Height);
            Func<float, float> X = delegate (float v) { return r.X + v * S; };
            Func<float, float> Y = delegate (float v) { return r.Y + v * S; };
            using (GraphicsPath rr = GfxUtil.Round(new Rectangle(r.X, r.Y, (int)S, (int)S), (int)(S * 0.24f)))
            {
                ColorBlend cb = new ColorBlend(3);
                cb.Colors = new[] { Theme.Dark, Theme.Primary, Theme.Light };
                cb.Positions = new[] { 0f, 0.6f, 1f };
                using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(r.X, r.Y, S, S), Theme.Dark, Theme.Light, 45f)) { b.InterpolationColors = cb; g.FillPath(b, rr); }
            }
            using (GraphicsPath left = new GraphicsPath())
            using (GraphicsPath right = new GraphicsPath())
            {
                left.AddBezier(X(0.50f), Y(0.42f), X(0.40f), Y(0.34f), X(0.28f), Y(0.33f), X(0.17f), Y(0.37f));
                left.AddLine(X(0.17f), Y(0.37f), X(0.17f), Y(0.70f));
                left.AddBezier(X(0.17f), Y(0.70f), X(0.28f), Y(0.66f), X(0.40f), Y(0.67f), X(0.50f), Y(0.75f));
                left.CloseFigure();
                right.AddBezier(X(0.50f), Y(0.42f), X(0.60f), Y(0.34f), X(0.72f), Y(0.33f), X(0.83f), Y(0.37f));
                right.AddLine(X(0.83f), Y(0.37f), X(0.83f), Y(0.70f));
                right.AddBezier(X(0.83f), Y(0.70f), X(0.72f), Y(0.66f), X(0.60f), Y(0.67f), X(0.50f), Y(0.75f));
                right.CloseFigure();
                using (SolidBrush w = new SolidBrush(Color.FromArgb(245, 255, 255, 255))) { g.FillPath(w, left); g.FillPath(w, right); }
            }
            using (Pen spine = new Pen(Theme.Primary, Math.Max(1f, S * 0.018f))) g.DrawLine(spine, X(0.5f), Y(0.42f), X(0.5f), Y(0.75f));
            using (Pen line = new Pen(Theme.Light, Math.Max(1f, S * 0.012f)))
                for (int i = 0; i < 3; i++)
                {
                    float yy = 0.46f + i * 0.08f;
                    g.DrawBezier(line, X(0.23f), Y(yy - 0.005f), X(0.30f), Y(yy - 0.03f), X(0.38f), Y(yy - 0.03f), X(0.45f), Y(yy + 0.015f));
                    g.DrawBezier(line, X(0.77f), Y(yy - 0.005f), X(0.70f), Y(yy - 0.03f), X(0.62f), Y(yy - 0.03f), X(0.55f), Y(yy + 0.015f));
                }
            PointF[] star = new PointF[8];
            for (int i = 0; i < 8; i++)
            {
                double a = Math.PI / 4 * i - Math.PI / 2; float rad = (i % 2 == 0) ? 0.10f : 0.034f;
                star[i] = new PointF(X(0.5f + rad * (float)Math.Cos(a)), Y(0.215f + rad * (float)Math.Sin(a)));
            }
            using (SolidBrush sb = new SolidBrush(Color.White)) g.FillPolygon(sb, star);
            g.SmoothingMode = old;
        }

        public static Icon WindowIcon()
        {
            try
            {
                using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("App.ico")) { if (s != null) return new Icon(s); }
            }
            catch { }
            return null;
        }
    }
}
