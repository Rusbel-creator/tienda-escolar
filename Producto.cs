using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio_4
{
    internal class Producto
    {
        private int codigo;
        private string nombre;
        private double precio;
        private int existencia;

        public Producto(int codigo, string nombre, double precio, int existencia)
        {
            this.codigo = codigo;
            this.nombre = nombre;
            this.precio = precio;
            this.existencia = existencia;
        }

        public int Codigo
        {
            get { return codigo; }
            set { if(codigo > 0) codigo = value; }
        }

        public string Nombre
        {
            get { return nombre; }
            set { if (nombre != "") nombre = value; }
        }
        
        public double Precio
        {
            get { return precio; }
            set { if (precio > 0) precio = value; }
        }

        public int Existencia
        {
            get { return existencia; }
            set { if (existencia >= 0) existencia = value; }
        }

        public void MostrarInformacion()
        {
            Console.WriteLine($"Código: {codigo} - Producto: {nombre} - Precio: ${precio} - Existencia: {existencia}");
            Console.WriteLine();
        }

        public int Vender(int unidades)
        {
            if (unidades > 0 && unidades <= existencia)
            {
                existencia -= unidades;
                Console.WriteLine($"Se vendieron {unidades} unidades del producto {nombre}");
            }
            else
            {
                Console.WriteLine("No se puede vender los articulos, no hay suficientes unidades");
            }
            return existencia;

        }

        public int Reabastecer(int unidades)
        {
            existencia += unidades;
            Console.WriteLine($"Se reabastecieron {unidades} unidades del producto {nombre}");
            return existencia;
        }

    }
}
