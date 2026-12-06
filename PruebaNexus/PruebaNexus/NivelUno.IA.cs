using System;
using System.Drawing;

namespace PruebaNexus
{
    // Inteligencia de las criaturas. Cada criatura usa un "arquetipo" (cuerpo a cuerpo, embestida,
    // tirador, jefe) con parámetros propios según su especie (ver Fauna).
    internal sealed partial class NivelUno
    {
        private void ActualizarEnemigo(Enemigo e, float dt)
        {
            if (!e.Viva)
            {
                if (e.Muerte < 0) e.Muerte = 0;
                e.Muerte += dt;
                return;
            }
            if (e.Flash > 0) e.Flash -= dt;
            if (e.Cd > 0) e.Cd -= dt;
            if (e.CdAlt > 0) e.CdAlt -= dt;
            if (Math.Abs(e.Kx) + Math.Abs(e.Ky) > 6f)
            {
                if (e.C == Cria.Sirena) { e.Kx = e.Ky = 0; }
                else
                {
                    Mover(ref e.X, ref e.Y, e.Kx * dt, e.Ky * dt, Math.Min(e.Radio, 16f));
                    float k = Math.Min(1f, 10f * dt);
                    e.Kx -= e.Kx * k; e.Ky -= e.Ky * k;
                }
            }

            float dx = px - e.X, dy = py - e.Y;
            float dist = (float)Math.Sqrt(dx * dx + dy * dy) + 0.001f;
            e.Mov = false;
            if (!e.Registrada && dist < 620f) RegistrarVisto(e);

            // Lejos del jugador y sin alerta: no gasta CPU
            if (!e.Aggro && e.T != Tipo.Jefe && dist > 1500f) return;

            if (e.C == Cria.Sirena) { IASirena(e, dt, dx, dy, dist); return; }
            switch (e.T)
            {
                case Tipo.Bandido: IABandido(e, dt, dx, dy, dist); break;
                case Tipo.Lobo: IALobo(e, dt, dx, dy, dist); break;
                case Tipo.Centauro: IACentauro(e, dt, dx, dy, dist); break;
                default: IAJefe(e, dt, dx, dy, dist); break;
            }
        }

        private void Separar(Enemigo e, float dt)
        {
            for (int i = 0; i < enemigos.Count; i++)
            {
                Enemigo o = enemigos[i];
                if (o == e || !o.Viva || o.T == Tipo.Jefe || o.C == Cria.Sirena) continue;
                float dx = e.X - o.X, dy = e.Y - o.Y;
                float d2 = dx * dx + dy * dy;
                float m = (e.Radio + o.Radio) * 1.1f;
                if (d2 < m * m && d2 > 0.01f)
                {
                    float d = (float)Math.Sqrt(d2);
                    float push = (m - d) * 5f * dt;
                    Mover(ref e.X, ref e.Y, dx / d * push, dy / d * push, 12f);
                }
            }
        }

        private void Avanzar(Enemigo e, float dt, float dirx, float diry, float vel)
        {
            Mover(ref e.X, ref e.Y, dirx * vel * dt, diry * vel * dt, Math.Min(e.Radio, 16f));
            e.Mov = true; e.Anim += dt;
            Separar(e, dt);
        }

        // ---------------------------------------------------------- CUERPO A CUERPO: bandido, troll, gigante
        private void IABandido(Enemigo e, float dt, float dx, float dy, float dist)
        {
            if (!e.Aggro) { if (dist < 290f) e.Aggro = true; else return; }
            bool troll = e.C == Cria.Troll, gig = e.C == Cria.Gigante;
            float tGolpe = gig ? 0.65f : (troll ? 0.5f : 0.35f);
            float tFin = tGolpe + (gig ? 0.5f : 0.35f);
            float alcance = gig ? 100f : (troll ? 82f : 64f);
            float espera = gig ? 1.7f : (troll ? 1.3f : 0.9f);
            if (e.Ataque == 1)
            {
                e.TAt += dt;
                if (!e.Golpe && e.TAt >= tGolpe)
                {
                    e.Golpe = true;
                    if (gig)    // martillazo: onda de choque en área
                    {
                        fxs.Add(new FxAnim { X = e.X, Y = e.Y, Kind = 2, Esc = 1.2f });
                        shake = Math.Max(shake, 0.25f); Audio.Sfx("pulso");
                        if (dist < e.Radio + 150f) DanarJugador(e.Dmg, dx / dist, dy / dist);
                    }
                    else if (dist < e.Radio + alcance) DanarJugador(e.Dmg, dx / dist, dy / dist);
                }
                if (e.TAt >= tFin) { e.Ataque = 0; e.Cd = espera; }
                return;
            }
            e.D = DirDe(dx, dy);
            if (dist > alcance - 14f + e.Radio * 0.5f) Avanzar(e, dt, dx / dist, dy / dist, e.Vel);
            else if (e.Cd <= 0) { e.Ataque = 1; e.TAt = 0; e.Golpe = false; }
        }

