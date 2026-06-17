namespace Cafeteriafrom.Calculadora
{
    partial class Calculadora_hola_mundo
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btonSuma = new System.Windows.Forms.Button();
            this.txtprimevalor = new System.Windows.Forms.TextBox();
            this.txtsegundovalor = new System.Windows.Forms.TextBox();
            this.lblresultado = new System.Windows.Forms.Label();
            this.btonborrar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(12, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(252, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Calculadora hola mundo";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Location = new System.Drawing.Point(26, 119);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(189, 29);
            this.label2.TabIndex = 1;
            this.label2.Text = "Capturar el 1 valor";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label3.Location = new System.Drawing.Point(26, 273);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(192, 29);
            this.label3.TabIndex = 2;
            this.label3.Text = "Capturar el 2 valor";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // btonSuma
            // 
            this.btonSuma.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btonSuma.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btonSuma.Location = new System.Drawing.Point(130, 460);
            this.btonSuma.Name = "btonSuma";
            this.btonSuma.Size = new System.Drawing.Size(143, 41);
            this.btonSuma.TabIndex = 3;
            this.btonSuma.Text = "Sumar";
            this.btonSuma.UseVisualStyleBackColor = true;
            this.btonSuma.Click += new System.EventHandler(this.btonresultado_Click);
            // 
            // txtprimevalor
            // 
            this.txtprimevalor.Location = new System.Drawing.Point(31, 182);
            this.txtprimevalor.Name = "txtprimevalor";
            this.txtprimevalor.Size = new System.Drawing.Size(184, 26);
            this.txtprimevalor.TabIndex = 7;
            // 
            // txtsegundovalor
            // 
            this.txtsegundovalor.Location = new System.Drawing.Point(31, 331);
            this.txtsegundovalor.Name = "txtsegundovalor";
            this.txtsegundovalor.Size = new System.Drawing.Size(184, 26);
            this.txtsegundovalor.TabIndex = 8;
            // 
            // lblresultado
            // 
            this.lblresultado.AutoSize = true;
            this.lblresultado.Font = new System.Drawing.Font("Impact", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblresultado.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblresultado.Location = new System.Drawing.Point(26, 387);
            this.lblresultado.Name = "lblresultado";
            this.lblresultado.Size = new System.Drawing.Size(133, 25);
            this.lblresultado.TabIndex = 9;
            this.lblresultado.Text = "El resultado es:";
            // 
            // btonborrar
            // 
            this.btonborrar.Font = new System.Drawing.Font("Impact", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btonborrar.Location = new System.Drawing.Point(331, 460);
            this.btonborrar.Name = "btonborrar";
            this.btonborrar.Size = new System.Drawing.Size(79, 41);
            this.btonborrar.TabIndex = 10;
            this.btonborrar.Text = "Borrar";
            this.btonborrar.UseVisualStyleBackColor = true;
            this.btonborrar.Click += new System.EventHandler(this.btonborrar_Click);
            // 
            // Calculadora_hola_mundo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Purple;
            this.ClientSize = new System.Drawing.Size(524, 513);
            this.Controls.Add(this.btonborrar);
            this.Controls.Add(this.lblresultado);
            this.Controls.Add(this.txtsegundovalor);
            this.Controls.Add(this.txtprimevalor);
            this.Controls.Add(this.btonSuma);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Calculadora_hola_mundo";
            this.Text = "Calculadora_hola_mundo";
            this.Load += new System.EventHandler(this.Calculadora_hola_mundo_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btonSuma;
        private System.Windows.Forms.TextBox txtprimevalor;
        private System.Windows.Forms.TextBox txtsegundovalor;
        private System.Windows.Forms.Label lblresultado;
        private System.Windows.Forms.Button btonborrar;
    }
}