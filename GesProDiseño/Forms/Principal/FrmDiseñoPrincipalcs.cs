using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using GesProDiseño.Forms.ControlUser;
using System.Configuration;
using GesProDiseño.Forms.ControlUser.Base_Dibujo;
using GesProDiseño.Forms.Inicio;
using GesProDiseño.Forms.ControlUser.Almacen.Controles;
using GesProDiseño.Forms.Formularios_de_Control;
using GesProDiseño.Forms.ControlUser.Almacen.Clases;
using GesProDiseño.Forms.Clientes;
using GesProDiseño.Forms.Proyectos.Controles;
using GesProDiseño.Forms.Clientes.Clases;
using System.IO;
using GesProDiseño.Forms.Proyectos;
using GesProDiseño.Forms.Generales.Controles;
using GesProDiseño.Forms.Personal.Controles;
using GesProDiseño.Forms.Notificaciones.Clases;
using System.Runtime.InteropServices;
using GesProDiseño.Forms.Gestion_Produccion.Controles;


namespace GesProDiseño.Forms.Principal
{
    public partial class FrmDiseñoPrincipalcs : Form, IForm
    {

        #region Variables Globales
        int index = 0;
        public  int idUsuario;
        string proceso, nombre, cargo;

        public enum FlashStatus : int
        {
            FLASHW_CAPTION = 0x00000001,
            FLASHW_TRAY = 0x00000002,
            FLASHW_ALL = (FLASHW_CAPTION | FLASHW_TRAY),
            FLASHW_STOP = 0,
            FLASHW_TIMER = 0x00000004,
            FLASHW_TIMERNOFG = 0x0000000C
        }
        [DllImport("user32.dll")]
        public static extern int FlashWindowEx(ref FLASHWINFO pfwi);

        #endregion

        #region InstanciaFormularios
        CUCrearRetal cr = new CUCrearRetal();
        CUCrearProyectos cp = new CUCrearProyectos();
        FrmCrearMateriales cm = new FrmCrearMateriales();
        CuListados cl = new CuListados();
        #endregion

        #region constructores
        public FrmDiseñoPrincipalcs()
        {
            InitializeComponent();
     
        }

        FLASHWINFO moFlashwInfo;
        public FrmDiseñoPrincipalcs(string proceso , string nombre, string cargo, int id)
        {
            InitializeComponent();
            this.proceso = proceso;
            this.nombre = nombre;
            this.idUsuario = id;
            LbProceso.Text = proceso;
            LbNombreUsuario.Text = nombre;
            LbCargoUsuario.Text = cargo;
            //NbGroupBase.Visible = false;
            //NbOptimizacion.Visible = false;
            //NbAlmacen.Visible = false;
            moFlashwInfo = new FLASHWINFO();
            moFlashwInfo.cbSize = Marshal.SizeOf(moFlashwInfo);
            moFlashwInfo.hwnd = base.Handle;
            
        }
        #endregion

        #region cerrarFormulario
        private void FrmDiseñoPrincipalcs_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();

        }
        #endregion

        #region Botones Menu NetBar

        #region Eventos Netbar
        private void netBarControl1_Click(object sender, EventArgs e)
        {
            try
            {
                if (NbMenu.PanelState == NetBarControl.PanelState.Collapsed)
                {
                    NbMenu.PanelState = NetBarControl.PanelState.Expanded;
                    SpMenu.SplitterDistance = 230;
                }
                else
                {
                    NbMenu.PanelState = NetBarControl.PanelState.Collapsed;
                    SpMenu.SplitterDistance = 32;

                }
            }
            catch
            {
            }


        }
        #endregion

        #region Dibujo
        private void NbBaseGeneral_ItemClick(object sender, EventArgs e)
        {

            SpContDiseño.SplitterDistance = 1370;
            if (cerrarSeleciconarTab("NbBaseGeneralTab") == false)
            {
                TbMaestro.SelectedIndex = index;
                index = 0;
            }
            else
            {
                TabPage tb = new TabPage();
                BaseDIbujo fp = new BaseDIbujo();
                fp.Dock = DockStyle.Fill;
                tb.Padding = new System.Windows.Forms.Padding(3);
                tb.Text = "Base General de Materiales";
                tb.Padding = new System.Windows.Forms.Padding(3);
                tb.Size = new System.Drawing.Size(841, 566);
                tb.Location = new System.Drawing.Point(4, 24);
                tb.Name = "NbBaseGeneralTab";
                tb.Controls.Add(fp);
                TbMaestro.TabPages.Add(tb);
                TbMaestro.SelectedTab = tb;
            }
            

        }

