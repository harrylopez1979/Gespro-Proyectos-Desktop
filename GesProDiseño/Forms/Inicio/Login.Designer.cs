namespace GesProDiseño.Forms.Inicio
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.lblVersion = new System.Windows.Forms.Label();
            this.lblAppName = new System.Windows.Forms.Label();
            this.pnlDecorLine = new System.Windows.Forms.Panel();
            this.lblSlogan = new System.Windows.Forms.Label();
            this.lblEmpresa = new System.Windows.Forms.Label();
            this.pnlGoldLine = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.lblCopyright = new System.Windows.Forms.Label();
            this.BtCancelar = new System.Windows.Forms.Button();
            this.BTAceptar = new System.Windows.Forms.Button();
            this.pnlBorderPass = new System.Windows.Forms.Panel();
            this.TxtContraseña = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlBorderUser = new System.Windows.Forms.Panel();
            this.TxtUsuario = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlLineaAzul = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblBienvenido = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlRight.SuspendLayout();
            this.pnlBorderPass.SuspendLayout();
            this.pnlBorderUser.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(32)))), ((int)(((byte)(65)))));
            this.pnlLeft.Controls.Add(this.lblVersion);
            this.pnlLeft.Controls.Add(this.lblAppName);
            this.pnlLeft.Controls.Add(this.pnlDecorLine);
            this.pnlLeft.Controls.Add(this.lblSlogan);
            this.pnlLeft.Controls.Add(this.lblEmpresa);
            this.pnlLeft.Controls.Add(this.pnlGoldLine);
            this.pnlLeft.Controls.Add(this.picLogo);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(245, 440);
            this.pnlLeft.TabIndex = 0;
            this.pnlLeft.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlLeft_Paint);
            // 
            // lblVersion
            // 
            this.lblVersion.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVersion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(125)))), ((int)(((byte)(165)))));
            this.lblVersion.Location = new System.Drawing.Point(42, 410);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(161, 18);
            this.lblVersion.TabIndex = 6;
            this.lblVersion.Text = "versión 2.1.0";
            // 
            // lblAppName
            // 
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAppName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.lblAppName.Location = new System.Drawing.Point(42, 252);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Size = new System.Drawing.Size(161, 18);
            this.lblAppName.TabIndex = 5;
            this.lblAppName.Text = "GESPRODISEÑO";
            // 
            // pnlDecorLine
            // 
            this.pnlDecorLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(130)))));
            this.pnlDecorLine.Location = new System.Drawing.Point(42, 238);
            this.pnlDecorLine.Name = "pnlDecorLine";
            this.pnlDecorLine.Size = new System.Drawing.Size(161, 1);
            this.pnlDecorLine.TabIndex = 4;
            // 
            // lblSlogan
            // 
            this.lblSlogan.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSlogan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(185)))), ((int)(((byte)(220)))));
            this.lblSlogan.Location = new System.Drawing.Point(42, 188);
            this.lblSlogan.Name = "lblSlogan";
            this.lblSlogan.Size = new System.Drawing.Size(161, 38);
            this.lblSlogan.TabIndex = 3;
            this.lblSlogan.Text = "Gestión Integral\nde Proyectos";
            // 
            // lblEmpresa
            // 
            this.lblEmpresa.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmpresa.ForeColor = System.Drawing.Color.White;
            this.lblEmpresa.Location = new System.Drawing.Point(42, 124);
            this.lblEmpresa.Name = "lblEmpresa";
            this.lblEmpresa.Size = new System.Drawing.Size(189, 54);
            this.lblEmpresa.TabIndex = 2;
            this.lblEmpresa.Text = "CMA\nIngeniería y Construcción";
            this.lblEmpresa.Click += new System.EventHandler(this.lblEmpresa_Click);
            // 
            // pnlGoldLine
            // 
            this.pnlGoldLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(160)))), ((int)(((byte)(23)))));
            this.pnlGoldLine.Location = new System.Drawing.Point(42, 110);
            this.pnlGoldLine.Name = "pnlGoldLine";
            this.pnlGoldLine.Size = new System.Drawing.Size(161, 2);
            this.pnlGoldLine.TabIndex = 1;
            // 
            // picLogo
            // 
            this.picLogo.Image = global::GesProDiseño.Properties.Resources.CMALOGO;
            this.picLogo.Location = new System.Drawing.Point(42, 42);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(161, 50);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.Controls.Add(this.lblCopyright);
            this.pnlRight.Controls.Add(this.BtCancelar);
            this.pnlRight.Controls.Add(this.BTAceptar);
            this.pnlRight.Controls.Add(this.pnlBorderPass);
            this.pnlRight.Controls.Add(this.label2);
            this.pnlRight.Controls.Add(this.pnlBorderUser);
            this.pnlRight.Controls.Add(this.label1);
            this.pnlRight.Controls.Add(this.pnlLineaAzul);
            this.pnlRight.Controls.Add(this.lblSubtitulo);
            this.pnlRight.Controls.Add(this.lblBienvenido);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(245, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(455, 440);
            this.pnlRight.TabIndex = 1;
            // 
            // lblCopyright
            // 
            this.lblCopyright.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCopyright.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(178)))), ((int)(((byte)(190)))));
            this.lblCopyright.Location = new System.Drawing.Point(50, 410);
            this.lblCopyright.Name = "lblCopyright";
            this.lblCopyright.Size = new System.Drawing.Size(355, 18);
            this.lblCopyright.TabIndex = 7;
            // 
            // BtCancelar
            // 
            this.BtCancelar.BackColor = System.Drawing.Color.White;
            this.BtCancelar.FlatAppearance.BorderSize = 0;
            this.BtCancelar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(248)))));
            this.BtCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtCancelar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtCancelar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(112)))), ((int)(((byte)(130)))));
            this.BtCancelar.Location = new System.Drawing.Point(50, 356);
            this.BtCancelar.Name = "BtCancelar";
            this.BtCancelar.Size = new System.Drawing.Size(355, 28);
            this.BtCancelar.TabIndex = 4;
            this.BtCancelar.Text = "Cancelar";
            this.BtCancelar.UseVisualStyleBackColor = false;
            this.BtCancelar.Click += new System.EventHandler(this.BtCancelar_Click);
            // 
            // BTAceptar
            // 
            this.BTAceptar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(32)))), ((int)(((byte)(65)))));
            this.BTAceptar.FlatAppearance.BorderSize = 0;
            this.BTAceptar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(20)))), ((int)(((byte)(48)))));
            this.BTAceptar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(55)))), ((int)(((byte)(112)))));
            this.BTAceptar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTAceptar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTAceptar.ForeColor = System.Drawing.Color.White;
            this.BTAceptar.Location = new System.Drawing.Point(50, 296);
            this.BTAceptar.Name = "BTAceptar";
            this.BTAceptar.Size = new System.Drawing.Size(355, 46);
            this.BTAceptar.TabIndex = 3;
            this.BTAceptar.Text = "INGRESAR";
            this.BTAceptar.UseVisualStyleBackColor = false;
            this.BTAceptar.Click += new System.EventHandler(this.BTAceptar_Click);
            // 
            // pnlBorderPass
            // 
            this.pnlBorderPass.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(200)))), ((int)(((byte)(228)))));
            this.pnlBorderPass.Controls.Add(this.TxtContraseña);
            this.pnlBorderPass.Location = new System.Drawing.Point(50, 228);
            this.pnlBorderPass.Name = "pnlBorderPass";
            this.pnlBorderPass.Padding = new System.Windows.Forms.Padding(1);
            this.pnlBorderPass.Size = new System.Drawing.Size(355, 38);
            this.pnlBorderPass.TabIndex = 6;
            // 
            // TxtContraseña
            // 
            this.TxtContraseña.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.TxtContraseña.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TxtContraseña.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TxtContraseña.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtContraseña.Location = new System.Drawing.Point(1, 1);
            this.TxtContraseña.Name = "TxtContraseña";
            this.TxtContraseña.PasswordChar = '*';
            this.TxtContraseña.Size = new System.Drawing.Size(353, 19);
            this.TxtContraseña.TabIndex = 2;
            this.TxtContraseña.Enter += new System.EventHandler(this.Campo_Enter);
            this.TxtContraseña.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtContraseña_KeyDown);
            this.TxtContraseña.Leave += new System.EventHandler(this.Campo_Leave);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(32)))), ((int)(((byte)(65)))));
            this.label2.Location = new System.Drawing.Point(50, 210);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "CONTRASEÑA";
            // 
            // pnlBorderUser
            // 
            this.pnlBorderUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(200)))), ((int)(((byte)(228)))));
            this.pnlBorderUser.Controls.Add(this.TxtUsuario);
            this.pnlBorderUser.Location = new System.Drawing.Point(50, 158);
            this.pnlBorderUser.Name = "pnlBorderUser";
            this.pnlBorderUser.Padding = new System.Windows.Forms.Padding(1);
            this.pnlBorderUser.Size = new System.Drawing.Size(355, 38);
            this.pnlBorderUser.TabIndex = 4;
            // 
            // TxtUsuario
            // 
            this.TxtUsuario.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.TxtUsuario.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TxtUsuario.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TxtUsuario.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtUsuario.Location = new System.Drawing.Point(1, 1);
            this.TxtUsuario.Name = "TxtUsuario";
            this.TxtUsuario.Size = new System.Drawing.Size(353, 19);
            this.TxtUsuario.TabIndex = 1;
            this.TxtUsuario.Enter += new System.EventHandler(this.Campo_Enter);
            this.TxtUsuario.Leave += new System.EventHandler(this.Campo_Leave);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(32)))), ((int)(((byte)(65)))));
            this.label1.Location = new System.Drawing.Point(50, 140);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "USUARIO";
            // 
            // pnlLineaAzul
            // 
            this.pnlLineaAzul.BackColor = System.Drawing.Color.SteelBlue;
            this.pnlLineaAzul.Location = new System.Drawing.Point(50, 118);
            this.pnlLineaAzul.Name = "pnlLineaAzul";
            this.pnlLineaAzul.Size = new System.Drawing.Size(355, 2);
            this.pnlLineaAzul.TabIndex = 2;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(112)))), ((int)(((byte)(130)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(50, 90);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(355, 20);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Inicie sesión para acceder al sistema";
            // 
            // lblBienvenido
            // 
            this.lblBienvenido.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBienvenido.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(32)))), ((int)(((byte)(65)))));
            this.lblBienvenido.Location = new System.Drawing.Point(50, 50);
            this.lblBienvenido.Name = "lblBienvenido";
            this.lblBienvenido.Size = new System.Drawing.Size(355, 40);
            this.lblBienvenido.TabIndex = 0;
            this.lblBienvenido.Text = "Bienvenido";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(700, 440);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlLeft);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GesProDiseño — CMA Ingeniería y Construcción";
            this.Load += new System.EventHandler(this.Login_Load);
            this.pnlLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlRight.ResumeLayout(false);
            this.pnlRight.PerformLayout();
            this.pnlBorderPass.ResumeLayout(false);
            this.pnlBorderPass.PerformLayout();
            this.pnlBorderUser.ResumeLayout(false);
            this.pnlBorderUser.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel         pnlLeft;
        private System.Windows.Forms.PictureBox    picLogo;
        private System.Windows.Forms.Panel         pnlGoldLine;
        private System.Windows.Forms.Label         lblEmpresa;
        private System.Windows.Forms.Label         lblSlogan;
        private System.Windows.Forms.Panel         pnlDecorLine;
        private System.Windows.Forms.Label         lblAppName;
        private System.Windows.Forms.Label         lblVersion;
        private System.Windows.Forms.Panel         pnlRight;
        private System.Windows.Forms.Label         lblBienvenido;
        private System.Windows.Forms.Label         lblSubtitulo;
        private System.Windows.Forms.Panel         pnlLineaAzul;
        private System.Windows.Forms.Label         label1;
        private System.Windows.Forms.Panel         pnlBorderUser;
        private System.Windows.Forms.TextBox       TxtUsuario;
        private System.Windows.Forms.Label         label2;
        private System.Windows.Forms.Panel         pnlBorderPass;
        private System.Windows.Forms.TextBox       TxtContraseña;
        private System.Windows.Forms.Button        BTAceptar;
        private System.Windows.Forms.Button        BtCancelar;
        private System.Windows.Forms.Label         lblCopyright;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}
