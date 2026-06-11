using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Tipos_Bebidas
{
    internal class Bebidas_Frias:Bebidas
    {
        //atributos
        private int CantidadHielo;

        //propiedades
        public int cantidadHielo
        {
            get { return CantidadHielo; }
            set { CantidadHielo = value; }
        }

        public Bebidas_Frias(string _nombre, string _tamaño, float _precio, int _cantidadHielo) : base(_nombre, _tamaño, _precio)
        {
            CantidadHielo = _cantidadHielo;
        }

        public override string Preparar()
        {
            return "Estamos preparando un : " + Nombre + " Helado (Con " + CantidadHielo + " cubos de hielo) tamaño : " + Tamaño;
        }
    }
}
