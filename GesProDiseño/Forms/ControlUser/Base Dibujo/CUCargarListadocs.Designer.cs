namespace GesProDiseño.Forms.ControlUser.Base_Dibujo
{
    partial class CUCargarListadocs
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.PbCodeBar = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.LbTipo = new System.Windows.Forms.Label();
            this.LbPosicionCOnjunto = new System.Windows.Forms.Label();
            this.LbPeso = new System.Windows.Forms.Label();
            this.LbPesoConjunto = new System.Windows.Forms.Label();
            this.LbCantidad = new System.Windows.Forms.Label();
            this.LbCantidadElementos = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.LbLongitud = new System.Windows.Forms.Label();
            this.LabelPosicion = new System.Windows.Forms.Label();
            this.LbPosicionEspecifica = new System.Windows.Forms.Label();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.TsBtResumen = new System.Windows.Forms.ToolStripButton();
            this.LbRuta = new System.Windows.Forms.ToolStripLabel();
            this.TxtCodigo = new System.Windows.Forms.ToolStripTextBox();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripLabel2 = new System.Windows.Forms.ToolStripLabel();
            this.TxtDescripcion = new System.Windows.Forms.ToolStripTextBox();
            this.LbPesoTotal = new System.Windows.Forms.ToolStripLabel();
            this.TxtPesoListado = new System.Windows.Forms.ToolStripTextBox();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.LbTipoListado = new System.Windows.Forms.ToolStripTextBox();
            this.BtAgregarListado = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.TsGuardarQbar = new System.Windows.Forms.ToolStripButton();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbCodeBar)).BeginInit();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.BackColor = System.Drawing.Color.Silver;
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 524);
            this.panel1.TabIndex = 11;
            // 
            // panel3
            // 
            this.panel3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel3.AutoScroll = true;
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.Controls.Add(this.dataGridView2);
            this.panel3.Controls.Add(this.dataGridView1);
            this.panel3.Controls.Add(this.PbCodeBar);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.LbTipo);
            this.panel3.Controls.Add(this.LbPosicionCOnjunto);
            this.panel3.Controls.Add(this.LbPeso);
            this.panel3.Controls.Add(this.LbPesoConjunto);
            this.panel3.Controls.Add(this.LbCantidad);
            this.panel3.Controls.Add(this.LbCantidadElementos);
            this.panel3.Controls.Add(this.label10);
            this.panel3.Controls.Add(this.LbLongitud);
            this.panel3.Controls.Add(this.LabelPosicion);
            this.panel3.Controls.Add(this.LbPosicionEspecifica);
            this.panel3.Controls.Add(this.toolStrip1);
            this.panel3.Location = new System.Drawing.Point(5, 7);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(785, 509);
            this.panel3.TabIndex = 13;
            // 
            // dataGridView2
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.dataGridView2.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView2.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCellsExceptHeader;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.Orange;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.ButtonShadow;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.PaleGoldenrod;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView2.DefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView2.Location = new System.Drawing.Point(470, 110);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.Size = new System.Drawing.Size(311, 371);
            this.dataGridView2.TabIndex = 10;
            this.dataGridView2.Visible = false;
            this.dataGridView2.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellContentClick_1);
            // 
            // dataGridView1
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCellsExceptHeader;
            this.dataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            this.dataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.SlateGray;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.Info;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle6;
            this.dataGridView1.Location = new System.Drawing.Point(12, 110);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(452, 371);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.Visible = false;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick_1);
            // 
            // PbCodeBar
            // 
            this.PbCodeBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PbCodeBar.Location = new System.Drawing.Point(12, 30);
            this.PbCodeBar.Name = "PbCodeBar";
            this.PbCodeBar.Size = new System.Drawing.Size(72, 72);
            this.PbCodeBar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PbCodeBar.TabIndex = 29;
            this.PbCodeBar.TabStop = false;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.SteelBlue;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(709, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 16);
            this.label1.TabIndex = 31;
            this.label1.Text = "Tipo";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LbTipo
            // 
            this.LbTipo.BackColor = System.Drawing.Color.Green;
            this.LbTipo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LbTipo.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbTipo.ForeColor = System.Drawing.Color.White;
            this.LbTipo.Location = new System.Drawing.Point(709, 47);
            this.LbTipo.Name = "LbTipo";
            this.LbTipo.Size = new System.Drawing.Size(72, 30);
            this.LbTipo.TabIndex = 30;
            this.LbTipo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LbPosicionCOnjunto
            // 
            this.LbPosicionCOnjunto.BackColor = System.Drawing.Color.DimGray;
            this.LbPosicionCOnjunto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LbPosicionCOnjunto.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbPosicionCOnjunto.ForeColor = System.Drawing.Color.White;
            this.LbPosicionCOnjunto.Location = new System.Drawing.Point(88, 31);
            this.LbPosicionCOnjunto.Name = "LbPosicionCOnjunto";
            this.LbPosicionCOnjunto.Size = new System.Drawing.Size(129, 46);
            this.LbPosicionCOnjunto.TabIndex = 28;
            this.LbPosicionCOnjunto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LbPeso
            // 
            this.LbPeso.BackColor = System.Drawing.Color.SteelBlue;
            this.LbPeso.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LbPeso.ForeColor = System.Drawing.Color.White;
            this.LbPeso.Location = new System.Drawing.Point(588, 30);
            this.LbPeso.Name = "LbPeso";
            this.LbPeso.Size = new System.Drawing.Size(120, 16);
            this.LbPeso.TabIndex = 27;
            this.LbPeso.Text = "Peso";
            this.LbPeso.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LbPesoConjunto
            // 
            this.LbPesoConjunto.BackColor = System.Drawing.Color.Green;
            this.LbPesoConjunto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LbPesoConjunto.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbPesoConjunto.ForeColor = System.Drawing.Color.White;
            this.LbPesoConjunto.Location = new System.Drawing.Point(588, 47);
            this.LbPesoConjunto.Name = "LbPesoConjunto";
            this.LbPesoConjunto.Size = new System.Drawing.Size(120, 30);
            this.LbPesoConjunto.TabIndex = 26;
            this.LbPesoConjunto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LbCantidad
            // 
            this.LbCantidad.BackColor = System.Drawing.Color.SteelBlue;
            this.LbCantidad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LbCantidad.ForeColor = System.Drawing.Color.White;
            this.LbCantidad.Location = new System.Drawing.Point(466, 30);
            this.LbCantidad.Name = "LbCantidad";
            this.LbCantidad.Size = new System.Drawing.Size(120, 16);
            this.LbCantidad.TabIndex = 25;
            this.LbCantidad.Text = "Cantidad";
            this.LbCantidad.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LbCantidadElementos
            // 
            this.LbCantidadElementos.BackColor = System.Drawing.Color.Green;
            this.LbCantidadElementos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LbCantidadElementos.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbCantidadElementos.ForeColor = System.Drawing.Color.White;
            this.LbCantidadElementos.Location = new System.Drawing.Point(466, 47);
            this.LbCantidadElementos.Name = "LbCantidadElementos";
            this.LbCantidadElementos.Size = new System.Drawing.Size(120, 30);
            this.LbCantidadElementos.TabIndex = 24;
            this.LbCantidadElementos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.SteelBlue;
            this.label10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.Location = new System.Drawing.Point(344, 30);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(120, 16);
            this.label10.TabIndex = 23;
            this.label10.Text = "Longitud";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LbLongitud
            // 
            this.LbLongitud.BackColor = System.Drawing.Color.Green;
            this.LbLongitud.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LbLongitud.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbLongitud.ForeColor = System.Drawing.Color.White;
            this.LbLongitud.Location = new System.Drawing.Point(344, 47);
            this.LbLongitud.Name = "LbLongitud";
            this.LbLongitud.Size = new System.Drawing.Size(120, 30);
            this.LbLongitud.TabIndex = 22;
            this.LbLongitud.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LabelPosicion
            // 
            this.LabelPosicion.BackColor = System.Drawing.Color.SteelBlue;
            this.LabelPosicion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LabelPosicion.ForeColor = System.Drawing.Color.White;
            this.LabelPosicion.Location = new System.Drawing.Point(222, 30);
            this.LabelPosicion.Name = "LabelPosicion";
            this.LabelPosicion.Size = new System.Drawing.Size(120, 16);
            this.LabelPosicion.TabIndex = 20;
            this.LabelPosicion.Text = "Posición:";
            this.LabelPosicion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LbPosicionEspecifica
            // 
            this.LbPosicionEspecifica.BackColor = System.Drawing.Color.DodgerBlue;
            this.LbPosicionEspecifica.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LbPosicionEspecifica.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbPosicionEspecifica.ForeColor = System.Drawing.Color.White;
            this.LbPosicionEspecifica.Location = new System.Drawing.Point(222, 47);
            this.LbPosicionEspecifica.Name = "LbPosicionEspecifica";
            this.LbPosicionEspecifica.Size = new System.Drawing.Size(120, 30);
            this.LbPosicionEspecifica.TabIndex = 21;
            this.LbPosicionEspecifica.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.Color.SteelBlue;
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TsBtResumen,
            this.LbRuta,
            this.TxtCodigo,
            this.toolStripSeparator1,
            this.toolStripLabel2,
            this.TxtDescripcion,
            this.LbPesoTotal,
            this.TxtPesoListado,
            this.toolStripLabel1,
            this.toolStripSeparator2,
            this.LbTipoListado,
            this.BtAgregarListado,
            this.toolStripSeparator3,
            this.toolStripSeparator4,
            this.TsGuardarQbar});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(785, 27);
            this.toolStrip1.TabIndex = 6;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // TsBtResumen
            // 
            this.TsBtResumen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.TsBtResumen.Enabled = false;
            this.TsBtResumen.Image = global::GesProDiseño.Properties.Resources.accordion;
            this.TsBtResumen.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TsBtResumen.Name = "TsBtResumen";
            this.TsBtResumen.Size = new System.Drawing.Size(23, 24);
            this.TsBtResumen.Text = "Crea Resumen de Materiales";
            this.TsBtResumen.Click += new System.EventHandler(this.TsBtResumen_Click);
            // 
            // LbRuta
            // 
            this.LbRuta.ForeColor = System.Drawing.Color.White;
            this.LbRuta.Name = "LbRuta";
            this.LbRuta.Size = new System.Drawing.Size(49, 24);
            this.LbRuta.Text = "Código:";
            this.LbRuta.ToolTipText = "Ruta del Arcchivo";
            // 
            // TxtCodigo
            // 
            this.TxtCodigo.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.TxtCodigo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtCodigo.Name = "TxtCodigo";
            this.TxtCodigo.ReadOnly = true;
            this.TxtCodigo.Size = new System.Drawing.Size(150, 27);
            this.TxtCodigo.TextBoxTextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 27);
            // 
            // toolStripLabel2
            // 
            this.toolStripLabel2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.toolStripLabel2.Name = "toolStripLabel2";
            this.toolStripLabel2.Size = new System.Drawing.Size(72, 24);
            this.toolStripLabel2.Text = "Descripción:";
            // 
            // TxtDescripcion
            // 
            this.TxtDescripcion.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.TxtDescripcion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtDescripcion.Name = "TxtDescripcion";
            this.TxtDescripcion.ReadOnly = true;
            this.TxtDescripcion.Size = new System.Drawing.Size(300, 27);
            // 
            // LbPesoTotal
            // 
            this.LbPesoTotal.ForeColor = System.Drawing.Color.White;
            this.LbPesoTotal.Name = "LbPesoTotal";
            this.LbPesoTotal.Size = new System.Drawing.Size(62, 24);
            this.LbPesoTotal.Text = "Peso Total";
            // 
            // TxtPesoListado
            // 
            this.TxtPesoListado.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.TxtPesoListado.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtPesoListado.Name = "TxtPesoListado";
            this.TxtPesoListado.ReadOnly = true;
            this.TxtPesoListado.Size = new System.Drawing.Size(100, 23);
            this.TxtPesoListado.TextBoxTextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(29, 15);
            this.toolStripLabel1.Text = "Kgs.";
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 27);
            // 
            // LbTipoListado
            // 
            this.LbTipoListado.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.LbTipoListado.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbTipoListado.Name = "LbTipoListado";
            this.LbTipoListado.ReadOnly = true;
            this.LbTipoListado.Size = new System.Drawing.Size(100, 25);
            this.LbTipoListado.TextBoxTextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // BtAgregarListado
            // 
            this.BtAgregarListado.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.BtAgregarListado.Image = global::GesProDiseño.Properties.Resources.add;
            this.BtAgregarListado.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.BtAgregarListado.Name = "BtAgregarListado";
            this.BtAgregarListado.Size = new System.Drawing.Size(23, 20);
            this.BtAgregarListado.Text = "Cargar Listado a la base de datos";
            this.BtAgregarListado.Click += new System.EventHandler(this.BtAgregarListado_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 6);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 6);
            // 
            // TsGuardarQbar
            // 
            this.TsGuardarQbar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.TsGuardarQbar.Image = global::GesProDiseño.Properties.Resources.picture_save;
            this.TsGuardarQbar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TsGuardarQbar.Name = "TsGuardarQbar";
            this.TsGuardarQbar.Size = new System.Drawing.Size(23, 20);
            this.TsGuardarQbar.Text = "toolStripButton1";
            this.TsGuardarQbar.Click += new System.EventHandler(this.TsGuardarQbar_Click);
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.BackColor = System.Drawing.Color.Black;
            this.panel2.ForeColor = System.Drawing.Color.DimGray;
            this.panel2.Location = new System.Drawing.Point(11, 17);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(782, 502);
            this.panel2.TabIndex = 12;
            // 
            // CUCargarListadocs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Name = "CUCargarListadocs";
            this.Size = new System.Drawing.Size(800, 524);
            this.panel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PbCodeBar)).EndInit();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton TsBtResumen;
        private System.Windows.Forms.ToolStripLabel LbRuta;
        private System.Windows.Forms.ToolStripTextBox TxtCodigo;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel LbPesoTotal;
        private System.Windows.Forms.ToolStripTextBox TxtPesoListado;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.ToolStripLabel toolStripLabel2;
        private System.Windows.Forms.ToolStripTextBox TxtDescripcion;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripTextBox LbTipoListado;
        private System.Windows.Forms.ToolStripButton BtAgregarListado;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.PictureBox PbCodeBar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label LbTipo;
        private System.Windows.Forms.Label LbPosicionCOnjunto;
        private System.Windows.Forms.Label LbPeso;
        private System.Windows.Forms.Label LbPesoConjunto;
        private System.Windows.Forms.Label LbCantidad;
        private System.Windows.Forms.Label LbCantidadElementos;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label LbLongitud;
        private System.Windows.Forms.Label LabelPosicion;
        private System.Windows.Forms.Label LbPosicionEspecifica;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.ToolStripButton TsGuardarQbar;
    }
}
