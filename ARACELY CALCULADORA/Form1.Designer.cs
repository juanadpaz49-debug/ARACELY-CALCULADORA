namespace ARACELY_CALCULADORA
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
            this.textusuario = new System.Windows.Forms.TextBox();
            this.textconclave = new System.Windows.Forms.MaskedTextBox();
            this.ingresar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textusuario
            // 
            this.textusuario.Location = new System.Drawing.Point(0, 26);
            this.textusuario.Name = "textusuario";
            this.textusuario.Size = new System.Drawing.Size(100, 20);
            this.textusuario.TabIndex = 0;
            // 
            // textconclave
            // 
            this.textconclave.Location = new System.Drawing.Point(0, 62);
            this.textconclave.Name = "textconclave";
            this.textconclave.Size = new System.Drawing.Size(100, 20);
            this.textconclave.TabIndex = 1;
            // 
            // ingresar
            // 
            this.ingresar.Location = new System.Drawing.Point(164, 23);
            this.ingresar.Name = "ingresar";
            this.ingresar.Size = new System.Drawing.Size(75, 23);
            this.ingresar.TabIndex = 2;
            this.ingresar.Text = "button1";
            this.ingresar.UseVisualStyleBackColor = true;
            this.ingresar.Click += new System.EventHandler(this.ingresar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ingresar);
            this.Controls.Add(this.textconclave);
            this.Controls.Add(this.textusuario);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textusuario;
        private System.Windows.Forms.MaskedTextBox textconclave;
        private System.Windows.Forms.Button ingresar;
    }
}