        private void NbCrearMaterial_ItemClick(object sender, EventArgs e)
        {
            SpContDiseño.SplitterDistance = 1370;
            if (cerrarSeleciconarTab("NbCrearMaterialTab") == false)
            {
                TbMaestro.SelectedIndex = index;
                index = 0;
            }
            else
            {

                TabPage cmt = new TabPage();
                cm.Dock = DockStyle.Fill;
                cmt.BackColor = System.Drawing.Color.DimGray;
                cmt.Padding = new System.Windows.Forms.Padding(3);
                cmt.Text = "Crear Nuevo Tipo Material";
                cmt.ToolTipText = "Crear Nuevo Tipo Material";
                cmt.Padding = new System.Windows.Forms.Padding(3);
                cmt.Size = new System.Drawing.Size(841, 566);
                cmt.Location = new System.Drawing.Point(4, 24);
                cmt.Controls.Add(cm);
                cmt.Name = "NbCrearMaterialTab";
                TbMaestro.TabPages.Add(cmt);
                TbMaestro.SelectedTab = cmt;
            }
        }

        private void NbDescripcionPerfil_ItemClick(object sender, EventArgs e)
        {
            SpContDiseño.SplitterDistance = 1370;
            if (cerrarSeleciconarTab("NbDescripcionPerfilTab") == false)
            {
                TbMaestro.SelectedIndex = index;
                index = 0;
            }
            else
            {
                TabPage tb = new TabPage();
                CUCrearTipoMaterial fp = new CUCrearTipoMaterial();
                fp.Dock = DockStyle.Fill;
                tb.BackColor = System.Drawing.Color.DimGray;
                tb.Padding = new System.Windows.Forms.Padding(3);
                tb.Text = "Crear Tipo de Perfil";
                tb.ToolTipText = "Crear Tipo de Perfil";
                tb.Padding = new System.Windows.Forms.Padding(3);
                tb.Size = new System.Drawing.Size(841, 566);
                tb.Location = new System.Drawing.Point(4, 24);
                tb.Controls.Add(fp);
                tb.Name = "NbDescripcionPerfilTab";
                TbMaestro.TabPages.Add(tb);
                TbMaestro.SelectedTab = tb;
            }
        }

        private void NbCalidadProducto_ItemClick(object sender, EventArgs e)
        {
            SpContDiseño.SplitterDistance = 1370;
            if (cerrarSeleciconarTab("NbCalidadProductoTab") == false)
            {
                TbMaestro.SelectedIndex = index;
                index = 0;
            }
            else
            {
                TabPage tb = new TabPage();
                CUCalidadMaterial fp = new CUCalidadMaterial();
                fp.Dock = DockStyle.Fill;
                //tb.BackColor = System.Drawing.Color.DimGray;
                tb.Padding = new System.Windows.Forms.Padding(3);
                tb.Text = "Crear Calidad de Producto";
                tb.ToolTipText = "Crear Calidad de Producto";
                tb.Padding = new System.Windows.Forms.Padding(3);
                tb.Size = new System.Drawing.Size(841, 566);
                tb.Location = new System.Drawing.Point(4, 24);
                tb.Name = "NbCalidadProductoTab";
                tb.Controls.Add(fp);
                TbMaestro.TabPages.Add(tb);
                TbMaestro.SelectedTab = tb;
            }
        }

        private void NbCrearTipoEstructura_ItemClick(object sender, EventArgs e)
        {
            SpContDiseño.SplitterDistance = 1370;
            if (cerrarSeleciconarTab("NbCrearTipoEstructuraTab") == false)
            {
                TbMaestro.SelectedIndex = index;
                index = 0;
            }
            else
            {
                TabPage tb = new TabPage();
                CuTipoEstructura ct = new CuTipoEstructura();
                ct.Dock = DockStyle.Fill;
                //tb.BackColor = System.Drawing.Color.DimGray;
                tb.Padding = new System.Windows.Forms.Padding(3);
                tb.Text = "Crear Tipo Estructura";
                tb.ToolTipText = "Tipo Estructura";
                tb.Padding = new System.Windows.Forms.Padding(3);
                tb.Size = new System.Drawing.Size(841, 566);
                tb.Location = new System.Drawing.Point(4, 24);
                tb.Controls.Add(ct);
                tb.Name = "NbCrearTipoEstructuraTab";
                TbMaestro.TabPages.Add(tb);
                TbMaestro.SelectedTab = tb;
            }
        }

