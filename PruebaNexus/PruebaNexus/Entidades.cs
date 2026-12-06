using System;
using System.Drawing;

namespace PruebaNexus
{
    internal enum Dir { Abajo = 0, Arriba = 1, Izq = 2, Der = 3 }
    internal enum Tipo { Bandido, Lobo, Centauro, Jefe }
    internal enum Est { Jugando, Dialogo, Pausa, Fin, Muerto }

    internal class Enemigo
    {
        public Tipo T;
        public Cria C;
        public bool Sumergida, Registrada;
        public float TSub;
        public float X, Y, Radio, Vel;
        public int Hp, HpMax, Zona, Dmg;
        public Dir D = Dir.Abajo;
        public float Anim, Cd, CdAlt, Flash, Kx, Ky;
        public bool Aggro, Mov, Golpe, Activo;
        public float Muerte = -1f;      // segundos desde que murió (-1 = vivo)
        public int Ataque;              // 0 = ninguno
        public float TAt;               // tiempo dentro del ataque
        public float Dx, Dy;            // dirección guardada
        public int Fase = 1;
        public bool Viva { get { return Hp > 0; } }
    }

    internal class Proyectil
    {
        public float X, Y, Vx, Vy, Vida, Anim;
        public int Dmg;
        public int Kind;      // 0 flecha, 1 magia del jefe, 2 hielo, 3 destello del hada
        public bool Hostil;
    }

    internal class Prop { public int I; public float X, Y; public bool Baked; }
    internal class Sello { public float X, Y; public int Zona; public bool Activo; }
    internal class Anomalia { public float X, Y, Rx, Ry; public int Zona; public bool Activa = true; }
    internal class Drop { public float X, Y, T; }
    internal class FxAnim { public float X, Y, T, Esc; public int Kind; }
    internal class Flot { public float X, Y, T; public string S; public Color C; }

    internal class Linea
    {
        public string Quien;
        public string Texto;
        public int Retr;            // 0 caballero, 1 hada, 2 jefe, 3 narrador
        public bool PideNombre;
        public Linea(int retr, string quien, string texto, bool pideNombre = false)
        {
            Retr = retr; Quien = quien; Texto = texto; PideNombre = pideNombre;
        }
    }

    internal class Bloque
    {
        public Linea[] Lineas;
        public Action Fin;
    }

    internal struct Item { public float Y; public int T; public int I; }

    internal class ItemCmp : System.Collections.Generic.IComparer<Item>
    {
        public int Compare(Item a, Item b) { return a.Y.CompareTo(b.Y); }
    }
}
