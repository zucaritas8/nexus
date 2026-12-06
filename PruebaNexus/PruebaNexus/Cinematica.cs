using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Windows.Forms;

namespace PruebaNexus
{
    // ==========================================================
    // CORTOMETRAJE (introducción y final). Todo se dibuja por código
    // con los sprites del caballero y del hada. Se puede saltar.
    // ==========================================================
    internal sealed class Cinematica : Control
    {
        public event Action Terminada;

        private readonly bool final;
        private readonly Timer timer = new Timer();
        private readonly System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
        private readonly string[] textos;
        private readonly float[] dur;
        private int esc;
        private float tEsc;
        private double ultimo;
        private float global;
        private bool cerrada;
        private readonly Hoja hHada;
        private Bitmap imgHeroe, imgSilueta;
        private readonly PointF[] estrellas = new PointF[170];
        private readonly float[] estFase = new float[170];
        private readonly Font fTexto, fTitulo, fPeq;
        private Rectangle rSaltar;

        public Cinematica(bool final)
        {
            this.final = final;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.Selectable, true);
            DoubleBuffered = true; BackColor = Color.Black; TabStop = true;
            Arte.Construir();
            using (Bitmap src = new Bitmap(Properties.Resources.CaballeroCinematica))
            {
                float f = 700f / src.Height;
                imgHeroe = new Bitmap((int)(src.Width * f), 700, PixelFormat.Format32bppPArgb);
                using (Graphics gi = Graphics.FromImage(imgHeroe)) { gi.InterpolationMode = InterpolationMode.HighQualityBicubic; gi.DrawImage(src, 0, 0, imgHeroe.Width, imgHeroe.Height); }
                imgSilueta = new Bitmap(imgHeroe.Width, imgHeroe.Height, PixelFormat.Format32bppPArgb);
                ColorMatrix cm = new ColorMatrix(new float[][] { new float[] { 0, 0, 0, 0, 0 }, new float[] { 0, 0, 0, 0, 0 }, new float[] { 0, 0, 0, 0, 0 }, new float[] { 0, 0, 0, 1, 0 }, new float[] { 0.05f, 0.03f, 0.06f, 0, 1 } });
                using (Graphics gs = Graphics.FromImage(imgSilueta))
                using (ImageAttributes ia = new ImageAttributes())
                {
                    ia.SetColorMatrix(cm);
                    gs.DrawImage(imgHeroe, new Rectangle(0, 0, imgHeroe.Width, imgHeroe.Height), 0, 0, imgHeroe.Width, imgHeroe.Height, GraphicsUnit.Pixel, ia);
                }
            }
            hHada = Hoja.Cargar(Properties.Resources.hada, "hada", 0.7f);
            string[] t = final ? Historia.Final : Historia.Intro;
            textos = new string[t.Length];
            for (int i = 0; i < t.Length; i++) textos[i] = t[i].Replace("{n}", Sesion.Nombre);
            dur = final ? new float[] { 8, 7, 11, 10, 9, 10 } : new float[] { 8, 7, 8, 9, 8, 11 };
            Random r = new Random(5);
            for (int i = 0; i < estrellas.Length; i++) { estrellas[i] = new PointF((float)r.NextDouble(), (float)r.NextDouble() * 0.7f); estFase[i] = (float)(r.NextDouble() * 6.28); }
            fTexto = Medieval.Texto(17f); fTitulo = Medieval.Titulo(48f); fPeq = Medieval.Texto(11f, true);
            timer.Interval = 15; timer.Tick += (s, e) => Paso();
            sw.Start(); ultimo = 0; timer.Start();
        }

        private void Paso()
        {
            double ahora = sw.Elapsed.TotalSeconds; float dt = (float)Math.Min(0.05, ahora - ultimo); ultimo = ahora;
            tEsc += dt; global += dt;
            if (tEsc >= dur[esc]) Siguiente();
            Invalidate();
        }

        private void Siguiente()
        {
            esc++; tEsc = 0;
            if (esc >= dur.Length) Terminar();
        }

