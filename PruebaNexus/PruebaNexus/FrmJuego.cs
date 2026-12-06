using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;


namespace PruebaNexus
{
    public partial class FrmJuego : Form
    {

        // ==========================
        // ELEMENTOS DEL MENÚ
        // ==========================

        private PictureBox picEmblema;
        private PictureBox picCaballero;


        private PictureBox picNuevaPartida;
        private PictureBox picContinuar;
        private PictureBox picBestiario;
        private PictureBox picInventario;
        private PictureBox picSalir;


        private PictureBox[] picLuces;

        // Nivel 1 (vive dentro de panelJuego)
        private NivelUno nivel;



        // ==========================
        // ANIMACIONES
        // ==========================

        private Timer animacionCaballero;
        private Timer animacionLuces;



        private Bitmap[] framesCaballero;
        private Bitmap[] framesLuces;


        private Bitmap[] framesNuevaPartida;
        private Bitmap[] framesContinuar;
        private Bitmap[] framesBestiario;
        private Bitmap[] framesInventario;
        private Bitmap[] framesSalir;



        private int frameCaballero = 0;


        private int[] framesLucesActuales =
        {
            0,
            1,
            2,
            3
        };



        // ==========================
        // CONSTRUCTOR
        // ==========================

        public FrmJuego()
        {
            InitializeComponent();
            Datos.Iniciar();
            Audio.Iniciar();
            Audio.Musica("menu");
            FormClosing += (s0, e0) => Audio.Cerrar();

            ConfigurarFormulario();


            CargarElementos();


            IniciarAnimaciones();

            KeyPreview = true;
            KeyDown += (s, e) => { if (nivel != null && nivel.Tecla(e.KeyCode, true)) { e.Handled = true; e.SuppressKeyPress = true; } };
            KeyUp += (s, e) => { if (nivel != null && nivel.Tecla(e.KeyCode, false)) { e.Handled = true; e.SuppressKeyPress = true; } };



            Resize += (sender, e) =>
            {
                PosicionarElementos();
            };

        }





        // ==========================
        // CONFIGURACIÓN DEL FORM
        // ==========================

        private void ConfigurarFormulario()
        {

            Text = "NEXUS";


            FormBorderStyle =
                FormBorderStyle.None;


            WindowState =
                FormWindowState.Maximized;


            DoubleBuffered = true;


        }





        // ==========================
        // EXTRAER FRAMES
        // ==========================

        private Bitmap[] ExtraerFrames(
            Bitmap imagen,
            int cantidad
        )
        {

            int ancho =
                imagen.Width / cantidad;


            int alto =
                imagen.Height;



            Bitmap[] frames =
                new Bitmap[cantidad];



            for (int i = 0; i < cantidad; i++)
            {

                frames[i] =
                    imagen.Clone(
                        new Rectangle(
                            i * ancho,
                            0,
                            ancho,
                            alto
                        ),
                        PixelFormat.Format32bppArgb
                    );

            }


            return frames;

        }





        // ==========================
        // CREAR PICTUREBOX
        // ==========================

        private PictureBox CrearPictureBox(
            Bitmap imagen,
            Size tamaño
        )
        {

            PictureBox picture =
                new PictureBox();


            picture.Size =
                tamaño;


            picture.SizeMode =
                PictureBoxSizeMode.StretchImage;


            picture.BackColor =
                Color.Transparent;


            picture.Image =
                imagen;



            return picture;

        }

        // ==========================
        // CARGAR ELEMENTOS DEL MENÚ
        // ==========================

        private void CargarElementos()
        {

            CargarLuces();

            CargarCaballero();

            CargarEmblema();

            CargarBotones();


            PosicionarElementos();

        }





        // ==========================
        // CABALLERO ANIMADO
        // ==========================

        private void CargarCaballero()
        {

            Bitmap imagen =
                new Bitmap(
                    Properties.Resources.caballero
                );


            framesCaballero =
                ExtraerFrames(
                    imagen,
                    2
                );


            imagen.Dispose();



            picCaballero =
                CrearPictureBox(
                    framesCaballero[0],
                    new Size(250, 333)
                );



            panelMenu.Controls.Add(
                picCaballero
            );

        }





