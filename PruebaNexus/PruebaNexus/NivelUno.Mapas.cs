using System;
using System.Collections.Generic;
using System.Drawing;

namespace PruebaNexus
{
    // ==========================================================
    // LOS CUATRO MAPAS: cada nivel tiene su propio diseño, tema de color,
    // enemigos, guardián y decorado. (Mundo 3200 x 2200 en todos.)
    // ==========================================================
    internal sealed partial class NivelUno
    {
        private int nivelNum = 1;
        private bool modoCaza;
        private float SpawnX, SpawnY;
        private RectangleF arena;
        private float arenaCirc = 1f;
        private float caminoEsc = 1f;
        private float motaVel = 1f;
        private Color gBase, bordeOsc, colOrilla, motaCol;
        private Color[] gManchas, gNiebla, gHierba, aguaCols, camCols, lucCol, colHoja;
        private int[] arbolesTema, bajosTema, menudosTema;
        private int cantArboles = 55, cantBajos = 60;

        private List<int>[,] mgrid;
        private const int MG = 128;

        // rejilla espacial de muros: las colisiones solo miran los muros cercanos (mucho más rápido)
        private void ReconstruirMuros()
        {
            int gw = W / MG + 2, gh = H / MG + 2;
            mgrid = new List<int>[gw, gh];
            for (int i = 0; i < muros.Count; i++)
            {
                RectangleF m = muros[i];
                int x0 = Math.Max(0, (int)(m.Left / MG)), x1 = Math.Min(gw - 1, (int)(m.Right / MG));
                int y0 = Math.Max(0, (int)(m.Top / MG)), y1 = Math.Min(gh - 1, (int)(m.Bottom / MG));
                for (int x = x0; x <= x1; x++)
                    for (int y = y0; y <= y1; y++)
                    {
                        if (mgrid[x, y] == null) mgrid[x, y] = new List<int>();
                        mgrid[x, y].Add(i);
                    }
            }
        }

        private static Color C(int r, int g, int b) { return Color.FromArgb(r, g, b); }

