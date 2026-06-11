using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tipos_Bebidas;

namespace Cafeteriafrom
{
    internal class Bebidas_Energeticas:Bebidas
    {
       
            // atributos
            private int Cafeina;
            private bool ContieneAzucar;

            // propiedades
            public int cafeina
            {
                get { return Cafeina; }
                set { Cafeina = value; }
            }

            public bool contieneAzucar
            {
                get { return ContieneAzucar; }
                set { ContieneAzucar = value; }
            }

            // constructor
            public Bebidas_Energeticas(string _nombre, string _tamaño, float _precio,int _cafeina, bool _contieneAzucar): base(_nombre, _tamaño, _precio)
            {
                Cafeina = _cafeina;
                ContieneAzucar = _contieneAzucar;
            }

            // método sobrescrito (Polimorfismo)
            public override string Preparar()
            {
                string azucar;

                if (ContieneAzucar)
                {
                    azucar = "con azúcar";
                }
                else
                {
                    azucar = "sin azúcar";
                }

                return "Estamos preparando una bebida energética : "+ Nombre+ " tamaño : "+ Tamaño+ " con "+ Cafeina+ " mg de cafeína y "+ azucar;
            }

            public string Listar()
            {
                return "Un/a " + Nombre + " Energética";
            }
        
    }
}

