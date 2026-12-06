using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace PruebaNexus
{
    // ==========================================================
    // DATOS DE LA SESIÓN (aquí se conectará la base de datos)
    // ==========================================================
    internal static class Sesion
    {
        public static int JugadorId = 0;
        public static string Nombre = "Caballero";
        public static int Edad = 18;
        public static int Nivel = 1;          // nivel máximo desbloqueado
        public static int Fragmentos = 0;
        public static int Puntos = 0;

        public static void Guardar()
        {
            Datos.GuardarProgreso(JugadorId, Nivel, Fragmentos, Puntos);
        }
    }

    // ==========================================================
    // HOJA DE SPRITES: recorta cada frame UNA sola vez, lo escala
    // y lo guarda en formato PArgb (el más rápido de dibujar).
    // ==========================================================
    internal sealed class Hoja : IDisposable
    {
        private Bitmap[][] frames;
        private Bitmap[][] espejo;

        // Hojas "reempaquetadas" (cuadrícula uniforme, pies abajo y centrados). Ver SpriteGrid.cs
        public static Hoja CargarGrid(Bitmap origen, string nombre, float escala)
        {
            int[] g = SpriteGrid.Info(nombre);
            int cw = g[0], ch = g[1], filas = g.Length - 2;
            Hoja h = new Hoja();
            h.frames = new Bitmap[filas][];
            h.espejo = new Bitmap[filas][];
            for (int r = 0; r < filas; r++)
            {
                int n = g[2 + r];
                h.frames[r] = new Bitmap[n];
                h.espejo[r] = new Bitmap[n];
                for (int c = 0; c < n; c++)
                {
                    Rectangle rect = new Rectangle(c * cw, r * ch, cw, ch);
                    using (Bitmap rec = new Bitmap(cw, ch, PixelFormat.Format32bppArgb))
                    {
                        using (Graphics gg = Graphics.FromImage(rec))
                        {
                            gg.Clear(Color.Transparent);
                            gg.CompositingMode = CompositingMode.SourceCopy;
                            gg.DrawImage(origen, new Rectangle(0, 0, cw, ch), rect, GraphicsUnit.Pixel);
                        }
                        h.frames[r][c] = Escalar(rec, escala);
                    }
                }
            }
            return h;
        }

        public static Hoja Cargar(Bitmap origen, string nombre, float escala)
        {
            string[] filas = SpriteData.Filas(nombre);
            Hoja h = new Hoja();
            h.frames = new Bitmap[filas.Length][];
            h.espejo = new Bitmap[filas.Length][];

            for (int r = 0; r < filas.Length; r++)
            {
                string[] celdas = filas[r].Split(' ');
                h.frames[r] = new Bitmap[celdas.Length];
                h.espejo[r] = new Bitmap[celdas.Length];

                for (int c = 0; c < celdas.Length; c++)
                {
                    string[] p = celdas[c].Split(',');
                    Rectangle rect = new Rectangle(
                        int.Parse(p[0]), int.Parse(p[1]),
                        int.Parse(p[2]), int.Parse(p[3]));
                    int ax = p.Length > 4 ? int.Parse(p[4]) : rect.Width / 2;   // ancla horizontal (pies/cuerpo)
                    if (ax < 0) ax = 0; if (ax > rect.Width) ax = rect.Width;

                    rect.Intersect(new Rectangle(0, 0, origen.Width, origen.Height));
                    if (rect.Width < 1 || rect.Height < 1) { rect = new Rectangle(0, 0, 1, 1); ax = 0; }

                    // Se centra el ancla en el recorte: así el personaje no "tiembla" al cambiar de frame.
                    int semi = Math.Max(1, Math.Max(ax, rect.Width - ax));
                    using (Bitmap recorte = new Bitmap(semi * 2, rect.Height, PixelFormat.Format32bppArgb))
                    {
                        using (Graphics gg = Graphics.FromImage(recorte))
                        {
                            gg.Clear(Color.Transparent);
                            gg.CompositingMode = CompositingMode.SourceCopy;
                            gg.InterpolationMode = InterpolationMode.NearestNeighbor;
                            gg.PixelOffsetMode = PixelOffsetMode.Half;
                            gg.DrawImage(origen, new Rectangle(semi - ax, 0, rect.Width, rect.Height), rect, GraphicsUnit.Pixel);
                        }
                        h.frames[r][c] = Escalar(recorte, escala);
                    }
                }
            }
            return h;
        }

        private static Bitmap Escalar(Bitmap src, float s)
        {
            int w = Math.Max(1, (int)Math.Round(src.Width * s));
            int hh = Math.Max(1, (int)Math.Round(src.Height * s));
            Bitmap b = new Bitmap(w, hh, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(b))
            {
                g.CompositingMode = CompositingMode.SourceCopy;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(src, new Rectangle(0, 0, w, hh), 0, 0, src.Width, src.Height, GraphicsUnit.Pixel);
            }
            return b;
        }

        public int N(int fila)
        {
            if (fila < 0 || fila >= frames.Length) return 1;
            return frames[fila].Length;
        }

        public Bitmap Get(int fila, int col, bool voltear)
        {
            if (fila < 0) fila = 0;
            if (fila >= frames.Length) fila = frames.Length - 1;
            int n = frames[fila].Length;
            col = ((col % n) + n) % n;

            if (!voltear) return frames[fila][col];

            if (espejo[fila][col] == null)
            {
                Bitmap b = (Bitmap)frames[fila][col].Clone();
                b.RotateFlip(RotateFlipType.RotateNoneFlipX);
                espejo[fila][col] = b;
            }
            return espejo[fila][col];
        }

        public void Dispose()
        {
            foreach (Bitmap[] fila in frames) foreach (Bitmap b in fila) if (b != null) b.Dispose();
            foreach (Bitmap[] fila in espejo) foreach (Bitmap b in fila) if (b != null) b.Dispose();
        }
    }

    // ==========================================================
    // DIBUJO RÁPIDO
    // ==========================================================
    internal static class Gfx
    {
        // 0..10 = opacidad, 11 = destello blanco, 12 = destello rojo
        private static readonly ImageAttributes[] attrs = Crear();

        public const int Blanco = 11;
        public const int Rojo = 12;

        private static ImageAttributes[] Crear()
        {
            ImageAttributes[] a = new ImageAttributes[13];
            for (int i = 0; i <= 10; i++)
            {
                ColorMatrix cm = new ColorMatrix();
                cm.Matrix33 = i / 10f;
                a[i] = new ImageAttributes();
                a[i].SetColorMatrix(cm);
            }
            ColorMatrix w = new ColorMatrix(new float[][]
            {
                new float[]{0.4f,0,0,0,0},
                new float[]{0,0.4f,0,0,0},
                new float[]{0,0,0.4f,0,0},
                new float[]{0,0,0,1,0},
                new float[]{0.6f,0.6f,0.6f,0,1}
            });
            a[11] = new ImageAttributes();
            a[11].SetColorMatrix(w);
            ColorMatrix r = new ColorMatrix(new float[][]
            {
                new float[]{0.6f,0,0,0,0},
                new float[]{0,0.35f,0,0,0},
                new float[]{0,0,0.35f,0,0},
                new float[]{0,0,0,1,0},
                new float[]{0.55f,0,0,0,1}
            });
            a[12] = new ImageAttributes();
            a[12].SetColorMatrix(r);
            return a;
        }

        // Dibuja con los pies (centro-abajo) en (x, y)
        public static void Pies(Graphics g, Bitmap b, float x, float y, int attr)
        {
            Rectangle r = new Rectangle((int)(x - b.Width / 2f), (int)(y - b.Height), b.Width, b.Height);
            Dibujar(g, b, r, attr);
        }

        // Dibuja centrado en (x, y)
        public static void Centro(Graphics g, Bitmap b, float x, float y, int attr)
        {
            Rectangle r = new Rectangle((int)(x - b.Width / 2f), (int)(y - b.Height / 2f), b.Width, b.Height);
            Dibujar(g, b, r, attr);
        }

        // Caché de variantes con transparencia/tinte: se generan UNA vez y luego se dibujan sin ImageAttributes (mucho más rápido)
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Bitmap, Bitmap[]> variantes =
            new System.Runtime.CompilerServices.ConditionalWeakTable<Bitmap, Bitmap[]>();

        private static Bitmap Variante(Bitmap b, int attr)
        {
            Bitmap[] v;
            if (!variantes.TryGetValue(b, out v)) { v = new Bitmap[attrs.Length]; variantes.Add(b, v); }
            if (v[attr] == null)
            {
                Bitmap nb = new Bitmap(b.Width, b.Height, PixelFormat.Format32bppPArgb);
                using (Graphics gg = Graphics.FromImage(nb))
                {
                    gg.CompositingMode = CompositingMode.SourceCopy;
                    gg.DrawImage(b, new Rectangle(0, 0, b.Width, b.Height), 0, 0, b.Width, b.Height, GraphicsUnit.Pixel, attrs[attr]);
                }
                v[attr] = nb;
            }
            return v[attr];
        }

        public static void Dibujar(Graphics g, Bitmap b, Rectangle r, int attr)
        {
            if (attr < 0 || attr == 10) g.DrawImage(b, r);
            else g.DrawImage(Variante(b, attr), r);
        }

        // Resplandor suave reutilizable
        public static Bitmap Resplandor(Color c, int radio)
        {
            Bitmap b = new Bitmap(radio * 2, radio * 2, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(b))
            using (GraphicsPath gp = new GraphicsPath())
            {
                gp.AddEllipse(0, 0, radio * 2 - 1, radio * 2 - 1);
                using (PathGradientBrush pg = new PathGradientBrush(gp))
                {
                    pg.CenterColor = Color.FromArgb(150, c);
                    pg.SurroundColors = new Color[] { Color.FromArgb(0, c) };
                    g.FillPath(pg, gp);
                }
            }
            return b;
        }
    }
}