        private void ConfigurarNivel()
        {
            EntradaX = 170; EntradaY = 1935; SpawnX = 300; SpawnY = 1880;
            CageX = -900; CageY = -900;
            Puentes = new float[0][]; Islas = new float[0][]; Estanques = new float[0][]; RioBase = null;
            caminoEsc = 1f; arenaCirc = 1f; motaVel = 1f;
            switch (nivelNum)
            {
                case 1:
                    gBase = C(22, 66, 62); bordeOsc = C(3, 5, 14); colOrilla = C(58, 120, 100);
                    gManchas = new Color[] { C(30, 92, 72), C(18, 56, 68), C(44, 112, 80), C(24, 72, 104), C(52, 98, 76), C(14, 44, 56) };
                    gNiebla = new Color[] { C(50, 70, 190), C(120, 60, 200), C(30, 160, 180), C(40, 70, 150) };
                    gHierba = new Color[] { C(20, 78, 66), C(34, 112, 86), C(62, 150, 106), C(98, 190, 140), C(14, 52, 58), C(80, 170, 190) };
                    aguaCols = new Color[] { C(20, 46, 54), C(58, 120, 100), C(130, 210, 200), C(16, 56, 116), C(30, 98, 168), C(58, 156, 210), C(130, 220, 245) };
                    camCols = new Color[] { C(24, 34, 54), C(46, 62, 92), C(76, 94, 134), C(110, 130, 170) };
                    lucCol = new Color[] { C(255, 235, 120), C(120, 240, 255), C(255, 150, 230) };
                    colHoja = new Color[] { Color.FromArgb(210, 90, 220, 170), Color.FromArgb(210, 255, 220, 120), Color.FromArgb(210, 255, 150, 220), Color.FromArgb(200, 190, 235, 255) };
                    motaCol = C(220, 255, 235);
                    arbolesTema = new int[] { Arte.ARB_ROBLE, Arte.ARB_ROBLE, Arte.ARB_AZUL, Arte.ARB_AZUL, Arte.ARB_PINO, Arte.ARB_PINO, Arte.ARB_SAUCE, Arte.ARB_SECO, Arte.ARB_DORADO };
                    bajosTema = new int[] { Arte.ARBUSTO, Arte.ARBUSTO_FLOR, Arte.HELECHO, Arte.SETAS_A, Arte.SETAS_R, Arte.ROCAS, Arte.ROCA_M, Arte.TOCON, Arte.TRONCO, Arte.ARBUSTO_FLOR, Arte.HELECHO, Arte.ROCA_G };
                    menudosTema = new int[] { Arte.HIERBA, Arte.HIERBA, Arte.FLORES_CIAN, Arte.FLORES_ROSA, Arte.FLORES_ORO, Arte.CAMPANILLAS, Arte.PIEDRA_PLANA, Arte.HIERBA, Arte.FLORES_CIAN, Arte.RUNA_SUELO };
                    GateX = 2694; GateY = 765; BossX = 2760; BossY = 420; PortalX = 2760; PortalY = 230; CageX = 1500; CageY = 1030;
                    arena = new RectangleF(2290, 110, 880, 640);
                    ruta = new PointF[] { new PointF(280, 1900), new PointF(700, 1850), new PointF(1000, 1700), new PointF(1000, 1420), new PointF(1150, 1250), new PointF(1450, 1100), new PointF(1800, 1100), new PointF(2150, 1300), new PointF(2450, 1050), new PointF(2694, 830), new PointF(2740, 450) };
                    RioBase = new PointF[] { new PointF(1650, -60), new PointF(1560, 300), new PointF(1300, 520), new PointF(980, 600), new PointF(720, 860), new PointF(500, 1180), new PointF(600, 1500), new PointF(580, 1880), new PointF(640, 2300) };
                    Estanques = new float[][] { new float[] { 1700, 1800, 210, 120 }, new float[] { 2000, 520, 150, 90 } };
                    Puentes = new float[][] { new float[] { 578, 1872, -0.13f, 240, 104 } };
                    SelloPos = new float[][] { new float[] { 1130, 1390 }, new float[] { 1760, 900 }, new float[] { 2330, 1230 } };
                    AnomPos = new float[][] { new float[] { 1270, 1190, 110, 62 }, new float[] { 1960, 1070, 120, 66 }, new float[] { 2430, 1090, 120, 66 } };
                    ZonasLibres = new float[][] { new float[] { 300, 1880, 240 }, new float[] { 1000, 1560, 280 }, new float[] { 1500, 1080, 320 }, new float[] { 2150, 1330, 340 }, new float[] { 2694, 840, 220 }, new float[] { 1130, 1390, 170 }, new float[] { 1760, 900, 170 }, new float[] { 2330, 1230, 170 }, new float[] { 1270, 1190, 150 }, new float[] { 1960, 1070, 160 }, new float[] { 2430, 1090, 160 }, new float[] { 578, 1872, 150 } };
                    break;
                case 2:   // PANTANO + LABERINTO
                    gBase = C(20, 38, 30); bordeOsc = C(2, 6, 4); colOrilla = C(40, 60, 30);
                    gManchas = new Color[] { C(26, 58, 40), C(34, 50, 30), C(18, 36, 38), C(44, 60, 34), C(30, 30, 50), C(12, 24, 22) };
                    gNiebla = new Color[] { C(90, 120, 60), C(60, 90, 70), C(110, 60, 140), C(40, 90, 80) };
                    gHierba = new Color[] { C(14, 40, 30), C(30, 70, 44), C(60, 100, 50), C(96, 130, 70), C(10, 26, 24), C(70, 110, 120) };
                    aguaCols = new Color[] { C(10, 26, 20), C(40, 70, 42), C(110, 140, 90), C(14, 40, 30), C(24, 64, 44), C(48, 100, 60), C(110, 170, 100) };
                    camCols = new Color[] { C(30, 24, 20), C(60, 46, 34), C(92, 72, 52), C(104, 92, 70) };
                    lucCol = new Color[] { C(150, 255, 120), C(190, 140, 255), C(220, 255, 120) };
                    colHoja = new Color[] { Color.FromArgb(200, 120, 150, 70), Color.FromArgb(200, 90, 120, 60), Color.FromArgb(200, 170, 150, 80), Color.FromArgb(180, 150, 200, 120) };
                    motaCol = C(190, 255, 150);
                    arbolesTema = new int[] { Arte.ARB_PANTANO, Arte.ARB_PANTANO, Arte.ARB_SECO, Arte.ARB_SECO, Arte.ARB_PANTANO, Arte.ARB_SAUCE };
                    bajosTema = new int[] { Arte.HONGO_G, Arte.HELECHO, Arte.ARBUSTO, Arte.HUESOS, Arte.TOCON, Arte.TRONCO, Arte.SETAS_A, Arte.ROCAS, Arte.HONGO_G };
                    menudosTema = new int[] { Arte.HIERBA, Arte.HIERBA, Arte.TELARANA, Arte.FLORES_CIAN, Arte.HIERBA, Arte.PIEDRA_PLANA, Arte.CAMPANILLAS, Arte.TELARANA };
                    SpawnX = 260; SpawnY = 1900; EntradaX = 150; EntradaY = 1960;
                    GateX = 2110; GateY = 720; BossX = 2990; BossY = 195; PortalX = 2990; PortalY = 150;
                    arena = new RectangleF(2000, 90, 1100, 630); arenaCirc = 0.42f;
                    ruta = new PointF[] { new PointF(260, 1900), new PointF(640, 1880), new PointF(900, 1720), new PointF(1120, 1480), new PointF(1000, 1200), new PointF(1250, 1000), new PointF(1550, 1080), new PointF(1800, 900), new PointF(2110, 820), new PointF(2110, 740) };
                    RioBase = new PointF[] { new PointF(1500, 200), new PointF(1450, 600), new PointF(1400, 1040), new PointF(1450, 1400), new PointF(1600, 1900), new PointF(1750, 2300) };
                    Estanques = new float[][] { new float[] { 650, 1300, 200, 130 }, new float[] { 2300, 1560, 260, 150 }, new float[] { 1700, 420, 260, 140 }, new float[] { 450, 600, 240, 160 }, new float[] { 900, 330, 220, 120 } };
                    float ang = (float)Math.Atan2(80, 300);
                    Puentes = new float[][] { new float[] { 1400, 1042, ang, 240, 104 } };
                    SelloPos = new float[][] { new float[] { 1120, 1400 }, new float[] { 1560, 820 }, new float[] { 1960, 1240 } };
                    AnomPos = new float[][] { new float[] { 900, 1620, 110, 62 }, new float[] { 1290, 1180, 120, 66 }, new float[] { 1760, 1030, 120, 66 } };
                    ZonasLibres = new float[][] { new float[] { 260, 1900, 240 }, new float[] { 1050, 1520, 270 }, new float[] { 1500, 880, 300 }, new float[] { 1960, 1150, 300 }, new float[] { 2110, 800, 200 }, new float[] { 1120, 1400, 170 }, new float[] { 1560, 820, 170 }, new float[] { 1960, 1240, 170 }, new float[] { 900, 1620, 150 }, new float[] { 1290, 1180, 150 }, new float[] { 1760, 1030, 150 }, new float[] { 1400, 1042, 150 }, new float[] { 2550, 400, 600 } };
                    cantArboles = 50; cantBajos = 60;
                    break;
                case 3:   // LAGO DE LOS SUSURROS
                    gBase = C(16, 48, 70); bordeOsc = C(2, 6, 20); colOrilla = C(190, 205, 170);
                    gManchas = new Color[] { C(24, 80, 100), C(20, 64, 92), C(40, 110, 120), C(20, 50, 80), C(50, 120, 110), C(12, 36, 60) };
                    gNiebla = new Color[] { C(80, 160, 220), C(120, 120, 240), C(60, 200, 220), C(100, 180, 255) };
                    gHierba = new Color[] { C(20, 70, 90), C(40, 110, 120), C(70, 160, 150), C(120, 210, 190), C(12, 44, 64), C(90, 170, 220) };
                    aguaCols = new Color[] { C(10, 40, 80), C(40, 110, 160), C(150, 230, 240), C(10, 50, 120), C(20, 100, 190), C(50, 170, 230), C(160, 240, 255) };
                    camCols = new Color[] { C(50, 70, 100), C(90, 110, 140), C(140, 160, 190), C(170, 190, 220) };
                    lucCol = new Color[] { C(100, 230, 255), C(190, 255, 240), C(170, 160, 255) };
                    colHoja = new Color[] { Color.FromArgb(200, 190, 235, 255), Color.FromArgb(200, 255, 255, 255), Color.FromArgb(200, 160, 220, 255), Color.FromArgb(190, 255, 200, 240) };
                    motaCol = C(170, 235, 255);
                    arbolesTema = new int[] { Arte.ARB_SAUCE, Arte.ARB_SAUCE, Arte.ARB_AZUL, Arte.ARB_AZUL, Arte.ARB_ROBLE };
                    bajosTema = new int[] { Arte.CORAL, Arte.CORAL2, Arte.ALGAS, Arte.COL_MARINA, Arte.SETAS_A, Arte.ARBUSTO_FLOR, Arte.ROCAS, Arte.CORAL2, Arte.CRIS_CIAN };
                    menudosTema = new int[] { Arte.FLORES_CIAN, Arte.FLORES_ROSA, Arte.HIERBA, Arte.CAMPANILLAS, Arte.PIEDRA_PLANA, Arte.RUNA_SUELO, Arte.FLORES_CIAN };
                    SpawnX = 300; SpawnY = 1880; EntradaX = 170; EntradaY = 1960; caminoEsc = 0.62f;
                    GateX = 2650; GateY = 700; BossX = 2650; BossY = 380; PortalX = 2650; PortalY = 190;
                    arena = new RectangleF(2290, 200, 720, 460); arenaCirc = 0.9f;
                    ruta = new PointF[] { new PointF(260, 1900), new PointF(520, 1800), new PointF(680, 1500), new PointF(680, 1250), new PointF(1100, 1050), new PointF(1520, 1230), new PointF(1950, 1050), new PointF(2650, 1200), new PointF(2650, 840), new PointF(2650, 700), new PointF(2650, 450) };
                    Estanques = new float[][] { new float[] { 1450, 1050, 1000, 560 }, new float[] { 2650, 860, 360, 150 } };   // lago + foso del trono
                    Islas = new float[][] { new float[] { 680, 1250, 170, 130 }, new float[] { 1100, 1050, 200, 140 }, new float[] { 1520, 1230, 230, 150 }, new float[] { 1950, 1050, 210, 140 }, new float[] { 2650, 1200, 280, 200 }, new float[] { 2650, 380, 500, 300 } };
                    Puentes = new float[][] {
                        Puente(680, 1250, 1100, 1050), Puente(1100, 1050, 1520, 1230), Puente(1520, 1230, 1950, 1050),
                        new float[] { 2300, 1125, (float)Math.Atan2(150, 700), 340, 104 },
                        new float[] { 2650, 850, 1.5708f, 420, 104 } };
                    SelloPos = new float[][] { new float[] { 1100, 1080 }, new float[] { 1520, 1260 }, new float[] { 1950, 1080 } };
                    AnomPos = new float[][] { new float[] { 1050, 1000, 90, 52 }, new float[] { 1560, 1190, 100, 58 }, new float[] { 1950, 1010, 90, 52 } };
                    ZonasLibres = new float[][] { new float[] { 300, 1880, 240 }, new float[] { 680, 1250, 200 }, new float[] { 1100, 1050, 230 }, new float[] { 1520, 1230, 260 }, new float[] { 1950, 1050, 240 }, new float[] { 2650, 1200, 260 }, new float[] { 2650, 400, 450 }, new float[] { 2300, 1125, 200 } };
                    cantArboles = 45; cantBajos = 50;
                    break;
                default:  // VOLCÁN IGNARIS
                    gBase = C(40, 24, 22); bordeOsc = C(10, 2, 2); colOrilla = C(30, 10, 8);
                    gManchas = new Color[] { C(60, 30, 24), C(46, 22, 20), C(70, 36, 22), C(30, 18, 22), C(86, 40, 20), C(24, 14, 16) };
                    gNiebla = new Color[] { C(200, 70, 20), C(160, 40, 20), C(255, 120, 40), C(90, 40, 60) };
                    gHierba = new Color[] { C(30, 18, 18), C(60, 34, 26), C(90, 50, 30), C(150, 80, 40), C(20, 12, 14), C(120, 60, 50) };
                    aguaCols = new Color[] { C(40, 12, 8), C(120, 30, 10), C(255, 150, 60), C(90, 20, 6), C(200, 60, 12), C(255, 120, 30), C(255, 220, 120) };
                    camCols = new Color[] { C(24, 20, 26), C(46, 38, 50), C(78, 66, 82), C(100, 88, 100) };
                    lucCol = new Color[] { C(255, 150, 50), C(255, 80, 40), C(255, 220, 100) };
                    colHoja = new Color[] { Color.FromArgb(200, 90, 86, 90), Color.FromArgb(190, 60, 56, 60), Color.FromArgb(200, 130, 120, 120), Color.FromArgb(200, 255, 130, 50) };
                    motaCol = C(255, 170, 80); motaVel = 2f;
                    arbolesTema = new int[] { Arte.ARB_CARBON, Arte.ARB_CARBON, Arte.ARB_SECO, Arte.ARB_CARBON };
                    bajosTema = new int[] { Arte.ROCA_OBS, Arte.ROCA_OBS, Arte.CRIS_FUEGO, Arte.HUESOS, Arte.COSTILLAS, Arte.ROCA_M, Arte.COL_OBS, Arte.ROCAS };
                    menudosTema = new int[] { Arte.CENIZA, Arte.CENIZA, Arte.HIERBA, Arte.PIEDRA_PLANA, Arte.CENIZA, Arte.RUNA_SUELO };
                    SpawnX = 250; SpawnY = 1960; EntradaX = 150; EntradaY = 2010;
                    GateX = 1600; GateY = 700; BossX = 1600; BossY = 330; PortalX = 1600; PortalY = 190;
                    arena = new RectangleF(1100, 90, 1000, 610); arenaCirc = 0.95f;
                    ruta = new PointF[] { new PointF(250, 1960), new PointF(620, 1860), new PointF(900, 1700), new PointF(1000, 1450), new PointF(1250, 1230), new PointF(1700, 1150), new PointF(2000, 1000), new PointF(1850, 830), new PointF(1600, 780), new PointF(1600, 720) };
                    RioBase = new PointF[] { new PointF(900, 2300), new PointF(850, 2000), new PointF(780, 1770), new PointF(700, 1500), new PointF(650, 1100), new PointF(700, 700), new PointF(850, 300), new PointF(1000, -60) };
                    Estanques = new float[][] { new float[] { 2500, 1750, 300, 160 }, new float[] { 2750, 1250, 250, 140 }, new float[] { 500, 300, 260, 150 }, new float[] { 1900, 1800, 220, 120 } };
                    // segundo río de lava (cadena de elipses) que cruza el camino bajo el puente
                    List<float[]> lava = new List<float[]>(Estanques);
                    foreach (PointF q in Spline(new PointF[] { new PointF(1500, 2300), new PointF(1520, 1700), new PointF(1500, 1190), new PointF(1380, 950), new PointF(1100, 820) }, 8))
                        lava.Add(new float[] { q.X, q.Y, 62, 62 });
                    Estanques = lava.ToArray();
                    float angB = (float)Math.Atan2(-80, 450);
                    Puentes = new float[][] { new float[] { 780, 1770, -0.55f, 240, 104 }, new float[] { 1500, 1190, angB, 240, 104 } };
                    // 2º río de lava (se agrega a los estanques como cadena de elipses para que cruce el camino)
                    SelloPos = new float[][] { new float[] { 1020, 1440 }, new float[] { 1700, 1120 }, new float[] { 2000, 920 } };
                    AnomPos = new float[][] { new float[] { 1250, 1330, 120, 66 }, new float[] { 1850, 1280, 120, 66 }, new float[] { 2150, 1100, 120, 66 } };
                    ZonasLibres = new float[][] { new float[] { 250, 1960, 240 }, new float[] { 1000, 1500, 270 }, new float[] { 1650, 1120, 300 }, new float[] { 2000, 950, 280 }, new float[] { 1600, 760, 200 }, new float[] { 1020, 1440, 170 }, new float[] { 1700, 1120, 170 }, new float[] { 2000, 920, 170 }, new float[] { 1250, 1330, 150 }, new float[] { 1850, 1280, 150 }, new float[] { 2150, 1100, 150 }, new float[] { 780, 1770, 150 }, new float[] { 1500, 1190, 150 }, new float[] { 1600, 400, 520 } };
                    cantArboles = 38; cantBajos = 55;
                    break;
            }
            // en modo caza no hay jefe ni puerta: el nivel entero es el coto
            if (modoCaza) arena = new RectangleF(-100, -100, 1, 1);
        }