        // ==========================
        // EMBLEMA NEXUS
        // ==========================

        private void CargarEmblema()
        {

            picEmblema =
                new PictureBox();



            picEmblema.Size =
                new Size(600, 230);



            picEmblema.SizeMode =
                PictureBoxSizeMode.Zoom;



            picEmblema.BackColor =
                Color.Transparent;



            picEmblema.Image =
                Properties.Resources.Emblema;



            panelMenu.Controls.Add(
                picEmblema
            );

        }





        // ==========================
        // ORBES / LUCES MAGICAS
        // ==========================

        private void CargarLuces()
        {

            Bitmap imagen =
                new Bitmap(
                    Properties.Resources.orbes
                );



            framesLuces =
                ExtraerFrames(
                    imagen,
                    4
                );



            imagen.Dispose();



            picLuces =
                new PictureBox[4];



            Size[] tamaños =
            {
                new Size(95,125),
                new Size(75,100),
                new Size(110,145),
                new Size(85,115)
            };



            for (int i = 0; i < 4; i++)
            {

                picLuces[i] =
                    CrearPictureBox(
                        framesLuces[i],
                        tamaños[i]
                    );



                panelMenu.Controls.Add(
                    picLuces[i]
                );

            }


        }





        // ==========================
        // BOTONES DEL MENU
        // ==========================

        private void CargarBotones()
        {


            framesNuevaPartida =
                ExtraerFrames(
                    Properties.Resources.botones,
                    2
                );


            framesContinuar =
                ExtraerFrames(
                    Properties.Resources.botones,
                    2
                );


            framesBestiario =
                ExtraerFrames(
                    Properties.Resources.botones,
                    2
                );


            framesInventario =
                ExtraerFrames(
                    Properties.Resources.botones,
                    2
                );


            framesSalir =
                ExtraerFrames(
                    Properties.Resources.botones,
                    2
                );





            picNuevaPartida =
                CrearPictureBox(
                    framesNuevaPartida[0],
                    new Size(300, 150)
                );



            picContinuar =
                CrearPictureBox(
                    framesContinuar[0],
                    new Size(300, 150)
                );



            picBestiario =
                CrearPictureBox(
                    framesBestiario[0],
                    new Size(300, 150)
                );



            picInventario =
                CrearPictureBox(
                    framesInventario[0],
                    new Size(300, 150)
                );



            picSalir =
                CrearPictureBox(
                    framesSalir[0],
                    new Size(300, 150)
                );




            panelMenu.Controls.Add(picNuevaPartida);
            panelMenu.Controls.Add(picContinuar);
            panelMenu.Controls.Add(picBestiario);
            panelMenu.Controls.Add(picInventario);
            panelMenu.Controls.Add(picSalir);




            ConfigurarBoton(
                picNuevaPartida,
                framesNuevaPartida,
                NuevaPartida,
                "NUEVA PARTIDA"
            );


            ConfigurarBoton(
                picContinuar,
                framesContinuar,
                ContinuarPartida,
                "CONTINUAR"
            );


            ConfigurarBoton(
                picBestiario,
                framesBestiario,
                AbrirBestiario,
                "BESTIARIO"
            );


            ConfigurarBoton(
                picInventario,
                framesInventario,
                AbrirInventario,
                "MODO CAZA"
            );


            ConfigurarBoton(
                picSalir,
                framesSalir,
                Salir,
                "SALIR"
            );

        }

        // ==========================
        // CONFIGURAR BOTONES
        // ==========================

