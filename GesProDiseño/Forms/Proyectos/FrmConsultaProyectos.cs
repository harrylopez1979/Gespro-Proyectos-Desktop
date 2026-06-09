using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;
using GesProDiseño.Forms.Clientes;
using GesProDiseño.Forms.Clientes.Clases;
using GesProDiseño.Forms.Principal;
using System.IO;
using GesProDiseño.Forms.Proyectos.Controles;
using GesProDiseño.Forms.ControlUser.Almacen.Clases;
using DaoLibrary;

namespace GesProDiseño.Forms.Proyectos
{
    public partial class FrmConsultaProyectos : Form
    {

        #region Variables Globales

        BindingSource source1 = new BindingSource();
        int Fila;
        string sentenciaSql, consulta, codigo = "";
        #endregion

        #region Instancias de clase
        CargarControlesGenerales ccg = new CargarControlesGenerales();
        //CUCrearProyectos cp = new CUCrearProyectos();
        #endregion

        #region Constructores
        public FrmConsultaProyectos()
        {
            InitializeComponent();
            divulgaciónProyectoToolStripMenuItem.Visible = true;
        }

        public FrmConsultaProyectos(string consulta)
        {
            this.consulta = consulta;
            InitializeComponent();
            adiciónAlProyectoToolStripMenuItem.Visible = true;
            actualizarProyectoToolStripMenuItem.Visible = true;
        }

        #endregion

        #region Metodos de Consulta

        public void ConsultaCLientes(int codigo)
        {
            sentenciaSql = @"select p.CodigoLetras,
                                    p.Id_ot,
                                    p.Descripcion,
                                    t.Descripcion,
                                    p.Estado,
                                    p.Peso,
                                    f.Fecha_Inc,
                                    f.Fecha_Fin,
                                    d.Apellidos_Nombre,
                                    p.Comentario
                                    FROM Proyectos AS p
                                    JOIN Orden_Trabajo AS o
                                    ON p.Id_ot=o.Id_ot
                                    left JOIN Clientes AS c
                                    ON c.Codigo_cliente=o.Cliente
                                    left JOIN AlcanceProyectos AS f
                                    ON p.Id_Proyecto=f.Id_Proyecto
                                    left JOIN Tipo_Estructura  as t
                                    ON t.Id_TipoEstructura=p.Id_TipoEstructura
                                    left JOIN Datos_Personal as d
                                    ON d.id=p.id_coordinador
                                    WHERE o.Cliente=@codCli and f.Servicio=@ser";

            ConexionClass ConexionClass = new ConexionClass();
            SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
            cmd.Parameters.AddWithValue("@codCli", codigo);
            cmd.Parameters.AddWithValue("@ser", "Total");
            ConexionClass.AbrirConexion();
            SqlDataReader dr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(dr);
            dataGridView1.DataSource = dt;
            ConexionClass.CerraConexion();


        }

        public void ConsultaProyectosFecha(DateTime fechaIn, DateTime fechaFin)
        {
            sentenciaSql = @"select p.CodigoLetras,
                                    p.Id_ot,
                                    p.Descripcion,
                                    t.Descripcion,
                                    p.Estado,
                                    p.Peso,
                                    f.Fecha_Inc,
                                    f.Fecha_Fin,
                                    d.Apellidos_Nombre,
                                    p.Comentario
                                    FROM Proyectos AS p
                                    JOIN Orden_Trabajo AS o
                                    ON p.Id_ot=o.Id_ot
                                    left JOIN Clientes AS c
                                    ON c.Codigo_cliente=o.Cliente
                                    left JOIN AlcanceProyectos AS f
                                    ON p.Id_Proyecto=f.Id_Proyecto
                                    left JOIN Tipo_Estructura  as t
                                    ON t.Id_TipoEstructura=p.Id_TipoEstructura
                                    left JOIN Datos_Personal as d
                                    ON d.id=p.id_coordinador
                                    WHERE f.Fecha_Fin>=@fecIn AND f.Fecha_Fin<=@fechFin and f.Servicio=@ser";

            ConexionClass ConexionClass = new ConexionClass();
            SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
            cmd.Parameters.AddWithValue("@fecIn", fechaIn);
            cmd.Parameters.AddWithValue("@fechFin", fechaFin);
            cmd.Parameters.AddWithValue("@ser", "Total");
            ConexionClass.AbrirConexion();
            SqlDataReader dr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(dr);
            dataGridView1.DataSource = dt;
            ConexionClass.CerraConexion();


        }