        // puente recto entre dos islas
        private static float[] Puente(float x0, float y0, float x1, float y1)
        {
            float dx = x1 - x0, dy = y1 - y0;
            return new float[] { (x0 + x1) / 2f, (y0 + y1) / 2f, (float)Math.Atan2(dy, dx), (float)Math.Sqrt(dx * dx + dy * dy) * 0.62f, 104 };
        }

        // =====================================================  MAPAS (decorado fijo)
        private void Mapa2()
        {
            // Laberinto de piedra: 5 x 3 celdas, entrada por la Puerta del Laberinto (abajo-izquierda)
            float x0 = arena.X, y0 = arena.Y, cw = 220, ch = 210; int cols = 5, rows = 3;
            bool[,] hor = new bool[cols, rows + 1], ver = new bool[cols + 1, rows];
            for (int c = 0; c < cols; c++) for (int r = 0; r <= rows; r++) hor[c, r] = true;
            for (int c = 0; c <= cols; c++) for (int r = 0; r < rows; r++) ver[c, r] = true;
            bool[,] vis = new bool[cols, rows];
            Stack<int> pila = new Stack<int>();
            Random rr = new Random(7 + nivelNum);
            vis[0, rows - 1] = true; pila.Push(0 * 10 + (rows - 1));
            while (pila.Count > 0)
            {
                int cur = pila.Peek(), c = cur / 10, r = cur % 10;
                List<int> vec = new List<int>();
                if (r > 0 && !vis[c, r - 1]) vec.Add(0);
                if (c < cols - 1 && !vis[c + 1, r]) vec.Add(1);
                if (r < rows - 1 && !vis[c, r + 1]) vec.Add(2);
                if (c > 0 && !vis[c - 1, r]) vec.Add(3);
                if (vec.Count == 0) { pila.Pop(); continue; }
                int d = vec[rr.Next(vec.Count)];
                int nc = c + (d == 1 ? 1 : (d == 3 ? -1 : 0)), nr = r + (d == 0 ? -1 : (d == 2 ? 1 : 0));
                if (d == 0) hor[c, r] = false; else if (d == 2) hor[c, r + 1] = false;
                else if (d == 1) ver[c + 1, r] = false; else ver[c, r] = false;
                vis[nc, nr] = true; pila.Push(nc * 10 + nr);
            }
            // un par de atajos extra para que no sea un pasillo único
            ver[2, 1] = false; hor[3, 1] = false;
            for (int c = 0; c < cols; c++)
                for (int r = 0; r < rows; r++)   // horizontales interiores y borde norte
                    if (hor[c, r])
                    {
                        float y = y0 + r * ch;
                        AddProp(Arte.MURO, x0 + c * cw + cw * 0.25f, y, false);
                        AddProp(Arte.MURO, x0 + c * cw + cw * 0.75f, y, false);
                    }
            for (int c = 0; c <= cols; c++)
                for (int r = 0; r < rows; r++)
                    if (ver[c, r])
                        for (int k = 0; k < 5; k++)
                            AddProp(Arte.MURO_V, x0 + c * cw, y0 + r * ch + 36 + k * 44, false);
            // muro sur con la puerta
            for (float x = x0 + 54; x < x0 + cols * cw; x += 108)
            {
                if (Math.Abs(x - GateX) < 60) continue;
                AddProp(Arte.MURO, x, GateY, false);
            }
            AddProp(Arte.ARCO, GateX, GateY, false);
            muroPuerta = new RectangleF(GateX - 44, GateY - 24, 88, 26);
            muros.Add(muroPuerta);
            // antorchas en las esquinas del laberinto y huesos del minotauro
            AddProp(Arte.ANTORCHA, x0 - 40, y0 + 80, false); AddProp(Arte.ANTORCHA, x0 - 40, GateY, false);
            AddProp(Arte.HUESOS, BossX - 60, BossY + 60, false); AddProp(Arte.HUESOS, BossX + 50, BossY + 70, false);
            AddProp(Arte.RUNA_SUELO, BossX, BossY + 20, true);

            // campamento de arañas (zona 1)
            AddProp(Arte.TELARANA, 1000, 1560, true); AddProp(Arte.TELARANA, 1120, 1380, true); AddProp(Arte.TELARANA, 1250, 1500, true);
            AddProp(Arte.HUESOS, 940, 1600, false); AddProp(Arte.HONGO_G, 1180, 1620, false); AddProp(Arte.HONGO_G, 880, 1450, false);
            // zona 2 y 3
            AddProp(Arte.ARB_SECO, 1350, 860, false); AddProp(Arte.ARB_SECO, 1700, 760, false); AddProp(Arte.HUESOS, 1500, 900, false);
            AddProp(Arte.COL_OBS == 0 ? Arte.PILAR : Arte.PILAR, 1880, 1300, false); AddProp(Arte.PILAR, 2080, 1060, false);
            AddProp(Arte.MONOLITO_B, 2200, 1280, false);
            // antorchas ancestrales junto a cada sello
            foreach (float[] s in SelloPos) { AddProp(Arte.RUNA_SUELO, s[0], s[1] + 4, true); AddProp(Arte.ANTORCHA, s[0] - 110, s[1] + 30, false); AddProp(Arte.ANTORCHA, s[0] + 110, s[1] + 30, false); }
            foreach (float[] a in AnomPos) AddProp(Arte.TELARANA, a[0], a[1], true);
            FarolesPuentes(Arte.ANTORCHA);
        }