        // ---------------------------------------------------------- EMBESTIDA: lobo, araña, minotauro, grifo, dragón
        private void IALobo(Enemigo e, float dt, float dx, float dy, float dist)
        {
            if (!e.Aggro) { if (dist < 340f) e.Aggro = true; else return; }
            float vc = 430f, dc = 0.28f, dtr = 125f, cdFin = 1.3f; int kindR = 2; int danoR = 7; bool ranged = true;
            switch (e.C)
            {
                case Cria.Arana: vc = 470f; dc = 0.26f; dtr = 135f; kindR = 4; danoR = 6; break;
                case Cria.Minotauro: vc = 560f; dc = 0.55f; dtr = 270f; cdFin = 1.8f; ranged = false; break;
                case Cria.Grifo: vc = 620f; dc = 0.5f; dtr = 320f; cdFin = 2.0f; ranged = false; break;
                case Cria.Dragon: vc = 480f; dc = 0.4f; dtr = 200f; cdFin = 1.6f; kindR = 5; danoR = 10; break;
            }
            if (e.Ataque == 1)          // embestida
            {
                e.TAt += dt;
                Mover(ref e.X, ref e.Y, e.Dx * vc * dt, e.Dy * vc * dt, 14f);
                e.Mov = true; e.Anim += dt * 1.5f;
                if (!e.Golpe && dist < e.Radio + 28f) { e.Golpe = true; DanarJugador(e.Dmg, dx / dist, dy / dist); }
                if (e.TAt >= dc) { e.Ataque = 0; e.Cd = cdFin; if (e.C == Cria.Grifo) e.Kx = e.Ky = 0; }
                return;
            }
            if (e.Ataque == 2)          // aliento / escupitajo
            {
                e.TAt += dt;
                if (!e.Golpe && e.TAt >= 0.35f)
                {
                    e.Golpe = true;
                    if (e.C == Cria.Dragon) { for (int i = -1; i <= 1; i++) DispararAlJugador(e.X, e.Y - 34f, 330f, danoR, kindR, i * 0.18f); }
                    else DispararAlJugador(e.X, e.Y - 26f, 300f, danoR, kindR, 0f);
                }
                if (e.TAt >= 0.75f) { e.Ataque = 0; e.CdAlt = 3.5f; }
                return;
            }
            e.D = DirDe(dx, dy);
            if (dist < dtr && e.Cd <= 0)
            {
                e.Ataque = 1; e.TAt = 0; e.Golpe = false; e.Dx = dx / dist; e.Dy = dy / dist;
            }
            else if (ranged && dist > 190f && dist < 360f && e.CdAlt <= 0 && e.Cd <= 0)
            {
                e.Ataque = 2; e.TAt = 0; e.Golpe = false;
            }
            else if (dist > 60f) Avanzar(e, dt, dx / dist, dy / dist, e.Vel);
        }

        // ---------------------------------------------------------- TIRADORES: centauro, druida, espectro
        private void IACentauro(Enemigo e, float dt, float dx, float dy, float dist)
        {
            if (!e.Aggro) { if (dist < 430f) e.Aggro = true; else return; }
            int kind = e.C == Cria.Druida ? 6 : (e.C == Cria.Espectro ? 8 : 0);
            float vel = e.C == Cria.Centauro ? 430f : 340f;
            if (e.Ataque == 1)
            {
                e.TAt += dt;
                if (!e.Golpe && e.TAt >= 0.55f)
                {
                    e.Golpe = true;
                    float ox = e.C == Cria.Centauro ? 46f : 40f;
                    if (e.C == Cria.Druida) { DispararAlJugador(e.X, e.Y - ox, vel, e.Dmg, kind, -0.18f); DispararAlJugador(e.X, e.Y - ox, vel, e.Dmg, kind, 0.18f); }
                    else DispararAlJugador(e.X, e.Y - ox, vel, e.Dmg, kind, (float)(rnd.NextDouble() - 0.5) * 0.12f);
                }
                if (e.TAt >= 0.9f)
                {
                    e.Ataque = 0; e.Cd = 2.0f;
                    if (e.C == Cria.Espectro) Teleport(e);
                }
                return;
            }
            e.D = DirDe(dx, dy);
            float mv = 0;
            if (dist < 190f) mv = -1f; else if (dist > 320f) mv = 1f;
            if (mv != 0) Avanzar(e, dt, dx / dist * mv, dy / dist * mv, e.Vel);
            if (dist < 520f && e.Cd <= 0) { e.Ataque = 1; e.TAt = 0; e.Golpe = false; }
        }

