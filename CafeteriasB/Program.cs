namespace Tipos_Bebidas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Creación de lista basada en la superclase
            List<Bebidas> pedido = new List<Bebidas>();

            //Agregar bebidas
            pedido.Add(new Bebidas_Calientes("Café Americano", "Grande", 40.00f, 90.5f));
            pedido.Add(new Bebidas_Frias("Frappé De Oreo", "Mediano", 35.00f, 5));
            pedido.Add(new Bebidas_Calientes("Malteada De Fresa", "Chico", 25.00f, 80.0f));
            pedido.Add(new Bebidas_Frias("Frappé de Capuchino", "Grande", 40.00f, 4));
            pedido.Add(new Bebidas_Calientes("Te Negro", "Mediano", 35.00f, 89.0f));

            float total = 0;

            //Recorrer la lista
            foreach (Bebidas bebida in pedido)
            {
                Console.WriteLine(bebida.Preparar());

                //Validación de bebidas calientes
                if (bebida is Bebidas_Calientes caliente)
                {
                    if (caliente.tempetarura > 88)
                    {
                        Console.WriteLine("[!] ADVERTENCIA: ¡Cuidado, bebida muy caliente!");
                    }
                }

                total = total + bebida.precio;
            }

            //Mostrar total
            Console.WriteLine("Total a pagar: $" + total);

            Console.ReadKey();
        }
    }
    
}
