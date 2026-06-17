using Maquina_Expandidora;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cafeteriafrom.Maquina_expandedora
{
    public partial class MaquinaEXpandedora : Form
    {

        Producto[] productos = new Producto[4];

        public MaquinaEXpandedora()
        {
            InitializeComponent();

            productos[0] = new Producto("Sabritas", 20.5f, 10);
            productos[1] = new Producto("Agua Ciel", 27.0f, 15);
            productos[2] = new Producto("Galletas Marinela", 15.5f, 20);
            productos[3] = new Producto("Coca Cola", 40.0f, 12);

            CargarProductos();
        }

        private void CargarProductos()
        {
            cmbProductos.Items.Clear();
            lsbProductos.Items.Clear();

            for (int i = 0; i < productos.Length; i++)
            {
                cmbProductos.Items.Add(productos[i].ObtenerNombre());

                lsbProductos.Items.Add(
                    productos[i].ObtenerNombre() +" | Precio: $" + productos[i].ObtenerPrecio() + " | Stock: " + productos[i].ObtenerInventario()
                );
            }

            if (cmbProductos.Items.Count > 0)
            {
                cmbProductos.SelectedIndex = 0;
            }
        }

        private void btonComprar_Click(object sender, EventArgs e)
        {
            if (cmbProductos.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un producto.");
                return;
            }

            int posicion = cmbProductos.SelectedIndex;
            int cantidad = Convert.ToInt32(nudCantidad.Value);

            try
            {
                float total = productos[posicion].Comprar(cantidad);

                MessageBox.Show("Compra realizada correctamente.");

                txtResultado.Text ="Producto: " + productos[posicion].ObtenerNombre() + Environment.NewLine +"Cantidad: " + cantidad +Environment.NewLine +"Total: $" + total;

                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btonAbastecer_Click(object sender, EventArgs e)
        {
            if (cmbProductos.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un producto.");
                return;
            }

            int posicion = cmbProductos.SelectedIndex;
            int cantidad = Convert.ToInt32(nudCantidad.Value);

            try
            {
                productos[posicion].Abastecer(cantidad);

                MessageBox.Show("Inventario actualizado.");

                txtResultado.Text ="Producto abastecido: " + productos[posicion].ObtenerNombre() +Environment.NewLine +"Cantidad agregada: " + cantidad;

                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btonSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
