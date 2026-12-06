using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Windows.Forms;

namespace PruebaNexus
{
    // Imágenes de las criaturas: usa el recurso "Bestiario_<Criatura>" si lo añades; si no, recorta el sprite.
    internal static class Galeria
    {
        private static readonly Dictionary<Cria, Bitmap> cache = new Dictionary<Cria, Bitmap>();

        public static Bitmap Opcional(string recurso)
        {
            try { return Properties.Resources.ResourceManager.GetObject(recurso) as Bitmap; }
            catch { return null; }
        }

        public static Hoja HojaDe(Cria c, float esc)
        {
            switch (c)
            {
                case Cria.Bandido: return Hoja.Cargar(Properties.Resources.bandido, "bandido", esc);
                case Cria.Lobo: return Hoja.Cargar(Properties.Resources.lobo, "lobo", esc);
                case Cria.Centauro: return Hoja.Cargar(Properties.Resources.centauro, "centauro", esc);
                case Cria.Kaelthor: return Hoja.Cargar(Properties.Resources.centauroJefe, "centauroJefe", esc);
                case Cria.Arana: return Hoja.CargarGrid(Properties.Resources.arana, "arana", esc);
                case Cria.Troll: return Hoja.CargarGrid(Properties.Resources.troll, "troll", esc);
                case Cria.Minotauro: return Hoja.CargarGrid(Properties.Resources.minotauro, "minotauro", esc);
                case Cria.GorThak: return Hoja.CargarGrid(Properties.Resources.minotauroJefe, "minotauroJefe", esc);
                case Cria.Druida: return Hoja.CargarGrid(Properties.Resources.druida, "druida", esc);
                case Cria.Espectro: return Hoja.CargarGrid(Properties.Resources.espectro, "espectro", esc);
                case Cria.Sirena: return Hoja.CargarGrid(Properties.Resources.sirena, "sirena", esc);
                case Cria.Nyxara: return Hoja.CargarGrid(Properties.Resources.reina, "reina", esc);
                case Cria.Grifo: return Hoja.CargarGrid(Properties.Resources.grifo, "grifo", esc);
                case Cria.Gigante: return Hoja.CargarGrid(Properties.Resources.gigante, "gigante", esc);
                case Cria.Dragon: return Hoja.CargarGrid(Properties.Resources.dragon, "dragon", esc);
                default: return Hoja.CargarGrid(Properties.Resources.dragonJefe, "dragonJefe", esc);
            }
        }

        public static Bitmap Imagen(Cria c)
        {
            Bitmap b;
            if (cache.TryGetValue(c, out b)) return b;
            Bitmap rec = Opcional(Fauna.RecursoImagen(c));
            if (rec != null) b = new Bitmap(rec);
            else using (Hoja h = HojaDe(c, 0.8f)) b = new Bitmap(h.Get(0, 0, false));
            cache[c] = b;
            return b;
        }

        public static Bitmap Retrato(Cria c)
        {
            Bitmap rec = Opcional(Fauna.RecursoRetrato(c));
            return rec != null ? new Bitmap(rec) : null;
        }
    }

    // ==========================================================
    // PERFIL: elegir un caballero guardado o crear uno nuevo
    // ==========================================================
    internal sealed class FrmPerfil : Form
    {
        public Jugador Elegido;
        public bool Nuevo;
        private ListBox lst;
        private TextBox txtNombre;
        private NumericUpDown numEdad;
        private List<Jugador> jugadores;
        private Point arrastre;

