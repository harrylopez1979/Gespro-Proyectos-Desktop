namespace GesProDiseño.Forms.Proyectos
{
    partial class FrmDestinatariosCorreo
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
            System.Windows.Forms.DataGridViewCellStyle hdrStyle   = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rowDefault = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rowAlt     = new System.Windows.Forms.DataGridViewCellStyle();

            this.panelBusqueda      = new System.Windows.Forms.Panel();
            this.lblDisponibles     = new System.Windows.Forms.Label();
            this.lblBuscar          = new System.Windows.Forms.Label();
            this.TxtBuscar          = new System.Windows.Forms.TextBox();
            this.BtBuscar           = new System.Windows.Forms.Button();
            this.lblProceso         = new System.Windows.Forms.Label();
            this.CbProceso          = new System.Windows.Forms.ComboBox();
            this.DgvDisponibles     = new System.Windows.Forms.DataGridView();
            this.ColSeleccionar     = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ColNombreDisp      = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColCargoDisp       = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColProcesoDisp     = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColCorreoDisp      = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpExterno         = new System.Windows.Forms.GroupBox();
            this.lblNombreExt       = new System.Windows.Forms.Label();
            this.TxtNombreExterno   = new System.Windows.Forms.TextBox();
            this.lblCorreoExt       = new System.Windows.Forms.Label();
            this.TxtCorreoExterno   = new System.Windows.Forms.TextBox();
            this.BtAgregarExterno   = new System.Windows.Forms.Button();
            this.panelSeleccion     = new System.Windows.Forms.Panel();
            this.panelBotonesRight  = new System.Windows.Forms.Panel();
            this.LblSeleccionados   = new System.Windows.Forms.Label();
            this.TxtSeleccionados   = new System.Windows.Forms.TextBox();
            this.BtLimpiar          = new System.Windows.Forms.Button();
            this.BtAgregarFinal     = new System.Windows.Forms.Button();

            this.panelBusqueda.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvDisponibles)).BeginInit();
            this.DgvDisponibles.AutoGenerateColumns = false;
            this.grpExterno.SuspendLayout();
            this.panelSeleccion.SuspendLayout();
            this.panelBotonesRight.SuspendLayout();
            this.SuspendLayout();

            // ─── Shared grid styles ──────────────────────────────────────
            hdrStyle.BackColor = System.Drawing.Color.SteelBlue;
            hdrStyle.ForeColor = System.Drawing.Color.White;
            hdrStyle.Font      = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            hdrStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;

            rowDefault.BackColor          = System.Drawing.Color.White;
            rowDefault.ForeColor          = System.Drawing.Color.FromArgb(30, 30, 30);
            rowDefault.Font               = new System.Drawing.Font("Segoe UI", 8.5F);
            rowDefault.SelectionBackColor = System.Drawing.Color.FromArgb(220, 235, 250);
            rowDefault.SelectionForeColor = System.Drawing.Color.Black;

            rowAlt.BackColor          = System.Drawing.Color.FromArgb(245, 248, 252);
            rowAlt.ForeColor          = System.Drawing.Color.FromArgb(30, 30, 30);
            rowAlt.SelectionBackColor = System.Drawing.Color.FromArgb(220, 235, 250);
            rowAlt.SelectionForeColor = System.Drawing.Color.Black;

            // ─── panelBusqueda (Dock=Top, 90px) ─────────────────────────
            this.panelBusqueda.Controls.Add(this.CbProceso);
            this.panelBusqueda.Controls.Add(this.lblProceso);
            this.panelBusqueda.Controls.Add(this.BtBuscar);
            this.panelBusqueda.Controls.Add(this.TxtBuscar);
            this.panelBusqueda.Controls.Add(this.lblBuscar);
            this.panelBusqueda.Controls.Add(this.lblDisponibles);
            this.panelBusqueda.BackColor = System.Drawing.Color.FromArgb(240, 244, 249);
            this.panelBusqueda.Dock      = System.Windows.Forms.DockStyle.Top;
            this.panelBusqueda.Height    = 90;
            this.panelBusqueda.Name      = "panelBusqueda";
            this.panelBusqueda.Padding   = new System.Windows.Forms.Padding(8, 6, 8, 4);

            this.lblDisponibles.AutoSize  = false;
            this.lblDisponibles.Location  = new System.Drawing.Point(8, 4);
            this.lblDisponibles.Size      = new System.Drawing.Size(500, 22);
            this.lblDisponibles.Font      = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDisponibles.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblDisponibles.Name      = "lblDisponibles";
            this.lblDisponibles.Text      = "  Contactos CMA disponibles";
            this.lblDisponibles.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblBuscar.AutoSize  = true;
            this.lblBuscar.Font      = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBuscar.ForeColor = System.Drawing.Color.DimGray;
            this.lblBuscar.Location  = new System.Drawing.Point(8, 32);
            this.lblBuscar.Name      = "lblBuscar";
            this.lblBuscar.Text      = "Buscar:";

            this.TxtBuscar.Font     = new System.Drawing.Font("Segoe UI", 9F);
            this.TxtBuscar.Location = new System.Drawing.Point(64, 29);
            this.TxtBuscar.Name     = "TxtBuscar";
            this.TxtBuscar.Size     = new System.Drawing.Size(280, 23);
            this.TxtBuscar.TabIndex = 0;
            this.TxtBuscar.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtBuscar_KeyDown);

            this.BtBuscar.BackColor = System.Drawing.Color.SteelBlue;
            this.BtBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtBuscar.FlatAppearance.BorderSize = 0;
            this.BtBuscar.Font      = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.BtBuscar.ForeColor = System.Drawing.Color.White;
            this.BtBuscar.Location  = new System.Drawing.Point(350, 28);
            this.BtBuscar.Name      = "BtBuscar";
            this.BtBuscar.Size      = new System.Drawing.Size(70, 25);
            this.BtBuscar.TabIndex  = 1;
            this.BtBuscar.Text      = "Buscar";
            this.BtBuscar.UseVisualStyleBackColor = false;
            this.BtBuscar.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.BtBuscar.Click    += new System.EventHandler(this.BtBuscar_Click);

            this.lblProceso.AutoSize  = true;
            this.lblProceso.Font      = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblProceso.ForeColor = System.Drawing.Color.DimGray;
            this.lblProceso.Location  = new System.Drawing.Point(8, 62);
            this.lblProceso.Name      = "lblProceso";
            this.lblProceso.Text      = "Proceso:";

            this.CbProceso.DropDownStyle     = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CbProceso.Font              = new System.Drawing.Font("Segoe UI", 9F);
            this.CbProceso.FormattingEnabled = true;
            this.CbProceso.Location          = new System.Drawing.Point(64, 58);
            this.CbProceso.Name              = "CbProceso";
            this.CbProceso.Size              = new System.Drawing.Size(356, 23);
            this.CbProceso.TabIndex          = 2;
            this.CbProceso.SelectedIndexChanged += new System.EventHandler(this.CbProceso_SelectedIndexChanged);

            // ─── DgvDisponibles (Dock=Fill) ──────────────────────────────
            this.DgvDisponibles.AllowUserToAddRows    = false;
            this.DgvDisponibles.AllowUserToDeleteRows = false;
            this.DgvDisponibles.BackgroundColor        = System.Drawing.Color.White;
            this.DgvDisponibles.BorderStyle            = System.Windows.Forms.BorderStyle.None;
            this.DgvDisponibles.CellBorderStyle        = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.DgvDisponibles.Dock                   = System.Windows.Forms.DockStyle.Fill;
            this.DgvDisponibles.AutoSizeColumnsMode    = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DgvDisponibles.ColumnHeadersDefaultCellStyle = hdrStyle;
            this.DgvDisponibles.ColumnHeadersHeight    = 30;
            this.DgvDisponibles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.DgvDisponibles.EnableHeadersVisualStyles = false;
            this.DgvDisponibles.DefaultCellStyle       = rowDefault;
            this.DgvDisponibles.AlternatingRowsDefaultCellStyle = rowAlt;
            this.DgvDisponibles.GridColor               = System.Drawing.Color.FromArgb(230, 230, 230);
            this.DgvDisponibles.RowTemplate.Height      = 26;
            this.DgvDisponibles.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.ColSeleccionar, this.ColNombreDisp, this.ColCargoDisp,
                this.ColProcesoDisp, this.ColCorreoDisp });
            this.DgvDisponibles.MultiSelect      = true;
            this.DgvDisponibles.Name             = "DgvDisponibles";
            this.DgvDisponibles.ReadOnly         = false;
            this.DgvDisponibles.RowHeadersVisible = false;
            this.DgvDisponibles.SelectionMode    = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DgvDisponibles.TabIndex         = 3;
            this.DgvDisponibles.CurrentCellDirtyStateChanged +=
                new System.EventHandler(this.DgvDisponibles_CurrentCellDirtyStateChanged);

            this.ColSeleccionar.HeaderText = "";
            this.ColSeleccionar.Name       = "ColSeleccionar";
            this.ColSeleccionar.Width      = 30;
            this.ColSeleccionar.FillWeight = 1;
            this.ColSeleccionar.ReadOnly   = false;
            this.ColSeleccionar.DefaultCellStyle.NullValue  = false;
            this.ColSeleccionar.DefaultCellStyle.Alignment  = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;

            this.ColNombreDisp.HeaderText       = "Nombre";
            this.ColNombreDisp.Name             = "ColNombreDisp";
            this.ColNombreDisp.DataPropertyName  = "Apellidos_Nombre";
            this.ColNombreDisp.FillWeight       = 32;
            this.ColNombreDisp.ReadOnly         = true;

            this.ColCargoDisp.HeaderText       = "Cargo";
            this.ColCargoDisp.Name             = "ColCargoDisp";
            this.ColCargoDisp.DataPropertyName  = "Cargo";
            this.ColCargoDisp.FillWeight       = 24;
            this.ColCargoDisp.ReadOnly         = true;

            this.ColProcesoDisp.HeaderText       = "Proceso";
            this.ColProcesoDisp.Name             = "ColProcesoDisp";
            this.ColProcesoDisp.DataPropertyName  = "Proceso";
            this.ColProcesoDisp.FillWeight       = 20;
            this.ColProcesoDisp.ReadOnly         = true;

            this.ColCorreoDisp.HeaderText       = "Correo";
            this.ColCorreoDisp.Name             = "ColCorreoDisp";
            this.ColCorreoDisp.DataPropertyName  = "correo";
            this.ColCorreoDisp.FillWeight       = 28;
            this.ColCorreoDisp.ReadOnly         = true;

            // ─── grpExterno (Dock=Bottom, 55px) ─────────────────────────
            this.grpExterno.Controls.Add(this.BtAgregarExterno);
            this.grpExterno.Controls.Add(this.TxtCorreoExterno);
            this.grpExterno.Controls.Add(this.lblCorreoExt);
            this.grpExterno.Controls.Add(this.TxtNombreExterno);
            this.grpExterno.Controls.Add(this.lblNombreExt);
            this.grpExterno.BackColor = System.Drawing.Color.FromArgb(255, 252, 240);
            this.grpExterno.Dock      = System.Windows.Forms.DockStyle.Bottom;
            this.grpExterno.Font      = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.grpExterno.ForeColor = System.Drawing.Color.FromArgb(140, 100, 20);
            this.grpExterno.Height    = 55;
            this.grpExterno.Name      = "grpExterno";
            this.grpExterno.Padding   = new System.Windows.Forms.Padding(8, 2, 8, 4);
            this.grpExterno.Text      = "  Agregar correo externo (no registrado en el sistema)";

            this.lblNombreExt.AutoSize  = true;
            this.lblNombreExt.Font      = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblNombreExt.ForeColor = System.Drawing.Color.DimGray;
            this.lblNombreExt.Location  = new System.Drawing.Point(10, 28);
            this.lblNombreExt.Name      = "lblNombreExt";
            this.lblNombreExt.Text      = "Nombre:";

            this.TxtNombreExterno.Font     = new System.Drawing.Font("Segoe UI", 9F);
            this.TxtNombreExterno.Location = new System.Drawing.Point(68, 25);
            this.TxtNombreExterno.Name     = "TxtNombreExterno";
            this.TxtNombreExterno.Size     = new System.Drawing.Size(200, 23);
            this.TxtNombreExterno.TabIndex = 4;

            this.lblCorreoExt.AutoSize  = true;
            this.lblCorreoExt.Font      = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblCorreoExt.ForeColor = System.Drawing.Color.DimGray;
            this.lblCorreoExt.Location  = new System.Drawing.Point(280, 28);
            this.lblCorreoExt.Name      = "lblCorreoExt";
            this.lblCorreoExt.Text      = "Email:";

            this.TxtCorreoExterno.Font     = new System.Drawing.Font("Segoe UI", 9F);
            this.TxtCorreoExterno.Location = new System.Drawing.Point(320, 25);
            this.TxtCorreoExterno.Name     = "TxtCorreoExterno";
            this.TxtCorreoExterno.Size     = new System.Drawing.Size(260, 23);
            this.TxtCorreoExterno.TabIndex = 5;
            this.TxtCorreoExterno.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtCorreoExterno_KeyDown);

            this.BtAgregarExterno.BackColor  = System.Drawing.Color.FromArgb(140, 100, 20);
            this.BtAgregarExterno.FlatStyle  = System.Windows.Forms.FlatStyle.Flat;
            this.BtAgregarExterno.FlatAppearance.BorderSize = 0;
            this.BtAgregarExterno.Font       = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.BtAgregarExterno.ForeColor  = System.Drawing.Color.White;
            this.BtAgregarExterno.Location   = new System.Drawing.Point(588, 24);
            this.BtAgregarExterno.Name       = "BtAgregarExterno";
            this.BtAgregarExterno.Size       = new System.Drawing.Size(80, 25);
            this.BtAgregarExterno.TabIndex   = 6;
            this.BtAgregarExterno.Text       = "+ Agregar";
            this.BtAgregarExterno.UseVisualStyleBackColor = false;
            this.BtAgregarExterno.Cursor     = System.Windows.Forms.Cursors.Hand;
            this.BtAgregarExterno.Click     += new System.EventHandler(this.BtAgregarExterno_Click);

            // ─── panelSeleccion (Dock=Bottom, 58px) — seleccionados + botón Agregar ──
            //
            //  Layout con Dock para garantizar visibilidad del botón:
            //  ┌──────────────────────────────────────────┬───────────┐
            //  │ panelSeleccion                           │panelBotR  │
            //  │  LblSeleccionados + BtLimpiar            │ [Agregar] │
            //  │  TxtSeleccionados (Dock=Fill stretch)    │           │
            //  └──────────────────────────────────────────┴───────────┘
            //
            // panelBotonesRight (Dock=Right dentro de panelSeleccion) — contiene el botón Agregar
            this.panelBotonesRight.Controls.Add(this.BtAgregarFinal);
            this.panelBotonesRight.Dock      = System.Windows.Forms.DockStyle.Right;
            this.panelBotonesRight.Width      = 140;
            this.panelBotonesRight.BackColor  = System.Drawing.Color.FromArgb(235, 243, 250);
            this.panelBotonesRight.Name       = "panelBotonesRight";
            this.panelBotonesRight.Padding    = new System.Windows.Forms.Padding(6, 4, 8, 4);

            // panelSeleccion — contiene panelBotonesRight (Dock Right) + info de selección
            this.panelSeleccion.Controls.Add(this.TxtSeleccionados);   // index 0 → Dock=Fill (lo que sobre)
            this.panelSeleccion.Controls.Add(this.LblSeleccionados);   // index 1 → Dock=Top
            this.panelSeleccion.Controls.Add(this.BtLimpiar);          // index 2 → posicionado en LblSeleccionados
            this.panelSeleccion.Controls.Add(this.panelBotonesRight);  // index 3 → Dock=Right
            this.panelSeleccion.BackColor = System.Drawing.Color.FromArgb(235, 243, 250);
            this.panelSeleccion.Dock      = System.Windows.Forms.DockStyle.Bottom;
            this.panelSeleccion.Height    = 58;
            this.panelSeleccion.Name      = "panelSeleccion";
            this.panelSeleccion.Padding   = new System.Windows.Forms.Padding(4, 2, 0, 2);

            // LblSeleccionados (Dock=Top, 22px)
            this.LblSeleccionados.AutoSize  = false;
            this.LblSeleccionados.Dock      = System.Windows.Forms.DockStyle.Top;
            this.LblSeleccionados.Height    = 22;
            this.LblSeleccionados.Font      = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.LblSeleccionados.ForeColor = System.Drawing.Color.FromArgb(50, 100, 150);
            this.LblSeleccionados.Name      = "LblSeleccionados";
            this.LblSeleccionados.Text      = "  Seleccionados (0):";
            this.LblSeleccionados.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // TxtSeleccionados (Dock=Fill — ocupa todo el espacio restante)
            this.TxtSeleccionados.Dock       = System.Windows.Forms.DockStyle.Fill;
            this.TxtSeleccionados.BackColor  = System.Drawing.Color.FromArgb(235, 243, 250);
            this.TxtSeleccionados.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TxtSeleccionados.Font       = new System.Drawing.Font("Segoe UI", 8.25F);
            this.TxtSeleccionados.ForeColor  = System.Drawing.Color.Gray;
            this.TxtSeleccionados.Name       = "TxtSeleccionados";
            this.TxtSeleccionados.ReadOnly   = true;
            this.TxtSeleccionados.TabStop    = false;
            this.TxtSeleccionados.Text       = "(ningún destinatario seleccionado)";

            // BtLimpiar (posicionado absoluto junto al título, dentro de panelSeleccion)
            this.BtLimpiar.Anchor    = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.BtLimpiar.BackColor = System.Drawing.Color.Transparent;
            this.BtLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtLimpiar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(180, 60, 60);
            this.BtLimpiar.FlatAppearance.BorderSize  = 1;
            this.BtLimpiar.Font      = new System.Drawing.Font("Segoe UI", 7.5F);
            this.BtLimpiar.ForeColor = System.Drawing.Color.FromArgb(180, 60, 60);
            this.BtLimpiar.Location  = new System.Drawing.Point(180, 3);
            this.BtLimpiar.Name      = "BtLimpiar";
            this.BtLimpiar.Size      = new System.Drawing.Size(70, 20);
            this.BtLimpiar.TabIndex  = 7;
            this.BtLimpiar.Text      = "Limpiar";
            this.BtLimpiar.UseVisualStyleBackColor = false;
            this.BtLimpiar.Visible   = false;
            this.BtLimpiar.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.BtLimpiar.Click    += new System.EventHandler(this.BtLimpiar_Click);

            // BtAgregarFinal — botón principal VERDE, Dock=Fill dentro de panelBotonesRight
            this.BtAgregarFinal.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.BtAgregarFinal.BackColor  = System.Drawing.Color.FromArgb(40, 130, 80);
            this.BtAgregarFinal.FlatStyle  = System.Windows.Forms.FlatStyle.Flat;
            this.BtAgregarFinal.FlatAppearance.BorderSize = 0;
            this.BtAgregarFinal.Font       = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.BtAgregarFinal.ForeColor  = System.Drawing.Color.White;
            this.BtAgregarFinal.Name       = "BtAgregarFinal";
            this.BtAgregarFinal.TabIndex   = 8;
            this.BtAgregarFinal.Text       = "Agregar";
            this.BtAgregarFinal.UseVisualStyleBackColor = false;
            this.BtAgregarFinal.Cursor     = System.Windows.Forms.Cursors.Hand;
            this.BtAgregarFinal.Click     += new System.EventHandler(this.BtAgregarFinal_Click);

            // ─── Form ────────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(690, 520);
            this.Controls.Add(this.DgvDisponibles);
            this.Controls.Add(this.panelBusqueda);
            this.Controls.Add(this.grpExterno);
            this.Controls.Add(this.panelSeleccion);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.MinimumSize     = new System.Drawing.Size(600, 400);
            this.Name            = "FrmDestinatariosCorreo";
            this.ShowInTaskbar   = false;
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text            = "Gestión de Destinatarios del Correo";
            this.Icon            = System.Drawing.Icon.ExtractAssociatedIcon(
                                       System.Reflection.Assembly.GetExecutingAssembly().Location);
            this.Load           += new System.EventHandler(this.FrmDestinatariosCorreo_Load);

            this.panelBusqueda.ResumeLayout(false);
            this.panelBusqueda.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvDisponibles)).EndInit();
            this.grpExterno.ResumeLayout(false);
            this.grpExterno.PerformLayout();
            this.panelBotonesRight.ResumeLayout(false);
            this.panelSeleccion.ResumeLayout(false);
            this.panelSeleccion.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel              panelBusqueda;
        private System.Windows.Forms.Label              lblDisponibles;
        private System.Windows.Forms.Label              lblBuscar;
        private System.Windows.Forms.TextBox            TxtBuscar;
        private System.Windows.Forms.Button             BtBuscar;
        private System.Windows.Forms.Label              lblProceso;
        private System.Windows.Forms.ComboBox           CbProceso;
        private System.Windows.Forms.DataGridView       DgvDisponibles;
        private System.Windows.Forms.DataGridViewCheckBoxColumn  ColSeleccionar;
        private System.Windows.Forms.DataGridViewTextBoxColumn   ColNombreDisp;
        private System.Windows.Forms.DataGridViewTextBoxColumn   ColCargoDisp;
        private System.Windows.Forms.DataGridViewTextBoxColumn   ColProcesoDisp;
        private System.Windows.Forms.DataGridViewTextBoxColumn   ColCorreoDisp;
        private System.Windows.Forms.GroupBox           grpExterno;
        private System.Windows.Forms.Label              lblNombreExt;
        private System.Windows.Forms.TextBox            TxtNombreExterno;
        private System.Windows.Forms.Label              lblCorreoExt;
        private System.Windows.Forms.TextBox            TxtCorreoExterno;
        private System.Windows.Forms.Button             BtAgregarExterno;
        private System.Windows.Forms.Panel              panelSeleccion;
        private System.Windows.Forms.Panel              panelBotonesRight;
        private System.Windows.Forms.Label              LblSeleccionados;
        private System.Windows.Forms.TextBox            TxtSeleccionados;
        private System.Windows.Forms.Button             BtLimpiar;
        private System.Windows.Forms.Button             BtAgregarFinal;
    }
}
