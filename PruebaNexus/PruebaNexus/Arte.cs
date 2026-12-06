using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace PruebaNexus
{
    // ==========================================================
    // TALLER DE ARTE: todos los objetos del mundo se dibujan por código
    // (árboles, rocas, cristales, monolitos, portales, efectos...).
    // No usa ninguna imagen: se genera UNA vez al abrir el nivel.
    // ==========================================================
    internal static partial class Arte
    {
        // ---- IDs de los objetos del mundo (S[id]) ----
        public const int ARB_ROBLE = 0, ARB_AZUL = 1, ARB_PINO = 2, ARB_SAUCE = 3, ARB_SECO = 4, ARB_DORADO = 5,
            ARBUSTO = 6, ARBUSTO_FLOR = 7, HELECHO = 8, ROCA_G = 9, ROCA_M = 10, ROCAS = 11,
            CRIS_CIAN = 12, CRIS_VIO = 13, CRIS_GRANDE = 14, SETAS_A = 15, SETAS_R = 16,
            MONOLITO = 17, MONOLITO_B = 18, PILAR = 19, ARCO = 20, MURO = 21, BRASERO = 22, ESTANDARTE = 23,
            TRONCO = 24, TOCON = 25, LINTERNA = 26, TIENDA = 27, CAJAS = 28, FOGATA = 29,
            JUNCOS = 30, NENUFAR = 31, FLORES_CIAN = 32, FLORES_ROSA = 33, FLORES_ORO = 34, HIERBA = 35,
            ORBE = 36, PIEDRA_PLANA = 37, RUNA_SUELO = 38, CAMPANILLAS = 39;
        public const int TOTAL = 58;

        public static Bitmap[] S;
        private static bool listo;

        // objetos que se pintan "planos" sobre el suelo (centrados) en vez de con los pies en el punto
        public static bool EsPlano(int id)
        {
            return id == NENUFAR || id == FLORES_CIAN || id == FLORES_ROSA || id == FLORES_ORO ||
                   id == HIERBA || id == PIEDRA_PLANA || id == RUNA_SUELO || id == TELARANA || id == CENIZA;
        }

        public static void Construir()
        {
            if (listo) return;
            S = new Bitmap[TOTAL];
            S[ARB_ROBLE] = Arbol(0, 11);
            S[ARB_AZUL] = Arbol(1, 12);
            S[ARB_PINO] = Arbol(2, 13);
            S[ARB_SAUCE] = Arbol(3, 14);
            S[ARB_SECO] = Arbol(4, 15);
            S[ARB_DORADO] = Arbol(5, 16);
            S[ARBUSTO] = Arbusto(false, 21);
            S[ARBUSTO_FLOR] = Arbusto(true, 22);
            S[HELECHO] = Helecho(23);
            S[ROCA_G] = Roca(150, 110, 31, true);
            S[ROCA_M] = Roca(90, 66, 32, true);
            S[ROCAS] = Roca(120, 60, 33, false);
            S[CRIS_CIAN] = Cristal(Color.FromArgb(70, 225, 255), 120, 170, 4, 41);
            S[CRIS_VIO] = Cristal(Color.FromArgb(170, 110, 255), 120, 170, 4, 42);
            S[CRIS_GRANDE] = Cristal(Color.FromArgb(90, 150, 255), 190, 290, 6, 43);
            S[SETAS_A] = Setas(Color.FromArgb(70, 230, 255), 51);
            S[SETAS_R] = Setas(Color.FromArgb(255, 110, 210), 52);
            S[MONOLITO] = Monolito(false, 61);
            S[MONOLITO_B] = Monolito(true, 62);
            S[PILAR] = Pilar(63);
            S[ARCO] = Arco();
            S[MURO] = Muro(64);
            S[BRASERO] = Brasero();
            S[ESTANDARTE] = Estandarte();
            S[TRONCO] = Tronco(65);
            S[TOCON] = Tocon(66);
            S[LINTERNA] = Linterna();
            S[TIENDA] = Tienda();
            S[CAJAS] = Cajas();
            S[FOGATA] = Fogata();
            S[JUNCOS] = Juncos(67);
            S[NENUFAR] = Nenufar(68);
            S[FLORES_CIAN] = Flores(Color.FromArgb(120, 235, 255), 71);
            S[FLORES_ROSA] = Flores(Color.FromArgb(255, 140, 215), 72);
            S[FLORES_ORO] = Flores(Color.FromArgb(255, 220, 110), 73);
            S[HIERBA] = Hierba(74);
            S[ORBE] = OrbeFlotante();
            S[PIEDRA_PLANA] = PiedraPlana(75);
            S[RUNA_SUELO] = RunaSuelo(76);
            S[CAMPANILLAS] = Flores(Color.FromArgb(170, 150, 255), 77);
            ConstruirTemas();
            ConstruirFx();
            listo = true;
        }

        // ---------------------------------------------------------- utilidades
        private static Bitmap Lienzo(int w, int h) { return new Bitmap(w, h, PixelFormat.Format32bppPArgb); }

        private static Graphics Pincel(Bitmap b)
        {
            Graphics g = Graphics.FromImage(b);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            return g;
        }

        private static int Cl(int v) { return v < 0 ? 0 : (v > 255 ? 255 : v); }
        public static Color Luz(Color c, int d) { return Color.FromArgb(c.A, Cl(c.R + d), Cl(c.G + d), Cl(c.B + d)); }
        public static Color Alfa(Color c, int a) { return Color.FromArgb(Cl(a), c.R, c.G, c.B); }
        public static Color Mez(Color a, Color b, float t)
        {
            return Color.FromArgb(Cl((int)(a.A + (b.A - a.A) * t)), Cl((int)(a.R + (b.R - a.R) * t)),
                                  Cl((int)(a.G + (b.G - a.G) * t)), Cl((int)(a.B + (b.B - a.B) * t)));
        }

        // resplandor suave
        public static void Brillo(Graphics g, float cx, float cy, float rx, float ry, Color c, int alfa)
        {
            if (rx < 1f || ry < 1f || alfa <= 0) return;   // un trazado de tamaño 0 hace que GDI+ lance OutOfMemoryException
            using (GraphicsPath gp = new GraphicsPath())
            {
                gp.AddEllipse(cx - rx, cy - ry, rx * 2, ry * 2);
                using (PathGradientBrush pg = new PathGradientBrush(gp))
                {
                    pg.CenterColor = Color.FromArgb(Cl(alfa), c);
                    pg.SurroundColors = new Color[] { Color.FromArgb(0, c) };
                    g.FillPath(pg, gp);
                }
            }
        }

        // esfera/mancha con volumen (luz arriba-izquierda)
        public static void Blob(Graphics g, float cx, float cy, float rx, float ry, Color baseC, Color luz)
        {
            if (rx < 0.5f || ry < 0.5f) return;
            using (GraphicsPath gp = new GraphicsPath())
            {
                gp.AddEllipse(cx - rx, cy - ry, rx * 2, ry * 2);
                using (PathGradientBrush pg = new PathGradientBrush(gp))
                {
                    pg.CenterPoint = new PointF(cx - rx * 0.3f, cy - ry * 0.35f);
                    pg.CenterColor = luz;
                    pg.SurroundColors = new Color[] { baseC };
                    g.FillPath(pg, gp);
                }
            }
        }

        private static void Sombra(Graphics g, float cx, float cy, float rx, float ry, int a)
        {
            using (SolidBrush b = new SolidBrush(Color.FromArgb(a, 2, 6, 18)))
                g.FillEllipse(b, cx - rx, cy - ry, rx * 2, ry * 2);
        }

        private static void Poligono(Graphics g, PointF[] pts, Color a, Color b, float x0, float x1)
        {
            using (LinearGradientBrush lg = new LinearGradientBrush(new PointF(x0, 0), new PointF(x1, 0), a, b))
                g.FillPolygon(lg, pts);
        }

        private static void Runa(Graphics g, float cx, float cy, float s, Color c, Random r)
        {
            Brillo(g, cx, cy, s * 1.8f, s * 1.8f, c, 80);
            using (Pen p = new Pen(c, Math.Max(1.6f, s * 0.14f)))
            {
                p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                g.DrawLine(p, cx, cy - s, cx, cy + s);
                int n = r.Next(2, 4);
                for (int i = 0; i < n; i++)
                {
                    float y = cy - s + (i + 1) * s * 2f / (n + 1);
                    int dir = r.Next(2) == 0 ? -1 : 1;
                    g.DrawLine(p, cx, y, cx + dir * s * 0.8f, y - s * 0.5f);
                }
                if (r.Next(2) == 0) g.DrawEllipse(p, cx - s * 0.5f, cy - s * 0.3f, s, s * 0.6f);
            }
        }

        // ---------------------------------------------------------- árboles
        private static void Copa(Graphics g, Random r, float cx, float cy, float rad, int n, Color osc, Color med, Color luz)
        {
            for (int cap = 0; cap < 3; cap++)
            {
                Color c = cap == 0 ? osc : (cap == 1 ? med : luz);
                float esc = cap == 0 ? 1f : (cap == 1 ? 0.85f : 0.62f);
                for (int i = 0; i < n; i++)
                {
                    double a = r.NextDouble() * Math.PI * 2;
                    double d = Math.Sqrt(r.NextDouble()) * rad * esc;
                    float bx = cx + (float)Math.Cos(a) * (float)d * 1.1f;
                    float by = cy + (float)Math.Sin(a) * (float)d * 0.85f - cap * rad * 0.07f;
                    float br = rad * (0.26f + (float)r.NextDouble() * 0.14f);
                    Blob(g, bx, by, br, br * 0.84f, c, Luz(c, 38));
                }
            }
        }

        private static void Tronco(Graphics g, float cx, float by, float alto, float ancho, Color osc, Color cla, Random r)
        {
            PointF[] t =
            {
                new PointF(cx - ancho * 1.5f, by), new PointF(cx - ancho * 0.75f, by - alto * 0.18f),
                new PointF(cx - ancho * 0.55f, by - alto), new PointF(cx + ancho * 0.55f, by - alto),
                new PointF(cx + ancho * 0.75f, by - alto * 0.18f), new PointF(cx + ancho * 1.5f, by)
            };
            Poligono(g, t, osc, cla, cx - ancho * 1.5f, cx + ancho * 1.5f);
            using (Pen p = new Pen(Color.FromArgb(70, 5, 8, 20), 2f))
                for (int i = 0; i < 5; i++)
                {
                    float x = cx + (i - 2) * ancho * 0.45f;
                    g.DrawLine(p, x, by - 6, x + r.Next(-4, 5), by - alto * (0.5f + (float)r.NextDouble() * 0.5f));
                }
            // musgo en la base
            for (int i = 0; i < 4; i++)
                Blob(g, cx + (i - 1.5f) * ancho * 0.7f, by - 6, ancho * 0.5f, ancho * 0.22f, Color.FromArgb(26, 90, 70), Color.FromArgb(90, 190, 120));
        }

        private static Bitmap Arbol(int tipo, int seed)
        {
            int w = 340, h = 430;
            if (tipo == 2) { w = 260; h = 450; }
            Bitmap b = Lienzo(w, h);
            Random r = new Random(seed);
            float cx = w / 2f, by = h - 16;
            using (Graphics g = Pincel(b))
            {
                Sombra(g, cx, by, 100, 20, 80);
                Color trO = Color.FromArgb(34, 26, 46), trC = Color.FromArgb(104, 80, 92);
                if (tipo == 1) { trO = Color.FromArgb(26, 28, 56); trC = Color.FromArgb(82, 90, 140); }

                if (tipo == 0 || tipo == 1 || tipo == 5)
                {
                    Color osc, med, luz, pun;
                    if (tipo == 0) { osc = Color.FromArgb(14, 56, 62); med = Color.FromArgb(30, 112, 96); luz = Color.FromArgb(120, 230, 170); pun = Color.FromArgb(200, 255, 220); }
                    else if (tipo == 1) { osc = Color.FromArgb(26, 34, 96); med = Color.FromArgb(56, 84, 190); luz = Color.FromArgb(150, 200, 255); pun = Color.FromArgb(230, 245, 255); }
                    else { osc = Color.FromArgb(92, 56, 14); med = Color.FromArgb(188, 128, 36); luz = Color.FromArgb(255, 226, 120); pun = Color.FromArgb(255, 250, 200); }
                    Tronco(g, cx, by, 190, 17, trO, trC, r);
                    Copa(g, r, cx, by - 250, 118, 16, osc, med, luz);
                    Copa(g, r, cx - 88, by - 198, 78, 9, osc, med, luz);
                    Copa(g, r, cx + 88, by - 204, 78, 9, osc, med, luz);
                    Copa(g, r, cx, by - 330, 82, 9, osc, med, luz);
                    using (SolidBrush sb = new SolidBrush(Color.FromArgb(210, pun)))
                        for (int i = 0; i < 34; i++)
                        {
                            float x = cx + r.Next(-130, 130), y = by - 250 + r.Next(-150, 80);
                            g.FillEllipse(sb, x, y, 3.5f, 3.5f);
                        }
                    if (tipo == 1)
                        using (SolidBrush sb = new SolidBrush(Color.FromArgb(230, 255, 160, 230)))
                            for (int i = 0; i < 18; i++) g.FillEllipse(sb, cx + r.Next(-120, 120), by - 250 + r.Next(-140, 70), 6, 6);
                }
                else if (tipo == 2)
                {
                    Tronco(g, cx, by, 120, 14, trO, trC, r);
                    for (int i = 0; i < 6; i++)
                    {
                        float yb = by - 60 - i * 58, hw = 104 - i * 15, alto = 96;
                        PointF[] cap =
                        {
                            new PointF(cx, yb - alto), new PointF(cx + hw * 0.45f, yb - alto * 0.45f), new PointF(cx + hw, yb),
                            new PointF(cx + hw * 0.5f, yb + 10), new PointF(cx, yb + 2), new PointF(cx - hw * 0.5f, yb + 10), new PointF(cx - hw, yb),
                            new PointF(cx - hw * 0.45f, yb - alto * 0.45f)
                        };
                        Poligono(g, cap, Color.FromArgb(34 + i * 6, 112 + i * 10, 112 + i * 8), Color.FromArgb(8, 40, 56), cx - hw, cx + hw);
                        using (Pen p = new Pen(Color.FromArgb(150, 150, 255, 220), 2f))
                            g.DrawLine(p, cx, yb - alto + 4, cx - hw * 0.8f, yb - 2);
                        Brillo(g, cx, yb - alto * 0.6f, 20, 20, Color.FromArgb(120, 255, 230), 40);
                    }
                    using (SolidBrush sb = new SolidBrush(Color.FromArgb(230, 190, 255, 240)))
                        for (int i = 0; i < 16; i++) g.FillEllipse(sb, cx + r.Next(-70, 70), by - 80 - r.Next(0, 330), 3.5f, 3.5f);
                }
                else if (tipo == 3)
                {
                    Color osc = Color.FromArgb(70, 40, 110), med = Color.FromArgb(140, 90, 200), luz = Color.FromArgb(230, 190, 255);
                    Tronco(g, cx, by, 170, 18, trO, trC, r);
                    Copa(g, r, cx, by - 230, 125, 15, osc, med, luz);
                    for (int i = 0; i < 46; i++)
                    {
                        float x = cx + r.Next(-135, 135);
                        float y0 = by - 215 + (float)Math.Abs(x - cx) * 0.18f + r.Next(0, 20);
                        float len = r.Next(60, 170);
                        using (Pen p = new Pen(Color.FromArgb(120 + r.Next(100), 200 + r.Next(55), 150 + r.Next(80), 255), 2.4f))
                        {
                            p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                            g.DrawCurve(p, new PointF[] { new PointF(x, y0), new PointF(x + r.Next(-8, 9), y0 + len * 0.5f), new PointF(x + r.Next(-12, 13), y0 + len) });
                        }
                        if (i % 4 == 0) Brillo(g, x, y0 + len, 8, 8, Color.FromArgb(255, 170, 240), 130);
                    }
                }
                else
                {
                    Color rama = Color.FromArgb(46, 36, 58), ramaC = Color.FromArgb(96, 78, 110);
                    Tronco(g, cx, by, 210, 14, rama, ramaC, r);
                    for (int i = 0; i < 9; i++)
                    {
                        float x0 = cx + r.Next(-8, 9), y0 = by - 120 - r.Next(0, 110);
                        float dir = (i % 2 == 0 ? -1 : 1);
                        float x1 = x0 + dir * r.Next(50, 130), y1 = y0 - r.Next(40, 120);
                        using (Pen p = new Pen(rama, 11f - i * 0.6f))
                        {
                            p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                            g.DrawCurve(p, new PointF[] { new PointF(x0, y0), new PointF((x0 + x1) / 2 + dir * 14, (y0 + y1) / 2 + 12), new PointF(x1, y1) });
                        }
                        Blob(g, x1, y1, 22, 18, Color.FromArgb(24, 90, 84), Color.FromArgb(110, 220, 180));
                    }
                    for (int i = 0; i < 5; i++) Runa(g, cx + r.Next(-6, 7), by - 40 - i * 36, 9, Color.FromArgb(110, 240, 255), r);
                }
            }
            return b;
        }

        // ---------------------------------------------------------- vegetación baja
        private static Bitmap Arbusto(bool flor, int seed)
        {
            Bitmap b = Lienzo(120, 90);
            Random r = new Random(seed);
            using (Graphics g = Pincel(b))
            {
                Sombra(g, 60, 76, 48, 9, 70);
                Color osc = Color.FromArgb(14, 62, 60), med = Color.FromArgb(32, 118, 92), luz = Color.FromArgb(120, 230, 160);
                Copa(g, r, 60, 52, 44, 8, osc, med, luz);
                if (flor)
                {
                    Color[] cs = { Color.FromArgb(255, 140, 220), Color.FromArgb(130, 235, 255), Color.FromArgb(255, 230, 130) };
                    for (int i = 0; i < 12; i++)
                    {
                        Color c = cs[r.Next(cs.Length)];
                        float x = 60 + r.Next(-36, 36), y = 50 + r.Next(-26, 18);
                        Brillo(g, x, y, 9, 9, c, 110);
                        using (SolidBrush sb = new SolidBrush(c)) g.FillEllipse(sb, x - 3, y - 3, 6, 6);
                    }
                }
            }
            return b;
        }

        private static Bitmap Helecho(int seed)
        {
            Bitmap b = Lienzo(110, 80);
            Random r = new Random(seed);
            using (Graphics g = Pincel(b))
            {
                for (int i = 0; i < 9; i++)
                {
                    float a = -(float)Math.PI * (0.1f + 0.8f * i / 8f);
                    float len = 48 + r.Next(0, 14);
                    float x1 = 55 + (float)Math.Cos(a) * len, y1 = 74 + (float)Math.Sin(a) * len * 0.9f;
                    using (Pen p = new Pen(Color.FromArgb(36 + i * 6, 130 + i * 8, 104), 4f))
                    {
                        p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                        g.DrawCurve(p, new PointF[] { new PointF(55, 76), new PointF((55 + x1) / 2, (76 + y1) / 2 - 10), new PointF(x1, y1) });
                    }
                    Blob(g, x1, y1, 7, 5, Color.FromArgb(40, 150, 110), Color.FromArgb(150, 245, 190));
                }
            }
            return b;
        }

        // ---------------------------------------------------------- rocas y cristales
        private static Bitmap Roca(int w, int h, int seed, bool grande)
        {
            Bitmap b = Lienzo(w, h);
            Random r = new Random(seed);
            using (Graphics g = Pincel(b))
            {
                Sombra(g, w / 2f, h - 8, w * 0.42f, 8, 80);
                int n = grande ? 3 : 4;
                for (int i = 0; i < n; i++)
                {
                    float rw = grande ? w * (0.5f - i * 0.08f) : w * 0.28f;
                    float rh = grande ? h * (0.7f - i * 0.12f) : h * 0.6f;
                    float x = grande ? w / 2f + (i - 1) * w * 0.16f : w * (0.2f + 0.2f * i);
                    float y = h - 12 - rh * 0.5f - (i == 1 && grande ? 6 : 0);
                    Blob(g, x, y, rw * 0.5f, rh * 0.5f, Color.FromArgb(40, 46, 78), Color.FromArgb(120, 134, 176));
                    // musgo en la parte alta
                    Blob(g, x - rw * 0.1f, y - rh * 0.38f, rw * 0.32f, rh * 0.14f, Color.FromArgb(28, 100, 76), Color.FromArgb(100, 220, 140));
                }
            }
            return b;
        }

        private static Bitmap Cristal(Color c, int w, int h, int n, int seed)
        {
            Bitmap b = Lienzo(w, h);
            Random r = new Random(seed);
            float by = h - 10;
            using (Graphics g = Pincel(b))
            {
                Sombra(g, w / 2f, by, w * 0.4f, 8, 80);
                Brillo(g, w / 2f, by - h * 0.3f, w * 0.5f, h * 0.45f, c, 70);
                for (int i = 0; i < n; i++)
                {
                    float t = n == 1 ? 0.5f : i / (float)(n - 1);
                    float x = w * (0.2f + 0.6f * t) + r.Next(-6, 7);
                    float hh = h * (0.45f + 0.5f * (1f - Math.Abs(t - 0.5f) * 1.4f)) * (0.85f + (float)r.NextDouble() * 0.2f);
                    float bw = w * 0.13f + r.Next(0, 5);
                    float lean = (t - 0.5f) * w * 0.25f;
                    PointF[] pts =
                    {
                        new PointF(x - bw, by), new PointF(x - bw * 0.85f + lean * 0.5f, by - hh * 0.72f),
                        new PointF(x + lean, by - hh), new PointF(x + bw * 0.85f + lean * 0.5f, by - hh * 0.72f), new PointF(x + bw, by)
                    };
                    Poligono(g, pts, Luz(c, -90), Luz(c, 60), x - bw, x + bw);
                    // faceta clara
                    PointF[] fac = { new PointF(x + lean * 0.3f, by), new PointF(x + lean, by - hh), new PointF(x + bw * 0.85f + lean * 0.5f, by - hh * 0.72f), new PointF(x + bw, by) };
                    using (SolidBrush sb = new SolidBrush(Color.FromArgb(70, 255, 255, 255))) g.FillPolygon(sb, fac);
                    using (Pen p = new Pen(Color.FromArgb(190, 255, 255, 255), 1.6f)) g.DrawLine(p, x - bw * 0.2f + lean * 0.3f, by - hh * 0.2f, x + lean * 0.9f, by - hh * 0.93f);
                    using (Pen p = new Pen(Color.FromArgb(120, Luz(c, 80)), 1.4f)) g.DrawPolygon(p, pts);
                }
            }
            return b;
        }

        private static Bitmap Setas(Color c, int seed)
        {
            Bitmap b = Lienzo(100, 80);
            Random r = new Random(seed);
            using (Graphics g = Pincel(b))
            {
                Sombra(g, 50, 70, 38, 6, 60);
                for (int i = 0; i < 4; i++)
                {
                    float x = 22 + i * 18 + r.Next(-4, 5), hh = 22 + r.Next(0, 26), rr = 12 + r.Next(0, 8);
                    using (SolidBrush sb = new SolidBrush(Color.FromArgb(220, 225, 235))) g.FillRectangle(sb, x - 3, 70 - hh, 6, hh);
                    Brillo(g, x, 70 - hh, rr * 1.8f, rr * 1.4f, c, 90);
                    Blob(g, x, 70 - hh, rr, rr * 0.6f, Luz(c, -90), c);
                    using (SolidBrush sb = new SolidBrush(Color.FromArgb(230, 255, 255, 255)))
                    { g.FillEllipse(sb, x - rr * 0.4f, 70 - hh - rr * 0.3f, 4, 3); g.FillEllipse(sb, x + rr * 0.2f, 70 - hh - rr * 0.1f, 3, 3); }
                }
            }
            return b;
        }

        // ---------------------------------------------------------- piedras antiguas
        private static Bitmap Monolito(bool roto, int seed)
        {
            int w = 130, h = 250;
            Bitmap b = Lienzo(w, h);
            Random r = new Random(seed);
            float cx = w / 2f, by = h - 14;
            using (Graphics g = Pincel(b))
            {
                Sombra(g, cx, by, 54, 10, 80);
                float top = roto ? 150 : 214;
                PointF[] pts =
                {
                    new PointF(cx - 42, by), new PointF(cx - 48, by - top * 0.55f), new PointF(cx - 30, by - top * 0.95f),
                    new PointF(cx + (roto ? 6 : 0), by - top), new PointF(cx + 32, by - top * (roto ? 0.7f : 0.93f)), new PointF(cx + 46, by - top * 0.5f), new PointF(cx + 42, by)
                };
                Poligono(g, pts, Color.FromArgb(40, 46, 84), Color.FromArgb(128, 140, 186), cx - 48, cx + 46);
                using (Pen p = new Pen(Color.FromArgb(120, 10, 14, 34), 2f)) g.DrawPolygon(p, pts);
                for (int i = 0; i < 4; i++) Blob(g, cx + (i - 1.5f) * 22, by - 6, 18, 9, Color.FromArgb(26, 96, 72), Color.FromArgb(100, 220, 140));
                Runa(g, cx, by - top * 0.5f, 22, Color.FromArgb(110, 240, 255), r);
                if (!roto) Runa(g, cx, by - top * 0.82f, 10, Color.FromArgb(170, 150, 255), r);
            }
            return b;
        }

        private static Bitmap Pilar(int seed)
        {
            int w = 100, h = 260;
            Bitmap b = Lienzo(w, h);
            Random r = new Random(seed);
            float cx = w / 2f, by = h - 12;
            using (Graphics g = Pincel(b))
            {
                Sombra(g, cx, by, 44, 9, 80);
                using (LinearGradientBrush lg = new LinearGradientBrush(new PointF(cx - 34, 0), new PointF(cx + 34, 0), Color.FromArgb(46, 52, 90), Color.FromArgb(138, 150, 194)))
                {
                    g.FillRectangle(lg, cx - 36, by - 28, 72, 28);
                    g.FillRectangle(lg, cx - 26, by - 200, 52, 176);
                    PointF[] cap = { new PointF(cx - 34, by - 200), new PointF(cx - 26, by - 214), new PointF(cx + 20, by - 222), new PointF(cx + 34, by - 200) };
                    g.FillPolygon(lg, cap);
                }
                using (Pen p = new Pen(Color.FromArgb(120, 10, 14, 34), 1.6f))
                {
                    for (int i = 0; i < 4; i++) g.DrawLine(p, cx - 26, by - 40 - i * 40, cx + 26, by - 44 - i * 40);
                    g.DrawLine(p, cx - 4, by - 190, cx + 6, by - 120);
                }
                // enredaderas
                using (Pen p = new Pen(Color.FromArgb(40, 140, 96), 3f))
                {
                    g.DrawCurve(p, new PointF[] { new PointF(cx - 24, by - 20), new PointF(cx - 6, by - 70), new PointF(cx - 22, by - 120), new PointF(cx + 4, by - 170) });
                    g.DrawCurve(p, new PointF[] { new PointF(cx + 24, by - 30), new PointF(cx + 8, by - 90), new PointF(cx + 22, by - 150) });
                }
                for (int i = 0; i < 9; i++) Blob(g, cx + r.Next(-22, 22), by - 30 - r.Next(0, 170), 5, 4, Color.FromArgb(40, 150, 100), Color.FromArgb(140, 240, 180));
                Runa(g, cx, by - 110, 10, Color.FromArgb(110, 240, 255), r);
            }
            return b;
        }

        private static Bitmap Arco()
        {
            int w = 240, h = 290;
            Bitmap b = Lienzo(w, h);
            Random r = new Random(70);
            float cx = w / 2f, by = h - 12;
            using (Graphics g = Pincel(b))
            {
                Sombra(g, cx, by, 110, 12, 80);
                using (LinearGradientBrush lg = new LinearGradientBrush(new PointF(0, 0), new PointF(w, 0), Color.FromArgb(44, 50, 88), Color.FromArgb(140, 152, 198)))
                {
                    g.FillRectangle(lg, cx - 90, by - 36, 52, 36);
                    g.FillRectangle(lg, cx + 38, by - 36, 52, 36);
                    g.FillRectangle(lg, cx - 80, by - 240, 36, 210);
                    g.FillRectangle(lg, cx + 44, by - 240, 36, 210);
                    using (GraphicsPath gp = new GraphicsPath())
                    {
                        gp.AddArc(cx - 80, by - 300, 160, 120, 180, 180);
                        gp.AddLine(cx + 80, by - 240, cx + 80, by - 200);
                        gp.AddArc(cx - 44, by - 262, 88, 62, 0, -180);
                        gp.CloseFigure();
                        g.FillPath(lg, gp);
                    }
                }
                using (Pen p = new Pen(Color.FromArgb(120, 10, 14, 34), 2f))
                {
                    g.DrawRectangle(p, cx - 80, by - 240, 36, 210);
                    g.DrawRectangle(p, cx + 44, by - 240, 36, 210);
                }
                for (int i = 0; i < 6; i++) Blob(g, cx + (i < 3 ? -62 : 62) + r.Next(-14, 15), by - 40 - r.Next(0, 160), 9, 7, Color.FromArgb(30, 110, 80), Color.FromArgb(110, 230, 150));
                Runa(g, cx - 62, by - 130, 11, Color.FromArgb(120, 240, 255), r);
                Runa(g, cx + 62, by - 130, 11, Color.FromArgb(120, 240, 255), r);
                Runa(g, cx, by - 252, 11, Color.FromArgb(190, 150, 255), r);
            }
            return b;
        }

        private static Bitmap Muro(int seed)
        {
            int w = 116, h = 90;
            Bitmap b = Lienzo(w, h);
            Random r = new Random(seed);
            using (Graphics g = Pincel(b))
            {
                Sombra(g, w / 2f, h - 8, 54, 8, 70);
                // cara frontal con bloques
                for (int fila = 0; fila < 3; fila++)
                    for (int c = 0; c < 4; c++)
                    {
                        float x = 6 + c * 26 + (fila % 2) * 12, y = h - 12 - (fila + 1) * 18;
                        Color a = Color.FromArgb(44 + r.Next(14), 52 + r.Next(14), 90 + r.Next(16));
                        using (SolidBrush sb = new SolidBrush(a)) g.FillRectangle(sb, x, y, 25, 17);
                        using (Pen p = new Pen(Color.FromArgb(150, 10, 14, 34), 1.4f)) g.DrawRectangle(p, x, y, 25, 17);
                    }
                // tapa superior más clara con musgo
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(120, 134, 180))) g.FillRectangle(sb, 4, h - 12 - 3 * 18 - 8, w - 8, 9);
                for (int i = 0; i < 6; i++) Blob(g, 12 + i * 18 + r.Next(-4, 5), h - 12 - 3 * 18 - 4, 11, 5, Color.FromArgb(30, 110, 80), Color.FromArgb(110, 230, 150));
            }
            return b;
        }
    }
}
