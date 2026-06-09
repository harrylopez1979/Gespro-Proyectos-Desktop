namespace GesProDiseño.Forms.Proyectos
{
    partial class FrmCrearContactoProyecto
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
            this.components = new System.ComponentModel.Container();

            this.panelHeader       = new System.Windows.Forms.Panel();
            this.lblTitulo         = new System.Windows.Forms.Label();
            this.lblSubtitulo      = new System.Windows.Forms.Label();
            this.panelContenido    = new System.Windows.Forms.Panel();
            this.lblRazonSocial    = new System.Windows.Forms.Label();
            this.TxtRazonSocial    = new System.Windows.Forms.TextBox();
            this.lblNombre         = new System.Windows.Forms.Label();
            this.TxtNombre         = new System.Windows.Forms.TextBox();
            this.lblApellido       = new System.Windows.Forms.Label();
            this.TxtApellido       = new System.Windows.Forms.TextBox();
            this.lblCargo          = new System.Windows.Forms.Label();
            this.TxtCargo          = new System.Windows.Forms.TextBox();
            this.lblTelefono       = new System.Windows.Forms.Label();
            this.TxtTelefono       = new System.Windows.Forms.TextBox();
            this.lblEmail          = new System.Windows.Forms.Label();
            this.TxtEmail          = new System.Windows.Forms.TextBox();
            this.panelFooter       = new System.Windows.Forms.Panel();
            this.BtGuardar         = new System.Windows.Forms.Button();
            this.BtCancelar        = new System.Windows.Forms.Button();
            this.errorProvider1    = new System.Windows.Forms.ErrorProvider(this.components);

            this.panelHeader.SuspendLayout();
            this.panelContenido.SuspendLayout();
            this.panelFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();

            // ─── panelHeader (Dock=Top, 60px) ────────────────────────────
            this.panelHeader.Controls.Add(this.lblSubtitulo);
            this.panelHeader.Controls.Add(this.lblTitulo);
            this.panelHeader.BackColor = System.Drawing.Color.SteelBlue;
            this.panelHeader.Dock      = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height    = 60;
            this.panelHeader.Name      = "panelHeader";
            this.panelHeader.Padding   = new System.Windows.Forms.Padding(16, 8, 16, 8);

            this.lblTitulo.AutoSize  = true;
            this.lblTitulo.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location  = new System.Drawing.Point(16, 6);
            this.lblTitulo.Name      = "lblTitulo";
            this.lblTitulo.Text      = "Nuevo Contacto";

            this.lblSubtitulo.AutoSize  = true;
            this.lblSubtitulo.Font      = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(200, 220, 240);
            this.lblSubtitulo.Location  = new System.Drawing.Point(16, 35);
            this.lblSubtitulo.Name      = "lblSubtitulo";
            this.lblSubtitulo.Text      = "Complete los datos del contacto para el cliente seleccionado";

            // ─── panelFooter (Dock=Bottom, 55px) ─────────────────────────
            this.panelFooter.Controls.Add(this.BtCancelar);
            this.panelFooter.Controls.Add(this.BtGuardar);
            this.panelFooter.BackColor = System.Drawing.Color.FromArgb(240, 244, 249);
            this.panelFooter.Dock      = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Height    = 55;
            this.panelFooter.Name      = "panelFooter";
            this.panelFooter.Padding   = new System.Windows.Forms.Padding(8);

            this.BtGuardar.Anchor    = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.BtGuardar.BackColor = System.Drawing.Color.FromArgb(40, 130, 80);
            this.BtGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtGuardar.FlatAppearance.BorderSize = 0;
            this.BtGuardar.Font      = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.BtGuardar.ForeColor = System.Drawing.Color.White;
            this.BtGuardar.Location  = new System.Drawing.Point(260, 10);
            this.BtGuardar.Name      = "BtGuardar";
            this.BtGuardar.Size      = new System.Drawing.Size(120, 35);
            this.BtGuardar.TabIndex  = 7;
            this.BtGuardar.Text      = "Guardar";
            this.BtGuardar.UseVisualStyleBackColor = false;
            this.BtGuardar.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.BtGuardar.Click    += new System.EventHandler(this.BtGuardar_Click);

            this.BtCancelar.Anchor    = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.BtCancelar.BackColor = System.Drawing.Color.White;
            this.BtCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtCancelar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(180, 180, 180);
            this.BtCancelar.FlatAppearance.BorderSize  = 1;
            this.BtCancelar.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.BtCancelar.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.BtCancelar.Location  = new System.Drawing.Point(390, 10);
            this.BtCancelar.Name      = "BtCancelar";
            this.BtCancelar.Size      = new System.Drawing.Size(100, 35);
            this.BtCancelar.TabIndex  = 8;
            this.BtCancelar.Text      = "Cancelar";
            this.BtCancelar.UseVisualStyleBackColor = false;
            this.BtCancelar.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.BtCancelar.Click    += new System.EventHandler(this.BtCancelar_Click);

            // ─── panelContenido (Dock=Fill) ──────────────────────────────
            this.panelContenido.Controls.Add(this.TxtEmail);
            this.panelContenido.Controls.Add(this.lblEmail);
            this.panelContenido.Controls.Add(this.TxtTelefono);
            this.panelContenido.Controls.Add(this.lblTelefono);
            this.panelContenido.Controls.Add(this.TxtCargo);
            this.panelContenido.Controls.Add(this.lblCargo);
            this.panelContenido.Controls.Add(this.TxtApellido);
            this.panelContenido.Controls.Add(this.lblApellido);
            this.panelContenido.Controls.Add(this.TxtNombre);
            this.panelContenido.Controls.Add(this.lblNombre);
            this.panelContenido.Controls.Add(this.TxtRazonSocial);
            this.panelContenido.Controls.Add(this.lblRazonSocial);
            this.panelContenido.BackColor = System.Drawing.Color.White;
            this.panelContenido.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.panelContenido.Name      = "panelContenido";
            this.panelContenido.Padding   = new System.Windows.Forms.Padding(20, 16, 20, 8);

            // --- Razón Social (solo lectura) ---
            this.lblRazonSocial.AutoSize  = true;
            this.lblRazonSocial.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRazonSocial.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblRazonSocial.Location  = new System.Drawing.Point(20, 20);
            this.lblRazonSocial.Name      = "lblRazonSocial";
            this.lblRazonSocial.Text      = "Cliente:";

            this.TxtRazonSocial.Font      = new System.Drawing.Font("Segoe UI", 9.5F);
            this.TxtRazonSocial.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.TxtRazonSocial.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.TxtRazonSocial.Location  = new System.Drawing.Point(120, 17);
            this.TxtRazonSocial.Name      = "TxtRazonSocial";
            this.TxtRazonSocial.ReadOnly  = true;
            this.TxtRazonSocial.Size      = new System.Drawing.Size(360, 24);
            this.TxtRazonSocial.TabStop   = false;

            // --- Nombre ---
            this.lblNombre.AutoSize  = true;
            this.lblNombre.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNombre.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblNombre.Location  = new System.Drawing.Point(20, 58);
            this.lblNombre.Name      = "lblNombre";
            this.lblNombre.Text      = "Nombre: *";

            this.TxtNombre.Font     = new System.Drawing.Font("Segoe UI", 9.5F);
            this.TxtNombre.Location = new System.Drawing.Point(120, 55);
            this.TxtNombre.Name     = "TxtNombre";
            this.TxtNombre.Size     = new System.Drawing.Size(360, 24);
            this.TxtNombre.TabIndex = 1;

            // --- Apellido ---
            this.lblApellido.AutoSize  = true;
            this.lblApellido.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblApellido.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblApellido.Location  = new System.Drawing.Point(20, 96);
            this.lblApellido.Name      = "lblApellido";
            this.lblApellido.Text      = "Apellido: *";

            this.TxtApellido.Font     = new System.Drawing.Font("Segoe UI", 9.5F);
            this.TxtApellido.Location = new System.Drawing.Point(120, 93);
            this.TxtApellido.Name     = "TxtApellido";
            this.TxtApellido.Size     = new System.Drawing.Size(360, 24);
            this.TxtApellido.TabIndex = 2;

            // --- Cargo ---
            this.lblCargo.AutoSize  = true;
            this.lblCargo.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCargo.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblCargo.Location  = new System.Drawing.Point(20, 134);
            this.lblCargo.Name      = "lblCargo";
            this.lblCargo.Text      = "Cargo: *";

            this.TxtCargo.Font     = new System.Drawing.Font("Segoe UI", 9.5F);
            this.TxtCargo.Location = new System.Drawing.Point(120, 131);
            this.TxtCargo.Name     = "TxtCargo";
            this.TxtCargo.Size     = new System.Drawing.Size(360, 24);
            this.TxtCargo.TabIndex = 3;

            // --- Teléfono ---
            this.lblTelefono.AutoSize  = true;
            this.lblTelefono.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTelefono.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblTelefono.Location  = new System.Drawing.Point(20, 172);
            this.lblTelefono.Name      = "lblTelefono";
            this.lblTelefono.Text      = "Teléfono: *";

            this.TxtTelefono.Font     = new System.Drawing.Font("Segoe UI", 9.5F);
            this.TxtTelefono.Location = new System.Drawing.Point(120, 169);
            this.TxtTelefono.Name     = "TxtTelefono";
            this.TxtTelefono.Size     = new System.Drawing.Size(200, 24);
            this.TxtTelefono.TabIndex = 4;

            // --- Email ---
            this.lblEmail.AutoSize  = true;
            this.lblEmail.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblEmail.Location  = new System.Drawing.Point(20, 210);
            this.lblEmail.Name      = "lblEmail";
            this.lblEmail.Text      = "Email: *";

            this.TxtEmail.Font     = new System.Drawing.Font("Segoe UI", 9.5F);
            this.TxtEmail.Location = new System.Drawing.Point(120, 207);
            this.TxtEmail.Name     = "TxtEmail";
            this.TxtEmail.Size     = new System.Drawing.Size(360, 24);
            this.TxtEmail.TabIndex = 5;

            // ─── errorProvider1 ──────────────────────────────────────────
            this.errorProvider1.ContainerControl = this;
            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;

            // ─── Form ────────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(520, 360);
            this.Controls.Add(this.panelContenido);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.Name            = "FrmCrearContactoProyecto";
            this.ShowInTaskbar   = false;
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text            = "Nuevo Contacto";
            this.Icon            = System.Drawing.Icon.ExtractAssociatedIcon(
                                       System.Reflection.Assembly.GetExecutingAssembly().Location);
            this.Load           += new System.EventHandler(this.FrmCrearContactoProyecto_Load);

            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelContenido.ResumeLayout(false);
            this.panelContenido.PerformLayout();
            this.panelFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel          panelHeader;
        private System.Windows.Forms.Label          lblTitulo;
        private System.Windows.Forms.Label          lblSubtitulo;
        private System.Windows.Forms.Panel          panelContenido;
        private System.Windows.Forms.Label          lblRazonSocial;
        private System.Windows.Forms.TextBox        TxtRazonSocial;
        private System.Windows.Forms.Label          lblNombre;
        private System.Windows.Forms.TextBox        TxtNombre;
        private System.Windows.Forms.Label          lblApellido;
        private System.Windows.Forms.TextBox        TxtApellido;
        private System.Windows.Forms.Label          lblCargo;
        private System.Windows.Forms.TextBox        TxtCargo;
        private System.Windows.Forms.Label          lblTelefono;
        private System.Windows.Forms.TextBox        TxtTelefono;
        private System.Windows.Forms.Label          lblEmail;
        private System.Windows.Forms.TextBox        TxtEmail;
        private System.Windows.Forms.Panel          panelFooter;
        private System.Windows.Forms.Button         BtGuardar;
        private System.Windows.Forms.Button         BtCancelar;
        private System.Windows.Forms.ErrorProvider  errorProvider1;
    }
}
