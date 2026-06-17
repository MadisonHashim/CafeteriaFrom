namespace Cafeteriafrom.Maquina_expandedora
{
    partial class MaquinaEXpandedora
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.gbacciones = new System.Windows.Forms.GroupBox();
            this.lblProducto = new System.Windows.Forms.Label();
            this.cmbProductos = new System.Windows.Forms.ComboBox();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.nudCantidad = new System.Windows.Forms.NumericUpDown();
            this.btonComprar = new System.Windows.Forms.Button();
            this.btonAbastecer = new System.Windows.Forms.Button();
            this.btonSalir = new System.Windows.Forms.Button();
            this.lblResultado = new System.Windows.Forms.Label();
            this.txtResultado = new System.Windows.Forms.TextBox();
            this.lsbProductos = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gbacciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).BeginInit();
            this.SuspendLayout();
            // 
            // gbacciones
            // 
            this.gbacciones.BackColor = System.Drawing.Color.Turquoise;
            this.gbacciones.Controls.Add(this.btonSalir);
            this.gbacciones.Controls.Add(this.btonAbastecer);
            this.gbacciones.Controls.Add(this.btonComprar);
            this.gbacciones.Controls.Add(this.nudCantidad);
            this.gbacciones.Controls.Add(this.lblCantidad);
            this.gbacciones.Controls.Add(this.cmbProductos);
            this.gbacciones.Controls.Add(this.lblProducto);
            this.gbacciones.Font = new System.Drawing.Font("Impact", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbacciones.Location = new System.Drawing.Point(12, 12);
            this.gbacciones.Name = "gbacciones";
            this.gbacciones.Size = new System.Drawing.Size(507, 436);
            this.gbacciones.TabIndex = 1;
            this.gbacciones.TabStop = false;
            this.gbacciones.Text = "Maquina Expandedora";
            // 
            // lblProducto
            // 
            this.lblProducto.AutoSize = true;
            this.lblProducto.Font = new System.Drawing.Font("Impact", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProducto.Location = new System.Drawing.Point(6, 79);
            this.lblProducto.Name = "lblProducto";
            this.lblProducto.Size = new System.Drawing.Size(85, 25);
            this.lblProducto.TabIndex = 0;
            this.lblProducto.Text = "Producto";
            // 
            // cmbProductos
            // 
            this.cmbProductos.Font = new System.Drawing.Font("Microsoft YaHei UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbProductos.FormattingEnabled = true;
            this.cmbProductos.Location = new System.Drawing.Point(11, 107);
            this.cmbProductos.Name = "cmbProductos";
            this.cmbProductos.Size = new System.Drawing.Size(319, 54);
            this.cmbProductos.TabIndex = 1;
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Font = new System.Drawing.Font("Impact", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantidad.Location = new System.Drawing.Point(7, 195);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(84, 25);
            this.lblCantidad.TabIndex = 2;
            this.lblCantidad.Text = "Cantidad";
            // 
            // nudCantidad
            // 
            this.nudCantidad.Location = new System.Drawing.Point(11, 238);
            this.nudCantidad.Name = "nudCantidad";
            this.nudCantidad.Size = new System.Drawing.Size(168, 51);
            this.nudCantidad.TabIndex = 3;
            // 
            // btonComprar
            // 
            this.btonComprar.Font = new System.Drawing.Font("Impact", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btonComprar.Location = new System.Drawing.Point(12, 355);
            this.btonComprar.Name = "btonComprar";
            this.btonComprar.Size = new System.Drawing.Size(156, 54);
            this.btonComprar.TabIndex = 4;
            this.btonComprar.Text = "Comprar";
            this.btonComprar.UseVisualStyleBackColor = true;
            this.btonComprar.Click += new System.EventHandler(this.btonComprar_Click);
            // 
            // btonAbastecer
            // 
            this.btonAbastecer.Font = new System.Drawing.Font("Impact", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btonAbastecer.Location = new System.Drawing.Point(174, 355);
            this.btonAbastecer.Name = "btonAbastecer";
            this.btonAbastecer.Size = new System.Drawing.Size(156, 54);
            this.btonAbastecer.TabIndex = 5;
            this.btonAbastecer.Text = "Abastecer";
            this.btonAbastecer.UseVisualStyleBackColor = true;
            this.btonAbastecer.Click += new System.EventHandler(this.btonAbastecer_Click);
            // 
            // btonSalir
            // 
            this.btonSalir.Font = new System.Drawing.Font("Impact", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btonSalir.Location = new System.Drawing.Point(336, 355);
            this.btonSalir.Name = "btonSalir";
            this.btonSalir.Size = new System.Drawing.Size(156, 54);
            this.btonSalir.TabIndex = 6;
            this.btonSalir.Text = "Salir";
            this.btonSalir.UseVisualStyleBackColor = true;
            this.btonSalir.Click += new System.EventHandler(this.btonSalir_Click);
            // 
            // lblResultado
            // 
            this.lblResultado.AutoSize = true;
            this.lblResultado.Font = new System.Drawing.Font("Impact", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultado.Location = new System.Drawing.Point(525, 267);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(183, 25);
            this.lblResultado.TabIndex = 0;
            this.lblResultado.Text = "Resultado de compra";
            // 
            // txtResultado
            // 
            this.txtResultado.Location = new System.Drawing.Point(525, 295);
            this.txtResultado.Multiline = true;
            this.txtResultado.Name = "txtResultado";
            this.txtResultado.ReadOnly = true;
            this.txtResultado.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResultado.Size = new System.Drawing.Size(607, 153);
            this.txtResultado.TabIndex = 3;
            // 
            // lsbProductos
            // 
            this.lsbProductos.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lsbProductos.FormattingEnabled = true;
            this.lsbProductos.ItemHeight = 31;
            this.lsbProductos.Location = new System.Drawing.Point(530, 40);
            this.lsbProductos.Name = "lsbProductos";
            this.lsbProductos.Size = new System.Drawing.Size(605, 221);
            this.lsbProductos.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Impact", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(525, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(175, 25);
            this.label1.TabIndex = 5;
            this.label1.Text = "Vitrina de productos";
            // 
            // MaquinaEXpandedora
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MediumOrchid;
            this.ClientSize = new System.Drawing.Size(1144, 466);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lsbProductos);
            this.Controls.Add(this.txtResultado);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.gbacciones);
            this.Name = "MaquinaEXpandedora";
            this.Text = "MaquinaEXpandedora";
            this.gbacciones.ResumeLayout(false);
            this.gbacciones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.GroupBox gbacciones;
        private System.Windows.Forms.ComboBox cmbProductos;
        private System.Windows.Forms.Label lblProducto;
        private System.Windows.Forms.Button btonAbastecer;
        private System.Windows.Forms.Button btonComprar;
        private System.Windows.Forms.NumericUpDown nudCantidad;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.Button btonSalir;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.TextBox txtResultado;
        private System.Windows.Forms.ListBox lsbProductos;
        private System.Windows.Forms.Label label1;
    }
}