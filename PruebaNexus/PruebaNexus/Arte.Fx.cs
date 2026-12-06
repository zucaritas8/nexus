using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace PruebaNexus
{
    // Efectos animados generados por código: portales, anomalías, sellos, proyectiles, chispas, cristales.
    internal static partial class Arte
    {
        public static Bitmap[] Anomalia, Chispa, Anillo, AnilloRosa, Portal, Velo, Fragmento, Gema, Jaula;
        public static Bitmap[] OrbeMagia, OrbeHielo, OrbeVeneno, OrbeFuego, OrbeNatura, OrbeRoca, OrbeSombra;
        public static Bitmap[] OrbeDe(int k)
        {
            switch (k)
            {
                case 2: return OrbeHielo;
                case 4: return OrbeVeneno;
                case 5: return OrbeFuego;
                case 6: return OrbeNatura;
                case 7: return OrbeRoca;
                case 8: return OrbeSombra;
                default: return OrbeMagia;
            }
        }
        public static Bitmap SelloRoto, SelloLimpio;

        private static void ConstruirFx()
        {
            Anomalia = new Bitmap[6]; Chispa = new Bitmap[6]; Anillo = new Bitmap[6]; AnilloRosa = new Bitmap[6];
            Portal = new Bitmap[8]; Velo = new Bitmap[8]; Fragmento = new Bitmap[6]; Gema = new Bitmap[6]; Jaula = new Bitmap[6];
            OrbeMagia = new Bitmap[4]; OrbeHielo = new Bitmap[4]; OrbeVeneno = new Bitmap[4]; OrbeFuego = new Bitmap[4]; OrbeNatura = new Bitmap[4]; OrbeRoca = new Bitmap[4]; OrbeSombra = new Bitmap[4];

            for (int i = 0; i < 6; i++)
            {
                Anomalia[i] = FrameAnomalia(i);
                Chispa[i] = FrameChispa(i);
                Anillo[i] = FrameAnillo(i, Color.FromArgb(120, 240, 255));
                AnilloRosa[i] = FrameAnillo(i, Color.FromArgb(255, 120, 230));
                Fragmento[i] = FrameGema(i, 130, 190, Color.FromArgb(100, 230, 255), Color.FromArgb(170, 110, 255));
                Gema[i] = FrameGema(i, 80, 110, Color.FromArgb(120, 255, 190), Color.FromArgb(80, 220, 255));
                Jaula[i] = FrameJaula(i);
            }
            for (int i = 0; i < 8; i++) { Portal[i] = FramePortal(i); Velo[i] = FrameVelo(i); }
            for (int i = 0; i < 4; i++)
            {
                OrbeMagia[i] = FrameOrbe(i, Color.FromArgb(255, 110, 230), Color.FromArgb(150, 80, 255));
                OrbeHielo[i] = FrameOrbe(i, Color.FromArgb(150, 240, 255), Color.FromArgb(60, 150, 255));
                OrbeVeneno[i] = FrameOrbe(i, Color.FromArgb(190, 255, 120), Color.FromArgb(70, 170, 40));
                OrbeFuego[i] = FrameOrbe(i, Color.FromArgb(255, 230, 120), Color.FromArgb(255, 90, 20));
                OrbeNatura[i] = FrameOrbe(i, Color.FromArgb(150, 255, 170), Color.FromArgb(30, 150, 80));
                OrbeRoca[i] = FrameOrbe(i, Color.FromArgb(255, 200, 120), Color.FromArgb(150, 90, 50));
                OrbeSombra[i] = FrameOrbe(i, Color.FromArgb(200, 140, 255), Color.FromArgb(60, 20, 120));
            }
            SelloRoto = FrameSello(false);
            SelloLimpio = FrameSello(true);
        }

        private static Bitmap FrameChispa(int f)
        {
            Bitmap b = Lienzo(110, 110);
            float t = f / 5f;
            using (Graphics g = Pincel(b))
            {
                Brillo(g, 55, 55, 50 * (0.5f + t * 0.5f), 50 * (0.5f + t * 0.5f), Color.FromArgb(170, 240, 255), (int)(170 * (1f - t)));
                int a = (int)(255 * (1f - t));
                using (Pen p = new Pen(Color.FromArgb(a, 255, 255, 255), 3f * (1f - t) + 1f))
                {
                    p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                    for (int i = 0; i < 9; i++)
                    {
                        double ang = i * Math.PI * 2 / 9 + 0.3;
                        float r0 = 6 + t * 12, r1 = 14 + t * 38;
                        g.DrawLine(p, 55 + (float)Math.Cos(ang) * r0, 55 + (float)Math.Sin(ang) * r0, 55 + (float)Math.Cos(ang) * r1, 55 + (float)Math.Sin(ang) * r1);
                    }
                }
                Brillo(g, 55, 55, 16 * (1f - t) + 2, 16 * (1f - t) + 2, Color.White, (int)(255 * (1f - t)));
            }
            return b;
        }

        private static Bitmap FrameAnillo(int f, Color c)
        {
            Bitmap b = Lienzo(220, 150);
            float t = f / 5f, k = 0.3f + 0.7f * t;
            using (Graphics g = Pincel(b))
            {
                float rx = 104 * k, ry = 68 * k;
                using (SolidBrush sb = new SolidBrush(Color.FromArgb((int)(70 * (1f - t)), c))) g.FillEllipse(sb, 110 - rx, 75 - ry, rx * 2, ry * 2);
                using (Pen p = new Pen(Color.FromArgb((int)(240 * (1f - t * 0.7f)), c), 7f * (1f - t) + 2f)) g.DrawEllipse(p, 110 - rx, 75 - ry, rx * 2, ry * 2);
                using (Pen p = new Pen(Color.FromArgb((int)(200 * (1f - t)), Color.White), 2f)) g.DrawEllipse(p, 110 - rx * 0.86f, 75 - ry * 0.86f, rx * 1.72f, ry * 1.72f);
                for (int i = 0; i < 10; i++)
                {
                    double a = i * Math.PI * 2 / 10 + t * 1.2;
                    float x = 110 + (float)Math.Cos(a) * rx, y = 75 + (float)Math.Sin(a) * ry;
                    Brillo(g, x, y - 6 * t, 9, 9, c, (int)(230 * (1f - t)));
                }
            }
            return b;
        }

        private static Bitmap FrameAnomalia(int f)
        {
            Bitmap b = Lienzo(250, 150);
            float rot = f / 6f * (float)Math.PI * 2f;
            using (Graphics g = Pincel(b))
            {
                using (GraphicsPath gp = new GraphicsPath())
                {
                    gp.AddEllipse(8, 8, 234, 134);
                    using (PathGradientBrush pg = new PathGradientBrush(gp))
                    {
                        pg.CenterColor = Color.FromArgb(10, 60, 10, 90);
                        pg.SurroundColors = new Color[] { Color.FromArgb(170, 110, 30, 170) };
                        g.FillPath(pg, gp);
                    }
                }
                using (Pen p = new Pen(Color.FromArgb(230, 230, 90, 255), 3f)) g.DrawEllipse(p, 10, 10, 230, 130);
                using (Pen p = new Pen(Color.FromArgb(150, 170, 60, 240), 2f))
                    for (int i = 0; i < 4; i++)
                    {
                        float a0 = rot * 57.2958f + i * 90f;
                        g.DrawArc(p, 40 + i * 14, 28 + i * 8, 170 - i * 28, 94 - i * 16, a0, 130);
                    }
                for (int i = 0; i < 22; i++)
                {
                    double a = i * Math.PI * 2 / 22;
                    float x = 125 + (float)Math.Cos(a) * 116, y = 75 + (float)Math.Sin(a) * 64;
                    float len = 14 + 8 * (float)Math.Sin(rot * 2 + i * 1.7);
                    using (Pen p = new Pen(Color.FromArgb(220, 190, 60, 255), 2.4f))
                        g.DrawLine(p, x, y, 125 + (float)Math.Cos(a) * (116 + len), 75 + (float)Math.Sin(a) * (64 + len * 0.55f) - len * 0.8f);
                }
                for (int i = 0; i < 7; i++)
                {
                    double a = rot + i * 0.9;
                    float x = 125 + (float)Math.Cos(a) * (30 + i * 10), y = 75 + (float)Math.Sin(a) * (16 + i * 5);
                    Brillo(g, x, y, 9, 9, Color.FromArgb(255, 120, 240), 150);
                }
            }
            return b;
        }

        private static Bitmap FrameSello(bool activo)
        {
            Bitmap b = Lienzo(220, 140);
            Random r = new Random(5);
            Color c = activo ? Color.FromArgb(110, 240, 255) : Color.FromArgb(170, 100, 255);
            using (Graphics g = Pincel(b))
            {
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(activo ? 60 : 110, activo ? Color.FromArgb(10, 60, 90) : Color.FromArgb(18, 6, 36)))) g.FillEllipse(sb, 8, 8, 204, 124);
                using (Pen p = new Pen(Color.FromArgb(activo ? 255 : 210, c), 5f)) g.DrawEllipse(p, 10, 10, 200, 120);
                using (Pen p = new Pen(Color.FromArgb(activo ? 220 : 160, c), 2.4f)) { g.DrawEllipse(p, 24, 20, 172, 100); g.DrawEllipse(p, 58, 40, 104, 60); }
                for (int i = 0; i < 12; i++)
                {
                    double a = i * Math.PI * 2 / 12;
                    float x = 110 + (float)Math.Cos(a) * 86, y = 70 + (float)Math.Sin(a) * 50;
                    Runa(g, x, y, 7, c, r);
                }
                using (Pen p = new Pen(Color.FromArgb(activo ? 240 : 170, c), 2.2f))
                {
                    PointF[] est = new PointF[5];
                    for (int i = 0; i < 5; i++)
                    {
                        double a = -Math.PI / 2 + i * Math.PI * 4 / 5;
                        est[i] = new PointF(110 + (float)Math.Cos(a) * 44, 70 + (float)Math.Sin(a) * 26);
                    }
                    g.DrawPolygon(p, est);
                }
                if (activo) Brillo(g, 110, 70, 80, 50, c, 110);
                else
                    using (Pen p = new Pen(Color.FromArgb(200, 14, 6, 26), 3f))
                        for (int i = 0; i < 6; i++)
                        {
                            float x = 40 + r.Next(130), y = 25 + r.Next(80);
                            g.DrawLine(p, x, y, x + r.Next(-26, 27), y + r.Next(-14, 15));
                        }
            }
            return b;
        }

        private static Bitmap FramePortal(int f)
        {
            int w = 140, h = 240;
            Bitmap b = Lienzo(w, h);
            float rot = f / 8f * 360f;
            using (Graphics g = Pincel(b))
            {
                Sombra(g, w / 2f, h - 12, 56, 9, 80);
                RectangleF ov = new RectangleF(16, 14, w - 32, h - 40);
                using (GraphicsPath gp = new GraphicsPath())
                {
                    gp.AddEllipse(ov);
                    using (PathGradientBrush pg = new PathGradientBrush(gp))
                    {
                        pg.CenterColor = Color.FromArgb(255, 240, 230, 255);
                        pg.SurroundColors = new Color[] { Color.FromArgb(255, 100, 50, 200) };
                        g.FillPath(pg, gp);
                    }
                    g.SetClip(gp);
                    using (Pen p = new Pen(Color.FromArgb(200, 120, 240, 255), 4f))
                        for (int i = 0; i < 5; i++)
                            g.DrawArc(p, 34 + i * 6, 40 + i * 14, w - 68 - i * 12, h - 92 - i * 28, rot + i * 72, 140);
                    using (Pen p = new Pen(Color.FromArgb(200, 255, 150, 255), 3f))
                        for (int i = 0; i < 4; i++)
                            g.DrawArc(p, 44 + i * 8, 56 + i * 16, w - 88 - i * 16, h - 124 - i * 32, -rot * 1.3f + i * 90, 110);
                    g.ResetClip();
                }
                using (Pen p = new Pen(Color.FromArgb(255, 70, 78, 120), 15f)) g.DrawEllipse(p, ov);
                using (Pen p = new Pen(Color.FromArgb(255, 150, 164, 210), 3f)) g.DrawEllipse(p, ov.X - 5, ov.Y - 5, ov.Width + 10, ov.Height + 10);
                Random rr = new Random(9);
                for (int i = 0; i < 8; i++)
                {
                    double a = i * Math.PI * 2 / 8;
                    float x = ov.X + ov.Width / 2 + (float)Math.Cos(a) * (ov.Width / 2), y = ov.Y + ov.Height / 2 + (float)Math.Sin(a) * (ov.Height / 2);
                    Runa(g, x, y, 6, (i + f) % 2 == 0 ? Color.FromArgb(120, 245, 255) : Color.FromArgb(200, 150, 255), rr);
                }
                for (int i = 0; i < 6; i++)
                {
                    double a = rot * 0.0174 + i * 1.05;
                    Brillo(g, w / 2f + (float)Math.Cos(a) * 28, 110 + (float)Math.Sin(a * 1.3) * 60, 7, 7, Color.White, 190);
                }
            }
            return b;
        }

        private static Bitmap FrameVelo(int f)
        {
            Bitmap b = Lienzo(110, 160);
            float ph = f / 8f * (float)Math.PI * 2f;
            using (Graphics g = Pincel(b))
            {
                using (GraphicsPath gp = new GraphicsPath())
                {
                    gp.AddArc(6, 6, 98, 80, 180, 180);
                    gp.AddLine(104, 46, 104, 156);
                    gp.AddLine(104, 156, 6, 156);
                    gp.CloseFigure();
                    using (LinearGradientBrush lg = new LinearGradientBrush(new Rectangle(0, 0, 110, 160), Color.FromArgb(200, 160, 70, 255), Color.FromArgb(120, 70, 190, 255), 90f))
                        g.FillPath(lg, gp);
                    g.SetClip(gp);
                    using (Pen p = new Pen(Color.FromArgb(150, 255, 200, 255), 2f))
                        for (int i = 0; i < 6; i++)
                        {
                            float x = 14 + i * 16;
                            g.DrawCurve(p, new PointF[] { new PointF(x, 10), new PointF(x + 6 * (float)Math.Sin(ph + i), 60), new PointF(x - 6 * (float)Math.Sin(ph + i * 1.3), 110), new PointF(x, 156) });
                        }
                    g.ResetClip();
                }
            }
            return b;
        }

        private static Bitmap FrameGema(int f, int w, int h, Color a, Color bc)
        {
            Bitmap b = Lienzo(w, h);
            float pulso = 0.75f + 0.25f * (float)Math.Sin(f / 6f * Math.PI * 2);
            float cx = w / 2f, cy = h / 2f;
            using (Graphics g = Pincel(b))
            {
                Brillo(g, cx, cy, w * 0.55f, h * 0.5f, a, (int)(140 * pulso));
                float rx = w * 0.26f, ry = h * 0.42f;
                PointF[] izq = { new PointF(cx, cy - ry), new PointF(cx - rx, cy), new PointF(cx, cy + ry) };
                PointF[] der = { new PointF(cx, cy - ry), new PointF(cx + rx, cy), new PointF(cx, cy + ry) };
                using (SolidBrush sb = new SolidBrush(Luz(a, -50))) g.FillPolygon(sb, izq);
                using (SolidBrush sb = new SolidBrush(Mez(a, bc, 0.5f))) g.FillPolygon(sb, der);
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(120, 255, 255, 255)))
                    g.FillPolygon(sb, new PointF[] { new PointF(cx, cy - ry), new PointF(cx - rx * 0.1f, cy - ry * 0.1f), new PointF(cx + rx * 0.5f, cy - ry * 0.2f) });
                using (Pen p = new Pen(Color.FromArgb(220, 255, 255, 255), 1.6f)) { g.DrawPolygon(p, izq); g.DrawPolygon(p, der); g.DrawLine(p, cx - rx, cy, cx + rx, cy); }
                for (int i = 0; i < 4; i++)
                {
                    double an = f * 0.6 + i * 1.57;
                    Brillo(g, cx + (float)Math.Cos(an) * w * 0.38f, cy + (float)Math.Sin(an) * h * 0.38f, 6, 6, Color.White, 200);
                }
            }
            return b;
        }

        private static Bitmap FrameJaula(int f)
        {
            Bitmap b = Lienzo(150, 200);
            Random r = new Random(3);
            float pulso = 0.7f + 0.3f * (float)Math.Sin(f / 6f * Math.PI * 2);
            using (Graphics g = Pincel(b))
            {
                Brillo(g, 75, 110, 76, 90, Color.FromArgb(120, 190, 255), (int)(110 * pulso));
                float[] xs = { 22, 44, 75, 106, 128 };
                float[] hs = { 110, 150, 188, 150, 110 };
                for (int i = 0; i < 5; i++)
                {
                    float x = xs[i], hh = hs[i], bw = 12;
                    PointF[] pts = { new PointF(x - bw, 192), new PointF(x - bw * 0.7f, 192 - hh * 0.8f), new PointF(x, 192 - hh), new PointF(x + bw * 0.7f, 192 - hh * 0.8f), new PointF(x + bw, 192) };
                    Poligono(g, pts, Color.FromArgb(150, 40, 100, 220), Color.FromArgb(190, 190, 240, 255), x - bw, x + bw);
                    using (Pen p = new Pen(Color.FromArgb(200, 230, 250, 255), 1.4f)) g.DrawPolygon(p, pts);
                }
            }
            return b;
        }

        private static Bitmap FrameOrbe(int f, Color a, Color bc)
        {
            Bitmap b = Lienzo(110, 64);
            Random r = new Random(100 + f);
            float cy = 32, cx = 76;
            using (Graphics g = Pincel(b))
            {
                float cola = 54 + (f % 2) * 8;
                PointF[] est = { new PointF(cx, cy - 15), new PointF(cx - cola, cy - 2), new PointF(cx - cola - 10, cy), new PointF(cx - cola, cy + 2), new PointF(cx, cy + 15) };
                using (LinearGradientBrush lg = new LinearGradientBrush(new PointF(cx - cola - 10, 0), new PointF(cx, 0), Color.FromArgb(0, bc), Color.FromArgb(190, bc)))
                    g.FillPolygon(lg, est);
                for (int i = 0; i < 6; i++)
                    Brillo(g, cx - 12 - r.Next(0, 56), cy + r.Next(-8, 9), 6, 6, a, 160);
                Brillo(g, cx, cy, 30, 30, a, 190);
                Blob(g, cx, cy, 13, 13, bc, Color.FromArgb(255, 255, 255));
            }
            return b;
        }
    }
}