        private void Mapa3()
        {
            // Puerta sumergida sobre el puente que lleva a la isla del trono
            AddProp(Arte.ARCO, GateX, GateY, false);
            muroPuerta = new RectangleF(GateX - 44, GateY - 24, 88, 26);
            muros.Add(muroPuerta);
            // isla del trono: columnas marinas, perlas, coral, cristales
            float[][] t = {
                new float[]{2380,260,Arte.COL_MARINA}, new float[]{2920,260,Arte.COL_MARINA}, new float[]{2380,560,Arte.COL_MARINA}, new float[]{2920,560,Arte.COL_MARINA},
                new float[]{2520,170,Arte.CORAL}, new float[]{2780,170,Arte.CORAL2}, new float[]{2500,520,Arte.CRIS_CIAN}, new float[]{2800,520,Arte.CRIS_GRANDE},
                new float[]{2640,600,Arte.PERLA}, new float[]{2400,420,Arte.CORAL2}, new float[]{2900,420,Arte.CORAL}
            };
            foreach (float[] o in t) AddProp((int)o[2], o[0], o[1], false);
            AddProp(Arte.RUNA_SUELO, BossX, BossY + 20, true);
            // perlas de marea (sellos) en tres islas
            foreach (float[] s in SelloPos) { AddProp(Arte.RUNA_SUELO, s[0], s[1] + 4, true); AddProp(Arte.PERLA, s[0] - 100, s[1] + 20, false); AddProp(Arte.CORAL2, s[0] + 100, s[1] + 20, false); }
            // ruinas del reino sumergido en las islas
            AddProp(Arte.COL_MARINA, 640, 1190, false); AddProp(Arte.CORAL, 760, 1300, false);
            AddProp(Arte.COL_MARINA, 2600, 1130, false); AddProp(Arte.CORAL2, 2750, 1280, false); AddProp(Arte.PERLA, 2540, 1290, false);
            AddProp(Arte.ARB_SAUCE, 700, 1700, false); AddProp(Arte.ARB_SAUCE, 400, 1600, false);
            FarolesPuentes(Arte.LINTERNA);
        }