        private void NbProyectosDiseño_ItemClick(object sender, EventArgs e)
        {
            SpContDiseño.SplitterDistance = 1370;
            if (cerrarSeleciconarTab("NbRevisonProyectosDiseño") == false)
            {
                TbMaestro.SelectedIndex = index;
                index = 0;
            }
            else
            {
                TabPage tb = new TabPage();
                CuEjecucionProyecto ct = new CuEjecucionProyecto();
                ct.Dock = DockStyle.Fill;
                //tb.BackColor = System.Drawing.Color.DimGray;
                tb.Padding = new System.Windows.Forms.Padding(3);
                tb.Text = "Proyectos Diseño";
                tb.ToolTipText = "Proyectos Diseño";
                tb.Padding = new System.Windows.Forms.Padding(3);
                tb.Size = new System.Drawing.Size(841, 566);
                tb.Location = new System.Drawing.Point(4, 24);
                tb.Controls.Add(ct);
                tb.Name = "NbRevisonProyectosDiseño";
                TbMaestro.TabPages.Add(tb);
                TbMaestro.SelectedTab = tb;
            }
        }
        #endregion

        #region Optimizacion
        private void NbCargarListado_ItemClick(object sender, EventArgs e)
        {
            SpContDiseño.SplitterDistance = 1370;
            if (cerrarSeleciconarTab("NbCargarListadoTab") == false)
            {
                TbMaestro.SelectedIndex = index;
                index = 0;
            }
            else
            {
                TabPage tb = new TabPage();
                CUCargarListadocs fp = new CUCargarListadocs();
                fp.Dock = DockStyle.Fill;
                //tb.BackColor = System.Drawing.Color.DimGray;
                tb.Padding = new System.Windows.Forms.Padding(3);
                tb.Text = "Cargar Listado de Materiales";
                tb.ToolTipText = "Crear Nuevo Tipo Material";
                tb.Padding = new System.Windows.Forms.Padding(3);
                tb.Size = new System.Drawing.Size(841, 566);
                tb.Location = new System.Drawing.Point(4, 24);
                tb.Controls.Add(fp);
                tb.Name = "NbCargarListadoTab";
                TbMaestro.TabPages.Add(tb);
                TbMaestro.SelectedTab = tb;
            }
        }

        private void NbBaseRetales_ItemClick(object sender, EventArgs e)
        {
            SpContDiseño.SplitterDistance = 1370;
            if (cerrarSeleciconarTab("NbBaseRetalesTab") == false)
            {
                TbMaestro.SelectedIndex = index;
                index = 0;
            }
            else
            {
                TabPage tb = new TabPage();
                CURetalesAlmacen fp = new CURetalesAlmacen();
                fp.Dock = DockStyle.Fill;
                //tb.BackColor = System.Drawing.Color.DimGray;
                tb.Padding = new System.Windows.Forms.Padding(3);
                tb.Text = "Base Retales Almacen";
                tb.ToolTipText = "Base Retales Almacen";
                tb.Padding = new System.Windows.Forms.Padding(3);
                tb.Size = new System.Drawing.Size(841, 566);
                tb.Location = new System.Drawing.Point(4, 24);
                tb.Controls.Add(fp);
                tb.Name = "NbBaseRetalesTab";
                TbMaestro.TabPages.Add(tb);
                TbMaestro.SelectedTab = tb;
            }
        }

        #endregion