        private void ConfigurarBoton(
            PictureBox boton,
            Bitmap[] frames,
            Action accion,
            string texto
        )
        {

            boton.Cursor =
                Cursors.Hand;



            boton.Paint += (sender, e) =>
            {

                using (Font fuente = Medieval.Texto(14f, true))
                using (Brush pincel =
                    new SolidBrush(
                        Color.White
                    ))
                {

                    StringFormat formato =
                        new StringFormat();


                    formato.Alignment =
                        StringAlignment.Center;


                    formato.LineAlignment =
                        StringAlignment.Center;



                    e.Graphics.DrawString(
                        texto,
                        fuente,
                        pincel,
                        boton.ClientRectangle,
                        formato
                    );

                }

            };



            boton.MouseEnter += (sender, e) =>
            {
                boton.Image = frames[1];
            };



            boton.MouseLeave += (sender, e) =>
            {
                boton.Image = frames[0];
            };



            boton.Click += (sender, e) =>
            {
                accion();
            };


        }







        // ==========================
        // POSICIONAR ELEMENTOS
        // ==========================

        private void PosicionarElementos()
        {

            if (picCaballero == null)
                return;



            int ancho =
                panelMenu.Width;


            int alto =
                panelMenu.Height;





            // --------------------------
            // EMBLEMA CENTRADO
            // --------------------------

            picEmblema.Location =
                new Point(
                    (ancho - picEmblema.Width) / 2,
                    20
                );






            // --------------------------
            // BOTONES
            // --------------------------

            PictureBox[] botones =
            {
                picNuevaPartida,
                picContinuar,
                picBestiario,
                picInventario,
                picSalir
            };



            int espacio = 8;



            int altoBoton =
                Math.Min(
                    120,
                    (alto - 80 - espacio * 4) / botones.Length
                );



            int anchoBoton =
                altoBoton * 2;



            int altoTotal =
                botones.Length * altoBoton
                +
                (botones.Length - 1) * espacio;



            int inicioY =
                (alto - altoTotal) / 2;



            int posicionX =
                (int)(ancho * 0.07);





            for (int i = 0; i < botones.Length; i++)
            {

                botones[i].Size =
                    new Size(
                        anchoBoton,
                        altoBoton
                    );



                botones[i].Location =
                    new Point(
                        posicionX,
                        inicioY +
                        i * (altoBoton + espacio)
                    );

            }





            // --------------------------
            // CABALLERO
            // --------------------------

            picCaballero.Location =
                new Point(
                    (int)(ancho * 0.57)
                    -
                    picCaballero.Width / 2,

                    alto
                    -
                    picCaballero.Height
                    -
                    10
                );







            // --------------------------
            // CUATRO ORBES
            // --------------------------

            picLuces[0].Location =
                new Point(
                    (int)(ancho * 0.85),
                    (int)(alto * 0.46)
                );



            picLuces[1].Location =
                new Point(
                    (int)(ancho * 0.72),
                    (int)(alto * 0.48)
                );



            picLuces[2].Location =
                new Point(
                    (int)(ancho * 0.86),
                    (int)(alto * 0.70)
                );



            picLuces[3].Location =
                new Point(
                    (int)(ancho * 0.66),
                    (int)(alto * 0.52)
                );






            // --------------------------
            // ORDEN VISUAL
            // --------------------------

            foreach (PictureBox luz in picLuces)
            {
                luz.SendToBack();
            }



            picCaballero.BringToFront();

            picEmblema.BringToFront();


            picNuevaPartida.BringToFront();
            picContinuar.BringToFront();
            picBestiario.BringToFront();
            picInventario.BringToFront();
            picSalir.BringToFront();

        }







        // ==========================
        // ANIMACIONES
        // ==========================

        private void IniciarAnimaciones()
        {


            // CABALLERO

            animacionCaballero =
                new Timer();


            animacionCaballero.Interval =
                350;



            animacionCaballero.Tick +=
                (sender, e) =>
                {

                    frameCaballero++;


                    if (frameCaballero >= framesCaballero.Length)
                    {
                        frameCaballero = 0;
                    }



                    picCaballero.Image =
                        framesCaballero[
                            frameCaballero
                        ];

                };



            animacionCaballero.Start();






            // ORBES

            animacionLuces =
                new Timer();


            animacionLuces.Interval =
                140;



            animacionLuces.Tick +=
                (sender, e) =>
                {

                    for (int i = 0; i < picLuces.Length; i++)
                    {

                        framesLucesActuales[i]++;


                        if (framesLucesActuales[i] >= framesLuces.Length)
                        {
                            framesLucesActuales[i] = 0;
                        }



                        picLuces[i].Image =
                            framesLuces[
                                framesLucesActuales[i]
                            ];

                    }

                };



            animacionLuces.Start();


        }

