using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace PruebaNexus
{
    // ==========================================================
    // ESTILO MEDIEVAL: pergamino, hierro y oro. Se usa en el menú,
    // los diálogos del juego, el bestiario, el perfil y los mensajes.
    // ==========================================================
    internal static class Medieval
    {
        public static readonly Color Pergamino = Color.FromArgb(226, 202, 154);
        public static readonly Color PergaminoOsc = Color.FromArgb(176, 138, 88);
        public static readonly Color Madera = Color.FromArgb(52, 32, 20);
        public static readonly Color Oro = Color.FromArgb(214, 172, 72);
        public static readonly Color Tinta = Color.FromArgb(46, 28, 16);
        public static readonly Color Rojo = Color.FromArgb(124, 28, 24);

        private static string famTitulo, famTexto;

        private static string Elegir(string[] opciones, string defecto)
        {
            foreach (string o in opciones)
                foreach (FontFamily f in FontFamily.Families)
                    if (string.Equals(f.Name, o, StringComparison.OrdinalIgnoreCase)) return f.Name;
            return defecto;
        }

        public static Font Titulo(float sz)
        {
            if (famTitulo == null) famTitulo = Elegir(new string[] { "Old English Text MT", "Blackadder ITC", "Book Antiqua", "Palatino Linotype", "Constantia" }, "Georgia");
            return new Font(famTitulo, sz, famTitulo.StartsWith("Old English") || famTitulo.StartsWith("Blackadder") ? FontStyle.Regular : FontStyle.Bold);
        }

        public static Font Texto(float sz, bool negrita = false)
        {
            if (famTexto == null) famTexto = Elegir(new string[] { "Garamond", "Palatino Linotype", "Book Antiqua", "Constantia" }, "Georgia");
            return new Font(famTexto, sz, negrita ? FontStyle.Bold : FontStyle.Regular);
        }

        // Panel de pergamino con marco de madera y esquinas doradas
        public static void Panel(Graphics g, Rectangle r)
        {
            SmoothingMode sm = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(90, 0, 0, 0)))
                g.FillRectangle(sb, r.X + 5, r.Y + 6, r.Width, r.Height);
            using (LinearGradientBrush lg = new LinearGradientBrush(r, Pergamino, PergaminoOsc, 90f))
                g.FillRectangle(lg, r);
            // manchas del pergamino
            Random rn = new Random(r.Width * 31 + r.Height);
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(18, 90, 50, 10)))
                for (int i = 0; i < 14; i++) g.FillEllipse(sb, r.X + rn.Next(r.Width), r.Y + rn.Next(r.Height), rn.Next(20, 90), rn.Next(14, 50));
            using (Pen p = new Pen(Madera, 7f)) g.DrawRectangle(p, r.X + 2, r.Y + 2, r.Width - 4, r.Height - 4);
            using (Pen p = new Pen(Oro, 2f)) g.DrawRectangle(p, r.X + 8, r.Y + 8, r.Width - 16, r.Height - 16);
            // esquinas
            int[] cx = { r.X + 8, r.Right - 8 }, cy = { r.Y + 8, r.Bottom - 8 };
            foreach (int x in cx)
                foreach (int y in cy)
                {
                    using (SolidBrush sb = new SolidBrush(Oro)) g.FillEllipse(sb, x - 7, y - 7, 14, 14);
                    using (SolidBrush sb = new SolidBrush(Madera)) g.FillEllipse(sb, x - 3, y - 3, 6, 6);
                }
            g.SmoothingMode = sm;
        }

        // Cinta con título
        public static void Cinta(Graphics g, Rectangle r, string txt)
        {
            SmoothingMode sm = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            PointF[] cola1 = { new PointF(r.X - 18, r.Y + 8), new PointF(r.X + 10, r.Y + 8), new PointF(r.X + 10, r.Bottom - 2), new PointF(r.X - 18, r.Bottom - 2), new PointF(r.X - 6, r.Y + r.Height / 2f + 3) };
            PointF[] cola2 = { new PointF(r.Right + 18, r.Y + 8), new PointF(r.Right - 10, r.Y + 8), new PointF(r.Right - 10, r.Bottom - 2), new PointF(r.Right + 18, r.Bottom - 2), new PointF(r.Right + 6, r.Y + r.Height / 2f + 3) };
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(96, 20, 18))) { g.FillPolygon(sb, cola1); g.FillPolygon(sb, cola2); }
            using (LinearGradientBrush lg = new LinearGradientBrush(r, Color.FromArgb(160, 40, 34), Color.FromArgb(90, 16, 16), 90f)) g.FillRectangle(lg, r);
            using (Pen p = new Pen(Oro, 2f)) g.DrawRectangle(p, r);
            using (Font f = Titulo(Math.Max(12f, r.Height * 0.46f)))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(160, 0, 0, 0))) g.DrawString(txt, f, sb, new RectangleF(r.X + 2, r.Y + 2, r.Width, r.Height), sf);
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(250, 232, 170))) g.DrawString(txt, f, sb, r, sf);
            }
            g.SmoothingMode = sm;
        }

        public static void Texto(Graphics g, string s, Font f, Color c, RectangleF r, StringAlignment h = StringAlignment.Near)
        {
            using (StringFormat sf = new StringFormat { Alignment = h, LineAlignment = StringAlignment.Near })
            using (SolidBrush sb = new SolidBrush(c))
                g.DrawString(s, f, sb, r, sf);
        }

        // Mensaje medieval (reemplaza a MessageBox). Devuelve el índice del botón pulsado (-1 = Esc)
        public static int Mensaje(IWin32Window dueno, string titulo, string texto, params string[] botones)
        {
            if (botones == null || botones.Length == 0) botones = new string[] { "Aceptar" };
            using (FrmMensaje f = new FrmMensaje(titulo, texto, botones))
            {
                f.ShowDialog(dueno);
                return f.Resultado;
            }
        }
    }

    internal sealed class BotonMedieval : Control
    {
        private bool hover, pres;
        public BotonMedieval()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            Cursor = Cursors.Hand;
            Size = new Size(170, 42);
        }
        protected override void OnClick(EventArgs e) { Audio.Sfx("click"); base.OnClick(e); }
        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = pres = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { pres = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { pres = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(1, 1, Width - 3, Height - 3);
            Color a = pres ? Color.FromArgb(40, 24, 14) : (hover ? Color.FromArgb(104, 66, 38) : Color.FromArgb(80, 50, 30));
            Color b = pres ? Color.FromArgb(70, 44, 26) : (hover ? Color.FromArgb(60, 36, 20) : Color.FromArgb(46, 28, 18));
            using (LinearGradientBrush lg = new LinearGradientBrush(r, a, b, 90f)) g.FillRectangle(lg, r);
            using (Pen p = new Pen(hover ? Color.FromArgb(255, 220, 110) : Medieval.Oro, hover ? 3f : 2f)) g.DrawRectangle(p, r);
            using (Pen p = new Pen(Color.FromArgb(120, 0, 0, 0), 1f)) g.DrawRectangle(p, r.X + 4, r.Y + 4, r.Width - 8, r.Height - 8);
            using (Font f = Medieval.Texto(Math.Max(11f, Height * 0.30f), true))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(150, 0, 0, 0))) g.DrawString(Text, f, sb, new RectangleF(1, 2, Width, Height), sf);
                using (SolidBrush sb = new SolidBrush(hover ? Color.FromArgb(255, 238, 180) : Color.FromArgb(236, 214, 160))) g.DrawString(Text, f, sb, new RectangleF(0, 0, Width, Height), sf);
            }
        }
    }

    internal sealed class FrmMensaje : Form
    {
        public int Resultado = -1;
        private readonly string titulo, texto;
        private Point arrastre;
        public FrmMensaje(string titulo, string texto, string[] botones)
        {
            this.titulo = titulo; this.texto = texto;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            DoubleBuffered = true;
            KeyPreview = true;
            BackColor = Color.FromArgb(30, 20, 12);
            int bw = 150, gap = 14;
            int ancho = Math.Max(460, botones.Length * (bw + gap) + 60);
            using (Font f = Medieval.Texto(13f))
            using (Bitmap bm = new Bitmap(1, 1))
            using (Graphics g = Graphics.FromImage(bm))
            {
                SizeF sz = g.MeasureString(texto, f, ancho - 90);
                Size = new Size(ancho, (int)sz.Height + 190);
            }
            int x = (Width - (botones.Length * (bw + gap) - gap)) / 2;
            for (int i = 0; i < botones.Length; i++)
            {
                int idx = i;
                BotonMedieval b = new BotonMedieval { Text = botones[i], Size = new Size(bw, 40), Location = new Point(x + i * (bw + gap), Height - 68) };
                b.Click += (s, e) => { Resultado = idx; Close(); };
                Controls.Add(b);
            }
            KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) { Resultado = -1; Close(); } };
            MouseDown += (s, e) => arrastre = e.Location;
            MouseMove += (s, e) => { if (e.Button == MouseButtons.Left) Location = new Point(Left + e.X - arrastre.X, Top + e.Y - arrastre.Y); };
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            Medieval.Panel(g, new Rectangle(0, 0, Width, Height));
            Medieval.Cinta(g, new Rectangle(70, 20, Width - 140, 38), titulo);
            using (Font f = Medieval.Texto(13f))
                Medieval.Texto(g, texto, f, Medieval.Tinta, new RectangleF(45, 76, Width - 90, Height - 150), StringAlignment.Center);
        }
    }
}