        #region Almacen
        private void NbCrearRetales_ItemClick(object sender, EventArgs e)
        {
            SpContDiseño.SplitterDistance = 1370;
            if (cerrarSeleciconarTab("NbCrearRetalesTab") == false)
            {
                TbMaestro.SelectedIndex = index;
                index = 0;
            }
            else
            {
                TabPage tb = new TabPage();
                cr.Dock = DockStyle.Fill;
                //tb.BackColor = System.Drawing.Color.DimGray;
                tb.Padding = new System.Windows.Forms.Padding(3);
                tb.Text = "Agregar Inventario Almacen";
                tb.ToolTipText = "Agregar Inventario Almacen";
                tb.Padding = new System.Windows.Forms.Padding(3);
                tb.Size = new System.Drawing.Size(841, 566);
                tb.Location = new System.Drawing.Point(4, 24);
                tb.Controls.Add(cr);
                tb.Name = "NbCrearRetalesTab";
                TbMaestro.TabPages.Add(tb);
                TbMaestro.SelectedTab = tb;
            }
        }

        private void NbRevisionListados_ItemClick(object sender, EventArgs e)
        {
            SpContDiseño.SplitterDistance = 1370;
            if (cerrarSeleciconarTab("NbCrearRetalesTab") == false)
            {
                TbMaestro.SelectedIndex = index;
                index = 0;
            }
            else
            {
                TabPage tb = new TabPage();
                cl.Dock = DockStyle.Fill;
                //tb.BackColor = System.Drawing.Color.DimGray;
                tb.Padding = new System.Windows.Forms.Padding(3);
                tb.Text = "Agregar Inventario Almacen";
                tb.ToolTipText = "Agregar Inventario Almacen";
                tb.Padding = new System.Windows.Forms.Padding(3);
                tb.Size = new System.Drawing.Size(841, 566);
                tb.Location = new System.Drawing.Point(4, 24);
                tb.Controls.Add(cl);
                tb.Name = "NbRevisionListados";
                TbMaestro.TabPages.Add(tb);
                TbMaestro.SelectedTab = tb;
            }
        }
        #endregion

        #region Proyectos
        private void NbClientes_ItemClick(object sender, EventArgs e)
        {
            FrmClientes fc = new FrmClientes();
            fc.Show();
        }

        private void NbCrearProyectos_ItemClick(object sender, EventArgs e)
        {
            SpContDiseño.SplitterDistance = 1370;
            if (cerrarSeleciconarTab("NbCrearProyectosTab") == false)
            {
                TbMaestro.SelectedIndex = index;
                index = 0;
            }
            else
            {
                TabPage tb = new TabPage();
                cp.Dock = DockStyle.Fill;
                cp.DocumentoUsuario = idUsuario;
                //tb.BackColor = System.Drawing.Color.DimGray;
                tb.Padding = new System.Windows.Forms.Padding(3);
                tb.Text = "Manejo de Proyectos";
                tb.ToolTipText = "Manejo de Proyectos";
                tb.Padding = new System.Windows.Forms.Padding(3);
                tb.Size = new System.Drawing.Size(841, 566);
                tb.Location = new System.Drawing.Point(4, 24);
                tb.Name = "NbCrearProyectosTab";
                cp.TipoDato = "Crear";
                cp.BtCliente.Visible = true;
                tb.Controls.Add(cp);
                TbMaestro.TabPages.Add(tb);
                TbMaestro.SelectedTab = tb;
            }
        }

        private void NbConsultaProyectos_ItemClick(object sender, EventArgs e)
        {
            TabPage tb = new TabPage();
            FrmConsultaProyectos fcp = new FrmConsultaProyectos();
            fcp.ShowDialog(this);
        }

        #endregion

        #region Usuario

        private void NbCrearPersona_ItemClick(object sender, EventArgs e)
        {
            SpContDiseño.SplitterDistance = 1370;
            if (cerrarSeleciconarTab("NbCrearPersonaTab") == false)
            {
                TbMaestro.SelectedIndex = index;
                index = 0;
            }
            else
            {
                CUCrearPersona cp = new CUCrearPersona();
                TabPage tb = new TabPage();
                cp.Dock = DockStyle.Fill;
                tb.Padding = new System.Windows.Forms.Padding(3);
                tb.Text = "Crear Persona";
                tb.ToolTipText = "Crear Persona";
                tb.Size = new System.Drawing.Size(841, 566);
                tb.Location = new System.Drawing.Point(4, 24);
                tb.Name = "NbCrearPersonaTab";
                tb.Controls.Add(cp);
                TbMaestro.TabPages.Add(tb);
                TbMaestro.SelectedTab = tb;
            }
        }

