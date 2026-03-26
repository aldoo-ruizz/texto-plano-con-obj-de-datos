using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using texto_plano_con_ogj_de_datos.clases;

namespace texto_plano_con_obj_de_datos
{
    internal class Program
    {
        /// <summary>
        /// ARD 26032026 
        /// Se creó la clase principal para manejar una lista de carros, permitir agregar, eliminar registros y guardar la información en un archivo de texto mediante un menú
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            List<Carro> carros = new List<Carro>();

            int opcion;

            do
            {
                Console.WriteLine("\n=== SISTEMA DE CARROS ===");
                Console.WriteLine("1. Dar de alta un registro");
                Console.WriteLine("2. Mostrar total de registros");
                Console.WriteLine("3. Eliminar un registro");
                Console.WriteLine("4. Actualizar archivo de texto");
                Console.WriteLine("5. Salir");

                try
                {
                    opcion = int.Parse(Console.ReadLine());
                }
                catch
                {
                    Console.WriteLine("Ingrese un numero valido.");
                    opcion = 0;
                }

                switch (opcion)
                {
                    case 1:
                        AgregarCarro(carros);
                        break;

                    case 2:
                        Console.WriteLine("Total de registros: " + carros.Count);

                        foreach (Carro c in carros)
                        {
                            c.Mostrar();
                        }
                        break;

                    case 3:
                        EliminarCarro(carros);
                        break;

                    case 4:
                        GuardarArchivo(carros);
                        break;
                }

            } while (opcion != 5);
        }

        static void AgregarCarro(List<Carro> lista)
        {
            try
            {
                int id = lista.Count + 1;

                Console.Write("Marca: ");
                string marca = Console.ReadLine();

                Console.Write("Modelo: ");
                string modelo = Console.ReadLine();

                Console.Write("Precio: ");
                double precio = double.Parse(Console.ReadLine());

                lista.Add(new Carro(id, marca, modelo, precio));

                Console.WriteLine("Carro agregado.");
            }
            catch
            {
                Console.WriteLine("Error al agregar.");
            }
        }

        static void EliminarCarro(List<Carro> lista)
        {
            try
            {
                Console.Write("ID a eliminar: ");
                int id = int.Parse(Console.ReadLine());

                Carro encontrado = null;

                foreach (Carro c in lista)
                {
                    if (c.Id == id)
                    {
                        encontrado = c;
                    }
                }

                if (encontrado != null)
                {
                    lista.Remove(encontrado);
                    Console.WriteLine("Eliminado.");
                }
                else
                {
                    Console.WriteLine("No encontrado.");
                }
            }
            catch
            {
                Console.WriteLine("Error al eliminar.");
            }
        }

        static void GuardarArchivo(List<Carro> lista)
        {
            try
            {
                string ruta = "carros.txt";

                File.WriteAllText(ruta, "");

                foreach (Carro c in lista)
                {
                    string linea = c.Id + "&" + c.Marca + "&" + c.Modelo + "&" + c.Precio;

                    string[] datos = linea.Split('&');

                    string texto = datos[0] + " - " + datos[1] + " - " + datos[2] + " - $" + datos[3];

                    File.AppendAllText(ruta, texto + "\n");

                    Console.WriteLine("Guardado: " + texto);
                }

                Console.WriteLine("\nArchivo actualizado.");
            }
            catch
            {
                Console.WriteLine("Error al guardar.");
            }
        }
    }
    }

