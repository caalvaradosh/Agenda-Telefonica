using System;
using System.IO;

namespace AgendaTelefonica
{
    /// <summary>Interfaz de consola: menú y captura de datos.</summary>
    public class Menu
    {
        private readonly Agenda _agenda = new Agenda();

        public void Ejecutar()
        {
            bool continuar = true;
            while (continuar)
            {
                MostrarMenu();
                string opcion = Leer("Seleccione una opción: ");
                if (opcion == null) break; // fin de entrada

                switch (opcion.Trim())
                {
                    case "1": Registrar(); break;
                    case "2": Visualizar(); break;
                    case "3": Consultar(); break;
                    case "4": MostrarReporte(); break;
                    case "5":
                        Console.WriteLine("\nGracias por usar la agenda. ¡Hasta pronto!");
                        continuar = false;
                        break;
                    default:
                        Console.WriteLine("\n[Error] Opción no válida. Elija un número del 1 al 5.");
                        break;
                }
            }
        }

        private static void MostrarMenu()
        {
            Console.WriteLine("\n========== AGENDA TELEFÓNICA ==========");
            Console.WriteLine("1. Registrar contacto");
            Console.WriteLine("2. Visualizar contactos");
            Console.WriteLine("3. Consultar por un criterio");
            Console.WriteLine("4. Reporte de resumen");
            Console.WriteLine("5. Salir");
            Console.WriteLine("=======================================");
        }

        private static string Leer(string mensaje)
        {
            Console.Write(mensaje);
            return Console.ReadLine();
        }

        /// <summary>
        /// Repite la pregunta hasta que el valor sea válido. La función
        /// 'convertir' puede lanzar excepciones que se capturan aquí.
        /// </summary>
        private static T Pedir<T>(string mensaje, Func<string, T> convertir)
        {
            while (true)
            {
                string entrada = Leer(mensaje);
                if (entrada == null) throw new EndOfStreamException("Fin de la entrada.");
                try
                {
                    return convertir(entrada);
                }
                catch (Exception ex) when (ex is ArgumentException || ex is FormatException)
                {
                    Console.WriteLine($"  [Error] {ex.Message}");
                }
            }
        }

        private void Registrar()
        {
            Console.WriteLine("\n--- Registrar contacto ---");
            if (_agenda.EstaLlena)
            {
                Console.WriteLine("[Error] La agenda está llena.");
                return;
            }

            try
            {
                string nombres = Pedir("Nombres: ", Validador.ValidarNombres);
                string telefono = Pedir("Teléfono (10 dígitos): ", t =>
                {
                    string valido = Validador.ValidarTelefono(t);
                    if (_agenda.ExisteTelefono(valido))
                        throw new ArgumentException("Ya existe un contacto con ese número telefónico.");
                    return valido;
                });
                string correo = Pedir("Correo: ", Validador.ValidarCorreo);
                char categoria = Pedir("Categoría (F=familia, T=trabajo, O=otro): ",
                    s => Validador.ValidarCategoria(Validador.ConvertirACaracter(s)));
                int edad = Pedir("Edad: ",
                    s => Validador.ValidarEdad(Validador.ConvertirAEntero(s)));
                bool favorito = Pedir("¿Es favorito? (S/N): ", Validador.ConvertirSiNo);

                _agenda.Registrar(new Contacto(nombres, telefono, correo, categoria, edad, favorito));
                Console.WriteLine("Contacto registrado correctamente.");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"[Error] {ex.Message}");
            }
            catch (EndOfStreamException)
            {
                Console.WriteLine("\nEntrada finalizada.");
            }
        }

        private static void Encabezado()
        {
            Console.WriteLine($"{"Nombres",-24} {"Teléfono",-11} {"Correo",-26} {"Categ.",-8} {"Edad",3}  Fav.");
            Console.WriteLine(new string('-', 80));
        }

        private static void Listar(Contacto[] lista)
        {
            if (lista.Length == 0)
            {
                Console.WriteLine("No se encontraron contactos.");
                return;
            }
            Encabezado();
            for (int i = 0; i < lista.Length; i++)
                Console.WriteLine(lista[i]);
            Console.WriteLine($"Total: {lista.Length} contacto(s).");
        }

        private void Visualizar()
        {
            Console.WriteLine("\n--- Contactos registrados ---");
            Contacto[] todos = new Contacto[_agenda.Cantidad];
            for (int i = 0; i < _agenda.Cantidad; i++)
                todos[i] = _agenda.Obtener(i);
            Listar(todos);
        }

        private void Consultar()
        {
            Console.WriteLine("\n--- Consultar contactos ---");
            Console.WriteLine("a) Por nombre   b) Por categoría   c) Solo favoritos");
            string criterio = Leer("Criterio: ");
            if (criterio == null) return;

            try
            {
                switch (criterio.Trim().ToLowerInvariant())
                {
                    case "a":
                        string texto = Pedir("Texto a buscar en el nombre: ", t =>
                        {
                            if (string.IsNullOrWhiteSpace(t))
                                throw new ArgumentException("Ingrese al menos un carácter para buscar.");
                            return t;
                        });
                        Listar(_agenda.BuscarPorNombre(texto));
                        break;
                    case "b":
                        char cat = Pedir("Categoría (F/T/O): ",
                            s => Validador.ValidarCategoria(Validador.ConvertirACaracter(s)));
                        Listar(_agenda.BuscarPorCategoria(cat));
                        break;
                    case "c":
                        Listar(_agenda.BuscarFavoritos());
                        break;
                    default:
                        Console.WriteLine("[Error] Criterio no válido. Elija a, b o c.");
                        break;
                }
            }
            catch (EndOfStreamException)
            {
                Console.WriteLine("\nEntrada finalizada.");
            }
        }

        private void MostrarReporte()
        {
            Console.WriteLine("\n--- Reporte de resumen ---");
            int[,] matriz = _agenda.GenerarMatrizResumen();

            Console.WriteLine($"{"Categoría",-12} {"Favoritos",10} {"No favoritos",13} {"Total",7}");
            Console.WriteLine(new string('-', 45));

            int totalFav = 0, totalNoFav = 0;
            for (int fila = 0; fila < matriz.GetLength(0); fila++)
            {
                int fav = matriz[fila, 1];
                int noFav = matriz[fila, 0];
                totalFav += fav;
                totalNoFav += noFav;
                Console.WriteLine($"{Agenda.NombresCategoria[fila],-12} {fav,10} {noFav,13} {fav + noFav,7}");
            }
            Console.WriteLine(new string('-', 45));
            Console.WriteLine($"{"TOTAL",-12} {totalFav,10} {totalNoFav,13} {totalFav + totalNoFav,7}");
            Console.WriteLine($"Edad promedio de los contactos: {_agenda.EdadPromedio():F2} años");
        }
    }
}
