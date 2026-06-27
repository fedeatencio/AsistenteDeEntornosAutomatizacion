using System.Diagnostics;
using System.Linq.Expressions;

namespace AsistenteDeEntornos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool iniciando = true; // variable para tener el programa vivo hasta que el usuario decida cerrarlo

            while (iniciando)
            {    
                Console.Clear(); //Limpia la consola para que no se vea el menu anterior
                Console.WriteLine("¿Que entorno de trabajo desa inciar hoy?");
                Console.WriteLine("1. Entorno de desarrollo (Visual Studio,Github,Spotify)");
                Console.WriteLine("2. Entorno de estudio (Aula virtual,Bloc de notas,Spotify)");

                Console.WriteLine("\nIngrese el número del entorno que desea iniciar: ");
                string opcion = Console.ReadLine(); //Frena la ejecucion del programa hasta que el usuario ingrese un valor           

                Console.Clear(); //Limpia la consola para que no se vea el menu anterior
                //El try le dice al programa: "Intentá hacer todo esto, y si algo falla, no te cierres de golpe
                try
                {
                    //Utilizamos la logica condicional. Si el usuario ingreso 1, se ejecuta el bloque de codigo dentro del if
                    if (opcion == "1")
                    {
                        Console.WriteLine("Preparando entorno de desarrollo...");
                        Console.WriteLine("Iniciando Visual Studio...");
                        //Process.Start() Le indica a windows que inicie un proceso, en este caso Visual Studio.
                        //UseShellExecute = true le indica a Windows que use el shell para iniciar el proceso, lo que permite abrir aplicaciones que no son ejecutables directamente.
                        Process.Start(new ProcessStartInfo("devenv.exe") { UseShellExecute = true });
                        //new ProcessStartInfo("devenv.exe") crea un nuevo objeto ProcessStartInfo que contiene información sobre cómo iniciar el proceso.
                        //En este caso, se le pasa el nombre del ejecutable de Visual Studio (devenv.exe) como argumento.
                        Thread.Sleep(2000); // Espera 2 segundos antes de iniciar la siguiente aplicación

                        Console.WriteLine("Iniciando GitHub...");
                        Process.Start(new ProcessStartInfo("https://github.com") { UseShellExecute = true });
                        Thread.Sleep(1500);

                        Console.WriteLine("Iniciando Spotify...");
                        Process.Start(new ProcessStartInfo("spotify") { UseShellExecute = true });

                        iniciando = false; // finalizamos con exito, podemos terminar el bucle y cerrar el programa
                    }
                    else if (opcion == "2")
                    {
                        Console.WriteLine("Preparando entorno de estudio...");
                        Console.WriteLine("Iniciando Aula Virtual...");
                        Process.Start(new ProcessStartInfo("https://pregrado.mb.aulavirtual.unc.edu.ar/login/index.php") { UseShellExecute = true });
                        Thread.Sleep(2000);
                        Console.WriteLine("Iniciando Bloc de notas...");
                        Process.Start(new ProcessStartInfo("notepad") { UseShellExecute = true });
                        Thread.Sleep(1500);
                        Console.WriteLine("Iniciando Spotify...");
                        Process.Start(new ProcessStartInfo("spotify") { UseShellExecute = true });

                        iniciando = false;
                    }
                    else
                    {
                        //este bloque atrapa cualquier tecla que no este en el menu y le dice al usuario que la opcion es invalida
                        Console.WriteLine("Opción inválida. ");
                        Console.WriteLine("\n¿Desea volver a ver las opciones? (Escriba 'si' para volver o 'no' para cerrar): ");
                        string respuesta = Console.ReadLine().ToLower(); // Convertimos la respuesta a minúsculas para evitar problemas de mayúsculas/minúsculas

                        // si el usuario pone "no" o "n", cambiamos la variable iniciando a false para salir del bucle y cerrar el programa
                        if (respuesta == "no" || respuesta == "n")
                        { iniciando = false; }
                        //si pone "si", el codigo vuelve a mostrar el menu, ya que la variable iniciando sigue siendo true y el bucle while se repite
                    }

                } //El catch le dice al programa: "Si algo falla, ejecuta este bloque de codigo"
                  //ex.Message contiene el mensaje de error que se produjo, y se puede mostrar al usuario para que sepa qué salió mal.
                 catch (Exception ex)
                 { Console.WriteLine($"Ocurrió un error al iniciar el entorno: {ex.Message}");

                    Console.WriteLine("\n¿Desea volver a ver las opciones? (si/no): ");
                    string RespuestaError = Console.ReadLine().ToLower(); // Convertimos la respuesta a minúsculas para evitar problemas de mayúsculas/minúsculas

                    if (RespuestaError == "no" || RespuestaError == "n")
                    { iniciando = false; }
                }
              }// aca finaliza el while

              Console.WriteLine("\nPresione enter para finalizar automatizacion...");
              Console.ReadLine();
        }
    }
}