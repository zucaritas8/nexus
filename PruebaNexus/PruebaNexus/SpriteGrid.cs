namespace PruebaNexus
{
    // Hojas reempaquetadas desde TUS sprite sheets (frames limpios, pies abajo y centrados).
    // Formato: { anchoCelda, altoCelda, frames fila0, frames fila1, ... }
    //
    // FILAS (índice = animación):
    //  reina:        0 idle | 1 abajo | 2 arriba | 3 izq | 4 der | 5 ataque(báculo) | 6 enredaderas | 7 aura/pulso | 8 muerte(4) | 9 herida(2)
    //  druida:       0 idle | 1 abajo | 2 arriba | 3 izq | 4 der | 5 hechizo | 6 herido | 7 muerte
    //  espectro:     0 idle | 1 abajo | 2 arriba | 3 izq | 4 der | 5 hechizo | 6 herido/disperso | 7 muerte
    //  sirena:       0 idle | 1 abajo | 2 arriba | 3 izq | 4 der | 5 hechizo | 6 herida | 7 muerte
    //  dragonJefe:   0 idle | 1 abajo | 2 arriba | 3 izq | 4 der | 5 fuego(mira der.) | 6 herido | 7 muerte
    //  dragon:       0 idle | 1 abajo | 2 arriba | 3 izq | 4 der | 5 fuego(mira der.) | 6 herido | 7 muerte
    //  gigante:      0 idle | 1 abajo(5) | 2 arriba(5) | 3 izq(5) | 4 der(5) | 5 ataque martillo(4) | 6 herido(2) | 7 muerte(4)
    //  grifo:        0 idle | 1 abajo(5) | 2 arriba(5) | 3 izq(5) | 4 der(5) | 5 picada(4) | 6 herido(2) | 7 muerte(3)
    //  minotauroJefe:0 idle | 1 abajo | 2 arriba | 3 izq | 4 der | 5 hachazo | 6 rugido | 7 herido | 8 muerte(6)
    //  minotauro:    0 idle | 1 abajo | 2 arriba | 3 izq | 4 der | 5 hachazo | 6 herido | 7 muerte
    //  arana:        0 idle | 1 abajo | 2 arriba | 3 izq | 4 der | 5 ataque | 6 ataque2 | 7 herida | 8 muerte
    //  troll:        0 idle | 1 abajo | 2 arriba | 3 izq | 4 der | 5 garrotazo | 6 herido(2) | 7 muerte(5)
    //  caballero2:   0 idle | 1 abajo | 2 arriba | 3 izq | 4 der | 5 ataque der/abajo | 6 ataque izq/arriba | 7 herido | 8 muerte(6)
    //                9 idle especial (besito y saludo, 6) | 10 idle de espaldas | 11 idle izq | 12 ataque extra
    internal static class SpriteGrid
    {
        public static int[] Info(string hoja)
        {
            switch (hoja)
            {
                case "reina": return new int[]{ 200, 229, 4, 4, 4, 4, 4, 4, 4, 4, 4, 2 };
                case "druida": return new int[]{ 224, 186, 4, 4, 4, 4, 4, 4, 4, 4 };
                case "espectro": return new int[]{ 248, 213, 4, 4, 4, 4, 4, 4, 4, 4 };
                case "sirena": return new int[]{ 246, 215, 4, 4, 4, 4, 4, 4, 4, 4 };
                case "dragonJefe": return new int[]{ 278, 191, 4, 4, 4, 4, 4, 4, 4, 4 };
                case "dragon": return new int[]{ 282, 191, 4, 4, 4, 4, 4, 4, 4, 4 };
                case "gigante": return new int[]{ 266, 189, 4, 5, 5, 5, 5, 4, 2, 4 };
                case "grifo": return new int[]{ 274, 178, 4, 5, 5, 5, 5, 4, 2, 3 };
                case "minotauroJefe": return new int[]{ 276, 184, 4, 4, 4, 4, 4, 4, 4, 4, 6 };
                case "minotauro": return new int[]{ 268, 190, 4, 4, 4, 4, 4, 4, 4, 4 };
                case "arana": return new int[]{ 224, 170, 4, 4, 4, 4, 4, 4, 4, 4, 4 };
                case "troll": return new int[]{ 252, 193, 4, 4, 4, 4, 4, 4, 2, 5 };
                case "caballero2": return new int[]{ 160, 153, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6 };
            }
            return new int[] { 1, 1, 1 };
        }
    }
}
