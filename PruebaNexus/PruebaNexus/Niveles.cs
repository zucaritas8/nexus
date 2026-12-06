using System;
using System.Collections.Generic;

namespace PruebaNexus
{
    // Todas las criaturas del juego (cada una tiene entrada en el bestiario).
    internal enum Cria
    {
        Bandido, Lobo, Centauro, Kaelthor,            // Nivel 1: Bosque Rúnico
        Arana, Troll, Minotauro, GorThak,             // Nivel 2: Pantano y Laberinto
        Druida, Espectro, Sirena, Nyxara,             // Nivel 3: Lago de los Susurros
        Grifo, Gigante, Dragon, Ignarax               // Nivel 4: Volcán Ignaris
    }

    internal static class Fauna
    {
        public static bool EsJefe(Cria c) { return c == Cria.Kaelthor || c == Cria.GorThak || c == Cria.Nyxara || c == Cria.Ignarax; }
        public static int NivelDe(Cria c) { return (int)c / 4 + 1; }

        // arquetipo de comportamiento de la IA
        public static Tipo Arq(Cria c)
        {
            switch (c)
            {
                case Cria.Bandido: case Cria.Troll: case Cria.Gigante: return Tipo.Bandido;
                case Cria.Lobo: case Cria.Arana: case Cria.Minotauro: case Cria.Grifo: case Cria.Dragon: return Tipo.Lobo;
                case Cria.Centauro: case Cria.Druida: case Cria.Espectro: case Cria.Sirena: return Tipo.Centauro;
                default: return Tipo.Jefe;
            }
        }

        // vida, radio, velocidad, daño (ya escalados por nivel)
        public static void Stats(Cria c, out int hp, out float radio, out float vel, out int dmg)
        {
            switch (c)
            {
                case Cria.Bandido: hp = 55; radio = 14; vel = 118; dmg = 10; break;
                case Cria.Lobo: hp = 48; radio = 16; vel = 172; dmg = 9; break;
                case Cria.Centauro: hp = 85; radio = 20; vel = 105; dmg = 9; break;
                case Cria.Kaelthor: hp = 850; radio = 34; vel = 110; dmg = 13; break;
                case Cria.Arana: hp = 60; radio = 18; vel = 185; dmg = 11; break;
                case Cria.Troll: hp = 150; radio = 22; vel = 85; dmg = 17; break;
                case Cria.Minotauro: hp = 120; radio = 22; vel = 150; dmg = 16; break;
                case Cria.GorThak: hp = 1150; radio = 36; vel = 118; dmg = 16; break;
                case Cria.Druida: hp = 95; radio = 16; vel = 100; dmg = 12; break;
                case Cria.Espectro: hp = 80; radio = 16; vel = 120; dmg = 13; break;
                case Cria.Sirena: hp = 75; radio = 16; vel = 140; dmg = 13; break;
                case Cria.Nyxara: hp = 1350; radio = 28; vel = 115; dmg = 17; break;
                case Cria.Grifo: hp = 110; radio = 20; vel = 195; dmg = 17; break;
                case Cria.Gigante: hp = 260; radio = 26; vel = 80; dmg = 22; break;
                case Cria.Dragon: hp = 170; radio = 24; vel = 140; dmg = 18; break;
                default: hp = 1700; radio = 40; vel = 112; dmg = 20; break;
            }
        }

