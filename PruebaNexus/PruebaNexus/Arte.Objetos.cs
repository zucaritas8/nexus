using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace PruebaNexus
{
    internal static partial class Arte
    {
        // ---------------------------------------------------------- campamento y utilería
        private static Bitmap Brasero()
        {
            Bitmap b = Lienzo(80, 130);
            using (Graphics g = Pincel(b))
            {
                Sombra(g, 40, 118, 30, 6, 80);
                using (LinearGradientBrush lg = new LinearGradientBrush(new PointF(20, 0), new PointF(60, 0), Color.FromArgb(40, 46, 80), Color.FromArgb(130, 142, 188)))
                {
                    g.FillRectangle(lg, 32, 70, 16, 46);
                    g.FillRectangle(lg, 22, 106, 36, 10);
                    PointF[] cuenco = { new PointF(12, 56), new PointF(68, 56), new PointF(54, 76), new PointF(26, 76) };
                    g.FillPolygon(lg, cuenco);
                }
                using (Pen p = new Pen(Color.FromArgb(150, 110, 240, 255), 2f)) g.DrawLine(p, 12, 56, 68, 56);
                Brillo(g, 40, 40, 34, 40, Color.FromArgb(60, 160, 255), 120);
                PointF[] llama = { new PointF(40, 4), new PointF(54, 34), new PointF(50, 56), new PointF(30, 56), new PointF(26, 34) };
                using (GraphicsPath gp = new GraphicsPath())
                {
                    gp.AddClosedCurve(llama, 0.6f);
                    using (PathGradientBrush pg = new PathGradientBrush(gp))
                    {
                        pg.CenterColor = Color.FromArgb(235, 250, 255);
                        pg.SurroundColors = new Color[] { Color.FromArgb(170, 50, 130, 255) };
                        g.FillPath(pg, gp);
                    }
                }
            }
            return b;
        }

        private static Bitmap Estandarte()
        {
            Bitmap b = Lienzo(90, 220);
            using (Graphics g = Pincel(b))
            {
                Sombra(g, 40, 208, 22, 6, 80);
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(72, 52, 40))) g.FillRectangle(sb, 36, 16, 8, 192);
                using (Pen p = new Pen(Color.FromArgb(120, 90, 66), 2f)) g.DrawLine(p, 38, 16, 38, 206);
                PointF[] tela = { new PointF(44, 24), new PointF(86, 28), new PointF(80, 60), new PointF(86, 92), new PointF(66, 84), new PointF(60, 104), new PointF(44, 90) };
                Poligono(g, tela, Color.FromArgb(120, 28, 70), Color.FromArgb(44, 14, 40), 44, 86);
                using (Pen p = new Pen(Color.FromArgb(230, 220, 190, 90), 2.6f))
                {
                    g.DrawLine(p, 54, 40, 76, 70);
                    g.DrawLine(p, 76, 40, 54, 70);
                }
                Blob(g, 40, 14, 9, 9, Color.FromArgb(150, 120, 60), Color.FromArgb(255, 230, 140));
            }
            return b;
        }

        private static Bitmap Tronco(int seed)
        {
            Bitmap b = Lienzo(170, 70);
            Random r = new Random(seed);
            using (Graphics g = Pincel(b))
            {
                Sombra(g, 85, 60, 70, 8, 70);
                using (LinearGradientBrush lg = new LinearGradientBrush(new PointF(0, 14), new PointF(0, 60), Color.FromArgb(120, 94, 106), Color.FromArgb(34, 26, 44)))
                    g.FillRectangle(lg, 14, 18, 142, 40);
                Blob(g, 14, 38, 12, 20, Color.FromArgb(70, 52, 70), Color.FromArgb(160, 130, 140));
                using (Pen p = new Pen(Color.FromArgb(120, 20, 14, 30), 1.6f))
                    for (int i = 0; i < 6; i++) g.DrawLine(p, 20 + i * 24, 20, 24 + i * 24, 56);
                for (int i = 0; i < 6; i++) Blob(g, 30 + i * 22 + r.Next(-6, 7), 20, 16, 7, Color.FromArgb(28, 106, 78), Color.FromArgb(110, 230, 150));
                Setas(g, 130, 22, Color.FromArgb(80, 230, 255));
            }
            return b;
        }

        private static void Setas(Graphics g, float x, float y, Color c)
        {
            Brillo(g, x, y - 8, 20, 14, c, 100);
            Blob(g, x, y - 8, 9, 5, Luz(c, -90), c);
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(220, 230, 235))) g.FillRectangle(sb, x - 2, y - 8, 4, 10);
        }

        private static Bitmap Tocon(int seed)
        {
            Bitmap b = Lienzo(90, 70);
            using (Graphics g = Pincel(b))
            {
                Sombra(g, 45, 60, 36, 7, 70);
                using (LinearGradientBrush lg = new LinearGradientBrush(new PointF(10, 0), new PointF(80, 0), Color.FromArgb(34, 26, 44), Color.FromArgb(118, 92, 104)))
                    g.FillRectangle(lg, 14, 22, 62, 36);
                Blob(g, 45, 22, 31, 11, Color.FromArgb(120, 96, 90), Color.FromArgb(214, 186, 150));
                using (Pen p = new Pen(Color.FromArgb(150, 90, 66, 60), 1.4f)) { g.DrawEllipse(p, 30, 18, 30, 8); g.DrawEllipse(p, 38, 20, 14, 4); }
                Blob(g, 22, 22, 10, 5, Color.FromArgb(28, 106, 78), Color.FromArgb(110, 230, 150));
                Setas(g, 66, 30, Color.FromArgb(255, 120, 210));
            }
            return b;
        }

        private static Bitmap Linterna()
        {
            Bitmap b = Lienzo(70, 190);
            using (Graphics g = Pincel(b))
            {
                Sombra(g, 35, 178, 18, 5, 70);
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(54, 42, 58))) g.FillRectangle(sb, 32, 40, 6, 138);
                using (Pen p = new Pen(Color.FromArgb(54, 42, 58), 5f)) g.DrawCurve(p, new PointF[] { new PointF(35, 44), new PointF(35, 22), new PointF(52, 14) });
                Brillo(g, 52, 40, 36, 36, Color.FromArgb(90, 230, 255), 140);
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(40, 34, 54))) g.FillRectangle(sb, 44, 20, 16, 4);
                Blob(g, 52, 36, 9, 13, Color.FromArgb(70, 200, 255), Color.FromArgb(240, 255, 255));
                using (Pen p = new Pen(Color.FromArgb(60, 48, 66), 1.8f)) g.DrawRectangle(p, 43, 24, 18, 24);
            }
            return b;
        }

        private static Bitmap Tienda()
        {
            Bitmap b = Lienzo(220, 170);
            using (Graphics g = Pincel(b))
            {
                Sombra(g, 110, 158, 96, 10, 80);
                PointF[] tela = { new PointF(110, 8), new PointF(206, 152), new PointF(14, 152) };
                Poligono(g, tela, Color.FromArgb(70, 44, 60), Color.FromArgb(24, 18, 36), 14, 206);
                PointF[] puerta = { new PointF(110, 60), new PointF(148, 152), new PointF(72, 152) };
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(10, 8, 20))) g.FillPolygon(sb, puerta);
                using (Pen p = new Pen(Color.FromArgb(120, 150, 110, 80), 3f))
                {
                    g.DrawLine(p, 110, 8, 14, 152); g.DrawLine(p, 110, 8, 206, 152);
                    g.DrawLine(p, 110, 8, 72, 152); g.DrawLine(p, 110, 8, 148, 152);
                }
                Blob(g, 80, 108, 10, 12, Color.FromArgb(90, 60, 90), Color.FromArgb(150, 110, 150));
                Blob(g, 150, 118, 8, 10, Color.FromArgb(90, 60, 90), Color.FromArgb(150, 110, 150));
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(120, 70, 50))) g.FillRectangle(sb, 106, 0, 8, 14);
            }
            return b;
        }

        private static Bitmap Cajas()
        {
            Bitmap b = Lienzo(120, 90);
            using (Graphics g = Pincel(b))
            {
                Sombra(g, 60, 80, 52, 7, 80);
                for (int i = 0; i < 3; i++)
                {
                    float x = 8 + i * 38, y = i == 1 ? 24 : 40, s = 38;
                    using (LinearGradientBrush lg = new LinearGradientBrush(new PointF(x, y), new PointF(x + s, y + s), Color.FromArgb(120, 84, 62), Color.FromArgb(52, 34, 36)))
                        g.FillRectangle(lg, x, y, s, s);
                    using (Pen p = new Pen(Color.FromArgb(160, 24, 14, 20), 2f))
                    {
                        g.DrawRectangle(p, x, y, s, s);
                        g.DrawLine(p, x, y, x + s, y + s); g.DrawLine(p, x + s, y, x, y + s);
                    }
                }
                Blob(g, 96, 66, 14, 16, Color.FromArgb(70, 44, 36), Color.FromArgb(150, 104, 78));
            }
            return b;
        }

        private static Bitmap Fogata()
        {
            Bitmap b = Lienzo(100, 100);
            using (Graphics g = Pincel(b))
            {
                Sombra(g, 50, 86, 38, 7, 70);
                using (Pen p = new Pen(Color.FromArgb(74, 52, 46), 8f))
                {
                    p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                    g.DrawLine(p, 20, 86, 80, 74); g.DrawLine(p, 24, 74, 78, 86);
                }
                for (int i = 0; i < 7; i++) Blob(g, 22 + i * 9, 82, 7, 5, Color.FromArgb(50, 54, 80), Color.FromArgb(130, 140, 176));
                Brillo(g, 50, 56, 38, 42, Color.FromArgb(255, 150, 50), 130);
                PointF[] llama = { new PointF(50, 14), new PointF(66, 48), new PointF(60, 78), new PointF(40, 78), new PointF(34, 48) };
                using (GraphicsPath gp = new GraphicsPath())
                {
                    gp.AddClosedCurve(llama, 0.6f);
                    using (PathGradientBrush pg = new PathGradientBrush(gp))
                    {
                        pg.CenterColor = Color.FromArgb(255, 255, 210);
                        pg.SurroundColors = new Color[] { Color.FromArgb(200, 255, 110, 30) };
                        g.FillPath(pg, gp);
                    }
                }
            }
            return b;
        }

        // ---------------------------------------------------------- agua, flores, detalles de suelo
        private static Bitmap Juncos(int seed)
        {
            Bitmap b = Lienzo(100, 110);
            Random r = new Random(seed);
            using (Graphics g = Pincel(b))
            {
                for (int i = 0; i < 14; i++)
                {
                    float x = 50 + r.Next(-34, 35), alto = 50 + r.Next(0, 50), inc = r.Next(-12, 13);
                    using (Pen p = new Pen(Color.FromArgb(40 + r.Next(30), 120 + r.Next(60), 96 + r.Next(20)), 2.6f))
                    {
                        p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                        g.DrawCurve(p, new PointF[] { new PointF(x, 104), new PointF(x + inc * 0.4f, 104 - alto * 0.5f), new PointF(x + inc, 104 - alto) });
                    }
                    if (i % 3 == 0) Blob(g, x + inc, 104 - alto, 3.5f, 9, Color.FromArgb(88, 60, 50), Color.FromArgb(170, 130, 100));
                    if (i % 5 == 0) Brillo(g, x + inc, 104 - alto, 9, 9, Color.FromArgb(130, 240, 255), 100);
                }
            }
            return b;
        }

        private static Bitmap Nenufar(int seed)
        {
            Bitmap b = Lienzo(120, 70);
            Random r = new Random(seed);
            using (Graphics g = Pincel(b))
            {
                for (int i = 0; i < 4; i++)
                {
                    float x = 20 + i * 24 + r.Next(-6, 7), y = 36 + r.Next(-14, 15), rx = 15 + r.Next(0, 6);
                    Blob(g, x, y, rx, rx * 0.5f, Color.FromArgb(22, 104, 80), Color.FromArgb(96, 210, 150));
                    using (SolidBrush sb = new SolidBrush(Color.FromArgb(40, 120, 200, 210))) g.FillPolygon(sb, new PointF[] { new PointF(x, y), new PointF(x + rx, y - 3), new PointF(x + rx, y + 3) });
                    if (i % 2 == 0)
                    {
                        Brillo(g, x, y - 5, 12, 10, Color.FromArgb(255, 150, 230), 120);
                        Blob(g, x, y - 5, 6, 5, Color.FromArgb(240, 110, 200), Color.FromArgb(255, 230, 250));
                    }
                }
            }
            return b;
        }

        private static Bitmap Flores(Color c, int seed)
        {
            Bitmap b = Lienzo(90, 56);
            Random r = new Random(seed);
            using (Graphics g = Pincel(b))
            {
                for (int i = 0; i < 9; i++)
                {
                    float x = 45 + r.Next(-36, 37), y = 30 + r.Next(-18, 19);
                    using (Pen p = new Pen(Color.FromArgb(40, 130, 90), 1.6f)) g.DrawLine(p, x, y + 9, x + r.Next(-2, 3), y);
                    Brillo(g, x, y, 10, 10, c, 90);
                    using (SolidBrush sb = new SolidBrush(c))
                    {
                        for (int k = 0; k < 5; k++)
                        {
                            double a = k * Math.PI * 2 / 5;
                            g.FillEllipse(sb, x + (float)Math.Cos(a) * 2.6f - 2, y + (float)Math.Sin(a) * 2.6f - 2, 4, 4);
                        }
                    }
                    using (SolidBrush sb = new SolidBrush(Color.FromArgb(255, 255, 240, 170))) g.FillEllipse(sb, x - 1.6f, y - 1.6f, 3.2f, 3.2f);
                }
            }
            return b;
        }

        private static Bitmap Hierba(int seed)
        {
            Bitmap b = Lienzo(70, 50);
            Random r = new Random(seed);
            using (Graphics g = Pincel(b))
            {
                for (int i = 0; i < 12; i++)
                {
                    float x = 35 + r.Next(-18, 19), alto = 16 + r.Next(0, 22), inc = r.Next(-9, 10);
                    using (Pen p = new Pen(Color.FromArgb(150, 40 + r.Next(30), 130 + r.Next(70), 96 + r.Next(40)), 2f))
                    { p.StartCap = LineCap.Round; p.EndCap = LineCap.Round; g.DrawCurve(p, new PointF[] { new PointF(x, 46), new PointF(x + inc * 0.3f, 46 - alto * 0.6f), new PointF(x + inc, 46 - alto) }); }
                }
            }
            return b;
        }

        private static Bitmap OrbeFlotante()
        {
            Bitmap b = Lienzo(90, 130);
            using (Graphics g = Pincel(b))
            {
                Sombra(g, 45, 118, 26, 5, 70);
                using (LinearGradientBrush lg = new LinearGradientBrush(new PointF(25, 0), new PointF(65, 0), Color.FromArgb(40, 46, 80), Color.FromArgb(130, 142, 188)))
                { g.FillRectangle(lg, 33, 80, 24, 34); g.FillRectangle(lg, 24, 106, 42, 10); g.FillRectangle(lg, 28, 76, 34, 8); }
                Brillo(g, 45, 50, 40, 40, Color.FromArgb(150, 110, 255), 130);
                Blob(g, 45, 50, 20, 20, Color.FromArgb(70, 50, 200), Color.FromArgb(235, 225, 255));
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(230, 255, 255, 255))) g.FillEllipse(sb, 37, 40, 6, 5);
            }
            return b;
        }

        private static Bitmap PiedraPlana(int seed)
        {
            Bitmap b = Lienzo(60, 34);
            Random r = new Random(seed);
            using (Graphics g = Pincel(b))
            {
                Blob(g, 30, 17, 26, 11, Color.FromArgb(44, 52, 88), Color.FromArgb(120, 134, 178));
                Blob(g, 22 + r.Next(0, 10), 12, 10, 3.5f, Color.FromArgb(28, 100, 76), Color.FromArgb(100, 220, 140));
            }
            return b;
        }

        private static Bitmap RunaSuelo(int seed)
        {
            Bitmap b = Lienzo(90, 60);
            Random r = new Random(seed);
            using (Graphics g = Pincel(b))
            {
                Color c = Color.FromArgb(90, 150, 255, 255);
                using (Pen p = new Pen(c, 2f)) { g.DrawEllipse(p, 8, 8, 74, 44); g.DrawEllipse(p, 20, 17, 50, 26); }
                Runa(g, 45, 30, 9, Color.FromArgb(140, 130, 245, 255), r);
            }
            return b;
        }
    }
}