        // el espectro desaparece y reaparece cerca del jugador
        private void Teleport(Enemigo e)
        {
            fxs.Add(new FxAnim { X = e.X, Y = e.Y - 30, Kind = 0, Esc = 1.1f });
            for (int k = 0; k < 8; k++)
            {
                double a = rnd.NextDouble() * Math.PI * 2;
                PointF p = PuntoLibre(px + (float)Math.Cos(a) * 260f, py + (float)Math.Sin(a) * 200f, false);
                float ddx = p.X - px, ddy = p.Y - py;
                if (ddx * ddx + ddy * ddy > 150f * 150f) { e.X = p.X; e.Y = p.Y; break; }
            }
            fxs.Add(new FxAnim { X = e.X, Y = e.Y - 30, Kind = 0, Esc = 1.1f });
            e.Cd = 1.4f;
        }

        // ---------------------------------------------------------- SIRENA: solo vive en el agua, nada sumergida y emerge a disparar
        private bool MoverAgua(Enemigo e, float dx, float dy)
        {
            float nx = e.X + dx, ny = e.Y + dy;
            if (EnAgua(nx, ny) && EnAgua(nx - 24, ny) && EnAgua(nx + 24, ny) && EnAgua(nx, ny - 18) && EnAgua(nx, ny + 18)) { e.X = nx; e.Y = ny; return true; }
            float ox = e.X, oy = e.Y;
            if (EnAgua(e.X + dx, e.Y) && EnAgua(e.X + dx - 24, e.Y) && EnAgua(e.X + dx + 24, e.Y)) e.X += dx;
            if (EnAgua(e.X, e.Y + dy) && EnAgua(e.X, e.Y + dy - 18) && EnAgua(e.X, e.Y + dy + 18)) e.Y += dy;
            return Math.Abs(e.X - ox) + Math.Abs(e.Y - oy) > 0.01f;
        }

        private void IASirena(Enemigo e, float dt, float dx, float dy, float dist)
        {
            if (!e.Aggro) { if (dist < 560f) e.Aggro = true; else return; }
            e.D = DirDe(dx, dy);
            if (e.Sumergida)
            {
                // nada bajo la superficie hacia el caballero (sin salir del agua)
                if (dist > 250f) { MoverAgua(e, dx / dist * e.Vel * dt, dy / dist * e.Vel * dt); e.Mov = true; e.Anim += dt; }
                else if (dist < 170f) { MoverAgua(e, -dx / dist * e.Vel * dt, -dy / dist * e.Vel * dt); e.Mov = true; e.Anim += dt; }
                if (e.Cd <= 0 && dist < 460f)
                {
                    e.Sumergida = false; e.TSub = 0; e.Golpe = false; Audio.Sfx("agua");
                    fxs.Add(new FxAnim { X = e.X, Y = e.Y, Kind = 0, Esc = 1.2f });
                }
                return;
            }
            e.TSub += dt;
            if (!e.Golpe && e.TSub >= 0.7f)
            {
                e.Golpe = true;
                DispararAlJugador(e.X, e.Y - 30f, 330f, e.Dmg, 2, 0.04f);
                DispararAlJugador(e.X, e.Y - 30f, 330f, e.Dmg, 2, -0.22f);
            }
            if (e.TSub >= 2.2f)
            {
                e.Sumergida = true; e.TSub = 0; e.Cd = 2.4f;
                fxs.Add(new FxAnim { X = e.X, Y = e.Y, Kind = 0, Esc = 1.0f });
            }
        }