        private void NbGestionPersonal_ItemClick(object sender, EventArgs e)
        {
            SpContDiseño.SplitterDistance = 1370;
            if (cerrarSeleciconarTab("NbGestionPersonalTab") == false)
            {
                TbMaestro.SelectedIndex = index;
                index = 0;
            }
            else
            {
                CUGestionPersonal gp = new CUGestionPersonal();
                TabPage tb = new TabPage();
                gp.Dock = DockStyle.Fill;
                tb.Padding = new System.Windows.Forms.Padding(3);
                tb.Text = "Gestión Personal";
                tb.ToolTipText = "Gestión Personal";
                tb.Size = new System.Drawing.Size(841, 566);
                tb.Location = new System.Drawing.Point(4, 24);
                tb.Name = "NbGestionPersonalTab";
                tb.Controls.Add(gp);
                TbMaestro.TabPages.Add(tb);
                TbMaestro.SelectedTab = tb;
            }
        }

        private void NbAsignarCorreo_ItemClick(object sender, EventArgs e)
        {
            SpContDiseño.SplitterDistance = 1370;
            if (cerrarSeleciconarTab("NbAsignarCorreo") == false)
            {
                TbMaestro.SelectedIndex = index;
                index = 0;
            }
            else
            {
                CUCorreoUsuario eu = new CUCorreoUsuario();
                TabPage tb = new TabPage();
                eu.Dock = DockStyle.Fill;
                //tb.BackColor = System.Drawing.Color.DimGray;
                tb.Padding = new System.Windows.Forms.Padding(3);
                tb.Text = "Asignar Correo Usuario";
                tb.ToolTipText = "Asignar Correo Usuario";
                tb.Padding = new System.Windows.Forms.Padding(3);
                tb.Size = new System.Drawing.Size(841, 566);
                tb.Location = new System.Drawing.Point(4, 24);
                tb.Name = "NbAsignarCorreo";
                tb.Controls.Add(eu);
                TbMaestro.TabPages.Add(tb);
                TbMaestro.SelectedTab = tb;
            }
        }
       

        #endregion


        #region Gestion Produccion
        private void NbContratistas_ItemClick(object sender, EventArgs e)
        {
            SpContDiseño.SplitterDistance = 1370;
            if (cerrarSeleciconarTab("NbContratistas") == false)
            {
                TbMaestro.SelectedIndex = index;
                index = 0;
            }
            else
            {
                CUContratistas cCon = new CUContratistas();
                TabPage tb = new TabPage();
                cCon.Dock = DockStyle.Fill;
                //tb.BackColor = System.Drawing.Color.DimGray;
                tb.Padding = new System.Windows.Forms.Padding(3);
                tb.Text = "Contratistas Internos";
                tb.ToolTipText = "Creación de Contratistas Internos";
                tb.Padding = new System.Windows.Forms.Padding(3);
                tb.Size = new System.Drawing.Size(841, 566);
                tb.Location = new System.Drawing.Point(4, 24);
                tb.Name = "NbContratistas";
                
                cp.BtCliente.Visible = true;
                tb.Controls.Add(cCon);
                TbMaestro.TabPages.Add(tb);
                TbMaestro.SelectedTab = tb;
            }
        }
        #endregion

        #endregion

        #region ManejoTabControl

