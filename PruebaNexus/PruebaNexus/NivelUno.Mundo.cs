using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace PruebaNexus
{
    internal sealed partial class NivelUno
    {
        // ---------- agua (río + estanques) ----------
        private const int AC = 16;                       // tamaño de celda de la máscara de agua
        private int AW, AH;
        private bool[,] agua;
        private PointF[] rioPts;
        private PointF[] caminoPts;
        private PointF[] luciernagas, glintsAgua;
        private float[] lucFase, glintFase;
        private Bitmap glowLuz, glowLuz2;

        // ---------- datos del nivel (los rellena ConfigurarNivel) ----------
        private PointF[] RioBase;
        private float[][] Estanques, Islas, Puentes, SelloPos, AnomPos, ZonasLibres;

        // ==========================================================
        // AGUA: máscara de colisión
        // ==========================================================
        private void MarcarAgua(float cx, float cy, float rx, float ry)
        {
            int x0 = Math.Max(0, (int)((cx - rx) / AC)), x1 = Math.Min(AW - 1, (int)((cx + rx) / AC));
            int y0 = Math.Max(0, (int)((cy - ry) / AC)), y1 = Math.Min(AH - 1, (int)((cy + ry) / AC));
            for (int i = x0; i <= x1; i++)
                for (int j = y0; j <= y1; j++)
                {
                    float dx = (i * AC + AC / 2f - cx) / rx, dy = (j * AC + AC / 2f - cy) / ry;
                    if (dx * dx + dy * dy <= 1f) agua[i, j] = true;
                }
        }

        private void ConstruirAgua()
        {
            AW = W / AC + 2; AH = H / AC + 2;
            agua = new bool[AW, AH];
            for (int i = 0; i < rioPts.Length; i++) MarcarAgua(rioPts[i].X, rioPts[i].Y, 52f, 52f);
            foreach (float[] e in Estanques) MarcarAgua(e[0], e[1], e[2] - 14f, e[3] - 12f);

            // las islas y los puentes dejan tierra firme
            foreach (float[] e in Islas)
            {
                int x0 = Math.Max(0, (int)((e[0] - e[2]) / AC)), x1 = Math.Min(AW - 1, (int)((e[0] + e[2]) / AC));
                int y0 = Math.Max(0, (int)((e[1] - e[3]) / AC)), y1 = Math.Min(AH - 1, (int)((e[1] + e[3]) / AC));
                for (int i = x0; i <= x1; i++)
                    for (int j = y0; j <= y1; j++)
                    {
                        float dx = (i * AC + AC / 2f - e[0]) / e[2], dy = (j * AC + AC / 2f - e[1]) / e[3];
                        if (dx * dx + dy * dy <= 1f) agua[i, j] = false;
                    }
            }
            foreach (float[] pu in Puentes)
            {
                float ca = (float)Math.Cos(pu[2]), sa = (float)Math.Sin(pu[2]);
                for (int i = 0; i < AW; i++)
                    for (int j = 0; j < AH; j++)
                    {
                        float dx = i * AC + AC / 2f - pu[0], dy = j * AC + AC / 2f - pu[1];
                        float u = dx * ca + dy * sa, v = -dx * sa + dy * ca;
                        if (Math.Abs(u) <= pu[3] / 2f && Math.Abs(v) <= pu[4] / 2f) agua[i, j] = false;
                    }
            }
        }

        private bool CercaDePuente(float x, float y, float d)
        {
            foreach (float[] pu in Puentes) { float dx = x - pu[0], dy = y - pu[1]; if (dx * dx + dy * dy < d * d) return true; }
            return false;
        }

        private bool EnAgua(float x, float y)
        {
            int i = (int)(x / AC), j = (int)(y / AC);
            if (x < 0 || y < 0 || i >= AW || j >= AH) return false;
            return agua[i, j];
        }

        private bool CercaDeAgua(float x, float y, float m)
        {
            return EnAgua(x, y) || EnAgua(x - m, y) || EnAgua(x + m, y) || EnAgua(x, y - m) || EnAgua(x, y + m) ||
                   EnAgua(x - m, y - m) || EnAgua(x + m, y - m) || EnAgua(x - m, y + m) || EnAgua(x + m, y + m);
        }

        // ==========================================================
        // CONSTRUCCIÓN ÚNICA DEL MUNDO (decorado, colisiones, fondo)
        // ==========================================================
        private static bool EsArbol(int i) { return i >= Arte.ARB_ROBLE && i <= Arte.ARB_DORADO; }

        private int TipoArbol() { return arbolesTema[rnd.Next(arbolesTema.Length)]; }

        private void AddArbol(float x, float y)
        {
            if (CercaDeAgua(x, y, 46f)) return;
            RectangleF ar = arena; ar.Inflate(20, 20);
            if (ar.Contains(x, y - 40)) return;
            AddProp(TipoArbol(), x, y, false);
        }

        private void Mapa1()
        {
            // --- Arena del jefe: muro sur con la Puerta Rúnica ---
            for (float x = 2262; x < 3200; x += 108)
            {
                if (Math.Abs(x - GateX) < 60) continue;
                AddProp(Arte.MURO, x, GateY, false);
            }
            AddProp(Arte.ARCO, GateX, GateY, false);
            muroPuerta = new RectangleF(GateX - 44, GateY - 24, 88, 26);
            muros.Add(muroPuerta);

            // límite oeste de la arena: árboles espesos
            for (float y = 150; y < GateY; y += 88)
                AddArbol(2250 + rnd.Next(-12, 12), y);

            // columnas, cristales y braseros del campo de batalla
            float[][] cubiertas =
            {
                new float[]{2420,260,Arte.PILAR}, new float[]{3060,260,Arte.PILAR},
                new float[]{2420,620,Arte.PILAR}, new float[]{3060,620,Arte.PILAR},
                new float[]{2600,170,Arte.MONOLITO}, new float[]{2920,170,Arte.MONOLITO_B},
                new float[]{2520,470,Arte.CRIS_CIAN}, new float[]{3000,470,Arte.CRIS_GRANDE},
                new float[]{2680,640,Arte.BRASERO}, new float[]{2840,640,Arte.BRASERO},
                new float[]{2400,440,Arte.CRIS_VIO}, new float[]{3100,420,Arte.LINTERNA}
            };
            foreach (float[] c in cubiertas) AddProp((int)c[2], c[0], c[1], false);

            // --- Campamento bandido ---
            AddProp(Arte.TIENDA, 850, 1478, false); AddProp(Arte.TIENDA, 1165, 1520, false);
            AddProp(Arte.FOGATA, 1000, 1548, false);
            AddProp(Arte.BRASERO, 930, 1500, false); AddProp(Arte.BRASERO, 1070, 1500, false);
            AddProp(Arte.ESTANDARTE, 960, 1436, false); AddProp(Arte.ESTANDARTE, 1060, 1436, false);
            AddProp(Arte.CAJAS, 870, 1612, false); AddProp(Arte.CAJAS, 1130, 1655, false);
            AddProp(Arte.ARB_SECO, 830, 1560, false);
            AddProp(Arte.RUNA_SUELO, 1000, 1570, true);

            // --- Claro del hada ---
            AddProp(Arte.ORBE, 1340, 1000, false); AddProp(Arte.CRIS_VIO, 1700, 1150, false);
            AddProp(Arte.CRIS_CIAN, 1330, 1170, false); AddProp(Arte.BRASERO, 1650, 990, false);
            AddProp(Arte.RUNA_SUELO, CageX, CageY + 10, true);
            for (int i = 0; i < 46; i++)
            {
                double a = rnd.NextDouble() * Math.PI * 2, d = Math.Sqrt(rnd.NextDouble()) * 330;
                float fx = CageX + (float)Math.Cos(a) * (float)d, fy = CageY + 40 + (float)Math.Sin(a) * (float)d * 0.7f;
                if (DistCamino(fx, fy) < 70 || CercaDeAgua(fx, fy, 30f)) continue;
                int[] fl = { Arte.FLORES_CIAN, Arte.FLORES_ROSA, Arte.CAMPANILLAS, Arte.FLORES_ORO };
                AddProp(fl[rnd.Next(fl.Length)], fx, fy, true);
            }
            AddProp(Arte.SETAS_A, 1390, 1120, false); AddProp(Arte.SETAS_R, 1620, 1170, false);

            // --- Sendero de los centauros ---
            AddProp(Arte.MURO, 2050, 1250, false); AddProp(Arte.MURO, 2270, 1480, false);
            AddProp(Arte.MONOLITO, 2400, 1380, false); AddProp(Arte.PILAR, 2000, 1500, false);
            AddProp(Arte.PILAR, 2230, 1170, false); AddProp(Arte.ARB_SECO, 2120, 1180, false);

            // --- Sellos ---
            foreach (float[] s in SelloPos)
            {
                AddProp(Arte.RUNA_SUELO, s[0], s[1] + 4, true);
                AddProp(Arte.MONOLITO, s[0] - 120, s[1] + 40, false);
                AddProp(rnd.Next(2) == 0 ? Arte.CRIS_CIAN : Arte.CRIS_VIO, s[0] + 120, s[1] + 30, false);
            }
            foreach (float[] a in AnomPos)
                AddProp(Arte.CRIS_VIO, a[0] + (rnd.Next(2) == 0 ? -1 : 1) * (a[2] + 20), a[1] - 10, false);

            FarolesPuentes(Arte.LINTERNA);
        }

        private void ConstruirEstatico()
        {
            rnd = new Random(2024 + nivelNum * 17);
            Arte.Construir();
            glowLuz = Gfx.Resplandor(lucCol[0], 24);
            glowLuz2 = Gfx.Resplandor(lucCol[1], 24);

            caminoPts = Spline(ruta, 14).ToArray();
            rioPts = RioBase != null ? Spline(RioBase, 12).ToArray() : new PointF[0];
            ConstruirAgua();

            miniRuta = new PointF[caminoPts.Length];
            for (int i = 0; i < caminoPts.Length; i++)
                miniRuta[i] = new PointF(caminoPts[i].X * MW / W, caminoPts[i].Y * MH / H);

            switch (nivelNum)
            {
                case 1: Mapa1(); break;
                case 2: Mapa2(); break;
                case 3: Mapa3(); break;
                default: Mapa4(); break;
            }

            // --- Decoración junto al camino ---
            int[][] adornosPorNivel =
            {
                new int[] { Arte.LINTERNA, Arte.MONOLITO, Arte.BRASERO, Arte.CRIS_CIAN, Arte.ORBE, Arte.PILAR, Arte.LINTERNA, Arte.MONOLITO_B },
                new int[] { Arte.ANTORCHA, Arte.HONGO_G, Arte.MONOLITO_B, Arte.HUESOS, Arte.ANTORCHA },
                new int[] { Arte.LINTERNA, Arte.COL_MARINA, Arte.CORAL, Arte.PERLA, Arte.CORAL2 },
                new int[] { Arte.BRASERO_R, Arte.ROCA_OBS, Arte.COL_OBS, Arte.CRIS_FUEGO, Arte.BRASERO_R }
            };
            int[] adornos = adornosPorNivel[nivelNum - 1];
            for (int i = 6; i < caminoPts.Length - 6; i += 13)
            {
                float lado = (i / 13) % 2 == 0 ? 1 : -1;
                float ax = caminoPts[i].X + lado * 105, ay = caminoPts[i].Y + 20;
                if (ZonaOcupada(ax, ay, 40) || CercaDeAgua(ax, ay, 40f)) continue;
                AddProp(adornos[rnd.Next(adornos.Length)], ax, ay, false);
            }

            // --- Bosque: borde del mapa (los árboles solo rodean el mapa: el centro queda despejado) ---
            for (float x = 90; x < W - 60; x += 100)
            {
                AddArbol(x + rnd.Next(-20, 20), 130 + rnd.Next(0, 60));
                AddArbol(x + rnd.Next(-20, 20), H - 40 - rnd.Next(0, 50));
            }
            for (float y = 300; y < H - 120; y += 100)
            {
                AddArbol(70 + rnd.Next(-20, 40), y + rnd.Next(-20, 20));
                AddArbol(W - 70 + rnd.Next(-40, 20), y + rnd.Next(-20, 20));
            }
            // --- Árboles sueltos: pocos, muy separados, lejos del camino ---
            int colocados = 0, intentos = 0;
            while (colocados < cantArboles && intentos < 7000)
            {
                intentos++;
                float x = rnd.Next(160, W - 160), y = rnd.Next(300, H - 120);
                if (ZonaOcupada(x, y, 150)) continue;
                if (CercaDeArbol(x, y, 190)) continue;
                if (CercaDeAgua(x, y, 70f)) continue;
                RectangleF ar = arena; ar.Inflate(40, 80);
                if (ar.Contains(x, y)) continue;
                AddProp(TipoArbol(), x, y, false);
                colocados++;
            }

            // --- Vegetación baja y rocas ---
            colocados = 0; intentos = 0;
            while (colocados < cantBajos && intentos < 4000)
            {
                intentos++;
                float x = rnd.Next(120, W - 120), y = rnd.Next(240, H - 80);
                if (ZonaOcupada(x, y, 0) || CercaDeAgua(x, y, 44f)) continue;
                RectangleF ar = arena; ar.Inflate(30, 60);
                if (ar.Contains(x, y)) continue;
                AddProp(bajosTema[rnd.Next(bajosTema.Length)], x, y, false);
                colocados++;
            }

            // --- Juncos y nenúfares (agua; no en el volcán) ---
            if (nivelNum != 4)
            {
                for (int i = 4; i < rioPts.Length - 4; i += 3)
                {
                    float tx = rioPts[i + 1].X - rioPts[i - 1].X, ty = rioPts[i + 1].Y - rioPts[i - 1].Y;
                    float tl = (float)Math.Sqrt(tx * tx + ty * ty) + 0.001f;
                    float nx = -ty / tl, ny = tx / tl;
                    for (int lado = -1; lado <= 1; lado += 2)
                    {
                        float d = 66f + rnd.Next(0, 18);
                        float jx = rioPts[i].X + nx * d * lado, jy = rioPts[i].Y + ny * d * lado;
                        if (jy < 120 || jy > H - 40 || EnAgua(jx, jy) || CercaDePuente(jx, jy, 170)) continue;
                        if (rnd.Next(100) < 70) AddProp(Arte.JUNCOS, jx, jy, false);
                    }
                }
                foreach (float[] e in Estanques)
                    for (int k = 0; k < 14; k++)
                    {
                        double a = k * Math.PI * 2 / 14 + rnd.NextDouble() * 0.3;
                        float jx = e[0] + (float)Math.Cos(a) * (e[2] + 4), jy = e[1] + (float)Math.Sin(a) * (e[3] + 4);
                        if (!EnAgua(jx, jy) && !CercaDePuente(jx, jy, 150) && rnd.Next(100) < 75) AddProp(Arte.JUNCOS, jx, jy, false);
                    }
                for (int i = 6; i < rioPts.Length - 6; i += 4)
                {
                    float lx = rioPts[i].X + rnd.Next(-30, 31), ly = rioPts[i].Y + rnd.Next(-30, 31);
                    if (EnAgua(lx, ly)) AddProp(Arte.NENUFAR, lx, ly, true);
                }
                foreach (float[] e in Estanques)
                    for (int k = 0; k < (e[2] > 400 ? 30 : 7); k++)
                    {
                        float lx = e[0] + rnd.Next(-(int)e[2] + 40, (int)e[2] - 40), ly = e[1] + rnd.Next(-(int)e[3] + 30, (int)e[3] - 30);
                        if (EnAgua(lx, ly) && !CercaDePuente(lx, ly, 100)) AddProp(Arte.NENUFAR, lx, ly, true);
                    }
            }

            // --- Detalles pequeños horneados en el suelo ---
            for (int i = 0; i < 420; i++)
            {
                float x = rnd.Next(100, W - 100), y = rnd.Next(200, H - 60);
                if (DistCamino(x, y) < 70 || CercaDeAgua(x, y, 24f)) continue;
                int id = menudosTema[rnd.Next(menudosTema.Length)];
                if (id == Arte.RUNA_SUELO && rnd.Next(100) < 70) continue;
                AddProp(id, x, y, true);
            }

            // --- destellos de agua y ambiente animado ---
            List<PointF> gl = new List<PointF>();
            for (int i = 0; i < 900 && gl.Count < 260; i++)
            {
                float x = rnd.Next(0, W), y = rnd.Next(0, H);
                if (EnAgua(x, y)) gl.Add(new PointF(x, y));
            }
            glintsAgua = gl.ToArray(); glintFase = new float[glintsAgua.Length];
            for (int i = 0; i < glintFase.Length; i++) glintFase[i] = (float)(rnd.NextDouble() * 6.28);
            ConstruirAmbiente();
            ReconstruirMuros();

            HornearFondo();
        }

        private void AddProp(int i, float x, float y, bool baked)
        {
            props.Add(new Prop { I = i, X = x, Y = y, Baked = baked });
            if (baked) return;
            if (EsArbol(i))
            {
                if (i == Arte.ARB_SECO) muros.Add(new RectangleF(x - 16, y - 18, 32, 20));
                else muros.Add(new RectangleF(x - 24, y - 22, 48, 24));
                return;
            }
            switch (i)
            {
                case Arte.ARCO:
                    muros.Add(new RectangleF(x - 80, y - 24, 36, 26));
                    muros.Add(new RectangleF(x + 44, y - 24, 36, 26));
                    break;
                case Arte.MONOLITO: case Arte.MONOLITO_B: muros.Add(new RectangleF(x - 28, y - 16, 56, 18)); break;
                case Arte.PILAR: muros.Add(new RectangleF(x - 24, y - 14, 48, 16)); break;
                case Arte.MURO: muros.Add(new RectangleF(x - 54, y - 24, 108, 26)); break;
                case Arte.BRASERO: case Arte.ORBE: muros.Add(new RectangleF(x - 18, y - 14, 36, 16)); break;
                case Arte.CRIS_CIAN: case Arte.CRIS_VIO: muros.Add(new RectangleF(x - 30, y - 14, 60, 16)); break;
                case Arte.CRIS_GRANDE: muros.Add(new RectangleF(x - 50, y - 18, 100, 20)); break;
                case Arte.ROCA_G: muros.Add(new RectangleF(x - 52, y - 26, 104, 28)); break;
                case Arte.ROCA_M: muros.Add(new RectangleF(x - 30, y - 18, 60, 20)); break;
                case Arte.TIENDA: muros.Add(new RectangleF(x - 80, y - 30, 160, 32)); break;
                case Arte.CAJAS: muros.Add(new RectangleF(x - 44, y - 22, 88, 24)); break;
                case Arte.FOGATA: muros.Add(new RectangleF(x - 24, y - 16, 48, 18)); break;
                case Arte.TRONCO: muros.Add(new RectangleF(x - 56, y - 14, 112, 16)); break;
                case Arte.TOCON: muros.Add(new RectangleF(x - 22, y - 14, 44, 16)); break;
                case Arte.ESTANDARTE: muros.Add(new RectangleF(x - 10, y - 10, 20, 12)); break;
            }
        }

        private bool ZonaOcupada(float x, float y, float extra)
        {
            if (DistCamino(x, y) < 130 + extra * 0.2f) return true;
            foreach (float[] z in ZonasLibres)
            {
                float dx = x - z[0], dy = y - z[1];
                if (dx * dx + dy * dy < (z[2] + extra * 0.3f) * (z[2] + extra * 0.3f)) return true;
            }
            return false;
        }

        private bool CercaDeArbol(float x, float y, float d)
        {
            for (int i = 0; i < props.Count; i++)
            {
                Prop p = props[i];
                if (p.Baked || !EsArbol(p.I)) continue;
                float dx = x - p.X, dy = y - p.Y;
                if (dx * dx + dy * dy < d * d) return true;
            }
            return false;
        }

        private float DistCamino(float x, float y)
        {
            float best = float.MaxValue;
            for (int i = 0; i < caminoPts.Length; i++)
            {
                float dx = x - caminoPts[i].X, dy = y - caminoPts[i].Y;
                float d = dx * dx + dy * dy;
                if (d < best) best = d;
            }
            return (float)Math.Sqrt(best);
        }

        private static List<PointF> Spline(PointF[] p, int pasos)
        {
            List<PointF> r = new List<PointF>();
            for (int i = 0; i < p.Length - 1; i++)
            {
                PointF p0 = p[Math.Max(i - 1, 0)], p1 = p[i], p2 = p[i + 1], p3 = p[Math.Min(i + 2, p.Length - 1)];
                for (int s = 0; s < pasos; s++)
                {
                    float t = s / (float)pasos, t2 = t * t, t3 = t2 * t;
                    float x = 0.5f * ((2 * p1.X) + (-p0.X + p2.X) * t + (2 * p0.X - 5 * p1.X + 4 * p2.X - p3.X) * t2 + (-p0.X + 3 * p1.X - 3 * p2.X + p3.X) * t3);
                    float y = 0.5f * ((2 * p1.Y) + (-p0.Y + p2.Y) * t + (2 * p0.Y - 5 * p1.Y + 4 * p2.Y - p3.Y) * t2 + (-p0.Y + 3 * p1.Y - 3 * p2.Y + p3.Y) * t3);
                    r.Add(new PointF(x, y));
                }
            }
            r.Add(p[p.Length - 1]);
            return r;
        }

        // ==========================================================
        // FONDO MÁGICO (se dibuja UNA vez y luego solo se recorta)
        // ==========================================================
        private void HornearFondo()
        {
            bg = new Bitmap(W, H, PixelFormat.Format32bppPArgb);
            Color[] manchas = gManchas;
            Color[] niebla = gNiebla;

            using (Graphics g = Graphics.FromImage(bg))
            {
                g.Clear(gBase);

                // 1) parches de tono (hierba con relieve de color)
                for (int i = 0; i < 520; i++)
                {
                    float x = rnd.Next(-100, W + 100), y = rnd.Next(-100, H + 100), r = rnd.Next(110, 340);
                    Arte.Brillo(g, x, y, r, r * 0.72f, manchas[rnd.Next(manchas.Length)], rnd.Next(60, 130));
                }

                // 2) hierba: trazos cortos de varios verdes + destellos
                g.SmoothingMode = SmoothingMode.None;
                Pen[] hp = new Pen[gHierba.Length];
                for (int q = 0; q < hp.Length; q++) hp[q] = new Pen(Color.FromArgb(120, gHierba[q]));
                for (int i = 0; i < 100000; i++)
                {
                    float x = rnd.Next(W), y = rnd.Next(H);
                    g.DrawLine(hp[rnd.Next(hp.Length)], x, y, x + rnd.Next(-3, 4), y - rnd.Next(4, 11));
                }
                foreach (Pen p in hp) p.Dispose();
                using (SolidBrush br = new SolidBrush(Color.FromArgb(110, 190, 255, 230)))
                    for (int i = 0; i < 1800; i++) g.FillRectangle(br, rnd.Next(W), rnd.Next(H), 2, 2);

                // 3) niebla mágica de colores
                for (int i = 0; i < 70; i++)
                {
                    float x = rnd.Next(0, W), y = rnd.Next(0, H), r = rnd.Next(140, 380);
                    Arte.Brillo(g, x, y, r, r * 0.7f, niebla[rnd.Next(niebla.Length)], rnd.Next(24, 50));
                }

                g.SmoothingMode = SmoothingMode.AntiAlias;
                Bitmap gbase = Islas.Length > 0 ? bg.Clone(new Rectangle(0, 0, W, H), bg.PixelFormat) : null;
                DibujarAguaBase(g);
                if (gbase != null) { DibujarIslas(g, gbase); gbase.Dispose(); }
                DibujarArenaBase(g);
                DibujarCaminoBase(g);
                DibujarPuenteBase(g);
                g.SmoothingMode = SmoothingMode.None;

                // 4) decorado pequeño horneado, ordenado por Y
                List<Prop> horneados = new List<Prop>();
                foreach (Prop p in props) if (p.Baked) horneados.Add(p);
                horneados.Sort((a, b) => a.Y.CompareTo(b.Y));
                g.InterpolationMode = InterpolationMode.HighQualityBilinear;
                foreach (Prop p in horneados)
                {
                    Bitmap b = Arte.S[p.I];
                    if (Arte.EsPlano(p.I)) Gfx.Centro(g, b, p.X, p.Y, p.I == Arte.RUNA_SUELO ? 8 : -1);
                    else Gfx.Pies(g, b, p.X, p.Y, -1);
                }

                // 5) oscurecer los bordes del mundo
                int m = 260;
                Color oscuro = Color.FromArgb(215, bordeOsc), claro = Color.FromArgb(0, bordeOsc);
                using (LinearGradientBrush lg = new LinearGradientBrush(new Rectangle(0, 0, W, m), oscuro, claro, 90f)) g.FillRectangle(lg, 0, 0, W, m);
                using (LinearGradientBrush lg = new LinearGradientBrush(new Rectangle(0, H - m, W, m), claro, oscuro, 90f)) g.FillRectangle(lg, 0, H - m, W, m);
                using (LinearGradientBrush lg = new LinearGradientBrush(new Rectangle(0, 0, m, H), oscuro, claro, 0f)) g.FillRectangle(lg, 0, 0, m, H);
                using (LinearGradientBrush lg = new LinearGradientBrush(new Rectangle(W - m, 0, m, H), claro, oscuro, 0f)) g.FillRectangle(lg, W - m, 0, m, H);
            }

            // minimapa base
            miniBg = new Bitmap(MW, MH, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(miniBg))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBilinear;
                g.DrawImage(bg, new Rectangle(0, 0, MW, MH));
                using (SolidBrush br = new SolidBrush(Color.FromArgb(60, 6, 10, 34)))
                    g.FillRectangle(br, 0, 0, MW, MH);
                using (SolidBrush br = new SolidBrush(Color.FromArgb(150, 6, 26, 30)))
                    foreach (Prop p in props)
                        if (!p.Baked && EsArbol(p.I))
                            g.FillEllipse(br, p.X * MW / W - 3, (p.Y - 40) * MH / H - 3, 7, 7);
            }
        }

        private void DibujarAguaBase(Graphics g)
        {
            float[] anchos = { 176f, 150f, 132f, 120f, 94f, 60f, 26f };
            Color[] cols = aguaCols;
            for (int k = 0; k < anchos.Length && rioPts.Length > 1; k++)
            {
                using (Pen p = new Pen(cols[k], anchos[k]))
                {
                    p.StartCap = LineCap.Round; p.EndCap = LineCap.Round; p.LineJoin = LineJoin.Round;
                    g.DrawLines(p, rioPts);
                }
            }
            // corrientes brillantes a lo largo del río
            using (Pen p = new Pen(Color.FromArgb(90, 190, 245, 255), 2f))
            {
                p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                for (int s = 0; s < 70 && rioPts.Length > 20; s++)
                {
                    int a = rnd.Next(2, rioPts.Length - 16), n = rnd.Next(5, 14);
                    float off = rnd.Next(-40, 41);
                    PointF[] seg = new PointF[n];
                    for (int i = 0; i < n; i++)
                    {
                        PointF q0 = rioPts[a + i], q1 = rioPts[a + i + 1];
                        float tx = q1.X - q0.X, ty = q1.Y - q0.Y, tl = (float)Math.Sqrt(tx * tx + ty * ty) + 0.001f;
                        seg[i] = new PointF(q0.X - ty / tl * off, q0.Y + tx / tl * off);
                    }
                    g.DrawLines(p, seg);
                }
            }

            // espuma y guijarros en las orillas del río
            for (int i = 3; i < rioPts.Length - 3; i++)
            {
                float tx = rioPts[i + 1].X - rioPts[i - 1].X, ty = rioPts[i + 1].Y - rioPts[i - 1].Y;
                float tl = (float)Math.Sqrt(tx * tx + ty * ty) + 0.001f, nx = -ty / tl, ny = tx / tl;
                if (CercaDePuente(rioPts[i].X, rioPts[i].Y, 150f)) continue;
                for (int lado = -1; lado <= 1; lado += 2)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        float d = (54f + rnd.Next(0, 9)) * lado, ex = rioPts[i].X + nx * d + rnd.Next(-6, 7), ey = rioPts[i].Y + ny * d + rnd.Next(-6, 7);
                        using (SolidBrush sb = new SolidBrush(Color.FromArgb(rnd.Next(50, 110), 210, 245, 250)))
                            g.FillEllipse(sb, ex - 4, ey - 2, rnd.Next(5, 12), rnd.Next(3, 6));
                    }
                    if (rnd.Next(100) < 55)
                    {
                        float d = (70f + rnd.Next(0, 16)) * lado;
                        int s = rnd.Next(70, 130);
                        Arte.Blob(g, rioPts[i].X + nx * d, rioPts[i].Y + ny * d, rnd.Next(4, 9), rnd.Next(3, 6), Color.FromArgb(s - 30, s - 20, s + 20), Color.FromArgb(Math.Min(255, s + 50), Math.Min(255, s + 60), Math.Min(255, s + 90)));
                    }
                }
            }

            // estanques / lagos / lava (capa por capa, para que las elipses se fundan entre sí)
            float[] f = { 1.18f, 1.1f, 1.04f, 0.98f, 0.8f, 0.55f, 0.26f };
            for (int k = 0; k < f.Length; k++)
                using (SolidBrush b = new SolidBrush(cols[k]))
                    foreach (float[] e in Estanques)
                        g.FillEllipse(b, e[0] - e[2] * f[k], e[1] - e[3] * f[k], e[2] * f[k] * 2, e[3] * f[k] * 2);
            using (Pen p = new Pen(Color.FromArgb(120, 200, 250, 255), 2f))
                foreach (float[] e in Estanques)
                    if (e[2] < 400)
                        for (int k = 0; k < 3; k++)
                            g.DrawArc(p, e[0] - e[2] * (0.7f - k * 0.18f), e[1] - e[3] * (0.7f - k * 0.18f), e[2] * (1.4f - k * 0.36f), e[3] * (1.4f - k * 0.36f), 200 + k * 40, 60);
        }

        // islas de tierra firme dentro del lago (se pintan con la misma hierba del fondo)
        private void DibujarIslas(Graphics g, Bitmap gbase)
        {
            foreach (float[] e in Islas)
            {
                using (SolidBrush sb = new SolidBrush(colOrilla)) g.FillEllipse(sb, e[0] - e[2] - 18, e[1] - e[3] - 14, (e[2] + 18) * 2, (e[3] + 14) * 2);
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(120, 255, 255, 255))) g.FillEllipse(sb, e[0] - e[2] - 8, e[1] - e[3] - 6, (e[2] + 8) * 2, (e[3] + 6) * 2);
                using (TextureBrush tb = new TextureBrush(gbase)) g.FillEllipse(tb, e[0] - e[2], e[1] - e[3], e[2] * 2, e[3] * 2);
            }
        }

        private void DibujarArenaBase(Graphics g)
        {
            // plaza de piedra del jefe
            RectangleF r = arena; if (r.Width < 10) return;
            using (SolidBrush b = new SolidBrush(Color.FromArgb(200, 26, 34, 62))) g.FillRectangle(b, r);
            g.SmoothingMode = SmoothingMode.None;
            using (Pen p = new Pen(Color.FromArgb(120, 48, 62, 104), 2f))
            {
                for (float x = r.Left; x <= r.Right; x += 64) g.DrawLine(p, x, r.Top, x, r.Bottom);
                for (float y = r.Top; y <= r.Bottom; y += 64) g.DrawLine(p, r.Left, y, r.Right, y);
            }
            using (SolidBrush b = new SolidBrush(Color.FromArgb(40, 120, 200, 255)))
                for (int i = 0; i < 80; i++) g.FillRectangle(b, r.Left + rnd.Next(0, 860), r.Top + rnd.Next(0, 620), rnd.Next(10, 50), rnd.Next(10, 40));
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen p = new Pen(Color.FromArgb(170, 110, 220, 255), 3f)) g.DrawRectangle(p, r.X, r.Y, r.Width, r.Height);

            // gran círculo rúnico bajo el jefe
            Bitmap c = Arte.SelloRoto;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(c, new RectangleF(BossX - 270 * arenaCirc, BossY - 20 - 170 * arenaCirc, 540 * arenaCirc, 340 * arenaCirc));
            Arte.Brillo(g, BossX, BossY - 20, 280 * arenaCirc, 170 * arenaCirc, Color.FromArgb(150, 80, 255), 70);
        }

        private void DibujarCaminoBase(Graphics g)
        {
            using (Pen p1 = new Pen(camCols[0], 136f * caminoEsc))
            using (Pen p2 = new Pen(camCols[1], 108f * caminoEsc))
            using (Pen p3 = new Pen(camCols[2], 84f * caminoEsc))
            using (Pen p4 = new Pen(Color.FromArgb(70, camCols[3]), 52f * caminoEsc))
            {
                Pen[] ps = { p1, p2, p3, p4 };
                foreach (Pen p in ps) { p.StartCap = LineCap.Round; p.EndCap = LineCap.Round; p.LineJoin = LineJoin.Round; g.DrawLines(p, caminoPts); }
            }
            // adoquines (óvalos con volumen)
            for (int i = 0; i < caminoPts.Length; i++)
                for (int j = 0; j < 7; j++)
                {
                    float x = caminoPts[i].X + rnd.Next(-38, 38), y = caminoPts[i].Y + rnd.Next(-38, 38);
                    int s = rnd.Next(70, 110);
                    Arte.Blob(g, x, y, rnd.Next(7, 14), rnd.Next(5, 9), Color.FromArgb(s - 30, s - 20, s + 20), Color.FromArgb(Math.Min(255, s + 40), Math.Min(255, s + 50), Math.Min(255, s + 90)));
                }
            // musgo en los bordes
            for (int i = 0; i < caminoPts.Length; i += 2)
                for (int lado = -1; lado <= 1; lado += 2)
                {
                    float x = caminoPts[i].X + lado * rnd.Next(56, 72), y = caminoPts[i].Y + rnd.Next(-30, 30);
                    Arte.Blob(g, x, y, rnd.Next(10, 20), rnd.Next(5, 9), Color.FromArgb(26, 96, 72), Color.FromArgb(100, 220, 140));
                }
            // runas luminosas incrustadas
            for (int i = 5; i < caminoPts.Length; i += 6)
            {
                float rx = caminoPts[i].X + rnd.Next(-30, 30), ry = caminoPts[i].Y + rnd.Next(-30, 30);
                Arte.Brillo(g, rx, ry, 26, 26, Color.FromArgb(70, 220, 255), 120);
                using (SolidBrush br = new SolidBrush(Color.FromArgb(230, 150, 245, 255)))
                {
                    g.FillRectangle(br, rx - 2, ry - 5, 4, 10);
                    g.FillRectangle(br, rx - 5, ry - 2, 10, 4);
                }
            }
        }

        private void DibujarPuenteBase(Graphics g)
        {
            foreach (float[] pu in Puentes) DibujarUnPuente(g, pu[0], pu[1], pu[2], pu[3], pu[4]);
        }

        private void DibujarUnPuente(Graphics g, float PuenteX, float PuenteY, float PuenteAng, float PuenteLen, float PuenteAnc)
        {
            GraphicsState st = g.Save();
            g.TranslateTransform(PuenteX, PuenteY);
            g.RotateTransform(PuenteAng * 57.29578f);
            float hl = PuenteLen / 2f, hw = PuenteAnc / 2f;
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(90, 2, 8, 24))) g.FillRectangle(sb, -hl - 6, -hw + 8, PuenteLen + 12, PuenteAnc + 10);
            using (LinearGradientBrush lg = new LinearGradientBrush(new RectangleF(-hl, -hw, PuenteLen, PuenteAnc), Color.FromArgb(112, 84, 90), Color.FromArgb(62, 44, 56), 90f))
                g.FillRectangle(lg, -hl, -hw, PuenteLen, PuenteAnc);
            using (Pen p = new Pen(Color.FromArgb(150, 28, 18, 30), 2f))
                for (float u = -hl; u <= hl; u += 16) g.DrawLine(p, u, -hw, u, hw);
            // barandas de piedra con musgo y runas
            for (int lado = -1; lado <= 1; lado += 2)
            {
                float y = lado * (hw + 2);
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(104, 116, 158))) g.FillRectangle(sb, -hl, y - 6, PuenteLen, 12);
                using (Pen p = new Pen(Color.FromArgb(150, 12, 16, 40), 1.6f)) g.DrawRectangle(p, -hl, y - 6, PuenteLen, 12);
                for (float u = -hl + 10; u < hl; u += 22)
                    Arte.Blob(g, u, y - 5, 10, 4, Color.FromArgb(28, 100, 76), Color.FromArgb(100, 220, 140));
                for (float u = -hl + 30; u < hl; u += 60)
                    Arte.Brillo(g, u, y, 10, 10, Color.FromArgb(110, 240, 255), 150);
            }
            g.Restore(st);
        }

        // ==========================================================
        // ENTIDADES (se recrean al reintentar)
        // ==========================================================
        private void ReiniciarEntidades()
        {
            enemigos.Clear(); proys.Clear(); drops.Clear(); fxs.Clear(); flots.Clear();
            sellos.Clear(); anoms.Clear(); bloques.Clear(); bloqueActual = null; lineaActual = null; totalMuertos = 0;

            for (int i = 0; i < 3 && !modoCaza; i++)
                sellos.Add(new Sello { X = SelloPos[i][0], Y = SelloPos[i][1], Zona = i + 1 });
            for (int i = 0; i < 3 && !modoCaza; i++)
                anoms.Add(new Anomalia { X = AnomPos[i][0], Y = AnomPos[i][1], Rx = AnomPos[i][2], Ry = AnomPos[i][3], Zona = i + 1 });

            jefe = null;
            PoblarNivel();
            if (jefe == null) jefe = new Enemigo { C = Cria.Kaelthor, T = Tipo.Jefe, Hp = 0, HpMax = 1, Muerte = 99f };
            vistasSesion.Clear();
            foreach (KeyValuePair<string, RegBestiario> kv in Datos.LeerBestiario(Sesion.JugadorId)) { Cria cc; if (Enum.TryParse(kv.Key, out cc) && kv.Value.Visto > 0) vistasSesion.Add(cc); }
            cazaT = 180f; cazaPts = 0; cazaCapt = 0; cazaKill = 0; cazaCd = 3f; cazaFin = false;

            // jugador
            px = SpawnX; py = SpawnY; pkx = pky = 0; pfx = 1; pfy = 0; pdir = Dir.Der;
            phpMax = 120 + 15 * (nivelNum - 1); php = phpMax;
            patk = -1; patkCd = 0; pdash = -1; pdashCd = 0; pinv = 0; pflash = 0; panim = 0; pmuerte = -1; pregen = 0;
            phit = false; pmov = false;

            // hada
            hadaEstado = (nivelNum == 1 && !modoCaza) ? 0 : 1; hadaX = hadaEstado == 0 ? CageX : px + 30; hadaY = hadaEstado == 0 ? CageY : py - 30; hadaCd = 1f; hadaCast = -1; hadaFeliz = 0; hadaIntro = hadaEstado == 1;

            // progreso
            sellosOk = 0; puertaAbierta = false; bossIntro = false; bossMuerto = false;
            fragVisible = false; fragTomado = false; portalActivo = false;
            holdT = 0; holdObj = -1; avisoCd = 0; toast = ""; toastT = 0; shake = 0; tiempo = 0;
            if (!muros.Contains(muroPuerta)) { muros.Add(muroPuerta); ReconstruirMuros(); }

            kIzq = kDer = kArr = kAba = kAtk = kDash = kE = false;
            estado = Est.Jugando;
            if (pnlPausa != null) { pnlPausa.Visible = false; pnlFin.Visible = false; pnlMuerte.Visible = false; pnlDialogo.Visible = false; }
            ultimo = sw.Elapsed.TotalSeconds;
        }

        private void ReiniciarNivel()
        {
            Audio.Musica("n" + nivelNum);
            ReiniciarEntidades();
            Sesion.Nombre = Sesion.Nombre ?? "";
            EmpezarHistoria();
            Focus();
        }
    }
}