        private void Terminar()
        {
            if (cerrada) return;
            cerrada = true; timer.Stop();
            if (Terminada != null) Terminada();
        }

        protected override bool IsInputKey(Keys k) { return true; }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) Terminar();
            else if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter) { if (esc < dur.Length) Siguiente(); }
            base.OnKeyDown(e);
        }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (rSaltar.Contains(e.Location)) Terminar(); else if (esc < dur.Length) Siguiente();
            base.OnMouseDown(e);
        }
        protected override void Dispose(bool d)
        {
            if (d) { timer.Stop(); timer.Dispose(); imgHeroe.Dispose(); imgSilueta.Dispose(); hHada.Dispose(); fTexto.Dispose(); fTitulo.Dispose(); fPeq.Dispose(); }
            base.Dispose(d);
        }

        // ---------------------------------------------------------- utilidades de dibujo
        private static float Suave(float a, float b, float t) { float x = Math.Max(0, Math.Min(1, (t - a) / (b - a))); return x * x * (3 - 2 * x); }

        private void Cielo(Graphics g, Color a, Color b)
        {
            using (LinearGradientBrush lg = new LinearGradientBrush(new Rectangle(0, 0, Width, Height), a, b, 90f)) g.FillRectangle(lg, 0, 0, Width, Height);
        }
        private void Estrellas(Graphics g, float alfa)
        {
            using (SolidBrush sb = new SolidBrush(Color.White))
                for (int i = 0; i < estrellas.Length; i++)
                {
                    float k = 0.4f + 0.6f * (float)Math.Sin(global * 1.6f + estFase[i]) * 0.5f + 0.3f;
                    sb.Color = Color.FromArgb((int)(Math.Max(0, Math.Min(1, k * alfa)) * 255), 235, 240, 255);
                    float s = i % 7 == 0 ? 3f : 1.8f;
                    g.FillEllipse(sb, estrellas[i].X * Width, estrellas[i].Y * Height, s, s);
                }
        }
        private void Montes(Graphics g, float yBase, float amp, int seed, Color c)
        {
            Random r = new Random(seed); List<PointF> p = new List<PointF>();
            p.Add(new PointF(-10, Height + 10));
            for (int x = -10; x <= Width + 40; x += 60) p.Add(new PointF(x, yBase - (float)r.NextDouble() * amp));
            p.Add(new PointF(Width + 40, Height + 10));
            using (SolidBrush sb = new SolidBrush(c)) g.FillPolygon(sb, p.ToArray());
        }
        private void Cristal(Graphics g, float cx, float cy, float h, Color c, float brillo)
        {
            Arte.Brillo(g, cx, cy, h * 0.9f, h * 0.9f, c, (int)(150 * brillo));
            float w = h * 0.28f;
            PointF[] izq = { new PointF(cx, cy - h / 2), new PointF(cx - w, cy - h * 0.12f), new PointF(cx - w * 0.7f, cy + h * 0.2f), new PointF(cx, cy + h / 2) };
            PointF[] der = { new PointF(cx, cy - h / 2), new PointF(cx + w, cy - h * 0.12f), new PointF(cx + w * 0.7f, cy + h * 0.2f), new PointF(cx, cy + h / 2) };
            using (SolidBrush sb = new SolidBrush(Arte.Luz(c, -70))) g.FillPolygon(sb, izq);
            using (SolidBrush sb = new SolidBrush(Arte.Luz(c, 30))) g.FillPolygon(sb, der);
            using (Pen p = new Pen(Color.FromArgb(220, 255, 255, 255), 2f)) { g.DrawPolygon(p, izq); g.DrawPolygon(p, der); }
        }
        private void Fragmento(Graphics g, float x, float y, float s, Color c, float rot)
        {
            GraphicsState st = g.Save(); g.TranslateTransform(x, y); g.RotateTransform(rot);
            Arte.Brillo(g, 0, 0, s * 1.6f, s * 1.6f, c, 140);
            PointF[] p = { new PointF(0, -s), new PointF(s * 0.5f, -s * 0.1f), new PointF(s * 0.25f, s), new PointF(-s * 0.4f, s * 0.6f), new PointF(-s * 0.55f, -s * 0.2f) };
            using (LinearGradientBrush lg = new LinearGradientBrush(new PointF(-s, -s), new PointF(s, s), Arte.Luz(c, 70), Arte.Luz(c, -70))) g.FillPolygon(lg, p);
            using (Pen pen = new Pen(Color.FromArgb(220, 255, 255, 255), 1.6f)) g.DrawPolygon(pen, p);
            g.Restore(st);
        }
        private static readonly Color[] colReinos = { Color.FromArgb(90, 240, 150), Color.FromArgb(190, 200, 70), Color.FromArgb(80, 200, 255), Color.FromArgb(255, 110, 50) };

        // El caballero de las cinemáticas: la ilustración completa (azul y oro). pies = línea del suelo.
        private void Heroe(Graphics g, float x, float pies, float alto, float bob, bool silueta)
        {
            Bitmap b = silueta ? imgSilueta : imgHeroe;
            float w = b.Width * alto / b.Height;
            g.DrawImage(b, new RectangleF(x - w / 2f, pies - alto - bob, w, alto));
        }

        // centro de la cabeza dentro de la ilustración (para colocar el casco)
        private PointF CabezaHeroe(float x, float pies, float alto, float bob)
        {
            float w = imgHeroe.Width * alto / imgHeroe.Height;
            return new PointF(x - w / 2f + w * 0.48f, pies - alto - bob + alto * 0.082f);
        }

        private void Casco(Graphics g, float cx, float cy, float s, float p)
        {
            // p: 0 = puesto, 1 = ya retirado (sale hacia arriba y cae de lado)
            if (p >= 1f) return;
            float up = Suave(0f, 0.5f, p) * s * 1.1f, caida = Suave(0.5f, 1f, p);
            float x = cx + caida * s * 1.3f, y = cy - up + caida * s * 2.2f; float rot = caida * 70f;
            int a = (int)(255 * (1f - Suave(0.8f, 1f, p)));
            GraphicsState st = g.Save(); g.TranslateTransform(x, y); g.RotateTransform(rot);
            RectangleF dome = new RectangleF(-s * 0.62f, -s * 0.7f, s * 1.24f, s * 1.3f);
            using (LinearGradientBrush lg = new LinearGradientBrush(dome, Color.FromArgb(a, 190, 200, 225), Color.FromArgb(a, 50, 60, 95), 0f)) g.FillEllipse(lg, dome);
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(a, 24, 28, 50))) g.FillRectangle(sb, -s * 0.5f, -s * 0.12f, s, s * 0.18f);
            using (Pen pen = new Pen(Color.FromArgb(a, 214, 172, 72), 2.2f)) { g.DrawEllipse(pen, dome); g.DrawLine(pen, 0, -s * 0.7f, 0, -s * 0.12f); }
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(a, 40, 70, 180))) g.FillPolygon(sb, new PointF[] { new PointF(0, -s * 0.7f), new PointF(s * 0.5f, -s * 1.1f), new PointF(s * 0.35f, -s * 0.5f) });
            g.Restore(st);
        }

        // ---------------------------------------------------------- escenas
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias; g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.InterpolationMode = InterpolationMode.Bilinear;
            if (esc >= dur.Length) { g.Clear(Color.Black); return; }
            float p = tEsc / dur[esc];
            if (final) EscenaFinal(g, esc, p); else EscenaIntro(g, esc, p);

            // fundido entre escenas
            float fade = Math.Max(1f - Suave(0f, 0.06f, p), Suave(0.94f, 1f, p));
            if (fade > 0.01f) using (SolidBrush sb = new SolidBrush(Color.FromArgb((int)(255 * fade), 0, 0, 0))) g.FillRectangle(sb, 0, 0, Width, Height);

            // barras de cine + texto
            int barra = Height / 9;
            g.FillRectangle(Brushes.Black, 0, 0, Width, barra); g.FillRectangle(Brushes.Black, 0, Height - barra * 2 + 8, Width, barra * 2 - 8);
            string t = textos[esc]; int n = Math.Min(t.Length, (int)(Math.Max(0, tEsc - 0.8f) * 30f));
            Rectangle rt = new Rectangle(Width / 2 - Math.Min(Width - 80, 900) / 2, Height - barra * 2 + 20, Math.Min(Width - 80, 900), barra * 2 - 30);
            Medieval.Texto(g, t.Substring(0, n), fTexto, Color.FromArgb(246, 232, 190), rt, StringAlignment.Center);
            rSaltar = new Rectangle(Width - 150, Height - 40, 134, 28);
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(150, 0, 0, 0))) g.FillRectangle(sb, rSaltar);
            using (Pen pn = new Pen(Medieval.Oro, 1.5f)) g.DrawRectangle(pn, rSaltar);
            Medieval.Texto(g, "Saltar  ›››", fPeq, Color.FromArgb(240, 220, 160), new RectangleF(rSaltar.X, rSaltar.Y + 5, rSaltar.Width, 20), StringAlignment.Center);
            Medieval.Texto(g, "Clic / Espacio: siguiente   ·   Esc: saltar todo", fPeq, Color.FromArgb(150, 220, 200, 150), new RectangleF(16, Height - 34, 520, 20));
        }

        private void EscenaIntro(Graphics g, int s, float p)
        {
            float cx = Width / 2f, cyCristal = Height * 0.34f;
            switch (s)
            {
                case 0: case 1:
                    Cielo(g, Color.FromArgb(6, 8, 30), Color.FromArgb(34, 30, 80)); Estrellas(g, 1f);
                    Montes(g, Height * 0.80f, 140, 3, Color.FromArgb(14, 16, 40)); Montes(g, Height * 0.88f, 90, 8, Color.FromArgb(8, 10, 26));
                    float pulso = 0.75f + 0.25f * (float)Math.Sin(global * 2.2f);
                    Cristal(g, cx, cyCristal + (float)Math.Sin(global) * 8, Height * 0.34f, Color.FromArgb(120, 210, 255), pulso + (s == 1 ? 0.3f : 0f));
                    if (s == 1)
                        for (int i = 0; i < 4; i++)
                        {
                            double a = global * 0.9 + i * Math.PI / 2;
                            Fragmento(g, cx + (float)Math.Cos(a) * Height * 0.34f, cyCristal + (float)Math.Sin(a) * Height * 0.12f, 9, colReinos[i], (float)(a * 57));
                        }
                    break;
                case 2:
                    Cielo(g, Color.FromArgb(14, 4, 20), Color.FromArgb(60, 10, 40)); Estrellas(g, 0.5f);
                    Montes(g, Height * 0.82f, 130, 3, Color.FromArgb(10, 6, 20));
                    float boom = Suave(0.45f, 0.62f, p);
                    if (boom < 1f)
                    {
                        Cristal(g, cx, cyCristal, Height * 0.34f * (1f + 0.05f * (float)Math.Sin(global * 30)), Color.FromArgb(255, 120, 150), 1.2f);
                        using (Pen pen = new Pen(Color.White, 2f)) for (int i = 0; i < 4; i++) g.DrawLine(pen, cx + i * 6 - 10, cyCristal - 40 + i * 20, cx + i * 9 - 18, cyCristal + 40 + i * 14);
                    }
                    if (boom > 0f)
                    {
                        float fl = 1f - Suave(0.62f, 0.8f, p);
                        using (SolidBrush sb = new SolidBrush(Color.FromArgb((int)(255 * fl * Math.Min(1, boom * 2)), 255, 255, 255))) g.FillRectangle(sb, 0, 0, Width, Height);
                        float[] dx = { -1.0f, -0.35f, 0.35f, 1.0f }, dy = { 0.9f, 1.4f, 1.3f, 0.8f };
                        float k = Suave(0.5f, 1f, p);
                        for (int i = 0; i < 4; i++) Fragmento(g, cx + dx[i] * Width * 0.42f * k, cyCristal + dy[i] * Height * 0.55f * k - Height * 0.1f * (1 - k), 12 + 8 * (1 - k), colReinos[i], k * 400 + i * 40);
                    }
                    break;
                case 3:
                    Cielo(g, Color.FromArgb(8, 8, 24), Color.FromArgb(24, 18, 40)); Estrellas(g, 0.4f);
                    int pw = Width / 4;
                    for (int i = 0; i < 4; i++)
                    {
                        float ap = Suave(i * 0.14f, i * 0.14f + 0.2f, p);
                        Rectangle pr = new Rectangle(i * pw + 6, (int)(Height * 0.2f), pw - 12, (int)(Height * 0.52f));
                        GraphicsState st = g.Save(); g.SetClip(pr);
                        Color[] c1 = { Color.FromArgb(10, 40, 28), Color.FromArgb(28, 34, 16), Color.FromArgb(8, 28, 60), Color.FromArgb(60, 12, 6) };
                        Color[] c2 = { Color.FromArgb(30, 100, 60), Color.FromArgb(70, 80, 30), Color.FromArgb(30, 90, 150), Color.FromArgb(190, 60, 20) };
                        using (LinearGradientBrush lg = new LinearGradientBrush(pr, c1[i], c2[i], 90f)) g.FillRectangle(lg, pr);
                        Arte.Brillo(g, pr.X + pr.Width / 2, pr.Bottom - pr.Height * 0.35f, pr.Width * 0.7f, pr.Height * 0.5f, colReinos[i], (int)(110 * ap));
                        int[] ids = { Arte.ARB_ROBLE, Arte.ARB_SECO, Arte.CRIS_GRANDE, Arte.ROCA_G };
                        Bitmap sp = Arte.S[ids[i]]; float sc = pr.Height * 0.55f / sp.Height;
                        g.DrawImage(sp, pr.X + pr.Width / 2 - sp.Width * sc / 2, pr.Bottom - sp.Height * sc - 8, sp.Width * sc, sp.Height * sc);
                        Fragmento(g, pr.X + pr.Width / 2, pr.Y + pr.Height * 0.25f + (1 - ap) * -80, 13, colReinos[i], global * 40);
                        g.Restore(st);
                        using (Pen pen = new Pen(Medieval.Oro, 3f)) g.DrawRectangle(pen, pr);
                    }
                    break;
                case 4:
                    Cielo(g, Color.FromArgb(40, 20, 50), Color.FromArgb(220, 120, 70));
                    using (SolidBrush sb = new SolidBrush(Color.FromArgb(255, 230, 160))) g.FillEllipse(sb, Width * 0.7f, Height * 0.45f, 70, 70);
                    Montes(g, Height * 0.72f, 120, 11, Color.FromArgb(44, 26, 50)); Montes(g, Height * 0.84f, 70, 4, Color.FromArgb(18, 12, 26));
                    float kx = Width * (0.15f + 0.4f * Suave(0f, 0.8f, p));
                    float altoK = Height * 0.52f, pisoK = Height * 0.86f;
                    float bobK = p < 0.8f ? Math.Abs((float)Math.Sin(global * 7f)) * 7f : 0f;
                    Heroe(g, kx, pisoK, altoK, bobK, false);
                    PointF hc0 = CabezaHeroe(kx, pisoK, altoK, bobK);
                    Casco(g, hc0.X, hc0.Y, altoK * 0.105f, 0f);
                    break;
                default:
                    Cielo(g, Color.FromArgb(12, 14, 40), Color.FromArgb(70, 60, 110)); Estrellas(g, 0.9f);
                    Montes(g, Height * 0.86f, 70, 21, Color.FromArgb(14, 14, 34));
                    Arte.Brillo(g, cx, Height * 0.5f, Width * 0.35f, Height * 0.4f, Color.FromArgb(90, 160, 255), (int)(70 * Suave(0.6f, 1f, p)));
                    float altoF = Height * 0.66f, pisoF = Height * 0.92f;
                    Heroe(g, cx, pisoF, altoF, 0f, false);
                    PointF hc1 = CabezaHeroe(cx, pisoF, altoF, 0f);
                    Casco(g, hc1.X, hc1.Y, altoF * 0.105f, Suave(0.25f, 0.6f, p));
                    float tt = Suave(0.72f, 0.95f, p);
                    if (tt > 0) using (Font ft = Medieval.Titulo(Math.Max(36f, Height * 0.1f)))
                        using (SolidBrush sb = new SolidBrush(Color.FromArgb((int)(255 * tt), 248, 226, 150)))
                        using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center })
                        { g.DrawString("N E X U S", ft, sb, new RectangleF(0, Height * 0.14f, Width, Height * 0.2f), sf); }
                    break;
            }
        }

        private void EscenaFinal(Graphics g, int s, float p)
        {
            float cx = Width / 2f, gy = Height * 0.82f;
            switch (s)
            {
                case 0: case 1:
                    Cielo(g, Color.FromArgb(40, 8, 6), Color.FromArgb(150, 50, 20));
                    Montes(g, Height * 0.78f, 120, 31, Color.FromArgb(30, 8, 6)); Montes(g, Height * 0.88f, 60, 32, Color.FromArgb(14, 4, 4));
                    Heroe(g, cx, gy + 14, Height * 0.5f, (float)Math.Sin(global * 2f) * 2f, false);
                    float k = s == 0 ? 0f : Suave(0f, 0.6f, p);
                    for (int i = 0; i < 4; i++)
                    {
                        double a = global * (0.8 + k * 3) + i * Math.PI / 2; float rad = Height * 0.22f * (1 - k * 0.95f);
                        Fragmento(g, cx + (float)Math.Cos(a) * rad * 1.6f, gy - Height * 0.34f + (float)Math.Sin(a) * rad * 0.5f, 11, colReinos[i], (float)(a * 60));
                    }
                    if (s == 1)
                    {
                        Cristal(g, cx, gy - Height * 0.34f, Height * 0.26f * Suave(0.5f, 0.8f, p), Color.FromArgb(150, 230, 255), 1.4f);
                        float fl = Suave(0.55f, 0.65f, p) * (1f - Suave(0.7f, 1f, p));
                        using (SolidBrush sb = new SolidBrush(Color.FromArgb((int)(255 * fl), 255, 255, 255))) g.FillRectangle(sb, 0, 0, Width, Height);
                        if (p > 0.6f) using (Pen pen = new Pen(Color.FromArgb((int)(180 * Suave(0.6f, 0.8f, p)), 200, 240, 255), 4f))
                            for (int i = 0; i < 4; i++) g.DrawLine(pen, cx, gy - Height * 0.34f, (i < 2 ? 0 : Width) + (i % 2) * (i < 2 ? 1 : -1) * Width * 0.2f, i % 2 == 0 ? 0 : Height * 0.5f);
                    }
                    break;
                case 2:
                    Cielo(g, Color.FromArgb(10, 10, 30), Color.FromArgb(40, 40, 80));
                    int pw = Width / 4; float vivo = Suave(0.25f, 0.65f, p);
                    for (int i = 0; i < 4; i++)
                    {
                        Rectangle pr = new Rectangle(i * pw + 6, (int)(Height * 0.2f), pw - 12, (int)(Height * 0.52f));
                        GraphicsState st = g.Save(); g.SetClip(pr);
                        Color[] mal = { Color.FromArgb(14, 30, 22), Color.FromArgb(30, 30, 20), Color.FromArgb(14, 20, 40), Color.FromArgb(70, 14, 8) };
                        Color[] bien = { Color.FromArgb(120, 220, 130), Color.FromArgb(120, 200, 150), Color.FromArgb(100, 200, 255), Color.FromArgb(255, 210, 120) };
                        using (LinearGradientBrush lg = new LinearGradientBrush(pr, Arte.Mez(mal[i], bien[i], vivo * 0.6f), Arte.Mez(Color.FromArgb(10, 10, 20), bien[i], vivo), 90f)) g.FillRectangle(lg, pr);
                        int[] ids = { Arte.ARB_DORADO, Arte.ARB_AZUL, Arte.CRIS_GRANDE, Arte.ROCA_G };
                        Bitmap sp = Arte.S[ids[i]]; float sc = pr.Height * 0.55f / sp.Height;
                        g.DrawImage(sp, pr.X + pr.Width / 2 - sp.Width * sc / 2, pr.Bottom - sp.Height * sc - 8, sp.Width * sc, sp.Height * sc);
                        Arte.Brillo(g, pr.X + pr.Width / 2, pr.Y + pr.Height * 0.4f, pr.Width * 0.6f, pr.Height * 0.4f, colReinos[i], (int)(130 * vivo));
                        g.Restore(st);
                        using (Pen pen = new Pen(Medieval.Oro, 3f)) g.DrawRectangle(pen, pr);
                    }
                    break;
                case 3:
                    Cielo(g, Color.FromArgb(60, 70, 130), Color.FromArgb(240, 170, 120)); Estrellas(g, 0.3f);
                    Montes(g, Height * 0.74f, 110, 41, Color.FromArgb(60, 56, 100)); Montes(g, Height * 0.86f, 60, 42, Color.FromArgb(30, 34, 60));
                    bool saluda = p > 0.55f;
                    Heroe(g, cx - 40, gy + 14, Height * 0.5f, saluda ? Math.Abs((float)Math.Sin(global * 6f)) * 8f : 0f, false);
                    float hx = Math.Min(cx + 60, cx + 420 - 420 * Suave(0f, 0.6f, p)); float hy = gy - Height * 0.26f + (float)Math.Sin(global * 3) * 8;
                    Bitmap hb = hHada.Get(hx < cx + 61 ? 0 : 3, ((int)(global * 8)) % 4, false);
                    Arte.Brillo(g, hx, hy, 60, 60, Color.FromArgb(120, 200, 255), 100);
                    g.DrawImage(hb, hx - hb.Width / 2f, hy - hb.Height / 2f);
                    break;
                case 4:
                    Cielo(g, Color.FromArgb(255, 150, 90), Color.FromArgb(255, 226, 150));
                    float sol = Height * 0.62f - Height * 0.14f * Suave(0f, 1f, p);
                    Arte.Brillo(g, cx, sol, Width * 0.5f, Height * 0.6f, Color.FromArgb(255, 230, 150), 150);
                    using (SolidBrush sb = new SolidBrush(Color.FromArgb(255, 252, 210))) g.FillEllipse(sb, cx - 70, sol - 70, 140, 140);
                    Montes(g, Height * 0.74f, 90, 51, Color.FromArgb(70, 50, 70)); Montes(g, Height * 0.86f, 40, 52, Color.FromArgb(20, 16, 30));
                    float ky = Height * 0.88f - p * Height * 0.12f; float esc2 = 1f - p * 0.45f;
                    Heroe(g, cx, ky, Height * 0.5f * esc2, Math.Abs((float)Math.Sin(global * 6f)) * 5f * esc2, true);
                    break;
                default:
                    Cielo(g, Color.FromArgb(4, 6, 22), Color.FromArgb(26, 24, 70)); Estrellas(g, 1f);
                    float a2 = Suave(0.1f, 0.4f, p);
                    using (Font ft = Medieval.Titulo(Math.Max(48f, Height * 0.14f)))
                    using (SolidBrush sb = new SolidBrush(Color.FromArgb((int)(255 * a2), 248, 226, 150)))
                    using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center })
                        g.DrawString("F I N", ft, sb, new RectangleF(0, Height * 0.2f, Width, Height * 0.25f), sf);
                    float a3 = Suave(0.45f, 0.7f, p);
                    using (Font ft = Medieval.Texto(20f))
                    using (SolidBrush sb = new SolidBrush(Color.FromArgb((int)(255 * a3), 230, 216, 180)))
                    using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center })
                        g.DrawString("Gracias por jugar, " + Sesion.Nombre + ".\nLos cuatro fragmentos del Nexus han sido reunidos.", ft, sb, new RectangleF(0, Height * 0.5f, Width, 120), sf);
                    for (int i = 0; i < 4; i++) Fragmento(g, cx + (i - 1.5f) * 70, Height * 0.68f + (float)Math.Sin(global * 2 + i) * 6, 11, colReinos[i], global * 30);
                    break;
            }
        }
    }
}