        private void Mapa4()
        {
            // muro de obsidiana del caldero con la Puerta de la Forja
            for (float x = arena.X + 54; x < arena.Right; x += 108)
            {
                if (Math.Abs(x - GateX) < 60) continue;
                AddProp(Arte.MURO, x, GateY, false);
            }
            AddProp(Arte.ARCO, GateX, GateY, false);
            muroPuerta = new RectangleF(GateX - 44, GateY - 24, 88, 26);
            muros.Add(muroPuerta);
            // columnas de obsidiana, braseros y huesos de dragón dentro del caldero
            float[][] t = {
                new float[]{1240,200,Arte.COL_OBS}, new float[]{1960,200,Arte.COL_OBS}, new float[]{1240,540,Arte.COL_OBS}, new float[]{1960,540,Arte.COL_OBS},
                new float[]{1420,150,Arte.BRASERO_R}, new float[]{1780,150,Arte.BRASERO_R}, new float[]{1300,380,Arte.CRIS_FUEGO}, new float[]{1900,380,Arte.CRIS_FUEGO},
                new float[]{1450,620,Arte.BRASERO_R}, new float[]{1750,620,Arte.BRASERO_R}, new float[]{1600,130,Arte.COSTILLAS}
            };
            foreach (float[] o in t) AddProp((int)o[2], o[0], o[1], false);
            AddProp(Arte.RUNA_SUELO, BossX, BossY + 20, true);
            foreach (float[] s in SelloPos) { AddProp(Arte.RUNA_SUELO, s[0], s[1] + 4, true); AddProp(Arte.BRASERO_R, s[0] - 110, s[1] + 30, false); AddProp(Arte.ROCA_OBS, s[0] + 120, s[1] + 40, false); }
            foreach (float[] a in AnomPos) AddProp(Arte.CRIS_FUEGO, a[0] + (a[0] > 1500 ? 130 : -130), a[1] - 10, false);
            AddProp(Arte.COSTILLAS, 1300, 1700, false); AddProp(Arte.COSTILLAS, 2200, 1500, false);
            FarolesPuentes(Arte.BRASERO_R);
        }

