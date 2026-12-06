using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace PruebaNexus
{
    // ==========================================================
    // NIVEL 1 - "EL BOSQUE RÚNICO"
    // Todo vive dentro de un único control que se agrega a panelJuego
    // (no se crea ningún form nuevo).
    // ==========================================================
    internal sealed partial class NivelUno : Control
    {
        public event Action SalirAlMenu;
        public event Action SalirDelJuego;
        public event Action NivelCompletado;

        // ---------- mundo ----------
        private const int W = 3200;
        private const int H = 2200;
        private const int MW = 230;
        private const int MH = 158;

        private Bitmap bg, miniBg;
        private Hoja hCab, hHada;
        private readonly Dictionary<Cria, Hoja> hojas = new Dictionary<Cria, Hoja>();
        private Bitmap glowCian, glowMorado, glowAzul, glowFuego;
        private Bitmap retCab, retHada, retJefe, retNarr;

        private readonly List<Prop> props = new List<Prop>();
        private readonly List<RectangleF> muros = new List<RectangleF>();
        private readonly List<Enemigo> enemigos = new List<Enemigo>();
        private readonly List<Proyectil> proys = new List<Proyectil>();
        private readonly List<Sello> sellos = new List<Sello>();
        private readonly List<Anomalia> anoms = new List<Anomalia>();
        private readonly List<Drop> drops = new List<Drop>();
        private readonly List<FxAnim> fxs = new List<FxAnim>();
        private readonly List<Flot> flots = new List<Flot>();
        private readonly Queue<Bloque> bloques = new Queue<Bloque>();

        private Item[] items = new Item[900];
        private readonly ItemCmp cmp = new ItemCmp();
        private Random rnd = new Random(2024);
        private PointF[] ruta;
        private PointF[] miniRuta;
        private RectangleF muroPuerta;
        private Enemigo jefe;

        private float GateX, GateY, CageX, CageY, BossX, BossY, PortalX, PortalY, EntradaX, EntradaY;
        // modo caza
        private float cazaT, cazaCd; private int cazaPts, cazaCapt, cazaKill; private bool cazaFin;

        // ---------- estado ----------
        private Est estado = Est.Jugando;
        private Timer timer;
        private Stopwatch sw = new Stopwatch();
        private double ultimo;
        private float tiempo;
        private float shake;
        private int camX, camY;

        // jugador
        private float px, py, pkx, pky, pfx, pfy;
        private int php, phpMax;
        private Dir pdir;
        private float patk, patkCd, pdash, pdashCd, pinv, pflash, panim, pmuerte, pregen;
        private bool phit, pmov;

        // hada
        private int hadaEstado;             // 0 enjaulada, 1 domesticada
        private float hadaX, hadaY, hadaCd, hadaCast, hadaFeliz;
        private bool hadaIntro;

        // progreso
        private int sellosOk;
        private bool puertaAbierta, bossIntro, bossMuerto, fragVisible, fragTomado, portalActivo;
        private float fragX, fragY;
        private float holdT;
        private int holdObj = -1;
        private float avisoCd;
        private string toast = "";
        private float toastT;

        // entrada
        private bool kIzq, kDer, kArr, kAba, kAtk, kDash, kE, kC;
        private Button bSig;
        private readonly HashSet<Cria> vistasSesion = new HashSet<Cria>();

        // dialogo
        private Bloque bloqueActual;
        private int idxLinea;
        private Linea lineaActual;
        private float charT;
        private int charMostrados;

        // fuentes / pinceles
        private Font fTitulo, fTexto, fPeq, fDano, fGrande;
        private SolidBrush brSombra = new SolidBrush(Color.FromArgb(70, 0, 0, 0));

        // ---------- UI (paneles dentro del mismo control) ----------
        private Panel pnlDialogo, pnlPausa, pnlFin, pnlMuerte;
        private PictureBox picRetrato;
        private Label lblNombre, lblTexto, lblHint;
        private TextBox txtNombre;
        private Button btnOkNombre, btnMenu, btnPausa;
        private Label lblPausaTitulo, lblFinTitulo, lblFinTexto;

        public NivelUno() : this(1, false) { }

        public NivelUno(int nivel, bool caza)
        {
            nivelNum = Math.Max(1, Math.Min(4, nivel)); modoCaza = caza;
            ConfigurarNivel();
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.Selectable, true);
            DoubleBuffered = true;
            BackColor = Color.Black;
            TabStop = true;

            fTitulo = Medieval.Texto(13f, true);
            fTexto = Medieval.Texto(14f);
            fPeq = Medieval.Texto(10f, true);
            fDano = new Font("Segoe UI", 11f, FontStyle.Bold);
            fGrande = Medieval.Titulo(26f);

            CargarRecursos();
            ConstruirEstatico();
            ConstruirUI();
            ReiniciarEntidades();

            sw.Start();
            ultimo = sw.Elapsed.TotalSeconds;
            timer = new Timer();
            timer.Interval = 15;
            timer.Tick += Tick;
            timer.Start();

            Audio.Musica("n" + nivelNum);
            if (modoCaza) Toast("MODO CAZA · Captura (C) o derrota criaturas: tienes 3 minutos"); else EmpezarHistoria();
        }

        protected override bool IsInputKey(Keys keyData)
        {
            switch (keyData & Keys.KeyCode)
            {
                case Keys.Left: case Keys.Right: case Keys.Up: case Keys.Down: return true;
            }
            return base.IsInputKey(keyData);
        }

        // ==========================================================
        // CARGA DE RECURSOS (se hace una sola vez, optimizado)
        // ==========================================================
        private static Hoja HojaCria(Cria c)
        {
            switch (c)
            {
                case Cria.Bandido: return Hoja.Cargar(Properties.Resources.bandido, "bandido", 0.56f);
                case Cria.Lobo: return Hoja.Cargar(Properties.Resources.lobo, "lobo", 0.46f);
                case Cria.Centauro: return Hoja.Cargar(Properties.Resources.centauro, "centauro", 0.58f);
                case Cria.Kaelthor: return Hoja.Cargar(Properties.Resources.centauroJefe, "centauroJefe", 1.3f);
                case Cria.Arana: return Hoja.CargarGrid(Properties.Resources.arana, "arana", 0.5f);
                case Cria.Troll: return Hoja.CargarGrid(Properties.Resources.troll, "troll", 0.7f);
                case Cria.Minotauro: return Hoja.CargarGrid(Properties.Resources.minotauro, "minotauro", 0.64f);
                case Cria.GorThak: return Hoja.CargarGrid(Properties.Resources.minotauroJefe, "minotauroJefe", 1.0f);
                case Cria.Druida: return Hoja.CargarGrid(Properties.Resources.druida, "druida", 0.64f);
                case Cria.Espectro: return Hoja.CargarGrid(Properties.Resources.espectro, "espectro", 0.55f);
                case Cria.Sirena: return Hoja.CargarGrid(Properties.Resources.sirena, "sirena", 0.52f);
                case Cria.Nyxara: return Hoja.CargarGrid(Properties.Resources.reina, "reina", 0.85f);
                case Cria.Grifo: return Hoja.CargarGrid(Properties.Resources.grifo, "grifo", 0.68f);
                case Cria.Gigante: return Hoja.CargarGrid(Properties.Resources.gigante, "gigante", 1.0f);
                case Cria.Dragon: return Hoja.CargarGrid(Properties.Resources.dragon, "dragon", 0.62f);
                default: return Hoja.CargarGrid(Properties.Resources.dragonJefe, "dragonJefe", 1.15f);
            }
        }

        private void CargarRecursos()
        {
            // Sprites: el caballero nuevo (hoja reempaquetada), el hada y las criaturas de ESTE nivel
            hCab = Hoja.CargarGrid(Properties.Resources.caballero2, "caballero2", 0.88f);
            hHada = Hoja.Cargar(Properties.Resources.hada, "hada", 0.36f);
            int baseIdx = (nivelNum - 1) * 4;
            for (int i = 0; i < 4; i++) { Cria c = (Cria)(baseIdx + i); if (modoCaza && Fauna.EsJefe(c)) continue; hojas[c] = HojaCria(c); }
            glowCian = Gfx.Resplandor(Color.FromArgb(60, 220, 255), 70);
            glowMorado = Gfx.Resplandor(Color.FromArgb(150, 80, 255), 70);
            glowAzul = Gfx.Resplandor(Color.FromArgb(70, 120, 255), 70);
            glowFuego = Gfx.Resplandor(Color.FromArgb(255, 150, 60), 70);
            // Retratos: usan los recursos "RetratoCaballero", "RetratoHada", "Retrato<Jefe>", "RetratoNexus" si los añades
            Bitmap r = Galeria.Opcional("RetratoCaballero");
            retCab = r != null ? new Bitmap(r) : RetratoIlustracion();
            r = Galeria.Opcional("RetratoHada");
            if (r != null) retHada = new Bitmap(r);
            else using (Hoja hh = Hoja.Cargar(Properties.Resources.hada, "hada", 1f)) retHada = RetratoDeSprite(hh.Get(0, 0, false), 0.5f);
            Cria boss = (Cria)(baseIdx + 3);
            Bitmap rj = Galeria.Retrato(boss);
            if (rj != null) retJefe = rj;
            else using (Hoja hj = Galeria.HojaDe(boss, 1f)) retJefe = RetratoDeSprite(hj.Get(0, 0, false), nivelNum == 3 ? 0.36f : (nivelNum == 2 ? 0.45f : 0.5f));
            Bitmap emb = Galeria.Opcional("RetratoNexus");
            if (emb == null) { try { emb = Properties.Resources.Emblema; } catch { emb = null; } }
            retNarr = emb != null ? new Bitmap(emb) : RetratoIlustracion();
        }

        // Retrato del caballero: cara y hombros de la ilustración azul y oro
        private Bitmap RetratoIlustracion()
        {
            Bitmap b = new Bitmap(150, 150, PixelFormat.Format32bppPArgb);
            using (Bitmap src = new Bitmap(Properties.Resources.CaballeroCinematica))
            using (Graphics g = Graphics.FromImage(b))
            {
                g.Clear(Color.FromArgb(18, 24, 52));
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(src, new Rectangle(5, 5, 140, 140), new Rectangle(150, 0, 520, 520), GraphicsUnit.Pixel);
            }
            return b;
        }

        // Recorta la parte superior de un sprite para usarlo como retrato.
        private Bitmap RetratoDeSprite(Bitmap spr, float fraccionAlto)
        {
            Bitmap b = new Bitmap(150, 150, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(b))
            {
                g.Clear(Color.FromArgb(18, 24, 52));
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                int sh = Math.Max(1, (int)(spr.Height * fraccionAlto));
                float esc = Math.Min(140f / spr.Width, 140f / sh);
                int dw = (int)(spr.Width * esc), dh = (int)(sh * esc);
                g.DrawImage(spr, new Rectangle((150 - dw) / 2, 5, dw, dh),
                            new Rectangle(0, 0, spr.Width, sh), GraphicsUnit.Pixel);
            }
            return b;
        }

        // ==========================================================
        // UI EN PANELES
        // ==========================================================
        private Button Boton(string texto, int w, int h)
        {
            Button b = new Button();
            b.Text = texto; b.Size = new Size(w, h);
            b.FlatStyle = FlatStyle.Flat;
            b.BackColor = Color.FromArgb(70, 44, 26);
            b.ForeColor = Color.FromArgb(240, 222, 170);
            b.Font = Medieval.Texto(12f, true);
            b.FlatAppearance.BorderColor = Medieval.Oro;
            b.FlatAppearance.BorderSize = 2;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(112, 70, 38);
            b.Cursor = Cursors.Hand;
            b.TabStop = false;
            b.Click += (s2, e2) => Audio.Sfx("click");
            return b;
        }
        private Panel PanelBase(int w, int h)
        {
            Panel p = new Panel();
            p.Size = new Size(w, h);
            p.BackColor = Medieval.Pergamino;
            p.Visible = false;
            p.Paint += (s2, e) => { e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias; Medieval.Panel(e.Graphics, new Rectangle(0, 0, p.Width, p.Height)); };
            return p;
        }
        private Label Etiqueta(string t, Font f, Color c)
        {
            Label l = new Label();
            l.Text = t; l.Font = f; l.ForeColor = c; l.BackColor = Color.Transparent;
            l.AutoSize = false;
            return l;
        }

        private void ConstruirUI()
        {
            // ---- botones de HUD ----
            btnMenu = Boton("☰ Menú", 104, 32);
            btnMenu.Click += (s, e) => { AbrirMenuPausa(); Focus(); };
            btnPausa = Boton("⏸ Pausa", 104, 32);
            btnPausa.Click += (s, e) => { AlternarPausa(); Focus(); };
            Controls.Add(btnMenu);
            Controls.Add(btnPausa);

            // ---- panel de diálogo: retrato + espacio para el nombre del jugador ----
            pnlDialogo = PanelBase(1000, 220);
            picRetrato = new PictureBox();
            picRetrato.Location = new Point(18, 16);
            picRetrato.Size = new Size(150, 150);
            picRetrato.SizeMode = PictureBoxSizeMode.Zoom;
            picRetrato.BackColor = Color.FromArgb(60, 40, 24);
            pnlDialogo.Controls.Add(picRetrato);

            lblNombre = Etiqueta("", fTitulo, Medieval.Rojo);
            lblNombre.Location = new Point(18, 172);
            lblNombre.Size = new Size(150, 30);
            lblNombre.TextAlign = ContentAlignment.MiddleCenter;
            pnlDialogo.Controls.Add(lblNombre);

            txtNombre = new TextBox();
            txtNombre.Location = new Point(18, 172);
            txtNombre.Size = new Size(150, 28);
            txtNombre.Font = new Font("Georgia", 12f, FontStyle.Bold);
            txtNombre.MaxLength = 16;
            txtNombre.TextAlign = HorizontalAlignment.Center;
            txtNombre.BackColor = Color.FromArgb(235, 240, 255);
            txtNombre.Visible = false;
            txtNombre.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; ConfirmarNombre(); }
            };
            pnlDialogo.Controls.Add(txtNombre);

            lblTexto = Etiqueta("", fTexto, Medieval.Tinta);
            lblTexto.Location = new Point(190, 22);
            lblTexto.Size = new Size(780, 130);
            pnlDialogo.Controls.Add(lblTexto);

            btnOkNombre = Boton("Confirmar", 130, 34);
            btnOkNombre.Location = new Point(190, 165);
            btnOkNombre.Visible = false;
            btnOkNombre.Click += (s, e) => ConfirmarNombre();
            pnlDialogo.Controls.Add(btnOkNombre);

            lblHint = Etiqueta("[ Enter / E ] continuar", fPeq, Color.FromArgb(110, 70, 30));
            lblHint.Location = new Point(760, 186);
            lblHint.Size = new Size(220, 22);
            lblHint.TextAlign = ContentAlignment.MiddleRight;
            pnlDialogo.Controls.Add(lblHint);

            EventHandler avanzar = (s, e) => AvanzarDialogo();
            pnlDialogo.Click += avanzar;
            lblTexto.Click += avanzar;
            picRetrato.Click += avanzar;
            Controls.Add(pnlDialogo);

            // ---- pausa / menú ----
            pnlPausa = PanelBase(380, 360);
            lblPausaTitulo = Etiqueta("MENÚ", fGrande, Medieval.Rojo);
            lblPausaTitulo.Location = new Point(0, 22);
            lblPausaTitulo.Size = new Size(380, 50);
            lblPausaTitulo.TextAlign = ContentAlignment.MiddleCenter;
            pnlPausa.Controls.Add(lblPausaTitulo);
            string[] txt = { "Reanudar", "Reiniciar nivel", "Menú principal", "Salir del juego" };
            Action[] acc = { CerrarMenuPausa, ReiniciarNivel, IrAlMenu, SalirJuego };
            for (int i = 0; i < 4; i++)
            {
                Button b = Boton(txt[i], 260, 44);
                b.Location = new Point(60, 90 + i * 58);
                Action a = acc[i];
                b.Click += (s, e) => a();
                pnlPausa.Controls.Add(b);
            }
            Controls.Add(pnlPausa);

            // ---- fin de nivel ----
            pnlFin = PanelBase(560, 300);
            lblFinTitulo = Etiqueta("NIVEL 1 COMPLETADO", fGrande, Medieval.Rojo);
            lblFinTitulo.Location = new Point(0, 24);
            lblFinTitulo.Size = new Size(560, 50);
            lblFinTitulo.TextAlign = ContentAlignment.MiddleCenter;
            pnlFin.Controls.Add(lblFinTitulo);
            lblFinTexto = Etiqueta("", fTexto, Medieval.Tinta);
            lblFinTexto.Location = new Point(40, 90);
            lblFinTexto.Size = new Size(480, 90);
            lblFinTexto.TextAlign = ContentAlignment.TopCenter;
            pnlFin.Controls.Add(lblFinTexto);
            bSig = Boton("Cruzar al Nivel 2", 220, 44);
            bSig.Location = new Point(40, 210);
            bSig.Click += (s, e) => { Action a = NivelCompletado; if (a != null) a(); else IrAlMenu(); };
            pnlFin.Controls.Add(bSig);
            Button bMenuFin = Boton("Menú principal", 220, 44);
            bMenuFin.Location = new Point(300, 210);
            bMenuFin.Click += (s, e) => IrAlMenu();
            pnlFin.Controls.Add(bMenuFin);
            Controls.Add(pnlFin);

            // ---- derrota ----
            pnlMuerte = PanelBase(420, 260);
            Label lm = Etiqueta("HAS CAÍDO", fGrande, Medieval.Rojo);
            lm.Location = new Point(0, 28); lm.Size = new Size(420, 50);
            lm.TextAlign = ContentAlignment.MiddleCenter;
            pnlMuerte.Controls.Add(lm);
            Button bRe = Boton("Reintentar", 260, 44);
            bRe.Location = new Point(80, 100);
            bRe.Click += (s, e) => ReiniciarNivel();
            pnlMuerte.Controls.Add(bRe);
            Button bMe = Boton("Menú principal", 260, 44);
            bMe.Location = new Point(80, 158);
            bMe.Click += (s, e) => IrAlMenu();
            pnlMuerte.Controls.Add(bMe);
            Controls.Add(pnlMuerte);

            Reposicionar();
        }

        private void Reposicionar()
        {
            if (btnMenu == null) return;
            btnMenu.Location = new Point(Width - MW - 16, 16 + MH + 8);
            btnPausa.Location = new Point(Width - 16 - 104, 16 + MH + 8);

            int dw = Math.Min(1000, Math.Max(600, Width - 60));
            pnlDialogo.Width = dw;
            lblTexto.Width = dw - 220;
            lblHint.Left = dw - 240;
            pnlDialogo.Location = new Point((Width - dw) / 2, Height - pnlDialogo.Height - 24);
            Centrar(pnlPausa); Centrar(pnlFin); Centrar(pnlMuerte);
        }

        private void Centrar(Control c)
        {
            c.Location = new Point((Width - c.Width) / 2, (Height - c.Height) / 2);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Reposicionar();
        }

        // ==========================================================
        // CICLO DE VIDA
        // ==========================================================
        private void Tick(object sender, EventArgs e)
        {
            double ahora = sw.Elapsed.TotalSeconds;
            float dt = (float)(ahora - ultimo);
            ultimo = ahora;
            if (dt > 0.05f) dt = 0.05f;
            if (dt <= 0f) return;

            Actualizar(dt);
            Invalidate();
        }

        private void IrAlMenu()
        {
            if (timer != null) timer.Stop();
            Action a = SalirAlMenu;
            if (a != null) a();
        }

        private void SalirJuego()
        {
            Action a = SalirDelJuego;
            if (a != null) a(); else Application.Exit();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (timer != null) { timer.Stop(); timer.Dispose(); timer = null; }
                if (bg != null) bg.Dispose();
                if (miniBg != null) miniBg.Dispose();
                if (hCab != null) hCab.Dispose();
                if (hHada != null) hHada.Dispose();
                foreach (Hoja h in hojas.Values) h.Dispose();
                Bitmap[] bs = { glowCian, glowMorado, glowAzul, glowFuego, glowLuz, glowLuz2, glowLuz3, nieblaBmp, vignette, rayosBmp, retCab, retHada, retJefe, retNarr };
                foreach (Bitmap b in bs) if (b != null) b.Dispose();
                if (fTitulo != null) fTitulo.Dispose();
                if (fTexto != null) fTexto.Dispose();
                if (fPeq != null) fPeq.Dispose();
                if (fDano != null) fDano.Dispose();
                if (fGrande != null) fGrande.Dispose();
                brSombra.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
