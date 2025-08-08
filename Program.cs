using System;
using System.Runtime.InteropServices;

class Guerrero
{
    static int Fuerza = 10;
    static int Resistencia = 12;
    static int Energia = 80;
    static int Experiencia = 0;
    static int Nivel = 1;
    static bool Continuar = true;

    static void Main()
    {
        do
        {
            Console.WriteLine("-Menu-");
            Console.WriteLine("1. Ver estado");
            Console.WriteLine("2. Entrenar fuerza");
            Console.WriteLine("3. Entrenar resistencia");
            Console.WriteLine("4. Dormir");
            Console.WriteLine("5. Pelear");
            Console.WriteLine("6. Salir del juego");
            Console.WriteLine(" ");
            Console.WriteLine("Elige una opcion con un numero (Ejemplo: 1 y despues Enter = Ver estado)");

            string Opcion = Console.ReadLine();

            switch (Opcion)
            {
                case "1":
                    verEstado();
                    break;

                case "2":
                    entrenarFuerza();
                    break;

                case "3":
                    entrenarResistencia();
                    break;

                case "4":
                    dormir();
                    break;

                case "5":
                    pelear();
                    break;

                case "6":
                    Continuar = false;
                    Console.WriteLine("Adios!");
                    break;
            }
        } while (Continuar);
    }

    static void verEstado()
    {
        Console.WriteLine("-Estado guerrero-");
        Console.WriteLine($"Nivel: {Nivel}");
        Console.WriteLine($"Experiencia: {Experiencia}");
        Console.WriteLine($"Fuerza: {Fuerza}");
        Console.WriteLine($"Resistencia: {Resistencia}");
        Console.WriteLine($"Energia: {Energia}");
    }

    static void entrenarFuerza()
    {
        int horasMaximas = Energia / 5;
        if (horasMaximas == 0)
        {
            Console.WriteLine("Ya no tienes energia para entrenar fuerza!");
            return;
        }
        Console.Write($"Por cuanto tiempo vas a entrenar tu fuerza? (Tiempo maximo: {Math.Min(5, horasMaximas)})");
        int Hrs = int.Parse(Console.ReadLine());
        if (Hrs < 1 || Hrs > 5 || Hrs > horasMaximas)
        {
            Console.WriteLine("Numero invalido");
            return;
        }
        for (int H = 0; H < Hrs; H++)
        {
            Fuerza += 4;
            Energia -= 5;
        }
        Experiencia += 5;

        Console.WriteLine($"Entrenaste por {Hrs} hora(s) y ganaste {Hrs * 4} puntos de fuerza, 5 experiencia y perdiste {Hrs * 5} de energia.");
        decirNivel();
    }

    static void entrenarResistencia()
    {
        int horasMaximas = Energia / 5;
        if (horasMaximas == 0)
        {
            Console.WriteLine("Ya no tienes energia para entrenar resistencia!");
            return;
        }
        Console.Write($"Por cuanto tiempo vas a entrenar tu resistencia? (Tiempo maximo: {Math.Min(5, horasMaximas)})");
        int Hrs = int.Parse(Console.ReadLine());
        if (Hrs < 1 || Hrs > 5 || Hrs > horasMaximas)
        {
            Console.WriteLine("Numero invalido");
            return;
        }
        for (int H = 0; H < Hrs; H++)
        {
            Resistencia += 3;
            Energia -= 5;
        }
        Experiencia += 6;

        Console.WriteLine($"Entrenaste por {Hrs} hora(s) y ganaste {Hrs * 3} puntos de resistencia, 6 experiencia y perdiste {Hrs * 5} de energia.");
        decirNivel();
    }

    static void dormir()
    {
        Energia += 100;
        if (Energia > 80)
            Energia = 80;

        Console.WriteLine($"Descansaste y recuperaste toda tu energia");
    }

    static void pelear()
    {
        if (Energia < 8)
        {
            Console.WriteLine("No puedes pelear contra un enemigo sin energia");
            return;
        }

        Energia -= 10;

        Random Enemigo = new Random();
        int enemigoPoderTotal = Enemigo.Next(15, 120);

        Console.WriteLine($"Te enfrentas a un enemigo con un total de fuerza de {enemigoPoderTotal}");
        int poderTotalGuerrero = Fuerza + Resistencia;
        Console.WriteLine($"Tu total de fuerza es {poderTotalGuerrero}");
        if (poderTotalGuerrero >= enemigoPoderTotal)
        {
            Console.WriteLine("Ganaste!");
            Experiencia += 10;
            Console.WriteLine("Ganaste 10 de experiencia y perdiste 10 puntos de energia");
        }
        else
        {
            Console.WriteLine("Perdiste...");
            Experiencia -= 8;
            Energia -= 10;
            Console.WriteLine("Perdiste 8 de experiencia y 20 puntos de energia");
        }
        decirNivel();
    }

    static void decirNivel()
    {
        while (Experiencia >= 100)
        {
            Nivel++;
            Experiencia -= 100;
            Console.WriteLine("Tu nivel ha incrementado!");
        }
        if (Experiencia < 0)
            Experiencia = 0;
    }
}