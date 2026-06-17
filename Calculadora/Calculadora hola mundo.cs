using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cafeteriafrom.Calculadora
{
    public partial class Calculadora_hola_mundo : Form
    {
        public Calculadora_hola_mundo()
        {
            InitializeComponent();
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }
       
        private void Calculadora_hola_mundo_Load(object sender, EventArgs e)
        {

        }

        private void btonresultado_Click(object sender, EventArgs e)
        {
            try
            {
                float valor1 = float.Parse(txtprimevalor.Text.Trim());
                float valor2 = float.Parse(txtsegundovalor.Text.Trim());
                float resultado = valor1 + valor2;
                lblresultado.Text = "El resultado de la operacion es: " + resultado;
                lblresultado.Visible = true;
               
            }
            catch(Exception ex)
            {
                MessageBox.Show("Se presento el error: " + ex.Message);
            }
 
        }
     
        private void btonborrar_Click(object sender, EventArgs e)
        {
            txtprimevalor.Clear();
            txtsegundovalor.Clear();
            lblresultado.Text = "El resultado es:";

            txtprimevalor.Focus();
        }
    }
}
