using Cafeteriafrom.Calculadora;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cafeteriafrom.Cafeteria
{
    public partial class Principal : Form
    {
        public Principal()
        {
            InitializeComponent();
        }
        
        private void calculadoraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form Calculadora = Application.OpenForms["Calculadora hola mundo"];
            if (Calculadora != null)
            {
                if (Calculadora.WindowState == FormWindowState.Minimized)
                {
                    Calculadora.WindowState = FormWindowState.Normal; 
                }
            }
            else
            {
                Calculadora=new Calculadora_hola_mundo();
                Calculadora.MdiParent = this;
                Calculadora.FormClosed += (s, args) => Calculadora.Dispose();
                Calculadora.Show();
            }
        }

        private void cafeteriaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form Cafeteria = Application.OpenForms["Cafeteriafrom"];
            if (Cafeteria!=null)
            {
                if (Cafeteria.WindowState == FormWindowState.Minimized) 
                {
                    Cafeteria.WindowState = FormWindowState.Normal;
                }
            }
            else
            {
                Cafeteria = new Form1();
                Cafeteria.MdiParent=this;
                Cafeteria.FormClosed += (s, args) => Cafeteria.Dispose();
                Cafeteria.Show();

            }
        }

        
    }
}