        // un farol/antorcha en las cuatro esquinas de cada puente
        private void FarolesPuentes(int id)
        {
            foreach (float[] pu in Puentes)
            {
                float ca = (float)Math.Cos(pu[2]), sa = (float)Math.Sin(pu[2]);
                float[] us = { -(pu[3] / 2f - 14), pu[3] / 2f - 14 }, vs = { -(pu[4] / 2f + 12), pu[4] / 2f + 12 };
                foreach (float u in us) foreach (float v in vs) AddProp(id, pu[0] + u * ca - v * sa, pu[1] + u * sa + v * ca, false);
            }
        }

        // =====================================================  ENEMIGOS
        private Enemigo Nuevo(Cria c, float x, float y, int zona)
        {
            PointF p = PuntoLibre(x, y, c == Cria.Sirena);
            Enemigo e = new Enemigo { C = c, T = Fauna.Arq(c), X = p.X, Y = p.Y, Zona = zona };
            int hp, dmg; float rad, vel;
            Fauna.Stats(c, out hp, out rad, out vel, out dmg);
            e.HpMax = hp; e.Hp = hp; e.Radio = rad; e.Vel = vel; e.Dmg = dmg;
            e.D = (Dir)rnd.Next(4);
            if (c == Cria.Sirena) e.Sumergida = true;
            enemigos.Add(e);
            return e;
        }

