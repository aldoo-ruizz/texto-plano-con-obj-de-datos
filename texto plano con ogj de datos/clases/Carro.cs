using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace texto_plano_con_ogj_de_datos.clases
{
    /// <summary>
    /// ARD 26042026
    /// se creó la clase Carro para almacenar los datos de cada vehículo y convertirlos en texto para guardarlos en archivo.
    /// </summary>
    internal class Carro
    {
        public int Id { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public double Precio { get; set; }

        public Carro(int id, string marca, string modelo, double precio)
        {
            Id = id;
            Marca = marca;
            Modelo = modelo;
            Precio = precio;
        }

        public void Mostrar()
        {
            Console.WriteLine("ID: " + Id +
                              " | Marca: " + Marca +
                              " | Modelo: " + Modelo +
                              " | Precio: $" + Precio);
        }

        public string ObtenerTexto()
        {
            return Id + "&" + Marca + "&" + Modelo + "&" + Precio;
        }
    }
}
