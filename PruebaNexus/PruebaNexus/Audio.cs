using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace PruebaNexus
{
    // ==========================================================
    // SONIDO. Toda la música y los efectos se SINTETIZAN por código la primera vez
    // (en segundo plano) y se guardan como .wav en %TEMP%\NexusAudio_v1 para arrancar rápido las
    // siguientes veces. En el juego, todo vive en MEMORIA y lo mezcla un hilo propio (waveOut):
    //   · la música se repite SIN cortes (no hay que reiniciar ningún archivo),
    //   · al cambiar de pista se hace un fundido suave,
    //   · los efectos se mezclan encima sin abrir archivos ni tocar el hilo del juego.
    // Tecla M = silenciar / activar el sonido.
    // ==========================================================
    internal static class Audio
    {
        private const int SR = 22050, BUF = 512, NBUF = 5;
        private static readonly double Tw = Math.PI * 2.0;
        private static string dir;
        private static bool iniciado;
        private static volatile bool cerrando;
        public static bool Mudo;
        public static float VolMusica = 0.5f, VolSfx = 0.9f;

        private static readonly object cand = new object();
        private static readonly Dictionary<string, short[]> musicas = new Dictionary<string, short[]>();
        private static readonly Dictionary<string, short[]> efectos = new Dictionary<string, short[]>();
        private static readonly Dictionary<string, int> ultimo = new Dictionary<string, int>();
        private static string pistaActual, pendiente;

        private sealed class Voz { public short[] d; public int pos; public float vol, objetivo, paso; public bool bucle, fin; }
        private static readonly List<Voz> voces = new List<Voz>();

        // ---------------------------------------------------------- winmm (waveOut)
        [StructLayout(LayoutKind.Sequential)]
        private struct WAVEFORMATEX { public ushort wFormatTag, nChannels; public uint nSamplesPerSec, nAvgBytesPerSec; public ushort nBlockAlign, wBitsPerSample, cbSize; }
        [StructLayout(LayoutKind.Sequential)]
        private struct WAVEHDR { public IntPtr lpData; public uint dwBufferLength, dwBytesRecorded; public IntPtr dwUser; public uint dwFlags, dwLoops; public IntPtr lpNext, reserved; }
        [DllImport("winmm.dll")] private static extern int waveOutOpen(out IntPtr hwo, uint dev, ref WAVEFORMATEX fmt, IntPtr cb, IntPtr inst, uint flags);
        [DllImport("winmm.dll")] private static extern int waveOutPrepareHeader(IntPtr hwo, IntPtr hdr, int size);
        [DllImport("winmm.dll")] private static extern int waveOutUnprepareHeader(IntPtr hwo, IntPtr hdr, int size);
        [DllImport("winmm.dll")] private static extern int waveOutWrite(IntPtr hwo, IntPtr hdr, int size);
        [DllImport("winmm.dll")] private static extern int waveOutReset(IntPtr hwo);
        [DllImport("winmm.dll")] private static extern int waveOutClose(IntPtr hwo);

        // ---------------------------------------------------------- API
        public static void Iniciar()
        {
            if (iniciado) return;
            iniciado = true;
            try { dir = Path.Combine(Path.GetTempPath(), "NexusAudio_v1"); Directory.CreateDirectory(dir); }
            catch { dir = null; }
            Thread gen = new Thread(Generar);
            gen.IsBackground = true; gen.Priority = ThreadPriority.BelowNormal;
            gen.Start();
            Thread mez = new Thread(BucleAudio);
            mez.IsBackground = true; mez.Priority = ThreadPriority.AboveNormal;
            mez.Start();
        }

        // Cambia la música con fundido. Si es la misma pista no hace nada.
        public static void Musica(string n)
        {
            lock (cand)
            {
                if (n == pistaActual) return;
                pistaActual = n; pendiente = n;
            }
        }

        public static void Alternar() { Mudo = !Mudo; }

        public static void Cerrar() { cerrando = true; }

        // Efecto de sonido (se mezcla con los demás); vol 0..1
        public static void Sfx(string n, float vol = 1f)
        {
            if (Mudo || !iniciado) return;
            lock (cand)
            {
                short[] d;
                if (!efectos.TryGetValue(n, out d)) return;
                int ahora = Environment.TickCount, u;
                if (ultimo.TryGetValue(n, out u) && ahora - u < 70) return;   // evita ráfagas idénticas
                ultimo[n] = ahora;
                if (voces.Count > 26) return;
                voces.Add(new Voz { d = d, vol = Math.Max(0.05f, Math.Min(1f, vol)), objetivo = Math.Max(0.05f, Math.Min(1f, vol)) });
            }
        }

        // ---------------------------------------------------------- hilo de mezcla
        private static void BucleAudio()
        {
            IntPtr hwo;
            WAVEFORMATEX f = new WAVEFORMATEX { wFormatTag = 1, nChannels = 1, nSamplesPerSec = SR, nAvgBytesPerSec = SR * 2, nBlockAlign = 2, wBitsPerSample = 16, cbSize = 0 };
            try { if (waveOutOpen(out hwo, 0xFFFFFFFF, ref f, IntPtr.Zero, IntPtr.Zero, 0) != 0) return; }
            catch { return; }
            int hs = Marshal.SizeOf(typeof(WAVEHDR));
            int offFlags = (int)Marshal.OffsetOf(typeof(WAVEHDR), "dwFlags");
            IntPtr[] hdr = new IntPtr[NBUF], dat = new IntPtr[NBUF];
            bool[] enCola = new bool[NBUF];
            for (int i = 0; i < NBUF; i++)
            {
                dat[i] = Marshal.AllocHGlobal(BUF * 2);
                hdr[i] = Marshal.AllocHGlobal(hs);
                WAVEHDR h = new WAVEHDR { lpData = dat[i], dwBufferLength = (uint)(BUF * 2) };
                Marshal.StructureToPtr(h, hdr[i], false);
                waveOutPrepareHeader(hwo, hdr[i], hs);
            }
            short[] salida = new short[BUF];
            float[] acc = new float[BUF];
            while (!cerrando)
            {
                bool trabajo = false;
                for (int i = 0; i < NBUF; i++)
                {
                    if (enCola[i] && (Marshal.ReadInt32(hdr[i], offFlags) & 1) == 0) continue;   // aún sonando
                    Mezclar(salida, acc);
                    Marshal.Copy(salida, 0, dat[i], BUF);
                    waveOutWrite(hwo, hdr[i], hs);
                    enCola[i] = true; trabajo = true;
                }
                if (!trabajo) Thread.Sleep(3);
            }
            try
            {
                waveOutReset(hwo);
                for (int i = 0; i < NBUF; i++) { waveOutUnprepareHeader(hwo, hdr[i], hs); Marshal.FreeHGlobal(hdr[i]); Marshal.FreeHGlobal(dat[i]); }
                waveOutClose(hwo);
            }
            catch { }
        }

        private static void Mezclar(short[] salida, float[] acc)
        {
            Array.Clear(acc, 0, acc.Length);
            lock (cand)
            {
                // ¿hay una pista nueva lista para empezar? (fundido cruzado con la anterior)
                short[] nueva;
                if (pendiente != null && musicas.TryGetValue(pendiente, out nueva))
                {
                    foreach (Voz z in voces) if (z.bucle) { z.objetivo = 0f; z.paso = -1f / (SR * 0.9f); }
                    voces.Add(new Voz { d = nueva, vol = 0f, objetivo = 1f, paso = 1f / (SR * 0.9f), bucle = true });
                    pendiente = null;
                }
                float gm = Mudo ? 0f : VolMusica, gs = Mudo ? 0f : VolSfx;
                for (int v = voces.Count - 1; v >= 0; v--)
                {
                    Voz z = voces[v];
                    float g = z.bucle ? gm : gs;
                    short[] d = z.d;
                    for (int i = 0; i < BUF; i++)
                    {
                        if (z.pos >= d.Length) { if (z.bucle) z.pos = 0; else { z.fin = true; break; } }
                        if (z.vol != z.objetivo)
                        {
                            z.vol += z.paso;
                            if ((z.paso > 0 && z.vol >= z.objetivo) || (z.paso < 0 && z.vol <= z.objetivo)) z.vol = z.objetivo;
                        }
                        acc[i] += d[z.pos++] * z.vol * g;
                    }
                    if (z.fin || (z.bucle && z.objetivo <= 0f && z.vol <= 0f)) voces.RemoveAt(v);
                }
            }
            for (int i = 0; i < BUF; i++)
            {
                float x = acc[i];
                if (x > 32000f) x = 32000f + (x - 32000f) * 0.1f;       // limitador suave
                else if (x < -32000f) x = -32000f + (x + 32000f) * 0.1f;
                if (x > 32767f) x = 32767f; if (x < -32768f) x = -32768f;
                salida[i] = (short)x;
            }
        }

        // ---------------------------------------------------------- generación / carga (hilo secundario)
        private static void Generar()
        {
            try
            {
                string[] pistas = { "menu", "n1", "n2", "n3", "n4", "jefe", "intro", "final" };
                foreach (string p in pistas)
                {
                    short[] d = Obtener("m_" + p + ".wav", delegate { return Componer(Temas(p), 7 + p.Length * 13); }, 1f);
                    lock (cand) musicas[p] = d;
                }
                string[] fx = { "click", "espada", "golpe", "herido", "muerte", "esquiva", "flecha", "magia", "fuego", "agua", "sello", "puerta",
                                "fragmento", "portal", "captura", "rugido", "pulso", "victoria", "derrota", "cura", "aviso" };
                foreach (string n in fx)
                {
                    string nn = n;
                    short[] d = Obtener("s_" + n + ".wav", delegate { return Efecto(nn); }, 0.8f);
                    lock (cand) efectos[n] = d;
                }
            }
            catch { }
        }

        private static short[] Obtener(string archivo, Func<float[]> crear, float vol)
        {
            string ruta = dir == null ? null : Path.Combine(dir, archivo);
            if (ruta != null && File.Exists(ruta))
            {
                try
                {
                    byte[] bytes = File.ReadAllBytes(ruta);
                    if (bytes.Length > 44)
                    {
                        short[] r = new short[(bytes.Length - 44) / 2];
                        Buffer.BlockCopy(bytes, 44, r, 0, r.Length * 2);
                        return r;
                    }
                }
                catch { }
            }
            short[] d = Convertir(crear(), vol);
            if (ruta != null) { try { GuardarWav(ruta, d); } catch { } }
            return d;
        }

        private static short[] Convertir(float[] b, float vol)
        {
            float pico = 0.0001f;
            for (int i = 0; i < b.Length; i++) { float a = Math.Abs(b[i]); if (a > pico) pico = a; }
            float g = 0.85f / pico * vol;
            short[] r = new short[b.Length];
            for (int i = 0; i < b.Length; i++) r[i] = (short)(Math.Max(-1f, Math.Min(1f, b[i] * g)) * 32767f);
            return r;
        }

        private static void GuardarWav(string ruta, short[] d)
        {
            string tmp = ruta + ".tmp";
            using (FileStream fs = new FileStream(tmp, FileMode.Create))
            using (BinaryWriter w = new BinaryWriter(fs))
            {
                int bytes = d.Length * 2;
                w.Write(Encoding.ASCII.GetBytes("RIFF")); w.Write(36 + bytes); w.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
                w.Write(16); w.Write((short)1); w.Write((short)1); w.Write(SR); w.Write(SR * 2); w.Write((short)2); w.Write((short)16);
                w.Write(Encoding.ASCII.GetBytes("data")); w.Write(bytes);
                for (int i = 0; i < d.Length; i++) w.Write(d[i]);
            }
            if (File.Exists(ruta)) File.Delete(ruta);
            File.Move(tmp, ruta);
        }

        // ---------------------------------------------------------- síntesis básica
        private static float[] B(float seg) { return new float[(int)(seg * SR)]; }
        private static void Mix(float[] b, int i, float v, bool circular)
        {
            if (i >= b.Length) { if (!circular) return; i %= b.Length; }
            b[i] += v;
        }
        private static float Hz(float midi) { return 440f * (float)Math.Pow(2.0, (midi - 69f) / 12.0); }

        // timbres: 0 pad, 1 pluck, 2 campana, 3 bajo, 4 flauta, 5 metal
        private static void Nota(float[] b, float t0, float dur, float f, float vol, int tim, bool circ)
        {
            int i0 = (int)(t0 * SR), n = (int)(dur * SR);
            double ph = 0, dph = Tw * f / SR;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)SR, env, s;
                switch (tim)
                {
                    case 0:
                        env = Math.Min(1f, t / 0.45f) * Math.Min(1f, Math.Max(0f, (dur - t) / 0.6f));
                        s = (float)(Math.Sin(ph) + 0.5 * Math.Sin(ph * 2.003) + 0.25 * Math.Sin(ph * 3.01) + 0.35 * Math.Sin(ph * 0.5)) * 0.35f; break;
                    case 1:
                        env = (float)Math.Exp(-t * 5.5);
                        s = (float)(Math.Sin(ph) + 0.5 * Math.Sin(ph * 2) + 0.33 * Math.Sin(ph * 3) + 0.2 * Math.Sin(ph * 4)) * 0.5f; break;
                    case 2:
                        env = (float)Math.Exp(-t * 2.0);
                        s = (float)(Math.Sin(ph) + 0.55 * Math.Sin(ph * 2.76) + 0.3 * Math.Sin(ph * 5.4) + 0.15 * Math.Sin(ph * 8.9)) * 0.5f; break;
                    case 3:
                        env = Math.Min(1f, t / 0.02f) * Math.Min(1f, Math.Max(0f, (dur - t) / 0.15f));
                        s = (float)(Math.Sin(ph) + 0.45 * Math.Sin(ph * 2) + 0.15 * Math.Sin(ph * 3)) * 0.7f; break;
                    case 4:
                        env = Math.Min(1f, t / 0.08f) * Math.Min(1f, Math.Max(0f, (dur - t) / 0.2f));
                        s = (float)(Math.Sin(ph + 0.5 * Math.Sin(t * 5.5)) + 0.2 * Math.Sin(ph * 2)) * 0.6f; break;
                    default:
                        env = Math.Min(1f, t / 0.07f) * Math.Min(1f, Math.Max(0f, (dur - t) / 0.15f));
                        s = 0; for (int h = 1; h <= 6; h++) s += (float)Math.Sin(ph * h) / h; s *= 0.4f; break;
                }
                Mix(b, i0 + i, s * env * vol, circ);
                ph += dph;
            }
        }

        private static void Bombo(float[] b, float t0, float vol, bool circ)
        {
            int i0 = (int)(t0 * SR), n = (int)(0.3f * SR); double ph = 0;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)SR; ph += Tw * (40 + 90 * Math.Exp(-t * 18)) / SR;
                Mix(b, i0 + i, (float)(Math.Sin(ph) * Math.Exp(-t * 9)) * vol, circ);
            }
        }

        private static void Taiko(float[] b, float t0, float vol, bool circ, Random r)
        {
            int i0 = (int)(t0 * SR), n = (int)(0.45f * SR); double ph = 0; float y = 0;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)SR; ph += Tw * (70 - 25 * Math.Min(1f, t * 3)) / SR;
                y += 0.1f * ((float)(r.NextDouble() * 2 - 1) - y);
                Mix(b, i0 + i, (float)(Math.Sin(ph) * Math.Exp(-t * 6) + y * Math.Exp(-t * 30) * 0.5) * vol, circ);
            }
        }

        private static void Caja(float[] b, float t0, float vol, bool circ, Random r)
        {
            int i0 = (int)(t0 * SR), n = (int)(0.18f * SR); double ph = 0;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)SR; ph += Tw * 190.0 / SR;
                Mix(b, i0 + i, (float)((r.NextDouble() * 2 - 1) * Math.Exp(-t * 22) * 0.6 + Math.Sin(ph) * Math.Exp(-t * 30) * 0.5) * vol, circ);
            }
        }

        private static void Hat(float[] b, float t0, float vol, bool circ, Random r)
        {
            int i0 = (int)(t0 * SR), n = (int)(0.05f * SR); float prev = 0;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)SR, x = (float)(r.NextDouble() * 2 - 1);
                Mix(b, i0 + i, (x - prev) * (float)Math.Exp(-t * 70) * vol, circ); prev = x;
            }
        }

        private static void Viento(float[] b, float vol, Random r)
        {
            float y = 0; double fase = r.NextDouble() * Tw;
            for (int i = 0; i < b.Length; i++)
            {
                float x = (float)(r.NextDouble() * 2 - 1); y += 0.02f * (x - y);
                float am = 0.5f + 0.5f * (float)Math.Sin(Tw * 2.0 * i / b.Length + fase);
                b[i] += y * am * vol * 6f;
            }
        }

        private static void Eco(float[] b)
        {
            float[] o = (float[])b.Clone();
            float[] taps = { 0.113f, 0.171f, 0.259f }, gan = { 0.28f, 0.2f, 0.13f };
            for (int k = 0; k < taps.Length; k++)
            {
                int d = (int)(taps[k] * SR);
                for (int i = 0; i < b.Length; i++) o[(i + d) % b.Length] += b[i] * gan[k];
            }
            Array.Copy(o, b, b.Length);
        }

        // ---------------------------------------------------------- composición de la música
        private struct Tema { public float bpm; public int raiz; public int[] escala; public int[] prog; public int pad, arp, mel, perc; public float dens, viento; }

        private static readonly int[] MENOR = { 0, 2, 3, 5, 7, 8, 10 }, DORICO = { 0, 2, 3, 5, 7, 9, 10 }, FRIGIO = { 0, 1, 3, 5, 7, 8, 10 },
                                      LIDIO = { 0, 2, 4, 6, 7, 9, 11 }, ARMONICA = { 0, 2, 3, 5, 7, 8, 11 }, MAYOR = { 0, 2, 4, 5, 7, 9, 11 };

        private static Tema Temas(string n)
        {
            switch (n)
            {
                case "menu": return new Tema { bpm = 68, raiz = 57, escala = MENOR, prog = new int[] { 0, 5, 2, 6, 0, 5, 3, 4 }, pad = 0, arp = 2, mel = 4, perc = 1, dens = 0.5f, viento = 0.02f };
                case "n1": return new Tema { bpm = 84, raiz = 50, escala = DORICO, prog = new int[] { 0, 3, 0, 4, 0, 3, 6, 4 }, pad = 0, arp = 1, mel = 4, perc = 1, dens = 0.6f, viento = 0.03f };
                case "n2": return new Tema { bpm = 64, raiz = 48, escala = FRIGIO, prog = new int[] { 0, 1, 0, 5, 0, 1, 6, 0 }, pad = 0, arp = 2, mel = 2, perc = 1, dens = 0.25f, viento = 0.09f };
                case "n3": return new Tema { bpm = 74, raiz = 53, escala = LIDIO, prog = new int[] { 0, 4, 1, 5, 0, 4, 2, 5 }, pad = 0, arp = 1, mel = 2, perc = 0, dens = 0.55f, viento = 0.04f };
                case "n4": return new Tema { bpm = 100, raiz = 40, escala = MENOR, prog = new int[] { 0, 0, 5, 5, 3, 3, 6, 4 }, pad = 5, arp = 1, mel = 5, perc = 3, dens = 0.35f, viento = 0.05f };
                case "jefe": return new Tema { bpm = 124, raiz = 45, escala = ARMONICA, prog = new int[] { 0, 0, 5, 4, 0, 0, 3, 4 }, pad = 5, arp = 1, mel = 5, perc = 3, dens = 0.5f, viento = 0f };
                case "intro": return new Tema { bpm = 56, raiz = 57, escala = MENOR, prog = new int[] { 0, 5, 2, 6, 0, 5, 3, 4 }, pad = 0, arp = 2, mel = 4, perc = 0, dens = 0.3f, viento = 0.05f };
                default: return new Tema { bpm = 72, raiz = 48, escala = MAYOR, prog = new int[] { 0, 4, 5, 3, 0, 4, 3, 0 }, pad = 0, arp = 2, mel = 4, perc = 0, dens = 0.6f, viento = 0f };
            }
        }

        private static float Midi(Tema t, int idx)
        {
            int n = t.escala.Length;
            int oct = idx >= 0 ? idx / n : -1 - ((-idx - 1) / n);
            int g = ((idx % n) + n) % n;
            return t.raiz + t.escala[g] + 12 * oct;
        }

        private static float[] Componer(Tema t, int semilla)
        {
            Random r = new Random(semilla);
            float beat = 60f / t.bpm; int barras = 8;
            float[] b = B(barras * 4 * beat);
            int melIdx = 7;
            for (int bar = 0; bar < barras; bar++)
            {
                float t0 = bar * 4 * beat; int g = t.prog[bar];
                int[] acorde = { g, g + 2, g + 4 };
                for (int k = 0; k < 3; k++) Nota(b, t0, 4 * beat * 1.04f, Hz(Midi(t, acorde[k])), t.pad == 5 ? 0.09f : 0.13f, t.pad, true);
                Nota(b, t0, 2 * beat, Hz(Midi(t, g) - 12), 0.30f, 3, true);
                Nota(b, t0 + 2 * beat, 2 * beat, Hz(Midi(t, g + (bar % 2 == 0 ? 4 : 2)) - 12), 0.24f, 3, true);
                // arpegio en corcheas
                int[] pat = { 0, 1, 2, 1, 2, 1, 0, 2 };
                for (int s = 0; s < 8; s++)
                {
                    if (t.arp == 2 && s % 2 == 1) continue;
                    int idx = acorde[pat[s]] + (s % 4 == 3 ? 7 : 7);
                    Nota(b, t0 + s * beat / 2f, beat * 1.6f, Hz(Midi(t, idx)), t.arp == 2 ? 0.12f : 0.10f, t.arp, true);
                }
                // melodía
                for (int s = 0; s < 4; s++)
                {
                    if (r.NextDouble() > t.dens) continue;
                    melIdx += r.Next(-2, 3); melIdx = Math.Max(5, Math.Min(13, melIdx));
                    float largo = (r.Next(3) == 0 ? 2f : 1f) * beat;
                    Nota(b, t0 + s * beat, largo * 1.1f, Hz(Midi(t, melIdx) + 12), 0.14f, t.mel, true);
                }
                // percusión
                if (t.perc >= 1) Taiko(b, t0, t.perc == 3 ? 0.55f : 0.30f, true, r);
                if (t.perc >= 2 || t.perc == 3)
                    for (int s = 0; s < 4; s++)
                    {
                        if (s % 2 == 0) Bombo(b, t0 + s * beat, 0.45f, true);
                        else Caja(b, t0 + s * beat, 0.30f, true, r);
                        Hat(b, t0 + s * beat + beat / 2f, 0.13f, true, r);
                    }
                if (t.perc == 3 && bar % 2 == 1) Taiko(b, t0 + 3.5f * beat, 0.4f, true, r);
            }
            if (t.viento > 0) Viento(b, t.viento, r);
            Eco(b);
            return b;
        }

        // ---------------------------------------------------------- efectos de sonido
        private static void Barrido(float[] b, float t0, float dur, float f0, float f1, float vol, int tipo, float decay)
        {
            int i0 = (int)(t0 * SR), n = (int)(dur * SR); double ph = 0;
            for (int i = 0; i < n; i++)
            {
                float u = i / (float)n; double f = f0 + (f1 - f0) * u; ph += Tw * f / SR;
                float env = (float)Math.Exp(-decay * u * dur) * Math.Min(1f, i / (0.004f * SR));
                float s = tipo == 0 ? (float)Math.Sin(ph) : (float)(Math.Sin(ph) + 0.5 * Math.Sin(2 * ph) + 0.33 * Math.Sin(3 * ph) + 0.25 * Math.Sin(4 * ph)) * 0.5f;
                Mix(b, i0 + i, s * env * vol, false);
            }
        }

        private static void Ruido(float[] b, float t0, float dur, float vol, float lp0, float lp1, float decay, Random r)
        {
            int i0 = (int)(t0 * SR), n = (int)(dur * SR); float y = 0;
            for (int i = 0; i < n; i++)
            {
                float u = i / (float)n, a = lp0 + (lp1 - lp0) * u, x = (float)(r.NextDouble() * 2 - 1);
                y += a * (x - y);
                Mix(b, i0 + i, y * (float)Math.Exp(-decay * u * dur) * Math.Min(1f, i / (0.003f * SR)) * vol, false);
            }
        }

        private static float[] Efecto(string n)
        {
            Random r = new Random(n.GetHashCode() & 0xFFFF);
            float[] b;
            switch (n)
            {
                case "espada": b = B(0.3f); Ruido(b, 0, 0.22f, 0.5f, 0.12f, 0.7f, 9, r); Barrido(b, 0, 0.1f, 900, 500, 0.12f, 0, 20); break;
                case "golpe": b = B(0.25f); Barrido(b, 0, 0.14f, 160, 50, 0.9f, 0, 18); Ruido(b, 0, 0.09f, 0.5f, 0.5f, 0.5f, 40, r); break;
                case "herido": b = B(0.4f); Barrido(b, 0, 0.28f, 420, 170, 0.5f, 1, 6); Ruido(b, 0, 0.1f, 0.3f, 0.4f, 0.4f, 35, r); break;
                case "muerte": b = B(0.8f); Barrido(b, 0, 0.55f, 300, 50, 0.6f, 1, 5); Ruido(b, 0, 0.45f, 0.35f, 0.3f, 0.05f, 7, r); break;
                case "esquiva": b = B(0.3f); Ruido(b, 0, 0.25f, 0.45f, 0.05f, 0.55f, 8, r); break;
                case "flecha": b = B(0.25f); Ruido(b, 0, 0.12f, 0.35f, 0.6f, 0.6f, 20, r); Barrido(b, 0, 0.15f, 800, 300, 0.3f, 0, 15); break;
                case "magia":
                    b = B(0.6f); Barrido(b, 0, 0.45f, 700, 720, 0.35f, 0, 6); Barrido(b, 0.06f, 0.4f, 1050, 1060, 0.3f, 0, 7); Barrido(b, 0.12f, 0.4f, 1400, 1420, 0.25f, 0, 8); Ruido(b, 0, 0.3f, 0.08f, 0.8f, 0.8f, 10, r); break;
                case "fuego": b = B(0.6f); Ruido(b, 0, 0.5f, 0.6f, 0.25f, 0.1f, 4, r); Barrido(b, 0, 0.4f, 120, 70, 0.5f, 1, 5); break;
                case "agua": b = B(0.4f); Barrido(b, 0, 0.14f, 300, 700, 0.5f, 0, 14); Barrido(b, 0.12f, 0.14f, 350, 800, 0.4f, 0, 14); break;
                case "sello":
                    b = B(1.2f); float[] fs = { 523, 659, 784, 1047 };
                    for (int i = 0; i < 4; i++) Barrido(b, i * 0.12f, 0.7f, fs[i], fs[i] * 1.002f, 0.4f, 0, 4); break;
                case "puerta": b = B(1.0f); Ruido(b, 0, 0.9f, 0.7f, 0.06f, 0.03f, 2.5f, r); Barrido(b, 0, 0.9f, 70, 45, 0.8f, 0, 2.5f); break;
                case "fragmento":
                    b = B(1.6f); float[] ff = { 659, 784, 988, 1319, 1568 };
                    for (int i = 0; i < ff.Length; i++) Barrido(b, i * 0.1f, 1.1f, ff[i], ff[i], 0.35f, 0, 2.5f);
                    Ruido(b, 0, 0.5f, 0.05f, 0.9f, 0.9f, 5, r); break;
                case "portal": b = B(1.4f); Ruido(b, 0, 1.2f, 0.3f, 0.03f, 0.5f, 1.5f, r); Barrido(b, 0, 1.0f, 200, 1200, 0.35f, 0, 2); Barrido(b, 0.2f, 0.9f, 300, 1500, 0.25f, 0, 2.5f); break;
                case "captura": b = B(0.9f); Barrido(b, 0, 0.3f, 500, 1000, 0.4f, 0, 6); Barrido(b, 0.15f, 0.6f, 1000, 1500, 0.35f, 0, 5); Ruido(b, 0.1f, 0.3f, 0.05f, 0.9f, 0.9f, 8, r); break;
                case "rugido":
                    b = B(1.2f); Barrido(b, 0, 1.0f, 95, 55, 0.8f, 1, 2); Ruido(b, 0, 0.9f, 0.4f, 0.15f, 0.05f, 2, r);
                    for (int i = 0; i < b.Length; i++) b[i] *= 0.6f + 0.4f * (float)Math.Sin(Tw * 28.0 * i / SR);
                    break;
                case "pulso": b = B(0.9f); Barrido(b, 0, 0.7f, 70, 28, 1.0f, 0, 5); Ruido(b, 0, 0.5f, 0.6f, 0.2f, 0.05f, 6, r); break;
                case "click": b = B(0.1f); Barrido(b, 0, 0.06f, 1400, 900, 0.5f, 0, 40); break;
                case "victoria":
                    b = B(2.8f); float[] vf = { 60, 64, 67, 72 };
                    for (int i = 0; i < 4; i++) Nota(b, i * 0.2f, 0.5f, Hz(vf[i]), 0.35f, 5, false);
                    Nota(b, 0.8f, 1.8f, Hz(72), 0.3f, 5, false); Nota(b, 0.8f, 1.8f, Hz(76), 0.25f, 5, false); Nota(b, 0.8f, 1.8f, Hz(79), 0.25f, 5, false); break;
                case "derrota":
                    b = B(2.4f); float[] df = { 69, 67, 64, 60 };
                    for (int i = 0; i < 4; i++) Nota(b, i * 0.4f, 1.0f, Hz(df[i] - 12), 0.4f, 0, false);
                    break;
                case "cura": b = B(0.8f); Barrido(b, 0, 0.4f, 600, 610, 0.3f, 0, 6); Barrido(b, 0.1f, 0.4f, 900, 910, 0.25f, 0, 6); Barrido(b, 0.2f, 0.5f, 1200, 1210, 0.2f, 0, 6); break;
                default: b = B(0.8f); Barrido(b, 0, 0.5f, 880, 880, 0.35f, 0, 5); Barrido(b, 0.15f, 0.5f, 1175, 1175, 0.3f, 0, 5); break;
            }
            return b;
        }
    }
}
