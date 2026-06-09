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
using System.IO;
using GesProDiseño.Forms.ControlUser.Base_Dibujo;
using GesProDiseño.Forms.Personal.Clases;
using GesProDiseño.Forms.ControlUser.Base_Dibujo.Clases;
using GesProDiseño.Forms.Proyectos.Clases;
using DaoLibrary;
namespace GesProDiseño.Forms.Generales.Controles
{
    public partial class CuEjecucionProyecto : UserControl
    {
        #region Variables Globales

        string sentenciaSql, fechaCon, codigo;
        DateTime fecha;
        BindingSource source1 = new BindingSource();
        int Fila, idCorreo;
        private string codiProyecto;
        List<AlcanceProyectoClase> otAlcan = new List<AlcanceProyectoClase>();
        #endregion

        #region Constructores
        public CuEjecucionProyecto()
        {
            InitializeComponent();
            //SpDatosProyecto.SplitterDistance = 1100;
        }

        public CuEjecucionProyecto(string codiProyecto)
        {
            InitializeComponent();
            this.codiProyecto = codiProyecto;
            consultaProyecto(codiProyecto);
            consultaCorreo(Convert.ToInt32(LbIdProyecto.Text));
            //consultaCorreo(codiProyecto);
            correHtml sc = new correHtml();
            WebCorreo.DocumentText = sc.consultarCorreo(codiProyecto);
            OcultarGroup();
            SpDivulgacion.SplitterDistance = 150;
            cargarChar();

        }
        #endregion

        #region Eventos Controles



