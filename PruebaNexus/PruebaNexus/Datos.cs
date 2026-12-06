using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;

namespace PruebaNexus
{
    internal class Jugador
    {
        public int Id;
        public string Nombre;
        public int Edad, NivelActual, Fragmentos, Puntos;
        public DateTime UltimaPartida;
        public bool Completado;
    }

    internal class RegBestiario { public int Visto, Derrotadas, Capturadas; }

    // ==========================================================
    // GUARDADO DE DATOS
    //  1) Si hay SQL Server (LocalDB / Express / servidor) se usa la base NexusDB (se crea sola).
    //  2) Si NO lo hay, el progreso se guarda automáticamente en un archivo local:
    //        %AppData%\Nexus\progreso.dat
    //     (caballeros, bestiario y récords de caza). No hace falta instalar nada.
    // Para forzar el modo archivo (sin intentar SQL), crea "conexion.txt" junto al .exe con la palabra: local
    // Para otro servidor SQL, "conexion.txt" con una línea, p. ej.:  Server=.\SQLEXPRESS;Integrated Security=true;
    // ==========================================================
    internal static class Datos
    {
        public static bool Disponible;           // true = se está usando SQL Server
        public static string Error = "";
        public static string RutaLocal = "";
        private const string BaseNombre = "NexusDB";
        private static string servidor = "Server=(localdb)\\MSSQLLocalDB;Integrated Security=true;Connect Timeout=3;";
        private static readonly object candado = new object();

        // almacén en memoria (y archivo local cuando no hay SQL)
        private static readonly List<Jugador> memJug = new List<Jugador>();
        private static readonly Dictionary<string, RegBestiario> memBest = new Dictionary<string, RegBestiario>();
        private sealed class RecCaza { public int Id, Nivel, Puntaje, Capturas, Derrotas; public long Ticks; }
        private static readonly List<RecCaza> memCaza = new List<RecCaza>();

        private static void Encolar(Action a)
        {
            System.Threading.ThreadPool.QueueUserWorkItem(delegate { lock (candado) { try { a(); } catch (Exception ex) { Error = ex.Message; } } });
        }

        private static string Cn(bool master) { return servidor + (master ? "Database=master;" : "Database=" + BaseNombre + ";"); }

        public static void Iniciar()
        {
            try
            {
                string f = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "conexion.txt");
                bool soloLocal = false;
                if (File.Exists(f))
                {
                    string t = File.ReadAllText(f).Trim();
                    if (t.Equals("local", StringComparison.OrdinalIgnoreCase)) soloLocal = true;
                    else if (t.Length > 5) servidor = t.EndsWith(";") ? t : t + ";";
                }
                if (!soloLocal)
                {
                    using (SqlConnection c = new SqlConnection(Cn(true)))
                    {
                        c.Open();
                        Ejecutar(c, "IF DB_ID('" + BaseNombre + "') IS NULL CREATE DATABASE " + BaseNombre);
                    }
                    using (SqlConnection c = new SqlConnection(Cn(false)))
                    {
                        c.Open();
                        Ejecutar(c, ScriptTablas);
                    }
                    Disponible = true;
                    return;
                }
                Error = "Modo archivo local (conexion.txt = local)";
            }
            catch (Exception ex) { Error = ex.Message; }
            Disponible = false;
            CargarLocal();
        }

        public const string ScriptTablas =
@"IF OBJECT_ID('dbo.Jugadores') IS NULL
CREATE TABLE dbo.Jugadores(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(30) NOT NULL,
    Edad INT NOT NULL,
    FechaRegistro DATETIME NOT NULL DEFAULT GETDATE(),
    UltimaPartida DATETIME NOT NULL DEFAULT GETDATE(),
    NivelActual INT NOT NULL DEFAULT 1,
    Fragmentos INT NOT NULL DEFAULT 0,
    Puntos INT NOT NULL DEFAULT 0,
    Completado BIT NOT NULL DEFAULT 0);
IF OBJECT_ID('dbo.Bestiario') IS NULL
CREATE TABLE dbo.Bestiario(
    JugadorId INT NOT NULL,
    Criatura NVARCHAR(30) NOT NULL,
    Visto INT NOT NULL DEFAULT 0,
    Derrotadas INT NOT NULL DEFAULT 0,
    Capturadas INT NOT NULL DEFAULT 0,
    CONSTRAINT PK_Bestiario PRIMARY KEY(JugadorId, Criatura),
    CONSTRAINT FK_Best_Jug FOREIGN KEY(JugadorId) REFERENCES dbo.Jugadores(Id) ON DELETE CASCADE);
IF OBJECT_ID('dbo.RecordsCaza') IS NULL
CREATE TABLE dbo.RecordsCaza(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    JugadorId INT NOT NULL,
    Nivel INT NOT NULL,
    Puntaje INT NOT NULL,
    Capturas INT NOT NULL,
    Derrotas INT NOT NULL,
    Fecha DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Caza_Jug FOREIGN KEY(JugadorId) REFERENCES dbo.Jugadores(Id) ON DELETE CASCADE);";

