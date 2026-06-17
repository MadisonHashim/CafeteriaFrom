using Cafeteriafrom.Cafeteria;
using Cafeteriafrom.Calculadora;
using Cafeteriafrom.Login;
using Cafeteriafrom.Maquina_expandedora;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cafeteriafrom
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MaquinaEXpandedora());
        }
    }
}
