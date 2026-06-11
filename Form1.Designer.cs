namespace Cafeteriafrom
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnOk = new System.Windows.Forms.Button();
            
            this.chkAzucar = new System.Windows.Forms.CheckBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtExtra = new System.Windows.Forms.TextBox();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.cmbTamano = new System.Windows.Forms.ComboBox();
            this.cmbNombre = new System.Windows.Forms.ComboBox();
            this.lblExtra = new System.Windows.Forms.Label();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.lblTamaño = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.rdbEnergetica = new System.Windows.Forms.RadioButton();
            this.rdbFria = new System.Windows.Forms.RadioButton();
            this.rdbCaliente = new System.Windows.Forms.RadioButton();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.rt = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.lsbLista = new System.Windows.Forms.ListBox();
            this.rtbDescripcion = new System.Windows.Forms.RichTextBox();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.LightSkyBlue;
            this.groupBox3.Controls.Add(this.btnOk);
            this.groupBox3.Controls.Add(this.chkAzucar);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.txtExtra);
            this.groupBox3.Controls.Add(this.txtPrecio);
            this.groupBox3.Controls.Add(this.cmbTamano);
            this.groupBox3.Controls.Add(this.cmbNombre);
            this.groupBox3.Controls.Add(this.lblExtra);
            this.groupBox3.Controls.Add(this.lblPrecio);
            this.groupBox3.Controls.Add(this.lblTamaño);
            this.groupBox3.Controls.Add(this.lblNombre);
            this.groupBox3.Controls.Add(this.rdbEnergetica);
            this.groupBox3.Controls.Add(this.rdbFria);
            this.groupBox3.Controls.Add(this.rdbCaliente);
            this.groupBox3.Location = new System.Drawing.Point(12, 12);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(549, 573);
            this.groupBox3.TabIndex = 0;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Preparacion de Bebidas";
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(211, 519);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(129, 34);
            this.btnOk.TabIndex = 13;
            this.btnOk.Text = "Agregar";
            this.btnOk.UseVisualStyleBackColor = true;
          
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // chkAzucar
            // 
            this.chkAzucar.AutoSize = true;
            this.chkAzucar.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkAzucar.Location = new System.Drawing.Point(11, 465);
            this.chkAzucar.Name = "chkAzucar";
            this.chkAzucar.Size = new System.Drawing.Size(233, 24);
            this.chkAzucar.TabIndex = 12;
            this.chkAzucar.Text = "Si contiene azucar";
            this.chkAzucar.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Impact", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(6, 425);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(142, 25);
            this.label9.TabIndex = 11;
            this.label9.Text = "Contiene Azucar";
            // 
            // txtExtra
            // 
            this.txtExtra.Location = new System.Drawing.Point(11, 380);
            this.txtExtra.Name = "txtExtra";
            this.txtExtra.Size = new System.Drawing.Size(121, 30);
            this.txtExtra.TabIndex = 10;
            // 
            // txtPrecio
            // 
            this.txtPrecio.Location = new System.Drawing.Point(11, 304);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(121, 30);
            this.txtPrecio.TabIndex = 9;
            // 
            // cmbTamano
            // 
            this.cmbTamano.FormattingEnabled = true;
            this.cmbTamano.Items.AddRange(new object[] {
            "Chico",
            "Mediano",
            "Grande"});
            this.cmbTamano.Location = new System.Drawing.Point(11, 225);
            this.cmbTamano.Name = "cmbTamano";
            this.cmbTamano.Size = new System.Drawing.Size(121, 33);
            this.cmbTamano.TabIndex = 8;
            // 
            // cmbNombre
            // 
            this.cmbNombre.FormattingEnabled = true;
            this.cmbNombre.Location = new System.Drawing.Point(11, 146);
            this.cmbNombre.Name = "cmbNombre";
            this.cmbNombre.Size = new System.Drawing.Size(121, 33);
            this.cmbNombre.TabIndex = 7;
            // 
            // lblExtra
            // 
            this.lblExtra.AutoSize = true;
            this.lblExtra.Font = new System.Drawing.Font("Impact", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExtra.Location = new System.Drawing.Point(6, 352);
            this.lblExtra.Name = "lblExtra";
            this.lblExtra.Size = new System.Drawing.Size(52, 25);
            this.lblExtra.TabIndex = 6;
            this.lblExtra.Text = "Extra";
            // 
            // lblPrecio
            // 
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Font = new System.Drawing.Font("Impact", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecio.Location = new System.Drawing.Point(6, 276);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(64, 25);
            this.lblPrecio.TabIndex = 5;
            this.lblPrecio.Text = "Precio";
            // 
            // lblTamaño
            // 
            this.lblTamaño.AutoSize = true;
            this.lblTamaño.Font = new System.Drawing.Font("Impact", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTamaño.Location = new System.Drawing.Point(6, 197);
            this.lblTamaño.Name = "lblTamaño";
            this.lblTamaño.Size = new System.Drawing.Size(75, 25);
            this.lblTamaño.TabIndex = 4;
            this.lblTamaño.Text = "Tamaño";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Impact", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombre.Location = new System.Drawing.Point(6, 118);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(177, 25);
            this.lblNombre.TabIndex = 3;
            this.lblNombre.Text = "Nombre de la bebida";
            // 
            // rdbEnergetica
            // 
            this.rdbEnergetica.AutoSize = true;
            this.rdbEnergetica.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbEnergetica.Location = new System.Drawing.Point(384, 63);
            this.rdbEnergetica.Name = "rdbEnergetica";
            this.rdbEnergetica.Size = new System.Drawing.Size(144, 24);
            this.rdbEnergetica.TabIndex = 2;
            this.rdbEnergetica.TabStop = true;
            this.rdbEnergetica.Text = "Energetica";
            this.rdbEnergetica.UseVisualStyleBackColor = true;
            this.rdbEnergetica.CheckedChanged += new System.EventHandler(this.rdbEnergetica_CheckedChanged);
            // 
            // rdbFria
            // 
            this.rdbFria.AutoSize = true;
            this.rdbFria.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbFria.Location = new System.Drawing.Point(188, 63);
            this.rdbFria.Name = "rdbFria";
            this.rdbFria.Size = new System.Drawing.Size(78, 24);
            this.rdbFria.TabIndex = 1;
            this.rdbFria.TabStop = true;
            this.rdbFria.Text = "Fria";
            this.rdbFria.UseVisualStyleBackColor = true;
            this.rdbFria.CheckedChanged += new System.EventHandler(this.rdbFria_CheckedChanged);
            // 
            // rdbCaliente
            // 
            this.rdbCaliente.AutoSize = true;
            this.rdbCaliente.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbCaliente.Location = new System.Drawing.Point(6, 63);
            this.rdbCaliente.Name = "rdbCaliente";
            this.rdbCaliente.Size = new System.Drawing.Size(122, 24);
            this.rdbCaliente.TabIndex = 0;
            this.rdbCaliente.TabStop = true;
            this.rdbCaliente.Text = "Caliente";
            this.rdbCaliente.UseVisualStyleBackColor = true;
            this.rdbCaliente.CheckedChanged += new System.EventHandler(this.rdbCaliente_CheckedChanged);
            // 
            // groupBox4
            // 
            this.groupBox4.BackColor = System.Drawing.Color.LightSkyBlue;
            this.groupBox4.Controls.Add(this.rtbDescripcion);
            this.groupBox4.Controls.Add(this.lblCantidad);
            this.groupBox4.Controls.Add(this.rt);
            this.groupBox4.Controls.Add(this.label10);
            this.groupBox4.Controls.Add(this.lsbLista);
            this.groupBox4.Location = new System.Drawing.Point(581, 12);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(501, 573);
            this.groupBox4.TabIndex = 1;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Lista de Bebidas";
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Font = new System.Drawing.Font("Impact", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantidad.Location = new System.Drawing.Point(6, 504);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(172, 25);
            this.lblCantidad.TabIndex = 3;
            this.lblCantidad.Text = "Cantidad registrada";
            // 
            // rt
            // 
            this.rt.AutoSize = true;
            this.rt.Font = new System.Drawing.Font("Impact", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rt.Location = new System.Drawing.Point(6, 368);
            this.rt.Name = "rt";
            this.rt.Size = new System.Drawing.Size(175, 25);
            this.rt.TabIndex = 2;
            this.rt.Text = "Mostrar descripcion";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Impact", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(6, 325);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(224, 25);
            this.label10.TabIndex = 1;
            this.label10.Text = "Descripcion / Preparacion";
            // 
            // lsbLista
            // 
            this.lsbLista.FormattingEnabled = true;
            this.lsbLista.ItemHeight = 25;
            this.lsbLista.Location = new System.Drawing.Point(6, 29);
            this.lsbLista.Name = "lsbLista";
            this.lsbLista.Size = new System.Drawing.Size(489, 279);
            this.lsbLista.TabIndex = 0;
            this.lsbLista.SelectedIndexChanged += new System.EventHandler(this.lsbLista_SelectedIndexChanged);
            // 
            // rtbDescripcion
            // 
            this.rtbDescripcion.Location = new System.Drawing.Point(11, 396);
            this.rtbDescripcion.Name = "rtbDescripcion";
            this.rtbDescripcion.Size = new System.Drawing.Size(487, 96);
            this.rtbDescripcion.TabIndex = 4;
            this.rtbDescripcion.Text = "";
          
            // 
            // Form1
            // 
            this.BackColor = System.Drawing.SystemColors.HotTrack;
            this.ClientSize = new System.Drawing.Size(1096, 600);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Name = "Form1";
            this.Text = "Cafeteria";
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton txtFria;
        private System.Windows.Forms.RadioButton txtCaliente;
        private System.Windows.Forms.TextBox txtAgregar;
       
        private System.Windows.Forms.ComboBox cmbTamaño;
        
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.RadioButton rdbEnergetica;
        private System.Windows.Forms.RadioButton rdbFria;
        private System.Windows.Forms.RadioButton rdbCaliente;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label lblExtra;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.Label lblTamaño;
        private System.Windows.Forms.CheckBox chkAzucar;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtExtra;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.ComboBox cmbTamano;
        private System.Windows.Forms.ComboBox cmbNombre;

        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ListBox lsbLista;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.Label rt;
        private System.Windows.Forms.RichTextBox rtbDescripcion;
    }
}

