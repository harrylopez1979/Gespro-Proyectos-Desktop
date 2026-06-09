namespace GesProDiseño.Forms.Clientes.Controles
{
    partial class CuConsultaClientes
    {
        /// <summary>
        /// Variable del diseñador requerida.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén utilizando.
        /// </summary>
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1             = new System.Windows.Forms.Panel();
            this.panelBusqueda      = new System.Windows.Forms.Panel();
            this.LbResultados       = new System.Windows.Forms.Label();
            this.BtBuscar           = new System.Windows.Forms.Button();
            this.TxtBuscar          = new System.Windows.Forms.TextBox();
            this.LbBuscar           = new System.Windows.Forms.Label();
            this.panel3             = new System.Windows.Forms.Panel();
            this.dataGridView1      = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1  = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.modificarClienteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panel2             = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panelBusqueda.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            //
            // panel1
            //
            this.panel1.BackColor = System.Drawing.Color.Silver;
            this.panel1.Controls.Add(this.panelBusqueda);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock     = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name     = "panel1";
            this.panel1.Size     = new System.Drawing.Size(764, 442);
            this.panel1.TabIndex = 0;
            //
            // panelBusqueda
            //
            this.panelBusqueda.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top
                | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.panelBusqueda.BackColor   = System.Drawing.Color.White;
            this.panelBusqueda.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelBusqueda.Controls.Add(this.LbResultados);
            this.panelBusqueda.Controls.Add(this.BtBuscar);
            this.panelBusqueda.Controls.Add(this.TxtBuscar);
            this.panelBusqueda.Controls.Add(this.LbBuscar);
            this.panelBusqueda.Location = new System.Drawing.Point(12, 8);
            this.panelBusqueda.Name     = "panelBusqueda";
            this.panelBusqueda.Size     = new System.Drawing.Size(736, 42);
            this.panelBusqueda.TabIndex = 2;
            //
            // LbBuscar
            //
            this.LbBuscar.AutoSize = true;
            this.LbBuscar.Font     = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.LbBuscar.ForeColor = System.Drawing.Color.SteelBlue;
            this.LbBuscar.Location = new System.Drawing.Point(8, 13);
            this.LbBuscar.Name     = "LbBuscar";
            this.LbBuscar.TabIndex = 0;
            this.LbBuscar.Text     = "Buscar:";
            //
            // TxtBuscar
            //
            this.TxtBuscar.Font     = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.TxtBuscar.Location = new System.Drawing.Point(66, 11);
            this.TxtBuscar.Name     = "TxtBuscar";
            this.TxtBuscar.Size     = new System.Drawing.Size(270, 21);
            this.TxtBuscar.TabIndex = 1;
            this.TxtBuscar.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtBuscar_KeyDown);
            //
            // BtBuscar
            //
            this.BtBuscar.BackColor              = System.Drawing.Color.SteelBlue;
            this.BtBuscar.FlatStyle              = System.Windows.Forms.FlatStyle.Flat;
            this.BtBuscar.FlatAppearance.BorderSize = 0;
            this.BtBuscar.Font                   = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Bold);
            this.BtBuscar.ForeColor              = System.Drawing.Color.White;
            this.BtBuscar.Location               = new System.Drawing.Point(345, 9);
            this.BtBuscar.Name                   = "BtBuscar";
            this.BtBuscar.Size                   = new System.Drawing.Size(88, 24);
            this.BtBuscar.TabIndex               = 2;
            this.BtBuscar.Text                   = "Buscar";
            this.BtBuscar.UseVisualStyleBackColor = false;
            this.BtBuscar.Cursor                 = System.Windows.Forms.Cursors.Hand;
            this.BtBuscar.Click                  += new System.EventHandler(this.BtBuscar_Click);
            //
            // LbResultados
            //
            this.LbResultados.AutoSize  = true;
            this.LbResultados.Font      = new System.Drawing.Font("Microsoft Sans Serif", 8.5F);
            this.LbResultados.ForeColor = System.Drawing.Color.Gray;
            this.LbResultados.Location  = new System.Drawing.Point(443, 13);
            this.LbResultados.Name      = "LbResultados";
            this.LbResultados.TabIndex  = 3;
            this.LbResultados.Text      = "0 cliente(s)";
            //
            // panel3
            //
            this.panel3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top
                | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.Controls.Add(this.dataGridView1);
            this.panel3.Location = new System.Drawing.Point(12, 57);
            this.panel3.Name     = "panel3";
            this.panel3.Size     = new System.Drawing.Size(736, 372);
            this.panel3.TabIndex = 1;
            //
            // dataGridView1
            //
            this.dataGridView1.AllowUserToAddRows    = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor          = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.DodgerBlue;
            this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top
                | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.ContextMenuStrip            = this.contextMenuStrip1;
            dataGridViewCellStyle2.Alignment          = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor          = System.Drawing.Color.SkyBlue;
            dataGridViewCellStyle2.Font               = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            dataGridViewCellStyle2.ForeColor          = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode           = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle    = dataGridViewCellStyle2;
            this.dataGridView1.Location            = new System.Drawing.Point(10, 10);
            this.dataGridView1.Name                = "dataGridView1";
            this.dataGridView1.ReadOnly            = true;
            this.dataGridView1.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.dataGridView1.SelectionMode       = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size                = new System.Drawing.Size(711, 348);
            this.dataGridView1.TabIndex            = 0;
            this.dataGridView1.CellContentClick    += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dataGridView1.CellFormatting      += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridView1_CellFormatting);
            this.dataGridView1.CellMouseDown       += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseDown);
            this.dataGridView1.Sorted              += new System.EventHandler(this.dataGridView1_Sorted);
            //
            // contextMenuStrip1
            //
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.modificarClienteToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(166, 26);
            //
            // modificarClienteToolStripMenuItem
            //
            this.modificarClienteToolStripMenuItem.Image = global::GesProDiseño.Properties.Resources.client_account_template;
            this.modificarClienteToolStripMenuItem.Name  = "modificarClienteToolStripMenuItem";
            this.modificarClienteToolStripMenuItem.Size  = new System.Drawing.Size(165, 22);
            this.modificarClienteToolStripMenuItem.Text  = "Modificar Cliente";
            this.modificarClienteToolStripMenuItem.Click += new System.EventHandler(this.modificarClienteToolStripMenuItem_Click);
            //
            // panel2  (sombra detrás de panel3)
            //
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top
                | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel2.Location  = new System.Drawing.Point(15, 60);
            this.panel2.Name      = "panel2";
            this.panel2.Size      = new System.Drawing.Size(736, 372);
            this.panel2.TabIndex  = 0;
            //
            // CuConsultaClientes
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Name = "CuConsultaClientes";
            this.Size = new System.Drawing.Size(764, 442);
            this.Load += new System.EventHandler(this.CuConsultaClientes_Load);
            this.panel1.ResumeLayout(false);
            this.panelBusqueda.ResumeLayout(false);
            this.panelBusqueda.PerformLayout();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panelBusqueda;
        private System.Windows.Forms.Label LbResultados;
        private System.Windows.Forms.Button BtBuscar;
        private System.Windows.Forms.TextBox TxtBuscar;
        private System.Windows.Forms.Label LbBuscar;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem modificarClienteToolStripMenuItem;
    }
}