        public void ConsultaProyectosOt(int ot)
        {
            sentenciaSql = @"select p.CodigoLetras,
                                    p.Id_ot,
                                    p.Descripcion,
                                    t.Descripcion,
                                    p.Estado,
                                    p.Peso,
                                    f.Fecha_Inc,
                                    f.Fecha_Fin,
                                    d.Apellidos_Nombre,
                                    p.Comentario
                                    FROM Proyectos AS p
                                    JOIN Orden_Trabajo AS o
                                    ON p.Id_ot=o.Id_ot
                                    left JOIN Clientes AS c
                                    ON c.Codigo_cliente=o.Cliente
                                    left JOIN AlcanceProyectos AS f
                                    ON p.Id_Proyecto=f.Id_Proyecto
                                    left JOIN Tipo_Estructura  as t
                                    ON t.Id_TipoEstructura=p.Id_TipoEstructura
                                    left JOIN Datos_Personal as d
                                    ON d.id=p.id_coordinador
                                    WHERE o.Id_ot=@ot and f.Servicio=@ser";

            ConexionClass ConexionClass = new ConexionClass();

            SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
            cmd.Parameters.AddWithValue("@ot", ot);
            cmd.Parameters.AddWithValue("@ser", "Total");
            ConexionClass.AbrirConexion();
            SqlDataReader dr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(dr);
            dataGridView1.DataSource = dt;
            ConexionClass.CerraConexion();

        }

        public void ConsultaProyectosEstado(string estado)
        {
            sentenciaSql = @"select p.CodigoLetras,
                                    p.Id_ot,
                                    p.Descripcion,
                                    t.Descripcion,
                                    p.Estado,
                                    p.Peso,
                                    f.Fecha_Inc,
                                    f.Fecha_Fin,
                                    d.Apellidos_Nombre,
                                    p.Comentario
                                    FROM Proyectos AS p
                                    JOIN Orden_Trabajo AS o
                                    ON p.Id_ot=o.Id_ot
                                    left JOIN Clientes AS c
                                    ON c.Codigo_cliente=o.Cliente
                                    left JOIN AlcanceProyectos AS f
                                    ON p.Id_Proyecto=f.Id_Proyecto
                                    left JOIN Tipo_Estructura  as t
                                    ON t.Id_TipoEstructura=p.Id_TipoEstructura
                                    left JOIN Datos_Personal as d
                                    ON d.id=p.id_coordinador
                                    WHERE p.Estado=@Est and f.Servicio=@ser";

            ConexionClass ConexionClass = new ConexionClass();

            SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
            cmd.Parameters.AddWithValue("@Est", estado);
            cmd.Parameters.AddWithValue("@ser", "Total");
            ConexionClass.AbrirConexion();
            SqlDataReader dr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(dr);
            dataGridView1.DataSource = dt;
            ConexionClass.CerraConexion();


        }