        public static string Nombre(Cria c)
        {
            switch (c)
            {
                case Cria.Bandido: return "Bandido Encapuchado";
                case Cria.Lobo: return "Lobo Rúnico";
                case Cria.Centauro: return "Centauro Arquero";
                case Cria.Kaelthor: return "Kaelthor, Guardián del Bosque";
                case Cria.Arana: return "Araña de las Brumas";
                case Cria.Troll: return "Troll del Pantano";
                case Cria.Minotauro: return "Minotauro Guerrero";
                case Cria.GorThak: return "Gor'Thak, Señor del Laberinto";
                case Cria.Druida: return "Druida Fauno";
                case Cria.Espectro: return "Hechicero Espectral";
                case Cria.Sirena: return "Sirena Hechicera";
                case Cria.Nyxara: return "Nyxara, Reina de los Susurros";
                case Cria.Grifo: return "Grifo de Ceniza";
                case Cria.Gigante: return "Gigante de Piedra";
                case Cria.Dragon: return "Dragón de Lava";
                default: return "Ignarax, Dragón del Nexus";
            }
        }

        public static string Habitat(Cria c)
        {
            switch (Math.Min(4, (int)c / 4 + 1))
            {
                case 1: return "Bosque Rúnico";
                case 2: return "Pantano de las Brumas y Laberinto Umbrío";
                case 3: return "Lago de los Susurros";
                default: return "Volcán Ignaris";
            }
        }

        public static string Descripcion(Cria c)
        {
            switch (c)
            {
                case Cria.Bandido: return "Salteadores que acampan junto al camino de piedra. Sus dagas son rápidas, pero huyen del que no les teme.";
                case Cria.Lobo: return "Lobos con runas de escarcha en el pelaje. El fragmento del Nexus los enloqueció: embisten en manada y exhalan un aliento helado.";
                case Cria.Centauro: return "Arqueros del bosque. Antes custodiaban los senderos; hoy disparan flechas rúnicas a quien se acerque.";
                case Cria.Kaelthor: return "Primer Guardián del Nexus. Su fragmento lo volvió un titán de crin dorada que cabalga sin descanso.";
                case Cria.Arana: return "Tejedoras de las brumas. Cazan saltando desde la niebla y escupen una tela venenosa que quema.";
                case Cria.Troll: return "Gigantes de piel musgosa que despiertan con la fractura del Nexus. Lentos, pero un garrotazo derriba a un caballero.";
                case Cria.Minotauro: return "Guerreros del laberinto. Cargan de frente con el hacha en alto: no se detienen ante nada.";
                case Cria.GorThak: return "Guardián del segundo fragmento. Reina en el centro del laberinto, donde ya nadie recuerda la salida.";
                case Cria.Druida: return "Fauno guardián de los bosques anegados. La corrupción retorció su magia: ahora invoca espinas y esporas.";
                case Cria.Espectro: return "Hechiceros que murieron al hundirse el reino. Aparecen y desaparecen entre la bruma disparando orbes de sombra.";
                case Cria.Sirena: return "Habitantes del lago. Solo existen en el agua: nadan sumergidas, emergen y lanzan esferas de marea. No pueden seguirte a tierra firme.";
                case Cria.Nyxara: return "Antigua soberana del Reino Sumergido. Su fragmento le dio poder sobre la bruma y las almas ahogadas.";
                case Cria.Grifo: return "Rapaces de las cumbres. Caen en picada a gran velocidad; el fuego volcánico ennegreció sus plumas.";
                case Cria.Gigante: return "Colosos tallados por el volcán. Su martillo de roca levanta ondas de choque al caer.";
                case Cria.Dragon: return "Crías de la gran bestia. Escupen fuego y se lanzan en embestidas ardientes sobre sus presas.";
                default: return "El último guardián. Duerme sobre el fragmento final y la lava obedece su aliento. Con él termina la Fractura.";
            }
        }

