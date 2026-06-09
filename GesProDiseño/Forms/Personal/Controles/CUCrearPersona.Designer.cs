namespace GesProDiseño.Forms.Personal.Controles
{
    partial class CUCrearPersona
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
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.TsBtCrear = new System.Windows.Forms.ToolStripButton();
            this.TsBtLimpiar = new System.Windows.Forms.ToolStripButton();
            this.label1 = new System.Windows.Forms.Label();
            this.lblProceso = new System.Windows.Forms.Label();
            this.CbProceso = new System.Windows.Forms.ComboBox();
            this.lblCargo = new System.Windows.Forms.Label();
            this.CbCargo = new System.Windows.Forms.ComboBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.TxtNombre = new System.Windows.Forms.TextBox();
            this.lblCedula = new System.Windows.Forms.Label();
            this.TxtCedula = new System.Windows.Forms.TextBox();
            this.lblCelular = new System.Windows.Forms.Label();
            this.TxtCelular = new System.Windows.Forms.TextBox();
            this.lblEps = new System.Windows.Forms.Label();
            this.TxtEps = new System.Windows.Forms.TextBox();
            this.lblArp = new System.Windows.Forms.Label();
            this.TxtArp = new System.Windows.Forms.TextBox();
            this.lblAfp = new System.Windows.Forms.Label();
            this.TxtAfp = new System.Windows.Forms.TextBox();
            this.lblDireccion = new System.Windows.Forms.Label();
            this.TxtDireccion = new System.Windows.Forms.TextBox();
            this.lblContacto = new System.Windows.Forms.Label();
            this.TxtContacto = new System.Windows.Forms.TextBox();
            this.lblTelContacto = new System.Windows.Forms.Label();
            this.TxtTelContacto = new System.Windows.Forms.TextBox();
            this.lblContacto2 = new System.Windows.Forms.Label();
            this.TxtContacto2 = new System.Windows.Forms.TextBox();
            this.lblTelContacto2 = new System.Windows.Forms.Label();
            this.TxtTelContacto2 = new System.Windows.Forms.TextBox();
            this.lblEstadoCivil = new System.Windows.Forms.Label();
            this.CbEstadoCivil = new System.Windows.Forms.ComboBox();
            this.lblFechaNacimiento = new System.Windows.Forms.Label();
            this.DtFechaNacimiento = new System.Windows.Forms.DateTimePicker();
            this.ChkFechaNacimiento = new System.Windows.Forms.CheckBox();
            this.lblRH = new System.Windows.Forms.Label();
            this.CbRH = new System.Windows.Forms.ComboBox();
            this.lblFechaIngreso = new System.Windows.Forms.Label();
            this.DtFechaIngreso = new System.Windows.Forms.DateTimePicker();
            this.ChkFechaIngreso = new System.Windows.Forms.CheckBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.toolStrip1.SuspendLayout();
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
            this.panel1.Size = new System.Drawing.Size(900, 620);
            this.panel1.TabIndex = 0;
            //
            // panel3
            //
            this.panel3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel3.AutoScroll = true;
            this.panel3.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panel3.Controls.Add(this.ChkFechaIngreso);
            this.panel3.Controls.Add(this.DtFechaIngreso);
            this.panel3.Controls.Add(this.lblFechaIngreso);
            this.panel3.Controls.Add(this.CbRH);
            this.panel3.Controls.Add(this.lblRH);
            this.panel3.Controls.Add(this.ChkFechaNacimiento);
            this.panel3.Controls.Add(this.DtFechaNacimiento);
            this.panel3.Controls.Add(this.lblFechaNacimiento);
            this.panel3.Controls.Add(this.CbEstadoCivil);
            this.panel3.Controls.Add(this.lblEstadoCivil);
            this.panel3.Controls.Add(this.TxtTelContacto2);
            this.panel3.Controls.Add(this.lblTelContacto2);
            this.panel3.Controls.Add(this.TxtContacto2);
            this.panel3.Controls.Add(this.lblContacto2);
            this.panel3.Controls.Add(this.TxtTelContacto);
            this.panel3.Controls.Add(this.lblTelContacto);
            this.panel3.Controls.Add(this.TxtContacto);
            this.panel3.Controls.Add(this.lblContacto);
            this.panel3.Controls.Add(this.TxtDireccion);
            this.panel3.Controls.Add(this.lblDireccion);
            this.panel3.Controls.Add(this.TxtAfp);
            this.panel3.Controls.Add(this.lblAfp);
            this.panel3.Controls.Add(this.TxtArp);
            this.panel3.Controls.Add(this.lblArp);
            this.panel3.Controls.Add(this.TxtEps);
            this.panel3.Controls.Add(this.lblEps);
            this.panel3.Controls.Add(this.TxtCelular);
            this.panel3.Controls.Add(this.lblCelular);
            this.panel3.Controls.Add(this.TxtCedula);
            this.panel3.Controls.Add(this.lblCedula);
            this.panel3.Controls.Add(this.TxtNombre);
            this.panel3.Controls.Add(this.lblNombre);
            this.panel3.Controls.Add(this.CbCargo);
            this.panel3.Controls.Add(this.lblCargo);
            this.panel3.Controls.Add(this.CbProceso);
            this.panel3.Controls.Add(this.lblProceso);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.toolStrip1);
            this.panel3.Location = new System.Drawing.Point(6, 12);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(880, 592);
            this.panel3.TabIndex = 3;
            //
            // toolStrip1
            //
            this.toolStrip1.BackColor = System.Drawing.Color.SteelBlue;
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TsBtCrear,
            this.TsBtLimpiar});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(880, 25);
            this.toolStrip1.TabIndex = 0;
            //
            // TsBtCrear
            //
            this.TsBtCrear.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.TsBtCrear.Image = global::GesProDiseño.Properties.Resources.add;
            this.TsBtCrear.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TsBtCrear.Name = "TsBtCrear";
            this.TsBtCrear.Size = new System.Drawing.Size(23, 22);
            this.TsBtCrear.Text = "Crear Persona";
            this.TsBtCrear.Click += new System.EventHandler(this.TsBtCrear_Click);
            //
            // TsBtLimpiar
            //
            this.TsBtLimpiar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.TsBtLimpiar.Image = global::GesProDiseño.Properties.Resources.draw_eraser;
            this.TsBtLimpiar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TsBtLimpiar.Name = "TsBtLimpiar";
            this.TsBtLimpiar.Size = new System.Drawing.Size(23, 22);
            this.TsBtLimpiar.Text = "Limpiar campos";
            this.TsBtLimpiar.Click += new System.EventHandler(this.TsBtLimpiar_Click);
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.Location = new System.Drawing.Point(10, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Crear Persona";
            //
            // lblProceso
            //
            this.lblProceso.AutoSize = true;
            this.lblProceso.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblProceso.ForeColor = System.Drawing.Color.DimGray;
            this.lblProceso.Location = new System.Drawing.Point(20, 70);
            this.lblProceso.Name = "lblProceso";
            this.lblProceso.Size = new System.Drawing.Size(57, 13);
            this.lblProceso.TabIndex = 2;
            this.lblProceso.Text = "Proceso:";
            //
            // CbProceso
            //
            this.CbProceso.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CbProceso.FormattingEnabled = true;
            this.CbProceso.Location = new System.Drawing.Point(160, 67);
            this.CbProceso.Name = "CbProceso";
            this.CbProceso.Size = new System.Drawing.Size(310, 21);
            this.CbProceso.TabIndex = 3;
            this.CbProceso.SelectedIndexChanged += new System.EventHandler(this.CbProceso_SelectedIndexChanged);
            //
            // lblCargo
            //
            this.lblCargo.AutoSize = true;
            this.lblCargo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblCargo.ForeColor = System.Drawing.Color.DimGray;
            this.lblCargo.Location = new System.Drawing.Point(20, 100);
            this.lblCargo.Name = "lblCargo";
            this.lblCargo.Size = new System.Drawing.Size(43, 13);
            this.lblCargo.TabIndex = 4;
            this.lblCargo.Text = "Cargo:";
            //
            // CbCargo
            //
            this.CbCargo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CbCargo.FormattingEnabled = true;
            this.CbCargo.Location = new System.Drawing.Point(160, 97);
            this.CbCargo.Name = "CbCargo";
            this.CbCargo.Size = new System.Drawing.Size(310, 21);
            this.CbCargo.TabIndex = 5;
            //
            // lblNombre
            //
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblNombre.ForeColor = System.Drawing.Color.DimGray;
            this.lblNombre.Location = new System.Drawing.Point(20, 140);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(120, 13);
            this.lblNombre.TabIndex = 6;
            this.lblNombre.Text = "Apellidos y Nombre:";
            //
            // TxtNombre
            //
            this.TxtNombre.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.TxtNombre.Location = new System.Drawing.Point(160, 137);
            this.TxtNombre.MaxLength = 255;
            this.TxtNombre.Name = "TxtNombre";
            this.TxtNombre.Size = new System.Drawing.Size(310, 20);
            this.TxtNombre.TabIndex = 7;
            //
            // lblCedula
            //
            this.lblCedula.AutoSize = true;
            this.lblCedula.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblCedula.ForeColor = System.Drawing.Color.DimGray;
            this.lblCedula.Location = new System.Drawing.Point(20, 170);
            this.lblCedula.Name = "lblCedula";
            this.lblCedula.Size = new System.Drawing.Size(52, 13);
            this.lblCedula.TabIndex = 8;
            this.lblCedula.Text = "Cedula:";
            //
            // TxtCedula
            //
            this.TxtCedula.Location = new System.Drawing.Point(160, 167);
            this.TxtCedula.MaxLength = 20;
            this.TxtCedula.Name = "TxtCedula";
            this.TxtCedula.Size = new System.Drawing.Size(200, 20);
            this.TxtCedula.TabIndex = 9;
            //
            // lblCelular
            //
            this.lblCelular.AutoSize = true;
            this.lblCelular.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblCelular.ForeColor = System.Drawing.Color.DimGray;
            this.lblCelular.Location = new System.Drawing.Point(20, 200);
            this.lblCelular.Name = "lblCelular";
            this.lblCelular.Size = new System.Drawing.Size(51, 13);
            this.lblCelular.TabIndex = 10;
            this.lblCelular.Text = "Celular:";
            //
            // TxtCelular
            //
            this.TxtCelular.Location = new System.Drawing.Point(160, 197);
            this.TxtCelular.MaxLength = 255;
            this.TxtCelular.Name = "TxtCelular";
            this.TxtCelular.Size = new System.Drawing.Size(200, 20);
            this.TxtCelular.TabIndex = 11;
            //
            // lblEps
            //
            this.lblEps.AutoSize = true;
            this.lblEps.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblEps.ForeColor = System.Drawing.Color.DimGray;
            this.lblEps.Location = new System.Drawing.Point(20, 230);
            this.lblEps.Name = "lblEps";
            this.lblEps.Size = new System.Drawing.Size(33, 13);
            this.lblEps.TabIndex = 12;
            this.lblEps.Text = "EPS:";
            //
            // TxtEps
            //
            this.TxtEps.Location = new System.Drawing.Point(160, 227);
            this.TxtEps.MaxLength = 255;
            this.TxtEps.Name = "TxtEps";
            this.TxtEps.Size = new System.Drawing.Size(310, 20);
            this.TxtEps.TabIndex = 13;
            //
            // lblArp
            //
            this.lblArp.AutoSize = true;
            this.lblArp.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblArp.ForeColor = System.Drawing.Color.DimGray;
            this.lblArp.Location = new System.Drawing.Point(20, 260);
            this.lblArp.Name = "lblArp";
            this.lblArp.Size = new System.Drawing.Size(34, 13);
            this.lblArp.TabIndex = 14;
            this.lblArp.Text = "ARL:";
            //
            // TxtArp
            //
            this.TxtArp.Location = new System.Drawing.Point(160, 257);
            this.TxtArp.MaxLength = 255;
            this.TxtArp.Name = "TxtArp";
            this.TxtArp.Size = new System.Drawing.Size(310, 20);
            this.TxtArp.TabIndex = 15;
            //
            // lblAfp
            //
            this.lblAfp.AutoSize = true;
            this.lblAfp.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblAfp.ForeColor = System.Drawing.Color.DimGray;
            this.lblAfp.Location = new System.Drawing.Point(20, 290);
            this.lblAfp.Name = "lblAfp";
            this.lblAfp.Size = new System.Drawing.Size(32, 13);
            this.lblAfp.TabIndex = 16;
            this.lblAfp.Text = "AFP:";
            //
            // TxtAfp
            //
            this.TxtAfp.Location = new System.Drawing.Point(160, 287);
            this.TxtAfp.MaxLength = 255;
            this.TxtAfp.Name = "TxtAfp";
            this.TxtAfp.Size = new System.Drawing.Size(310, 20);
            this.TxtAfp.TabIndex = 17;
            //
            // lblDireccion
            //
            this.lblDireccion.AutoSize = true;
            this.lblDireccion.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblDireccion.ForeColor = System.Drawing.Color.DimGray;
            this.lblDireccion.Location = new System.Drawing.Point(20, 320);
            this.lblDireccion.Name = "lblDireccion";
            this.lblDireccion.Size = new System.Drawing.Size(64, 13);
            this.lblDireccion.TabIndex = 18;
            this.lblDireccion.Text = "Direccion:";
            //
            // TxtDireccion
            //
            this.TxtDireccion.Location = new System.Drawing.Point(160, 317);
            this.TxtDireccion.MaxLength = 255;
            this.TxtDireccion.Name = "TxtDireccion";
            this.TxtDireccion.Size = new System.Drawing.Size(310, 20);
            this.TxtDireccion.TabIndex = 19;
            //
            // lblContacto
            //
            this.lblContacto.AutoSize = true;
            this.lblContacto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblContacto.ForeColor = System.Drawing.Color.DimGray;
            this.lblContacto.Location = new System.Drawing.Point(500, 140);
            this.lblContacto.Name = "lblContacto";
            this.lblContacto.Size = new System.Drawing.Size(83, 13);
            this.lblContacto.TabIndex = 20;
            this.lblContacto.Text = "Contacto Em:";
            //
            // TxtContacto
            //
            this.TxtContacto.Location = new System.Drawing.Point(600, 137);
            this.TxtContacto.MaxLength = 255;
            this.TxtContacto.Name = "TxtContacto";
            this.TxtContacto.Size = new System.Drawing.Size(250, 20);
            this.TxtContacto.TabIndex = 21;
            //
            // lblTelContacto
            //
            this.lblTelContacto.AutoSize = true;
            this.lblTelContacto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblTelContacto.ForeColor = System.Drawing.Color.DimGray;
            this.lblTelContacto.Location = new System.Drawing.Point(500, 170);
            this.lblTelContacto.Name = "lblTelContacto";
            this.lblTelContacto.Size = new System.Drawing.Size(86, 13);
            this.lblTelContacto.TabIndex = 22;
            this.lblTelContacto.Text = "Tel. Contacto:";
            //
            // TxtTelContacto
            //
            this.TxtTelContacto.Location = new System.Drawing.Point(600, 167);
            this.TxtTelContacto.MaxLength = 255;
            this.TxtTelContacto.Name = "TxtTelContacto";
            this.TxtTelContacto.Size = new System.Drawing.Size(250, 20);
            this.TxtTelContacto.TabIndex = 23;
            //
            // lblContacto2
            //
            this.lblContacto2.AutoSize = true;
            this.lblContacto2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblContacto2.ForeColor = System.Drawing.Color.DimGray;
            this.lblContacto2.Location = new System.Drawing.Point(500, 200);
            this.lblContacto2.Name = "lblContacto2";
            this.lblContacto2.Size = new System.Drawing.Size(79, 13);
            this.lblContacto2.TabIndex = 24;
            this.lblContacto2.Text = "Contacto 2:";
            //
            // TxtContacto2
            //
            this.TxtContacto2.Location = new System.Drawing.Point(600, 197);
            this.TxtContacto2.MaxLength = 255;
            this.TxtContacto2.Name = "TxtContacto2";
            this.TxtContacto2.Size = new System.Drawing.Size(250, 20);
            this.TxtContacto2.TabIndex = 25;
            //
            // lblTelContacto2
            //
            this.lblTelContacto2.AutoSize = true;
            this.lblTelContacto2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblTelContacto2.ForeColor = System.Drawing.Color.DimGray;
            this.lblTelContacto2.Location = new System.Drawing.Point(500, 230);
            this.lblTelContacto2.Name = "lblTelContacto2";
            this.lblTelContacto2.Size = new System.Drawing.Size(94, 13);
            this.lblTelContacto2.TabIndex = 26;
            this.lblTelContacto2.Text = "Tel. Contacto 2:";
            //
            // TxtTelContacto2
            //
            this.TxtTelContacto2.Location = new System.Drawing.Point(600, 227);
            this.TxtTelContacto2.MaxLength = 255;
            this.TxtTelContacto2.Name = "TxtTelContacto2";
            this.TxtTelContacto2.Size = new System.Drawing.Size(250, 20);
            this.TxtTelContacto2.TabIndex = 27;
            //
            // lblEstadoCivil
            //
            this.lblEstadoCivil.AutoSize = true;
            this.lblEstadoCivil.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblEstadoCivil.ForeColor = System.Drawing.Color.DimGray;
            this.lblEstadoCivil.Location = new System.Drawing.Point(500, 260);
            this.lblEstadoCivil.Name = "lblEstadoCivil";
            this.lblEstadoCivil.Size = new System.Drawing.Size(79, 13);
            this.lblEstadoCivil.TabIndex = 28;
            this.lblEstadoCivil.Text = "Estado Civil:";
            //
            // CbEstadoCivil
            //
            this.CbEstadoCivil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CbEstadoCivil.FormattingEnabled = true;
            this.CbEstadoCivil.Items.AddRange(new object[] {
            "",
            "Soltero(a)",
            "Casado(a)",
            "Union Libre",
            "Divorciado(a)",
            "Viudo(a)"});
            this.CbEstadoCivil.Location = new System.Drawing.Point(600, 257);
            this.CbEstadoCivil.Name = "CbEstadoCivil";
            this.CbEstadoCivil.Size = new System.Drawing.Size(180, 21);
            this.CbEstadoCivil.TabIndex = 29;
            //
            // lblFechaNacimiento
            //
            this.lblFechaNacimiento.AutoSize = true;
            this.lblFechaNacimiento.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblFechaNacimiento.ForeColor = System.Drawing.Color.DimGray;
            this.lblFechaNacimiento.Location = new System.Drawing.Point(500, 293);
            this.lblFechaNacimiento.Name = "lblFechaNacimiento";
            this.lblFechaNacimiento.Size = new System.Drawing.Size(72, 13);
            this.lblFechaNacimiento.TabIndex = 30;
            this.lblFechaNacimiento.Text = "Nacimiento:";
            //
            // DtFechaNacimiento
            //
            this.DtFechaNacimiento.Enabled = false;
            this.DtFechaNacimiento.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DtFechaNacimiento.Location = new System.Drawing.Point(600, 290);
            this.DtFechaNacimiento.Name = "DtFechaNacimiento";
            this.DtFechaNacimiento.Size = new System.Drawing.Size(140, 20);
            this.DtFechaNacimiento.TabIndex = 31;
            //
            // ChkFechaNacimiento
            //
            this.ChkFechaNacimiento.AutoSize = true;
            this.ChkFechaNacimiento.Location = new System.Drawing.Point(750, 293);
            this.ChkFechaNacimiento.Name = "ChkFechaNacimiento";
            this.ChkFechaNacimiento.Size = new System.Drawing.Size(15, 14);
            this.ChkFechaNacimiento.TabIndex = 32;
            this.ChkFechaNacimiento.CheckedChanged += new System.EventHandler(this.ChkFechaNacimiento_CheckedChanged);
            //
            // lblRH
            //
            this.lblRH.AutoSize = true;
            this.lblRH.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblRH.ForeColor = System.Drawing.Color.DimGray;
            this.lblRH.Location = new System.Drawing.Point(500, 323);
            this.lblRH.Name = "lblRH";
            this.lblRH.Size = new System.Drawing.Size(28, 13);
            this.lblRH.TabIndex = 33;
            this.lblRH.Text = "RH:";
            //
            // CbRH
            //
            this.CbRH.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CbRH.FormattingEnabled = true;
            this.CbRH.Items.AddRange(new object[] {
            "",
            "O+",
            "O-",
            "A+",
            "A-",
            "B+",
            "B-",
            "AB+",
            "AB-"});
            this.CbRH.Location = new System.Drawing.Point(600, 320);
            this.CbRH.Name = "CbRH";
            this.CbRH.Size = new System.Drawing.Size(80, 21);
            this.CbRH.TabIndex = 34;
            //
            // lblFechaIngreso
            //
            this.lblFechaIngreso.AutoSize = true;
            this.lblFechaIngreso.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblFechaIngreso.ForeColor = System.Drawing.Color.DimGray;
            this.lblFechaIngreso.Location = new System.Drawing.Point(500, 70);
            this.lblFechaIngreso.Name = "lblFechaIngreso";
            this.lblFechaIngreso.Size = new System.Drawing.Size(91, 13);
            this.lblFechaIngreso.TabIndex = 35;
            this.lblFechaIngreso.Text = "Fecha Ingreso:";
            //
            // DtFechaIngreso
            //
            this.DtFechaIngreso.Enabled = false;
            this.DtFechaIngreso.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DtFechaIngreso.Location = new System.Drawing.Point(600, 67);
            this.DtFechaIngreso.Name = "DtFechaIngreso";
            this.DtFechaIngreso.Size = new System.Drawing.Size(140, 20);
            this.DtFechaIngreso.TabIndex = 36;
            //
            // ChkFechaIngreso
            //
            this.ChkFechaIngreso.AutoSize = true;
            this.ChkFechaIngreso.Location = new System.Drawing.Point(750, 70);
            this.ChkFechaIngreso.Name = "ChkFechaIngreso";
            this.ChkFechaIngreso.Size = new System.Drawing.Size(15, 14);
            this.ChkFechaIngreso.TabIndex = 37;
            this.ChkFechaIngreso.CheckedChanged += new System.EventHandler(this.ChkFechaIngreso_CheckedChanged);
            //
            // errorProvider1
            //
            this.errorProvider1.ContainerControl = this;
            //
            // panel2
            //
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel2.Location = new System.Drawing.Point(10, 17);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(880, 592);
            this.panel2.TabIndex = 2;
            //
            // CUCrearPersona
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Name = "CUCrearPersona";
            this.Size = new System.Drawing.Size(900, 620);
            this.Load += new System.EventHandler(this.CUCrearPersona_Load);
            this.panel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton TsBtCrear;
        private System.Windows.Forms.ToolStripButton TsBtLimpiar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblProceso;
        private System.Windows.Forms.ComboBox CbProceso;
        private System.Windows.Forms.Label lblCargo;
        private System.Windows.Forms.ComboBox CbCargo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox TxtNombre;
        private System.Windows.Forms.Label lblCedula;
        private System.Windows.Forms.TextBox TxtCedula;
        private System.Windows.Forms.Label lblCelular;
        private System.Windows.Forms.TextBox TxtCelular;
        private System.Windows.Forms.Label lblEps;
        private System.Windows.Forms.TextBox TxtEps;
        private System.Windows.Forms.Label lblArp;
        private System.Windows.Forms.TextBox TxtArp;
        private System.Windows.Forms.Label lblAfp;
        private System.Windows.Forms.TextBox TxtAfp;
        private System.Windows.Forms.Label lblDireccion;
        private System.Windows.Forms.TextBox TxtDireccion;
        private System.Windows.Forms.Label lblContacto;
        private System.Windows.Forms.TextBox TxtContacto;
        private System.Windows.Forms.Label lblTelContacto;
        private System.Windows.Forms.TextBox TxtTelContacto;
        private System.Windows.Forms.Label lblContacto2;
        private System.Windows.Forms.TextBox TxtContacto2;
        private System.Windows.Forms.Label lblTelContacto2;
        private System.Windows.Forms.TextBox TxtTelContacto2;
        private System.Windows.Forms.Label lblEstadoCivil;
        private System.Windows.Forms.ComboBox CbEstadoCivil;
        private System.Windows.Forms.Label lblFechaNacimiento;
        private System.Windows.Forms.DateTimePicker DtFechaNacimiento;
        private System.Windows.Forms.CheckBox ChkFechaNacimiento;
        private System.Windows.Forms.Label lblRH;
        private System.Windows.Forms.ComboBox CbRH;
        private System.Windows.Forms.Label lblFechaIngreso;
        private System.Windows.Forms.DateTimePicker DtFechaIngreso;
        private System.Windows.Forms.CheckBox ChkFechaIngreso;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}
