using System;

class Program
{
    static int vidaJugador = 100;
    static int vidaEnemigo = 80;
    static int oro = 0;

    static void Main()
    {
        ImprimirColor("=== MINI CALAGRAMA: BATALLA ===", ConsoleColor.Blue);

        while (vidaJugador > 0 && vidaEnemigo > 0)
        {
            MostrarEstado();
            TurnoJugador();

            if (vidaEnemigo > 0)
            {
                TurnoEnemigo();
            }
            Thread.Sleep(2000); //esperar 2 segundos
            Console.Clear();

        }

        FinDelJuego();
    }

    static void MostrarEstado()
    {
        Console.WriteLine("\n--- ESTADO ---"); //


        ImprimirColor("Jugador: " + vidaJugador + " HP", ConsoleColor.Red);
        ImprimirColor("Horus Pizza: " + vidaEnemigo + " HP", ConsoleColor.Red);
    }

    static void TurnoJugador()
    {
        Console.WriteLine("\nTu turno:");
        Console.WriteLine("1. Atacar");
        Console.WriteLine("2. Curarse");

        string opcion = Console.ReadLine();

        if (opcion == "1")
        {
            Atacar();
        }
        else if (opcion == "2")
        {
            Curarse();
        }
        else
        {
            ImprimirColor("Opción inválida, pierdes el turno", ConsoleColor.Yellow);
        }
    }

    static void Atacar()
    {
        Random r = new Random();
        int daño = r.Next(10, 21);

        vidaEnemigo -= daño;

        ImprimirColor("Atacaste e hiciste " + daño + " de daño", ConsoleColor.Red);
    }

    static void Curarse()
    {
        Random r = new Random();
        int cura = r.Next(10, 16);

        vidaJugador += cura;

        if (vidaJugador > 100)
            vidaJugador = 100;

        ImprimirColor("Te curaste " + cura + " HP", ConsoleColor.Green);
    }

    static void TurnoEnemigo()
    {
        Random r = new Random(); //genera una instancia random
        int accion = r.Next(1, 3); //genera un numero random del 1 al 2


        if (accion == 1)
        {
            int daño = r.Next(8, 18);
            vidaJugador -= daño;

            ImprimirColor("Horus pizza te ataca y hace " + daño + " de daño", ConsoleColor.Red);
        }
        else
        {
            int cura = r.Next(5, 12);
            vidaEnemigo += cura;

            ImprimirColor("Horus Pizza se cura " + cura + " HP", ConsoleColor.Magenta);
        }
    }

    static void FinDelJuego()
    {
        Console.WriteLine("Fin");

        if (vidaJugador <= 0)
        {
            ImprimirColor("Perdiste 💀", ConsoleColor.Red);
        }
        else
        {
            ImprimirColor("Ganaste!!!", ConsoleColor.Green);
            oro += 50;
            ImprimirColor("Ganaste 50 de oro", ConsoleColor.Yellow);
        }
    }

    static void ImprimirColor(string texto, ConsoleColor color)
    {
        ConsoleColor colorOriginal = Console.ForegroundColor;

        Console.ForegroundColor = color;
        Console.WriteLine(texto);

        Console.ForegroundColor = colorOriginal;
    }
}
