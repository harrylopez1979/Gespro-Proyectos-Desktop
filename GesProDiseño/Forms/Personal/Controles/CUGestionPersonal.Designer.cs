namespace GesProDiseño.Forms.Personal.Controles
{
    partial class CUGestionPersonal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.DgvPersonal = new System.Windows.Forms.DataGridView();
            this.panelFiltros = new System.Windows.Forms.Panel();
            this.LbTotal = new System.Windows.Forms.Label();
            this.CbFiltroEstado = new System.Windows.Forms.ComboBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.CbProceso = new System.Windows.Forms.ComboBox();
            this.lblProceso = new System.Windows.Forms.Label();
            this.TxtBusqueda = new System.Windows.Forms.TextBox();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.TsBtActivar = new System.Windows.Forms.ToolStripButton();
            this.TsBtDesactivar = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.TsBtBuscar = new System.Windows.Forms.ToolStripButton();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvPersonal)).BeginInit();
            this.panelFiltros.SuspendLayout();
            this.toolStrip1.SuspendLayout();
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
            this.panel1.Size = new System.Drawing.Size(950, 620);
            this.panel1.TabIndex = 0;
            //
            // panel3
            //
            this.panel3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel3.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panel3.Controls.Add(this.DgvPersonal);
            this.panel3.Controls.Add(this.panelFiltros);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.toolStrip1);
            this.panel3.Location = new System.Drawing.Point(6, 12);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(935, 592);
            this.panel3.TabIndex = 3;
            //
            // toolStrip1
            //
            this.toolStrip1.BackColor = System.Drawing.Color.SteelBlue;
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TsBtActivar,
            this.TsBtDesactivar,
            this.toolStripSeparator1,
            this.TsBtBuscar});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(935, 25);
            this.toolStrip1.TabIndex = 0;
            //
            // TsBtActivar
            //
            this.TsBtActivar.Image = global::GesProDiseño.Properties.Resources.check_box;
            this.TsBtActivar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TsBtActivar.Name = "TsBtActivar";
            this.TsBtActivar.Size = new System.Drawing.Size(66, 22);
            this.TsBtActivar.Text = "Activar";
            this.TsBtActivar.Click += new System.EventHandler(this.TsBtActivar_Click);
            //
            // TsBtDesactivar
            //
            this.TsBtDesactivar.Image = global::GesProDiseño.Properties.Resources.cancel;
            this.TsBtDesactivar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TsBtDesactivar.Name = "TsBtDesactivar";
            this.TsBtDesactivar.Size = new System.Drawing.Size(83, 22);
            this.TsBtDesactivar.Text = "Desactivar";
            this.TsBtDesactivar.Click += new System.EventHandler(this.TsBtDesactivar_Click);
            //
            // toolStripSeparator1
            //
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            //
            // TsBtBuscar
            //
            this.TsBtBuscar.Image = global::GesProDiseño.Properties.Resources.find;
            this.TsBtBuscar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TsBtBuscar.Name = "TsBtBuscar";
            this.TsBtBuscar.Size = new System.Drawing.Size(62, 22);
            this.TsBtBuscar.Text = "Buscar";
            this.TsBtBuscar.Click += new System.EventHandler(this.TsBtBuscar_Click);
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.Location = new System.Drawing.Point(10, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(174, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Gestión de Personal";
            //
            // panelFiltros
            //
            this.panelFiltros.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panelFiltros.Controls.Add(this.LbTotal);
            this.panelFiltros.Controls.Add(this.CbFiltroEstado);
            this.panelFiltros.Controls.Add(this.lblEstado);
            this.panelFiltros.Controls.Add(this.CbProceso);
            this.panelFiltros.Controls.Add(this.lblProceso);
            this.panelFiltros.Controls.Add(this.TxtBusqueda);
            this.panelFiltros.Controls.Add(this.lblBuscar);
            this.panelFiltros.Location = new System.Drawing.Point(10, 55);
            this.panelFiltros.Name = "panelFiltros";
            this.panelFiltros.Size = new System.Drawing.Size(915, 35);
            this.panelFiltros.TabIndex = 2;
            //
            // lblProceso
            //
            this.lblProceso.AutoSize = true;
            this.lblProceso.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblProceso.ForeColor = System.Drawing.Color.DimGray;
            this.lblProceso.Location = new System.Drawing.Point(0, 10);
            this.lblProceso.Name = "lblProceso";
            this.lblProceso.Size = new System.Drawing.Size(54, 13);
            this.lblProceso.TabIndex = 0;
            this.lblProceso.Text = "Proceso:";
            //
            // CbProceso
            //
            this.CbProceso.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CbProceso.FormattingEnabled = true;
            this.CbProceso.Location = new System.Drawing.Point(58, 7);
            this.CbProceso.Name = "CbProceso";
            this.CbProceso.Size = new System.Drawing.Size(200, 21);
            this.CbProceso.TabIndex = 1;
            this.CbProceso.SelectedIndexChanged += new System.EventHandler(this.CbProceso_SelectedIndexChanged);
            //
            // lblBuscar
            //
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblBuscar.ForeColor = System.Drawing.Color.DimGray;
            this.lblBuscar.Location = new System.Drawing.Point(270, 10);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(49, 13);
            this.lblBuscar.TabIndex = 2;
            this.lblBuscar.Text = "Buscar:";
            //
            // TxtBusqueda
            //
            this.TxtBusqueda.Location = new System.Drawing.Point(322, 7);
            this.TxtBusqueda.Name = "TxtBusqueda";
            this.TxtBusqueda.Size = new System.Drawing.Size(220, 20);
            this.TxtBusqueda.TabIndex = 3;
            this.TxtBusqueda.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtBusqueda_KeyDown);
            //
            // lblEstado
            //
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblEstado.ForeColor = System.Drawing.Color.DimGray;
            this.lblEstado.Location = new System.Drawing.Point(555, 10);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(48, 13);
            this.lblEstado.TabIndex = 4;
            this.lblEstado.Text = "Estado:";
            //
            // CbFiltroEstado
            //
            this.CbFiltroEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CbFiltroEstado.FormattingEnabled = true;
            this.CbFiltroEstado.Items.AddRange(new object[] {
            "Todos",
            "Activos",
            "Inactivos"});
            this.CbFiltroEstado.Location = new System.Drawing.Point(607, 7);
            this.CbFiltroEstado.Name = "CbFiltroEstado";
            this.CbFiltroEstado.Size = new System.Drawing.Size(110, 21);
            this.CbFiltroEstado.TabIndex = 5;
            this.CbFiltroEstado.SelectedIndexChanged += new System.EventHandler(this.CbFiltroEstado_SelectedIndexChanged);
            //
            // LbTotal
            //
            this.LbTotal.AutoSize = true;
            this.LbTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.LbTotal.ForeColor = System.Drawing.Color.SteelBlue;
            this.LbTotal.Location = new System.Drawing.Point(730, 10);
            this.LbTotal.Name = "LbTotal";
            this.LbTotal.Size = new System.Drawing.Size(44, 13);
            this.LbTotal.TabIndex = 6;
            this.LbTotal.Text = "Total: 0";
            //
            // DgvPersonal
            //
            this.DgvPersonal.AllowUserToAddRows = false;
            this.DgvPersonal.AllowUserToDeleteRows = false;
            this.DgvPersonal.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.DgvPersonal.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DgvPersonal.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.DgvPersonal.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgvPersonal.Location = new System.Drawing.Point(10, 96);
            this.DgvPersonal.MultiSelect = false;
            this.DgvPersonal.Name = "DgvPersonal";
            this.DgvPersonal.ReadOnly = true;
            this.DgvPersonal.RowHeadersVisible = false;
            this.DgvPersonal.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DgvPersonal.Size = new System.Drawing.Size(915, 486);
            this.DgvPersonal.TabIndex = 4;
            this.DgvPersonal.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvPersonal_CellFormatting);
            //
            // panel2
            //
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel2.Location = new System.Drawing.Point(10, 17);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(935, 592);
            this.panel2.TabIndex = 2;
            //
            // CUGestionPersonal
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Name = "CUGestionPersonal";
            this.Size = new System.Drawing.Size(950, 620);
            this.Load += new System.EventHandler(this.CUGestionPersonal_Load);
            this.panel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvPersonal)).EndInit();
            this.panelFiltros.ResumeLayout(false);
            this.panelFiltros.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton TsBtActivar;
        private System.Windows.Forms.ToolStripButton TsBtDesactivar;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton TsBtBuscar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panelFiltros;
        private System.Windows.Forms.Label lblProceso;
        private System.Windows.Forms.ComboBox CbProceso;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox TxtBusqueda;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ComboBox CbFiltroEstado;
        private System.Windows.Forms.Label LbTotal;
        private System.Windows.Forms.DataGridView DgvPersonal;
    }
}