        #region eventos Grilla

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                Fila = this.dataGridView1.CurrentRow.Index;
                idCorreo = Convert.ToInt32(dataGridView1[1, Fila].Value);
            }
            catch
            {
            }
        }

        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                string correo = consultaCorreoId(idCorreo);
                WebCorreo.DocumentText = correo;
            }
            catch
            {
            }
        }
        #endregion   

        #region Menu Contextual
        private void datosProyectoToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (codigo == null)
            {

            }
            else
            {
                consultaProyecto(codigo);
                CargarDataListados(codigo);
                //SpDatosProyecto.SplitterDistance = 0;
                ChbComercial.Checked = true;
            }
        }
        #endregion

        #region Botones Eventos
        private void BtAgregarListado1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Seleccione un archivo";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                //SpDatosProyecto.SplitterDistance = 0;
                LbListado.Text = ofd.FileName;
                BtCrearListado.Visible = true;

            }
            //SpDatosProyecto.SplitterDistance = 0;
        }

        private void BtCrearListado_Click_1(object sender, EventArgs e)
        {
            if (validarControles())
            {
                TabControl obj = this.Parent.Parent as TabControl;
                TabPage tb = new TabPage();
                CUCargarListadocs fp = new CUCargarListadocs(LbListado.Text, Convert.ToInt32(TxtUltimaFila.Text), codigo, TxtDescriProyecto.Text, CbTipo.Text, Convert.ToInt32(LbIdProyecto.Text));
                fp.Dock = DockStyle.Fill;
                tb.Padding = new System.Windows.Forms.Padding(3);
                tb.Text = "Lista Materiales Proyecto: " + codigo;
                tb.ToolTipText = "Crear Listado de Materiales";
                tb.Controls.Add(fp);
                obj.TabPages.Add(tb);
                obj.SelectedTab = tb;
            }
            else
            {
                MessageBox.Show("Los datos deben estan incompletos por favor digite todas la casillas", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TsBtCorreooriginal_Click(object sender, EventArgs e)
        {
            correHtml sc = new correHtml();
            WebCorreo.DocumentText = sc.consultarCorreo(codigo);
        }
        #endregion

        #endregion

        #region Metodos


        #region Ocultar Group
        public void OcultarGroup()
        {
            GbAcabado.Visible = false;
            GbComercial.Visible = false;
            GbEntrega.Visible = false;
            GbFechas.Visible = false;
            GbObservaciones.Visible = false;
            GbTecnicos.Visible = false;
            GbDesarrollo.Visible = false;
            BtAgregarListado1.Visible = false;
            BtCrearListado.Visible = false;

        }


        #endregion



        #endregion

        #region Sentencia Sql
        //        public void consultaProyecto(string codigo)
        //        {
        //            sentenciaSql = @"select c.Nombre_Cliente,
        //                                    c.Codigo_cliente,
        //                                    c.Sigla,
        //                                    o.Cotizacion,
        //                                    o.No_Contrato,
        //                                    p.Descripcion,
        //                                    p.Estado,
        //                                    a.Diseño,
        //                                    a.Plano,
        //                                    a.Fabricacion,
        //                                    a.CNC,
        //                                    a.Transporte,
        //                                    a.Montaje,
        //                                    a.ObrasCiviles,
        //                                    a.ObrasElectricas,
        //                                    u.id_Contacto,
        //                                    u.Nombre,
        //                                    u.Apellido,
        //                                    u.Cargo,
        //                                    u.celular,
        //                                    u.email,
        //                                    s.Id_SitioEntrega,
        //                                    s.Pais,
        //                                    s.Departamento,
        //                                    s.Ciudad,
        //                                    s.Acceso,
        //                                    d.Apellidos_Nombre,
        //                                    d.id,
        //                                    f.Id_FechasProyecto,
        //                                    f.FechaInicial,
        //                                    f.FechaFinal,
        //                                    f.FechaInDiseño,
        //                                    f.FechaFinDiseño,
        //                                    f.FechaInFabricacion,
        //                                    f.FechaFInFabricacion,
        //                                    f.FechaInDespachos,
        //                                    f.FechaFinDespachos,
        //                                    t.Id_TipoEstructura,
        //                                    t.Descripcion,
        //                                    t.Sigla,
        //                                    p.Peso,
        //                                    p.Cantidad,
        //                                    p.Acabado,
        //                                    p.Observaciones,
        //                                    o.Id_ot,
        //                                    a.Id_Alcance,
        //                                    p.Codigo,
        //                                    p.Id_Proyecto,
        //                                    c.Logo,
        //                                    p.Comentario,
        //                                    a.Otro
        //                                    FROM Proyectos AS p
        //                                    JOIN Orden_Trabajo AS o
        //                                    ON o.Id_ot=p.Id_ot
        //                                    JOIN Contactos_Clientes AS u
        //                                    ON u.id_Contacto=p.id_Contacto
        //                                    JOIN Alcance AS a
        //                                    ON a.id_Alcance=p.id_Alcance
        //                                    JOIN Tipo_Estructura AS t
        //                                    ON t.Id_TipoEstructura=p.Id_TipoEstructura
        //                                    JOIN SitioEntrega AS s
        //                                    ON s.Id_SitioEntrega=p.Id_SitioEntrega
        //                                    JOIN Clientes AS c
        //                                    ON o.Cliente=c.Codigo_cliente
        //                                    JOIN Datos_Personal AS d
        //                                    ON p.id_coordinador=d.id
        //                                    JOIN Fechas_proyecto AS f
        //                                    ON f.Id_FechasProyecto=o.Id_FechasProyecto
        //                                    Where p.CodigoLetras=@cod";

        //            using (SqlConnection cn = new SqlConnection(cnn))
        //            {
        //                try
        //                {
        //                    SqlCommand cmd = new SqlCommand(sentenciaSql, cn);
        //                    cmd.Parameters.AddWithValue("@cod", codigo);
        //                    ConexionClass.AbrirConexion();
        //                    SqlDataReader dr = cmd.ExecuteReader();
        //                    if (dr.Read())
        //                    {
        //                        TxtCodigo.Text = codigo;
        //                        TxtRazonSocial.Text = dr.GetString(0);
        //                        LbCodigoProyecto.Text = dr.GetInt32(1) + "";
        //                        TxtSigla.Text = dr.GetString(2);
        //                        TxtCotizacion.Text = dr.GetString(3);
        //                        TxtNoContrato.Text = dr.GetString(4);
        //                        TxtDescriProyecto.Text = dr.GetString(5);
        //                        Cbestado.Text = dr.GetString(6);
        //                        LbIdContacto.Text = dr.GetInt32(15) + "";
        //                        TxtNombreContacto.Text = dr.GetString(16);
        //                        TxtApellidoContacto.Text = dr.GetString(17);
        //                        txtCargoContacto.Text = dr.GetString(18);
        //                        TxtTelefonoContacto.Text = dr.GetString(19);
        //                        TxtEmailContacto.Text = dr.GetString(20);
        //                        LbIdSitio.Text = dr.GetInt32(21) + "";
        //                        TxtPais.Text = dr.GetString(22);
        //                        TxtDepto.Text = dr.GetString(23);
        //                        TxtMunicipio.Text = dr.GetString(24);
        //                        TxtAcceso.Text = dr.GetString(25);
        //                        TxtCoordinador.Text = dr.GetString(26);
        //                        LbIdCoor.Text = dr.GetInt32(27) + "";
        //                        LbIdTipoestructura.Text = dr.GetInt32(37) + "";
        //                        TxtTipoEstructura.Text = dr.GetString(38);
        //                        TxtSiglaEstructura.Text = dr.GetString(39);
        //                        TxtPeso.Text = dr.GetDouble(40) + "";
        //                        TxtCantidad.Text = dr.GetInt32(41) + "";
        //                        RiTxtAcabado.Rtf = dr.GetString(42);
        //                        RitxtObservaciones.Rtf = dr.GetString(43);
        //                        LbOt.Text = dr.GetInt32(44) + "";
        //                        LbIdProyectoConsecutivo.Text = dr.GetInt32(46) + "";
        //                        LbIdProyecto.Text = dr.GetInt32(47) + "";

        //                        if (dr[48] != DBNull.Value)
        //                        {
        //                            byte[] ByteImage = (byte[])dr[48];
        //                            MemoryStream ms = new MemoryStream(ByteImage);
        //                            Image img = System.Drawing.Image.FromStream(ms);
        //                            PbCliente.Image = img;
        //                        }
        //                        else
        //                        {
        //                            PbCliente.Image = global::GesProDiseño.Properties.Resources.imagenNodisponible;
        //                        }

        //                        TxtMotivo.Text = dr.GetString(49);
        //                        //TxtOtro.Text = dr.GetString(50);
        //                    }
        //                    ConexionClass.CerraConexion();
        //                }
        //                catch
        //                {
        //                }
        //            }

        //        }

        public void ConsultaProyectosGeneral()
        {
            ConexionClass ConexionClass = new ConexionClass();
            string senetenciaSql = @"select p.CodigoLetras,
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
                                    ON d.id=p.id_coordinador";


            try
            {
                SqlCommand cmd = new SqlCommand(senetenciaSql, ConexionClass.Conexion("Conexion1"));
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

        public void ConsultaProyectosGeneral(string estado)
        {
            ConexionClass ConexionClass = new ConexionClass();
            string senetenciaSql = @"select p.CodigoLetras,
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
                                    WHERE p.Estado=@est";


            try
            {
                SqlCommand cmd = new SqlCommand(senetenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@est", estado);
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

        public void CargarDataListados(string codigo)
        {
            sentenciaSql = @"select c.Id_Listado,
                                        c.Id_Proyecto,
                                        c.fecha_inicio, 
                                        c.fecha_tramite,
                                        c.estado,
                                        c.peso_total
                                        from Control_Listados AS c
                                        JOIN Proyectos AS p
                                        ON c.Id_Proyecto=p.Id_Proyecto
                                        WHERE p.CodigoLetras=@cod";

            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@cod", codigo);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dr);
                DtControlListados.DataSource = dt;
                ConexionClass.CerraConexion();
                //data.DefaultCellStyle.ForeColor = Color.Black;


            }
            catch (Exception e)
            {

                MessageBox.Show(e.Message.ToString(), "Error Cargando Los Datos Tabla Base", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ConexionClass.CerraConexion();
            }

        }

        public void consultaCorreo(int codigo)
        {
            sentenciaSql = @"Select revision_Numero,
                                    idCorreo,fechaModificacion, 
                                    motivo_Modificacion FROM Revisiones_Proyectos 
                                    WHERE Id_Proyecto=@cod";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@cod", codigo);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dr);
                dataGridView1.DataSource = dt;
                ConexionClass.CerraConexion();

                dataGridView1.Columns["revision_Numero"].HeaderText = "Rev";
                dataGridView1.Columns["revision_Numero"].Width = 40;
                dataGridView1.Columns["revision_Numero"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns["revision_Numero"].ToolTipText = "Revisiones Realizadas al Proyecto";

                dataGridView1.Columns["idCorreo"].HeaderText = "Cod";
                dataGridView1.Columns["idCorreo"].Width = 40;
                dataGridView1.Columns["idCorreo"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns["idCorreo"].ToolTipText = "Código Registro Envio Correo";


                dataGridView1.Columns["fechaModificacion"].HeaderText = "Fec Mod";
                dataGridView1.Columns["fechaModificacion"].Width = 80;
                dataGridView1.Columns["fechaModificacion"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns["fechaModificacion"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dataGridView1.Columns["fechaModificacion"].ToolTipText = "Fecha que se aplico la Modificación";


                dataGridView1.Columns["motivo_Modificacion"].HeaderText = "Descripción Modificación";
                dataGridView1.Columns["motivo_Modificacion"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                dataGridView1.Columns["motivo_Modificacion"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;


            }
            catch (Exception e)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(e.Message.ToString(), "Error Cargando Los Datos Tabla Base", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        public string consultaCorreoId(int codigo)
        {
            sentenciaSql = @"Select correoHtml
                                    FROM Correo_Divulgacion 
                                    WHERE id_correo=@id";
            string correo = "";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", codigo);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    correo = dr.GetString(0);
                }
                else
                {
                    correo = @"<html><body><h1>No exite correo Divulgación</h1></body></html>";
                }
                ConexionClass.CerraConexion();
                //data.DefaultCellStyle.ForeColor = Color.Black;
            }
            catch (Exception)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show("No se pudo realizar la consulta", "Error Cargando Los Datos Tabla Base", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return correo;
        }

        public int consultaCodigoPro(string codigo)
        {
            int idProyecto = 0;
            sentenciaSql = @"select  Id_Proyecto from Proyectos where CodigoLetras=@cl";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@cl", codigo);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    idProyecto = dr.GetInt32(0);
                }
            }
            catch (Exception)
            {

            }
            finally
            {
                ConexionClass.CerraConexion();
            }

            return idProyecto;
        }

        #endregion


        #region ConsultaSql
        public void consultaProyecto(string codigo)
        {





            sentenciaSql = @"select c.Nombre_Cliente,
                                    c.Codigo_cliente,
                                    c.Sigla,
                                    o.Cotizacion,
                                    o.No_Contrato,
                                    p.Descripcion,
                                    p.Estado,
                                    u.id_Contacto,
                                    u.Nombre,
                                    u.Apellido,
                                    u.Cargo,
                                    u.celular,
                                    u.email,
                                    s.Id_SitioEntrega,
                                    s.Pais,
                                    s.Departamento,
                                    s.Ciudad,
                                    s.Acceso,
                                    d.Apellidos_Nombre,
                                    d.id,
                                    t.Id_TipoEstructura,
                                    t.Descripcion,
                                    t.Sigla,
                                    p.Peso,
                                    p.Cantidad,
                                    p.Acabado,
                                    p.Observaciones,
                                    o.Id_ot,
                                    p.Codigo,
                                    p.Id_Proyecto,
                                    c.Logo,
                                    p.Comentario,   
                                    o.id
                                    FROM Proyectos AS p
                                    JOIN Orden_Trabajo AS o
                                    ON o.Id_ot=p.Id_ot
                                    JOIN Contactos_Clientes AS u
                                    ON u.id_Contacto=p.id_Contacto
                                    JOIN Tipo_Estructura AS t
                                    ON t.Id_TipoEstructura=p.Id_TipoEstructura
                                    JOIN SitioEntrega AS s
                                    ON s.Id_SitioEntrega=p.Id_SitioEntrega
                                    JOIN Clientes AS c
                                    ON o.Cliente=c.Codigo_cliente
                                    JOIN Datos_Personal AS d
                                    ON p.id_coordinador=d.id
                                    Where p.CodigoLetras=@cod";

            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@cod", codigo);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    TxtCodigo.Text = codigo;
                    //LbCodigoProyecto.Text = codigo;
                    TxtRazonSocial.Text = dr.GetString(0);
                    LbCodigoProyecto.Text = dr.GetInt32(1) + "";
                    TxtSigla.Text = dr.GetString(2);
                    TxtCotizacion.Text = dr.GetString(3);
                    TxtNoContrato.Text = dr.GetString(4);
                    TxtDescriProyecto.Text = dr.GetString(5);
                    Cbestado.Text = dr.GetString(6);
                    LbIdContacto.Text = dr.GetInt32(7) + "";
                    TxtNombreContacto.Text = dr.GetString(8);
                    TxtApellidoContacto.Text = dr.GetString(9);
                    txtCargoContacto.Text = dr.GetString(10);
                    TxtTelefonoContacto.Text = dr.GetString(11);
                    TxtEmailContacto.Text = dr.GetString(12);
                    LbIdSitio.Text = dr.GetInt32(13) + "";
                    TxtPais.Text = dr.GetString(14);
                    TxtDepto.Text = dr.GetString(15);
                    TxtMunicipio.Text = dr.GetString(16);
                    TxtAcceso.Text = dr.GetString(17);
                    TxtCoordinador.Text = dr.GetString(18);
                    LbIdCoor.Text = dr.GetInt32(19) + "";
                    LbIdTipoestructura.Text = dr.GetInt32(20) + "";
                    TxtTipoEstructura.Text = dr.GetString(21);
                    TxtSiglaEstructura.Text = dr.GetString(22);
                    TxtPeso.Text = dr.GetDouble(23) + "";
                    TxtCantidad.Text = dr.GetInt32(24) + "";
                    RiTxtAcabado.Rtf = dr.GetString(25);
                    RitxtObservaciones.Rtf = dr.GetString(26);
                    LbOt.Text = dr.GetInt32(27) + "";
                    LbIdProyectoConsecutivo.Text = dr.GetInt32(28) + "";
                    LbIdProyecto.Text = dr.GetInt32(29) + "";


                    if (dr[30] != DBNull.Value)
                    {
                        byte[] ByteImage = (byte[])dr[30];
                        MemoryStream ms = new MemoryStream(ByteImage);
                        Image img = System.Drawing.Image.FromStream(ms);
                        PbCliente.Image = img;
                    }
                    else
                    {
                        PbCliente.Image = global::GesProDiseño.Properties.Resources.imagenNodisponible;
                    }

                    TxtMotivo.Text = dr.GetString(31);
                    LbDirector.Text = Convert.ToString((dr.GetInt32(32)));
                    TxtDirector.Text = nombreDirector(Convert.ToInt32(LbDirector.Text));

                }
                ConexionClass.CerraConexion();
                AlcanceProyecto(Convert.ToInt32(LbIdProyecto.Text));
                BarcodeGenerador bc = new BarcodeGenerador();
                StringBuilder datos = new StringBuilder();
                Bitmap bm = null;
                datos.Append("Cód: ");
                datos.Append(TxtCodigo.Text + "\n");
                datos.Append("Ot: ");
                datos.Append(LbOt.Text + "\n");
                datos.Append("Con: ");
                datos.Append(TxtNoContrato.Text + "\n");
                datos.Append("Cot: " + TxtCotizacion.Text);

                bm = bc.DataMatrix(datos.ToString(), 3);
                //bm = bc.DataMatrix("www.google.com.co", 3);
                if (bm != null)
                {
                    PbBarCode.Image = bm;
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.ToString());
            }


        }




        public string nombreDirector(int id)
        {
            sentenciaSql = @"select Apellidos_Nombre from Datos_Personal where id=@id";
            string nombre = "";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", id);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    nombre = dr.GetString(0);
                }
            }
            catch (Exception)
            {

            }
            finally
            {
                ConexionClass.CerraConexion();
            }

            return nombre;
        }


        void AlcanceProyecto(int idProyecto)
        {
            sentenciaSql = @"select Id_Proyecto, Servicio, Fecha_Inc, Fecha_Fin, Dias from AlcanceProyectos where Id_Proyecto=@id";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", idProyecto);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    otAlcan.Add(new AlcanceProyectoClase(dr.GetInt32(0), dr.GetString(1), dr.GetDateTime(2), dr.GetDateTime(3), dr.GetInt32(4)));
                }
            }
            catch (Exception)
            {

            }
            finally
            {
                    ConexionClass.CerraConexion();
            }


            int contDatos = 0;
            DateTime fcha = DateTime.Now;
            int dia = 0;
            int lineas = otAlcan.Count - 1;
            if (lineas > 0)
                DtAlcanceProyecto.Rows.Add(lineas);
            foreach (var l in otAlcan)
            {
                //if (l.Servicio == "Total")
                //{
                //    DtFechaInicial.Value = l.Fecha_Inc;
                //    fcha = l.Fecha_Fin;
                //    dia = l.Dias;
                //}
                //else
                //{
                string fecha;
                DtAlcanceProyecto[0, contDatos].Value = l.Servicio;
                fecha = string.Format("{0:dd/MM/yyyy}", l.Fecha_Inc);
                DtAlcanceProyecto[2, contDatos].Value = fecha;
                fecha = string.Format("{0:dd/MM/yyyy}", l.Fecha_Fin);
                DtAlcanceProyecto[3, contDatos].Value = fecha;
                DtAlcanceProyecto[1, contDatos].Value = l.Dias;
                //}
                contDatos += 1;
            }
            //DtAlcanceProyecto.DataSource = null;
            //DtAlcanceProyecto.DataSource = otAlcan;

        }
        #endregion


        #region Metodos
        public void cambiarColorDatagrid()
        {
            for (int i = 0; i <= dataGridView1.RowCount - 1; i++)
            {
                if (dataGridView1.Rows[i].Cells[4].Value.Equals("Activo"))
                {
                    dataGridView1.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.LimeGreen;
                    dataGridView1.Rows[i].DefaultCellStyle.ForeColor = System.Drawing.Color.White;
                }
                if (dataGridView1.Rows[i].Cells[4].Value.Equals("Suspendido"))
                {
                    dataGridView1.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.Orange;
                    dataGridView1.Rows[i].DefaultCellStyle.ForeColor = System.Drawing.Color.White;
                }
                if (dataGridView1.Rows[i].Cells[4].Value.Equals("Terminado"))
                {
                    dataGridView1.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.SteelBlue;
                    dataGridView1.Rows[i].DefaultCellStyle.ForeColor = System.Drawing.Color.White;
                }

                if (dataGridView1.Rows[i].Cells[4].Value.Equals("Cancelado"))
                {
                    dataGridView1.Rows[i].DefaultCellStyle.BackColor = System.Drawing.Color.Red;
                    dataGridView1.Rows[i].DefaultCellStyle.ForeColor = System.Drawing.Color.White;
                }

                if (dataGridView1.Rows[i].Cells[0].Value.Equals("n/a"))
                {
                    dataGridView1.Rows.RemoveAt(i);
                }

            }
        }




        public void borrarControles()
        {
            LbListado.Text = "";
            TxtUltimaFila.Clear();
            CbTipo.Text = "";
        }

        public bool validarControles()
        {
            errorProvider1.Clear();
            int contador = 0;

            if (TxtCodigo.Text == "")
            {
                errorProvider1.SetError(GbDesarrollo, "Debe seleccionar un proyecto");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(GbDesarrollo, "");
            }
            if (LbListado.Text == "")
            {
                errorProvider1.SetError(LbListado, "Debe seleccionar un listado para cargar");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(LbListado, "");
            }


            if (TxtUltimaFila.Text == "")
            {
                errorProvider1.SetError(TxtUltimaFila, "Debe ingresar la última fila de listado Excel");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(TxtUltimaFila, "");
            }

            if (CbTipo.Text == "")
            {
                errorProvider1.SetError(CbTipo, "Debe seleccionar el tipo  de listado que va a crear");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(CbTipo, "");
            }

            if (contador > 0)
                return false;
            else
                return true;
        }
        #endregion

        private void ChbComercial_CheckedChanged(object sender, EventArgs e)
        {
            if (ChbComercial.Checked)
            {
                OcultarGroup();
            }
            GbComercial.Visible = true;
            ChbAcabado.Checked = false;
            ChbDesarrollo.Checked = false;
            ChbEntrega.Checked = false;
            ChbFechas.Checked = false;
            ChbObserva.Checked = false;
            ChbTecnicos.Checked = false;
        }

        private void ChbEntrega_CheckedChanged(object sender, EventArgs e)
        {
            if (ChbEntrega.Checked)
            {
                OcultarGroup();
            }
            GbEntrega.Visible = true;
            ChbAcabado.Checked = false;
            ChbComercial.Checked = false;
            ChbDesarrollo.Checked = false;
            ChbFechas.Checked = false;
            ChbObserva.Checked = false;
            ChbTecnicos.Checked = false;
        }

        private void ChbFechas_CheckedChanged(object sender, EventArgs e)
        {
            if (ChbFechas.Checked)
            {
                OcultarGroup();
            }
            GbFechas.Visible = true;
            ChbAcabado.Checked = false;
            ChbComercial.Checked = false;
            ChbDesarrollo.Checked = false;
            ChbEntrega.Checked = false;
            ChbObserva.Checked = false;
            ChbTecnicos.Checked = false;

        }

        private void ChbTecnicos_CheckedChanged(object sender, EventArgs e)
        {
            if (ChbTecnicos.Checked)
            {
                OcultarGroup();
            }
            GbTecnicos.Visible = true;
            ChbAcabado.Checked = false;
            ChbComercial.Checked = false;
            ChbDesarrollo.Checked = false;
            ChbEntrega.Checked = false;
            ChbFechas.Checked = false;
            ChbObserva.Checked = false;

        }

        private void ChbObserva_CheckedChanged(object sender, EventArgs e)
        {
            if (ChbObserva.Checked)
            {
                OcultarGroup();
            }
            GbObservaciones.Visible = true;
            ChbAcabado.Checked = false;
            ChbComercial.Checked = false;
            ChbDesarrollo.Checked = false;
            ChbEntrega.Checked = false;
            ChbFechas.Checked = false;
            ChbTecnicos.Checked = false;
        }

        private void ChbAcabado_CheckedChanged(object sender, EventArgs e)
        {
            if (ChbAcabado.Checked)
            {
                OcultarGroup();
            }
            ChbObserva.Checked = false;
            ChbComercial.Checked = false;
            ChbDesarrollo.Checked = false;
            ChbEntrega.Checked = false;
            ChbFechas.Checked = false;
            ChbTecnicos.Checked = false;
            GbAcabado.Visible = true;
        }

        private void DtAlcanceProyecto_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            DtAlcanceProyecto.Columns["Servicio"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            DtAlcanceProyecto.Columns["Di"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            DtAlcanceProyecto.Columns["Di"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            DtAlcanceProyecto.Columns["FI"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            DtAlcanceProyecto.Columns["FI"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            DtAlcanceProyecto.Columns["FF"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            DtAlcanceProyecto.Columns["FF"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }



        void cargarChar()
        {
            try
            {

                CharServicios.Series[0].Points.Clear();
                int catFechas = 0, conSeries = 0;

                CharServicios.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
                CharServicios.Series[0].MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Diamond;
                string fechaIn = "", fechaFin = ""; DateTime fechaProce;
                for (int i = 0; i <= DtAlcanceProyecto.Rows.Count - 1; i++)
                {
                    string valorCelda = Convert.ToString(DtAlcanceProyecto[0, i].Value);
                    string valorCeldaNum = Convert.ToString(DtAlcanceProyecto[1, i].Value);


                    int diasTo;
                    int numero = 0;
                    bool esNUmerico = int.TryParse(valorCeldaNum, out numero);

                    if (esNUmerico)
                    {
                        diasTo = Convert.ToInt32(DtAlcanceProyecto[1, i].Value);
                        fechaProce = Convert.ToDateTime(DtAlcanceProyecto[2, i].Value);
                        fechaIn = String.Format("{0:d}", fechaProce);
                        fechaProce = Convert.ToDateTime(DtAlcanceProyecto[3, i].Value);
                        fechaFin = String.Format("{0:d}", fechaProce);
                    }
                    else
                    {
                        diasTo = 0;
                    }



                    if (diasTo == 0)
                    {
                    }
                    else
                    {
                        if (conSeries == 0 && valorCelda == "Total")
                        {
                            CharServicios.Series[0].Points.Add(0);
                            CharServicios.Series[0].ToolTip = "Fecha de Inicio de proyecto: " + fechaIn + "\n Fecha Final Proyecto: " + fechaFin;
                            CharServicios.Series[0].Points.AddXY(0, 0);
                            System.Windows.Forms.DataVisualization.Charting.DataPoint point = new System.Windows.Forms.DataVisualization.Charting.DataPoint(0, 0);
                            point.Name = "PuntoSerie" + conSeries;
                            point.ToolTip = valorCelda + ":\n Inicio:           " + fechaIn + "\n Fecha Final: " + fechaFin;
                            point.Label = Convert.ToString(valorCelda) + "(" + diasTo + ")";
                            CharServicios.Series[0].Points.Add(point);
                            conSeries += 1;
                            //catFechas += diasTo;
                        }
                        else
                        {
                            System.Windows.Forms.DataVisualization.Charting.DataPoint point0 = new System.Windows.Forms.DataVisualization.Charting.DataPoint(catFechas, catFechas + diasTo);
                            point0.Name = "PuntoSerie" + conSeries;
                            point0.ToolTip = valorCelda + ":\n Inicio:           " + fechaIn + "\n Fecha Final: " + fechaFin;
                            conSeries += 1;
                            CharServicios.Series[0].Points.Add(point0);
                            catFechas += diasTo;

                            System.Windows.Forms.DataVisualization.Charting.DataPoint point1 = new System.Windows.Forms.DataVisualization.Charting.DataPoint(catFechas, catFechas);
                            point1.Label = Convert.ToString(valorCelda) + "(" + diasTo + ")";
                            point1.Name = "PuntoSerie" + conSeries;
                            point1.ToolTip = valorCelda + ":\n Inicio:           " + fechaIn + "\n Fecha Final: " + fechaFin;
                            CharServicios.Series[0].Points.Add(point1);
                            conSeries += 1;
                        }

                    }

                }
            }
            catch (Exception)
            {
                //MessageBox.Show(k.ToString());
            }

        }




    }
}