        // ==========================
        // ENTRAR AL JUEGO
        // ==========================

        private bool avisoSql;

        // ---------- perfil de caballero ----------
        private bool ElegirPerfil(out bool nuevoHeroe)
        {
            nuevoHeroe = false;
            if (!Datos.Disponible && !avisoSql)
            {
                avisoSql = true;
                Medieval.Mensaje(this, "Archivos del Reino", "No se encontró SQL Server en este equipo, así que tu progreso, tu bestiario y tus récords se guardarán automáticamente en un archivo local:\n\n" + Datos.RutaLocal + "\n\nNo necesitas instalar nada.", "Entendido");
            }
            using (FrmPerfil f = new FrmPerfil())
            {
                if (f.ShowDialog(this) != DialogResult.OK || f.Elegido == null) return false;
                Jugador j = f.Elegido;
                Sesion.JugadorId = j.Id; Sesion.Nombre = j.Nombre; Sesion.Edad = j.Edad;
                Sesion.Nivel = Math.Max(1, j.NivelActual); Sesion.Fragmentos = j.Fragmentos; Sesion.Puntos = j.Puntos;
                nuevoHeroe = f.Nuevo;
                return true;
            }
        }

        // ---------- cortometraje ----------
        private void MostrarCinematica(bool final, Action alTerminar)
        {
            Audio.Musica(final ? "final" : "intro");
            animacionCaballero.Stop();
            animacionLuces.Stop();
            DetenerNivel();
            panelMenu.Visible = false;
            panelJuego.Visible = true;
            Cinematica c = new Cinematica(final) { Dock = DockStyle.Fill };
            panelJuego.Controls.Add(c);
            c.BringToFront();
            c.Focus();
            c.Terminada += () => BeginInvoke(new Action(() =>
            {
                panelJuego.Controls.Remove(c);
                c.Dispose();
                alTerminar();
            }));
        }

        // ==========================
        // ENTRAR AL JUEGO
        // ==========================
        private void EntrarJuego(int lvl, bool caza)
        {
            animacionCaballero.Stop();
            animacionLuces.Stop();
            DetenerNivel();
            Label indicadorCarga = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Cargando...\r\n" + Historia.NombreNivel(lvl) + (caza ? "  (Modo Caza)" : ""),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(24, 14, 8),
                ForeColor = Color.FromArgb(240, 214, 150),
                Font = Medieval.Titulo(24f)
            };
            panelJuego.Controls.Add(indicadorCarga);
            indicadorCarga.BringToFront();
            panelMenu.Visible = false;
            panelJuego.Visible = true;
            Cursor = Cursors.WaitCursor;
            panelJuego.Refresh();
            indicadorCarga.Refresh();
            try
            {
                nivel = new NivelUno(lvl, caza);
                nivel.Dock = DockStyle.Fill;
                nivel.SalirAlMenu += () => BeginInvoke(new Action(VolverAlMenu));
                nivel.SalirDelJuego += () => Application.Exit();
                nivel.NivelCompletado += () => BeginInvoke(new Action(() => AlCompletarNivel(lvl, caza)));
                panelJuego.Controls.Add(nivel);
                nivel.BringToFront();
                nivel.Focus();
            }
            catch (Exception ex)
            {
                DetenerNivel();
                panelJuego.Visible = false;
                panelMenu.Visible = true;
                animacionCaballero.Start();
                animacionLuces.Start();
                Medieval.Mensaje(this, "Error al cargar", "No se pudo cargar el nivel " + lvl + ".\n\n" + ex.Message, "Cerrar");
            }
            finally
            {
                Cursor = Cursors.Default;
                panelJuego.Controls.Remove(indicadorCarga);
                indicadorCarga.Dispose();
            }
        }