        public static string Debilidad(Cria c)
        {
            switch (c)
            {
                case Cria.Bandido: return "Poco aguante: dos o tres golpes seguidos.";
                case Cria.Lobo: return "Tras su embestida quedan expuestos un instante.";
                case Cria.Centauro: return "Acércate rodando: su arco es lento a corta distancia.";
                case Cria.Arana: return "Muy frágil; esquiva su salto y golpea al caer.";
                case Cria.Troll: return "Muy lento: golpea y retrocede.";
                case Cria.Minotauro: return "Esquiva su carga de costado y castígalo al frenar.";
                case Cria.Druida: return "Pierde la concentración si lo golpeas mientras canaliza.";
                case Cria.Espectro: return "Ataca justo cuando reaparece tras teletransportarse.";
                case Cria.Sirena: return "Vulnerable solo cuando emerge: espera su disparo.";
                case Cria.Grifo: return "Después de la picada queda aturdido en el suelo.";
                case Cria.Gigante: return "Esquiva el martillazo y ataca por la espalda.";
                case Cria.Dragon: return "Mantente cerca de su costado: el aliento es frontal.";
                default: return "Aprende sus tres patrones: cada uno deja una ventana de ataque.";
            }
        }

        // nombre del recurso (imagen) del bestiario; si no existe se usa un recorte del sprite
        public static string RecursoImagen(Cria c) { return "Bestiario_" + c.ToString(); }
        public static string RecursoRetrato(Cria c) { return "Retrato" + c.ToString(); }
    }

    // ==========================================================
    // HISTORIA Y TEXTOS DE CADA NIVEL
    // ==========================================================
    internal static class Historia
    {
        public static string NombreNivel(int n)
        {
            switch (n)
            {
                case 1: return "I · El Bosque Rúnico";
                case 2: return "II · El Pantano y el Laberinto";
                case 3: return "III · El Lago de los Susurros";
                default: return "IV · El Volcán Ignaris";
            }
        }

        public static string Subtitulo(int n)
        {
            switch (n)
            {
                case 1: return "Donde cayó el primer fragmento";
                case 2: return "Donde cayó el segundo fragmento";
                case 3: return "Donde cayó el tercer fragmento";
                default: return "Donde duerme el fragmento final";
            }
        }

        public static string Guardian(int n) { return n == 1 ? "Kaelthor" : (n == 2 ? "Gor'Thak" : (n == 3 ? "Nyxara" : "Ignarax")); }
        public static string NombreSello(int n) { return n == 1 ? "Sello Rúnico" : (n == 2 ? "Antorcha Ancestral" : (n == 3 ? "Perla de Marea" : "Runa de Magma")); }
        public static string NombrePuerta(int n) { return n == 1 ? "Puerta Rúnica" : (n == 2 ? "Puerta del Laberinto" : (n == 3 ? "Compuerta Sumergida" : "Puerta de la Forja")); }
        public static string NombreAnomalia(int n) { return n == 1 ? "anomalías" : (n == 2 ? "telarañas venenosas" : (n == 3 ? "remolinos de bruma" : "charcos de magma")); }

        public static string[] Prologo(int n)   // [quien/retrato, texto] por pares
        {
            switch (n)
            {
                case 1: return new string[] {
                    "3|NEXUS|El Nexus, corazón de toda la magia, se quebró en cuatro fragmentos. Donde cae uno, la tierra enferma y sus guardianes enloquecen.",
                    "0||Soy {n}, último Caballero Guardián. Recuperaré el primer fragmento, cueste lo que cueste.",
                    "3|NEXUS|Tres Sellos Rúnicos, envenenados por anomalías, bloquean la Puerta del Guardián. Purifícalos: bandidos, bestias y centauros los custodian.",
                    "0||Algo me dice que no estoy solo en este bosque... Seguiré el camino de piedra." };
                case 2: return new string[] {
                    "3|NEXUS|El portal te escupe en el Pantano de las Brumas. Aquí cayó el segundo fragmento y la niebla se tragó el sendero.",
                    "1|Lumi|Cuidado, {n}. Las arañas tejen entre los árboles muertos y los trolls despertaron de su letargo.",
                    "0||Que las antorchas ancestrales nos guíen. Hay que abrir la Puerta del Laberinto.",
                    "1|Lumi|Dentro vive Gor'Thak, el minotauro. Dicen que nadie encontró la salida de su laberinto... pero tú no vienes a salir." };
                case 3: return new string[] {
                    "3|NEXUS|Una luz azul te recibe: el Lago de los Susurros, antiguo Reino Sumergido. El tercer fragmento late bajo sus aguas.",
                    "1|Lumi|Hay voces en el agua, {n}. Las sirenas solo viven en ella: no pueden seguirte a tierra, pero sus esferas llegan lejos.",
                    "0||Cruzaré las islas por los puentes. Buscaré las Perlas de Marea para abrir la compuerta.",
                    "1|Lumi|La reina Nyxara espera al final. Era sabia y justa... antes de tocar el fragmento." };
                default: return new string[] {
                    "3|NEXUS|El Volcán Ignaris ruge. Aquí duerme el último fragmento y con él, el último guardián.",
                    "1|Lumi|Siento el Nexus muy cerca, {n}. Es como un latido... y esta tierra late con rabia.",
                    "0||Hemos llegado muy lejos. Que termine aquí la Fractura.",
                    "1|Lumi|Cruza los ríos de lava por los puentes de obsidiana y despierta las Runas de Magma." };
            }
        }

