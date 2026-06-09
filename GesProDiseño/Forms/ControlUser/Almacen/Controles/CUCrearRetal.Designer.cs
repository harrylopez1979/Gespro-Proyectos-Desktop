namespace GesProDiseño.Forms.ControlUser.Almacen.Controles
{
    partial class CUCrearRetal 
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.TxtCodigoGeneralProyecto = new System.Windows.Forms.MaskedTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.BtAgregarMateriales = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.TsBtAgregardeProyecto = new System.Windows.Forms.ToolStripButton();
            this.TsBtProyecto = new System.Windows.Forms.ToolStripButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.TxtCodProyecto = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.TxtCodCliente = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.TxtOrdenTrabajo = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.TxtProyecto = new System.Windows.Forms.TextBox();
            this.TxtCLiente = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.DimGray;
            this.panel1.Location = new System.Drawing.Point(15, 18);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(778, 574);
            this.panel1.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.panel1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(800, 600);
            this.panel2.TabIndex = 1;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // panel3
            // 
            this.panel3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.Controls.Add(this.panel4);
            this.panel3.Controls.Add(this.TxtCodigoGeneralProyecto);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.toolStrip1);
            this.panel3.Controls.Add(this.groupBox1);
            this.panel3.Location = new System.Drawing.Point(7, 9);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(778, 574);
            this.panel3.TabIndex = 1;
            // 
            // panel4
            // 
            this.panel4.Location = new System.Drawing.Point(11, 153);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(751, 404);
            this.panel4.TabIndex = 3;
            // 
            // TxtCodigoGeneralProyecto
            // 
            this.TxtCodigoGeneralProyecto.BackColor = System.Drawing.Color.PapayaWhip;
            this.TxtCodigoGeneralProyecto.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtCodigoGeneralProyecto.Location = new System.Drawing.Point(92, 32);
            this.TxtCodigoGeneralProyecto.Mask = "99-999-9999-99";
            this.TxtCodigoGeneralProyecto.Name = "TxtCodigoGeneralProyecto";
            this.TxtCodigoGeneralProyecto.Size = new System.Drawing.Size(121, 26);
            this.TxtCodigoGeneralProyecto.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(94, 33);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(121, 22);
            this.label2.TabIndex = 2;
            this.label2.Text = "label2";
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.Color.DimGray;
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.BtAgregarMateriales,
            this.toolStripSeparator1,
            this.TsBtAgregardeProyecto,
            this.TsBtProyecto});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(778, 25);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // BtAgregarMateriales
            // 
            this.BtAgregarMateriales.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.BtAgregarMateriales.Image = global::GesProDiseño.Properties.Resources.folder;
            this.BtAgregarMateriales.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.BtAgregarMateriales.Name = "BtAgregarMateriales";
            this.BtAgregarMateriales.Size = new System.Drawing.Size(23, 22);
            this.BtAgregarMateriales.Text = "toolStripButton1";
            this.BtAgregarMateriales.ToolTipText = "Agregar de  la Base";
            this.BtAgregarMateriales.Click += new System.EventHandler(this.BtAgregarMateriales_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // TsBtAgregardeProyecto
            // 
            this.TsBtAgregardeProyecto.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.TsBtAgregardeProyecto.Image = global::GesProDiseño.Properties.Resources.table_gear;
            this.TsBtAgregardeProyecto.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TsBtAgregardeProyecto.Name = "TsBtAgregardeProyecto";
            this.TsBtAgregardeProyecto.Size = new System.Drawing.Size(23, 22);
            this.TsBtAgregardeProyecto.ToolTipText = "Agregar materiales de un proyecto\r\nen ejecución(Retales).\r\n";
            // 
            // TsBtProyecto
            // 
            this.TsBtProyecto.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.TsBtProyecto.Image = global::GesProDiseño.Properties.Resources.client_account_template;
            this.TsBtProyecto.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TsBtProyecto.Name = "TsBtProyecto";
            this.TsBtProyecto.Size = new System.Drawing.Size(23, 22);
            this.TsBtProyecto.Text = "Seleccionar proyecto";
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.groupBox1.Controls.Add(this.TxtCodProyecto);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.TxtCodCliente);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.TxtOrdenTrabajo);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.TxtProyecto);
            this.groupBox1.Controls.Add(this.TxtCLiente);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.ForeColor = System.Drawing.Color.White;
            this.groupBox1.Location = new System.Drawing.Point(11, 39);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(751, 100);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Proyecto No:";
            // 
            // TxtCodProyecto
            // 
            this.TxtCodProyecto.Location = new System.Drawing.Point(379, 58);
            this.TxtCodProyecto.Name = "TxtCodProyecto";
            this.TxtCodProyecto.Size = new System.Drawing.Size(35, 20);
            this.TxtCodProyecto.TabIndex = 10;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(362, 57);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(15, 20);
            this.label7.TabIndex = 9;
            this.label7.Text = "-";
            // 
            // TxtCodCliente
            // 
            this.TxtCodCliente.Location = new System.Drawing.Point(379, 32);
            this.TxtCodCliente.Name = "TxtCodCliente";
            this.TxtCodCliente.Size = new System.Drawing.Size(35, 20);
            this.TxtCodCliente.TabIndex = 8;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(362, 31);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(15, 20);
            this.label6.TabIndex = 7;
            this.label6.Text = "-";
            // 
            // TxtOrdenTrabajo
            // 
            this.TxtOrdenTrabajo.Location = new System.Drawing.Point(532, 31);
            this.TxtOrdenTrabajo.Name = "TxtOrdenTrabajo";
            this.TxtOrdenTrabajo.Size = new System.Drawing.Size(92, 20);
            this.TxtOrdenTrabajo.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(420, 34);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(106, 15);
            this.label4.TabIndex = 5;
            this.label4.Text = "Orden de Trabajo:";
            // 
            // TxtProyecto
            // 
            this.TxtProyecto.Location = new System.Drawing.Point(81, 57);
            this.TxtProyecto.Name = "TxtProyecto";
            this.TxtProyecto.Size = new System.Drawing.Size(279, 20);
            this.TxtProyecto.TabIndex = 4;
            // 
            // TxtCLiente
            // 
            this.TxtCLiente.Location = new System.Drawing.Point(81, 31);
            this.TxtCLiente.Name = "TxtCLiente";
            this.TxtCLiente.Size = new System.Drawing.Size(279, 20);
            this.TxtCLiente.TabIndex = 3;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(15, 58);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(57, 15);
            this.label5.TabIndex = 2;
            this.label5.Text = "Proyecto:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(15, 32);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(48, 15);
            this.label3.TabIndex = 0;
            this.label3.Text = "Cliente:";
            // 
            // CUCrearRetal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel2);
            this.Name = "CUCrearRetal";
            this.Size = new System.Drawing.Size(800, 600);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton BtAgregarMateriales;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton TsBtAgregardeProyecto;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.MaskedTextBox TxtCodigoGeneralProyecto;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ToolStripButton TsBtProyecto;
        private System.Windows.Forms.Panel panel4;
        public System.Windows.Forms.TextBox TxtCodProyecto;
        public System.Windows.Forms.TextBox TxtCodCliente;
        public System.Windows.Forms.TextBox TxtOrdenTrabajo;
        public System.Windows.Forms.TextBox TxtProyecto;
        public System.Windows.Forms.TextBox TxtCLiente;
    }
}
