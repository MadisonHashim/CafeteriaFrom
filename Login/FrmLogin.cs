using Cafeteriafrom.Cafeteria;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cafeteriafrom.Login
{
    public partial class FrmLogin : Form
    {
        private Principal principal;
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btonlogin_Click(object sender, EventArgs e)
        {
            string usuario=txtUsuario.Text.Trim();
            string password=txtPassword.Text.Trim();
            if (usuario == "pepito" && password == "pepito12")
            {
                principal = new Principal();
                principal.Show();
                this.Hide();
            }
            else
            {
                lblLeyenda.Text = "credenciales incorrectas intenta de nuevo";
                lblLeyenda.Visible = true;
                txtUsuario.Clear();
                txtPassword.Clear();
            }
        }

        private void txtUsuario_DragEnter(object sender, DragEventArgs e)
        {
            lblLeyenda.Visible=false;
        }
    }
}
