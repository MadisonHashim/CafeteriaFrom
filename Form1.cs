using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tipos_Bebidas;

namespace Cafeteriafrom
{
    public partial class Form1 : Form
    {
        private List<Bebidas> bebidas;

        public Form1()
        {
            InitializeComponent();

            bebidas = new List<Bebidas>();

            chkAzucar.Visible = false;
            lblCantidad.Text = "Bebidas registradas: 0";
        }

        private void rdbCaliente_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbCaliente.Checked)
            {
                lblExtra.Text = "Temperatura °C";
                chkAzucar.Visible = false;
            }
            else if (rdbFria.Checked)
            {
                lblExtra.Text = "Cantidad de hielo";
                chkAzucar.Visible = false;
            }
            else if (rdbEnergetica.Checked)
            {
                lblExtra.Text = "Cafeína mg";
                chkAzucar.Visible = true;
            }
        }

        private void rdbFria_CheckedChanged(object sender, EventArgs e)
        {
            rdbCaliente_CheckedChanged(sender, e);
        }

        private void rdbEnergetica_CheckedChanged(object sender, EventArgs e)
        {
            rdbCaliente_CheckedChanged(sender, e);
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            string nombre = cmbNombre.Text;
            string tamaño = cmbTamano.Text;
            float precio = float.Parse(txtPrecio.Text);
            int extra = int.Parse(txtExtra.Text);

            if (rdbCaliente.Checked)
            {
                bebidas.Add(
                    new Bebidas_Calientes(nombre,tamaño,precio,extra));
            }
            else if (rdbFria.Checked)
            {
                bebidas.Add(
                    new Bebidas_Frias(nombre,tamaño,precio,extra));
            }
            else if (rdbEnergetica.Checked)
            {
                bebidas.Add(
                    new Bebidas_Energeticas(nombre, tamaño,precio,extra,chkAzucar.Checked));
            }

            lsbLista.Items.Add(nombre);

            lblCantidad.Text ="Bebidas registradas: " + bebidas.Count;

            rtbDescripcion.Text =bebidas[bebidas.Count - 1].Preparar();

            lsbLista.SelectedIndex =lsbLista.Items.Count - 1;

            MessageBox.Show("Bebida agregada correctamente");

            LimpiaCajas();
        }

        private void lsbLista_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsbLista.SelectedIndex >= 0)
            {
                rtbDescripcion.Text = bebidas[lsbLista.SelectedIndex].Preparar();
            }
        }

        private void LimpiaCajas()
        {
            txtPrecio.Clear();
            txtExtra.Clear();

            chkAzucar.Checked = false;

            if (cmbNombre.Items.Count > 0)
            {
                cmbNombre.SelectedIndex = 0;
            }

            if (cmbTamano.Items.Count > 0)
            {
                cmbTamano.SelectedIndex = 0;
            }
        }
    }
}