        private void MenuCerrar_Click(object sender, EventArgs e)
        {
            if (TbMaestro.SelectedTab.Name == "TbInicio")
            {

            }
            else
            {
                if (MessageBox.Show("¿Desea Cerrar la Pestaña?", "Aviso", MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
                {
                    if (TbMaestro.SelectedTab.Name == "CrearProyectos")
                    {
                        
                        cp.limpiarControlesCrearProyecto();
                        
                    }
                    
                    TbMaestro.TabPages.Remove(TbMaestro.SelectedTab);
                    TbMaestro.SelectedTab.Controls.Clear();
                }
            }
        }
        #endregion

        #region Manejo Datos Formularios
        #region Retal
        public void recibirDatosretal(string cliente, string codCliente, string proyecto, string codPro, string ot, string codProye)
        {
            cr.DatosProyecto = cliente;
            cr.DatosCliente = proyecto;
            cr.CodCliente = codCliente;
            cr.CodProyecto = codPro;
            cr.OrdenTrabajo = ot;
            cr.CodigoGeneral = codProye;

        }
        #endregion

        #region CrearProyectos
        public void codCliente(string cod, string tipo)
        {
            if (tipo.Equals("Proyecto"))
            {
                cp.CodCliente = cod;
                ClientesClase cli;
                SqlCliente sc = new SqlCliente();
                cli = sc.ConsultaSql(Convert.ToInt32(cod));
                cp.Cliente = cli.NomCLiente;
                cp.Sigla = cli.Sigla;
                byte[] ByteImage = cli.Logo;
                MemoryStream ms = new MemoryStream(ByteImage);
                Image img = System.Drawing.Image.FromStream(ms);
                cp.ImagenCliente = img;
            }

            if (tipo.Equals("Consulta"))
            {
                //cpp.CodCliente = cod;
                //ClientesClase cli;
                //SqlCliente sc = new SqlCliente();
                //cli = sc.ConsultaSql(Convert.ToInt32(cod));
                //cpp.NomCLiente = cli.NomCLiente;
                //cpp.Sigla = cli.Sigla;
                //byte[] ByteImage = cli.Logo;
                //MemoryStream ms = new MemoryStream(ByteImage);
                //Image img = System.Drawing.Image.FromStream(ms);
                //cpp.ImagenCliente = img;
            }

            //cp = sc.ConsultaSql(Convert.ToInt32(cod));

        }

        public void datosContacto(string cod, string nombre, string apellido, string telefono, string cargo, string email)
        {
            cp.IdContacto = cod;
            cp.NombreContacto = nombre;
            cp.ApellidoContacto = apellido;
            cp.TelefonoContacto = telefono;
            cp.Cargo = cargo;
            cp.EmailContacto = email;
            //ap.IdContacto = cod;
        }

        public void datosTipoEstructura(string cod, string descri, string sigla)
        {
            cp.IdTipoestructura = cod;
            cp.DescripcionTipoEstructura = descri;
            cp.SiglaTipoestructura = sigla;
        }

        public void datosCoordinador(string id, string nombre, string tipo)
        {
            if(tipo.Equals("Coordinador"))
            {
                cp.CodCoordinador = id;
                cp.NomCoordinador = nombre;
            }

            if (tipo.Equals("Director"))
            {
                cp.CodCDirector = id;
                cp.NomDirector = nombre;
            }
            
        }

        public void ActualizarProyecto(string codigoProyecto, string tipo)
        {
            if (tipo.Equals("Actualizar"))
            {

                cp.consultaProyecto(codigoProyecto);
                cp.LbCodigoProyecto.Visible = true;
                cp.TsBtActualizar.Enabled = true;
                //cp.LbModifica.Visible = true;
                //cp.LbFondoModi.Visible = true;
                //cp.PlModificacion.Visible = true;
                //cp.PnFondoModi.Visible = true;
                cp.TsCambioProyecto.Enabled = true;
                //cp.TxtModificacion.Visible = true;
                cp.TipoDato = "Actualizar";

            }
            if (tipo.Equals("Adicion"))
            {

                cp.BtCliente.Visible = false;
                cp.consultaProyecto(codigoProyecto);
                cp.limpiarControlesAdicion();
                cp.LbCodigoProyecto.Visible = true;
                cp.TipoDato = "Adicionar";
                cp.TsBtCrear.Enabled = true;
                
            }

        }

         public  void TrazDivulgacioProyecto(string codiProyecto)
        {
                SpContDiseño.SplitterDistance = 0;
                CuEjecucionProyecto fp = new CuEjecucionProyecto(codiProyecto);
                SpContDiseño.Panel2.Controls.Clear();
                fp.Dock = DockStyle.Fill;
                fp.BackColor = System.Drawing.Color.White;
                SpContDiseño.Panel2.Controls.Add(fp);
         }

        #endregion

        #region Datos Diseño

        public void AsignarMaterial(string id, string desCma, string desTek, string peso, string longi, string uni, string materia, string perfil,string esquema)
        {
            cm.Codigo = id;
            cm.Descripcion = desCma;
            cm.DescripcionTekla = desTek;
            cm.Peso = peso;
            cm.Longitud = longi;
            cm.Unidad = uni;
            cm.Calidad = materia;
            cm.Tipo = perfil;
            cm.Esquema = esquema;
        }
        
        #endregion

        #region DatosCliente

        #endregion

        #endregion

        #region Metodos 
        #region Metodo Revisa Tab Abiertas
        public  bool cerrarSeleciconarTab(string name)
        {
            int contador = 0;
           
            string NameTab;

            foreach (TabPage page in TbMaestro.TabPages)
            {
                NameTab = page.Name;
                if (NameTab.Equals(name))
                {

                    contador += 1;
                    
                }
                if (contador == 0)
                {
                    index += 1;
                }

            }

            if (contador > 0)
                return false;
            else
                return true;
        }
        #endregion

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            SpContDiseño.SplitterDistance = 35;
        }

        #region Notificaciones
        public struct FLASHWINFO
        {

            public int cbSize;
            public IntPtr hwnd;
            public int dwFlags;
            public int uCount;
            public int dwTimeout;
        }
        #endregion

        #endregion

        private void BtAtrasPrin_Click(object sender, EventArgs e)
        {
            SpContDiseño.SplitterDistance = 1370;
        }

        #region Eventos Controles
        #region Formulario Principal
        private void FrmDiseñoPrincipalcs_Load(object sender, EventArgs e)
        {
            SpContDiseño.SplitterDistance = 1370;
            AgregarMenusPersonal();
        }

        private void AgregarMenusPersonal()
        {
            // Crear Persona
            NetBarControl.NetBarItem nbCrearPersona = new NetBarControl.NetBarItem();
            nbCrearPersona.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold);
            nbCrearPersona.ForeColor = System.Drawing.Color.DimGray;
            nbCrearPersona.Name = "NbCrearPersona";
            nbCrearPersona.SmallImage = global::GesProDiseño.Properties.Resources.user_silhouette;
            nbCrearPersona.Text = "Crear Persona";
            nbCrearPersona.ItemClick += NbCrearPersona_ItemClick;
            NbPersonal.Items.Add(nbCrearPersona);

            // Gestión Personal
            NetBarControl.NetBarItem nbGestionPersonal = new NetBarControl.NetBarItem();
            nbGestionPersonal.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold);
            nbGestionPersonal.ForeColor = System.Drawing.Color.DimGray;
            nbGestionPersonal.Name = "NbGestionPersonal";
            nbGestionPersonal.SmallImage = global::GesProDiseño.Properties.Resources.application_view_list;
            nbGestionPersonal.Text = "Gestión Personal";
            nbGestionPersonal.ItemClick += NbGestionPersonal_ItemClick;
            NbPersonal.Items.Add(nbGestionPersonal);
        }
        #endregion

        private void TsNotificacion_Click(object sender, EventArgs e)
        {
            //notifyIcon1.ShowBalloonTip(5000, "Información", "El Formulario se ha minizado" , ToolTipIcon.Info);
            //this.Hide();
            FLASHWINFO ofFlashInfo = new FLASHWINFO();
            ofFlashInfo.cbSize = Marshal.SizeOf(ofFlashInfo);
            ofFlashInfo.hwnd = base.Handle;
            ofFlashInfo.dwFlags = (int)FlashStatus.FLASHW_CAPTION;
            ofFlashInfo.uCount = 7;
            ofFlashInfo.dwTimeout = 500;

            FlashWindowEx(ref ofFlashInfo);
 
        }
        #endregion

        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            notifyIcon1.ShowBalloonTip(5000, "Información", "El Formulario se ha Maximizado", ToolTipIcon.Error);
            this.Show();
        }

        private void TbInicio_Click(object sender, EventArgs e)
        {

        }

        private void BtComenzar_Click(object sender, EventArgs e)
        {
            moFlashwInfo.dwFlags = (int)FlashStatus.FLASHW_ALL | (int)FlashStatus.FLASHW_TIMER;
            FlashWindowEx(ref moFlashwInfo);
        }

        private void BtTerminare_Click(object sender, EventArgs e)
        {
            // establecer parada del parpadeo en la estructura de datos
            moFlashwInfo.dwFlags = (int)FlashStatus.FLASHW_STOP;

            // detener el parpadeo
            FlashWindowEx(ref moFlashwInfo);
        }

        

    }
}
