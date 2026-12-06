using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PruebaNexus
{
    internal sealed partial class NivelUno
    {
        private float hazT, bossMuertoT;
        private bool hadaDer = true, pausaSimple, kEnter;
        private int promptObj = -1;
        private string fullText = "";
        private int totalMuertos;

        private static Dir DirDe(float dx, float dy)
        {
            if (Math.Abs(dx) >= Math.Abs(dy)) return dx >= 0 ? Dir.Der : Dir.Izq;
            return dy >= 0 ? Dir.Abajo : Dir.Arriba;
        }

        private string NombreJug()
        {
            return string.IsNullOrEmpty(Sesion.Nombre) ? "Caballero" : Sesion.Nombre;
        }

        private void Toast(string t)
        {
            toast = t; toastT = 4.2f;
        }

        // ==========================================================
        // MOVIMIENTO Y COLISIONES
        // ==========================================================
        private bool Choca(float x, float y, float r)
        {
            // el agua (río y estanques) bloquea el paso, salvo por el puente
            if (EnAgua(x - r, y - r * 0.5f) || EnAgua(x + r, y - r * 0.5f) || EnAgua(x - r, y + r * 0.5f) ||
                EnAgua(x + r, y + r * 0.5f) || EnAgua(x, y)) return true;
            RectangleF f = new RectangleF(x - r, y - r * 0.5f, r * 2, r);
            if (mgrid == null)
            {
                for (int i = 0; i < muros.Count; i++) if (f.IntersectsWith(muros[i])) return true;
                return false;
            }
            int gx0 = Math.Max(0, (int)(f.Left / MG)), gx1 = Math.Min(mgrid.GetLength(0) - 1, (int)(f.Right / MG));
            int gy0 = Math.Max(0, (int)(f.Top / MG)), gy1 = Math.Min(mgrid.GetLength(1) - 1, (int)(f.Bottom / MG));
            for (int gx = gx0; gx <= gx1; gx++)
                for (int gy = gy0; gy <= gy1; gy++)
                {
                    List<int> lst = mgrid[gx, gy];
                    if (lst == null) continue;
                    for (int k = 0; k < lst.Count; k++) if (f.IntersectsWith(muros[lst[k]])) return true;
                }
            return false;
        }

        private void Mover(ref float x, ref float y, float dx, float dy, float r)
        {
            if (!Choca(x + dx, y, r)) x += dx;
            if (!Choca(x, y + dy, r)) y += dy;
            if (x < 50) x = 50; if (x > W - 50) x = W - 50;
            if (y < 90) y = 90; if (y > H - 30) y = H - 30;
        }

        // ==========================================================
        // ENTRADA
        // ==========================================================
        public bool Tecla(Keys k, bool abajo)
        {
            if (estado == Est.Dialogo && lineaActual != null && lineaActual.PideNombre) return false;

            switch (k)
            {
                case Keys.A: case Keys.Left: kIzq = abajo; return true;
                case Keys.D: case Keys.Right: kDer = abajo; return true;
                case Keys.W: case Keys.Up: kArr = abajo; return true;
                case Keys.S: case Keys.Down: kAba = abajo; return true;
                case Keys.J: case Keys.Space:
                    {
                        bool era = kAtk; kAtk = abajo;
                        if (abajo && !era && estado == Est.Dialogo) AvanzarDialogo();
                        return true;
                    }
                case Keys.ShiftKey: case Keys.K: kDash = abajo; return true;
                case Keys.M: if (abajo) { Audio.Alternar(); Toast(Audio.Mudo ? "Sonido desactivado (M)" : "Sonido activado (M)"); } return true;
                case Keys.C: if (abajo) kC = true; return true;
                case Keys.E:
                    {
                        bool era = kE; kE = abajo;
                        if (abajo && !era && estado == Est.Dialogo) AvanzarDialogo();
                        return true;
                    }
                case Keys.Return:
                    {
                        bool era = kEnter; kEnter = abajo;
                        if (abajo && !era && estado == Est.Dialogo) AvanzarDialogo();
                        return true;
                    }
                case Keys.Escape:
                    if (abajo)
                    {
                        if (estado == Est.Pausa) CerrarMenuPausa();
                        else if (estado == Est.Jugando) AbrirMenuPausa();
                    }
                    return true;
                case Keys.P:
                    if (abajo) AlternarPausa();
                    return true;
            }
            return false;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            if (e.Button == MouseButtons.Left)
            {
                if (estado == Est.Dialogo) AvanzarDialogo();
                else kAtk = true;
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            kAtk = false;
        }

        // ==========================================================
        // PAUSA / MENÚ
        // ==========================================================
        private void AbrirMenuPausa()
        {
            if (estado != Est.Jugando) return;
            estado = Est.Pausa; pausaSimple = false;
            Centrar(pnlPausa); pnlPausa.Visible = true; pnlPausa.BringToFront();
        }

        private void CerrarMenuPausa()
        {
            pnlPausa.Visible = false; pausaSimple = false;
            estado = Est.Jugando;
            ultimo = sw.Elapsed.TotalSeconds;
            Focus();
        }

        private void AlternarPausa()
        {
            if (estado == Est.Jugando) { estado = Est.Pausa; pausaSimple = true; }
            else if (estado == Est.Pausa) CerrarMenuPausa();
        }

        // ==========================================================
        // DIÁLOGOS
        // ==========================================================
        private void Dialogo(Action fin, params Linea[] ls)
        {
            bloques.Enqueue(new Bloque { Lineas = ls, Fin = fin });
            if (estado != Est.Dialogo) SiguienteBloque();
        }

        private void SiguienteBloque()
        {
            if (bloques.Count == 0)
            {
                if (estado == Est.Dialogo) estado = Est.Jugando;
                pnlDialogo.Visible = false;
                ultimo = sw.Elapsed.TotalSeconds;
                Focus();
                return;
            }
            bloqueActual = bloques.Dequeue();
            idxLinea = 0;
            estado = Est.Dialogo;
            kIzq = kDer = kArr = kAba = kAtk = kE = false;
            Centrar(pnlDialogo);
            pnlDialogo.Location = new Point((Width - pnlDialogo.Width) / 2, Height - pnlDialogo.Height - 24);
            pnlDialogo.Visible = true;
            pnlDialogo.BringToFront();
            MostrarLinea();
        }

        private void MostrarLinea()
        {
            lineaActual = bloqueActual.Lineas[idxLinea];
            charT = 0; charMostrados = 0;
            fullText = lineaActual.Texto.Replace("{n}", NombreJug());
            lblTexto.Text = "";

            switch (lineaActual.Retr)
            {
                case 1: picRetrato.Image = retHada; break;
                case 2: picRetrato.Image = retJefe; break;
                case 3: picRetrato.Image = retNarr; break;
                default: picRetrato.Image = retCab; break;
            }

            bool pide = lineaActual.PideNombre;
            txtNombre.Visible = pide; btnOkNombre.Visible = pide;
            lblNombre.Visible = !pide; lblHint.Visible = !pide;
            lblNombre.Text = lineaActual.Retr == 0 ? NombreJug() : lineaActual.Quien;
            if (pide)
            {
                txtNombre.BackColor = Color.FromArgb(235, 240, 255);
                txtNombre.Text = Sesion.Nombre;
                txtNombre.Focus();
                txtNombre.SelectAll();
            }
        }

        private void ActualizarTipeo(float dt)
        {
            if (lineaActual == null) return;
            charT += dt * 60f;
            int n = Math.Min(fullText.Length, (int)charT);
            if (n != charMostrados)
            {
                charMostrados = n;
                lblTexto.Text = fullText.Substring(0, n);
            }
        }

        private void AvanzarDialogo()
        {
            if (lineaActual == null || lineaActual.PideNombre) return;
            if (charMostrados < fullText.Length)
            {
                charMostrados = fullText.Length; charT = 99999f;
                lblTexto.Text = fullText;
                return;
            }
            SiguienteLinea();
        }

        private void SiguienteLinea()
        {
            idxLinea++;
            if (idxLinea < bloqueActual.Lineas.Length) { MostrarLinea(); return; }

            Action f = bloqueActual.Fin;
            bloqueActual = null; lineaActual = null;
            if (f != null) f();
            if (estado == Est.Dialogo) SiguienteBloque();
        }

        private void ConfirmarNombre()
        {
            string n = txtNombre.Text.Trim();
            if (n.Length < 2) { txtNombre.BackColor = Color.MistyRose; txtNombre.Focus(); return; }
            Sesion.Nombre = n;
            Sesion.Guardar();       // TODO: aquí se registrará el jugador en la base de datos
            txtNombre.Visible = false; btnOkNombre.Visible = false;
            lblNombre.Visible = true; lblHint.Visible = true;
            lblNombre.Text = n;
            Focus();
            SiguienteLinea();
        }

        private Linea[] Lin(string[] datos)
        {
            List<Linea> l = new List<Linea>();
            foreach (string d in datos)
            {
                string[] p = d.Split(new char[] { '|' }, 3);
                l.Add(new Linea(int.Parse(p[0]), p[1], p[2]));
            }
            return l.ToArray();
        }

        private void EmpezarHistoria()
        {
            Dialogo(() => Toast("WASD mover · J / Espacio atacar · Shift esquivar · E interactuar · C capturar · Esc menú"), Lin(Historia.Prologo(nivelNum)));
        }

        // ==========================================================
        // BUCLE PRINCIPAL
        // ==========================================================
        private void Actualizar(float dt)
        {
            if (toastT > 0) toastT -= dt;

            if (estado == Est.Dialogo) { ActualizarTipeo(dt); return; }
            if (estado == Est.Pausa || estado == Est.Fin) return;

            tiempo += dt;
            if (shake > 0) shake -= dt;

            if (estado == Est.Muerto)
            {
                pmuerte += dt;
                if (pmuerte > 1.8f && !pnlMuerte.Visible) { Centrar(pnlMuerte); pnlMuerte.Visible = true; pnlMuerte.BringToFront(); }
                return;
            }

            ActualizarJugador(dt);
            ActualizarInteraccion(dt);
            for (int i = 0; i < enemigos.Count; i++) ActualizarEnemigo(enemigos[i], dt);
            ActualizarProyectiles(dt);
            ActualizarAnomalias(dt);
            ActualizarHada(dt);
            ActualizarVarios(dt);
            ActualizarEventos(dt);
            if (modoCaza) ActualizarCaza(dt);
        }

        // ---------------------------------------------------------- jugador
        private void ActualizarJugador(float dt)
        {
            if (patkCd > 0) patkCd -= dt;
            if (kC) { kC = false; Capturar(); }
            if (pdashCd > 0) pdashCd -= dt;
            if (pinv > 0) pinv -= dt;
            if (pflash > 0) pflash -= dt;

            float ix = (kDer ? 1 : 0) - (kIzq ? 1 : 0), iy = (kAba ? 1 : 0) - (kArr ? 1 : 0);
            float len = (float)Math.Sqrt(ix * ix + iy * iy);
            pmov = len > 0.1f;
            if (pmov)
            {
                ix /= len; iy /= len;
                if (patk < 0 && pdash < 0) { pfx = ix; pfy = iy; pdir = DirDe(ix, iy); }
                panim += dt;
            }

            if (kDash && pdashCd <= 0 && pdash < 0 && patk < 0)
            {
                if (pmov) { pfx = ix; pfy = iy; pdir = DirDe(ix, iy); }
                pdash = 0.0001f; pdashCd = 0.9f; Audio.Sfx("esquiva"); pinv = Math.Max(pinv, 0.28f);
            }
            if (kAtk && patk < 0 && patkCd <= 0 && pdash < 0)
            {
                patk = 0; phit = false; patkCd = 0.5f; Audio.Sfx("espada");
            }

            float vx, vy;
            if (pdash >= 0)
            {
                pdash += dt;
                vx = pfx * 560f; vy = pfy * 560f;
                if (pdash > 0.18f) pdash = -1;
            }
            else
            {
                float sp = patk >= 0 ? 70f : 215f;
                vx = ix * sp; vy = iy * sp;
            }

            if (patk >= 0)
            {
                patk += dt;
                if (!phit && patk >= 0.17f) { phit = true; GolpeJugador(); }
                if (patk >= 0.45f) patk = -1;
            }

            if (Math.Abs(pkx) + Math.Abs(pky) > 5)
            {
                vx += pkx; vy += pky;
                float k = Math.Min(1f, 12f * dt);
                pkx -= pkx * k; pky -= pky * k;
            }

            Mover(ref px, ref py, vx * dt, vy * dt, 13f);

            if (hadaEstado == 1 && php < phpMax)
            {
                pregen += dt;
                if (pregen >= 1.2f) { pregen = 0; php++; }
            }
        }

        private void GolpeJugador()
        {
            int dano = 22 + (hadaEstado == 1 ? 6 : 0);
            for (int i = 0; i < enemigos.Count; i++)
            {
                Enemigo e = enemigos[i];
                if (!e.Viva) continue;
                float dx = e.X - px, dy = e.Y - py;
                float d = (float)Math.Sqrt(dx * dx + dy * dy) + 0.001f;
                if (d - e.Radio > 88) continue;
                float dot = (dx * pfx + dy * pfy) / d;
                if (d > e.Radio + 30 && dot < 0.1f) continue;
                Danar(e, dano, dx / d, dy / d);
            }
        }

        private void Danar(Enemigo e, int d, float nx, float ny)
        {
            if (!e.Viva || e.Sumergida) return;
            e.Hp -= d; Audio.Sfx("golpe"); e.Flash = 0.12f; e.Aggro = true;
            if (e.T != Tipo.Jefe)
            {
                e.Kx = nx * 190f; e.Ky = ny * 190f;
                e.Ataque = 0; e.Cd = Math.Max(e.Cd, 0.4f);
                for (int i = 0; i < enemigos.Count; i++)
                {
                    Enemigo o = enemigos[i];
                    if (o.Zona == e.Zona && o.Viva && !o.Aggro)
                    {
                        float dx = o.X - e.X, dy = o.Y - e.Y;
                        if (dx * dx + dy * dy < 450f * 450f) o.Aggro = true;
                    }
                }
            }
            fxs.Add(new FxAnim { X = e.X, Y = e.Y - e.Radio * 1.3f, Kind = 0, Esc = 0.8f });
            flots.Add(new Flot { X = e.X, Y = e.Y - e.Radio * 2.6f, S = d.ToString(), C = Color.White });

            if (e.Hp <= 0)
            {
                e.Hp = 0; e.Muerte = 0; e.Ataque = 0;
                totalMuertos++; Audio.Sfx("muerte"); Sesion.Puntos += e.T == Tipo.Jefe ? 1000 : 50;
                Datos.Registrar(Sesion.JugadorId, e.C, 1);
                if (modoCaza) { cazaKill++; cazaPts += 10; }
                if (e.T == Tipo.Jefe)
                {
                    bossMuerto = true; bossMuertoT = 0; shake = 0.6f; Audio.Musica("n" + nivelNum); Audio.Sfx("victoria");
                    proys.RemoveAll(p => p.Hostil);
                }
                else if (rnd.Next(100) < 35) drops.Add(new Drop { X = e.X, Y = e.Y });
            }
        }

        private void DanarJugador(int d, float nx, float ny)
        {
            if (pinv > 0 || pdash >= 0 || estado != Est.Jugando) return;
            php -= d; Audio.Sfx("herido"); pinv = 0.8f; pflash = 0.16f; shake = Math.Max(shake, 0.18f);
            pkx = nx * 170f; pky = ny * 170f;
            flots.Add(new Flot { X = px, Y = py - 92, S = "-" + d, C = Color.FromArgb(255, 110, 110) });
            if (php <= 0)
            {
                php = 0; estado = Est.Muerto; pmuerte = 0; Audio.Sfx("derrota");
                kIzq = kDer = kArr = kAba = kAtk = kE = false;
            }
        }

        // ---------------------------------------------------------- proyectiles
        private void Disparar(float x, float y, float dx, float dy, float vel, int dmg, int kind, bool hostil)
        {
            Audio.Sfx(kind == 0 ? "flecha" : (kind == 2 ? "agua" : (kind == 5 ? "fuego" : "magia")));
            float l = (float)Math.Sqrt(dx * dx + dy * dy); if (l < 0.001f) l = 1;
            proys.Add(new Proyectil { X = x, Y = y, Vx = dx / l * vel, Vy = dy / l * vel, Dmg = dmg, Kind = kind, Hostil = hostil, Vida = 3f });
        }

        private void DispararAlJugador(float sx, float sy, float vel, int dmg, int kind, float desvio)
        {
            float a = (float)Math.Atan2((py - 36) - sy, px - sx) + desvio;
            Disparar(sx, sy, (float)Math.Cos(a), (float)Math.Sin(a), vel, dmg, kind, true);
        }

        private void ActualizarProyectiles(float dt)
        {
            for (int i = proys.Count - 1; i >= 0; i--)
            {
                Proyectil p = proys[i];
                p.X += p.Vx * dt; p.Y += p.Vy * dt; p.Vida -= dt; p.Anim += dt;
                bool borrar = p.Vida <= 0 || p.X < 0 || p.Y < 0 || p.X > W || p.Y > H;
                if (!borrar)
                {
                    if (p.Hostil)
                    {
                        float dx = p.X - px, dy = p.Y - (py - 36);
                        if (dx * dx + dy * dy < 24f * 24f)
                        {
                            if (pinv <= 0 && pdash < 0)
                            {
                                DanarJugador(p.Dmg, Math.Sign(p.Vx), Math.Sign(p.Vy) * 0.3f);
                                fxs.Add(new FxAnim { X = p.X, Y = p.Y, Kind = 0, Esc = 0.8f });
                                borrar = true;
                            }
                        }
                    }
                    else
                    {
                        for (int j = 0; j < enemigos.Count; j++)
                        {
                            Enemigo e = enemigos[j];
                            if (!e.Viva) continue;
                            float dx = p.X - e.X, dy = p.Y - (e.Y - e.Radio * 1.2f);
                            float rr = e.Radio + 12f;
                            if (dx * dx + dy * dy < rr * rr)
                            {
                                Danar(e, p.Dmg, Math.Sign(p.Vx) * 0.6f, Math.Sign(p.Vy) * 0.3f);
                                borrar = true; break;
                            }
                        }
                    }
                }
                if (borrar) proys.RemoveAt(i);
            }
        }

        private void ActualizarAnomalias(float dt)
        {
            if (hazT > 0) hazT -= dt;
            for (int i = 0; i < anoms.Count; i++)
            {
                Anomalia a = anoms[i];
                if (!a.Activa) continue;
                float ex = (px - a.X) / a.Rx, ey = (py - a.Y) / a.Ry;
                if (ex * ex + ey * ey < 1f && hazT <= 0)
                {
                    hazT = 0.9f;
                    int antes = php;
                    pinv = 0;
                    DanarJugador(6, 0, 0);
                    if (php < antes) pkx = pky = 0;
                }
            }
        }

        // ---------------------------------------------------------- hada
        private void ActualizarHada(float dt)
        {
            if (hadaEstado != 1) return;
            if (hadaFeliz > 0) hadaFeliz -= dt;
            float lado = pfx >= 0 ? -1f : 1f;
            float tx = px + lado * 44f, ty = py - 92f;
            float k = Math.Min(1f, 3.5f * dt);
            hadaX += (tx - hadaX) * k; hadaY += (ty - hadaY) * k;
            hadaDer = pfx >= 0;

            if (hadaCast >= 0) { hadaCast += dt; if (hadaCast > 0.45f) hadaCast = -1; }
            hadaCd -= dt;
            if (hadaCd > 0) return;

            Enemigo t = null; float mejor = 380f * 380f;
            for (int i = 0; i < enemigos.Count; i++)
            {
                Enemigo e = enemigos[i];
                if (!e.Viva || !e.Aggro) continue;
                if (e.T == Tipo.Jefe && !e.Activo) continue;
                float dx = e.X - hadaX, dy = e.Y - hadaY;
                float d = dx * dx + dy * dy;
                if (d < mejor) { mejor = d; t = e; }
            }
            if (t == null) { hadaCd = 0.3f; return; }
            Disparar(hadaX, hadaY, t.X - hadaX, (t.Y - t.Radio * 1.2f) - hadaY, 520f, 8, 3, false);
            hadaCast = 0; hadaCd = 1.1f; Audio.Sfx("cura"); hadaDer = t.X >= hadaX;
        }

        // ---------------------------------------------------------- interacción
        private int Vivos(int zona, bool soloLobos)
        {
            int n = 0;
            for (int i = 0; i < enemigos.Count; i++)
            {
                Enemigo e = enemigos[i];
                if (e.Zona == zona && e.Viva && (!soloLobos || e.T == Tipo.Lobo)) n++;
            }
            return n;
        }

        private void ActualizarInteraccion(float dt)
        {
            if (avisoCd > 0) avisoCd -= dt;
            int obj = -1;
            for (int i = 0; i < sellos.Count; i++)
            {
                Sello s = sellos[i];
                if (s.Activo) continue;
                float dx = px - s.X, dy = py - s.Y;
                if (dx * dx + dy * dy < 100f * 100f) obj = i;
            }
            if (hadaEstado == 0)
            {
                float dx = px - CageX, dy = py - CageY;
                if (dx * dx + dy * dy < 110f * 110f) obj = 10;
            }
            promptObj = obj;

            if (obj >= 0 && kE)
            {
                bool ok = true;
                if (obj < 3 && Vivos(obj + 1, false) > 0)
                {
                    ok = false;
                    if (avisoCd <= 0) { Toast("La energía corrupta protege el sello: derrota a sus guardianes."); avisoCd = 2.5f; }
                }
                else if (obj == 10 && Vivos(2, true) > 0)
                {
                    ok = false;
                    if (avisoCd <= 0) { Toast("Los lobos aún custodian el cristal de Lumi."); avisoCd = 2.5f; }
                }

                if (ok)
                {
                    if (holdObj != obj) { holdObj = obj; holdT = 0; }
                    holdT += dt / (obj < 3 ? 1.0f : 1.6f);
                    if (holdT >= 1f)
                    {
                        holdT = 0; holdObj = -1; kE = false;
                        Completar(obj);
                    }
                }
                else holdT = 0;
            }
            else
            {
                holdT = Math.Max(0, holdT - dt * 2f);
                holdObj = -1;
            }
        }

        private void Completar(int obj)
        {
            if (obj == 10) { DomesticarHada(); return; }

            Sello s = sellos[obj];
            s.Activo = true; sellosOk++; Audio.Sfx("sello");
            for (int i = 0; i < anoms.Count; i++) if (anoms[i].Zona == s.Zona) anoms[i].Activa = false;
            fxs.Add(new FxAnim { X = s.X, Y = s.Y, Kind = 1, Esc = 1.7f });
            shake = 0.4f; Sesion.Puntos += 200;

            if (sellosOk < 3)
                Toast(Historia.NombreSello(nivelNum) + " activado (" + sellosOk + "/3). Se disipan las " + Historia.NombreAnomalia(nivelNum) + " de la zona.");
            else
                Dialogo(AbrirPuerta, Lin(Historia.SellosListos(nivelNum)));
        }

        private void AbrirPuerta()
        {
            puertaAbierta = true; Audio.Sfx("puerta");
            muros.Remove(muroPuerta); ReconstruirMuros();
            fxs.Add(new FxAnim { X = GateX, Y = GateY - 40, Kind = 1, Esc = 1.8f });
            shake = 0.5f;
            Toast("La " + Historia.NombrePuerta(nivelNum) + " está abierta. Sigue el mapa hacia el guardián.");
        }

        private void DomesticarHada()
        {
            Dialogo(() =>
                {
                    hadaEstado = 1; hadaFeliz = 3f; hadaX = CageX; hadaY = CageY - 40;
                    phpMax = 150; php = Math.Min(phpMax, php + 30);
                    fxs.Add(new FxAnim { X = CageX, Y = CageY, Kind = 1, Esc = 1.4f });
                    Toast("Bendición de Lumi: +30 vida máxima, +6 de daño, regeneración y destellos mágicos.");
                },
                new Linea(1, "Lumi", "Tus manos no tiemblan... No me temes. Los lobos me atraparon en este cristal, pero la corrupción no es de ellos."),
                new Linea(0, "", "Tranquila, pequeña. Soy {n}. Voy tras el fragmento del Nexus que enloquece el bosque."),
                new Linea(1, "Lumi", "Entonces déjame acompañarte. Mi luz curará tus heridas y cegará a tus enemigos. ¡Vamos, {n}!"));
        }

        // ---------------------------------------------------------- eventos de historia
        private void ActualizarVarios(float dt)
        {
            for (int i = drops.Count - 1; i >= 0; i--)
            {
                Drop d = drops[i]; d.T += dt;
                float dx = d.X - px, dy = d.Y - py;
                if (dx * dx + dy * dy < 36f * 36f && php < phpMax)
                {
                    php = Math.Min(phpMax, php + 18);
                    flots.Add(new Flot { X = px, Y = py - 92, S = "+18", C = Color.FromArgb(120, 255, 170) });
                    drops.RemoveAt(i);
                }
            }
            for (int i = fxs.Count - 1; i >= 0; i--)
            {
                fxs[i].T += dt;
                float dur = fxs[i].Kind == 0 ? 0.4f : (fxs[i].Kind == 1 ? 0.9f : 0.7f);
                if (fxs[i].T > dur) fxs.RemoveAt(i);
            }
            for (int i = flots.Count - 1; i >= 0; i--)
            {
                flots[i].T += dt; flots[i].Y -= 34f * dt;
                if (flots[i].T > 0.9f) flots.RemoveAt(i);
            }
        }

        private void ActualizarEventos(float dt)
        {
            if (modoCaza) return;
            // el hada pide ayuda al acercarse
            if (!hadaIntro && hadaEstado == 0)
            {
                float dx = px - CageX, dy = py - CageY;
                if (dx * dx + dy * dy < 330f * 330f)
                {
                    hadaIntro = true;
                    Dialogo(null,
                        new Linea(1, "Lumi", "¡Ayuda! ¡Aquí, en el cristal! Los lobos enloquecidos me encerraron..."),
                        new Linea(0, "", "Resiste. Primero me ocuparé de las bestias; luego te liberaré."));
                    return;
                }
            }

            // entrada a la arena del jefe
            if (!bossIntro && arena.Contains(px, py) && jefe.Viva)
            {
                bossIntro = true;
                Dialogo(() => { jefe.Activo = true; jefe.Aggro = true; shake = 0.4f; Audio.Musica("jefe"); Audio.Sfx("rugido"); }, Lin(Historia.JefeIntro(nivelNum)));
                return;
            }

            // muerte del jefe -> aparece el Fragmento Nexus
            if (bossMuerto && !fragVisible && !fragTomado)
            {
                bossMuertoT += dt;
                if (bossMuertoT > 2.4f)
                {
                    fragVisible = true; fragX = jefe.X; fragY = jefe.Y + 10;
                    Dialogo(null, Lin(Historia.JefeMuerto(nivelNum)));
                }
            }

            // recoger el fragmento
            if (fragVisible && !fragTomado)
            {
                float dx = px - fragX, dy = py - fragY;
                if (dx * dx + dy * dy < 55f * 55f)
                {
                    fragTomado = true; fragVisible = false; Audio.Sfx("fragmento");
                    Sesion.Fragmentos = Math.Max(Sesion.Fragmentos, nivelNum); Sesion.Puntos += 1500; Sesion.Guardar();
                    Dialogo(() => { portalActivo = true; Audio.Sfx("portal"); fxs.Add(new FxAnim { X = PortalX, Y = PortalY, Kind = 1, Esc = 2f }); }, Lin(Historia.FragmentoTomado(nivelNum)));
                }
            }

            // cruzar el portal
            if (portalActivo && estado == Est.Jugando)
            {
                float dx = px - PortalX, dy = py - PortalY;
                if (dx * dx + dy * dy < 70f * 70f) TerminarNivel();
            }
        }

        private void TerminarNivel()
        {
            Audio.Sfx("victoria");
            estado = Est.Fin;
            Sesion.Nivel = Math.Max(Sesion.Nivel, Math.Min(4, nivelNum + 1)); Sesion.Guardar();
            if (nivelNum >= 4) Datos.MarcarCompletado(Sesion.JugadorId);
            kIzq = kDer = kArr = kAba = kAtk = kE = false;
            lblFinTitulo.Text = nivelNum >= 4 ? "¡EL NEXUS ESTÁ COMPLETO!" : "NIVEL " + nivelNum + " COMPLETADO";
            bSig.Visible = true;
            bSig.Text = nivelNum >= 4 ? "Ver el final" : "Cruzar al Nivel " + (nivelNum + 1);
            lblFinTexto.Text = NombreJug() + " recupera el Fragmento Nexus " + (nivelNum == 1 ? "I" : (nivelNum == 2 ? "II" : (nivelNum == 3 ? "III" : "IV"))) + ".\r\nPuntos: " + Sesion.Puntos +
                               "   ·   Enemigos derrotados: " + totalMuertos;
            Centrar(pnlFin); pnlFin.Visible = true; pnlFin.BringToFront();
        }

        // ---------------------------------------------------------- bestiario, captura y caza
        private void RegistrarVisto(Enemigo e)
        {
            if (e.Registrada) return;
            e.Registrada = true;
            Datos.Registrar(Sesion.JugadorId, e.C, 0);
            if (vistasSesion.Add(e.C)) { Audio.Sfx("aviso"); Toast("Bestiario: nueva criatura descubierta · " + Fauna.Nombre(e.C)); }
        }

        // Captura viva: solo criaturas comunes con poca vida, cerca del caballero
        private void Capturar()
        {
            if (estado != Est.Jugando) return;
            Enemigo mejor = null; float md = 190f * 190f;
            bool debil = false;
            for (int i = 0; i < enemigos.Count; i++)
            {
                Enemigo e = enemigos[i];
                if (!e.Viva || Fauna.EsJefe(e.C) || e.Sumergida) continue;
                float dx = e.X - px, dy = e.Y - py, d = dx * dx + dy * dy;
                if (d > md) continue;
                if (e.Hp > e.HpMax * 0.3f) { debil = true; continue; }
                md = d; mejor = e;
            }
            if (mejor == null)
            {
                Toast(debil ? "Está muy fuerte: debilítala (menos del 30% de vida) para capturarla." : "No hay criaturas al alcance para capturar.");
                return;
            }
            enemigos.Remove(mejor); Audio.Sfx("captura");
            Datos.Registrar(Sesion.JugadorId, mejor.C, 2);
            fxs.Add(new FxAnim { X = mejor.X, Y = mejor.Y - mejor.Radio, Kind = 1, Esc = 1.2f });
            flots.Add(new Flot { X = mejor.X, Y = mejor.Y - mejor.Radio * 2.6f, S = "¡CAPTURADA!", C = Color.FromArgb(255, 160, 220) });
            Sesion.Puntos += 120; totalMuertos++;
            if (modoCaza) { cazaCapt++; cazaPts += 30; }
            Toast(Fauna.Nombre(mejor.C) + " capturada con vida: registrada en el bestiario.");
        }

        private void ActualizarCaza(float dt)
        {
            if (cazaFin) return;
            cazaT -= dt; cazaCd -= dt;
            int vivos = 0; foreach (Enemigo e in enemigos) if (e.Viva) vivos++;
            if (cazaCd <= 0 && vivos < 9) { AparecerCaza(); cazaCd = 3.2f; }
            if (cazaT <= 0)
            {
                cazaFin = true; estado = Est.Fin;
                Datos.GuardarCaza(Sesion.JugadorId, nivelNum, cazaPts, cazaCapt, cazaKill);
                int mejor = Datos.MejorCaza(Sesion.JugadorId, nivelNum);
                lblFinTitulo.Text = "FIN DE LA CAZA";
                bSig.Visible = false;
                lblFinTexto.Text = "Puntaje: " + cazaPts + "   (mejor: " + Math.Max(mejor, cazaPts) + ")\r\nCapturadas vivas: " + cazaCapt + "   ·   Derrotadas: " + cazaKill;
                Centrar(pnlFin); pnlFin.Visible = true; pnlFin.BringToFront();
            }
        }
    }
}
