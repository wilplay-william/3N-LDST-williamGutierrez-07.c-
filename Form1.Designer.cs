namespace _3N_LDST_williamGutierrez_07.c_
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
            this.BtnEncender = new System.Windows.Forms.Button();
            this.BtnApagado = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // BtnEncender
            // 
            this.BtnEncender.Location = new System.Drawing.Point(102, 167);
            this.BtnEncender.Name = "BtnEncender";
            this.BtnEncender.Size = new System.Drawing.Size(175, 112);
            this.BtnEncender.TabIndex = 0;
            this.BtnEncender.Text = "Encender";
            this.BtnEncender.UseVisualStyleBackColor = true;
            this.BtnEncender.Click += new System.EventHandler(this.BtnEncender_Click);
            // 
            // BtnApagado
            // 
            this.BtnApagado.Location = new System.Drawing.Point(363, 179);
            this.BtnApagado.Name = "BtnApagado";
            this.BtnApagado.Size = new System.Drawing.Size(177, 100);
            this.BtnApagado.TabIndex = 1;
            this.BtnApagado.Text = "apagado ";
            this.BtnApagado.UseVisualStyleBackColor = true;
            this.BtnApagado.Click += new System.EventHandler(this.BtnApagado_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.BtnApagado);
            this.Controls.Add(this.BtnEncender);
            this.Name = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button BtnEncender;
        private System.Windows.Forms.Button BtnApagado;
    }
}

