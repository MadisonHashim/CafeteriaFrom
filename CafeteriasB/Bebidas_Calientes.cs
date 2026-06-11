using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Tipos_Bebidas
{
    internal class Bebidas_Calientes:Bebidas
    {
        //atributos
        private float Temperatura;

        //propiedades
        public float tempetarura
        {
            get { return Temperatura; }
            set { Temperatura = value; }
        }

        public Bebidas_Calientes(string _nombre, string _tamaño, float _precio, float _temperatura) : base(_nombre, _tamaño, _precio)
        {
            Temperatura = _temperatura;
        }

        public override string Preparar()
        {
            return "Preparando un : " + Nombre + " de  tamaño : " + Tamaño + " con temperatura " + Temperatura;
        }
    }
}