        public void ConsultaProyectosGeneral()
        {
            string cnn = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            string senetenciaSql = @"select p.CodigoLetras,
                                    p.Id_ot,
                                    p.Descripcion,
                                    t.Descripcion,
                                    p.Estado,
                                    p.Peso,
                                    f.Fecha_Inc,
                                    f.Fecha_Fin,
                                    d.Apellidos_Nombre,
                                    p.Comentario
                                    FROM Proyectos AS p
                                    JOIN Orden_Trabajo AS o
                                    ON p.Id_ot=o.Id_ot
                                    left JOIN Clientes AS c
                                    ON c.Codigo_cliente=o.Cliente
                                    left JOIN AlcanceProyectos AS f
                                    ON p.Id_Proyecto=f.Id_Proyecto
                                    left JOIN Tipo_Estructura  as t
                                    ON t.Id_TipoEstructura=p.Id_TipoEstructura
                                    left JOIN Datos_Personal as d
                                    ON d.id=p.id_coordinador
                                    WHERE f.Servicio=@ser
                                    Order By p.Id_ot ";

            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(senetenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@ser", "Total");
                ConexionClass.AbrirConexion();
                SqlDataAdapter DatosMaterial = new SqlDataAdapter(cmd);
                DataTable miDataTable = new DataTable();
                DatosMaterial.Fill(miDataTable);
                source1.DataSource = miDataTable;
                this.dataGridView1.DataSource = source1;
                ConexionClass.CerraConexion();
            }
            catch (Exception e)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(e.Message.ToString(), "Error Cargando Los Datos Tabla Base", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        public void ConsultaProyectosCoordinador(string nombre)
        {
            sentenciaSql = @"select p.CodigoLetras,
                                    p.Id_ot,
                                    p.Descripcion,
                                    t.Descripcion,
                                    p.Estado,
                                    p.Peso,
                                    f.FechaInicial,
                                    f.FechaFinal,
                                    d.Apellidos_Nombre,
                                    p.Comentario
                                    FROM Proyectos AS p
                                    JOIN Orden_Trabajo AS o
                                    ON p.Id_ot=o.Id_ot
                                    JOIN Clientes AS c
                                    ON c.Codigo_cliente=o.Cliente
                                    JOIN Fechas_proyecto AS f
                                    ON o.Id_FechasProyecto=f.Id_FechasProyecto
                                    JOIN Tipo_Estructura  as t
                                    ON t.Id_TipoEstructura=p.Id_TipoEstructura
                                    JOIN Datos_Personal as d
                                    ON d.id=p.id_coordinador
                                    WHERE d.Apellidos_Nombre=@Nom and f.Servicio=@ser";

            ConexionClass ConexionClass = new ConexionClass();

            SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
            cmd.Parameters.AddWithValue("@Nom", nombre);
            cmd.Parameters.AddWithValue("@ser", "Total");
            ConexionClass.AbrirConexion();
            SqlDataReader dr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(dr);
            dataGridView1.DataSource = dt;
            ConexionClass.CerraConexion();

        }

        public void cargar_combo_Coordinadores(int cargo1, int cargo2, int cargo3)
        {

            string sentenciaSql = @"select id, Apellidos_Nombre
                                                FROM Datos_Personal 
                                                WHERE CARGO=@car1";

            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                DataSet ds = new DataSet();
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@car1", cargo1);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds, "Datos_Personal");
                CbCoordinador.DataSource = ds.Tables[0].DefaultView;
                CbCoordinador.ValueMember = "id";
                CbCoordinador.DisplayMember = "Apellidos_Nombre";
                CbCoordinador.Text = "";
            }
            catch (Exception e)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(e.Message.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        public void ConsultarClienteDatos(string nomclie)
        {
            sentenciaSql = @"select Codigo_cliente,Sigla,Logo from Clientes where Nombre_Cliente=@nom";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@nom", nomclie);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    TxtCodigo.Text = dr.GetInt32(0) + "";
                    TxtSigla.Text = dr.GetString(1);
                    Byte[] ByteImage;

                    if (dr["Logo"] != DBNull.Value)
                    {
                        ByteImage = (byte[])dr[2];
                        MemoryStream ms = new MemoryStream(ByteImage);
                        Image img = System.Drawing.Image.FromStream(ms);
                        PbCliente.Image = img;
                    }
                    else
                    {
                        PbCliente.Image = global::GesProDiseño.Properties.Resources.imagenNodisponible;
                    }
                }

            }
            catch
            {
                ConexionClass.CerraConexion();
            }

        }


        #endregion

        #region Metodos

        #endregion

        #region Metodos generales
        public void ocultaGroup()
        {
            GbCliente.Visible = false;
            GbConsEstadoproyecto.Visible = false;
            GbConsFecha.Visible = false;
            GbConsOrdenDeTrabajo.Visible = false;
            GbGeneral.Visible = false;
            GbConCoordinadores.Visible = false;
        }

        #endregion

        #region Propiedades Control
        #region Consulta cliente
        public string CodCliente
        {
            get { return TxtCodigo.Text; }
            set { TxtCodigo.Text = value; }
        }


        //public string NomCLiente
        //{
        //    get { return TxtNomCLiente.Text; }
        //    set { TxtNomCLiente.Text = value; }
        //}

        public string Sigla
        {
            get { return TxtSigla.Text; }
            set { TxtSigla.Text = value; }
        }

        public Image ImagenCliente
        {
            get { return PbCliente.Image; }
            set { PbCliente.Image = value; }
        }
        #endregion
        #endregion

        #region Eventos Controles
        private void CbParametroConsulta_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            ocultaGroup();
            dataGridView1.DataSource = null;
            if (CbParametroConsulta.Text == "General")
            {
                TxtNombreProyecto.Clear();
                ConsultaProyectosGeneral();
                //cambiarColorDatagrid();
                GbGeneral.Visible = true;
            }

            if (CbParametroConsulta.Text == "Cliente")
            {

                GbCliente.Visible = true;
                CbClientes.DataSource = null;
                ccg.cargar_combo_general(CbClientes, "Codigo_cliente", "Nombre_Cliente", "Clientes");
                TxtCodigo.Clear();
                TxtSigla.Clear();
                PbCliente.Image = global::GesProDiseño.Properties.Resources.imagenNodisponible;

            }

            if (CbParametroConsulta.Text == "Fechas")
            {

                GbConsFecha.Visible = true;
            }

            if (CbParametroConsulta.Text == "Orden de Trabajo")
            {
                GbConsOrdenDeTrabajo.Visible = true;
                CbOt.DataSource = null;
                ccg.cargar_combo_general(CbOt, "Id_ot", "Id_ot", "Orden_Trabajo");
            }

            if (CbParametroConsulta.Text == "Estado")
            {

                GbConsEstadoproyecto.Visible = true;
            }

            if (CbParametroConsulta.Text == "Coordinador")
            {
                CbCoordinador.DataSource = null;
                GbConCoordinadores.Visible = true;
                cargar_combo_Coordinadores(8, 9, 10);
            }

        }