        // busca un punto libre (tierra o, para sirenas, agua) cerca de (x,y)
        private PointF PuntoLibre(float x, float y, bool enAgua)
        {
            for (int k = 0; k < 400; k++)
            {
                double a = k * 2.399; float rad = 6f + k * 1.6f;
                float px2 = x + (float)Math.Cos(a) * rad, py2 = y + (float)Math.Sin(a) * rad;
                if (px2 < 120 || py2 < 120 || px2 > W - 120 || py2 > H - 120) continue;
                bool agua4 = EnAgua(px2, py2) && EnAgua(px2 - 30, py2) && EnAgua(px2 + 30, py2) && EnAgua(px2, py2 - 24) && EnAgua(px2, py2 + 24);
                if (enAgua) { if (agua4) return new PointF(px2, py2); }
                else if (!CercaDeAgua(px2, py2, 34f) && !Choca(px2, py2, 20f)) return new PointF(px2, py2);
            }
            return new PointF(x, y);
        }

        private void PoblarNivel()
        {
            switch (nivelNum)
            {
                case 1:
                    Nuevo(Cria.Bandido, 940, 1540, 1); Nuevo(Cria.Bandido, 1070, 1545, 1); Nuevo(Cria.Bandido, 1000, 1630, 1); Nuevo(Cria.Bandido, 1010, 1460, 1);
                    Nuevo(Cria.Lobo, 1430, 1000, 2); Nuevo(Cria.Lobo, 1580, 1010, 2); Nuevo(Cria.Lobo, 1500, 1150, 2); Nuevo(Cria.Bandido, 1650, 940, 2); Nuevo(Cria.Bandido, 1730, 1010, 2);
                    Nuevo(Cria.Centauro, 2200, 1250, 3); Nuevo(Cria.Centauro, 2380, 1340, 3); Nuevo(Cria.Bandido, 2100, 1400, 3); Nuevo(Cria.Bandido, 2270, 1420, 3); Nuevo(Cria.Lobo, 2050, 1310, 3);
                    if (!modoCaza) { jefe = Nuevo(Cria.Kaelthor, BossX, BossY, 4); jefe.D = Dir.Abajo; }
                    break;
                case 2:
                    Nuevo(Cria.Arana, 1000, 1560, 1); Nuevo(Cria.Arana, 1150, 1580, 1); Nuevo(Cria.Troll, 1060, 1440, 1); Nuevo(Cria.Arana, 1220, 1450, 1);
                    Nuevo(Cria.Troll, 1450, 820, 2); Nuevo(Cria.Arana, 1620, 900, 2); Nuevo(Cria.Arana, 1380, 900, 2); Nuevo(Cria.Minotauro, 1560, 760, 2);
                    Nuevo(Cria.Minotauro, 1900, 1100, 3); Nuevo(Cria.Minotauro, 2040, 1200, 3); Nuevo(Cria.Troll, 1980, 1000, 3); Nuevo(Cria.Arana, 1880, 1260, 3);
                    if (!modoCaza)
                    {
                        Nuevo(Cria.Arana, 2230, 600, 4); Nuevo(Cria.Arana, 2670, 400, 4); Nuevo(Cria.Minotauro, 2450, 200, 4);
                        jefe = Nuevo(Cria.GorThak, BossX, BossY, 4); jefe.D = Dir.Abajo;
                    }
                    break;
                case 3:
                    Nuevo(Cria.Druida, 1060, 1000, 1); Nuevo(Cria.Espectro, 1170, 1090, 1); Nuevo(Cria.Sirena, 1000, 800, 1); Nuevo(Cria.Sirena, 1300, 880, 1);
                    Nuevo(Cria.Druida, 1500, 1200, 2); Nuevo(Cria.Espectro, 1590, 1290, 2); Nuevo(Cria.Sirena, 1500, 1500, 2); Nuevo(Cria.Sirena, 1760, 1180, 2);
                    Nuevo(Cria.Espectro, 1930, 1010, 3); Nuevo(Cria.Druida, 2020, 1090, 3); Nuevo(Cria.Sirena, 2000, 1400, 3); Nuevo(Cria.Sirena, 1800, 780, 3);
                    if (!modoCaza)
                    {
                        Nuevo(Cria.Espectro, 2450, 300, 4); Nuevo(Cria.Druida, 2850, 300, 4);
                        jefe = Nuevo(Cria.Nyxara, BossX, BossY, 4); jefe.D = Dir.Abajo;
                    }
                    break;
                default:
                    Nuevo(Cria.Grifo, 950, 1480, 1); Nuevo(Cria.Grifo, 1080, 1520, 1); Nuevo(Cria.Grifo, 1020, 1380, 1); Nuevo(Cria.Gigante, 1100, 1600, 1);
                    Nuevo(Cria.Dragon, 1700, 1060, 2); Nuevo(Cria.Dragon, 1580, 1210, 2); Nuevo(Cria.Grifo, 1800, 1150, 2); Nuevo(Cria.Grifo, 1560, 1050, 2);
                    Nuevo(Cria.Gigante, 1950, 900, 3); Nuevo(Cria.Gigante, 2100, 1000, 3); Nuevo(Cria.Dragon, 2050, 850, 3); Nuevo(Cria.Dragon, 1900, 1020, 3);
                    if (!modoCaza)
                    {
                        Nuevo(Cria.Dragon, 1400, 300, 4); Nuevo(Cria.Dragon, 1800, 300, 4);
                        jefe = Nuevo(Cria.Ignarax, BossX, BossY, 4); jefe.D = Dir.Abajo;
                    }
                    break;
            }
        }

        // criaturas de aparición continua (modo caza)
        private void AparecerCaza()
        {
            Cria[][] lista = {
                new Cria[]{ Cria.Bandido, Cria.Lobo, Cria.Centauro },
                new Cria[]{ Cria.Arana, Cria.Troll, Cria.Minotauro },
                new Cria[]{ Cria.Druida, Cria.Espectro, Cria.Sirena },
                new Cria[]{ Cria.Grifo, Cria.Gigante, Cria.Dragon } };
            Cria c = lista[nivelNum - 1][rnd.Next(3)];
            for (int k = 0; k < 30; k++)
            {
                float x, y;
                if (c == Cria.Sirena) { x = rnd.Next(500, 2400); y = rnd.Next(500, 1500); }
                else { x = rnd.Next(200, W - 200); y = rnd.Next(300, H - 200); }
                float dx = x - px, dy = y - py;
                if (dx * dx + dy * dy < 500f * 500f) continue;
                Enemigo e = Nuevo(c, x, y, 9);
                if (c == Cria.Sirena && !EnAgua(e.X, e.Y)) { enemigos.Remove(e); continue; }
                return;
            }
        }
    }
}