        private static void Ejecutar(SqlConnection c, string sql, params object[] ps)
        {
            using (SqlCommand cmd = new SqlCommand(sql, c))
            {
                for (int i = 0; i + 1 < ps.Length; i += 2) cmd.Parameters.AddWithValue((string)ps[i], ps[i + 1] ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        // ================== ARCHIVO LOCAL ==================
        private static string Limpio(string s) { return (s ?? "").Replace("|", " ").Replace("\r", " ").Replace("\n", " "); }

        private static string Carpeta()
        {
            try
            {
                string d = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Nexus");
                Directory.CreateDirectory(d);
                return d;
            }
            catch
            {
                string d = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Datos");
                try { Directory.CreateDirectory(d); } catch { }
                return d;
            }
        }

        private static void CargarLocal()
        {
            try
            {
                RutaLocal = Path.Combine(Carpeta(), "progreso.dat");
                string[] lineas = null;
                if (File.Exists(RutaLocal)) lineas = File.ReadAllLines(RutaLocal, Encoding.UTF8);
                else if (File.Exists(RutaLocal + ".bak")) lineas = File.ReadAllLines(RutaLocal + ".bak", Encoding.UTF8);
                if (lineas == null) return;
                lock (candado)
                {
                    memJug.Clear(); memBest.Clear(); memCaza.Clear();
                    foreach (string l in lineas)
                    {
                        string[] p = l.Split('|');
                        try
                        {
                            if (p[0] == "J" && p.Length >= 9)
                                memJug.Add(new Jugador { Id = int.Parse(p[1]), Nombre = p[2], Edad = int.Parse(p[3]), NivelActual = int.Parse(p[4]), Fragmentos = int.Parse(p[5]), Puntos = int.Parse(p[6]), UltimaPartida = new DateTime(long.Parse(p[7])), Completado = p[8] == "1" });
                            else if (p[0] == "B" && p.Length >= 5)
                                memBest[p[1] + ":" + p[2]] = new RegBestiario { Visto = int.Parse(p[3]), Derrotadas = int.Parse(p[4]), Capturadas = p.Length > 5 ? int.Parse(p[5]) : 0 };
                            else if (p[0] == "C" && p.Length >= 7)
                                memCaza.Add(new RecCaza { Id = int.Parse(p[1]), Nivel = int.Parse(p[2]), Puntaje = int.Parse(p[3]), Capturas = int.Parse(p[4]), Derrotas = int.Parse(p[5]), Ticks = long.Parse(p[6]) });
                        }
                        catch { }
                    }
                }
            }
            catch (Exception ex) { Error = ex.Message; }
        }

        // guarda TODO el almacén (pequeño) de forma segura: archivo temporal + copia de respaldo
        private static void GuardarLocal()
        {
            if (Disponible) return;
            Encolar(delegate
            {
                if (string.IsNullOrEmpty(RutaLocal)) RutaLocal = Path.Combine(Carpeta(), "progreso.dat");
                List<string> l = new List<string>();
                foreach (Jugador j in memJug)
                    l.Add("J|" + j.Id + "|" + Limpio(j.Nombre) + "|" + j.Edad + "|" + j.NivelActual + "|" + j.Fragmentos + "|" + j.Puntos + "|" + j.UltimaPartida.Ticks + "|" + (j.Completado ? "1" : "0"));
                foreach (KeyValuePair<string, RegBestiario> kv in memBest)
                {
                    int k = kv.Key.IndexOf(':');
                    l.Add("B|" + kv.Key.Substring(0, k) + "|" + kv.Key.Substring(k + 1) + "|" + kv.Value.Visto + "|" + kv.Value.Derrotadas + "|" + kv.Value.Capturadas);
                }
                foreach (RecCaza r in memCaza) l.Add("C|" + r.Id + "|" + r.Nivel + "|" + r.Puntaje + "|" + r.Capturas + "|" + r.Derrotas + "|" + r.Ticks);
                string tmp = RutaLocal + ".tmp";
                File.WriteAllLines(tmp, l.ToArray(), Encoding.UTF8);
                if (File.Exists(RutaLocal)) { File.Copy(RutaLocal, RutaLocal + ".bak", true); File.Delete(RutaLocal); }
                File.Move(tmp, RutaLocal);
            });
        }

        // ================== JUGADORES ==================
        public static List<Jugador> ListarJugadores()
        {
            List<Jugador> l = new List<Jugador>();
            if (!Disponible)
            {
                lock (candado) l.AddRange(memJug);
                l.Sort((a, b) => b.UltimaPartida.CompareTo(a.UltimaPartida));
                return l;
            }
            try
            {
                lock (candado)
                using (SqlConnection c = new SqlConnection(Cn(false)))
                {
                    c.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT Id,Nombre,Edad,NivelActual,Fragmentos,Puntos,UltimaPartida,Completado FROM dbo.Jugadores ORDER BY UltimaPartida DESC", c))
                    using (SqlDataReader r = cmd.ExecuteReader())
                        while (r.Read())
                            l.Add(new Jugador { Id = r.GetInt32(0), Nombre = r.GetString(1), Edad = r.GetInt32(2), NivelActual = r.GetInt32(3), Fragmentos = r.GetInt32(4), Puntos = r.GetInt32(5), UltimaPartida = r.GetDateTime(6), Completado = r.GetBoolean(7) });
                }
            }
            catch (Exception ex) { Error = ex.Message; }
            return l;
        }

        public static Jugador CrearJugador(string nombre, int edad)
        {
            Jugador j = new Jugador { Nombre = nombre, Edad = edad, NivelActual = 1, UltimaPartida = DateTime.Now };
            if (Disponible)
            {
                try
                {
                    lock (candado)
                    using (SqlConnection c = new SqlConnection(Cn(false)))
                    {
                        c.Open();
                        using (SqlCommand cmd = new SqlCommand("INSERT INTO dbo.Jugadores(Nombre,Edad) VALUES(@n,@e); SELECT SCOPE_IDENTITY();", c))
                        {
                            cmd.Parameters.AddWithValue("@n", nombre);
                            cmd.Parameters.AddWithValue("@e", edad);
                            j.Id = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                    }
                    return j;
                }
                catch (Exception ex) { Error = ex.Message; }
            }
            lock (candado)
            {
                int max = 0; foreach (Jugador x in memJug) if (x.Id > max) max = x.Id;
                j.Id = max + 1;
                memJug.Add(j);
            }
            GuardarLocal();
            return j;
        }

        public static void BorrarJugador(int id)
        {
            if (Disponible)
            {
                try { lock (candado) using (SqlConnection c = new SqlConnection(Cn(false))) { c.Open(); Ejecutar(c, "DELETE FROM dbo.Jugadores WHERE Id=@i", "@i", id); } }
                catch (Exception ex) { Error = ex.Message; }
            }
            lock (candado)
            {
                memJug.RemoveAll(x => x.Id == id);
                List<string> quitar = new List<string>();
                foreach (string k in memBest.Keys) if (k.StartsWith(id + ":")) quitar.Add(k);
                foreach (string k in quitar) memBest.Remove(k);
                memCaza.RemoveAll(x => x.Id == id);
            }
            GuardarLocal();
        }

        public static void GuardarProgreso(int id, int nivel, int fragmentos, int puntos)
        {
            lock (candado)
                foreach (Jugador j in memJug) if (j.Id == id) { j.NivelActual = nivel; j.Fragmentos = fragmentos; j.Puntos = puntos; j.UltimaPartida = DateTime.Now; }
            if (!Disponible) { GuardarLocal(); return; }
            if (id <= 0) return;
            Encolar(delegate
            {
                using (SqlConnection c = new SqlConnection(Cn(false)))
                {
                    c.Open();
                    Ejecutar(c, "UPDATE dbo.Jugadores SET NivelActual=@n,Fragmentos=@f,Puntos=@p,UltimaPartida=GETDATE() WHERE Id=@i", "@n", nivel, "@f", fragmentos, "@p", puntos, "@i", id);
                }
            });
        }

        public static void MarcarCompletado(int id)
        {
            lock (candado) foreach (Jugador j in memJug) if (j.Id == id) j.Completado = true;
            if (!Disponible) { GuardarLocal(); return; }
            if (id <= 0) return;
            Encolar(delegate { using (SqlConnection c = new SqlConnection(Cn(false))) { c.Open(); Ejecutar(c, "UPDATE dbo.Jugadores SET Completado=1 WHERE Id=@i", "@i", id); } });
        }

        // ================== BESTIARIO ==================
        public static Dictionary<string, RegBestiario> LeerBestiario(int id)
        {
            Dictionary<string, RegBestiario> d = new Dictionary<string, RegBestiario>();
            if (!Disponible)
            {
                lock (candado)
                    foreach (KeyValuePair<string, RegBestiario> kv in memBest) if (kv.Key.StartsWith(id + ":")) d[kv.Key.Substring(kv.Key.IndexOf(':') + 1)] = kv.Value;
                return d;
            }
            try
            {
                lock (candado)
                using (SqlConnection c = new SqlConnection(Cn(false)))
                {
                    c.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT Criatura,Visto,Derrotadas,Capturadas FROM dbo.Bestiario WHERE JugadorId=@i", c))
                    {
                        cmd.Parameters.AddWithValue("@i", id);
                        using (SqlDataReader r = cmd.ExecuteReader())
                            while (r.Read()) d[r.GetString(0)] = new RegBestiario { Visto = r.GetInt32(1), Derrotadas = r.GetInt32(2), Capturadas = r.GetInt32(3) };
                    }
                }
            }
            catch (Exception ex) { Error = ex.Message; }
            return d;
        }

        // tipo: 0 = visto, 1 = derrotada, 2 = capturada
        public static void Registrar(int id, Cria cria, int tipo)
        {
            string key = id + ":" + cria;
            lock (candado)
            {
                RegBestiario m;
                if (!memBest.TryGetValue(key, out m)) { m = new RegBestiario(); memBest[key] = m; }
                if (tipo == 0) m.Visto++; else if (tipo == 1) m.Derrotadas++; else m.Capturadas++;
            }
            if (!Disponible) { GuardarLocal(); return; }
            if (id <= 0) return;
            string col = tipo == 0 ? "Visto" : (tipo == 1 ? "Derrotadas" : "Capturadas");
            string nombreCria = cria.ToString();
            Encolar(delegate
            {
                using (SqlConnection c = new SqlConnection(Cn(false)))
                {
                    c.Open();
                    Ejecutar(c, "IF EXISTS(SELECT 1 FROM dbo.Bestiario WHERE JugadorId=@i AND Criatura=@c) UPDATE dbo.Bestiario SET " + col + "=" + col +
                                "+1 WHERE JugadorId=@i AND Criatura=@c ELSE INSERT INTO dbo.Bestiario(JugadorId,Criatura," + col + ") VALUES(@i,@c,1)",
                             "@i", id, "@c", nombreCria);
                }
            });
        }

        // ================== MODO CAZA ==================
        public static void GuardarCaza(int id, int nivel, int puntaje, int capturas, int derrotas)
        {
            if (!Disponible)
            {
                lock (candado) memCaza.Add(new RecCaza { Id = id, Nivel = nivel, Puntaje = puntaje, Capturas = capturas, Derrotas = derrotas, Ticks = DateTime.Now.Ticks });
                GuardarLocal();
                return;
            }
            if (id <= 0) return;
            try
            {
                lock (candado)
                using (SqlConnection c = new SqlConnection(Cn(false)))
                {
                    c.Open();
                    Ejecutar(c, "INSERT INTO dbo.RecordsCaza(JugadorId,Nivel,Puntaje,Capturas,Derrotas) VALUES(@i,@n,@p,@c,@d)", "@i", id, "@n", nivel, "@p", puntaje, "@c", capturas, "@d", derrotas);
                }
            }
            catch (Exception ex) { Error = ex.Message; }
        }

        public static int MejorCaza(int id, int nivel)
        {
            if (!Disponible)
            {
                int m = 0;
                lock (candado) foreach (RecCaza r in memCaza) if (r.Id == id && r.Nivel == nivel && r.Puntaje > m) m = r.Puntaje;
                return m;
            }
            if (id <= 0) return 0;
            try
            {
                lock (candado)
                using (SqlConnection c = new SqlConnection(Cn(false)))
                {
                    c.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(Puntaje),0) FROM dbo.RecordsCaza WHERE JugadorId=@i AND Nivel=@n", c))
                    {
                        cmd.Parameters.AddWithValue("@i", id); cmd.Parameters.AddWithValue("@n", nivel);
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex) { Error = ex.Message; }
            return 0;
        }
    }
}