        public static string[] SellosListos(int n)
        {
            switch (n)
            {
                case 1: return new string[] { "3|NEXUS|Los tres sellos brillan al unísono. Las anomalías desaparecen y la Puerta Rúnica del norte empieza a abrirse.", "0||Allí espera el Guardián que protege el fragmento. Es hora de terminar esto." };
                case 2: return new string[] { "3|NEXUS|Las tres antorchas arden con fuego verde. Los muros del laberinto crujen y la puerta cede.", "0||El minotauro está dentro. Lumi, no te alejes." };
                case 3: return new string[] { "3|NEXUS|Las tres perlas resplandecen y el agua se retira de la compuerta. El camino a la isla del trono queda abierto.", "1|Lumi|Nyxara nos espera, {n}. Escucho su canto..." };
                default: return new string[] { "3|NEXUS|Las tres runas arden y la lava se aparta. La Puerta de la Forja se abre ante la caldera.", "1|Lumi|Ahí está... Ignarax. Y debajo de él, el fragmento final." };
            }
        }

        public static string[] JefeIntro(int n)
        {
            switch (n)
            {
                case 1: return new string[] { "2|Kaelthor|Otro mortal ante mi puerta... El Nexus me eligió su guardián, y su fragmento me da poder. ¡No lo tendrás!",
                    "1|Lumi|¡Su energía viene del fragmento, {n}! Esquiva sus embestidas y ataca cuando recargue.", "0||Entonces acabemos con la corrupción de una vez." };
                case 2: return new string[] { "2|Gor'Thak|¡Mugido de toros, eco de piedra! Mil años guardé este laberinto... ¡y tú vienes a quitarme lo único que me queda!",
                    "1|Lumi|Carga con la cabeza gacha, {n}. Cuando frene, es tu momento.", "0||No es odio lo que veo en él... es dolor. Pero no podemos dejarlo así." };
                case 3: return new string[] { "2|Nyxara|Bienvenido a mi reino, caballero. Aquí las almas no se pierden: se quedan para siempre, cantando.",
                    "1|Lumi|¡No escuches su voz, {n}! Cada canto es una cadena.", "0||Reina Nyxara, lo siento. El Nexus debe estar entero." };
                default: return new string[] { "2|Ignarax|Mortal... Durante siglos dormí sobre el corazón del mundo. ¡Nadie me despertó jamás sin pagar con ceniza!",
                    "1|Lumi|Es enorme... ¡pero está tan herido como los demás, {n}! La corrupción lo devora por dentro.", "0||Entonces lo liberaremos. Por el Nexus. Por todos." };
            }
        }

