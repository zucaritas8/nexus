using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace PruebaNexus
{
    internal sealed partial class NivelUno
    {
        // Devuelve el texto del objetivo y la posición a la que apunta la brújula
        private string Objetivo(out float tx, out float ty)
        {
            string g1 = Historia.Guardian(nivelNum), sel = Historia.NombreSello(nivelNum);
            if (modoCaza) { tx = px; ty = py; return "Modo Caza: captura (C) o derrota criaturas"; }
            if (fragTomado) { tx = PortalX; ty = PortalY; return nivelNum >= 4 ? "Cruza el portal final" : "Cruza el portal al siguiente reino"; }
            if (bossMuerto)
            {
                if (fragVisible) { tx = fragX; ty = fragY; return "Recoge el Fragmento Nexus"; }
                tx = jefe.X; ty = jefe.Y; return g1 + " ha caído...";
            }
            if (puertaAbierta) { tx = BossX; ty = BossY; return "Derrota a " + g1 + ", el Guardián Corrupto"; }
            if (!sellos[0].Activo) { tx = sellos[0].X; ty = sellos[0].Y; return "Activa: " + sel + " I (" + sellosOk + "/3)"; }
            if (hadaEstado == 0 && !sellos[1].Activo) { tx = CageX; ty = CageY; return "Libera al hada atrapada por los lobos (" + sellosOk + "/3)"; }
            if (!sellos[1].Activo) { tx = sellos[1].X; ty = sellos[1].Y; return "Activa: " + sel + " II (" + sellosOk + "/3)"; }
            if (!sellos[2].Activo) { tx = sellos[2].X; ty = sellos[2].Y; return "Activa: " + sel + " III (" + sellosOk + "/3)"; }
            tx = GateX; ty = GateY; return "Ve a la " + Historia.NombrePuerta(nivelNum);
        }

        private void Texto(Graphics g, string s, Font f, Color c, float x, float y)
        {
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(200, 0, 0, 0)))
                g.DrawString(s, f, sb, x + 1, y + 1);
            using (SolidBrush br = new SolidBrush(c))
                g.DrawString(s, f, br, x, y);
        }

        private void DibujarHUD(Graphics g, int vw, int vh)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // ---------- tarjeta del jugador ----------
            using (SolidBrush b = new SolidBrush(Color.FromArgb(215, 44, 28, 16)))
                g.FillRectangle(b, 12, 12, 340, 96);
            using (Pen p = new Pen(Medieval.Oro, 2.5f))
                g.DrawRectangle(p, 12, 12, 340, 96);
            g.DrawImage(retCab, new Rectangle(20, 20, 80, 80));
            using (Pen p = new Pen(Color.Gold, 2f)) g.DrawRectangle(p, 20, 20, 80, 80);

            Texto(g, NombreJug(), fTitulo, Color.Gold, 110, 18);
            float r = php / (float)phpMax;
            Color cv = r > 0.5f ? Color.FromArgb(90, 220, 110) : (r > 0.25f ? Color.FromArgb(240, 200, 60) : Color.FromArgb(235, 70, 70));
            g.FillRectangle(Brushes.Black, 110, 46, 232, 20);
            using (SolidBrush b = new SolidBrush(cv)) g.FillRectangle(b, 112, 48, 228 * Math.Max(0f, r), 16);
            Texto(g, php + " / " + phpMax, fPeq, Color.White, 190, 48);
            if (hadaEstado == 1) Texto(g, "✦ Bendición de Lumi", fPeq, Color.FromArgb(140, 230, 255), 110, 72);
            else Texto(g, "Hada sin liberar", fPeq, Color.FromArgb(150, 150, 190), 110, 72);
            if (modoCaza)
            {
                string tt = "⏳ " + ((int)Math.Max(0, cazaT) / 60) + ":" + ((int)Math.Max(0, cazaT) % 60).ToString("00") + "   Puntos " + cazaPts;
                SizeF tsz = g.MeasureString(tt, fTitulo);
                using (SolidBrush bb = new SolidBrush(Color.FromArgb(200, 40, 24, 14))) g.FillRectangle(bb, (vw - tsz.Width) / 2f - 14, 56, tsz.Width + 28, 34);
                using (Pen pp = new Pen(Medieval.Oro, 2f)) g.DrawRectangle(pp, (vw - tsz.Width) / 2f - 14, 56, tsz.Width + 28, 34);
                Texto(g, tt, fTitulo, Color.FromArgb(250, 232, 170), (vw - tsz.Width) / 2f, 60);
            }
            Texto(g, modoCaza ? "Caza · Capturadas " + cazaCapt + " · Derrotadas " + cazaKill : Historia.NombreSello(nivelNum) + "s " + sellosOk + "/3  ·  Fragmentos " + Sesion.Fragmentos, fPeq, Color.White, 110, 88 - 2);

            // ---------- objetivo + brújula ----------
            float tx, ty;
            string obj = Objetivo(out tx, out ty);
            SizeF sz = g.MeasureString(obj, fTexto);
            float ow = sz.Width + 70, ox = (vw - ow) / 2f;
            using (SolidBrush b = new SolidBrush(Color.FromArgb(170, 8, 12, 32)))
                g.FillRectangle(b, ox, 12, ow, 34);
            using (Pen p = new Pen(Color.FromArgb(180, 255, 215, 90), 1.5f))
                g.DrawRectangle(p, ox, 12, ow, 34);
            Texto(g, obj, fTexto, Color.White, ox + 52, 17);
            float ang = (float)Math.Atan2(ty - py, tx - px);
            PointF c0 = new PointF(ox + 26, 29);
            PointF[] fl =
            {
                new PointF(c0.X + (float)Math.Cos(ang) * 13, c0.Y + (float)Math.Sin(ang) * 13),
                new PointF(c0.X + (float)Math.Cos(ang + 2.5) * 11, c0.Y + (float)Math.Sin(ang + 2.5) * 11),
                new PointF(c0.X + (float)Math.Cos(ang - 2.5) * 11, c0.Y + (float)Math.Sin(ang - 2.5) * 11)
            };
            g.FillPolygon(Brushes.Gold, fl);

            // ---------- aviso temporal ----------
            if (toastT > 0 && estado != Est.Dialogo)
            {
                SizeF ts = g.MeasureString(toast, fPeq);
                float tw = ts.Width + 30, tx0 = (vw - tw) / 2f;
                int a = (int)(220 * Math.Min(1f, toastT));
                using (SolidBrush b = new SolidBrush(Color.FromArgb(a * 3 / 4, 10, 14, 40)))
                    g.FillRectangle(b, tx0, 54, tw, 28);
                using (SolidBrush b = new SolidBrush(Color.FromArgb(a + 35 > 255 ? 255 : a + 35, 235, 245, 255)))
                    g.DrawString(toast, fPeq, b, tx0 + 15, 59);
            }

            // ---------- barra del jefe ----------
            if (jefe.Activo && (jefe.Viva || jefe.Muerte < 2.5f))
            {
                int bw = Math.Min(720, vw - 440), bx = (vw - bw) / 2, by = 100;
                Texto(g, Fauna.Nombre(jefe.C).ToUpper(), fTitulo, jefe.Fase == 2 ? Color.FromArgb(255, 140, 240) : Color.FromArgb(255, 200, 120), bx, by - 26);
                g.FillRectangle(Brushes.Black, bx - 3, by - 3, bw + 6, 24);
                float jr = jefe.Hp / (float)jefe.HpMax;
                Color c1 = jefe.Fase == 2 ? Color.FromArgb(200, 70, 220) : Color.FromArgb(220, 60, 50);
                Color c2 = jefe.Fase == 2 ? Color.FromArgb(110, 40, 190) : Color.FromArgb(150, 30, 30);
                if (jr > 0)
                    using (LinearGradientBrush lg = new LinearGradientBrush(new Rectangle(bx, by, bw, 18), c1, c2, 90f))
                        g.FillRectangle(lg, bx, by, bw * jr, 18);
                using (Pen p = new Pen(Color.White, 2f)) g.DrawLine(p, bx + bw / 2, by - 3, bx + bw / 2, by + 21);
                using (Pen p = new Pen(Color.Gold, 2f)) g.DrawRectangle(p, bx - 3, by - 3, bw + 6, 24);
            }

            DibujarMinimapa(g, vw);

            // ---------- indicación de interacción ----------
            if (promptObj >= 0 && estado == Est.Jugando)
            {
                float wx, wy; string t;
                if (promptObj == 10) { wx = CageX; wy = CageY - 110; t = "Mantén [E]: calmar y domesticar al hada"; }
                else { wx = sellos[promptObj].X; wy = sellos[promptObj].Y - 80; t = "Mantén [E]: purificar sello"; }
                float sx = wx - camX, sy = wy - camY;
                SizeF s2 = g.MeasureString(t, fPeq);
                using (SolidBrush b = new SolidBrush(Color.FromArgb(190, 8, 12, 32)))
                    g.FillRectangle(b, sx - s2.Width / 2 - 8, sy - 4, s2.Width + 16, 24);
                Texto(g, t, fPeq, Color.White, sx - s2.Width / 2, sy);
                if (holdObj == promptObj && holdT > 0)
                {
                    g.FillRectangle(Brushes.Black, sx - 52, sy + 24, 104, 8);
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(90, 220, 255)))
                        g.FillRectangle(b, sx - 50, sy + 26, 100 * Math.Min(1f, holdT), 4);
                }
            }

            // ---------- controles ----------
            if (tiempo < 25f && estado == Est.Jugando)
                Texto(g, "WASD mover · J / Espacio atacar · Shift esquivar · E interactuar · Esc menú", fPeq, Color.FromArgb(200, 210, 230, 255), 16, vh - 30);

            // ---------- velos ----------
            if (estado == Est.Pausa || estado == Est.Fin || estado == Est.Muerto)
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(estado == Est.Muerto ? 150 : 140, 0, 0, 10)))
                    g.FillRectangle(b, 0, 0, vw, vh);
                if (estado == Est.Pausa && pausaSimple)
                {
                    SizeF s3 = g.MeasureString("PAUSA", fGrande);
                    Texto(g, "PAUSA", fGrande, Color.White, (vw - s3.Width) / 2, vh / 2 - 30);
                }
            }
            g.SmoothingMode = SmoothingMode.None;
        }

        private void DibujarMinimapa(Graphics g, int vw)
        {
            int mx = vw - MW - 16, my = 16;
            float ms = MW / (float)W;
            g.DrawImage(miniBg, new Rectangle(mx, my, MW, MH));
            g.SetClip(new Rectangle(mx, my, MW, MH));
            g.TranslateTransform(mx, my);

            using (Pen p = new Pen(Color.FromArgb(220, 255, 215, 90), 2f))
            {
                p.DashStyle = DashStyle.Dot;
                g.DrawLines(p, miniRuta);
            }

            // puerta
            using (SolidBrush b = new SolidBrush(puertaAbierta ? Color.LimeGreen : Color.Gold))
                g.FillRectangle(b, GateX * ms - 4, GateY * ms - 2, 8, 5);

            // sellos
            for (int i = 0; i < sellos.Count; i++)
            {
                float x = sellos[i].X * ms, y = sellos[i].Y * ms;
                PointF[] d = { new PointF(x, y - 5), new PointF(x + 4, y), new PointF(x, y + 5), new PointF(x - 4, y) };
                using (SolidBrush b = new SolidBrush(sellos[i].Activo ? Color.FromArgb(90, 230, 255) : Color.FromArgb(190, 90, 255)))
                    g.FillPolygon(b, d);
            }
            if (hadaEstado == 0)
                using (SolidBrush b = new SolidBrush(Color.HotPink)) g.FillEllipse(b, CageX * ms - 3, CageY * ms - 3, 7, 7);

            // enemigos
            using (SolidBrush b = new SolidBrush(Color.FromArgb(235, 60, 60)))
                for (int i = 0; i < enemigos.Count; i++)
                {
                    Enemigo e = enemigos[i];
                    if (!e.Viva || e.T == Tipo.Jefe) continue;
                    g.FillRectangle(b, e.X * ms - 1.5f, e.Y * ms - 1.5f, 3, 3);
                }
            if (jefe.Viva)
            {
                float k = 6 + 2 * (float)Math.Sin(tiempo * 5f);
                using (SolidBrush b = new SolidBrush(Color.Red)) g.FillEllipse(b, jefe.X * ms - k / 2, jefe.Y * ms - k / 2, k, k);
                g.DrawEllipse(Pens.White, jefe.X * ms - k / 2, jefe.Y * ms - k / 2, k, k);
            }
            if (fragVisible)
                using (SolidBrush b = new SolidBrush(Color.Gold)) g.FillEllipse(b, fragX * ms - 4, fragY * ms - 4, 8, 8);
            if (portalActivo)
                using (SolidBrush b = new SolidBrush(Color.Cyan)) g.FillEllipse(b, PortalX * ms - 4, PortalY * ms - 4, 9, 9);

            // zona visible
            using (Pen p = new Pen(Color.FromArgb(120, 255, 255, 255), 1f))
                g.DrawRectangle(p, camX * ms, camY * ms, Width * ms, Height * ms);

            // jugador (flecha)
            float a = (float)Math.Atan2(pfy, pfx), qx = px * ms, qy = py * ms;
            PointF[] tri =
            {
                new PointF(qx + (float)Math.Cos(a) * 6, qy + (float)Math.Sin(a) * 6),
                new PointF(qx + (float)Math.Cos(a + 2.5) * 5, qy + (float)Math.Sin(a + 2.5) * 5),
                new PointF(qx + (float)Math.Cos(a - 2.5) * 5, qy + (float)Math.Sin(a - 2.5) * 5)
            };
            g.FillPolygon(Brushes.White, tri);
            g.DrawPolygon(Pens.Black, tri);

            g.ResetTransform();
            g.ResetClip();
            using (Pen p = new Pen(Color.FromArgb(220, 70, 200, 255), 2f))
                g.DrawRectangle(p, mx, my, MW, MH);
        }
    }
}
