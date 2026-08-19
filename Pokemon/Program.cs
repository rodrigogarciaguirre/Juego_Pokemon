using System;
using System.Collections.Generic;

class Program
{
    static List<string> historial = new List<string>();
    static ConsoleColor colorFondo = ConsoleColor.Black;
    static ConsoleColor colorTexto = ConsoleColor.White;

    // Roster de 2 Pokémon: Charizard (Fuego) y Blastoise (Agua), 4 ataques cada uno
    static string[] nombresPokemon = { "Charizard", "Blastoise" };
    static string[] tiposPokemon = { "Fuego", "Agua" };
    static string[,] ataquesPokemon = new string[2, 4]
    {
        { "Lanzallamas", "Giro Fuego", "Tajo Aéreo", "Dragoaliento" },
        { "Hidrobomba", "Pistola Agua", "Mordisco", "Rayo Burbuja" }
    };
    static int[,] danioAtaques = new int[2, 4]
    {
        { 18, 14, 10, 16 },
        { 20, 8, 12, 10 }
    };

    static int hpMaximo = 100;

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        AplicarConfiguracion();

        int opcion;
        do
        {
            Console.Clear();
            Console.WriteLine("===== PROGRAMA JUEGO POKÉMON =====");
            Console.WriteLine("1. Jugar (J1 vs J2)");
            Console.WriteLine("2. Historial de Batallas");
            Console.WriteLine("3. Configuración");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = LeerEntero();

            switch (opcion)
            {
                case 1:
                    Batalla();
                    break;
                case 2:
                    MostrarHistorial();
                    break;
                case 3:
                    Configuracion();
                    break;
                case 4:
                    Console.WriteLine("Saliendo del programa...");
                    break;
                default:
                    Console.WriteLine("Opción inválida. Presione una tecla para continuar.");
                    Console.ReadKey();
                    break;
            }
        } while (opcion != 4);
    }

    // Se usa while con TryParse para validar que el usuario no ingrese letras
    static int LeerEntero()
    {
        int valor;
        bool esValido;
        do
        {
            esValido = int.TryParse(Console.ReadLine(), out valor);
            if (!esValido) Console.Write("Entrada inválida. Ingrese un número entero: ");
        } while (!esValido);
        return valor;
    }

    // ==========================================================
    // SISTEMA DE BATALLA (Jugador 1 vs Jugador 2)
    // ==========================================================
    static void Batalla()
    {
        Random rnd = new Random();

        Console.Clear();
        Console.WriteLine("===== JUGADOR 1: elige tu Pokémon =====");
        int iJ1 = SeleccionarPokemon();

        Console.Clear();
        Console.WriteLine("===== JUGADOR 2: elige tu Pokémon =====");
        int iJ2 = SeleccionarPokemon();

        string nJ1 = nombresPokemon[iJ1], tJ1 = tiposPokemon[iJ1];
        string nJ2 = nombresPokemon[iJ2], tJ2 = tiposPokemon[iJ2];
        int hpJ1 = hpMaximo, hpJ2 = hpMaximo;

        Console.Clear();
        Console.WriteLine("Jugador 1: " + nJ1 + " (" + tJ1 + ")");
        Console.WriteLine("Jugador 2: " + nJ2 + " (" + tJ2 + ")");
        Console.WriteLine("¡Comienza la batalla!");
        Console.WriteLine();

        // Se usa while para mantener la batalla activa mientras ambos tengan HP
        while (hpJ1 > 0 && hpJ2 > 0)
        {
            Console.WriteLine(nJ1 + " (J1) HP: " + hpJ1 + "/" + hpMaximo);
            Console.WriteLine(nJ2 + " (J2) HP: " + hpJ2 + "/" + hpMaximo);

            // Ataca el Jugador 1
            hpJ2 = TurnoDeAtaque("JUGADOR 1", nJ1, iJ1, tJ1, tJ2, hpJ2, rnd);
            if (hpJ2 <= 0)
            {
                RegistrarResultado(nJ1, nJ2, "Ganó Jugador 1 con " + nJ1);
                break;
            }

            // Ataca el Jugador 2
            hpJ1 = TurnoDeAtaque("JUGADOR 2", nJ2, iJ2, tJ2, tJ1, hpJ1, rnd);
            if (hpJ1 <= 0)
            {
                RegistrarResultado(nJ1, nJ2, "Ganó Jugador 2 con " + nJ2);
                break;
            }

            Console.WriteLine();
            Console.WriteLine("Presione una tecla para continuar a la siguiente ronda...");
            Console.ReadKey();
            Console.Clear();
        }

        Console.WriteLine();
        Console.WriteLine("Batalla finalizada. Presione una tecla para volver al menú.");
        Console.ReadKey();
    }

    // Muestra el roster y valida la elección del jugador
    static int SeleccionarPokemon()
    {
        for (int i = 0; i < nombresPokemon.Length; i++)
            Console.WriteLine((i + 1) + ". " + nombresPokemon[i] + " (" + tiposPokemon[i] + ")");
        Console.Write("Opción: ");

        int opcion;
        bool valido;
        do
        {
            opcion = LeerEntero();
            valido = (opcion >= 1 && opcion <= nombresPokemon.Length);
            if (!valido) Console.Write("Opción fuera de rango. Elija un número del 1 al " + nombresPokemon.Length + ": ");
        } while (!valido);

        return opcion - 1;
    }

    // Un solo método hace TODO el turno: muestra ataques, calcula daño y lo aplica.
    static int TurnoDeAtaque(string etiqueta, string nombreAtacante, int indiceAtacante,
        string tipoAtacante, string tipoDefensor, int hpDefensor, Random rnd)
    {
        Console.WriteLine();
        Console.WriteLine(">>> TURNO DE " + etiqueta + " (" + nombreAtacante + ") <<<");

        // Mostrar los 4 ataques disponibles con su daño (sin límites de uso)
        for (int c = 0; c < 4; c++)
        {
            Console.WriteLine((c + 1) + ". " + ataquesPokemon[indiceAtacante, c] + " {" + danioAtaques[indiceAtacante, c] + " de daño}");
        }
        Console.Write("Opción: ");

        int opcion;
        bool valido;
        do
        {
            opcion = LeerEntero();
            valido = (opcion >= 1 && opcion <= 4);
            if (!valido) Console.Write("Opción inválida. Elija un ataque disponible (1-4): ");
        } while (!valido);

        int col = opcion - 1;

        // Cálculo del daño: base del ataque + bonus si es crítico + doble si hay ventaja de tipo
        int danio = danioAtaques[indiceAtacante, col];
        bool esCritico = rnd.Next(1, 101) <= 15; // 15% de probabilidad de golpe crítico

        if (TieneVentaja(tipoAtacante, tipoDefensor)) 
            danio = danio * 2;
        if (esCritico) 
            danio = danio + 10;

        // Retroalimentación visual
        if (esCritico)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("¡GOLPE CRÍTICO!");
        }
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(nombreAtacante + " usó " + ataquesPokemon[indiceAtacante, col] + " y causó " + danio + " de daño.");
        RestaurarColores();

        return Math.Max(0, hpDefensor - danio);
    }

    // Solo hay 2 tipos en juego: Agua siempre vence a Fuego
    static bool TieneVentaja(string atacante, string defensor)
    {
        return (atacante == "Agua" && defensor == "Fuego");
    }

    // Registra el resultado de la batalla junto con la fecha y hora exacta
    static void RegistrarResultado(string nombreJ1, string nombreJ2, string resultado)
    {
        string registro = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") +
            " | " + nombreJ1 + " (J1) vs " + nombreJ2 + " (J2) -> " + resultado;
        historial.Add(registro);
        Console.WriteLine();
        Console.WriteLine(resultado + "!");
    }

    // ==========================================================
    // HISTORIAL DE BATALLAS
    // ==========================================================
    static void MostrarHistorial()
    {
        Console.Clear();
        Console.WriteLine("===== HISTORIAL DE BATALLAS =====");

        if (historial.Count == 0)
        {
            Console.WriteLine("Aún no hay batallas registradas.");
        }
        else
        {
            int contador = 1;
            foreach (string registro in historial)
            {
                Console.WriteLine(contador + ". " + registro);
                contador++;
            }
        }

        Console.WriteLine();
        Console.WriteLine("Presione una tecla para volver al menú.");
        Console.ReadKey();
    }

    // ==========================================================
    // CONFIGURACIÓN
    // ==========================================================
    static void Configuracion()
    {
        Console.Clear();
        Console.WriteLine("===== CONFIGURACIÓN =====");
        Console.WriteLine("Colores disponibles:");
        Console.WriteLine("1. Negro   2. Azul   3. Verde   4. Cian");
        Console.WriteLine("5. Rojo    6. Magenta 7. Amarillo 8. Blanco");

        Console.Write("Elija el color de fondo: ");
        colorFondo = ObtenerColor(LeerColorValido());

        Console.Write("Elija el color de texto: ");
        colorTexto = ObtenerColor(LeerColorValido());

        AplicarConfiguracion();

        Console.Clear();
        Console.WriteLine("Configuración aplicada correctamente.");
        Console.WriteLine("Presione una tecla para volver al menú.");
        Console.ReadKey();
    }

    // Se usa while con TryParse para validar que la opción de color esté en rango
    static int LeerColorValido()
    {
        int opcion;
        bool valido;
        do
        {
            opcion = LeerEntero();
            valido = (opcion >= 1 && opcion <= 8);
            if (!valido) Console.Write("Opción fuera de rango (1-8). Intente de nuevo: ");
        } while (!valido);
        return opcion;
    }

    static ConsoleColor ObtenerColor(int opcion)
    {
        switch (opcion)
        {
            case 1: return ConsoleColor.Black;
            case 2: return ConsoleColor.Blue;
            case 3: return ConsoleColor.Green;
            case 4: return ConsoleColor.Cyan;
            case 5: return ConsoleColor.Red;
            case 6: return ConsoleColor.Magenta;
            case 7: return ConsoleColor.Yellow;
            case 8: return ConsoleColor.White;
            default: return ConsoleColor.White;
        }
    }

    static void AplicarConfiguracion()
    {
        Console.BackgroundColor = colorFondo;
        Console.ForegroundColor = colorTexto;
        Console.Clear();
    }

    // Devuelve los colores a los configurados por el usuario
    static void RestaurarColores()
    {
        Console.ForegroundColor = colorTexto;
        Console.BackgroundColor = colorFondo;
    }
}