        public static string[] JefeMuerto(int n)
        {
            switch (n)
            {
                case 1: return new string[] { "2|Kaelthor|Libre... por fin libre de su peso... Llévalo, Guardián, y cuídalo mejor que yo.", "1|Lumi|¡Mira! ¡El Fragmento Nexus brilla donde cayó! Tómalo." };
                case 2: return new string[] { "2|Gor'Thak|La niebla... se levanta. Gracias, pequeño caballero. Toma el fragmento y sal del laberinto... Yo me quedo a descansar.", "1|Lumi|El segundo fragmento late en el suelo, {n}. ¡Tómalo!" };
                case 3: return new string[] { "2|Nyxara|Qué silencio tan hermoso... Las almas ya pueden marcharse. Guarda el fragmento, Guardián.", "1|Lumi|Las voces del agua se apagaron... y el fragmento te llama." };
                default: return new string[] { "2|Ignarax|El fuego... se enfría. Por fin... duermo sin dolor. Une el Nexus, Guardián. Rehaz el mundo.", "1|Lumi|Es el último, {n}. Tómalo... y terminemos lo que empezamos." };
            }
        }

        public static string[] FragmentoTomado(int n)
        {
            switch (n)
            {
                case 1: return new string[] { "3|NEXUS|Obtienes el FRAGMENTO NEXUS I. El bosque se aquieta y, al norte de la arena, un portal rúnico se abre hacia el siguiente reino.", "0||Un fragmento menos... y quedan tres. Crucemos." };
                case 2: return new string[] { "3|NEXUS|Obtienes el FRAGMENTO NEXUS II. La niebla del pantano se disipa y un portal se enciende en el corazón del laberinto.", "0||Dos fragmentos. El Nexus empieza a recordar quién es." };
                case 3: return new string[] { "3|NEXUS|Obtienes el FRAGMENTO NEXUS III. El lago se calma y un portal de agua se abre en la isla del trono.", "0||Tres... Solo queda el volcán." };
                default: return new string[] { "3|NEXUS|Obtienes el FRAGMENTO NEXUS IV. Los cuatro fragmentos resuenan al unísono dentro de tu armadura.", "1|Lumi|¡Están todos, {n}! El Nexus quiere volver a ser uno." };
            }
        }

        // ---- cinemática de introducción ----
        public static string[] Intro = new string[] {
            "Hace mil años, el NEXUS, cristal-corazón de Aethra, mantenía en equilibrio las cuatro tierras: el Bosque, el Pantano, el Lago y el Volcán.",
            "Cuatro guardianes velaban por él. Mientras el Nexus brillaba, nada de oscuridad podía crecer en el mundo.",
            "Pero una noche sin luna, la oscuridad golpeó. El Nexus se quebró en cuatro fragmentos… y cada uno cayó en una tierra distinta.",
            "Los fragmentos corrompieron a los guardianes: Kaelthor, Gor'Thak, Nyxara e Ignarax. Los reinos comenzaron a morir.",
            "Solo un Caballero Guardián sobrevivió a la Fractura. Su nombre sería escrito en la leyenda…",
            "{n}, hijo de la Orden del Nexus. El último que aún cree que el mundo puede repararse."
        };

        // ---- cinemática final ----
        public static string[] Final = new string[] {
            "Los cuatro fragmentos flotaron frente al caballero y comenzaron a girar, llamándose entre sí.",
            "Con un destello que cruzó los cielos de Aethra, el Nexus volvió a ser uno.",
            "En el Bosque, las flores abrieron de nuevo. En el Pantano, la niebla se alzó como un velo. En el Lago, las almas encontraron su camino a casa. En el Volcán, la lava se enfrió y se hizo piedra dorada.",
            "Lumi, la luz del Nexus, se posó en el hombro de {n} por última vez. «Gracias, Guardián. Ya no hace falta que pelees.»",
            "El caballero envainó su espada y miró el amanecer. Por primera vez en mil años, el mundo estaba en paz.",
            "Y así se escribió la leyenda de {n}, el Caballero que reunió el Nexus."
        };
    }
}
