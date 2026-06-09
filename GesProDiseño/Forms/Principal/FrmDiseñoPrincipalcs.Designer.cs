namespace GesProDiseño.Forms.Principal
{
    partial class FrmDiseñoPrincipalcs
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmDiseñoPrincipalcs));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.archivoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.abrirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.guardarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.baseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.baseGeneralDeProductosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.crearNuevoMaterialToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.crearPerfilToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.crearCalidadDeProductoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listadosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cargarListadoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.vistaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.SpContDiseño = new System.Windows.Forms.SplitContainer();
            this.SpMenu = new System.Windows.Forms.SplitContainer();
            this.NbMenu = new NetBarControl.NetBarControl();
            this.NbGestionProduccion = new NetBarControl.NetBarGroup();
            this.NbOrdenesProduccion = new NetBarControl.NetBarItem();
            this.NbContratistas = new NetBarControl.NetBarItem();
            this.NbGroupProyectos = new NetBarControl.NetBarGroup();
            this.NbClientes = new NetBarControl.NetBarItem();
            this.NbCrearProyectos = new NetBarControl.NetBarItem();
            this.NbConsultaProyectos = new NetBarControl.NetBarItem();
            this.NBNotificaciones = new NetBarControl.NetBarItem();
            this.NbPersonal = new NetBarControl.NetBarGroup();
            this.NbAsignarCorreo = new NetBarControl.NetBarItem();
            this.NbGroupBase = new NetBarControl.NetBarGroup();
            this.NbBaseGeneral = new NetBarControl.NetBarItem();
            this.NbCrearMaterial = new NetBarControl.NetBarItem();
            this.NbDescripcionPerfil = new NetBarControl.NetBarItem();
            this.NbCalidadProducto = new NetBarControl.NetBarItem();
            this.NbCrearTipoEstructura = new NetBarControl.NetBarItem();
            this.NbProyectosDiseño = new NetBarControl.NetBarItem();
            this.NbAlmacen = new NetBarControl.NetBarGroup();
            this.NbCrearRetales = new NetBarControl.NetBarItem();
            this.NbRevisionListados = new NetBarControl.NetBarItem();
            this.NbOptimizacion = new NetBarControl.NetBarGroup();
            this.NbBaseRetales = new NetBarControl.NetBarItem();
            this.NbCargarListado = new NetBarControl.NetBarItem();
            this.TbMaestro = new System.Windows.Forms.TabControl();
            this.MenuCerrar = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.TbInicio = new System.Windows.Forms.TabPage();
            this.ImageTab = new System.Windows.Forms.ImageList(this.components);
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.BtAtrasPrin = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.TsNotificacion = new System.Windows.Forms.ToolStripButton();
            this.BtComenzar = new System.Windows.Forms.ToolStripButton();
            this.BtTerminare = new System.Windows.Forms.ToolStripButton();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.LbProceso = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.LbNombreUsuario = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel4 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel5 = new System.Windows.Forms.ToolStripStatusLabel();
            this.LbCargoUsuario = new System.Windows.Forms.ToolStripStatusLabel();
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.SpContDiseño)).BeginInit();
            this.SpContDiseño.Panel1.SuspendLayout();
            this.SpContDiseño.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SpMenu)).BeginInit();
            this.SpMenu.Panel1.SuspendLayout();
            this.SpMenu.Panel2.SuspendLayout();
            this.SpMenu.SuspendLayout();
            this.TbMaestro.SuspendLayout();
            this.MenuCerrar.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.LightGray;
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1114, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // archivoToolStripMenuItem
            // 
            this.archivoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.abrirToolStripMenuItem,
            this.guardarToolStripMenuItem,
            this.toolStripMenuItem1,
            this.exitToolStripMenuItem});
            this.archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            this.archivoToolStripMenuItem.Size = new System.Drawing.Size(60, 20);
            this.archivoToolStripMenuItem.Text = "Archivo";
            // 
            // abrirToolStripMenuItem
            // 
            this.abrirToolStripMenuItem.Name = "abrirToolStripMenuItem";
            this.abrirToolStripMenuItem.Size = new System.Drawing.Size(116, 22);
            this.abrirToolStripMenuItem.Text = "Abrir";
            // 
            // guardarToolStripMenuItem
            // 
            this.guardarToolStripMenuItem.Name = "guardarToolStripMenuItem";
            this.guardarToolStripMenuItem.Size = new System.Drawing.Size(116, 22);
            this.guardarToolStripMenuItem.Text = "Guardar";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(113, 6);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(116, 22);
            this.exitToolStripMenuItem.Text = "Exit";
            // 
            // baseToolStripMenuItem
            // 
            this.baseToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.baseGeneralDeProductosToolStripMenuItem,
            this.crearNuevoMaterialToolStripMenuItem,
            this.crearPerfilToolStripMenuItem,
            this.crearCalidadDeProductoToolStripMenuItem,
            this.listadosToolStripMenuItem,
            this.vistaToolStripMenuItem});
            this.baseToolStripMenuItem.Name = "baseToolStripMenuItem";
            this.baseToolStripMenuItem.Size = new System.Drawing.Size(43, 20);
            this.baseToolStripMenuItem.Text = "Base";
            // 
            // baseGeneralDeProductosToolStripMenuItem
            // 
            this.baseGeneralDeProductosToolStripMenuItem.Name = "baseGeneralDeProductosToolStripMenuItem";
            this.baseGeneralDeProductosToolStripMenuItem.Size = new System.Drawing.Size(251, 22);
            this.baseGeneralDeProductosToolStripMenuItem.Text = "Base general de Productos";
            // 
            // crearNuevoMaterialToolStripMenuItem
            // 
            this.crearNuevoMaterialToolStripMenuItem.Name = "crearNuevoMaterialToolStripMenuItem";
            this.crearNuevoMaterialToolStripMenuItem.Size = new System.Drawing.Size(251, 22);
            this.crearNuevoMaterialToolStripMenuItem.Text = "Crear Nuevo Material";
            // 
            // crearPerfilToolStripMenuItem
            // 
            this.crearPerfilToolStripMenuItem.Name = "crearPerfilToolStripMenuItem";
            this.crearPerfilToolStripMenuItem.Size = new System.Drawing.Size(251, 22);
            this.crearPerfilToolStripMenuItem.Text = "Crear Descripcion de Nuevo Perfil";
            // 
            // crearCalidadDeProductoToolStripMenuItem
            // 
            this.crearCalidadDeProductoToolStripMenuItem.Name = "crearCalidadDeProductoToolStripMenuItem";
            this.crearCalidadDeProductoToolStripMenuItem.Size = new System.Drawing.Size(251, 22);
            this.crearCalidadDeProductoToolStripMenuItem.Text = "Crear Calidad de Producto";
            // 
            // listadosToolStripMenuItem
            // 
            this.listadosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cargarListadoToolStripMenuItem});
            this.listadosToolStripMenuItem.Name = "listadosToolStripMenuItem";
            this.listadosToolStripMenuItem.Size = new System.Drawing.Size(251, 22);
            this.listadosToolStripMenuItem.Text = "Listados";
            // 
            // cargarListadoToolStripMenuItem
            // 
            this.cargarListadoToolStripMenuItem.Name = "cargarListadoToolStripMenuItem";
            this.cargarListadoToolStripMenuItem.Size = new System.Drawing.Size(150, 22);
            this.cargarListadoToolStripMenuItem.Text = "Cargar Listado";
            // 
            // vistaToolStripMenuItem
            // 
            this.vistaToolStripMenuItem.Name = "vistaToolStripMenuItem";
            this.vistaToolStripMenuItem.Size = new System.Drawing.Size(251, 22);
            this.vistaToolStripMenuItem.Text = "Vista";
            // 
            // SpContDiseño
            // 
            this.SpContDiseño.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.SpContDiseño.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.SpContDiseño.Location = new System.Drawing.Point(0, 52);
            this.SpContDiseño.Name = "SpContDiseño";
            // 
            // SpContDiseño.Panel1
            // 
            this.SpContDiseño.Panel1.Controls.Add(this.SpMenu);
            this.SpContDiseño.Panel1MinSize = 0;
            this.SpContDiseño.Panel2MinSize = 0;
            this.SpContDiseño.Size = new System.Drawing.Size(1114, 605);
            this.SpContDiseño.SplitterDistance = 1011;
            this.SpContDiseño.TabIndex = 2;
            // 
            // SpMenu
            // 
            this.SpMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SpMenu.Location = new System.Drawing.Point(0, 0);
            this.SpMenu.Name = "SpMenu";
            // 
            // SpMenu.Panel1
            // 
            this.SpMenu.Panel1.Controls.Add(this.NbMenu);
            // 
            // SpMenu.Panel2
            // 
            this.SpMenu.Panel2.Controls.Add(this.TbMaestro);
            this.SpMenu.Size = new System.Drawing.Size(1007, 601);
            this.SpMenu.SplitterDistance = 230;
            this.SpMenu.TabIndex = 0;
            // 
            // NbMenu
            // 
            this.NbMenu.ActiveGroup = this.NbGestionProduccion;
            this.NbMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.NbMenu.Groups.AddRange(new NetBarControl.NetBarGroup[] {
            this.NbGroupProyectos,
            this.NbPersonal,
            this.NbGroupBase,
            this.NbAlmacen,
            this.NbOptimizacion,
            this.NbGestionProduccion});
            this.NbMenu.ItemsBackground.BackColor = System.Drawing.Color.Empty;
            this.NbMenu.ItemsBackground.BackColor2 = System.Drawing.Color.Empty;
            this.NbMenu.Location = new System.Drawing.Point(0, 0);
            this.NbMenu.Name = "NbMenu";
            this.NbMenu.ShowExpandButton = false;
            this.NbMenu.ShowOverflowPanel = false;
            this.NbMenu.Size = new System.Drawing.Size(230, 601);
            this.NbMenu.TabIndex = 0;
            this.NbMenu.Text = "netBarControl1";
            this.NbMenu.Click += new System.EventHandler(this.netBarControl1_Click);
            // 
            // NbGestionProduccion
            // 
            this.NbGestionProduccion.Items.AddRange(new NetBarControl.NetBarItem[] {
            this.NbOrdenesProduccion,
            this.NbContratistas});
            this.NbGestionProduccion.Name = "NbGestionProduccion";
            this.NbGestionProduccion.SmallImage = global::GesProDiseño.Properties.Resources.factory;
            this.NbGestionProduccion.Text = "Gestión de Producción";
            // 
            // NbOrdenesProduccion
            // 
            this.NbOrdenesProduccion.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NbOrdenesProduccion.ForeColor = System.Drawing.Color.DimGray;
            this.NbOrdenesProduccion.Name = "NbOrdenesProduccion";
            this.NbOrdenesProduccion.SmallImage = global::GesProDiseño.Properties.Resources.production_copyleft;
            this.NbOrdenesProduccion.Text = "Orden Producción";
            // 
            // NbContratistas
            // 
            this.NbContratistas.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NbContratistas.ForeColor = System.Drawing.Color.DimGray;
            this.NbContratistas.Name = "NbContratistas";
            this.NbContratistas.SmallImage = global::GesProDiseño.Properties.Resources.qip_at_work;
            this.NbContratistas.Text = "Contratistas";
            this.NbContratistas.ItemClick += new System.EventHandler(this.NbContratistas_ItemClick);
            // 
            // NbGroupProyectos
            // 
            this.NbGroupProyectos.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NbGroupProyectos.Items.AddRange(new NetBarControl.NetBarItem[] {
            this.NbClientes,
            this.NbCrearProyectos,
            this.NbConsultaProyectos,
            this.NBNotificaciones});
            this.NbGroupProyectos.Name = "NbGroupProyectos";
            this.NbGroupProyectos.SmallImage = global::GesProDiseño.Properties.Resources.production_copyleft;
            this.NbGroupProyectos.Text = "Proyectos";
            // 
            // NbClientes
            // 
            this.NbClientes.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NbClientes.ForeColor = System.Drawing.Color.DimGray;
            this.NbClientes.Name = "NbClientes";
            this.NbClientes.SmallImage = global::GesProDiseño.Properties.Resources.client_account_template;
            this.NbClientes.Text = "Administrar Clientes";
            this.NbClientes.ItemClick += new System.EventHandler(this.NbClientes_ItemClick);
            // 
            // NbCrearProyectos
            // 
            this.NbCrearProyectos.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NbCrearProyectos.ForeColor = System.Drawing.Color.DimGray;
            this.NbCrearProyectos.Name = "NbCrearProyectos";
            this.NbCrearProyectos.SmallImage = global::GesProDiseño.Properties.Resources.layer_create;
            this.NbCrearProyectos.Text = "Crear Proyectos";
            this.NbCrearProyectos.ItemClick += new System.EventHandler(this.NbCrearProyectos_ItemClick);
            // 
            // NbConsultaProyectos
            // 
            this.NbConsultaProyectos.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NbConsultaProyectos.ForeColor = System.Drawing.Color.DimGray;
            this.NbConsultaProyectos.Name = "NbConsultaProyectos";
            this.NbConsultaProyectos.SmallImage = global::GesProDiseño.Properties.Resources.application_view_list;
            this.NbConsultaProyectos.Text = "Consulta de proyectos";
            this.NbConsultaProyectos.ItemClick += new System.EventHandler(this.NbConsultaProyectos_ItemClick);
            // 
            // NBNotificaciones
            // 
            this.NBNotificaciones.Name = "NBNotificaciones";
            this.NBNotificaciones.Text = "Notificaciones";
            this.NBNotificaciones.Visible = false;
            // 
            // NbPersonal
            // 
            this.NbPersonal.Items.AddRange(new NetBarControl.NetBarItem[] {
            this.NbAsignarCorreo});
            this.NbPersonal.Name = "NbPersonal";
            this.NbPersonal.SmallImage = global::GesProDiseño.Properties.Resources.user_silhouette;
            this.NbPersonal.Text = "Personal";
            // 
            // NbAsignarCorreo
            // 
            this.NbAsignarCorreo.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NbAsignarCorreo.ForeColor = System.Drawing.Color.DimGray;
            this.NbAsignarCorreo.Name = "NbAsignarCorreo";
            this.NbAsignarCorreo.SmallImage = global::GesProDiseño.Properties.Resources.user_silhouette;
            this.NbAsignarCorreo.Text = "Crear Usuarios";
            this.NbAsignarCorreo.ItemClick += new System.EventHandler(this.NbAsignarCorreo_ItemClick);
            // 
            // NbGroupBase
            // 
            this.NbGroupBase.Items.AddRange(new NetBarControl.NetBarItem[] {
            this.NbBaseGeneral,
            this.NbCrearMaterial,
            this.NbDescripcionPerfil,
            this.NbCalidadProducto,
            this.NbCrearTipoEstructura,
            this.NbProyectosDiseño});
            this.NbGroupBase.Name = "NbGroupBase";
            this.NbGroupBase.SmallImage = ((System.Drawing.Image)(resources.GetObject("NbGroupBase.SmallImage")));
            this.NbGroupBase.Text = "Base Materiales";
            // 
            // NbBaseGeneral
            // 
            this.NbBaseGeneral.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NbBaseGeneral.ForeColor = System.Drawing.Color.DimGray;
            this.NbBaseGeneral.Name = "NbBaseGeneral";
            this.NbBaseGeneral.SmallImage = global::GesProDiseño.Properties.Resources.database;
            this.NbBaseGeneral.Text = "Base General";
            this.NbBaseGeneral.ItemClick += new System.EventHandler(this.NbBaseGeneral_ItemClick);
            // 
            // NbCrearMaterial
            // 
            this.NbCrearMaterial.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NbCrearMaterial.ForeColor = System.Drawing.Color.DimGray;
            this.NbCrearMaterial.Name = "NbCrearMaterial";
            this.NbCrearMaterial.SmallImage = ((System.Drawing.Image)(resources.GetObject("NbCrearMaterial.SmallImage")));
            this.NbCrearMaterial.Text = "Crear Material";
            this.NbCrearMaterial.ItemClick += new System.EventHandler(this.NbCrearMaterial_ItemClick);
            // 
            // NbDescripcionPerfil
            // 
            this.NbDescripcionPerfil.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NbDescripcionPerfil.ForeColor = System.Drawing.Color.DimGray;
            this.NbDescripcionPerfil.Name = "NbDescripcionPerfil";
            this.NbDescripcionPerfil.SmallImage = global::GesProDiseño.Properties.Resources.database_go;
            this.NbDescripcionPerfil.Text = "Descripción Perfil";
            this.NbDescripcionPerfil.ItemClick += new System.EventHandler(this.NbDescripcionPerfil_ItemClick);
            // 
            // NbCalidadProducto
            // 
            this.NbCalidadProducto.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NbCalidadProducto.ForeColor = System.Drawing.Color.DimGray;
            this.NbCalidadProducto.Name = "NbCalidadProducto";
            this.NbCalidadProducto.SmallImage = ((System.Drawing.Image)(resources.GetObject("NbCalidadProducto.SmallImage")));
            this.NbCalidadProducto.Text = "Crear Calidad Producto";
            this.NbCalidadProducto.ItemClick += new System.EventHandler(this.NbCalidadProducto_ItemClick);
            // 
            // NbCrearTipoEstructura
            // 
            this.NbCrearTipoEstructura.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NbCrearTipoEstructura.ForeColor = System.Drawing.Color.DimGray;
            this.NbCrearTipoEstructura.Name = "NbCrearTipoEstructura";
            this.NbCrearTipoEstructura.SmallImage = global::GesProDiseño.Properties.Resources.hardware_building_oem;
            this.NbCrearTipoEstructura.Text = "Crear Tipo Estructura";
            this.NbCrearTipoEstructura.ItemClick += new System.EventHandler(this.NbCrearTipoEstructura_ItemClick);
            // 
            // NbProyectosDiseño
            // 
            this.NbProyectosDiseño.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NbProyectosDiseño.ForeColor = System.Drawing.Color.DimGray;
            this.NbProyectosDiseño.Name = "NbProyectosDiseño";
            this.NbProyectosDiseño.SmallImage = global::GesProDiseño.Properties.Resources.table_chart;
            this.NbProyectosDiseño.Text = "Proyectos";
            this.NbProyectosDiseño.ItemClick += new System.EventHandler(this.NbProyectosDiseño_ItemClick);
            // 
            // NbAlmacen
            // 
            this.NbAlmacen.Items.AddRange(new NetBarControl.NetBarItem[] {
            this.NbCrearRetales,
            this.NbRevisionListados});
            this.NbAlmacen.Name = "NbAlmacen";
            this.NbAlmacen.SmallImage = global::GesProDiseño.Properties.Resources.folder_table;
            this.NbAlmacen.Text = "Almacén";
            // 
            // NbCrearRetales
            // 
            this.NbCrearRetales.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NbCrearRetales.ForeColor = System.Drawing.Color.DimGray;
            this.NbCrearRetales.Name = "NbCrearRetales";
            this.NbCrearRetales.SmallImage = global::GesProDiseño.Properties.Resources.table_insert;
            this.NbCrearRetales.Text = "Ingresar Retales";
            this.NbCrearRetales.ItemClick += new System.EventHandler(this.NbCrearRetales_ItemClick);
            // 
            // NbRevisionListados
            // 
            this.NbRevisionListados.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NbRevisionListados.ForeColor = System.Drawing.Color.DimGray;
            this.NbRevisionListados.Name = "NbRevisionListados";
            this.NbRevisionListados.Text = "Revisión Listados";
            this.NbRevisionListados.ItemClick += new System.EventHandler(this.NbRevisionListados_ItemClick);
            // 
            // NbOptimizacion
            // 
            this.NbOptimizacion.Items.AddRange(new NetBarControl.NetBarItem[] {
            this.NbBaseRetales,
            this.NbCargarListado});
            this.NbOptimizacion.Name = "NbOptimizacion";
            this.NbOptimizacion.SmallImage = global::GesProDiseño.Properties.Resources.dns_setting;
            this.NbOptimizacion.Style = NetBarControl.NetBarGroupStyle.LargeItemList;
            this.NbOptimizacion.Text = "Optimización";
            // 
            // NbBaseRetales
            // 
            this.NbBaseRetales.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NbBaseRetales.ForeColor = System.Drawing.Color.DodgerBlue;
            this.NbBaseRetales.LargeImage = global::GesProDiseño.Properties.Resources.document_break;
            this.NbBaseRetales.Name = "NbBaseRetales";
            this.NbBaseRetales.Text = "Base Almacén Retal";
            this.NbBaseRetales.ItemClick += new System.EventHandler(this.NbBaseRetales_ItemClick);
            // 
            // NbCargarListado
            // 
            this.NbCargarListado.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NbCargarListado.ForeColor = System.Drawing.Color.DodgerBlue;
            this.NbCargarListado.LargeImage = global::GesProDiseño.Properties.Resources.document_index;
            this.NbCargarListado.Name = "NbCargarListado";
            this.NbCargarListado.Text = "Cargar Listado de Partes";
            this.NbCargarListado.ItemClick += new System.EventHandler(this.NbCargarListado_ItemClick);
            // 
            // TbMaestro
            // 
            this.TbMaestro.ContextMenuStrip = this.MenuCerrar;
            this.TbMaestro.Controls.Add(this.TbInicio);
            this.TbMaestro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TbMaestro.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TbMaestro.HotTrack = true;
            this.TbMaestro.ImageList = this.ImageTab;
            this.TbMaestro.ImeMode = System.Windows.Forms.ImeMode.Off;
            this.TbMaestro.ItemSize = new System.Drawing.Size(150, 20);
            this.TbMaestro.Location = new System.Drawing.Point(0, 0);
            this.TbMaestro.Name = "TbMaestro";
            this.TbMaestro.SelectedIndex = 0;
            this.TbMaestro.Size = new System.Drawing.Size(773, 601);
            this.TbMaestro.SizeMode = System.Windows.Forms.TabSizeMode.FillToRight;
            this.TbMaestro.TabIndex = 0;
            // 
            // MenuCerrar
            // 
            this.MenuCerrar.BackColor = System.Drawing.Color.DimGray;
            this.MenuCerrar.ForeColor = System.Drawing.Color.White;
            this.MenuCerrar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem2});
            this.MenuCerrar.Name = "MenuCerrar";
            this.MenuCerrar.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.MenuCerrar.Size = new System.Drawing.Size(151, 26);
            this.MenuCerrar.TabStop = true;
            this.MenuCerrar.Text = "Cerrar Pestaña";
            this.MenuCerrar.Click += new System.EventHandler(this.MenuCerrar_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Image = global::GesProDiseño.Properties.Resources.cancel1;
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(150, 22);
            this.toolStripMenuItem2.Text = "Cerrar Pestaña";
            this.toolStripMenuItem2.Click += new System.EventHandler(this.MenuCerrar_Click);
            // 
            // TbInicio
            // 
            this.TbInicio.BackColor = System.Drawing.Color.DarkGray;
            this.TbInicio.BackgroundImage = global::GesProDiseño.Properties.Resources.tapiz01;
            this.TbInicio.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.TbInicio.ContextMenuStrip = this.MenuCerrar;
            this.TbInicio.Location = new System.Drawing.Point(4, 24);
            this.TbInicio.Name = "TbInicio";
            this.TbInicio.Padding = new System.Windows.Forms.Padding(3);
            this.TbInicio.Size = new System.Drawing.Size(765, 573);
            this.TbInicio.TabIndex = 0;
            this.TbInicio.Tag = "TabIni";
            this.TbInicio.Text = "Inicio";
            this.TbInicio.Click += new System.EventHandler(this.TbInicio_Click);
            // 
            // ImageTab
            // 
            this.ImageTab.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ImageTab.ImageStream")));
            this.ImageTab.TransparentColor = System.Drawing.Color.Transparent;
            this.ImageTab.Images.SetKeyName(0, "cancel.png");
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.BtAtrasPrin,
            this.toolStripButton1,
            this.TsNotificacion,
            this.BtComenzar,
            this.BtTerminare});
            this.toolStrip1.Location = new System.Drawing.Point(0, 24);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1114, 25);
            this.toolStrip1.TabIndex = 4;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // BtAtrasPrin
            // 
            this.BtAtrasPrin.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.BtAtrasPrin.Image = global::GesProDiseño.Properties.Resources.bullet_arrow_left1;
            this.BtAtrasPrin.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.BtAtrasPrin.Name = "BtAtrasPrin";
            this.BtAtrasPrin.Size = new System.Drawing.Size(23, 22);
            this.BtAtrasPrin.Text = "Devolver a Vista anterior";
            this.BtAtrasPrin.Click += new System.EventHandler(this.BtAtrasPrin_Click);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton1.Image = global::GesProDiseño.Properties.Resources.bullet_arrow_right1;
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton1.Text = "Adelantar a nueva vista";
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // TsNotificacion
            // 
            this.TsNotificacion.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.TsNotificacion.Image = global::GesProDiseño.Properties.Resources.image_add;
            this.TsNotificacion.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TsNotificacion.Name = "TsNotificacion";
            this.TsNotificacion.Size = new System.Drawing.Size(23, 22);
            this.TsNotificacion.Text = "toolStripButton2";
            this.TsNotificacion.Visible = false;
            this.TsNotificacion.Click += new System.EventHandler(this.TsNotificacion_Click);
            // 
            // BtComenzar
            // 
            this.BtComenzar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.BtComenzar.Image = ((System.Drawing.Image)(resources.GetObject("BtComenzar.Image")));
            this.BtComenzar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.BtComenzar.Name = "BtComenzar";
            this.BtComenzar.Size = new System.Drawing.Size(23, 22);
            this.BtComenzar.Text = "toolStripButton2";
            this.BtComenzar.Visible = false;
            this.BtComenzar.Click += new System.EventHandler(this.BtComenzar_Click);
            // 
            // BtTerminare
            // 
            this.BtTerminare.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.BtTerminare.Image = ((System.Drawing.Image)(resources.GetObject("BtTerminare.Image")));
            this.BtTerminare.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.BtTerminare.Name = "BtTerminare";
            this.BtTerminare.Size = new System.Drawing.Size(23, 22);
            this.BtTerminare.Text = "toolStripButton3";
            this.BtTerminare.Visible = false;
            this.BtTerminare.Click += new System.EventHandler(this.BtTerminare_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.BackColor = System.Drawing.Color.SteelBlue;
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.LbProceso,
            this.toolStripStatusLabel2,
            this.toolStripStatusLabel3,
            this.LbNombreUsuario,
            this.toolStripStatusLabel4,
            this.toolStripStatusLabel5,
            this.LbCargoUsuario});
            this.statusStrip1.Location = new System.Drawing.Point(0, 660);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1114, 22);
            this.statusStrip1.TabIndex = 5;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripStatusLabel1.ForeColor = System.Drawing.Color.White;
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(54, 17);
            this.toolStripStatusLabel1.Text = "Proceso:";
            // 
            // LbProceso
            // 
            this.LbProceso.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbProceso.ForeColor = System.Drawing.Color.White;
            this.LbProceso.Name = "LbProceso";
            this.LbProceso.Size = new System.Drawing.Size(14, 17);
            this.LbProceso.Text = "0";
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.ForeColor = System.Drawing.Color.White;
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(19, 17);
            this.toolStripStatusLabel2.Text = "||||";
            // 
            // toolStripStatusLabel3
            // 
            this.toolStripStatusLabel3.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripStatusLabel3.ForeColor = System.Drawing.Color.White;
            this.toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            this.toolStripStatusLabel3.Size = new System.Drawing.Size(53, 17);
            this.toolStripStatusLabel3.Text = "Nombre:";
            // 
            // LbNombreUsuario
            // 
            this.LbNombreUsuario.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbNombreUsuario.ForeColor = System.Drawing.Color.White;
            this.LbNombreUsuario.Name = "LbNombreUsuario";
            this.LbNombreUsuario.Size = new System.Drawing.Size(14, 17);
            this.LbNombreUsuario.Text = "0";
            // 
            // toolStripStatusLabel4
            // 
            this.toolStripStatusLabel4.ForeColor = System.Drawing.Color.White;
            this.toolStripStatusLabel4.Name = "toolStripStatusLabel4";
            this.toolStripStatusLabel4.Size = new System.Drawing.Size(19, 17);
            this.toolStripStatusLabel4.Text = "||||";
            // 
            // toolStripStatusLabel5
            // 
            this.toolStripStatusLabel5.ForeColor = System.Drawing.Color.White;
            this.toolStripStatusLabel5.Name = "toolStripStatusLabel5";
            this.toolStripStatusLabel5.Size = new System.Drawing.Size(42, 17);
            this.toolStripStatusLabel5.Text = "Cargo:";
            // 
            // LbCargoUsuario
            // 
            this.LbCargoUsuario.ForeColor = System.Drawing.Color.White;
            this.LbCargoUsuario.Name = "LbCargoUsuario";
            this.LbCargoUsuario.Size = new System.Drawing.Size(13, 17);
            this.LbCargoUsuario.Text = "0";
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon1.Icon")));
            this.notifyIcon1.Text = "Icono de Notificación";
            this.notifyIcon1.Visible = true;
            this.notifyIcon1.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.notifyIcon1_MouseDoubleClick);
            // 
            // FrmDiseñoPrincipalcs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DimGray;
            this.ClientSize = new System.Drawing.Size(1114, 682);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.SpContDiseño);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FrmDiseñoPrincipalcs";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cma Ingeniería y Construcción ";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmDiseñoPrincipalcs_FormClosing);
            this.Load += new System.EventHandler(this.FrmDiseñoPrincipalcs_Load);
            this.SpContDiseño.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.SpContDiseño)).EndInit();
            this.SpContDiseño.ResumeLayout(false);
            this.SpMenu.Panel1.ResumeLayout(false);
            this.SpMenu.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.SpMenu)).EndInit();
            this.SpMenu.ResumeLayout(false);
            this.TbMaestro.ResumeLayout(false);
            this.MenuCerrar.ResumeLayout(false);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem archivoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem abrirToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem guardarToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.TabPage TbInicio;
        private System.Windows.Forms.ImageList ImageTab;
        private System.Windows.Forms.ContextMenuStrip MenuCerrar;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStrip toolStrip1;
        public System.Windows.Forms.TabControl TbMaestro;
        private System.Windows.Forms.ToolStripMenuItem baseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem crearPerfilToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem baseGeneralDeProductosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem crearCalidadDeProductoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem crearNuevoMaterialToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listadosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cargarListadoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem vistaToolStripMenuItem;
        public System.Windows.Forms.SplitContainer SpContDiseño;
        private System.Windows.Forms.SplitContainer SpMenu;
        private NetBarControl.NetBarControl NbMenu;
        private NetBarControl.NetBarGroup NbGroupBase;
        private NetBarControl.NetBarItem NbBaseGeneral;
        private NetBarControl.NetBarItem NbCrearMaterial;
        private NetBarControl.NetBarItem NbDescripcionPerfil;
        private NetBarControl.NetBarItem NbCalidadProducto;
        private NetBarControl.NetBarGroup NbOptimizacion;
        private NetBarControl.NetBarItem NbBaseRetales;
        private NetBarControl.NetBarItem NbCargarListado;
        private NetBarControl.NetBarGroup NbAlmacen;
        private NetBarControl.NetBarItem NbCrearRetales;
        private NetBarControl.NetBarGroup NbGroupProyectos;
        private NetBarControl.NetBarItem NbClientes;
        private NetBarControl.NetBarItem NbCrearProyectos;
        private NetBarControl.NetBarItem NbCrearTipoEstructura;
        private NetBarControl.NetBarItem NbConsultaProyectos;
        private NetBarControl.NetBarItem NbProyectosDiseño;
        private System.Windows.Forms.ToolStripButton BtAtrasPrin;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private NetBarControl.NetBarItem NbRevisionListados;
        private NetBarControl.NetBarGroup NbPersonal;
        private NetBarControl.NetBarItem NbAsignarCorreo;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel LbProceso;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel3;
        private System.Windows.Forms.ToolStripStatusLabel LbNombreUsuario;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel4;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel5;
        private System.Windows.Forms.ToolStripStatusLabel LbCargoUsuario;
        private NetBarControl.NetBarItem NBNotificaciones;
        private System.Windows.Forms.ToolStripButton TsNotificacion;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.ToolStripButton BtComenzar;
        private System.Windows.Forms.ToolStripButton BtTerminare;
        private NetBarControl.NetBarGroup NbGestionProduccion;
        private NetBarControl.NetBarItem NbOrdenesProduccion;
        private NetBarControl.NetBarItem NbContratistas;

    }
}