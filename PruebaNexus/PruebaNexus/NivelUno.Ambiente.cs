using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace PruebaNexus
{
    // ==========================================================
    // AMBIENTE VIVO: río que fluye, ondas, viento en árboles y juncos,
    // luciérnagas, polen, hojas que caen, niebla, rayos de luz y viñeta.
    // ==========================================================
    internal sealed partial class NivelUno
    {
        private struct Raya { public float Base, Lat, Vel, Alfa, Ancho; public int Len; }

        private Raya[] rayas;
        private float[] rioNx, rioNy;
        private PointF[] ondas; private float[] ondaFase;
        private float[] lucAmpX, lucAmpY, lucVel, lucParp; private int[] lucColor;
        private PointF[] motas; private float[] motaFase;
        private PointF[] hojas2; private float[] hojaFase;
        private Bitmap glowLuz3, nieblaBmp, vignette, rayosBmp;
        private int rayW, rayH;
        private int vigW, vigH;

        private void ConstruirAmbiente()
        {
            Random r = new Random(77);
            int n = rioPts.Length;
            rioNx = new float[n]; rioNy = new float[n];
            for (int i = 0; i < n; i++)
            {
                PointF a = rioPts[Math.Max(0, i - 1)], b = rioPts[Math.Min(n - 1, i + 1)];
                float tx = b.X - a.X, ty = b.Y - a.Y, l = (float)Math.Sqrt(tx * tx + ty * ty) + 0.001f;
                rioNx[i] = -ty / l; rioNy[i] = tx / l;
            }

            // rayitas de corriente que se deslizan río abajo
            rayas = n > 12 ? new Raya[380] : new Raya[0];
            for (int i = 0; i < rayas.Length; i++)
            {
                rayas[i].Base = (float)(r.NextDouble() * (n - 10));
                rayas[i].Lat = r.Next(-46, 47);
                rayas[i].Vel = 1.4f + (float)r.NextDouble() * 3.2f;
                rayas[i].Alfa = 70 + r.Next(150);
                rayas[i].Ancho = r.Next(2) == 0 ? 1.6f : 2.6f;
                rayas[i].Len = r.Next(2, 6);
            }

            // ondas que nacen y se expanden en el agua
            int no = 0;
            ondas = new PointF[90]; ondaFase = new float[90];
            for (int t = 0; t < 4000 && no < 90; t++)
            {
                float x = r.Next(0, W), y = r.Next(0, H);
                if (!EnAgua(x, y) || EnPuente(x, y)) continue;
                ondas[no] = new PointF(x, y); ondaFase[no] = (float)r.NextDouble(); no++;
            }
            if (no < 90) { Array.Resize(ref ondas, no); Array.Resize(ref ondaFase, no); }

            // luciérnagas: la mayoría cerca del agua y de las flores
            int nl = 170;
            luciernagas = new PointF[nl]; lucFase = new float[nl];
            lucAmpX = new float[nl]; lucAmpY = new float[nl]; lucVel = new float[nl]; lucParp = new float[nl]; lucColor = new int[nl];
            for (int i = 0; i < nl; i++)
            {
                if (glintsAgua != null && glintsAgua.Length > 0 && r.Next(100) < 55)
                {
                    PointF q = glintsAgua[r.Next(glintsAgua.Length)];
                    luciernagas[i] = new PointF(q.X + r.Next(-110, 111), q.Y + r.Next(-110, 111));
                }
                else luciernagas[i] = new PointF(r.Next(60, W - 60), r.Next(120, H - 60));
                lucFase[i] = (float)(r.NextDouble() * 6.28);
                lucAmpX[i] = 18 + r.Next(50); lucAmpY[i] = 12 + r.Next(36);
                lucVel[i] = 0.5f + (float)r.NextDouble() * 0.9f;
                lucParp[i] = 1.2f + (float)r.NextDouble() * 2.2f;
                int c = r.Next(100);
                lucColor[i] = c < 55 ? 0 : (c < 85 ? 1 : 2);
            }

            motas = new PointF[170]; motaFase = new float[170];
            for (int i = 0; i < motas.Length; i++) { motas[i] = new PointF(r.Next(0, W), r.Next(200, H)); motaFase[i] = (float)r.NextDouble(); }
            hojas2 = new PointF[48]; hojaFase = new float[48];
            for (int i = 0; i < hojas2.Length; i++) { hojas2[i] = new PointF(r.Next(0, 4000), r.Next(0, 3000)); hojaFase[i] = (float)r.NextDouble(); }

            glowLuz3 = Gfx.Resplandor(lucCol[2], 24);
            using (Bitmap nb = Gfx.Resplandor(Color.FromArgb(190, 210, 255), 128))
            {
                nieblaBmp = new Bitmap(900, 380, PixelFormat.Format32bppPArgb);   // ya a su tamaño final: se dibuja sin escalar
                using (Graphics gn = Graphics.FromImage(nieblaBmp)) { gn.InterpolationMode = InterpolationMode.HighQualityBicubic; gn.DrawImage(nb, 0, 0, 900, 380); }
            }
        }

        private readonly PointF[] ptsSway = new PointF[3];

        private bool EnPuente(float x, float y)
        {
            foreach (float[] pu in Puentes)
            {
                float ca = (float)Math.Cos(pu[2]), sa = (float)Math.Sin(pu[2]);
                float dx = x - pu[0], dy = y - pu[1];
                float u = dx * ca + dy * sa, v = -dx * sa + dy * ca;
                if (Math.Abs(u) < pu[3] / 2f + 6f && Math.Abs(v) < pu[4] / 2f + 10f) return true;
            }
            return false;
        }

        private static float Mod(float a, float m)
        {
            float r = a % m;
            return r < 0 ? r + m : r;
        }

        // ---------------------------------------------------------- agua
        private void DibujarAguaAnimada(Graphics g)
        {
            SmoothingMode sm = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            DibujarRioAnimado(g);
            DibujarOndas(g);
            g.SmoothingMode = sm;
            DibujarDestellosAgua(g);
        }

        private void DibujarRioAnimado(Graphics g)
        {
            if (rayas == null || rayas.Length == 0) return;
            int N = rioPts.Length - 1;
            using (Pen p = new Pen(Color.White, 2f))
            {
                p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                for (int i = 0; i < rayas.Length; i++)
                {
                    Raya ry = rayas[i];
                    float al = ry.Alfa * (0.55f + 0.45f * (float)Math.Sin(tiempo * 2.6f + ry.Base * 1.9f));
                    if (al < 14) continue;
                    float pos = (ry.Base + tiempo * ry.Vel) % (N - 8);
                    p.Color = Color.FromArgb((int)al, aguaCols[6]);
                    p.Width = ry.Ancho;
                    bool hayPrev = false; float ox = 0, oy = 0;
                    for (int k = 0; k <= ry.Len; k++)
                    {
                        float q = pos + k * 0.55f;
                        int idx = (int)q; float fr = q - idx;
                        float wx = rioPts[idx].X + (rioPts[idx + 1].X - rioPts[idx].X) * fr + rioNx[idx] * ry.Lat;
                        float wy = rioPts[idx].Y + (rioPts[idx + 1].Y - rioPts[idx].Y) * fr + rioNy[idx] * ry.Lat;
                        float sx = wx - camX, sy = wy - camY;
                        if (k == 0 && (sx < -60 || sx > Width + 60 || sy < -60 || sy > Height + 60)) break;
                        bool puente = EnPuente(wx, wy);
                        if (!puente && hayPrev) g.DrawLine(p, ox, oy, sx, sy);
                        hayPrev = !puente; ox = sx; oy = sy;
                    }
                }
            }
        }

        private void DibujarOndas(Graphics g)
        {
            if (ondas == null) return;
            using (Pen p = new Pen(Color.White, 1.5f))
                for (int i = 0; i < ondas.Length; i++)
                {
                    float sx = ondas[i].X - camX, sy = ondas[i].Y - camY;
                    if (sx < -40 || sx > Width + 40 || sy < -40 || sy > Height + 40) continue;
                    float ph = (tiempo * 0.36f + ondaFase[i]) % 1f;
                    float rad = 3f + ph * 22f;
                    p.Color = Color.FromArgb((int)(150 * (1f - ph)), 200, 240, 255);
                    g.DrawEllipse(p, sx - rad, sy - rad * 0.5f, rad * 2f, rad);
                    if (ph > 0.3f)
                    {
                        float r2 = rad * 0.55f;
                        g.DrawEllipse(p, sx - r2, sy - r2 * 0.5f, r2 * 2f, r2);
                    }
                }
        }

        // ---------------------------------------------------------- viento
        private static float AmpViento(int id)
        {
            switch (id)
            {
                case Arte.ARB_ROBLE: case Arte.ARB_AZUL: case Arte.ARB_DORADO: return 5f;
                case Arte.ARB_PINO: return 3.2f;
                case Arte.ARB_SAUCE: return 8f;
                case Arte.ARB_SECO: return 1.6f;
                case Arte.ARBUSTO: case Arte.ARBUSTO_FLOR: return 2.4f;
                case Arte.HELECHO: return 3.2f;
                case Arte.JUNCOS: return 5.5f;
                default: return 0f;
            }
        }

        // dibuja un objeto con la base fija y la copa meciéndose con el viento
        private void DibujarMeciendo(Graphics g, Bitmap b, float sx, float sy, float amp, float fase)
        {
            float w = b.Width, h = b.Height;
            float dx = (float)Math.Sin(tiempo * 1.3f + fase) * amp + (float)Math.Sin(tiempo * 2.7f + fase * 1.7f) * amp * 0.25f;
            float x0 = sx - w / 2f, y0 = sy - h;
            ptsSway[0] = new PointF(x0 + dx, y0); ptsSway[1] = new PointF(x0 + w + dx, y0); ptsSway[2] = new PointF(x0, y0 + h);
            PointF[] pts = ptsSway;
            InterpolationMode im = g.InterpolationMode;
            g.InterpolationMode = InterpolationMode.Bilinear;
            g.DrawImage(b, pts);
            g.InterpolationMode = im;
        }

        // ---------------------------------------------------------- luciérnagas
        private void DibujarLuciernagas(Graphics g)
        {
            if (luciernagas == null) return;
            for (int i = 0; i < luciernagas.Length; i++)
            {
                float f = lucFase[i], v = lucVel[i];
                float wx = luciernagas[i].X + (float)Math.Sin(tiempo * v + f) * lucAmpX[i] + (float)Math.Sin(tiempo * v * 2.3f + f * 2f) * lucAmpX[i] * 0.25f;
                float wy = luciernagas[i].Y + (float)Math.Cos(tiempo * v * 0.8f + f * 1.3f) * lucAmpY[i];
                float sx = wx - camX, sy = wy - camY;
                if (sx < -30 || sx > Width + 30 || sy < -30 || sy > Height + 30) continue;
                float k = (float)Math.Sin(tiempo * lucParp[i] + f * 3f);   // parpadeo: se enciende y se apaga
                if (k < -0.2f) continue;
                float br = (k + 0.2f) / 1.2f;
                Bitmap gl = lucColor[i] == 0 ? glowLuz : (lucColor[i] == 1 ? glowLuz2 : glowLuz3);
                Gfx.Centro(g, gl, sx, sy, 1 + (int)(8f * br));
                if (br > 0.3f) g.FillRectangle(Brushes.White, sx - 1f, sy - 1f, 2f, 2f);
            }
        }

        // ---------------------------------------------------------- capa superior
        private void DibujarAmbienteSuperior(Graphics g, int vw, int vh)
        {
            if (motas == null) return;

            // niebla baja que se desplaza lentamente
            for (int i = 0; i < 6; i++)
            {
                float wx = ((i * 700f + tiempo * (9f + i * 3f)) % (W + 800f)) - 400f;
                float wy = 380f + i * 320f + (float)Math.Sin(i * 2f + tiempo * 0.1f) * 60f;
                float sx = wx - camX, sy = wy - camY;
                if (sx < -520 || sx > vw + 520 || sy < -260 || sy > vh + 260) continue;
                Gfx.Dibujar(g, nieblaBmp, new Rectangle((int)sx - 450, (int)sy - 190, 900, 380), 3);
            }

            SmoothingMode sm = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // polen y motas mágicas que suben
            using (SolidBrush sb = new SolidBrush(Color.White))
                for (int i = 0; i < motas.Length; i++)
                {
                    float f = motaFase[i];
                    float ph = (tiempo * 0.06f * motaVel + f) % 1f;
                    float sx = motas[i].X + (float)Math.Sin(tiempo * 0.7f + f * 9f) * 14f - camX;
                    float sy = motas[i].Y - ph * 240f - camY;
                    if (sx < -10 || sx > vw + 10 || sy < -10 || sy > vh + 10) continue;
                    sb.Color = Color.FromArgb((int)(170 * Math.Sin(ph * Math.PI)), motaCol);
                    g.FillEllipse(sb, sx, sy, 2.6f, 2.6f);
                }

            // hojas y pétalos que caen mecidos por el viento
            float spanW = vw + 160f, spanH = vh + 160f;
            using (SolidBrush sb = new SolidBrush(Color.White))
                for (int i = 0; i < hojas2.Length; i++)
                {
                    float f = hojaFase[i];
                    float wx = hojas2[i].X + tiempo * 22f + (float)Math.Sin(tiempo * 1.6f + f * 7f) * 26f;
                    float wy = hojas2[i].Y + tiempo * (34f + (i % 5) * 7f);
                    float sx = Mod(wx - camX + 80f, spanW) - 80f, sy = Mod(wy - camY + 80f, spanH) - 80f;
                    sb.Color = colHoja[i % colHoja.Length];
                    GraphicsState st = g.Save();
                    g.TranslateTransform(sx, sy);
                    g.RotateTransform((tiempo * (1.5f + (i % 3)) + f * 6f) * 57.2958f);
                    g.FillEllipse(sb, -4f, -2f, 8f, 4f);
                    g.Restore(st);
                }

            g.SmoothingMode = sm;

            // rayos de luz (imagen cacheada que se desliza despacio)
            if (rayosBmp == null || rayW != vw || rayH != vh)
            {
                if (rayosBmp != null) rayosBmp.Dispose();
                rayW = vw; rayH = vh;
                rayosBmp = new Bitmap(vw + 160, vh, PixelFormat.Format32bppPArgb);
                using (Graphics gr = Graphics.FromImage(rayosBmp))
                {
                    gr.SmoothingMode = SmoothingMode.AntiAlias;
                    for (int i = 0; i < 5; i++)
                    {
                        float x0 = 80 + i * vw * 0.26f, w = 70f + i * 18f, hh = vh * 0.9f, inc = 220f;
                        PointF[] pts = { new PointF(x0, 0), new PointF(x0 + w, 0), new PointF(x0 + w - inc, hh), new PointF(x0 - inc, hh) };
                        using (LinearGradientBrush lg = new LinearGradientBrush(new RectangleF(0, 0, 10, hh), Color.FromArgb(34, 200, 240, 255), Color.FromArgb(0, 200, 240, 255), 90f))
                            gr.FillPolygon(lg, pts);
                    }
                }
            }
            g.DrawImage(rayosBmp, -80f + (float)Math.Sin(tiempo * 0.2f) * 50f - (camX * 0.05f) % 40f, 0f);

            // viñeta suave para dar atmósfera
            if (vignette == null || vigW != vw || vigH != vh)
            {
                if (vignette != null) vignette.Dispose();
                vigW = vw; vigH = vh;
                vignette = new Bitmap(vw, vh, PixelFormat.Format32bppPArgb);
                using (Graphics gv = Graphics.FromImage(vignette))
                using (GraphicsPath gp = new GraphicsPath())
                {
                    gp.AddEllipse(vw / 2f - vw * 0.95f, vh / 2f - vh * 0.95f, vw * 1.9f, vh * 1.9f);
                    using (PathGradientBrush pg = new PathGradientBrush(gp))
                    {
                        pg.CenterColor = Color.FromArgb(0, 4, 8, 24);
                        pg.SurroundColors = new Color[] { Color.FromArgb(210, 4, 8, 24) };
                        pg.FocusScales = new PointF(0.4f, 0.4f);
                        gv.FillRectangle(pg, 0, 0, vw, vh);
                    }
                }
            }
            g.DrawImage(vignette, 0, 0, vw, vh);
        }
    }
}