        // ---------------------------------------------------------- JEFES (Kaelthor, Gor'Thak, Nyxara, Ignarax)
        private void IAJefe(Enemigo e, float dt, float dx, float dy, float dist)
        {
            if (!e.Activo) return;
            int kindProy = e.C == Cria.GorThak ? 7 : (e.C == Cria.Nyxara ? 8 : (e.C == Cria.Ignarax ? 5 : 1));
            float rMov = Math.Min(e.Radio * 0.75f, 26f);
            if (e.Fase == 1 && e.Hp <= e.HpMax / 2)
            {
                e.Fase = 2; e.Vel *= 1.25f; shake = 0.6f; Audio.Sfx("rugido");
                fxs.Add(new FxAnim { X = e.X, Y = e.Y, Kind = 1, Esc = 2.4f });
                Toast("¡" + Historia.Guardian(nivelNum) + " desata la energía del fragmento! Sus ataques se aceleran.");
            }
            float f = e.Fase == 2 ? 1.3f : 1f;
            if (e.Ataque == 0)
            {
                e.D = DirDe(dx, dy);
                if (e.Cd > 0)
                {
                    float mv = 0;
                    if (dist < 230f) mv = -1f; else if (dist > 390f) mv = 1f;
                    if (mv != 0)
                    {
                        Mover(ref e.X, ref e.Y, dx / dist * mv * e.Vel * dt, dy / dist * mv * e.Vel * dt, rMov);
                        e.Mov = true; e.Anim += dt;
                    }
                }
                else
                {
                    int r = rnd.Next(100);
                    if (e.Fase == 1) e.Ataque = r < 60 ? 1 : 2;
                    else e.Ataque = r < 40 ? 1 : (r < 70 ? 2 : 3);
                    e.TAt = 0; e.Golpe = false;
                }
                return;
            }
            e.TAt += dt * f;
            switch (e.Ataque)
            {
                case 1:     // salva de proyectiles
                    if (!e.Golpe && e.TAt >= 0.9f)
                    {
                        e.Golpe = true;
                        int n = (e.Fase == 2 ? 5 : 3) + (e.C == Cria.Nyxara ? 2 : 0);
                        float basea = (float)Math.Atan2((py - 36) - (e.Y - 70f), px - e.X);
                        for (int i = 0; i < n; i++)
                        {
                            float a = basea + (i - (n - 1) / 2f) * 0.27f;
                            Disparar(e.X, e.Y - 70f, (float)Math.Cos(a), (float)Math.Sin(a), 380f, e.Dmg, kindProy, true);
                        }
                        shake = Math.Max(shake, 0.12f);
                    }
                    if (e.TAt >= 1.5f) { e.Ataque = 0; e.Cd = e.Fase == 2 ? 0.8f : 1.5f; }
                    break;
                case 2:     // embestida
                    if (e.TAt < 0.6f) { e.Dx = dx / dist; e.Dy = dy / dist; e.D = DirDe(dx, dy); }
                    else if (e.TAt < 1.4f)
                    {
                        float ox = e.X, oy = e.Y, sp = e.C == Cria.GorThak ? 600f : 540f;
                        Mover(ref e.X, ref e.Y, e.Dx * sp * dt, e.Dy * sp * dt, rMov);
                        e.Mov = true; e.Anim += dt * 2f;
                        if (!e.Golpe && dist < e.Radio + 22f) { e.Golpe = true; DanarJugador(e.Dmg + 6, e.Dx, e.Dy); }
                        if (Math.Abs(e.X - ox) + Math.Abs(e.Y - oy) < sp * dt * 0.3f) e.TAt = 1.4f;
                    }
                    if (e.TAt >= 1.4f) { e.Ataque = 0; e.Cd = e.Fase == 2 ? 0.9f : 1.8f; }
                    break;
                default:    // pulso en área
                    if (!e.Golpe && e.TAt >= 0.9f)
                    {
                        e.Golpe = true;
                        float rx = e.C == Cria.Ignarax ? 250f : 190f, ry = e.C == Cria.Ignarax ? 150f : 110f;
                        float ex = dx / rx, ey = dy / ry;
                        if (ex * ex + ey * ey < 1f) DanarJugador(e.Dmg + 4, dx / dist, dy / dist);
                        fxs.Add(new FxAnim { X = e.X, Y = e.Y, Kind = 2, Esc = e.C == Cria.Ignarax ? 2.3f : 1.9f });
                        shake = 0.3f; Audio.Sfx("pulso");
                    }
                    if (e.TAt >= 1.3f) { e.Ataque = 0; e.Cd = 1.1f; }
                    break;
            }
        }
    }
}
