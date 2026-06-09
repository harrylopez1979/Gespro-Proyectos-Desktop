namespace GesProDiseño.Forms.Personal.Controles
{
    partial class CUCorreoUsuario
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
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.LbIdCorreo = new System.Windows.Forms.Label();
            this.CbNombre = new System.Windows.Forms.ComboBox();
            this.CbCargo = new System.Windows.Forms.ComboBox();
            this.CbProceso = new System.Windows.Forms.ComboBox();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.TsBtCrear = new System.Windows.Forms.ToolStripButton();
            this.TsBtActualizar = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.panel4 = new System.Windows.Forms.Panel();
            this.PbFotoEmpleado = new System.Windows.Forms.PictureBox();
            this.TxtEmail = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.shapeContainer1 = new Microsoft.VisualBasic.PowerPacks.ShapeContainer();
            this.lineShape1 = new Microsoft.VisualBasic.PowerPacks.LineShape();
            this.panel2 = new System.Windows.Forms.Panel();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.TxtUsuario = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.TxtContraseña = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.TxtRepetirContrasea = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.TsBtLImpiar = new System.Windows.Forms.ToolStripButton();
            this.LbIdLogin = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PbFotoEmpleado)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Silver;
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 524);
            this.panel1.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel3.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panel3.Controls.Add(this.LbIdLogin);
            this.panel3.Controls.Add(this.TxtRepetirContrasea);
            this.panel3.Controls.Add(this.label8);
            this.panel3.Controls.Add(this.TxtContraseña);
            this.panel3.Controls.Add(this.label7);
            this.panel3.Controls.Add(this.TxtUsuario);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.LbIdCorreo);
            this.panel3.Controls.Add(this.CbNombre);
            this.panel3.Controls.Add(this.CbCargo);
            this.panel3.Controls.Add(this.CbProceso);
            this.panel3.Controls.Add(this.toolStrip1);
            this.panel3.Controls.Add(this.panel4);
            this.panel3.Controls.Add(this.TxtEmail);
            this.panel3.Controls.Add(this.label5);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.panel5);
            this.panel3.Controls.Add(this.shapeContainer1);
            this.panel3.Location = new System.Drawing.Point(6, 12);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(780, 496);
            this.panel3.TabIndex = 3;
            // 
            // LbIdCorreo
            // 
            this.LbIdCorreo.AutoSize = true;
            this.LbIdCorreo.Location = new System.Drawing.Point(15, 190);
            this.LbIdCorreo.Name = "LbIdCorreo";
            this.LbIdCorreo.Size = new System.Drawing.Size(13, 13);
            this.LbIdCorreo.TabIndex = 33;
            this.LbIdCorreo.Text = "0";
            this.LbIdCorreo.Visible = false;
            // 
            // CbNombre
            // 
            this.CbNombre.FormattingEnabled = true;
            this.CbNombre.Location = new System.Drawing.Point(276, 143);
            this.CbNombre.Name = "CbNombre";
            this.CbNombre.Size = new System.Drawing.Size(310, 21);
            this.CbNombre.Sorted = true;
            this.CbNombre.TabIndex = 32;
            this.CbNombre.SelectedIndexChanged += new System.EventHandler(this.CbNombre_SelectedIndexChanged);
            // 
            // CbCargo
            // 
            this.CbCargo.FormattingEnabled = true;
            this.CbCargo.Location = new System.Drawing.Point(274, 108);
            this.CbCargo.Name = "CbCargo";
            this.CbCargo.Size = new System.Drawing.Size(310, 21);
            this.CbCargo.TabIndex = 31;
            this.CbCargo.SelectedIndexChanged += new System.EventHandler(this.CbCargo_SelectedIndexChanged);
            // 
            // CbProceso
            // 
            this.CbProceso.FormattingEnabled = true;
            this.CbProceso.Location = new System.Drawing.Point(275, 75);
            this.CbProceso.Name = "CbProceso";
            this.CbProceso.Size = new System.Drawing.Size(310, 21);
            this.CbProceso.TabIndex = 30;
            this.CbProceso.SelectedIndexChanged += new System.EventHandler(this.CbProceso_SelectedIndexChanged);
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.Color.SteelBlue;
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TsBtCrear,
            this.TsBtActualizar,
            this.toolStripSeparator1,
            this.TsBtLImpiar});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(780, 25);
            this.toolStrip1.TabIndex = 18;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // TsBtCrear
            // 
            this.TsBtCrear.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.TsBtCrear.Image = global::GesProDiseño.Properties.Resources.add;
            this.TsBtCrear.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TsBtCrear.Name = "TsBtCrear";
            this.TsBtCrear.Size = new System.Drawing.Size(23, 22);
            this.TsBtCrear.Text = "Crear Usuario";
            this.TsBtCrear.Click += new System.EventHandler(this.TsBtCrear_Click);
            // 
            // TsBtActualizar
            // 
            this.TsBtActualizar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.TsBtActualizar.Image = global::GesProDiseño.Properties.Resources.update;
            this.TsBtActualizar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TsBtActualizar.Name = "TsBtActualizar";
            this.TsBtActualizar.Size = new System.Drawing.Size(23, 22);
            this.TsBtActualizar.Text = "Actualizar Usuario";
            this.TsBtActualizar.Click += new System.EventHandler(this.TsBtActualizar_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.SteelBlue;
            this.panel4.Controls.Add(this.PbFotoEmpleado);
            this.panel4.Location = new System.Drawing.Point(14, 71);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(80, 107);
            this.panel4.TabIndex = 16;
            // 
            // PbFotoEmpleado
            // 
            this.PbFotoEmpleado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PbFotoEmpleado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PbFotoEmpleado.Image = global::GesProDiseño.Properties.Resources.imagenNodisponible;
            this.PbFotoEmpleado.Location = new System.Drawing.Point(0, 0);
            this.PbFotoEmpleado.Name = "PbFotoEmpleado";
            this.PbFotoEmpleado.Size = new System.Drawing.Size(80, 107);
            this.PbFotoEmpleado.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PbFotoEmpleado.TabIndex = 15;
            this.PbFotoEmpleado.TabStop = false;
            // 
            // TxtEmail
            // 
            this.TxtEmail.Location = new System.Drawing.Point(276, 183);
            this.TxtEmail.Name = "TxtEmail";
            this.TxtEmail.Size = new System.Drawing.Size(310, 20);
            this.TxtEmail.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.DimGray;
            this.label5.Location = new System.Drawing.Point(121, 187);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Correo:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.DimGray;
            this.label4.Location = new System.Drawing.Point(120, 147);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Nombre:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DimGray;
            this.label3.Location = new System.Drawing.Point(120, 112);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(40, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Cargo";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DimGray;
            this.label2.Location = new System.Drawing.Point(120, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Proceso:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.Location = new System.Drawing.Point(10, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(193, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Parametros de Usuario";
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.Gray;
            this.panel5.Location = new System.Drawing.Point(18, 75);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(80, 107);
            this.panel5.TabIndex = 17;
            // 
            // shapeContainer1
            // 
            this.shapeContainer1.Location = new System.Drawing.Point(0, 0);
            this.shapeContainer1.Margin = new System.Windows.Forms.Padding(0);
            this.shapeContainer1.Name = "shapeContainer1";
            this.shapeContainer1.Shapes.AddRange(new Microsoft.VisualBasic.PowerPacks.Shape[] {
            this.lineShape1});
            this.shapeContainer1.Size = new System.Drawing.Size(780, 496);
            this.shapeContainer1.TabIndex = 25;
            this.shapeContainer1.TabStop = false;
            // 
            // lineShape1
            // 
            this.lineShape1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lineShape1.BorderColor = System.Drawing.Color.Gray;
            this.lineShape1.BorderWidth = 2;
            this.lineShape1.Name = "lineShape1";
            this.lineShape1.X1 = 8;
            this.lineShape1.X2 = 764;
            this.lineShape1.Y1 = 62;
            this.lineShape1.Y2 = 62;
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel2.Location = new System.Drawing.Point(10, 17);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(780, 496);
            this.panel2.TabIndex = 2;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // TxtUsuario
            // 
            this.TxtUsuario.Location = new System.Drawing.Point(276, 220);
            this.TxtUsuario.Name = "TxtUsuario";
            this.TxtUsuario.Size = new System.Drawing.Size(310, 20);
            this.TxtUsuario.TabIndex = 35;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.DimGray;
            this.label6.Location = new System.Drawing.Point(121, 224);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(50, 13);
            this.label6.TabIndex = 34;
            this.label6.Text = "Usuario";
            // 
            // TxtContraseña
            // 
            this.TxtContraseña.Location = new System.Drawing.Point(275, 255);
            this.TxtContraseña.MaxLength = 16;
            this.TxtContraseña.Name = "TxtContraseña";
            this.TxtContraseña.PasswordChar = '*';
            this.TxtContraseña.Size = new System.Drawing.Size(176, 20);
            this.TxtContraseña.TabIndex = 37;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.DimGray;
            this.label7.Location = new System.Drawing.Point(120, 259);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(151, 13);
            this.label7.TabIndex = 36;
            this.label7.Text = "Contraseña (Max 16 Car):\r\n";
            // 
            // TxtRepetirContrasea
            // 
            this.TxtRepetirContrasea.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.TxtRepetirContrasea.Location = new System.Drawing.Point(275, 290);
            this.TxtRepetirContrasea.MaxLength = 16;
            this.TxtRepetirContrasea.Name = "TxtRepetirContrasea";
            this.TxtRepetirContrasea.PasswordChar = '*';
            this.TxtRepetirContrasea.Size = new System.Drawing.Size(176, 20);
            this.TxtRepetirContrasea.TabIndex = 39;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.DimGray;
            this.label8.Location = new System.Drawing.Point(120, 294);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(120, 13);
            this.label8.TabIndex = 38;
            this.label8.Text = "Repetir Contraseña:";
            // 
            // TsBtLImpiar
            // 
            this.TsBtLImpiar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.TsBtLImpiar.Image = global::GesProDiseño.Properties.Resources.draw_eraser;
            this.TsBtLImpiar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TsBtLImpiar.Name = "TsBtLImpiar";
            this.TsBtLImpiar.Size = new System.Drawing.Size(23, 22);
            this.TsBtLImpiar.Text = "Borrar todos los datos";
            this.TsBtLImpiar.Click += new System.EventHandler(this.TsBtLImpiar_Click);
            // 
            // LbIdLogin
            // 
            this.LbIdLogin.AutoSize = true;
            this.LbIdLogin.Location = new System.Drawing.Point(34, 190);
            this.LbIdLogin.Name = "LbIdLogin";
            this.LbIdLogin.Size = new System.Drawing.Size(13, 13);
            this.LbIdLogin.TabIndex = 40;
            this.LbIdLogin.Text = "0";
            this.LbIdLogin.Visible = false;
            // 
            // CUCorreoUsuario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Name = "CUCorreoUsuario";
            this.Size = new System.Drawing.Size(800, 524);
            this.Load += new System.EventHandler(this.CUCorreoUsuario_Load);
            this.panel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.PbFotoEmpleado)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.ComboBox CbNombre;
        private System.Windows.Forms.ComboBox CbCargo;
        private System.Windows.Forms.ComboBox CbProceso;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton TsBtCrear;
        private System.Windows.Forms.ToolStripButton TsBtActualizar;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.PictureBox PbFotoEmpleado;
        private System.Windows.Forms.TextBox TxtEmail;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel5;
        private Microsoft.VisualBasic.PowerPacks.ShapeContainer shapeContainer1;
        private Microsoft.VisualBasic.PowerPacks.LineShape lineShape1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Label LbIdCorreo;
        private System.Windows.Forms.TextBox TxtContraseña;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox TxtUsuario;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox TxtRepetirContrasea;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ToolStripButton TsBtLImpiar;
        private System.Windows.Forms.Label LbIdLogin;
    }
}