        public FrmPerfil()
        {
            FormBorderStyle = FormBorderStyle.None; StartPosition = FormStartPosition.CenterParent; ShowInTaskbar = false;
            Size = new Size(780, 480); DoubleBuffered = true; KeyPreview = true; BackColor = Color.FromArgb(30, 20, 12);
            jugadores = Datos.ListarJugadores();

            lst = new ListBox { Location = new Point(48, 108), Size = new Size(350, 270), DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = 52,
                                BorderStyle = BorderStyle.None, BackColor = Color.FromArgb(206, 176, 126) };
            lst.DrawItem += DibujarItem;
            foreach (Jugador j in jugadores) lst.Items.Add(j);
            if (lst.Items.Count > 0) lst.SelectedIndex = 0;
            Controls.Add(lst);

            BotonMedieval bCont = new BotonMedieval { Text = "Continuar aventura", Location = new Point(48, 392), Size = new Size(190, 40) };
            bCont.Click += (s, e) => { if (lst.SelectedItem != null) { Elegido = (Jugador)lst.SelectedItem; Nuevo = false; DialogResult = DialogResult.OK; } };
            Controls.Add(bCont);
            BotonMedieval bDel = new BotonMedieval { Text = "Olvidar", Location = new Point(248, 392), Size = new Size(150, 40) };
            bDel.Click += (s, e) =>
            {
                Jugador j = lst.SelectedItem as Jugador;
                if (j == null) return;
                if (Medieval.Mensaje(this, "¿Olvidar caballero?", "Se borrará a " + j.Nombre + " y todo su bestiario. Esta acción no puede deshacerse.", "Olvidar", "Conservar") == 0)
                { Datos.BorrarJugador(j.Id); lst.Items.Remove(j); jugadores.Remove(j); Invalidate(); }
            };
            Controls.Add(bDel);

            txtNombre = new TextBox { Location = new Point(440, 160), Size = new Size(280, 30), MaxLength = 20, BackColor = Color.FromArgb(240, 222, 178), ForeColor = Medieval.Tinta, BorderStyle = BorderStyle.FixedSingle, Font = Medieval.Texto(15f, true) };
            numEdad = new NumericUpDown { Location = new Point(440, 238), Size = new Size(90, 30), Minimum = 6, Maximum = 99, Value = 18, BackColor = Color.FromArgb(240, 222, 178), ForeColor = Medieval.Tinta, Font = Medieval.Texto(15f, true) };
            Controls.Add(txtNombre); Controls.Add(numEdad);
            BotonMedieval bNew = new BotonMedieval { Text = "Forjar leyenda", Location = new Point(440, 300), Size = new Size(280, 46) };
            bNew.Click += (s, e) =>
            {
                string n = txtNombre.Text.Trim();
                if (n.Length < 2) { Medieval.Mensaje(this, "Un nombre digno", "Todo caballero necesita un nombre de al menos dos letras.", "Entendido"); return; }
                Elegido = Datos.CrearJugador(n, (int)numEdad.Value); Nuevo = true; DialogResult = DialogResult.OK;
            };
            Controls.Add(bNew);
            BotonMedieval bBack = new BotonMedieval { Text = "Volver", Location = new Point(440, 392), Size = new Size(280, 40) };
            bBack.Click += (s, e) => DialogResult = DialogResult.Cancel;
            Controls.Add(bBack);
            KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) DialogResult = DialogResult.Cancel; };
            MouseDown += (s, e) => arrastre = e.Location;
            MouseMove += (s, e) => { if (e.Button == MouseButtons.Left) Location = new Point(Left + e.X - arrastre.X, Top + e.Y - arrastre.Y); };
        }

        private void DibujarItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            Jugador j = (Jugador)lst.Items[e.Index];
            Graphics g = e.Graphics;
            bool sel = (e.State & DrawItemState.Selected) != 0;
            using (SolidBrush sb = new SolidBrush(sel ? Color.FromArgb(120, 46, 30) : Color.FromArgb(206, 176, 126))) g.FillRectangle(sb, e.Bounds);
            using (Pen p = new Pen(Color.FromArgb(120, Medieval.Madera))) g.DrawLine(p, e.Bounds.X, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
            Color c = sel ? Color.FromArgb(250, 232, 170) : Medieval.Tinta;
            using (Font f = Medieval.Texto(14f, true)) Medieval.Texto(g, j.Nombre + (j.Completado ? "  ★" : ""), f, c, new RectangleF(e.Bounds.X + 10, e.Bounds.Y + 4, e.Bounds.Width, 24));
            using (Font f = Medieval.Texto(10.5f))
                Medieval.Texto(g, "Edad " + j.Edad + "  ·  Nivel " + j.NivelActual + "  ·  Fragmentos " + j.Fragmentos + "/4  ·  " + j.UltimaPartida.ToString("dd/MM/yy"), f, c, new RectangleF(e.Bounds.X + 10, e.Bounds.Y + 28, e.Bounds.Width, 20));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            Medieval.Panel(g, new Rectangle(0, 0, Width, Height));
            Medieval.Cinta(g, new Rectangle(190, 20, 400, 44), "Libro de Caballeros");
            using (Font f = Medieval.Texto(13f, true))
            {
                Medieval.Texto(g, jugadores.Count > 0 ? "Caballeros registrados" : "Aún no hay caballeros: forja el primero →", f, Medieval.Rojo, new RectangleF(48, 80, 350, 24));
                Medieval.Texto(g, "Nuevo caballero", f, Medieval.Rojo, new RectangleF(440, 80, 280, 24));
                Medieval.Texto(g, "Nombre", f, Medieval.Tinta, new RectangleF(440, 132, 280, 24));
                Medieval.Texto(g, "Edad", f, Medieval.Tinta, new RectangleF(440, 210, 280, 24));
            }
            using (Font f = Medieval.Texto(9.5f, true))
            {
                if (Datos.Disponible) Medieval.Texto(g, "● Conectado a SQL Server · base NexusDB (tu progreso y tu bestiario se guardan allí)", f, Color.FromArgb(30, 100, 40), new RectangleF(40, 440, 700, 20));
                else Medieval.Texto(g, "● Guardado local automático (archivo en tu equipo): tu progreso se conserva al cerrar el juego", f, Color.FromArgb(30, 100, 40), new RectangleF(40, 440, 700, 20));
            }
        }
    }

    // ==========================================================
    // BESTIARIO
    // ==========================================================
    internal sealed class FrmBestiario : Form
    {
        private readonly Dictionary<string, RegBestiario> reg;
        private int sel;
        private Point arrastre;
        private readonly BotonMedieval bCerrar;

        public FrmBestiario(int jugadorId)
        {
            FormBorderStyle = FormBorderStyle.None; StartPosition = FormStartPosition.CenterParent; ShowInTaskbar = false;
            Size = new Size(960, 640); DoubleBuffered = true; KeyPreview = true; BackColor = Color.FromArgb(30, 20, 12);
            reg = Datos.LeerBestiario(jugadorId);
            bCerrar = new BotonMedieval { Text = "Cerrar bestiario", Location = new Point(Width - 230, Height - 62), Size = new Size(190, 40) };
            bCerrar.Click += (s, e) => Close();
            Controls.Add(bCerrar);
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape) Close();
                if (e.KeyCode == Keys.Down) { sel = Math.Min(15, sel + 1); Invalidate(); }
                if (e.KeyCode == Keys.Up) { sel = Math.Max(0, sel - 1); Invalidate(); }
            };
            MouseDown += (s, e) =>
            {
                arrastre = e.Location;
                if (e.X >= 36 && e.X <= 380 && e.Y >= 96 && e.Y < 96 + 16 * 28) { sel = (e.Y - 96) / 28; Invalidate(); }
            };
            MouseMove += (s, e) => { if (e.Button == MouseButtons.Left && e.X > 400) Location = new Point(Left + e.X - arrastre.X, Top + e.Y - arrastre.Y); };
        }

        private RegBestiario R(Cria c) { RegBestiario r; return reg.TryGetValue(c.ToString(), out r) ? r : null; }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Medieval.Panel(g, new Rectangle(0, 0, Width, Height));
            Medieval.Cinta(g, new Rectangle(280, 20, 400, 44), "Bestiario de Aethra");

            int vistas = 0, capt = 0;
            for (int i = 0; i < 16; i++) { RegBestiario r = R((Cria)i); if (r != null && r.Visto > 0) vistas++; if (r != null && r.Capturadas > 0) capt++; }

            // lista
            for (int i = 0; i < 16; i++)
            {
                Cria c = (Cria)i; RegBestiario r = R(c);
                Rectangle rc = new Rectangle(36, 96 + i * 28, 344, 27);
                if (i == sel) using (SolidBrush sb = new SolidBrush(Color.FromArgb(150, 110, 40, 20))) g.FillRectangle(sb, rc);
                bool visto = r != null && r.Visto > 0;
                Color col = i == sel ? Color.FromArgb(252, 236, 180) : (visto ? Medieval.Tinta : Color.FromArgb(120, 90, 60));
                using (Font f = Medieval.Texto(12.5f, Fauna.EsJefe(c)))
                    Medieval.Texto(g, (i % 4 == 0 ? "" : "") + (visto ? Fauna.Nombre(c) : "??? (Nivel " + Fauna.NivelDe(c) + ")"), f, col, new RectangleF(rc.X + 8, rc.Y + 3, rc.Width - 40, 22));
                if (r != null && r.Capturadas > 0) using (Font f = Medieval.Texto(11f, true)) Medieval.Texto(g, "♥", f, Color.FromArgb(190, 30, 50), new RectangleF(rc.Right - 28, rc.Y + 2, 24, 22));
            }

            // detalle
            Cria s = (Cria)sel; RegBestiario rs = R(s); bool conocido = rs != null && rs.Visto > 0;
            Rectangle marco = new Rectangle(410, 96, 250, 250);
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(70, 30, 18, 8))) g.FillRectangle(sb, marco);
            using (Pen p = new Pen(Medieval.Madera, 4f)) g.DrawRectangle(p, marco);
            using (Pen p = new Pen(Medieval.Oro, 1.5f)) g.DrawRectangle(p, marco.X + 5, marco.Y + 5, marco.Width - 10, marco.Height - 10);
            Bitmap img = Galeria.Imagen(s);
            float esc = Math.Min(228f / img.Width, 228f / img.Height);
            int dw = (int)(img.Width * esc), dh = (int)(img.Height * esc);
            Rectangle dest = new Rectangle(marco.X + (marco.Width - dw) / 2, marco.Y + (marco.Height - dh) / 2, dw, dh);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            if (conocido) g.DrawImage(img, dest);
            else
            {
                ColorMatrix cm = new ColorMatrix(new float[][] { new float[] { 0, 0, 0, 0, 0 }, new float[] { 0, 0, 0, 0, 0 }, new float[] { 0, 0, 0, 0, 0 }, new float[] { 0, 0, 0, 0.75f, 0 }, new float[] { 0.1f, 0.05f, 0.02f, 0, 1 } });
                using (ImageAttributes ia = new ImageAttributes())
                {
                    ia.SetColorMatrix(cm);
                    g.DrawImage(img, dest, 0, 0, img.Width, img.Height, GraphicsUnit.Pixel, ia);
                }
            }

            using (Font f = Medieval.Titulo(20f)) Medieval.Texto(g, conocido ? Fauna.Nombre(s) : "Criatura desconocida", f, Medieval.Rojo, new RectangleF(676, 96, 250, 80));
            using (Font f = Medieval.Texto(12f, true))
            {
                Medieval.Texto(g, "Hábitat: " + (conocido ? Fauna.Habitat(s) : "?"), f, Medieval.Tinta, new RectangleF(676, 180, 250, 54));
                Medieval.Texto(g, Fauna.EsJefe(s) ? "Guardián del Nexus" : "Criatura común", f, Medieval.Tinta, new RectangleF(676, 238, 250, 24));
            }
            using (Font f = Medieval.Texto(12f))
            {
                string v = rs == null ? "0" : rs.Visto.ToString(), d = rs == null ? "0" : rs.Derrotadas.ToString(), c2 = rs == null ? "0" : rs.Capturadas.ToString();
                Medieval.Texto(g, "Avistada: " + v + "   Derrotada: " + d + "   Capturada viva: " + c2, f, Medieval.Tinta, new RectangleF(410, 358, 520, 22));
            }
            using (Font f = Medieval.Texto(13f))
            {
                Medieval.Texto(g, conocido ? Fauna.Descripcion(s) : "Aún no has encontrado a esta criatura. Explora el nivel " + Fauna.NivelDe(s) + " para descubrirla.", f, Medieval.Tinta, new RectangleF(410, 388, 520, 110));
                if (conocido) Medieval.Texto(g, "Debilidad: " + Fauna.Debilidad(s), f, Medieval.Rojo, new RectangleF(410, 505, 520, 50));
            }
            using (Font f = Medieval.Texto(11.5f, true))
                Medieval.Texto(g, "Descubiertas " + vistas + "/16   ·   Capturadas vivas " + capt + "/16", f, Medieval.Tinta, new RectangleF(36, Height - 58, 400, 22));
        }
    }
}