        private void AlCompletarNivel(int lvl, bool caza)
        {
            if (caza) { VolverAlMenu(); return; }
            if (lvl >= 4) MostrarCinematica(true, VolverAlMenu);
            else EntrarJuego(lvl + 1, false);
        }

        private void DetenerNivel()
        {
            if (nivel == null) return;
            panelJuego.Controls.Remove(nivel);
            nivel.Dispose();
            nivel = null;
        }

        private void VolverAlMenu()
        {
            Audio.Musica("menu");
            DetenerNivel();
            panelJuego.Visible = false;
            panelMenu.Visible = true;
            animacionCaballero.Start();
            animacionLuces.Start();
        }

        // ==========================
        // BOTONES DEL MENU
        // ==========================
        private void NuevaPartida()
        {
            Audio.Sfx("click");
            bool nuevo;
            if (!ElegirPerfil(out nuevo)) return;
            if (nuevo) MostrarCinematica(false, () => EntrarJuego(1, false));
            else EntrarJuego(Math.Max(1, Math.Min(4, Sesion.Nivel)), false);
        }

        private void ContinuarPartida()
        {
            Audio.Sfx("click");
            if (Datos.ListarJugadores().Count == 0)
            {
                Medieval.Mensaje(this, "Sin caballeros", "Aún no hay caballeros registrados. Elige «Nueva partida» para forjar tu leyenda.", "Entendido");
                return;
            }
            bool nuevo;
            if (!ElegirPerfil(out nuevo)) return;
            EntrarJuego(Math.Max(1, Math.Min(4, Sesion.Nivel)), false);
        }

        private bool PerfilActivo()
        {
            if (Sesion.JugadorId > 0 || Datos.ListarJugadores().Count > 0 && Sesion.Nombre != "Caballero") return true;
            bool nuevo;
            return ElegirPerfil(out nuevo);
        }

        private void AbrirBestiario()
        {
            Audio.Sfx("click");
            if (!PerfilActivo()) return;
            using (FrmBestiario f = new FrmBestiario(Sesion.JugadorId)) f.ShowDialog(this);
        }

        // Modo Caza: un coto por cada reino desbloqueado
        private void AbrirInventario()
        {
            Audio.Sfx("click");
            if (!PerfilActivo()) return;
            string[] nombres = { "Bosque Rúnico", "Pantano y Laberinto", "Lago de los Susurros", "Volcán Ignaris" };
            List<string> botones = new List<string>();
            int max = Math.Max(1, Math.Min(4, Sesion.Nivel));
            for (int i = 0; i < max; i++) botones.Add(nombres[i]);
            botones.Add("Volver");
            int r = Medieval.Mensaje(this, "Modo Caza",
                "Tres minutos para cazar. Derrota criaturas o debilítalas y captúralas vivas con [C]: ¡valen el triple de puntos y se registran en tu bestiario!\n\nElige el coto (se desbloquean al avanzar en la historia).", botones.ToArray());
            if (r < 0 || r >= max) return;
            EntrarJuego(r + 1, true);
        }

        private void Salir()
        {

            Application.Exit();

        }






        // ==========================
        // CERRAR Y LIBERAR RECURSOS
        // ==========================

        protected override void OnFormClosing(
            FormClosingEventArgs e
        )
        {


            DetenerNivel();
            animacionCaballero?.Stop();

            animacionLuces?.Stop();



            animacionCaballero?.Dispose();

            animacionLuces?.Dispose();




            LiberarFrames(
                framesCaballero
            );


            LiberarFrames(
                framesLuces
            );



            LiberarFrames(
                framesNuevaPartida
            );


            LiberarFrames(
                framesContinuar
            );


            LiberarFrames(
                framesBestiario
            );


            LiberarFrames(
                framesInventario
            );


            LiberarFrames(
                framesSalir
            );



            base.OnFormClosing(e);

        }





        private void LiberarFrames(
            Bitmap[] frames
        )
        {

            if (frames == null)
                return;



            foreach (Bitmap frame in frames)
            {

                frame?.Dispose();

            }

        }

    }

}