        private void TxtNombreProyecto_TextChanged_1(object sender, EventArgs e)
        {
            try
            {
                source1.Filter = "Descripcion LIKE '%" + this.TxtNombreProyecto.Text + "%'";
                //cambiarColorDatagrid();
            }
            catch
            {
            }
        }

        #region Formulario
        private void FrmConsultaProyectos_Load(object sender, EventArgs e)
        {
            ocultaGroup();
        }
        #endregion

        #region datagrid
        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Fila = this.dataGridView1.CurrentRow.Index;

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            Fila = this.dataGridView1.CurrentRow.Index;
        }


        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            Fila = this.dataGridView1.CurrentRow.Index;
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dataGridView1.Columns["CodigoLetras"].HeaderText = "Código";
            dataGridView1.Columns["CodigoLetras"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns["CodigoLetras"].ToolTipText = "Código que se le asigno al Proyecto";
            dataGridView1.Columns["CodigoLetras"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dataGridView1.Columns["Id_ot"].HeaderText = "OT";
            dataGridView1.Columns["Id_ot"].ToolTipText = "Orden de Trabajo Asignada al proyecto";
            dataGridView1.Columns["Id_ot"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dataGridView1.Columns["Descripcion"].HeaderText = "Descripción del Proyecto";
            dataGridView1.Columns["Descripcion"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridView1.Columns["Descripcion"].ToolTipText = "Descripción Asignada por el area comercial al proyecto";
            dataGridView1.Columns["Descripcion"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dataGridView1.Columns["Descripcion1"].HeaderText = "Tipo de Estructura";
            dataGridView1.Columns["Descripcion1"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridView1.Columns["Descripcion1"].ToolTipText = "Tipo de Estructura del Proyecto";
            dataGridView1.Columns["Descripcion1"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dataGridView1.Columns["Estado"].HeaderText = "Estado";
            dataGridView1.Columns["Estado"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns["Estado"].ToolTipText = "Indica el estado actual del proyecto";
            dataGridView1.Columns["Estado"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dataGridView1.Columns["Peso"].HeaderText = "Peso";
            dataGridView1.Columns["Peso"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns["Peso"].ToolTipText = "Peso Asignado Al proyecto Tentativo";
            dataGridView1.Columns["Peso"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;


            dataGridView1.Columns["Fecha_Inc"].HeaderText = "Fec In";
            dataGridView1.Columns["Fecha_Inc"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns["Fecha_Inc"].ToolTipText = "Fecha Inicial de Proyecto";
            dataGridView1.Columns["Fecha_Inc"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dataGridView1.Columns["Fecha_Inc"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dataGridView1.Columns["Fecha_Fin"].HeaderText = "Fec Fin";
            dataGridView1.Columns["Fecha_Fin"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns["Fecha_Fin"].ToolTipText = "Fecha Final de Proyecto";
            dataGridView1.Columns["Fecha_Fin"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dataGridView1.Columns["Fecha_Fin"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dataGridView1.Columns["Apellidos_Nombre"].HeaderText = "Coordinador Asignado";
            dataGridView1.Columns["Apellidos_Nombre"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridView1.Columns["Apellidos_Nombre"].ToolTipText = "Coordinador que Dirige el proyecto";
            dataGridView1.Columns["Apellidos_Nombre"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dataGridView1.Columns["Comentario"].HeaderText = "Comentario";
            dataGridView1.Columns["Comentario"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridView1.Columns["Comentario"].ToolTipText = "Comentarios realizados para los cambios de proyecto";
            dataGridView1.Columns["Comentario"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            for (int i = 0; i <= dataGridView1.RowCount - 1; i++)
            {
                if (dataGridView1.Rows[i].Cells[4].Value.Equals("Activo"))
                {
                    dataGridView1[0, i].Style.BackColor = Color.Green;
                    dataGridView1[0, i].Style.ForeColor = Color.White;
                }
                if (dataGridView1.Rows[i].Cells[4].Value.Equals("Suspendido"))
                {
                    dataGridView1[0, i].Style.BackColor = Color.Orange;
                    dataGridView1[0, i].Style.ForeColor = Color.White;
                }
                if (dataGridView1.Rows[i].Cells[4].Value.Equals("Terminado"))
                {
                    dataGridView1[0, i].Style.BackColor = Color.SteelBlue;
                    dataGridView1[0, i].Style.ForeColor = Color.White;
                }

                if (dataGridView1.Rows[i].Cells[4].Value.Equals("Cancelado"))
                {
                    dataGridView1[0, i].Style.BackColor = Color.Red;
                    dataGridView1[0, i].Style.ForeColor = Color.White;
                }

            }
        }
        #endregion

        #region Combo
        private void CbClientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConsultarClienteDatos(CbClientes.Text);
        }
        #endregion

        #region ToolTip
        private void actualizarProyectoToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            try
            {
                string codigo = Convert.ToString(dataGridView1[0, Fila].Value);

                IForm miINterfaz = this.Owner as IForm;
                if (miINterfaz != null)
                {
                    miINterfaz.ActualizarProyecto(codigo, "Actualizar");
                    this.Hide();
                }
            }
            catch
            {
            }
        }

        private void adiciónAlProyectoToolStripMenuItem_Click(object sender, EventArgs e)
        {

            try
            {
                codigo = Convert.ToString(dataGridView1[0, Fila].Value);
                IForm miINterfaz = this.Owner as IForm;
                if (miINterfaz != null)
                {
                    miINterfaz.ActualizarProyecto(codigo, "Adicion");
                    this.Hide();
                }
            }
            catch
            {
            }



        }
        #endregion
        #endregion

        #region Eventos Botones
        private void BtCliente_Click_1(object sender, EventArgs e)
        {
            FrmConsultaCliente fc = new FrmConsultaCliente("Consulta");
            fc.Show(this);
        }

        private void BtConsultar_Click_1(object sender, EventArgs e)
        {
            if (CbClientes.Text == "")
            {
                MessageBox.Show("Debe seleccionar un cliente para la consulta", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                dataGridView1.DataSource = null;
                ConsultaCLientes(Convert.ToInt32(TxtCodigo.Text));
            }
        }

        private void BtConsFechas_Click_1(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            ConsultaProyectosFecha(DtFechaInicial.Value, DtFechaFin.Value);
        }

        private void BtConsOt_Click(object sender, EventArgs e)
        {
            if (CbOt.Text == "")
            {
                MessageBox.Show("Debe seleccionar una orden de trabajo", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                dataGridView1.DataSource = null;
                ConsultaProyectosOt(Convert.ToInt32(CbOt.Text));
            }
        }

        private void BtConsEstado_Click_1(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            ConsultaProyectosEstado(CbEstadodeProyecto.Text);
        }

        private void BtConsultaCoordinador_Click_1(object sender, EventArgs e)
        {
            if (CbCoordinador.Text == "")
            {
                MessageBox.Show("Debe Ingresar un nombre de coordinador para la consulta", "aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {

                ConsultaProyectosCoordinador(CbCoordinador.Text);
            }

        }

        private void divulgaciónProyectoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                codigo = Convert.ToString(dataGridView1[0, Fila].Value);
                IForm miINterfaz = this.Owner as IForm;
                if (miINterfaz != null)
                {
                    miINterfaz.TrazDivulgacioProyecto(codigo);
                    this.Hide();
                }
            }
            catch (Exception)
            {
            }
        }

        #endregion


    }
}
