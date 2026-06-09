namespace GesProDiseño.Forms.Generales.Controles
{
    partial class CuPreliminarCorreo
    {
        /// <summary> 
        /// Variable del diseñador requerida.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén utilizando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben eliminar; false en caso contrario, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar 
        /// el contenido del método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.LbCorreo = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.panel16 = new System.Windows.Forms.Panel();
            this.WbCorreo = new System.Windows.Forms.WebBrowser();
            this.panel17 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panel16.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Silver;
            this.panel1.Controls.Add(this.LbCorreo);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.panel16);
            this.panel1.Controls.Add(this.panel17);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 524);
            this.panel1.TabIndex = 0;
            // 
            // LbCorreo
            // 
            this.LbCorreo.BackColor = System.Drawing.Color.SteelBlue;
            this.LbCorreo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbCorreo.ForeColor = System.Drawing.Color.White;
            this.LbCorreo.Location = new System.Drawing.Point(5, 0);
            this.LbCorreo.Name = "LbCorreo";
            this.LbCorreo.Size = new System.Drawing.Size(338, 23);
            this.LbCorreo.TabIndex = 30;
            this.LbCorreo.Text = "Correo Preliminar";
            this.LbCorreo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.Black;
            this.label10.Location = new System.Drawing.Point(8, 3);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(338, 23);
            this.label10.TabIndex = 29;
            this.label10.Text = "label10";
            // 
            // panel16
            // 
            this.panel16.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel16.AutoScroll = true;
            this.panel16.BackColor = System.Drawing.Color.White;
            this.panel16.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.panel16.Controls.Add(this.WbCorreo);
            this.panel16.Location = new System.Drawing.Point(9, 20);
            this.panel16.Name = "panel16";
            this.panel16.Size = new System.Drawing.Size(772, 491);
            this.panel16.TabIndex = 9;
            // 
            // WbCorreo
            // 
            this.WbCorreo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.WbCorreo.Location = new System.Drawing.Point(0, 0);
            this.WbCorreo.MinimumSize = new System.Drawing.Size(20, 20);
            this.WbCorreo.Name = "WbCorreo";
            this.WbCorreo.Size = new System.Drawing.Size(772, 491);
            this.WbCorreo.TabIndex = 0;
            // 
            // panel17
            // 
            this.panel17.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel17.BackColor = System.Drawing.Color.Black;
            this.panel17.Location = new System.Drawing.Point(15, 26);
            this.panel17.Name = "panel17";
            this.panel17.Size = new System.Drawing.Size(772, 491);
            this.panel17.TabIndex = 8;
            // 
            // CuPreliminarCorreo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Name = "CuPreliminarCorreo";
            this.Size = new System.Drawing.Size(800, 524);
            this.panel1.ResumeLayout(false);
            this.panel16.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel16;
        private System.Windows.Forms.Label LbCorreo;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Panel panel17;
        private System.Windows.Forms.WebBrowser WbCorreo;
    }
}
