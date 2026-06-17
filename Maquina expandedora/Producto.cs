using System;
using System.Collections.Generic;
using System.Text;

namespace Maquina_Expandidora
{
    internal class Producto
    {

        // ATRIBUTOS PRIVADOS
        private string nombre;
        private float precio;
        private int inventario;

        // CONSTRUCTOR
        public Producto(string nombre, float precio, int inventario)
        {
            this.nombre = nombre;
            this.precio = precio;
            this.inventario = inventario;
        }

        // MÉTODOS GET
        public string ObtenerNombre()
        {
            return nombre;
        }

        public float ObtenerPrecio()
        {
            return precio;
        }

        public int ObtenerInventario()
        {
            return inventario;
        }

        // MÉTODO PARA COMPRAR
        public float Comprar(int cantidad)
        {
            if (cantidad <= 0)
            {
                Console.WriteLine("Cantidad inválida.");
                return 0;
            }

            if (cantidad > inventario)
            {
                Console.WriteLine("No hay suficiente inventario.");
                return 0;
            }

            inventario = inventario - cantidad;

            return precio * cantidad;
        }

        // MÉTODO PARA ABASTECER
        public void Abastecer(int cantidad)
        {
            if (cantidad > 0)
            {
                inventario += cantidad;
                Console.WriteLine("Inventario actualizado.");
            }
            else
            {
                Console.WriteLine("Cantidad inválida.");
            }
        }
    }
}
