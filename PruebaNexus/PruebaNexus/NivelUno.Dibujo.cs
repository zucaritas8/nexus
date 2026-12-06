using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PruebaNexus
{
    internal sealed partial class NivelUno
    {
        private readonly int[] glowProps = new int[160];
        private int nGlow;

        // ==========================================================
        // SPRITES SEGÚN ESTADO  (filas de las hojas: ver SpriteData.cs y SpriteGrid.cs)
        // ==========================================================
        private float idleDesde;

        private Bitmap SpriteJugador()
        {
            if (estado == Est.Muerto)
            {
                return hCab.Get(8, Math.Min(5, (int)(pmuerte / 0.3f)), false);
            }
            if (patk >= 0)
            {
                idleDesde = tiempo;
                int fr = Math.Min(5, (int)(patk / 0.45f * 6f));
                return (pdir == Dir.Izq || pdir == Dir.Arriba) ? hCab.Get(6, fr, false) : hCab.Get(5, fr, false);
            }
            if (pflash > 0.05f) return hCab.Get(7, 1, false);
            bool anda = pmov || pdash >= 0;
            if (anda || pdir != Dir.Abajo) { if (anda) idleDesde = tiempo; }
            int f = anda ? ((int)(panim * 9f)) % 6 : 0;
            if (anda)
                switch (pdir)
                {
                    case Dir.Arriba: return hCab.Get(2, f, false);
                    case Dir.Izq: return hCab.Get(3, f, false);
                    case Dir.Der: return hCab.Get(4, f, false);
                    default: return hCab.Get(1, f, false);
                }
            // en reposo
            int idle = ((int)(tiempo * 2.5f)) % 6;
            switch (pdir)
            {
                case Dir.Arriba: return hCab.Get(10, idle, false);
                case Dir.Izq: return hCab.Get(11, idle, false);
                case Dir.Der: return hCab.Get(11, idle, true);
            }
            float t = (tiempo - idleDesde) % 12f;      // cada 12 s en reposo: ¡saluda y manda un beso!
            if (tiempo - idleDesde > 8f && t > 8f) return hCab.Get(9, Math.Min(5, (int)((t - 8f) * 3f)), false);
            return hCab.Get(0, idle, false);
        }

        // caminar según la dirección: 0 idle, 1 abajo, 2 arriba, 3 izquierda, 4 derecha
        private Bitmap Camina(Hoja h, Enemigo e, float vel)
        {
            int fila = e.D == Dir.Arriba ? 2 : (e.D == Dir.Izq ? 3 : (e.D == Dir.Der ? 4 : 1));
            if (!e.Mov) return h.Get(0, ((int)(tiempo * 2.5f + e.X * 0.01f)), false);
            return h.Get(fila, (int)(e.Anim * vel), false);
        }

        private static int Fr(float t, float dur, int n) { return Math.Max(0, Math.Min(n - 1, (int)(t / dur * n))); }

        private Bitmap SpriteEnemigo(Enemigo e)
        {
            Hoja h = hojas[e.C];
            bool izq = px < e.X;
            bool cargaIzq = e.Dx < 0;
            switch (e.C)
            {
                // ---------------- Nivel 1 (hojas con rectángulos)
                case Cria.Bandido:
                    if (!e.Viva) return h.Get(7, Math.Min(3, (int)(e.Muerte / 0.22f)), false);
                    if (e.Ataque == 1) return h.Get(6, Fr(e.TAt, 0.7f, 4), e.D == Dir.Izq);
                    return h.Get(FilaCaminar(e.D, e.Mov), e.Mov ? ((int)(e.Anim * 9f)) % 4 : 0, false);
                case Cria.Lobo:
                    if (!e.Viva) return h.Get(6, 0, false);
                    if (e.Ataque == 1) return h.Get(5, 1 + (int)(Math.Min(0.99f, e.TAt / 0.28f) * 3f), e.Dx < 0);
                    if (e.Ataque == 2) return h.Get(6, 1 + Math.Min(2, (int)(e.TAt / 0.75f * 3f)), false);
                    return h.Get(FilaCaminar(e.D, e.Mov), e.Mov ? ((int)(e.Anim * 10f)) % 4 : 0, false);
                case Cria.Centauro:
                    if (!e.Viva) return h.Get(6, 2, false);
                    if (e.Ataque == 1) return h.Get(5, Math.Min(3, (int)(e.TAt / 0.9f * 4f)), izq);
                    return h.Get(FilaCaminar(e.D, e.Mov), e.Mov ? ((int)(e.Anim * 8f)) % 4 : 0, false);
                case Cria.Kaelthor:
                    return SpriteKaelthor(e, h);

                // ---------------- Nivel 2
                case Cria.Arana:
                    if (!e.Viva) return h.Get(8, Fr(e.Muerte, 0.8f, 4), false);
                    if (e.Ataque == 1) return h.Get(5, Fr(e.TAt, 0.26f, 4), false);
                    if (e.Ataque == 2) return h.Get(6, Fr(e.TAt, 0.75f, 4), false);
                    return Camina(h, e, 11f);
                case Cria.Troll:
                    if (!e.Viva) return h.Get(7, Fr(e.Muerte, 1.2f, 5), false);
                    if (e.Ataque == 1) return h.Get(5, Fr(e.TAt, 0.85f, 4), false);
                    return Camina(h, e, 7f);
                case Cria.Minotauro:
                    if (!e.Viva) return h.Get(7, Fr(e.Muerte, 1.0f, 4), false);
                    if (e.Ataque == 1) return h.Get(cargaIzq ? 3 : 4, (int)(e.Anim * 13f), false);
                    return Camina(h, e, 9f);
                case Cria.GorThak:
                    if (!e.Viva) return h.Get(8, Fr(e.Muerte, 2.1f, 6), false);
                    if (e.Ataque == 1) return h.Get(6, Fr(e.TAt, 1.5f, 4), false);
                    if (e.Ataque == 2) return e.TAt < 0.6f ? h.Get(5, ((int)(e.TAt * 6f)) % 2, false) : h.Get(cargaIzq ? 3 : 4, (int)(e.Anim * 12f), false);
                    if (e.Ataque == 3) return h.Get(5, Fr(e.TAt, 1.3f, 4), false);
                    return Camina(h, e, 8f);

                // ---------------- Nivel 3
                case Cria.Druida:
                    if (!e.Viva) return h.Get(7, Fr(e.Muerte, 1.2f, 4), false);
                    if (e.Ataque == 1) return h.Get(5, Fr(e.TAt, 0.9f, 4), false);
                    return Camina(h, e, 8f);
                case Cria.Espectro:
                    if (!e.Viva) return h.Get(7, Fr(e.Muerte, 1.2f, 4), false);
                    if (e.Ataque == 1) return h.Get(5, Fr(e.TAt, 0.9f, 4), false);
                    if (e.Flash > 0) return h.Get(6, 1, false);
                    return Camina(h, e, 8f);
                case Cria.Sirena:
                    if (!e.Viva) return h.Get(7, Fr(e.Muerte, 1.2f, 4), false);
                    if (e.Flash > 0) return h.Get(6, 1, false);
                    if (!e.Sumergida)
                    {
                        if (e.TSub < 0.35f) return h.Get(5, 0, false);
                        if (e.TSub < 0.7f) return h.Get(5, 1, false);
                        if (e.TSub < 1.2f) return h.Get(5, 2, false);
                        return h.Get(5, 3, false);
                    }
                    return Camina(h, e, 8f);
                case Cria.Nyxara:
                    if (!e.Viva) return h.Get(8, Fr(e.Muerte, 2.0f, 4), false);
                    if (e.Flash > 0 && e.Ataque == 0) return h.Get(9, 0, false);
                    if (e.Ataque == 1) return h.Get(5, Fr(e.TAt, 1.5f, 4), false);
                    if (e.Ataque == 2) return e.TAt < 0.6f ? h.Get(6, Fr(e.TAt, 0.6f, 4), false) : h.Get(cargaIzq ? 3 : 4, (int)(e.Anim * 12f), false);
                    if (e.Ataque == 3) return h.Get(7, Fr(e.TAt, 1.3f, 4), false);
                    return Camina(h, e, 8f);

                // ---------------- Nivel 4
                case Cria.Grifo:
                    if (!e.Viva) return h.Get(7, Fr(e.Muerte, 0.9f, 3), false);
                    if (e.Ataque == 1) return h.Get(5, Fr(e.TAt, 0.5f, 4), cargaIzq);
                    return Camina(h, e, 10f);
                case Cria.Gigante:
                    if (!e.Viva) return h.Get(7, Fr(e.Muerte, 1.4f, 4), false);
                    if (e.Ataque == 1) return h.Get(5, Fr(e.TAt, 1.15f, 4), izq);
                    return Camina(h, e, 7f);
                case Cria.Dragon:
                    if (!e.Viva) return h.Get(7, Fr(e.Muerte, 1.2f, 4), false);
                    if (e.Ataque == 1) return h.Get(cargaIzq ? 3 : 4, (int)(e.Anim * 10f), false);
                    if (e.Ataque == 2) return h.Get(5, Fr(e.TAt, 0.75f, 4), izq);
                    return Camina(h, e, 9f);
                default:    // Ignarax
                    if (!e.Viva) return h.Get(7, Fr(e.Muerte, 2.0f, 4), false);
                    if (e.Ataque == 1) return h.Get(5, Fr(e.TAt, 1.5f, 4), izq);
                    if (e.Ataque == 2) return e.TAt < 0.6f ? h.Get(0, 0, false) : h.Get(cargaIzq ? 3 : 4, (int)(e.Anim * 10f), false);
                    if (e.Ataque == 3) return h.Get(5, 1 + Fr(e.TAt, 1.3f, 3), izq);
                    return Camina(h, e, 8f);
            }
        }

        // Kaelthor (hoja de rectángulos, nivel 1)
        private Bitmap SpriteKaelthor(Enemigo e, Hoja h)
        {
            bool izq = px < e.X;
            if (!e.Viva) return h.Get(9, Math.Min(3, (int)(e.Muerte / 0.5f)), false);
            if (e.Ataque == 1)
            {
                int fr = e.TAt < 0.45f ? 0 : (e.TAt < 0.9f ? 1 : (e.TAt < 1.15f ? 2 : 3));
                return h.Get(5, fr, izq);
            }
            if (e.Ataque == 2)
            {
                bool l = e.Dx < 0;
                if (e.TAt < 0.6f) return h.Get(6, ((int)(e.TAt * 6f)) % 2, l);
                return h.Get(6, ((int)(e.Anim * 10f)) % 4, l);
            }
            if (e.Ataque == 3)
            {
                if (e.TAt < 0.9f) return h.Get(8, e.TAt < 0.45f ? 0 : 1, false);
                return h.Get(8, 2 + ((int)(tiempo * 10f)) % 2, false);
            }
            int f = e.Mov ? ((int)(e.Anim * 8f)) % 4 : 0;
            return h.Get(FilaCaminar(e.D, e.Mov), f, false);
        }

        // fila de caminar (hojas de rectángulos del nivel 1)
        private static int FilaCaminar(Dir d, bool mov)
        {
            switch (d)
            {
                case Dir.Arriba: return 2;
                case Dir.Izq: return 3;
                case Dir.Der: return 4;
                default: return mov ? 1 : 0;
            }
        }

        // ==========================================================
        // PINTADO
        // ==========================================================
        protected override void OnPaint(PaintEventArgs pe)
        {
            Graphics g = pe.Graphics;
            int vw = Width, vh = Height;
            if (bg == null || vw < 10 || vh < 10) { g.Clear(Color.Black); return; }

            g.SmoothingMode = SmoothingMode.None;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.CompositingQuality = CompositingQuality.HighSpeed;
            g.PixelOffsetMode = PixelOffsetMode.HighSpeed;

            // cámara
            int cx = (int)(px - vw / 2f), cy = (int)(py - vh / 2f - 40);
            if (shake > 0)
            {
                float k = Math.Min(1f, shake * 3f) * 7f;
                cx += (int)((rnd.NextDouble() - 0.5) * k); cy += (int)((rnd.NextDouble() - 0.5) * k);
            }
            camX = Math.Max(0, Math.Min(W - vw, cx));
            camY = Math.Max(0, Math.Min(H - vh, cy));

            g.DrawImage(bg, new Rectangle(0, 0, vw, vh), camX, camY, vw, vh, GraphicsUnit.Pixel);

            DibujarSuelo(g);
            DibujarObjetos(g, vw, vh);
            DibujarProyectilesYFx(g);
            DibujarAmbienteSuperior(g, vw, vh);
            DibujarHUD(g, vw, vh);
        }

        // ---------------------------------------------------------- suelo
        private void DibujarSuelo(Graphics g)
        {
            DibujarAguaAnimada(g);

            // portal de entrada (decorativo)
            Gfx.Centro(g, glowMorado, EntradaX - camX, EntradaY - camY - 40, 4);

            // sellos
            float pulso = 5 + 2f * (float)Math.Sin(tiempo * 3f);
            for (int i = 0; i < sellos.Count; i++)
            {
                Sello s = sellos[i];
                float sx = s.X - camX, sy = s.Y - camY;
                if (sx < -200 || sx > Width + 200 || sy < -200 || sy > Height + 200) continue;
                Gfx.Centro(g, s.Activo ? glowCian : glowMorado, sx, sy, (int)pulso);
                Gfx.Centro(g, s.Activo ? Arte.SelloLimpio : Arte.SelloRoto, sx, sy, -1);
            }

            // anomalías
            int fa = ((int)(tiempo * 8f)) % 6;
            for (int i = 0; i < anoms.Count; i++)
            {
                Anomalia a = anoms[i];
                if (!a.Activa) continue;
                float sx = a.X - camX, sy = a.Y - camY;
                if (sx < -300 || sx > Width + 300 || sy < -300 || sy > Height + 300) continue;
                Gfx.Centro(g, glowMorado, sx, sy, 5);
                Gfx.Centro(g, Arte.Anomalia[fa], sx, sy, 8);
            }

            // avisos de los ataques del jefe
            if (jefe.Viva && jefe.Activo && jefe.Ataque != 0)
            {
                float sx = jefe.X - camX, sy = jefe.Y - camY;
                SmoothingMode sm = g.SmoothingMode; g.SmoothingMode = SmoothingMode.AntiAlias;
                if (jefe.Ataque == 2 && jefe.TAt < 0.6f)
                {
                    using (Pen p = new Pen(Color.FromArgb(70, 255, 60, 60), 56f))
                        g.DrawLine(p, sx, sy, sx + jefe.Dx * 720f, sy + jefe.Dy * 720f);
                }
                else if (jefe.Ataque == 3 && jefe.TAt < 0.9f)
                {
                    float k = 0.4f + 0.6f * jefe.TAt / 0.9f;
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(40, 255, 80, 200)))
                        g.FillEllipse(b, sx - 190, sy - 110, 380, 220);
                    using (Pen p = new Pen(Color.FromArgb(190, 255, 120, 230), 3f))
                        g.DrawEllipse(p, sx - 190 * k, sy - 110 * k, 380 * k, 220 * k);
                    using (Pen p = new Pen(Color.FromArgb(230, 255, 120, 230), 3f))
                        g.DrawEllipse(p, sx - 190, sy - 110, 380, 220);
                }
                g.SmoothingMode = sm;
            }
        }

        // ---------------------------------------------------------- objetos ordenados por profundidad
        private void DibujarObjetos(Graphics g, int vw, int vh)
        {
            int ni = 0;
            nGlow = 0;
            int minx = camX - 160, maxx = camX + vw + 160, miny = camY - 20, maxy = camY + vh + 460;

            for (int i = 0; i < props.Count && ni < items.Length - 40; i++)
            {
                Prop p = props[i];
                if (p.Baked || p.X < minx || p.X > maxx || p.Y < miny || p.Y > maxy) continue;
                items[ni].Y = p.Y; items[ni].T = 0; items[ni].I = i; ni++;
                if (nGlow < glowProps.Length && TieneBrillo(p.I)) glowProps[nGlow++] = i;
            }
            for (int i = 0; i < enemigos.Count; i++)
            {
                Enemigo e = enemigos[i];
                if (!e.Viva && e.T != Tipo.Jefe && e.Muerte > 1.2f) continue;
                if (e.X < minx || e.X > maxx || e.Y < miny || e.Y > maxy) continue;
                items[ni].Y = e.Y; items[ni].T = 1; items[ni].I = i; ni++;
            }
            items[ni].Y = py; items[ni].T = 2; ni++;
            if (hadaEstado == 1) { items[ni].Y = hadaY + 60; items[ni].T = 3; ni++; }
            else { items[ni].Y = CageY; items[ni].T = 4; ni++; }
            if (fragVisible) { items[ni].Y = fragY; items[ni].T = 5; ni++; }
            if (portalActivo) { items[ni].Y = PortalY; items[ni].T = 6; ni++; }
            items[ni].Y = EntradaY; items[ni].T = 7; ni++;
            if (!puertaAbierta) { items[ni].Y = GateY - 2; items[ni].T = 8; ni++; }
            for (int i = 0; i < drops.Count && ni < items.Length - 1; i++) { items[ni].Y = drops[i].Y; items[ni].T = 9; items[ni].I = i; ni++; }

            Array.Sort(items, 0, ni, cmp);

            for (int n = 0; n < ni; n++)
            {
                switch (items[n].T)
                {
                    case 0:
                        {
                            Prop p = props[items[n].I];
                            float amp = AmpViento(p.I);
                            Bitmap spp = Arte.S[p.I];
                            if (spp.Height > 150 && py < p.Y && py > p.Y - spp.Height * 0.95f && Math.Abs(px - p.X) < spp.Width * 0.5f)
                                Gfx.Pies(g, spp, p.X - camX, p.Y - camY, 4);
                            else if (amp > 0f) DibujarMeciendo(g, Arte.S[p.I], p.X - camX, p.Y - camY, amp * (0.8f + 0.5f * (float)Math.Sin(tiempo * 0.35f)), p.X * 0.017f + p.Y * 0.005f);
                            else Gfx.Pies(g, Arte.S[p.I], p.X - camX, p.Y - camY, -1);
                            break;
                        }
                    case 1: DibujarEnemigo(g, enemigos[items[n].I]); break;
                    case 2: DibujarJugador(g); break;
                    case 3: DibujarHada(g, false); break;
                    case 4: DibujarHada(g, true); break;
                    case 5:
                        {
                            float bob = (float)Math.Sin(tiempo * 3f) * 6f;
                            float sx = fragX - camX, sy = fragY - camY;
                            Gfx.Centro(g, glowCian, sx, sy - 40 + bob, 9);
                            InterpolationMode imf = g.InterpolationMode;
                            g.InterpolationMode = InterpolationMode.Bilinear;
                            Gfx.Dibujar(g, Arte.Fragmento[((int)(tiempo * 6f)) % 6], new Rectangle((int)sx - 44, (int)(sy - 8 + bob) - 128, 88, 128), -1);
                            g.InterpolationMode = imf;
                            break;
                        }
                    case 6:
                        {
                            float sx = PortalX - camX, sy = PortalY - camY;
                            Gfx.Centro(g, glowMorado, sx, sy - 60, 8);
                            Gfx.Pies(g, Arte.Portal[((int)(tiempo * 8f)) % 8], sx, sy, -1);
                            break;
                        }
                    case 7:
                        {
                            float sx = EntradaX - camX, sy = EntradaY - camY;
                            Gfx.Pies(g, Arte.Portal[((int)(tiempo * 6f)) % 8], sx, sy, 7);
                            break;
                        }
                    case 8:
                        {
                            float sx = GateX - camX, sy = GateY - camY;
                            Gfx.Centro(g, glowMorado, sx, sy - 100, 7);
                            Bitmap b = Arte.Velo[((int)(tiempo * 8f)) % 8];
                            InterpolationMode im = g.InterpolationMode;
                            g.InterpolationMode = InterpolationMode.Bilinear;
                            Gfx.Dibujar(g, b, new Rectangle((int)sx - 48, (int)sy - 215, 96, 205), 8);
                            g.InterpolationMode = im;
                            break;
                        }
                    case 9:
                        {
                            Drop d = drops[items[n].I];
                            Bitmap b = Arte.Gema[((int)(tiempo * 6f + d.T * 4f)) % 6];
                            float bob = (float)Math.Sin(tiempo * 4f + d.T) * 3f;
                            float sx = d.X - camX, sy = d.Y - camY + bob;
                            Gfx.Centro(g, glowCian, sx, sy - 14, 6);
                            InterpolationMode im = g.InterpolationMode;
                            g.InterpolationMode = InterpolationMode.Bilinear;
                            Gfx.Dibujar(g, b, new Rectangle((int)sx - 20, (int)sy - 55, 40, 55), -1);
                            g.InterpolationMode = im;
                            break;
                        }
                }
            }

            // resplandores de llamas, faroles y cristales
            float flicker = 3 + (float)Math.Sin(tiempo * 9f) * 1f;
            for (int i = 0; i < nGlow; i++)
            {
                Prop p = props[glowProps[i]];
                float sx = p.X - camX, sy = p.Y - camY;
                switch (p.I)
                {
                    case Arte.BRASERO: Gfx.Centro(g, glowAzul, sx, sy - 82, (int)(flicker + 1)); break;
                    case Arte.FOGATA: Gfx.Centro(g, glowFuego, sx, sy - 40, (int)(flicker + 2)); break;
                    case Arte.ORBE: Gfx.Centro(g, glowMorado, sx, sy - 80, (int)(flicker + 1)); break;
                    case Arte.LINTERNA: Gfx.Centro(g, glowCian, sx + 17, sy - 150, (int)(flicker + 1)); break;
                    case Arte.MONOLITO: case Arte.MONOLITO_B: Gfx.Centro(g, glowCian, sx, sy - 100, 2); break;
                    case Arte.SETAS_A: Gfx.Centro(g, glowCian, sx, sy - 22, 3); break;
                    case Arte.SETAS_R: Gfx.Centro(g, glowMorado, sx, sy - 22, 3); break;
                    case Arte.CRIS_CIAN: Gfx.Centro(g, glowCian, sx, sy - 50, (int)flicker); break;
                    case Arte.CRIS_GRANDE: Gfx.Centro(g, glowAzul, sx, sy - 100, (int)flicker); break;
                    default: Gfx.Centro(g, glowMorado, sx, sy - 50, (int)flicker); break;
                }
            }

            DibujarLuciernagas(g);
        }

        private static bool TieneBrillo(int id)
        {
            return id == Arte.BRASERO || id == Arte.FOGATA || id == Arte.ORBE || id == Arte.LINTERNA ||
                   id == Arte.MONOLITO || id == Arte.MONOLITO_B || id == Arte.SETAS_A || id == Arte.SETAS_R ||
                   id == Arte.CRIS_CIAN || id == Arte.CRIS_VIO || id == Arte.CRIS_GRANDE;
        }

        // destellos que centellean sobre el río y los estanques
        private void DibujarDestellosAgua(Graphics g)
        {
            if (glintsAgua == null) return;
            using (SolidBrush sb = new SolidBrush(Color.White))
                for (int i = 0; i < glintsAgua.Length; i++)
                {
                    float sx = glintsAgua[i].X - camX, sy = glintsAgua[i].Y - camY;
                    if (sx < -10 || sx > Width + 10 || sy < -10 || sy > Height + 10) continue;
                    float k = (float)Math.Sin(tiempo * 2.2f + glintFase[i]);
                    if (k < 0.45f) continue;
                    int a = (int)(220 * (k - 0.45f) / 0.55f);
                    sb.Color = Color.FromArgb(a, aguaCols[6]);
                    g.FillRectangle(sb, sx - 5, sy, 10, 2);
                    g.FillRectangle(sb, sx - 2, sy - 1, 4, 4);
                }
        }

        private void DibujarSombra(Graphics g, float sx, float sy, float rx)
        {
            g.FillEllipse(brSombra, sx - rx, sy - rx * 0.28f, rx * 2f, rx * 0.56f);
        }

        private void DibujarJugador(Graphics g)
        {
            float sx = px - camX, sy = py - camY;
            Bitmap b = SpriteJugador();
            int attr = -1;
            if (estado != Est.Muerto)
            {
                if (pflash > 0) attr = Gfx.Rojo;
                else if (pinv > 0 && ((int)(pinv * 18f)) % 2 == 0) attr = 4;
                else if (pdash >= 0) attr = 6;
                DibujarSombra(g, sx, sy, 24);
            }
            Gfx.Pies(g, b, sx, sy, attr);
        }

        private void DibujarEnemigo(Graphics g, Enemigo e)
        {
            float sx = e.X - camX, sy = e.Y - camY;
            if (e.C == Cria.Sirena && e.Sumergida && e.Viva)
            {
                // bajo el agua: solo se ven las ondas de su estela
                SmoothingMode smo = g.SmoothingMode; g.SmoothingMode = SmoothingMode.AntiAlias;
                for (int k = 0; k < 2; k++)
                {
                    float ph = (tiempo * 0.9f + k * 0.5f) % 1f, rr = 8f + ph * 26f;
                    using (Pen pen = new Pen(Color.FromArgb((int)(150 * (1f - ph)), 190, 240, 255), 2f)) g.DrawEllipse(pen, sx - rr, sy - rr * 0.5f, rr * 2, rr);
                }
                g.SmoothingMode = smo;
                return;
            }
            Bitmap b = SpriteEnemigo(e);
            int attr = -1;
            if (!e.Viva)
            {
                if (!Fauna.EsJefe(e.C))
                    attr = Math.Max(0, Math.Min(10, (int)Math.Round(10f * (1f - e.Muerte / 1.2f))));
            }
            else if (e.Flash > 0) attr = Gfx.Blanco;
            else if (e.T == Tipo.Jefe && e.Ataque == 2 && e.TAt < 0.6f && ((int)(e.TAt * 14f)) % 2 == 0) attr = Gfx.Rojo;
            float hover = e.C == Cria.Espectro ? -14f - (float)Math.Sin(tiempo * 3f + e.X) * 5f : 0f;
            if (e.C == Cria.Sirena) { sy += 10; }
            if ((e.Viva || e.T == Tipo.Jefe) && e.C != Cria.Espectro && e.C != Cria.Sirena) DibujarSombra(g, sx, sy, e.Radio * 1.5f);
            if (e.C == Cria.Sirena && e.Viva)
                using (Pen pen = new Pen(Color.FromArgb(120, 190, 240, 255), 2f)) g.DrawEllipse(pen, sx - 30, sy - 10, 60, 20);
            if (e.T == Tipo.Jefe && e.Fase == 2 && e.Viva) Gfx.Centro(g, e.C == Cria.Ignarax ? glowFuego : glowMorado, sx, sy - 70, 6);
            Gfx.Pies(g, b, sx, sy + hover, attr);
            if (e.Viva && e.T != Tipo.Jefe && e.Hp < e.HpMax)
            {
                int w = 40, y = (int)(sy + hover - b.Height - 10);
                g.FillRectangle(Brushes.Black, sx - w / 2f - 1, y - 1, w + 2, 6);
                using (SolidBrush br = new SolidBrush(Color.FromArgb(220, 60, 60)))
                    g.FillRectangle(br, sx - w / 2f, y, w * e.Hp / (float)e.HpMax, 4);
                if (!Fauna.EsJefe(e.C) && e.Hp <= e.HpMax * 0.3f)
                    using (SolidBrush sb = new SolidBrush(Color.FromArgb(255, 170, 230))) g.DrawString("[C] capturar", fPeq, sb, sx - 36, y - 20);
            }
        }

        private void DibujarJugador2(Graphics g)
        {
            float sx = px - camX, sy = py - camY;
            Bitmap b = SpriteJugador();
            int attr = -1;
            if (estado != Est.Muerto)
            {
                if (pflash > 0) attr = Gfx.Rojo;
                else if (pinv > 0 && ((int)(pinv * 18f)) % 2 == 0) attr = 4;
                else if (pdash >= 0) attr = 6;
                DibujarSombra(g, sx, sy, 24);
            }
            Gfx.Pies(g, b, sx, sy, attr);
        }

        private void DibujarEnemigo2(Graphics g, Enemigo e)
        {
            float sx = e.X - camX, sy = e.Y - camY;
            Bitmap b = SpriteEnemigo(e);
            int attr = -1;
            if (!e.Viva)
            {
                if (e.T != Tipo.Jefe)
                    attr = Math.Max(0, Math.Min(10, (int)Math.Round(10f * (1f - e.Muerte / 1.2f))));
            }
            else if (e.Flash > 0) attr = Gfx.Blanco;
            else if (e.T == Tipo.Jefe && e.Ataque == 2 && e.TAt < 0.6f && ((int)(e.TAt * 14f)) % 2 == 0) attr = Gfx.Rojo;

            if (e.Viva || e.T == Tipo.Jefe) DibujarSombra(g, sx, sy, e.Radio * 1.5f);
            if (e.T == Tipo.Jefe && e.Fase == 2 && e.Viva) Gfx.Centro(g, glowMorado, sx, sy - 70, 6);
            Gfx.Pies(g, b, sx, sy, attr);

            if (e.Viva && e.T != Tipo.Jefe && e.Hp < e.HpMax)
            {
                int w = 40, y = (int)(sy - b.Height - 10);
                g.FillRectangle(Brushes.Black, sx - w / 2f - 1, y - 1, w + 2, 6);
                using (SolidBrush br = new SolidBrush(Color.FromArgb(220, 60, 60)))
                    g.FillRectangle(br, sx - w / 2f, y, w * e.Hp / (float)e.HpMax, 4);
            }
        }

        private void DibujarHada(Graphics g, bool enjaulada)
        {
            if (enjaulada)
            {
                float sx = CageX - camX, sy = CageY - camY;
                float bob = (float)Math.Sin(tiempo * 3f) * 4f;
                Bitmap f = hHada.Get(0, ((int)(tiempo * 5f)) % 4, false);
                Gfx.Centro(g, glowAzul, sx, sy - 50, 4);
                Gfx.Centro(g, f, sx, sy - 52 + bob, -1);
                // jaula de cristal (translúcida) alrededor del hada
                InterpolationMode im0 = g.InterpolationMode;
                g.InterpolationMode = InterpolationMode.Bilinear;
                Gfx.Dibujar(g, Arte.Jaula[((int)(tiempo * 5f)) % 6], new Rectangle((int)sx - 60, (int)sy + 10 - 160, 120, 160), 6);
                g.InterpolationMode = im0;
                return;
            }

            float hx = hadaX - camX, hy = hadaY - camY + (float)Math.Sin(tiempo * 3f) * 5f;
            Bitmap b;
            if (hadaCast >= 0) b = hHada.Get(5, 1 + Math.Min(2, (int)(hadaCast / 0.45f * 3f)), false);
            else if (hadaFeliz > 0) b = hHada.Get(0, ((int)(tiempo * 6f)) % 4, false);
            else b = hHada.Get(hadaDer ? 4 : 3, ((int)(tiempo * 9f)) % 4, false);
            Gfx.Centro(g, glowAzul, hx, hy, 5);
            DibujarSombra(g, hx, hy + 44 - (float)Math.Sin(tiempo * 3f) * 5f, 14);
            Gfx.Centro(g, b, hx, hy, -1);
        }

        // ---------------------------------------------------------- proyectiles y efectos
        private void DibujarProyectilesYFx(Graphics g)
        {
            for (int i = 0; i < proys.Count; i++)
            {
                Proyectil p = proys[i];
                float sx = p.X - camX, sy = p.Y - camY;
                if (sx < -80 || sx > Width + 80 || sy < -80 || sy > Height + 80) continue;

                if (p.Kind == 0)
                {
                    float l = (float)Math.Sqrt(p.Vx * p.Vx + p.Vy * p.Vy);
                    float ux = p.Vx / l, uy = p.Vy / l;
                    using (Pen pen = new Pen(Color.FromArgb(245, 235, 170), 3f))
                        g.DrawLine(pen, sx - ux * 30, sy - uy * 30, sx, sy);
                    g.FillEllipse(Brushes.White, sx - 3, sy - 3, 7, 7);
                }
                else if (p.Kind == 3)
                {
                    Gfx.Centro(g, glowCian, sx, sy, 8);
                    g.FillEllipse(Brushes.White, sx - 4, sy - 4, 9, 9);
                }
                else
                {
                    Bitmap b = Arte.OrbeDe(p.Kind)[((int)(p.Anim * 14f)) % 4];
                    float esc = p.Kind == 2 ? 0.55f : 0.85f;
                    float ang = (float)(Math.Atan2(p.Vy, p.Vx) * 180.0 / Math.PI);
                    InterpolationMode im = g.InterpolationMode;
                    g.InterpolationMode = InterpolationMode.Bilinear;
                    g.TranslateTransform(sx, sy);
                    g.RotateTransform(ang);
                    g.DrawImage(b, new Rectangle((int)(-b.Width * esc / 2), (int)(-b.Height * esc / 2), (int)(b.Width * esc), (int)(b.Height * esc)));
                    g.ResetTransform();
                    g.InterpolationMode = im;
                }
            }

            for (int i = 0; i < fxs.Count; i++)
            {
                FxAnim f = fxs[i];
                float sx = f.X - camX, sy = f.Y - camY;
                Bitmap b; float dur;
                if (f.Kind == 0) { dur = 0.4f; b = Arte.Chispa[Math.Min(5, (int)(f.T / dur * 6f))]; }
                else { dur = f.Kind == 1 ? 0.9f : 0.7f; b = (f.Kind == 1 ? Arte.Anillo : Arte.AnilloRosa)[Math.Min(5, (int)(f.T / dur * 6f))]; }
                int w = (int)(b.Width * f.Esc), h = (int)(b.Height * f.Esc);
                int attr = Math.Max(1, 10 - (int)(f.T / dur * 8f));
                InterpolationMode im = g.InterpolationMode;
                g.InterpolationMode = InterpolationMode.Bilinear;
                Gfx.Dibujar(g, b, new Rectangle((int)sx - w / 2, (int)sy - h / 2, w, h), attr);
                g.InterpolationMode = im;
            }

            for (int i = 0; i < flots.Count; i++)
            {
                Flot f = flots[i];
                float sx = f.X - camX, sy = f.Y - camY;
                int a = (int)(255 * Math.Max(0f, 1f - f.T / 0.9f));
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(a, 0, 0, 0)))
                using (SolidBrush br = new SolidBrush(Color.FromArgb(a, f.C)))
                {
                    g.DrawString(f.S, fDano, sb, sx - 9, sy + 1);
                    g.DrawString(f.S, fDano, br, sx - 10, sy);
                }
            }
        }
    }
}
