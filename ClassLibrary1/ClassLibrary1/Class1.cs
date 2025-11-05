using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class T3
    {
        string[] estadoCuarto = { "", "", "", "", "", "" };
        double[] temperatureCuarto = { 0, 0, 0, 0, 0, 0 };
        string puertaSalida = "", avTemIns = "";
        bool Inc = false, avInsop = false;
        int cuartosEncendidos = 0;

        public void grafico()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Clear();

            Console.WriteLine("    ___________________________________________ ");
            Console.WriteLine("   /                                          /|");
            Console.WriteLine("  /                                          / |");
            Console.WriteLine(" /__________________________________________/  |");
            Console.WriteLine("|                     |                     |  |");
            Console.WriteLine("|                     |                     |  |");
            Console.WriteLine("|        P5           |        P6           |  |");
            Console.WriteLine("|                     |                     |  |");
            Console.WriteLine("|_____________________|_____________________|  |");
            Console.WriteLine("|                     |                     |  |");
            Console.WriteLine("|                     |                     |  |");
            Console.WriteLine("|        P3           |         P4          |  |");
            Console.WriteLine("|                     |                     |  |");
            Console.WriteLine("|_____________________|_____________________|  |");
            Console.WriteLine("|                     |                     |  |");
            Console.WriteLine("|                     |                     |  |");
            Console.WriteLine("|        P1           |         P2          |  |");
            Console.WriteLine("|        _____        |        _____        |  |");
            Console.WriteLine("|       |     |       |       |     |       |  /");
            Console.WriteLine("|       |     |       |       |     |       | /");
            Console.WriteLine("|_______|_____|_______|_______|_____|_______|/ \n");
            Console.WriteLine("Verifica cada 7 segundos \n\n");

        }
            public void Desarrollo () {

                while (true)
                {
                    Inc = false;
                    avTemIns = "";
                    avInsop = false;

                    Random aleator = new Random();

                    int cuartoInc = aleator.Next(1, 7);

                    int x = 0;

                    while (x < 6)
                    {
                        temperatureCuarto[x] = aleator.Next(15, 60);
                        if (x == (cuartoInc - 1))
                        {
                            temperatureCuarto[x] = aleator.Next(15, 122);
                        }
                        x++;
                    }
                    x = 0;

                    while (x <= 5)
                    {
                        if (temperatureCuarto[x] <= 25 && temperatureCuarto[x] >= 15)
                            estadoCuarto[x] = "normal";
                        else if (temperatureCuarto[x] > 39)
                            estadoCuarto[x] = "caliente";
                        else if (temperatureCuarto[x] >= 50)
                            estadoCuarto[x] = "insoportable";
                        else if (temperatureCuarto[x] >= 40 && temperatureCuarto[x] < 50)
                            estadoCuarto[x] = "sofocante";
                        else if (temperatureCuarto[x] < 39)
                            estadoCuarto[x] = "estable";
                        else if (temperatureCuarto[x] >= 60)
                        {
                            estadoCuarto[x] = "peligroso";
                            cuartosEncendidos = x + 1;
                            Inc = true;
                        }
                        x++;
                    }

                    if (estadoCuarto[0] == "peligroso" || estadoCuarto[2] == "peligroso" || estadoCuarto[4] == "peligroso")
                        puertaSalida = "derecha";
                    else if (estadoCuarto[1] == "peligroso" || estadoCuarto[3] == "peligroso" || estadoCuarto[5] == "peligroso")
                        puertaSalida = "izquierda";

                    Console.Write("\n¿Qué piso quieres revisar? (1-6): ");
                    int pisoElegido = Convert.ToInt32(Console.ReadLine());

                    if (pisoElegido < 1 || pisoElegido > 6)
                    {
                        Console.WriteLine("Número de piso inválido. Intente de nuevo.");
                        Console.ReadKey();
                        continue;
                    }

                    Console.Write($"\n¿Qué cuarto del piso {pisoElegido} quieres revisar? (1-6): ");
                    int cuartoElegido = Convert.ToInt32(Console.ReadLine());

                    if (cuartoElegido < 1 || cuartoElegido > 6)
                    {
                        Console.WriteLine("Número de cuarto inválido. Intente de nuevo.");
                        Console.ReadKey();
                        continue;
                    }

                    cuartoElegido--;
                    Console.WriteLine($"\nInformación del cuarto {cuartoElegido + 1}:");

                    if (temperatureCuarto[cuartoElegido] > 50 || temperatureCuarto[cuartoElegido] > 42)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        for (int i = 0; i < 3; i++)
                        {
                            Console.Beep(500, 1000);
                            System.Threading.Thread.Sleep(500);
                        }
                        Console.WriteLine($"Temperatura: {temperatureCuarto[cuartoElegido]} grados C. ¡Alerta! Temperatura muy alta.");
                        Console.WriteLine("Activando aspersores, tome las medidas contra incendio y evacue.");
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    else
                    {
                        Console.WriteLine($"Temperatura: {temperatureCuarto[cuartoElegido]} grados C.");
                    }
                    Console.WriteLine($"Estado: {estadoCuarto[cuartoElegido]}");

                    if (avInsop)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"\n{avTemIns}");
                        Console.ForegroundColor = ConsoleColor.Green;
                    }

                    Console.Write("\n\n¿Desea revisar otro piso? (Si/No): ");
                    string respuesta = Console.ReadLine().ToLower();

                    if (respuesta == "si" || respuesta == "s")
                    {
                        if (Inc != true)
                            System.Threading.Thread.Sleep(70);
                        continue;
                    }
                    else
                    {
                        break;
                    }
                }

                if (Inc == true)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\nPeligro, usar la salida de emergencia {puertaSalida}.\nEncendiendo aspersores en el cuarto: C{cuartosEncendidos}");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    int x = 0;
                    while (x < 5)
                    {
                        Console.Beep(500, 1000);
                        System.Threading.Thread.Sleep(500);
                        x++;
                    }
                }

                Console.Write("\n\nQuieres reiniciar el sistema" +
                    
                    "? (Si, No):\n");
                string reini = Console.ReadLine().ToLower();
                if (reini == "si" || reini == "s")
                {

                    grafico();
                    
                   Desarrollo();


                }

            }
         
    }   
}