namespace GesProDiseño.Forms.Clientes
{
    partial class FrmConsultaCliente
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dgvStyleHeader  = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvStyleDefault = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvStyleAlt     = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmConsultaCliente));
            this.tabControl1    = new System.Windows.Forms.TabControl();
            this.tabBuscar      = new System.Windows.Forms.TabPage();
            this.lblInfo        = new System.Windows.Forms.Label();
            this.dataGridView1  = new System.Windows.Forms.DataGridView();
            this.panelBusqueda  = new System.Windows.Forms.Panel();
            this.LbResultados   = new System.Windows.Forms.Label();
            this.BtBuscar       = new System.Windows.Forms.Button();
            this.TxtBusqueda    = new System.Windows.Forms.TextBox();
            this.lblBuscar      = new System.Windows.Forms.Label();
            this.tabCrear       = new System.Windows.Forms.TabPage();
            this.tabControl1.SuspendLayout();
            this.tabBuscar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panelBusqueda.SuspendLayout();
            this.SuspendLayout();
            //
            // tabControl1
            //
            this.tabControl1.Controls.Add(this.tabBuscar);
            this.tabControl1.Controls.Add(this.tabCrear);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.Padding = new System.Drawing.Point(12, 4);
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(900, 580);
            this.tabControl1.TabIndex = 0;
            //
            // tabBuscar
            //
            this.tabBuscar.Controls.Add(this.lblInfo);
            this.tabBuscar.Controls.Add(this.dataGridView1);
            this.tabBuscar.Controls.Add(this.panelBusqueda);
            this.tabBuscar.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.tabBuscar.Location = new System.Drawing.Point(4, 26);
            this.tabBuscar.Name = "tabBuscar";
            this.tabBuscar.Padding = new System.Windows.Forms.Padding(5);
            this.tabBuscar.Size = new System.Drawing.Size(892, 550);
            this.tabBuscar.TabIndex = 0;
            this.tabBuscar.Text = "  Buscar Cliente  ";
            this.tabBuscar.UseVisualStyleBackColor = true;
            //
            // panelBusqueda
            //
            this.panelBusqueda.Controls.Add(this.LbResultados);
            this.panelBusqueda.Controls.Add(this.BtBuscar);
            this.panelBusqueda.Controls.Add(this.TxtBusqueda);
            this.panelBusqueda.Controls.Add(this.lblBuscar);
            this.panelBusqueda.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBusqueda.Location = new System.Drawing.Point(5, 5);
            this.panelBusqueda.Name = "panelBusqueda";
            this.panelBusqueda.Size = new System.Drawing.Size(882, 35);
            this.panelBusqueda.TabIndex = 0;
            //
            // lblBuscar
            //
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblBuscar.ForeColor = System.Drawing.Color.DimGray;
            this.lblBuscar.Location = new System.Drawing.Point(5, 9);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.TabIndex = 0;
            this.lblBuscar.Text = "Buscar:";
            //
            // TxtBusqueda
            //
            this.TxtBusqueda.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.TxtBusqueda.Location = new System.Drawing.Point(60, 6);
            this.TxtBusqueda.Name = "TxtBusqueda";
            this.TxtBusqueda.Size = new System.Drawing.Size(320, 21);
            this.TxtBusqueda.TabIndex = 1;
            this.TxtBusqueda.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtBusqueda_KeyDown);
            //
            // BtBuscar
            //
            this.BtBuscar.BackColor = System.Drawing.Color.SteelBlue;
            this.BtBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtBuscar.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.BtBuscar.ForeColor = System.Drawing.Color.White;
            this.BtBuscar.Location = new System.Drawing.Point(390, 5);
            this.BtBuscar.Name = "BtBuscar";
            this.BtBuscar.Size = new System.Drawing.Size(80, 23);
            this.BtBuscar.TabIndex = 2;
            this.BtBuscar.Text = "Buscar";
            this.BtBuscar.UseVisualStyleBackColor = false;
            this.BtBuscar.Click += new System.EventHandler(this.BtBuscar_Click);
            //
            // LbResultados
            //
            this.LbResultados.AutoSize = true;
            this.LbResultados.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.LbResultados.ForeColor = System.Drawing.Color.SteelBlue;
            this.LbResultados.Location = new System.Drawing.Point(480, 10);
            this.LbResultados.Name = "LbResultados";
            this.LbResultados.TabIndex = 3;
            //
            // dataGridView1
            //
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top    |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left   |
                System.Windows.Forms.AnchorStyles.Right));
            // Header
            dgvStyleHeader.BackColor  = System.Drawing.Color.SteelBlue;
            dgvStyleHeader.ForeColor  = System.Drawing.Color.White;
            dgvStyleHeader.Font       = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            dgvStyleHeader.Alignment  = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dgvStyleHeader;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            // Default row
            dgvStyleDefault.BackColor          = System.Drawing.Color.WhiteSmoke;
            dgvStyleDefault.ForeColor          = System.Drawing.Color.Black;
            dgvStyleDefault.Font               = new System.Drawing.Font("Tahoma", 9F);
            dgvStyleDefault.SelectionBackColor = System.Drawing.Color.SteelBlue;
            dgvStyleDefault.SelectionForeColor = System.Drawing.Color.White;
            this.dataGridView1.DefaultCellStyle = dgvStyleDefault;
            // Alternate row
            dgvStyleAlt.BackColor          = System.Drawing.Color.AliceBlue;
            dgvStyleAlt.ForeColor          = System.Drawing.Color.Black;
            dgvStyleAlt.SelectionBackColor = System.Drawing.Color.SteelBlue;
            dgvStyleAlt.SelectionForeColor = System.Drawing.Color.White;
            this.dataGridView1.AlternatingRowsDefaultCellStyle = dgvStyleAlt;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.Location    = new System.Drawing.Point(5, 42);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name        = "dataGridView1";
            this.dataGridView1.ReadOnly    = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size        = new System.Drawing.Size(882, 490);
            this.dataGridView1.TabIndex    = 1;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            //
            // lblInfo
            //
            this.lblInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left));
            this.lblInfo.AutoSize  = true;
            this.lblInfo.Font      = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Italic);
            this.lblInfo.ForeColor = System.Drawing.Color.Gray;
            this.lblInfo.Location  = new System.Drawing.Point(5, 536);
            this.lblInfo.Name      = "lblInfo";
            this.lblInfo.TabIndex  = 2;
            this.lblInfo.Text      = "Doble clic en una fila para seleccionar el cliente";
            //
            // tabCrear
            //
            this.tabCrear.Font     = new System.Drawing.Font("Tahoma", 8.25F);
            this.tabCrear.Location = new System.Drawing.Point(4, 26);
            this.tabCrear.Name     = "tabCrear";
            this.tabCrear.Padding  = new System.Windows.Forms.Padding(0);
            this.tabCrear.Size     = new System.Drawing.Size(892, 550);
            this.tabCrear.TabIndex = 1;
            this.tabCrear.Text     = "  Crear Cliente  ";
            this.tabCrear.UseVisualStyleBackColor = true;
            //
            // FrmConsultaCliente
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(900, 580);
            this.Controls.Add(this.tabControl1);
            this.Icon            = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox     = true;
            this.MinimizeBox     = false;
            this.MinimumSize     = new System.Drawing.Size(700, 480);
            this.Name            = "FrmConsultaCliente";
            this.ResizeRedraw    = true;
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text            = "Seleccionar Cliente";
            this.Load           += new System.EventHandler(this.FrmConsultaCliente_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabBuscar.ResumeLayout(false);
            this.tabBuscar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panelBusqueda.ResumeLayout(false);
            this.panelBusqueda.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl   tabControl1;
        private System.Windows.Forms.TabPage      tabBuscar;
        private System.Windows.Forms.TabPage      tabCrear;
        private System.Windows.Forms.Panel        panelBusqueda;
        private System.Windows.Forms.Label        lblBuscar;
        private System.Windows.Forms.TextBox      TxtBusqueda;
        private System.Windows.Forms.Button       BtBuscar;
        private System.Windows.Forms.Label        LbResultados;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label        lblInfo;
    }
}
