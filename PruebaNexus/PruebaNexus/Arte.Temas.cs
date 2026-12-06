using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace PruebaNexus
{
    // Objetos de los niveles 2 (pantano), 3 (lago) y 4 (volcán). Todo dibujado por código.
    internal static partial class Arte
    {
        public const int MURO_V = 40, ARB_PANTANO = 41, TELARANA = 42, HONGO_G = 43, HUESOS = 44, ANTORCHA = 45,
            CORAL = 46, PERLA = 47, COL_MARINA = 48, ALGAS = 49, ARB_CARBON = 50, ROCA_OBS = 51, CRIS_FUEGO = 52,
            COL_OBS = 53, BRASERO_R = 54, COSTILLAS = 55, CENIZA = 56, CORAL2 = 57;
        public const int TOTAL2 = 58;

        private static void ConstruirTemas()
        {
            S[MURO_V] = MuroV(81);
            S[ARB_PANTANO] = Redim(ArbolPantano(82), 0.8f);
            S[TELARANA] = Telarana();
            S[HONGO_G] = HongoGrande();
            S[HUESOS] = Huesos();
            S[ANTORCHA] = BraseroC(Color.FromArgb(120, 255, 100), Color.FromArgb(40, 160, 60));
            S[CORAL] = Coral(Color.FromArgb(255, 120, 200), 83);
            S[CORAL2] = Coral(Color.FromArgb(90, 230, 255), 84);
            S[PERLA] = Perla();
            S[COL_MARINA] = ColumnaC(Color.FromArgb(120, 150, 180), Color.FromArgb(235, 245, 255), 85);
            S[ALGAS] = Algas(86);
            S[ARB_CARBON] = Redim(ArbolCarbon(87), 0.8f);
            S[ROCA_OBS] = RocaC(150, 112, 88, Color.FromArgb(24, 20, 30), Color.FromArgb(90, 76, 96));
            S[CRIS_FUEGO] = Cristal(Color.FromArgb(255, 100, 50), 120, 170, 4, 89);
            S[COL_OBS] = ColumnaC(Color.FromArgb(20, 16, 26), Color.FromArgb(110, 90, 110), 90);
            S[BRASERO_R] = BraseroC(Color.FromArgb(255, 170, 60), Color.FromArgb(255, 70, 20));
            S[COSTILLAS] = Costillas();
            S[CENIZA] = Ceniza(91);
        }

        public static Bitmap Redim(Bitmap src, float f)
        {
            Bitmap b = Lienzo((int)(src.Width * f), (int)(src.Height * f));
            using (Graphics g = Graphics.FromImage(b)) { g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.DrawImage(src, 0, 0, b.Width, b.Height); }
            src.Dispose();
            return b;
        }

        private static Bitmap MuroV(int seed)
        {
            Bitmap b = Lienzo(60, 120); Random r = new Random(seed);
            using (Graphics g = Pincel(b))
            {
                Sombra(g, 30, 112, 24, 6, 70);
                using (LinearGradientBrush lg = new LinearGradientBrush(new PointF(4, 0), new PointF(56, 0), Color.FromArgb(40, 44, 70), Color.FromArgb(120, 130, 160)))
                    g.FillRectangle(lg, 6, 20, 48, 92);
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(150, 150, 180))) g.FillRectangle(sb, 4, 14, 52, 12);
                using (Pen p = new Pen(Color.FromArgb(150, 10, 12, 30), 1.6f)) { g.DrawRectangle(p, 6, 20, 48, 92); for (int i = 0; i < 4; i++) g.DrawLine(p, 6, 36 + i * 20, 54, 36 + i * 20 + r.Next(-3, 4)); }
                for (int i = 0; i < 3; i++) Blob(g, 14 + i * 16, 18, 10, 5, Color.FromArgb(30, 100, 66), Color.FromArgb(100, 210, 130));
            }
            return b;
        }

        private static Bitmap ArbolPantano(int seed)
        {
            int w = 340, h = 430; Bitmap b = Lienzo(w, h); Random r = new Random(seed); float cx = w / 2f, by = h - 16;
            using (Graphics g = Pincel(b))
            {
                Sombra(g, cx, by, 100, 20, 80);
                Tronco(g, cx, by, 190, 20, Color.FromArgb(24, 20, 30), Color.FromArgb(70, 62, 60), r);
                Color osc = Color.FromArgb(14, 40, 30), med = Color.FromArgb(40, 90, 50), luz = Color.FromArgb(150, 200, 90);
                Copa(g, r, cx, by - 240, 120, 14, osc, med, luz);
                for (int i = 0; i < 40; i++)
                {
                    float x = cx + r.Next(-130, 130), y0 = by - 215 + r.Next(0, 30), len = r.Next(50, 150);
                    using (Pen p = new Pen(Color.FromArgb(140 + r.Next(80), 120 + r.Next(60), 170 + r.Next(60), 90), 2.4f))
                        g.DrawCurve(p, new PointF[] { new PointF(x, y0), new PointF(x + r.Next(-8, 9), y0 + len * 0.5f), new PointF(x + r.Next(-12, 13), y0 + len) });
                    if (i % 5 == 0) Brillo(g, x, y0 + len, 8, 8, Color.FromArgb(170, 255, 120), 120);
                }
            }
            return b;
        }

        private static Bitmap ArbolCarbon(int seed)
        {
            int w = 320, h = 400; Bitmap b = Lienzo(w, h); Random r = new Random(seed); float cx = w / 2f, by = h - 16;
            using (Graphics g = Pincel(b))
            {
                Sombra(g, cx, by, 90, 18, 80);
                Color rama = Color.FromArgb(26, 20, 22);
                Tronco(g, cx, by, 200, 15, rama, Color.FromArgb(70, 52, 50), r);
                for (int i = 0; i < 9; i++)
                {
                    float x0 = cx + r.Next(-8, 9), y0 = by - 110 - r.Next(0, 110), dir = i % 2 == 0 ? -1 : 1;
                    float x1 = x0 + dir * r.Next(40, 120), y1 = y0 - r.Next(40, 120);
                    PointF[] pts = { new PointF(x0, y0), new PointF((x0 + x1) / 2 + dir * 12, (y0 + y1) / 2 + 10), new PointF(x1, y1) };
                    using (Pen p = new Pen(rama, 11f - i * 0.6f)) { p.StartCap = LineCap.Round; p.EndCap = LineCap.Round; g.DrawCurve(p, pts); }
                    using (Pen p = new Pen(Color.FromArgb(200, 255, 120, 30), 1.8f)) g.DrawCurve(p, pts);
                    Brillo(g, x1, y1, 14, 14, Color.FromArgb(255, 120, 30), 130);
                }
            }
            return b;
        }

        private static Bitmap Telarana()
        {
            Bitmap b = Lienzo(150, 100);
            using (Graphics g = Pincel(b))
            using (Pen p = new Pen(Color.FromArgb(130, 235, 240, 255), 1.4f))
            {
                for (int i = 0; i < 12; i++)
                {
                    double a = i * Math.PI / 6;
                    g.DrawLine(p, 75, 50, 75 + (float)Math.Cos(a) * 72, 50 + (float)Math.Sin(a) * 46);
                }
                for (int k = 1; k <= 5; k++)
                {
                    PointF[] pts = new PointF[13];
                    for (int i = 0; i <= 12; i++) { double a = i * Math.PI / 6; float rr = k * 0.2f * (1f + (i % 2 == 0 ? 0f : -0.09f)); pts[i] = new PointF(75 + (float)Math.Cos(a) * 72 * rr, 50 + (float)Math.Sin(a) * 46 * rr); }
                    g.DrawPolygon(p, pts.Length > 2 ? pts : pts);
                }
            }
            return b;
        }

        private static Bitmap HongoGrande()
        {
            Bitmap b = Lienzo(130, 150);
            using (Graphics g = Pincel(b))
            {
                Sombra(g, 65, 140, 40, 7, 70);
                using (LinearGradientBrush lg = new LinearGradientBrush(new PointF(52, 0), new PointF(78, 0), Color.FromArgb(160, 170, 150), Color.FromArgb(235, 235, 220))) g.FillRectangle(lg, 52, 70, 26, 70);
                Color c = Color.FromArgb(150, 255, 120);
                Brillo(g, 65, 56, 64, 44, c, 110);
                Blob(g, 65, 56, 56, 34, Color.FromArgb(30, 100, 70), Color.FromArgb(170, 255, 150));
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(200, 230, 255, 200))) { g.FillEllipse(sb, 40, 42, 10, 7); g.FillEllipse(sb, 70, 36, 14, 8); g.FillEllipse(sb, 88, 52, 8, 6); }
            }
            return b;
        }

        private static Bitmap Huesos()
        {
            Bitmap b = Lienzo(120, 70);
            Random r = new Random(5);
            using (Graphics g = Pincel(b))
            {
                Sombra(g, 60, 62, 46, 6, 60);
                using (Pen p = new Pen(Color.FromArgb(226, 220, 200), 6f))
                {
                    p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                    for (int i = 0; i < 6; i++) g.DrawLine(p, 20 + r.Next(80), 40 + r.Next(18), 20 + r.Next(80), 40 + r.Next(18));
                }
                Blob(g, 60, 36, 18, 14, Color.FromArgb(170, 164, 150), Color.FromArgb(244, 240, 226));
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(40, 30, 20))) { g.FillEllipse(sb, 51, 31, 7, 8); g.FillEllipse(sb, 63, 31, 7, 8); }
            }
            return b;
        }

        private static Bitmap BraseroC(Color a, Color c2)
        {
            Bitmap b = Lienzo(80, 130);
            using (Graphics g = Pincel(b))
            {
                Sombra(g, 40, 118, 30, 6, 80);
                using (LinearGradientBrush lg = new LinearGradientBrush(new PointF(20, 0), new PointF(60, 0), Color.FromArgb(40, 44, 60), Color.FromArgb(130, 136, 160)))
                {
                    g.FillRectangle(lg, 32, 70, 16, 46); g.FillRectangle(lg, 22, 106, 36, 10);
                    g.FillPolygon(lg, new PointF[] { new PointF(12, 56), new PointF(68, 56), new PointF(54, 76), new PointF(26, 76) });
                }
                Brillo(g, 40, 40, 36, 42, c2, 130);
                PointF[] llama = { new PointF(40, 4), new PointF(54, 34), new PointF(50, 56), new PointF(30, 56), new PointF(26, 34) };
                using (GraphicsPath gp = new GraphicsPath())
                {
                    gp.AddClosedCurve(llama, 0.6f);
                    using (PathGradientBrush pg = new PathGradientBrush(gp)) { pg.CenterColor = Color.FromArgb(255, 255, 240); pg.SurroundColors = new Color[] { Color.FromArgb(200, a) }; g.FillPath(pg, gp); }
                }
            }
            return b;
        }

        private static Bitmap Coral(Color c, int seed)
        {
            Bitmap b = Lienzo(110, 120); Random r = new Random(seed);
            using (Graphics g = Pincel(b))
            {
                Sombra(g, 55, 112, 36, 6, 60);
                Brillo(g, 55, 70, 50, 50, c, 70);
                for (int i = 0; i < 7; i++)
                {
                    float x0 = 55 + (i - 3) * 6, a = -1.57f + (i - 3) * 0.32f, len = 50 + r.Next(0, 30);
                    float x1 = x0 + (float)Math.Cos(a) * len, y1 = 108 + (float)Math.Sin(a) * len;
                    using (Pen p = new Pen(Luz(c, -40), 6f)) { p.StartCap = LineCap.Round; p.EndCap = LineCap.Round; g.DrawCurve(p, new PointF[] { new PointF(x0, 108), new PointF((x0 + x1) / 2 + r.Next(-8, 9), (108 + y1) / 2), new PointF(x1, y1) }); }
                    Brillo(g, x1, y1, 9, 9, Color.White, 120); Blob(g, x1, y1, 5, 5, c, Luz(c, 90));
                }
            }
            return b;
        }

        private static Bitmap Perla()
        {
            Bitmap b = Lienzo(120, 150);
            using (Graphics g = Pincel(b))
            {
                Sombra(g, 60, 140, 40, 7, 80);
                using (LinearGradientBrush lg = new LinearGradientBrush(new PointF(28, 0), new PointF(92, 0), Color.FromArgb(90, 120, 150), Color.FromArgb(220, 235, 245)))
                { g.FillRectangle(lg, 44, 96, 32, 40); g.FillRectangle(lg, 30, 128, 60, 10); g.FillPolygon(lg, new PointF[] { new PointF(24, 90), new PointF(96, 90), new PointF(76, 104), new PointF(44, 104) }); }
                Brillo(g, 60, 56, 62, 62, Color.FromArgb(180, 230, 255), 150);
                Blob(g, 60, 58, 28, 28, Color.FromArgb(190, 200, 230), Color.FromArgb(255, 255, 255));
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(230, 255, 255, 255))) g.FillEllipse(sb, 49, 46, 9, 7);
            }
            return b;
        }

        private static Bitmap ColumnaC(Color osc, Color cla, int seed)
        {
            Bitmap b = Lienzo(100, 250); Random r = new Random(seed); float cx = 50, by = 238;
            using (Graphics g = Pincel(b))
            {
                Sombra(g, cx, by, 44, 9, 80);
                using (LinearGradientBrush lg = new LinearGradientBrush(new PointF(cx - 34, 0), new PointF(cx + 34, 0), osc, cla))
                {
                    g.FillRectangle(lg, cx - 36, by - 28, 72, 28); g.FillRectangle(lg, cx - 26, by - 190, 52, 164);
                    g.FillPolygon(lg, new PointF[] { new PointF(cx - 34, by - 190), new PointF(cx - 26, by - 206), new PointF(cx + 26, by - 206), new PointF(cx + 34, by - 190) });
                }
                using (Pen p = new Pen(Color.FromArgb(110, 10, 14, 30), 1.6f)) for (int i = 0; i < 6; i++) g.DrawLine(p, cx - 26 + i * 10, by - 188, cx - 26 + i * 10, by - 30);
                for (int i = 0; i < 5; i++) Blob(g, cx + r.Next(-22, 22), by - 30 - r.Next(0, 150), 6, 5, Color.FromArgb(30, 110, 90), Color.FromArgb(110, 230, 170));
            }
            return b;
        }

        private static Bitmap Algas(int seed)
        {
            Bitmap b = Lienzo(90, 130); Random r = new Random(seed);
            using (Graphics g = Pincel(b))
                for (int i = 0; i < 9; i++)
                {
                    float x = 45 + r.Next(-26, 27), alto = 50 + r.Next(0, 70), inc = r.Next(-18, 19);
                    using (Pen p = new Pen(Color.FromArgb(200, 30 + r.Next(40), 130 + r.Next(80), 120 + r.Next(40)), 4f)) { p.StartCap = LineCap.Round; p.EndCap = LineCap.Round; g.DrawCurve(p, new PointF[] { new PointF(x, 126), new PointF(x + inc, 126 - alto * 0.5f), new PointF(x - inc * 0.4f, 126 - alto) }); }
                }
            return b;
        }

        private static Bitmap RocaC(int w, int h, int seed, Color baseC, Color luzC)
        {
            Bitmap b = Lienzo(w, h); Random r = new Random(seed);
            using (Graphics g = Pincel(b))
            {
                Sombra(g, w / 2f, h - 8, w * 0.42f, 8, 80);
                for (int i = 0; i < 3; i++)
                {
                    float rw = w * (0.5f - i * 0.08f), rh = h * (0.7f - i * 0.12f), x = w / 2f + (i - 1) * w * 0.16f, y = h - 12 - rh * 0.5f;
                    Blob(g, x, y, rw * 0.5f, rh * 0.5f, baseC, luzC);
                }
                using (Pen p = new Pen(Color.FromArgb(230, 255, 120, 30), 2.2f))
                    for (int i = 0; i < 4; i++) { float x = w * 0.3f + r.Next((int)(w * 0.4f)), y = h * 0.35f + r.Next((int)(h * 0.4f)); g.DrawLine(p, x, y, x + r.Next(-18, 19), y + r.Next(8, 24)); }
                Brillo(g, w / 2f, h * 0.6f, w * 0.4f, h * 0.3f, Color.FromArgb(255, 110, 30), 60);
            }
            return b;
        }

        private static Bitmap Costillas()
        {
            Bitmap b = Lienzo(200, 130);
            using (Graphics g = Pincel(b))
            {
                Sombra(g, 100, 122, 84, 8, 70);
                using (Pen p = new Pen(Color.FromArgb(230, 222, 200), 9f))
                {
                    p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                    for (int i = 0; i < 5; i++) { float x = 30 + i * 36; g.DrawArc(p, x - 14, 20 + Math.Abs(i - 2) * 6, 28, 100, 180, 180); }
                    g.DrawLine(p, 20, 118, 180, 118);
                }
            }
            return b;
        }

        private static Bitmap Ceniza(int seed)
        {
            Bitmap b = Lienzo(90, 56); Random r = new Random(seed);
            using (Graphics g = Pincel(b))
                for (int i = 0; i < 10; i++)
                {
                    float x = 45 + r.Next(-34, 35), y = 28 + r.Next(-18, 19);
                    Blob(g, x, y, r.Next(4, 10), r.Next(3, 6), Color.FromArgb(36, 30, 32), Color.FromArgb(90, 80, 84));
                    if (i % 4 == 0) Brillo(g, x, y, 8, 8, Color.FromArgb(255, 130, 40), 120);
                }
            return b;
        }
    }
}
