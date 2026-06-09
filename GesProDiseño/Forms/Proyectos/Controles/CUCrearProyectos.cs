using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using GesProDiseño.Forms.Clientes;
using GesProDiseño.Forms.Proyectos;
using GesProDiseño.Forms.Proyectos.Clases;
using GesProDiseño.Forms.Personal;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using GesProDiseño.Forms.Generales.Clases;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using GesProDiseño.Forms.Personal.Clases;
using GesProDiseño.Forms.Generales.Controles;
using GesProDiseño.Forms.ControlUser.Base_Dibujo.Clases;
using Excel = Microsoft.Office.Interop.Excel;
using DaoLibrary;
using EntidadesClass;

namespace GesProDiseño.Forms.Proyectos.Controles
{
    public partial class CUCrearProyectos : UserControl
    {
        #region variables
        int fecha, idUsuario, fila, Columna;
        string sentenciaSql;
        string tipoDato, borrarDatos;
        string rutaArchivoCopia, ubicacion;

        string[] correo = new string[28];
        string[] colorCorreo = new string[28];
        string codProy;
        string codProyecIn, richSeleccionado = "", ordenManual = "";
        CargarControlesGenerales cg = new CargarControlesGenerales();

        List<OtClase> otcorreo = new List<OtClase>();
        List<ProyectosClase> otProyectos = new List<ProyectosClase>();
        List<AlcanceProyectoClase> otAlcan = new List<AlcanceProyectoClase>();
        List<FechasProyectoClase> otFechas = new List<FechasProyectoClase>();
        List<SitioEntregaClase> otSitio = new List<SitioEntregaClase>();

        // Destinatarios del correo de divulgación
        private List<DestinatarioCorreo> _destinatarios = new List<DestinatarioCorreo>();
        private bool _limpiadoProgramatico = false;  // evita que limpiar borre _destinatarios

        #endregion

        #region constructores
        public CUCrearProyectos()
        {
            InitializeComponent();
            BtCliente.Enabled = true;
            BtAgregarCordinador.Visible = true;
            this.TbUsuariosCorreo.Parent = null;
            cg.cargar_combo_general(TxtDepto, "Id_Departamento", "Departamento", "Departamentos");
            TxtDepto.Text = "";
        }

        public CUCrearProyectos(string codigo)
        {
            consultaProyecto(codigo);
            InitializeComponent();
            this.TbUsuariosCorreo.Parent = null;
            cg.cargar_combo_general(TxtDepto, "Id_Departamento", "Departamento", "Departamentos");
            TxtDepto.Text = "";
        }
        #endregion

        #region  Propiedades Control

        #region Cliente
        public string CodCliente
        {
            get { return TxtCodigo.Text; }
            set { TxtCodigo.Text = value; }
        }

        public string ConsultaCodCliente
        {
            get
            {
                return LbCodigoProyecto.Text;
            }
            set { LbCodigoProyecto.Text = value; }

        }

        public string Cliente
        {
            get { return TxtRazonSocial.Text; }
            set { TxtRazonSocial.Text = value; }
        }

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

        public string TipoDato
        {
            get
            {
                return tipoDato;
            }
            set { tipoDato = value; }

        }

        #region COntacto
        public string IdContacto
        {
            get { return LbIdContacto.Text; }
            set { LbIdContacto.Text = value; }
        }

        public string NombreContacto
        {
            get { return TxtNombreContacto.Text; }
            set { TxtNombreContacto.Text = value; }
        }

        public string ApellidoContacto
        {
            get { return TxtApellidoContacto.Text; }
            set { TxtApellidoContacto.Text = value; }
        }

        public string EmailContacto
        {
            get { return TxtEmailContacto.Text; }
            set { TxtEmailContacto.Text = value; }
        }

        public string Cargo
        {
            get { return txtCargoContacto.Text; }
            set { txtCargoContacto.Text = value; }
        }

        public string TelefonoContacto
        {
            get { return TxtTelefonoContacto.Text; }
            set { TxtTelefonoContacto.Text = value; }
        }
        #endregion

        #region Tipo de Estructura
        public string IdTipoestructura
        {
            get { return LbIdTipoestructura.Text; }
            set { LbIdTipoestructura.Text = value; }
        }

        public string DescripcionTipoEstructura
        {
            get { return TxtTipoEstructura.Text; }
            set { TxtTipoEstructura.Text = value; }
        }

        public string SiglaTipoestructura
        {
            get { return TxtSiglaEstructura.Text; }
            set { TxtSiglaEstructura.Text = value; }
        }
        #endregion

        #region Coordinador
        public string CodCoordinador
        {
            get { return LbIdCoor.Text; }
            set { LbIdCoor.Text = value; }
        }

        public string NomCoordinador
        {
            get { return TxtCoordinador.Text; }
            set { TxtCoordinador.Text = value; }
        }
        #endregion

        #region Director
        public string CodCDirector
        {
            get { return LbDirector.Text; }
            set { LbDirector.Text = value; }
        }

        public string NomDirector
        {
            get { return TxtDirector.Text; }
            set { TxtDirector.Text = value; }
        }
        #endregion

        #region usuario

        public int DocumentoUsuario
        {
            get
            {
                return idUsuario;
            }
            set { idUsuario = value; }

        }
        #endregion

        #endregion

        #region  Fechas Proyecto
        List<string> cargarDataServicios()
        {

            List<string> serviciosCma = new List<string>();
            sentenciaSql = @"select Nombre From ServicioCma";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    serviciosCma.Add(dr.GetString(0));
                }
                ConexionClass.CerraConexion();
            }
            catch (Exception)
            {
                ConexionClass.CerraConexion();
            }


            return serviciosCma;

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
                        if (conSeries == 0)
                        {
                            CharServicios.Series[0].Points.Add(0);
                            CharServicios.Series[0].ToolTip = "Fecha de Inicio de proyecto: " + fechaIn + "\n Fecha Final Proyecto: " + fechaFin;
                            CharServicios.Series[0].Points.AddXY(0, diasTo);
                            System.Windows.Forms.DataVisualization.Charting.DataPoint point = new System.Windows.Forms.DataVisualization.Charting.DataPoint(diasTo, diasTo);
                            point.Name = "PuntoSerie" + conSeries;
                            point.ToolTip = valorCelda + ":\n Inicio:           " + fechaIn + "\n Fecha Final: " + fechaFin;
                            point.Label = Convert.ToString(valorCelda) + "(" + diasTo + ")";
                            CharServicios.Series[0].Points.Add(point);
                            conSeries += 1;
                            catFechas += diasTo;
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

        void fechasGrid()
        {
            int valorFila = fila;
            Columna = 0;
            string valorCelda = Convert.ToString(DtAlcanceProyecto[1, valorFila].Value);
            DateTime fecha1 = DateTime.Now, fecha2 = DateTime.Now;

            int ConDatos = 0;
            string fechaFin;

            for (int i = 0; i <= DtAlcanceProyecto.Rows.Count - 1; i++)
            {
                valorCelda = Convert.ToString(DtAlcanceProyecto[1, i].Value);
                if (!valorCelda.Equals(""))
                {
                    //fecha1 = Convert.ToDateTime(DtAlcanceProyecto[1, i].Value);

                    if (ConDatos == 0)
                    {
                        ConDatos += 1;
                        fecha1 = DtFechaInicial.Value;
                        fecha2 = fecha1.AddDays(Convert.ToInt32(valorCelda));
                        fechaFin = string.Format("{0:dd/MM/yyyy}", fecha1);
                        DtAlcanceProyecto[2, i].Value = fechaFin;
                        fecha1 = fecha2;
                        fechaFin = string.Format("{0:dd/MM/yyyy}", fecha2);
                        DtAlcanceProyecto[3, i].Value = fechaFin;

                    }
                    else
                    {
                        fecha2 = fecha1.AddDays(Convert.ToInt32(valorCelda));
                        fechaFin = string.Format("{0:dd/MM/yyyy}", fecha1);
                        DtAlcanceProyecto[2, i].Value = fechaFin;
                        fecha1 = fecha2;
                        fechaFin = string.Format("{0:dd/MM/yyyy}", fecha2);
                        DtAlcanceProyecto[3, i].Value = fechaFin;
                    }
                }
            }
        }

        public void sumar_fechas()
        {
            try
            {
                if (Columna != 1)
                {
                }
                else
                {
                    int valorFila = fila;
                    Columna = 0;
                    string valorCelda = Convert.ToString(DtAlcanceProyecto[1, valorFila].Value);
                    DateTime fecha1 = DateTime.Now, fecha2 = DateTime.Now;
                    int numero = 0;
                    bool esNUmerico = int.TryParse(valorCelda, out numero);


                    if (esNUmerico)
                    {
                        fechasGrid();
                    }
                    else
                    {
                        DtAlcanceProyecto[1, valorFila].Value = "";
                        DtAlcanceProyecto[2, valorFila].Value = "";
                        DtAlcanceProyecto[3, valorFila].Value = "";
                        fechasGrid();

                    }



                }

            }
            catch (Exception o)
            {

            }

            int suma = 0;

            foreach (DataGridViewRow row in DtAlcanceProyecto.Rows)
            {
                string valorCelda = Convert.ToString(row.Cells[1].Value);
                int numero = 0;
                bool esNUmerico = int.TryParse(valorCelda, out numero);


                if (esNUmerico == true)
                {
                    suma += Convert.ToInt32(row.Cells[1].Value);
                }
                LbDiasTotales.Text = suma + "";
                TxtCantTotal.Text = suma + "";
                DateTime fecha = DtFechaInicial.Value;
                DtFechaFinal.Value = fecha.AddDays(suma);
            }


        }

        public void agregarFilasData()
        {
            List<string> listaServicios = new List<string>();
            listaServicios = cargarDataServicios();
            int filaRow = 0;
            foreach (var row in listaServicios)
            {
                DtAlcanceProyecto.Rows.Add(1);
                DtAlcanceProyecto[0, filaRow].Value = row;
                filaRow += 1;
            }
            DtAlcanceProyecto.AllowUserToAddRows = false;
            DtAlcanceProyecto.Visible = true;

        }

        void borrarFilasdata()
        {
            borrarDatos = "SI";
            foreach (DataGridViewRow row in DtAlcanceProyecto.Rows)
            {

                row.Cells[1].Value = "";
                row.Cells[2].Value = "";
                row.Cells[3].Value = "";
            }

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {

                row.Cells[0].Value = "";
                row.Cells[1].Value = "";
                row.Cells[2].Value = "";
            }


            borrarDatos = "";
        }



        #endregion

        #region Eventos Fechas
        private void DtFechaFinal_ValueChanged(object sender, EventArgs e)
        {
            TimeSpan ts = DtFechaFinal.Value - DtFechaInicial.Value;
            fecha = ts.Days;
            TxtCantTotal.Text = fecha + "";


        }

        private void DtFechaInicial_ValueChanged(object sender, EventArgs e)
        {
            sumar_fechas();
            cargarChar();
            DtFechaFinal.Value = DtFechaInicial.Value;
            TimeSpan ts = DtFechaFinal.Value - DtFechaInicial.Value;
            fecha = ts.Days;
            TxtCantTotal.Text = fecha + "";


        }




        #endregion

        #region divulgacion

        #endregion

        #region Evento botones RichTextbox

        public void ajustarTexto(RichTextBox rt, string Tipo)
        {
            switch (Tipo)
            {
                case "Izquierda":
                    rt.SelectionAlignment = HorizontalAlignment.Left;
                    break;
                case "Derecha":
                    rt.SelectionAlignment = HorizontalAlignment.Right;
                    break;
                case "Centro":
                    rt.SelectionAlignment = HorizontalAlignment.Center;
                    break;
                case "Tamaño":

                    break;
                case "Viñeta":
                    if (rt.SelectionBullet == true)
                        rt.SelectionBullet = false;
                    else
                        rt.SelectionBullet = true;
                    break;
            }

        }

        private void TsAlienarIzquierda_Click(object sender, EventArgs e)
        {


            if (richSeleccionado.Equals("RichAcabado"))
            {
                ajustarTexto(RiTxtAcabado, "Izquierda");
            }
            if (richSeleccionado.Equals("RichObserva"))
            {
                ajustarTexto(RitxtObservaciones, "Izquierda");
            }

        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            if (richSeleccionado.Equals("RichAcabado"))
            {
                ajustarTexto(RiTxtAcabado, "Centro");
            }
            if (richSeleccionado.Equals("RichObserva"))
            {
                ajustarTexto(RitxtObservaciones, "Centro");
            }
        }

        private void TsBtAlinearDerecha_Click(object sender, EventArgs e)
        {
            if (richSeleccionado.Equals("RichAcabado"))
            {
                ajustarTexto(RiTxtAcabado, "Derecha");
            }
            if (richSeleccionado.Equals("RichObserva"))
            {
                ajustarTexto(RitxtObservaciones, "Derecha");
            }
        }

        private void TsBtTipoLetra_Click(object sender, EventArgs e)
        {

            FontDialog fd = new FontDialog();


            if (fd.ShowDialog() == DialogResult.OK)
            {
                if (richSeleccionado.Equals("RichAcabado"))
                {
                    RiTxtAcabado.SelectionFont = fd.Font;
                }
                if (richSeleccionado.Equals("RichObserva"))
                {
                    RitxtObservaciones.SelectionFont = fd.Font;
                }
            }

        }

        private void TsCambiarColortexto_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();

            if (cd.ShowDialog() == DialogResult.OK)
            {
                if (richSeleccionado.Equals("RichAcabado"))
                {
                    RiTxtAcabado.SelectionColor = cd.Color;
                }
                if (richSeleccionado.Equals("RichObserva"))
                {
                    RitxtObservaciones.SelectionColor = cd.Color;
                }
            }

        }

        private void TsBullet_Click(object sender, EventArgs e)
        {
            if (richSeleccionado.Equals("RichAcabado"))
            {
                ajustarTexto(RiTxtAcabado, "Viñeta");
            }
            if (richSeleccionado.Equals("RichObserva"))
            {
                ajustarTexto(RitxtObservaciones, "Viñeta");
            }
        }

        private void RiTxtAcabado_MouseClick(object sender, MouseEventArgs e)
        {
            richSeleccionado = "RichAcabado";
        }

        private void RitxtObservaciones_MouseClick(object sender, MouseEventArgs e)
        {
            richSeleccionado = "RichObserva";
        }

        public string leerRich(RichTextBox RTB)
        {
            string datos = "";
            int contador = 0;
            foreach (var cv in RTB.Lines)
            {
                if (contador == 0)
                {
                    datos = cv.ToString();
                    contador += 1;
                }
                else
                {
                    datos += "<br>" + cv.ToString();
                }
            }

            return datos;
        }

        #endregion

        #region eventoBotones


        #region Crear Actualizar
        private void TsBtCrear_Click(object sender, EventArgs e)
        {
            if (ValidarControles() > 0)
            {
                MessageBox.Show("Los campos requeridos estan incompletos, debe diligenciar toda la información", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                if (MessageBox.Show("¿Desea crear un nuevo proyecto?", "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == System.Windows.Forms.DialogResult.Yes)
                {
                    CargarControlesGenerales cg = new CargarControlesGenerales();
                    RegistroMovimientos rm = new RegistroMovimientos();
                    AlcanceProyectoClase ap = new AlcanceProyectoClase();
                    string correoenviado = "";
                    int idFec = 0, idAlcance = 0, idSitio = 0, idAcOt, idcorreo = 0;
                    if (tipoDato.Equals("Adicionar"))
                    {
                        SentenciasSqlProyectosClase sq = new SentenciasSqlProyectosClase();

                        DateTime year = DateTime.Now;
                        string actualYear = year.ToString("yy");
                        //idFec = sq.InsertarFechaProyecto(DtFechaInicial.Value, DtFechaFinal.Value, DtFecIniDise.Value, DtFecFinDise.Value, DtFecInFabri.Value, DtFecFinFabri.Value, DtFecInDes.Value, DtFecFinDes.Value);
                        //string otro = "";
                        //if (TxtIndiqueCual.Text == "")
                        //{
                        //    otro = "N/A";
                        //}
                        //else
                        //{
                        //    otro = TxtIndiqueCual.Text;
                        //}
                        //idAlcance = sq.InsertarAlcance(ChbDiseño.Checked, ChbPlanos.Checked, ChbFabricacion.Checked, ChbCnc.Checked, ChbTransporte.Checked, ChbMontaje.Checked, ChbObrasCiviles.Checked, ChbObrasElectricas.Checked, otro);
                        idSitio = sq.InsertarSitioEntrega(CbPais.Text, ObtenerDepartamentoParaGuardar(), ObtenerCiudadParaGuardar(), TxtAcceso.Text, TxtDireccion.Text);
                        idAcOt = sq.onteberidOt() + 1;
                        codProy = actualYear + "-" + TxtSigla.Text + "-" + ConvOt(Convert.ToInt32(LbOt.Text)) + "-" + sq.ConsultaConsProyecto(Convert.ToInt32(LbOt.Text)) + "-" + TxtSiglaEstructura.Text;
                        codProyecIn = actualYear + "-" + TxtSigla.Text + "-" + LbOt.Text + "-" + "1" + "-" + TxtSiglaEstructura.Text;
                        if (CbDivulgacion.Text == "Si")
                        {
                            cargarCorreo();
                            EnvioCorreo mail = new EnvioCorreo();
                            correoenviado = mail.ENVIAR_CORREO_ADICION_PROYECTO(correo, codProyecIn, "correo");
                            correHtml ch = new correHtml();
                            ch.CorreoHtml = correoenviado;
                            idcorreo = ch.insertarCorreoHtlm(ch);

                        }
                        else
                        {
                            idcorreo = 13;
                        }
                        int idProyecyoIngresado = sq.InsertarProyecto(Convert.ToInt32(LbOt.Text), TxtDescriProyecto.Text, Convert.ToInt32(LbIdContacto.Text), idAlcance, Convert.ToInt32(TxtCantidad.Text), Convert.ToInt32(LbIdTipoestructura.Text), Convert.ToInt32(idSitio), RiTxtAcabado.Rtf, RitxtObservaciones.Rtf, Convert.ToDouble(TxtPeso.Text), Cbestado.Text, sq.ConsultaConsProyecto(Convert.ToInt32(LbOt.Text)), codProy, Convert.ToInt32(LbIdCoor.Text), TxtMotivo.Text, idUsuario, idcorreo);


                        ap.Id_AlcancePro = idProyecyoIngresado;
                        ap.Servicio = "Total";
                        ap.Fecha_Inc = DtFechaInicial.Value;
                        ap.Fecha_Fin = DtFechaFinal.Value;
                        ap.Dias = Convert.ToInt32(TxtCantTotal.Text);
                        sq.InsertarAlcancePro(ap);
                        foreach (DataGridViewRow row in DtAlcanceProyecto.Rows)
                        {
                            if (Convert.ToString(row.Cells[1].Value) != "")
                            {
                                ap.Servicio = Convert.ToString(row.Cells[0].Value);
                                ap.Fecha_Inc = ParseFecha(row.Cells[2].Value);
                                ap.Fecha_Fin = ParseFecha(row.Cells[3].Value);
                                ap.Dias = Convert.ToInt32(row.Cells[1].Value);
                                sq.InsertarAlcancePro(ap);
                            }

                        }

                        rm.Id = idUsuario;
                        rm.CodigoRegistro = codProy;
                        rm.TablaAfectada = "Proyectos, Fechas_proyecto, Orden_Trabajo, Alcance, SitioEntrega";
                        rm.Fecha = DateTime.Now;
                        rm.TipoMovimiento = "Adicionar un Proyecto";
                        rm.Equipo = Environment.MachineName.ToString();
                        cg.registroMovimientosGespro(rm);
                        limpiarControlesCrearProyecto();

                    }
                    if (tipoDato.Equals("Crear"))
                    {

                        SentenciasSqlProyectosClase sq = new SentenciasSqlProyectosClase();

                        DateTime year = DateTime.Now;
                        string actualYear = year.ToString("yy");
                        //idFec = sq.InsertarFechaProyecto(DtFechaInicial.Value, DtFechaFinal.Value, DtFecIniDise.Value, DtFecFinDise.Value, DtFecInFabri.Value, DtFecFinFabri.Value, DtFecInDes.Value, DtFecFinDes.Value);
                        //string otro = "";
                        //if (TxtIndiqueCual.Text == "")
                        //{
                        //    otro = "N/A";
                        //}
                        //else
                        //{
                        //    otro = TxtIndiqueCual.Text;
                        //}
                        //idAlcance = sq.InsertarAlcance(ChbDiseño.Checked, ChbPlanos.Checked, ChbFabricacion.Checked, ChbCnc.Checked, ChbTransporte.Checked, ChbMontaje.Checked, ChbObrasCiviles.Checked, ChbObrasElectricas.Checked, otro);
                        idSitio = sq.InsertarSitioEntrega(CbPais.Text, ObtenerDepartamentoParaGuardar(), ObtenerCiudadParaGuardar(), TxtAcceso.Text, TxtDireccion.Text);
                        idAcOt = sq.onteberidOt() + 1;
                        codProy = actualYear + "-" + TxtSigla.Text + "-" + ConvOt(idAcOt) + "-" + sq.ConsultaConsProyecto(idAcOt) + "-" + TxtSiglaEstructura.Text;
                        sq.InsertarOrdenTrabajo(idAcOt, idFec, Convert.ToInt32(TxtCodigo.Text), TxtCotizacion.Text, TxtNoContrato.Text, Convert.ToInt32(LbDirector.Text));
                        int codProAc = sq.ConsultaConsProyecto(idAcOt);
                        if (CbDivulgacion.Text == "Si")
                        {
                            cargarCorreo();
                            EnvioCorreo mail = new EnvioCorreo();
                            correoenviado = mail.ENVIAR_CORREo(correo, "correo");
                            correHtml ch = new correHtml();
                            ch.CorreoHtml = correoenviado;
                            idcorreo = ch.insertarCorreoHtlm(ch);

                        }
                        else
                        {
                            idcorreo = 13;
                        }
                        int codProyecto = sq.InsertarProyecto(idAcOt, TxtDescriProyecto.Text, Convert.ToInt32(LbIdContacto.Text), idAlcance, Convert.ToInt32(TxtCantidad.Text), Convert.ToInt32(LbIdTipoestructura.Text), Convert.ToInt32(idSitio), RiTxtAcabado.Rtf, RitxtObservaciones.Rtf, Convert.ToDouble(TxtPeso.Text), Cbestado.Text, sq.ConsultaConsProyecto(idAcOt), codProy, Convert.ToInt32(LbIdCoor.Text), TxtMotivo.Text, idUsuario, idcorreo);

                        ap.Id_Proyecto = codProyecto;
                        ap.Servicio = "Total";
                        ap.Fecha_Inc = DtFechaInicial.Value;
                        ap.Fecha_Fin = DtFechaFinal.Value;
                        ap.Dias = Convert.ToInt32(TxtCantTotal.Text);
                        sq.InsertarAlcancePro(ap);

                        foreach (DataGridViewRow row in DtAlcanceProyecto.Rows)
                        {
                            if (Convert.ToString(row.Cells[1].Value) != "")
                            {
                                ap.Servicio = Convert.ToString(row.Cells[0].Value);

                                ap.Fecha_Inc = ParseFecha(row.Cells[2].Value);
                                ap.Fecha_Fin = ParseFecha(row.Cells[3].Value);
                                ap.Dias = Convert.ToInt32(row.Cells[1].Value);
                                sq.InsertarAlcancePro(ap);
                            }

                        }

                        if (ChbAdjuntosSi.Checked == true)
                        {
                            GuardarArchivosEnDirectorio();
                        }

                        //Validando si se crea Ot en Gespro Antiguo
                        string crearOtGesproAntiguo = ConfigurationManager.AppSettings["OTGESPRO1"].ToString();
                        if (!String.IsNullOrEmpty(crearOtGesproAntiguo) && crearOtGesproAntiguo == "1")
                        {

                            SentenciasSqlProyectosClase sqlObj = new SentenciasSqlProyectosClase();
                            DataProyectoGespro dataOt = new DataProyectoGespro
                            {
                                OT = idAcOt.ToString(),
                                CLIENTES = TxtRazonSocial.Text,
                                COD_PROYECTO = codProy,
                                DESCRIPCION = TxtDescriProyecto.Text,
                                FECH_INICIO = DtFechaInicial.Value.ToString("dd/MM/yyyy"),
                                DIRECCIONCLIENTE = TxtAcceso.Text,
                                PAISCLIENTE = CbPais.Text,
                                CONTACTOCLIENTE = TxtNombreContacto.Text + " " + TxtApellidoContacto.Text,
                                TELCLIENTE = TxtTelefonoContacto.Text,
                                CANTIDAD = TxtCantidad.Text,
                                DESTINOPROYECTO = TxtMunicipio.Text
                            };
                            sqlObj.CrearOtGesproUno(dataOt);
                        }

                        rm.Id = idUsuario;
                        rm.CodigoRegistro = codProy;
                        rm.TablaAfectada = "Proyectos, Fechas_proyecto, Orden_Trabajo, Alcance, SitioEntrega";
                        rm.Fecha = DateTime.Now;
                        rm.TipoMovimiento = "Crear un Proyecto";
                        rm.Equipo = Environment.MachineName.ToString();
                        cg.registroMovimientosGespro(rm);
                        limpiarControlesCrearProyecto();
                    }

                    if (tipoDato.Equals("OrdenAntigua"))
                    {
                        SentenciasSqlProyectosClase sq = new SentenciasSqlProyectosClase();


                        if (LbCodigoProyecto.Text == "")
                        {
                            MessageBox.Show("Debe ingresar una orden de trabajo", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            if (sq.VerificarOt(Convert.ToInt32(LbCodigoProyecto.Text)) > 0)
                            {
                                MessageBox.Show("La orden Ingresada ya fue asiganada a un proyecto, debe cambaiarla para ingresar los datos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                TbCrearProyecto.SelectedTab = TbDatosGenerales;
                                LbCodigoProyecto.Focus();
                            }

                            DateTime year = DateTime.Now;
                            string actualYear = year.ToString("yy");
                            //idFec = sq.InsertarFechaProyecto(DtFechaInicial.Value, DtFechaFinal.Value, DtFecIniDise.Value, DtFecFinDise.Value, DtFecInFabri.Value, DtFecFinFabri.Value, DtFecInDes.Value, DtFecFinDes.Value);
                            //string otro = "";
                            //if (TxtIndiqueCual.Text == "")
                            //{
                            //    otro = "N/A";
                            //}
                            //else
                            //{
                            //    otro = TxtIndiqueCual.Text;
                            //}
                            //idAlcance = sq.InsertarAlcance(ChbDiseño.Checked, ChbPlanos.Checked, ChbFabricacion.Checked, ChbCnc.Checked, ChbTransporte.Checked, ChbMontaje.Checked, ChbObrasCiviles.Checked, ChbObrasElectricas.Checked, otro);
                            idSitio = sq.InsertarSitioEntrega(CbPais.Text, ObtenerDepartamentoParaGuardar(), ObtenerCiudadParaGuardar(), TxtAcceso.Text, TxtDireccion.Text);
                            idAcOt = sq.onteberidOt() + 1;
                            codProy = actualYear + "-" + TxtSigla.Text + "-" + ConvOt(idAcOt) + "-" + sq.ConsultaConsProyecto(idAcOt) + "-" + TxtSiglaEstructura.Text;
                            sq.InsertarOrdenTrabajo(idAcOt, idFec, Convert.ToInt32(TxtCodigo.Text), TxtCotizacion.Text, TxtNoContrato.Text, Convert.ToInt32(LbDirector.Text));
                            int codProAc = sq.ConsultaConsProyecto(idAcOt);
                            if (CbDivulgacion.Text == "Si")
                            {
                                cargarCorreo();
                                EnvioCorreo mail = new EnvioCorreo();
                                correoenviado = mail.ENVIAR_CORREo(correo, "correo");
                                correHtml ch = new correHtml();
                                ch.CorreoHtml = correoenviado;
                                idcorreo = ch.insertarCorreoHtlm(ch);

                            }
                            else
                            {
                                idcorreo = 13;
                            }
                            int codProyecto = sq.InsertarProyecto(idAcOt, TxtDescriProyecto.Text, Convert.ToInt32(LbIdContacto.Text), idAlcance, Convert.ToInt32(TxtCantidad.Text), Convert.ToInt32(LbIdTipoestructura.Text), Convert.ToInt32(idSitio), RiTxtAcabado.Rtf, RitxtObservaciones.Rtf, Convert.ToDouble(TxtPeso.Text), Cbestado.Text, sq.ConsultaConsProyecto(idAcOt), codProy, Convert.ToInt32(LbIdCoor.Text), TxtMotivo.Text, idUsuario, idcorreo);

                            ap.Id_AlcancePro = codProyecto;
                            ap.Servicio = "Total";
                            ap.Fecha_Inc = DtFechaInicial.Value;
                            ap.Fecha_Fin = DtFechaFinal.Value;
                            ap.Dias = Convert.ToInt32(TxtCantTotal.Text);
                            sq.InsertarAlcancePro(ap);

                            foreach (DataGridViewRow row in DtAlcanceProyecto.Rows)
                            {
                                if (Convert.ToString(row.Cells[1].Value) != "")
                                {
                                    ap.Servicio = Convert.ToString(row.Cells[0].Value);
                                    ap.Fecha_Inc = ParseFecha(row.Cells[2].Value);
                                    ap.Fecha_Fin = ParseFecha(row.Cells[3].Value);
                                    ap.Dias = Convert.ToInt32(row.Cells[1].Value);
                                    sq.InsertarAlcancePro(ap);
                                }

                            }
                            if (ChbAdjuntosSi.Checked == true)
                            {
                                GuardarArchivosEnDirectorio();
                            }

                            rm.Id = idUsuario;
                            rm.CodigoRegistro = codProy;
                            rm.TablaAfectada = "Proyectos, Fechas_proyecto, Orden_Trabajo, Alcance, SitioEntrega";
                            rm.Fecha = DateTime.Now;
                            rm.TipoMovimiento = "Crear un Proyecto Con orden trabajo Antigua";
                            rm.Equipo = Environment.MachineName.ToString();
                            cg.registroMovimientosGespro(rm);
                            limpiarControlesCrearProyecto();

                        }
                    }
                }

            }
        }

        private void TsBtActualizar_Click(object sender, EventArgs e)
        {
            if (ValidarControles() > 0)
            {
                MessageBox.Show("Los campos requeridos estan incompletos, debe diligenciar toda la información", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                if (MessageBox.Show("¿Desea actualizar el proyecto?", "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == System.Windows.Forms.DialogResult.Yes)
                {
                    tipoDato = "Actualizar";
                    CargarControlesGenerales cg = new CargarControlesGenerales();
                    RegistroMovimientos rm = new RegistroMovimientos();
                    SentenciasSqlProyectosClase sq = new SentenciasSqlProyectosClase();
                    ProyectosClase pc = new ProyectosClase();
                    AlcanceProyectoClase ap = new AlcanceProyectoClase();
                    string correoenviado = "";
                    int idAcOt;
                    DateTime año = DateTime.Now;
                    string añocurso = año.ToString("yy");
                    ap.Id_Proyecto = Convert.ToInt32(LbIdProyecto.Text);
                    sq.EliminarAlcance(ap);
                    ap.Servicio = "Total";
                    ap.Fecha_Inc = DtFechaInicial.Value;
                    ap.Fecha_Fin = DtFechaFinal.Value;
                    ap.Dias = Convert.ToInt32(TxtCantTotal.Text);
                    sq.InsertarAlcancePro(ap);
                    foreach (DataGridViewRow row in DtAlcanceProyecto.Rows)
                    {
                        if (Convert.ToString(row.Cells[1].Value) != "")
                        {
                            ap.Servicio = Convert.ToString(row.Cells[0].Value);
                            ap.Fecha_Inc = ParseFecha(row.Cells[2].Value);
                            ap.Fecha_Fin = ParseFecha(row.Cells[3].Value);
                            ap.Dias = Convert.ToInt32(row.Cells[1].Value);
                            sq.InsertarAlcancePro(ap);
                        }

                    }
                    sq.ActualizarSitioEntrega(Convert.ToInt32(LbIdSitio.Text), CbPais.Text, ObtenerDepartamentoParaGuardar(), ObtenerCiudadParaGuardar(), TxtAcceso.Text, TxtDireccion.Text);
                    idAcOt = sq.onteberidOt() + 1;
                    codProy = añocurso + "-" + TxtSigla.Text + "-" + LbOt.Text + "-" + LbIdProyectoConsecutivo.Text + "-" + TxtSiglaEstructura.Text;
                    sq.ActualizarOrdenTrabajo(Convert.ToInt32(LbOt.Text), 0, Convert.ToInt32(TxtCodigo.Text), TxtCotizacion.Text, TxtNoContrato.Text, Convert.ToInt32(LbDirector.Text));
                    sq.ActualizarProyecto(Convert.ToInt32(LbIdProyecto.Text), Convert.ToInt32(LbOt.Text), TxtDescriProyecto.Text, Convert.ToInt32(LbIdContacto.Text), Convert.ToInt32(LbIdAlcance.Text), Convert.ToInt32(TxtCantidad.Text), Convert.ToInt32(LbIdTipoestructura.Text), Convert.ToInt32(LbIdSitio.Text), RiTxtAcabado.Rtf, RitxtObservaciones.Rtf, Convert.ToDouble(TxtPeso.Text), Cbestado.Text, Convert.ToInt32(LbIdProyectoConsecutivo.Text), codProy, Convert.ToInt32(LbIdCoor.Text), TxtMotivo.Text);
                    if (CbDivulgacion.Text == "Si")
                    {
                        cargarCorreo();
                        EnvioCorreo mail = new EnvioCorreo();
                        correoenviado = mail.ENVIAR_CORREO_MODIFICACION_PROYECTO(correo, colorCorreo, LbCodigoProyecto.Text, "correo");
                        correHtml ch = new correHtml();
                        ch.Id_Proyecto = Convert.ToInt32(LbIdProyecto.Text);
                        ch.CorreoHtml = correoenviado;
                        ch.insertarCorreoHtlm(ch);
                        limpiarControlesCrearProyecto();

                    }
                    if (ChbAdjuntosSi.Checked == true)
                    {
                        GuardarArchivosEnDirectorio();
                    }

                    rm.Id = idUsuario;
                    rm.CodigoRegistro = codProy;
                    rm.TablaAfectada = "Proyectos, Fechas_proyecto, Orden_Trabajo, Alcance, SitioEntrega";
                    rm.Fecha = DateTime.Now;
                    rm.TipoMovimiento = "Actualizar datos de un Proyecto";
                    rm.Equipo = Environment.MachineName.ToString();
                    cg.registroMovimientosGespro(rm);
                }

            }
        }
        #endregion


        #region Agregar Coordinador y Archivo Cliente, Contacto, Tipoestructura, Check Campos Correo, Sorted Datagrid, proyecto Ot, eventos botones servicios

        private void BtAgregarCordinador_Click(object sender, EventArgs e)
        {
            FrmConsultaCoordinadores cc = new FrmConsultaCoordinadores("Coordinador");
            cc.Show(this);
        }

        private void BtAgregarDirector_Click(object sender, EventArgs e)
        {
            FrmConsultaCoordinadores cc = new FrmConsultaCoordinadores("Director");
            cc.Show(this);
        }

        private void TsBtArchiVoProyectos_Click(object sender, EventArgs e)
        {
            FrmConsultaProyectos fcp = new FrmConsultaProyectos("Actualizar");
            fcp.Show(this);
            LbCodigoProyecto.Visible = false;
            limpiarControlesCrearProyecto();
            TxtCantTotal.Text = "0";

        }

        private void BtCliente_Click(object sender, EventArgs e)
        {
            TxtDepto.Text = "";
            FrmConsultaCliente fr = new FrmConsultaCliente("Proyecto");
            fr.Show(this);
        }

        private void BtContacto_Click_1(object sender, EventArgs e)
        {
            if (TxtRazonSocial.Text == "")
            {
                MessageBox.Show("Debe seleccionar un cliente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                FrmConsultaContactos con = new FrmConsultaContactos(Convert.ToInt32(TxtCodigo.Text));
                con.Show(this);
            }
        }

        private void BtCrearContacto_Click(object sender, EventArgs e)
        {
            if (TxtRazonSocial.Text == "")
            {
                MessageBox.Show("Debe seleccionar un cliente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string nombreCliente = TxtRazonSocial.Text;
            int codCliente = Convert.ToInt32(TxtCodigo.Text);

            using (var frm = new FrmCrearContactoProyecto(codCliente, nombreCliente))
            {
                if (frm.ShowDialog(this.FindForm()) == DialogResult.OK)
                {
                    // Llenar automáticamente los campos de contacto
                    LbIdContacto.Text          = frm.ContactoId;
                    TxtNombreContacto.Text     = frm.ContactoNombre;
                    TxtApellidoContacto.Text   = frm.ContactoApellido;
                    txtCargoContacto.Text      = frm.ContactoCargo;
                    TxtTelefonoContacto.Text   = frm.ContactoTelefono;
                    TxtEmailContacto.Text      = frm.ContactoEmail;
                }
            }
        }

        private void BtAgregarTipoestructura_Click(object sender, EventArgs e)
        {
            FrmConsultarTipoEstructura te = new FrmConsultarTipoEstructura();
            te.Show(this);
            TsBtCrear.Enabled = true;
        }

        private void BtSeleccionar_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in DtCorreoCma.Rows)
            {
                bool dato = Convert.ToBoolean(row.Cells["ColumnCorreo"].Value);
                if (dato == true)
                {
                    row.Cells["ColumnCorreo"].Value = false;
                }
                else
                {
                    row.Cells["ColumnCorreo"].Value = true;
                }


            }
        }

        private void DtCorreoCma_Sorted(object sender, EventArgs e)
        {
            //validarcorreos();
        }

        private void BtCRearproyectoOt_Click(object sender, EventArgs e)
        {
            limpiarControlesCrearProyecto();
            LbCodigoProyecto.Visible = true;
            LbCodigoProyecto.BackColor = Color.Azure;
            LbCodigoProyecto.ReadOnly = false;
            ordenManual = "SI";
            TsBtActualizar.Enabled = false;
            TsCambioProyecto.Enabled = false;
            tipoDato = "OrdenAntigua";

        }

        private void DtAlcanceProyecto_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            fila = this.DtAlcanceProyecto.CurrentRow.Index;
            Columna = e.ColumnIndex;
        }


        private void CUCrearProyectos_VisibleChanged(object sender, EventArgs e)
        {
            limpiarControlesCrearProyecto();
        }

        private void Bt3D_Click(object sender, EventArgs e)
        {
            if (CharServicios.ChartAreas[0].Area3DStyle.Enable3D == true)
            {
                CharServicios.ChartAreas[0].Area3DStyle.Enable3D = false;
            }
            else
            {
                CharServicios.ChartAreas[0].Area3DStyle.Enable3D = true;
                cargarChar();
            }
        }

        private void BtAgregarServicios_Click(object sender, EventArgs e)
        {
            DtAlcanceProyecto.Visible = true;
            CharServicios.Visible = true;
        }

        private void BtGrafico_Click(object sender, EventArgs e)
        {
            if (CharServicios.Visible == true)
            {
                CharServicios.Series[0].Points.Clear();
                CharServicios.Visible = false;
            }
            else
            {
                CharServicios.Visible = true;
            }
            this.CharServicios.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        }

        #endregion

        #region combo
        private void Cbestado_SelectedIndexChanged(object sender, EventArgs e)
        {
            TxtMotivo.Clear();
            if (Cbestado.Text == "Activo")
            {
                TxtMotivo.Text = "Inicio de Proyecto";
            }

            if (Cbestado.Text == "Terminado")
            {
                TxtMotivo.Text = "Terminación de Proyecto";
            }
        }

        private void CbDivulgacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool activo = CbDivulgacion.Text == "Si";
            BtGestionarDestinatarios.Visible  = activo;
            LblResumenDestinatarios.Visible   = activo;
            if (!activo && !_limpiadoProgramatico)
            {
                // Solo limpiar destinatarios cuando el usuario cambia el combo manualmente
                _destinatarios.Clear();
                ActualizarResumenDestinatarios();
            }
        }

        private void BtGestionarDestinatarios_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmDestinatariosCorreo(_destinatarios))
            {
                frm.ShowDialog(this.FindForm());
                if (frm.DialogResult == DialogResult.OK)
                {
                    _destinatarios = frm.Destinatarios;
                    ActualizarResumenDestinatarios();
                }
            }
        }

        private void ActualizarResumenDestinatarios()
        {
            int n = _destinatarios.Count;
            if (n == 0)
            {
                LblResumenDestinatarios.Text = "Sin destinatarios asignados";
            }
            else
            {
                string lista = string.Join("; ", _destinatarios.Take(3).Select(d => d.Correo));
                if (n > 3) lista += $" (+{n - 3} más)";
                LblResumenDestinatarios.Text = $"{n} dest.: {lista}";
            }
        }

        private void TxtDepto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (TxtDepto.Text == "")
            {
                TxtMunicipio.DataSource = null;
            }
            string valor = Convert.ToString(TxtDepto.SelectedValue);
            if (!valor.Equals("System.Data.DataRowView"))
            {
                cg.cargar_combo_general_ConParametro(TxtMunicipio, "Id_Municipio", "Municipio", "Municipios", "id_departamento", Convert.ToInt32(TxtDepto.SelectedValue));
            }
        }

        private void CbPais_TextChanged(object sender, EventArgs e)
        {
            bool esColombia = EsColombia();

            // Mostrar/ocultar combos de Depto y Municipio
            TxtDepto.Visible = esColombia;
            TxtMunicipio.Visible = esColombia;
            label31.Visible = esColombia; // label "Depto:"
            label30.Visible = esColombia; // label "Municipio:"

            // Mostrar/ocultar campo descripción ubicación
            TxtDescripcionUbicacion.Visible = !esColombia;
            lblDescripcionUbicacion.Visible = !esColombia;
        }

        private static readonly System.Globalization.CultureInfo _culturaES =
            new System.Globalization.CultureInfo("es-CO");

        private static DateTime ParseFecha(object valor)
        {
            if (valor == null) return DateTime.Now;
            string texto = valor.ToString().Trim();
            if (string.IsNullOrEmpty(texto)) return DateTime.Now;

            // Intentar primero con cultura colombiana dd/MM/yyyy
            if (DateTime.TryParseExact(texto,
                new[] { "dd/MM/yyyy", "d/M/yyyy", "MM/dd/yyyy", "yyyy-MM-dd" },
                _culturaES,
                System.Globalization.DateTimeStyles.None,
                out DateTime resultado))
                return resultado;

            // Fallback: parse genérico
            return DateTime.Parse(texto, _culturaES);
        }

        private bool EsColombia()
        {
            string pais = CbPais.Text.Trim().ToUpper();
            return pais == "" || pais == "COLOMBIA";
        }

        private string ObtenerDepartamentoParaGuardar()
        {
            if (EsColombia())
                return TxtDepto.Text;
            else
                return TxtDescripcionUbicacion.Text.Trim();
        }

        private string ObtenerCiudadParaGuardar()
        {
            if (EsColombia())
                return TxtMunicipio.Text;
            else
                return "";
        }

        #endregion

        private void TsCambioProyecto_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            if (ValidarControles() > 0)
            {
                MessageBox.Show("Los campos requeridos estan incompletos, debe diligenciar toda la información", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                if (MessageBox.Show("¿Desea Actualizar el proyecto?, esta opción creara un registro de seguimiento en el sistema", "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == System.Windows.Forms.DialogResult.Yes)
                {
                    if (TxtMotivo.Text == "")
                    {
                        MessageBox.Show("Debe ingresar el motivo para la modificación", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        TbCrearProyecto.SelectedTab = TbDatosGenerales;
                        errorProvider1.SetError(TxtMotivo, "Debe Ingresar el motivo de la modificación");
                    }
                    else
                    {
                        CrearActualizacionProyecto();
                    }
                }

            }
        }

        private void TsVisualizarCorreo_Click(object sender, EventArgs e)
        {
            string correoPre = "", tipo = "Prueba";
            EnvioCorreo mail = new EnvioCorreo();

            switch (tipoDato)
            {
                case "Adicionar":
                    tipo = "Adición a proyecto";
                    cargarCorreo();
                    correoPre = mail.ENVIAR_CORREO_ADICION_PROYECTO(correo, LbCodigoProyecto.Text, "");
                    break;
                case "Crear":
                    tipo = "Creación de nuevo Proyecto";
                    cargarCorreo();
                    correoPre = mail.ENVIAR_CORREo(correo, "");
                    break;
                case "OrdenAntigua":
                    tipo = "Creación de Proyecto Proyecto Antiguo";
                    cargarCorreo();
                    correoPre = mail.ENVIAR_CORREO_ADICION_PROYECTO(correo, codProyecIn, "");
                    break;
                case "Actualizar":
                    tipo = "Actualización de Proyecto";
                    cargarCorreo();
                    CambiarColorCorreo();
                    correoPre = mail.ENVIAR_CORREO_MODIFICACION_PROYECTO(correo, colorCorreo, LbCodigoProyecto.Text, "");
                    break;
                case "Actualizar Proyecto Registro":
                    tipo = "Actualización de proyecto con registro";
                    cargarCorreo();
                    CambiarColorCorreo();
                    correoPre = mail.ENVIAR_CORREO_MODIFICACION_PROYECTO(correo, colorCorreo, codProyecIn, "");
                    break;
            }

            SplitContainer sp = this.Parent.Parent.Parent.Parent.Parent.Parent as SplitContainer;
            sp.Panel2.Controls.Clear();
            CuPreliminarCorreo fp = new CuPreliminarCorreo(correoPre, tipo);
            fp.Dock = DockStyle.Fill;
            fp.BackColor = System.Drawing.Color.White;
            sp.Panel2.Controls.Add(fp);
            sp.SplitterDistance = 35;
        }

        private void DtAlcanceProyecto_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (borrarDatos == "SI")
            {
            }
            else
            {
                sumar_fechas();
                cargarChar();
            }
        }

        private void DtAlcanceProyecto_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            fila = this.DtAlcanceProyecto.CurrentRow.Index;
            Columna = e.ColumnIndex;

        }

        private void CUCrearProyectos_Load(object sender, EventArgs e)
        {
            agregarFilasData();
            InicializarComboPais();
        }

        private void InicializarComboPais()
        {
            CbPais.Items.Clear();
            CbPais.Items.AddRange(new object[] {
                "COLOMBIA", "PERÚ", "ECUADOR", "BRASIL", "CHILE",
                "ARGENTINA", "PANAMÁ", "ESTADOS UNIDOS", "ESPAÑA", "MÉXICO",
                "VENEZUELA", "BOLIVIA", "PARAGUAY", "URUGUAY", "COSTA RICA"
            });
            CbPais.Text = "COLOMBIA";
        }

        private void DtAlcanceProyecto_CellFormatting_1(object sender, DataGridViewCellFormattingEventArgs e)
        {
            DtAlcanceProyecto.Columns["Servicios"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            DtAlcanceProyecto.Columns["Dias"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            DtAlcanceProyecto.Columns["Dias"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            DtAlcanceProyecto.Columns["FechaIn"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            DtAlcanceProyecto.Columns["FechaIn"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            DtAlcanceProyecto.Columns["FechaFin"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            DtAlcanceProyecto.Columns["FechaFin"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
        #endregion

        #region validar controles
        private int ValidarControles()
        {
            int cont = 0;
            errorProvider1.Clear();
            if (TxtRazonSocial.Text == "")
            {
                errorProvider1.SetError(LbCliente, "Debe Seleccionar un cliente");
                cont += 1;
            }
            else
            {
                errorProvider1.SetError(LbCliente, "");
            }

            if (TxtDescriProyecto.Text == "")
            {
                errorProvider1.SetError(TxtDescriProyecto, "Debe ingresar una descripción del proyecto");
                cont += 1;
            }
            else
            {
                errorProvider1.SetError(TxtDescriProyecto, "");
            }


            if (Cbestado.Text == "")
            {
                errorProvider1.SetError(Cbestado, "Debe seleccionar el estado del proyecto");
                cont += 1;
            }
            else
            {
                errorProvider1.SetError(Cbestado, "");
            }


            if (TxtMotivo.Text == "")
            {
                errorProvider1.SetError(TxtMotivo, "Debe ingresar motivo cambio de estado de contrato");
                cont += 1;
            }
            else
            {
                errorProvider1.SetError(TxtMotivo, "");
            }

            if (TxtModificacion.Visible == true)
            {
                if (TxtModificacion.Text == "")
                {
                    errorProvider1.SetError(TxtModificacion, "Debe Ingresar el motivo de la Actualizacion");
                    cont += 1;
                }
                else
                {
                    errorProvider1.SetError(TxtModificacion, "");
                }
            }

            //if (ChbCnc.Checked == false && ChbDiseño.Checked == false && ChbFabricacion.Checked == false
            //    && ChbMontaje.Checked == false && ChbObrasCiviles.Checked == false && ChbObrasElectricas.Checked == false
            //    && ChbPlanos.Checked == false && ChbTransporte.Checked == false)
            //{
            //    errorProvider1.SetError(LbAlcance, "Debe seleciconar 1 opcion por lo menos");
            //    cont += 1;
            //}
            //else
            //{
            //    errorProvider1.SetError(LbAlcance, "");
            //}


            //if (ChbOtro.Checked == true && TxtIndiqueCual.Text == "")
            //{
            //    errorProvider1.SetError(TxtIndiqueCual, "Si da clic a  otro debe escribir el  servicio");
            //    cont += 1;
            //}
            //else
            //{
            //    errorProvider1.SetError(TxtIndiqueCual, "");
            //}

            if (TxtNombreContacto.Text == "")
            {
                errorProvider1.SetError(LbContactoEntrega, "Debe ingresar un contacto del proyecto");
                cont += 1;
            }
            else
            {
                errorProvider1.SetError(LbContactoEntrega, "");
            }

            bool sitioValido;
            if (EsColombia())
                sitioValido = CbPais.Text != "" && TxtDepto.Text != "" && TxtMunicipio.Text != "";
            else
                sitioValido = CbPais.Text != "" && TxtDescripcionUbicacion.Text.Trim() != "";

            if (!sitioValido)
            {
                errorProvider1.SetError(LbSitioEntrega, "Debe Ingresar el sitio de entrega con los datos completos");
                cont += 1;
            }
            else
            {
                errorProvider1.SetError(LbSitioEntrega, "");
            }

            if (TxtCoordinador.Text == "")
            {
                errorProvider1.SetError(TxtCoordinador, "Debe seleccionar un coordinador al proyecto");
                cont += 1;
            }
            else
            {
                errorProvider1.SetError(TxtCoordinador, "");
            }

            if (TxtDirector.Text == "")
            {
                errorProvider1.SetError(TxtDirector, "Debe seleccionar un director al proyecto");
                cont += 1;
            }
            else
            {
                errorProvider1.SetError(TxtDirector, "");
            }

            //if (TxtCantTotal.Text == "")
            //{
            //    errorProvider1.SetError(Lbfechas, "Debe seleccionar fechas de inicio y terminación de proyecto");
            //    cont += 1;
            //}
            //else
            //{
            //    errorProvider1.SetError(Lbfechas, "");
            //}


            if (ChbAdjuntosNo.Checked == false && ChbAdjuntosSi.Checked == false)
            {
                errorProvider1.SetError(LbAdjuntos, "Debe seleccionar si el archivo contiene adjuntos");
                cont += 1;
            }
            else
            {
                errorProvider1.SetError(LbAdjuntos, "");
            }

            if (ChbAdjuntosSi.Checked && !ChbAnexarCorreo.Checked && !ChbGuardarDirectorio.Checked)
            {
                errorProvider1.SetError(ChbAnexarCorreo, "Debe seleccionar al menos una opción: Anexar al correo o Guardar en directorio");
                cont += 1;
            }
            else
            {
                errorProvider1.SetError(ChbAnexarCorreo, "");
            }

            if (ChbAnexarCorreo.Checked && (dataGridView1.Rows.Count - 1) == 0)
            {
                errorProvider1.SetError(dataGridView1, "Debe agregar al menos un archivo adjunto para enviar por correo");
                cont += 1;
            }
            else
            {
                errorProvider1.SetError(dataGridView1, "");
            }

            if (ChbGuardarDirectorio.Checked && string.IsNullOrWhiteSpace(TxtRutaDirectorio.Text))
            {
                errorProvider1.SetError(TxtRutaDirectorio, "Debe seleccionar una ruta de directorio donde guardar los archivos");
                cont += 1;
            }
            else
            {
                errorProvider1.SetError(TxtRutaDirectorio, "");
            }

            if (TxtTipoEstructura.Text == "")
            {
                errorProvider1.SetError(TxtTipoEstructura, "Debe seleccionar el tipo de estructura del proyecto");
                cont += 1;
            }
            else
            {
                errorProvider1.SetError(TxtTipoEstructura, "");
            }


            if (TxtPeso.Text == "")
            {
                errorProvider1.SetError(TxtPeso, "Debe ingresar el peso aproximado del proyecto");
                cont += 1;
            }
            else
            {
                errorProvider1.SetError(TxtPeso, "");
            }

            if (TxtCantidad.Text == "")
            {
                errorProvider1.SetError(TxtCantidad, "Debe ingresar la cantidad de estructuras del  proyecto");
                cont += 1;
            }
            else
            {
                errorProvider1.SetError(TxtCantidad, "");
            }


            if (CbDivulgacion.Text == "")
            {
                errorProvider1.SetError(CbDivulgacion, "Debe Indicar si el ingreso requiere divulgación");
                cont += 1;
            }
            else
            {
                errorProvider1.SetError(CbDivulgacion, "");
            }

            if (RiTxtAcabado.Text == "")
            {
                errorProvider1.SetError(LbAcabado, "Debe ingresar la descripción de acabado del proyecto");
                cont += 1;
            }
            else
            {
                errorProvider1.SetError(LbAcabado, "");
            }

            if (RitxtObservaciones.Text == "")
            {
                errorProvider1.SetError(LbObservaciones, "Debe ingresar la observaciones del proyecto");
                cont += 1;
            }
            else
            {
                errorProvider1.SetError(LbObservaciones, "");
            }

            return cont;

        }
        #endregion

        #region limpiar botones
        public void limpiarControlesCrearProyecto()
        {
            errorProvider1.Clear();

            DtFechaFinal.Value = DateTime.Now;
            DtFechaInicial.Value = DateTime.Now;
            RiTxtAcabado.Clear();
            RitxtObservaciones.Clear();
            TxtAcceso.Clear();
            TxtApellidoContacto.Clear();
            TxtCantidad.Clear();
            TxtCantTotal.Clear();
            txtCargoContacto.Clear();
            TxtCodigo.Clear();
            TxtCotizacion.Clear();
            TxtDepto.Text = "";
            TxtDescriProyecto.Clear();
            TxtEmailContacto.Clear();
            TxtMunicipio.Text = "";
            TxtNoContrato.Clear();
            TxtNombreContacto.Clear();
            CbPais.Text = "COLOMBIA";
            TxtDireccion.Clear();
            TxtDescripcionUbicacion.Clear();
            TxtPeso.Clear();
            TxtCoordinador.Clear();
            TxtRazonSocial.Clear();
            TxtSigla.Clear();
            TxtSiglaEstructura.Clear();
            TxtTelefonoContacto.Clear();
            TxtTipoEstructura.Clear();
            TxtMotivo.Clear();
            PbCliente.Image = global::GesProDiseño.Properties.Resources.imagenNodisponible;
            TbCrearProyecto.SelectedIndex = 0;
            PbBarCode.Image = global::GesProDiseño.Properties.Resources.imagenNodisponible;
            LbDiasTotales.Text = "0";
            Cbestado.Text = "";
            LbCodigoProyecto.Text = "0";
            LbCodigoProyecto.Visible = false;
            TsBtCrear.Enabled = false;
            TsBtActualizar.Enabled = false;
            BtAgregarTipoestructura.Enabled = true;
            ordenManual = "";
            LbCodigoProyecto.ForeColor = Color.SteelBlue;
            LbCodigoProyecto.ReadOnly = true;
            _limpiadoProgramatico = true;
            CbDivulgacion.Text = "";          // no debe borrar _destinatarios
            _limpiadoProgramatico = false;
            _destinatarios.Clear();           // limpiar explícitamente al limpiar el form
            ActualizarResumenDestinatarios();
            DtCorreoCma.DataSource = null;
            this.TbUsuariosCorreo.Parent = null;
            TxtModificacion.Visible = false;
            TsCambioProyecto.Enabled = false;
            otcorreo.Clear();
            otProyectos.Clear();
            otAlcan.Clear();
            otFechas.Clear();
            otSitio.Clear();
            TxtDirector.Clear();

            CharServicios.Series[0].Points.Clear();
            CharServicios.Visible = false;
            borrarFilasdata();
            dataGridView1.Visible = false;
            DtAlcanceProyecto.Visible = false;
            ChbAdjuntosSi.Checked = false;
            ChbAdjuntosNo.Checked = false;
            ChbAnexarCorreo.Checked = false;
            ChbGuardarDirectorio.Checked = false;
            TxtRutaDirectorio.Text = "";
            panelOpcionesAdjuntos.Visible = false;
            BtAgregarArchivo.Visible = false;
            BtEliminarArchivo.Visible = false;

        }

        public void limpiarControlesAdicion()
        {

            DtFechaFinal.Value = DateTime.Now;
            DtFechaInicial.Value = DateTime.Now;
            RiTxtAcabado.Clear();
            RitxtObservaciones.Clear();
            TxtAcceso.Clear();
            TxtApellidoContacto.Clear();
            TxtCantidad.Clear();
            TxtCantTotal.Clear();
            txtCargoContacto.Clear();
            TxtCotizacion.Clear();
            TxtDepto.Text = "";
            TxtDescriProyecto.Clear();
            TxtEmailContacto.Clear();
            TxtMunicipio.Text = "";
            TxtNombreContacto.Clear();
            CbPais.Text = "COLOMBIA";
            TxtDireccion.Clear();
            TxtDescripcionUbicacion.Clear();
            TxtPeso.Clear();
            TxtCoordinador.Clear();
            TxtMotivo.Clear();
            TxtSiglaEstructura.Clear();
            TxtTelefonoContacto.Clear();
            TxtTipoEstructura.Clear();
            //ChbCnc.Checked = false;
            //ChbDiseño.Checked = false;
            //ChbFabricacion.Checked = false;
            //ChbMontaje.Checked = false;
            //ChbObrasCiviles.Checked = false;
            //ChbObrasElectricas.Checked = false;
            //ChbPlanos.Checked = false;

            //ChbTransporte.Checked = false;
            //ChbOtro.Checked = false;
            TbCrearProyecto.SelectedIndex = 0;

            //LbDiasTotales.Visible = false;
            LbDiasTotales.Text = "0";

            Cbestado.Text = "";
            //LbOtro.Visible = false;
            //LbCodigoProyecto.Text = "0";
            //LbCodigoProyecto.Visible = false;
            //LbCodigoProyectoFondo.Visible = false;
            otcorreo.Clear();
            otProyectos.Clear();
            otAlcan.Clear();
            otFechas.Clear();
            otSitio.Clear();
            TxtDirector.Clear();

            CharServicios.Series[0].Points.Clear();
            CharServicios.Visible = false;
            borrarFilasdata();
            dataGridView1.Visible = false;
            DtAlcanceProyecto.Visible = false;
            ChbAdjuntosSi.Checked = false;
            ChbAdjuntosNo.Checked = false;
            ChbAnexarCorreo.Checked = false;
            ChbGuardarDirectorio.Checked = false;
            TxtRutaDirectorio.Text = "";
            panelOpcionesAdjuntos.Visible = false;
            BtAgregarArchivo.Visible = false;
            BtEliminarArchivo.Visible = false;

        }

        #endregion

        #region metodos conversion  codigo proyecto
        public string ConvCliente(int dato)
        {
            string cadena = "";
            if (dato < 10)
                cadena = "00" + dato;
            if (dato < 100 && dato > 9)
                cadena = "0" + dato;
            if (dato >= 100 && dato <= 999)
                cadena = dato + "";
            return cadena;
        }

        public string ConvOt(int dato)
        {
            string cadena = "";
            if (dato < 1000)
                cadena = "0" + dato;
            if (dato > 999 && dato < 9999)
                cadena = dato + "";
            return cadena;
        }
        #endregion

        #region Metodo Actualizar  Proyecto


        public void CrearActualizacionProyecto()
        {
            CargarControlesGenerales cg = new CargarControlesGenerales();
            RegistroMovimientos rm = new RegistroMovimientos();
            string correoenviado = "";
            SentenciasSqlProyectosClase sq = new SentenciasSqlProyectosClase();
            ProyectosClase pc = new ProyectosClase();
            DateTime año = DateTime.Now;
            AlcanceProyectoClase ap = new AlcanceProyectoClase();
            string añocurso = año.ToString("yy");
            ap.Id_Proyecto = Convert.ToInt32(LbIdProyecto.Text);
            sq.EliminarAlcance(ap);
            ap.Servicio = "Total";
            ap.Fecha_Inc = DtFechaInicial.Value;
            ap.Fecha_Fin = DtFechaFinal.Value;
            ap.Dias = Convert.ToInt32(TxtCantTotal.Text);
            sq.InsertarAlcancePro(ap);
            foreach (DataGridViewRow row in DtAlcanceProyecto.Rows)
            {
                if (Convert.ToString(row.Cells[1].Value) != "")
                {
                    ap.Servicio = Convert.ToString(row.Cells[0].Value);
                    ap.Fecha_Inc = ParseFecha(row.Cells[2].Value);
                    ap.Fecha_Fin = ParseFecha(row.Cells[3].Value);
                    ap.Dias = Convert.ToInt32(row.Cells[1].Value);
                    sq.InsertarAlcancePro(ap);
                }

            }



            sq.ActualizarSitioEntrega(Convert.ToInt32(LbIdSitio.Text), CbPais.Text, ObtenerDepartamentoParaGuardar(), ObtenerCiudadParaGuardar(), TxtAcceso.Text, TxtDireccion.Text);
            sq.ActualizarOrdenTrabajo(Convert.ToInt32(LbOt.Text), 0, Convert.ToInt32(TxtCodigo.Text), TxtCotizacion.Text, TxtNoContrato.Text, Convert.ToInt32(LbDirector.Text));
            sq.ActualizarProyecto(Convert.ToInt32(LbIdProyecto.Text), Convert.ToInt32(LbOt.Text), TxtDescriProyecto.Text, Convert.ToInt32(LbIdContacto.Text), Convert.ToInt32(LbIdAlcance.Text), Convert.ToInt32(TxtCantidad.Text), Convert.ToInt32(LbIdTipoestructura.Text), Convert.ToInt32(LbIdSitio.Text), RiTxtAcabado.Rtf, RitxtObservaciones.Rtf, Convert.ToDouble(TxtPeso.Text), Cbestado.Text, Convert.ToInt32(LbIdProyectoConsecutivo.Text), LbCodigoProyecto.Text, Convert.ToInt32(LbIdCoor.Text), TxtMotivo.Text);













            tipoDato = "Actualizar Proyecto Registro";
            pc.Id_Proyecto = Convert.ToInt32(LbIdProyecto.Text);
            pc.Motivo_modificacion = TxtMotivo.Text;
            pc.IdUsuario = idUsuario;
            pc.FechaModificacion = DateTime.Now;
            //pc.Motivo_modificacion = TxtModificacion.Text;
            pc.Revision = sq.ConsultaRevProyecto(Convert.ToInt32(LbIdProyecto.Text));
            if (CbDivulgacion.Text == "Si")
            {
                codProy = LbCodigoProyecto.Text;
                cargarCorreo();
                CambiarColorCorreo();
                codProy = LbCodigoProyecto.Text;
                EnvioCorreo mail = new EnvioCorreo();
                correoenviado = mail.ENVIAR_CORREO_MODIFICACION_PROYECTO(correo, colorCorreo, codProyecIn, "correo");
                correHtml ch = new correHtml();
                ch.Id_Proyecto = Convert.ToInt32(LbIdProyecto.Text);
                ch.CorreoHtml = correoenviado;
                pc.IdCorreo = ch.insertarCorreoHtlm(ch);
            }


            int idProyecyoIngresado = sq.InsertarProyectoActualizado(pc);
            rm.Id = idProyecyoIngresado;
            rm.Id = idUsuario;
            rm.CodigoRegistro = LbCodigoProyecto.Text;
            rm.TablaAfectada = "Revisiones_Proyectos, Fechas_proyecto, Orden_Trabajo, Alcance, SitioEntrega";
            rm.Fecha = DateTime.Now;
            rm.TipoMovimiento = "Modificar un Proyecto";
            rm.Equipo = Environment.MachineName.ToString();
            cg.registroMovimientosGespro(rm);


            limpiarControlesCrearProyecto();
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
                                    s.Direccion,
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
                    otcorreo.Add(new OtClase(dr.GetInt32(1), dr.GetString(3), dr.GetString(4), dr.GetInt32(33)));

                    otProyectos.Add(new ProyectosClase(dr.GetString(5), dr.GetString(6), dr.GetString(32), dr.GetInt32(21),
                        dr.GetInt32(7), dr.GetString(26), dr.GetString(27), dr.GetDouble(24), dr.GetInt32(20)));
                    otSitio.Add(new SitioEntregaClase(dr.GetString(14), dr.GetString(15), dr.GetString(16), dr.GetString(17), dr.IsDBNull(18) ? "" : dr.GetString(18)));

                    LbCodigoProyecto.Text = codigo;
                    TxtRazonSocial.Text = dr.GetString(0);
                    TxtCodigo.Text = dr.GetInt32(1) + "";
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
                    CbPais.Text = dr.GetString(14);
                    TxtDepto.Text = dr.GetString(15);
                    TxtMunicipio.Text = dr.GetString(16);
                    TxtAcceso.Text = dr.GetString(17);
                    TxtDireccion.Text = dr.IsDBNull(18) ? "" : dr.GetString(18);
                    TxtCoordinador.Text = dr.GetString(19);
                    LbIdCoor.Text = dr.GetInt32(20) + "";
                    LbIdTipoestructura.Text = dr.GetInt32(21) + "";
                    TxtTipoEstructura.Text = dr.GetString(22);
                    TxtSiglaEstructura.Text = dr.GetString(23);
                    TxtPeso.Text = dr.GetDouble(24) + "";
                    TxtCantidad.Text = dr.GetInt32(25) + "";
                    RiTxtAcabado.Rtf = dr.GetString(26);
                    RitxtObservaciones.Rtf = dr.GetString(27);
                    LbOt.Text = dr.GetInt32(28) + "";
                    LbIdProyectoConsecutivo.Text = dr.GetInt32(29) + "";
                    LbIdProyecto.Text = dr.GetInt32(30) + "";

                    // Ajustar visibilidad según país
                    string paisCargado = dr.GetString(14).Trim().ToUpper();
                    if (paisCargado != "COLOMBIA" && paisCargado != "")
                    {
                        TxtDescripcionUbicacion.Text = dr.GetString(15) + (string.IsNullOrEmpty(dr.GetString(16)) ? "" : "\r\n" + dr.GetString(16));
                    }

                    if (dr[31] != DBNull.Value)
                    {
                        byte[] ByteImage = (byte[])dr[31];
                        MemoryStream ms = new MemoryStream(ByteImage);
                        Image img = System.Drawing.Image.FromStream(ms);
                        PbCliente.Image = img;
                    }
                    else
                    {
                        PbCliente.Image = global::GesProDiseño.Properties.Resources.imagenNodisponible;
                    }

                    TxtMotivo.Text = dr.GetString(32);
                    LbDirector.Text = Convert.ToString((dr.GetInt32(33)));
                    TxtDirector.Text = nombreDirector(Convert.ToInt32(LbDirector.Text));

                }
                ConexionClass.CerraConexion();
                AlcanceProyecto(Convert.ToInt32(LbIdProyecto.Text));
                BarcodeGenerador bc = new BarcodeGenerador();
                StringBuilder datos = new StringBuilder();
                Bitmap bm = null;
                datos.Append("Cód: ");
                datos.Append(LbCodigoProyecto.Text + "\n");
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


        public void cargardataCorreos()
        {
            sentenciaSql = @"select d.Apellidos_Nombre, 
                                    c.Descripcion,
                                    e.correo
                                    FROM Datos_Personal AS d
                                    JOIN Correos_Cma AS e
                                    ON e.id=d.id
                                    JOIN Cargos AS c
                                    ON d.CARGO=c.Cod_cargo";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dr);
                DtCorreoCma.DataSource = dt;
                ConexionClass.CerraConexion();
                //data.DefaultCellStyle.ForeColor = Color.Black;


            }
            catch (Exception e)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(e.Message.ToString(), "Error Cargando Los Datos Tabla Base", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {

                ConexionClass.CerraConexion();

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
            foreach (var l in otAlcan)
            {
                if (l.Servicio == "Total")
                {
                    DtFechaInicial.Value = l.Fecha_Inc;
                    fcha = l.Fecha_Fin;
                    dia = l.Dias;
                }
                else
                {
                    string fecha;
                    DtAlcanceProyecto[0, contDatos].Value = l.Servicio;
                    fecha = string.Format("{0:dd/MM/yyyy}", l.Fecha_Inc);
                    DtAlcanceProyecto[2, contDatos].Value = fecha;
                    fecha = string.Format("{0:dd/MM/yyyy}", l.Fecha_Fin);
                    DtAlcanceProyecto[3, contDatos].Value = fecha;
                    DtAlcanceProyecto[1, contDatos].Value = l.Dias;
                }
                contDatos += 1;
            }

            if (contDatos > 0)
            {
                DtAlcanceProyecto.Visible = true;
                DtFechaFinal.Value = fcha;
                TxtCantTotal.Text = dia + "";

            }

        }
        #endregion

        #region Adjuntar Archivos

        public void CopiarArchivos(string cliente, string codigo)
        {
            string ClientePath = @"\\SERVER01\Gestion Proyectos\" + cliente;
            DateTime fecha = DateTime.Now;
            string fechaCarpeta = fecha.ToString("yyyy");
            string ClienteFecha = @"\\SERVER01\Gestion Proyectos\" + cliente + @"\" + fechaCarpeta;
            string codigoProyecto = @"\\SERVER01\Gestion Proyectos\" + cliente + @"\" + fechaCarpeta + @"\" + codigo;
            string planos = @"\\SERVER01\Gestion Proyectos\" + cliente + @"\" + fechaCarpeta + @"\" + codigo + @"\Planos";
            string especificaciones = @"\\SERVER01\Gestion Proyectos\" + cliente + @"\" + fechaCarpeta + @"\" + codigo + @"\Especificaciones";
            string fotos = @"\\SERVER01\Gestion Proyectos\" + cliente + @"\" + fechaCarpeta + @"\" + codigo + @"\Fotos";
            string otros = @"\\SERVER01\Gestion Proyectos\" + cliente + @"\" + fechaCarpeta + @"\" + codigo + @"\Otros";

            try
            {

                if (!Directory.Exists(ClientePath))
                {
                    Directory.CreateDirectory(ClientePath);
                }

                if (!Directory.Exists(ClienteFecha))
                {
                    Directory.CreateDirectory(ClienteFecha);
                }

                if (!Directory.Exists(codigoProyecto))
                {
                    Directory.CreateDirectory(codigoProyecto);
                }

                if (!Directory.Exists(planos))
                {
                    Directory.CreateDirectory(planos);
                }

                if (!Directory.Exists(especificaciones))
                {
                    Directory.CreateDirectory(especificaciones);
                }


                if (!Directory.Exists(fotos))
                {
                    Directory.CreateDirectory(fotos);
                }


                if (!Directory.Exists(otros))
                {
                    Directory.CreateDirectory(otros);
                }


                for (int i = 0; i <= dataGridView1.Rows.Count - 1; i++)
                {
                    rutaArchivoCopia = dataGridView1[1, i].Value.ToString();
                    string nombreArchivo = especificaciones + @"\" + Path.GetFileName(rutaArchivoCopia);
                    if (!dataGridView1[3, i].Value.ToString().Equals(null))
                    {
                        ubicacion = dataGridView1[3, i].Value.ToString();
                    }

                    if (!nombreArchivo.Equals(""))
                    {
                        switch (ubicacion)
                        {
                            case "Especificaciones":
                                if (!File.Exists(nombreArchivo))
                                {
                                    File.Copy(especificaciones, rutaArchivoCopia);
                                }
                                break;
                            case "Fotos":
                                if (!File.Exists(fotos + @"\" + nombreArchivo))
                                {
                                    File.Copy(especificaciones, rutaArchivoCopia, true);
                                }
                                break;
                            case "Otros":
                                if (!File.Exists(otros + @"\" + nombreArchivo))
                                {
                                    File.Copy(especificaciones, rutaArchivoCopia, true);
                                }
                                break;
                            case "Planos":
                                if (!File.Exists(planos + @"\" + nombreArchivo))
                                {
                                    File.Copy(especificaciones, rutaArchivoCopia, true);
                                }
                                break;
                            default:
                                if (!File.Exists(codigoProyecto + @"\" + nombreArchivo))
                                {
                                    File.Copy(especificaciones, rutaArchivoCopia, true);
                                }
                                break;
                        }
                    }
                    else
                    {
                        if (!File.Exists(nombreArchivo))
                        {
                            File.Copy(codigoProyecto, rutaArchivoCopia);
                        }
                    }

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void TsBtAgregar_Click(object sender, EventArgs e)
        {
            AgregarArchivosAlGrid();
        }

        private void AgregarArchivosAlGrid()
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Agregar Archivos al proyecto";
            ofd.Multiselect = true;

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                foreach (string file in ofd.FileNames)
                {
                    int idx = dataGridView1.Rows.Add();
                    dataGridView1.Rows[idx].Cells[1].Value = file;
                }
                dataGridView1.Visible = true;
                errorProvider1.SetError(dataGridView1, "");
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Columna 0 = Buscar...
            if (e.ColumnIndex == 0)
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Title = "Seleccionar archivo";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    dataGridView1.Rows[e.RowIndex].Cells[1].Value = ofd.FileName;
                }
            }
            // Última columna = Eliminar
            else if (e.ColumnIndex == 4 && !dataGridView1.Rows[e.RowIndex].IsNewRow)
            {
                dataGridView1.Rows.RemoveAt(e.RowIndex);
            }
        }

        private void ChbAdjuntosSi_CheckedChanged(object sender, EventArgs e)
        {
            if (ChbAdjuntosSi.Checked == true)
            {
                TsBtAgregar.Visible = true;
                ChbAdjuntosNo.Checked = false;
                panelOpcionesAdjuntos.Visible = true;
                dataGridView1.Visible = true;
                BtAgregarArchivo.Visible = true;
                BtEliminarArchivo.Visible = true;
                errorProvider1.SetError(LbAdjuntos, "");
            }
            else
            {
                panelOpcionesAdjuntos.Visible = false;
                dataGridView1.Visible = false;
                BtAgregarArchivo.Visible = false;
                BtEliminarArchivo.Visible = false;
                errorProvider1.SetError(ChbAnexarCorreo, "");
            }
        }

        private void ChbAdjuntosNo_CheckedChanged(object sender, EventArgs e)
        {
            if (ChbAdjuntosNo.Checked == true)
            {
                TsBtAgregar.Visible = false;
                ChbAdjuntosSi.Checked = false;
                panelOpcionesAdjuntos.Visible = false;
            }

            int filas = dataGridView1.RowCount - 2;
            for (int i = 0; i <= filas; i++)
            {
                //dataGridView1[0, i].Value = "";
                //dataGridView1[1, i].Value = "";
                //dataGridView1[2, i].Value = "";
                dataGridView1.Rows.RemoveAt(0);
            }
            dataGridView1.Visible = false;
            BtAgregarArchivo.Visible = false;
            BtEliminarArchivo.Visible = false;
        }

        private void BtEliminarArchivo_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null && !dataGridView1.CurrentRow.IsNewRow)
            {
                dataGridView1.Rows.RemoveAt(dataGridView1.CurrentRow.Index);
            }
        }

        private void ChbAnexarCorreo_CheckedChanged(object sender, EventArgs e)
        {
            if (ChbAnexarCorreo.Checked || ChbGuardarDirectorio.Checked)
                errorProvider1.SetError(ChbAnexarCorreo, "");
            if (!ChbAnexarCorreo.Checked)
                errorProvider1.SetError(dataGridView1, "");
        }

        private void ChbGuardarDirectorio_CheckedChanged(object sender, EventArgs e)
        {
            bool mostrar = ChbGuardarDirectorio.Checked;
            lblRutaDirectorio.Visible = mostrar;
            TxtRutaDirectorio.Visible = mostrar;
            BtSeleccionarRuta.Visible = mostrar;
            if (!mostrar)
            {
                TxtRutaDirectorio.Text = "";
                errorProvider1.SetError(TxtRutaDirectorio, "");
            }
            if (ChbAnexarCorreo.Checked || ChbGuardarDirectorio.Checked)
                errorProvider1.SetError(ChbAnexarCorreo, "");
        }

        private void BtSeleccionarRuta_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Seleccione la carpeta donde guardar los archivos adjuntos";
                fbd.ShowNewFolderButton = true;
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    TxtRutaDirectorio.Text = fbd.SelectedPath;
                    errorProvider1.SetError(TxtRutaDirectorio, "");
                }
            }
        }

        private void GuardarArchivosEnDirectorio()
        {
            if (!ChbGuardarDirectorio.Checked || string.IsNullOrEmpty(TxtRutaDirectorio.Text))
                return;

            string destino = TxtRutaDirectorio.Text;
            int copiados = 0;
            try
            {
                if (!Directory.Exists(destino))
                    Directory.CreateDirectory(destino);

                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    if (dataGridView1.Rows[i].IsNewRow) continue;
                    string rutaOrigen = Convert.ToString(dataGridView1[1, i].Value ?? "").Trim();
                    if (string.IsNullOrEmpty(rutaOrigen) || !System.IO.File.Exists(rutaOrigen))
                        continue;

                    // Obtener subcarpeta de la columna Ubicación
                    string ubicacion = Convert.ToString(dataGridView1[3, i].Value ?? "").Trim();
                    string carpetaDestino = destino;

                    if (!string.IsNullOrEmpty(ubicacion))
                    {
                        carpetaDestino = Path.Combine(destino, ubicacion);
                        if (!Directory.Exists(carpetaDestino))
                            Directory.CreateDirectory(carpetaDestino);
                    }

                    string nombreArchivo = Path.GetFileName(rutaOrigen);
                    string rutaDestino = Path.Combine(carpetaDestino, nombreArchivo);

                    if (System.IO.File.Exists(rutaDestino))
                    {
                        string sinExt = Path.GetFileNameWithoutExtension(nombreArchivo);
                        string ext = Path.GetExtension(nombreArchivo);
                        rutaDestino = Path.Combine(carpetaDestino, sinExt + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ext);
                    }

                    System.IO.File.Copy(rutaOrigen, rutaDestino);
                    copiados++;
                }

                if (copiados > 0)
                    MessageBox.Show(copiados + " archivo(s) guardado(s) en:\n" + destino, "Archivos guardados", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar archivos en directorio: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region  Enviar Correo

        public void cargarCorreo()
        {
            correo[0] = codProy;
            correo[1] = TxtRazonSocial.Text;
            correo[2] = TxtDescriProyecto.Text;
            correo[3] = Cbestado.Text;
            correo[4] = TxtTipoEstructura.Text;
            correo[5] = TxtSigla.Text;
            correo[6] = TxtPeso.Text;

            string cadenaHtml = "";
            foreach (DataGridViewRow row in DtAlcanceProyecto.Rows)
            {
                if (Convert.ToString(row.Cells[1].Value) != "")
                {
                    cadenaHtml += @"<tr><td width='15%' height='20' align='left' bgcolor='#C0C0C0'><b>" + Convert.ToString(row.Cells[0].Value) + ":</b></td>" +
                                      "<td width='85%' height='20' align='left' bgcolor='#FFFFFF'><font face='Calibri' >Fecha Inicio: "
                                      + Convert.ToString(row.Cells[2].Value) + "</br>Fecha Terminación:"
                                      + Convert.ToString(row.Cells[3].Value) + "</br>Días Totales:" + Convert.ToString(row.Cells[1].Value)
                                      + "</font></td></tr>";
                }
            }
            correo[7] = cadenaHtml;
            //correo[8] = validarChech(ChbPlanos);
            //correo[9] = validarChech(ChbFabricacion);
            //correo[10] = validarChech(ChbCnc);
            //correo[11] = validarChech(ChbTransporte);
            //correo[12] = validarChech(ChbMontaje);
            //correo[13] = validarChech(ChbObrasCiviles);
            //correo[14] = validarChech(ChbObrasElectricas);
            correo[15] = TxtCoordinador.Text;
            correo[16] = TxtNombreContacto.Text + " " + TxtApellidoContacto.Text + ",<br> Cargo: " + txtCargoContacto.Text + ",<br> @Email" + TxtEmailContacto.Text;
            if (EsColombia())
                correo[17] = "País: " + CbPais.Text + ",<br> Departamento: " + TxtDepto.Text + ",<br> Municipio: " + TxtMunicipio.Text + (TxtDireccion.Text.Trim() != "" ? ",<br> Dirección: " + TxtDireccion.Text : "") + ",<br> Acceso: " + TxtAcceso.Text;
            else
                correo[17] = "País: " + CbPais.Text + ",<br> Ubicación: " + TxtDescripcionUbicacion.Text.Replace("\r\n", ", ") + (TxtDireccion.Text.Trim() != "" ? ",<br> Dirección: " + TxtDireccion.Text : "") + ",<br> Acceso: " + TxtAcceso.Text;
            DateTime fechaPro = DtFechaInicial.Value;
            string fechaFormato = fechaPro.ToString("dd/MM/yyyy");
            correo[18] = fechaFormato;
            fechaPro = DtFechaFinal.Value;
            fechaFormato = fechaPro.ToString("dd/MM/yyyy");
            correo[19] = fechaFormato;
            correo[20] = validarChech(ChbAdjuntosSi);
            DateTime año = DateTime.Now;
            string añoRe = año.ToString("yy");

            if (validarChech(ChbAdjuntosSi).Equals("Si"))
            {
                if (ChbGuardarDirectorio.Checked && !string.IsNullOrEmpty(TxtRutaDirectorio.Text))
                    correo[21] = TxtRutaDirectorio.Text;
                else
                    correo[21] = @"\\SERVER01\Provisional\COMERCIAL02\" + TxtRazonSocial.Text + @"\" + añoRe + @"\" + codProy;
            }
            else
            {
                correo[21] = "N/A";
            }
            string DatoRich = leerRich(RiTxtAcabado);
            correo[22] = DatoRich;
            DatoRich = leerRich(RitxtObservaciones);
            correo[23] = DatoRich;

            // Construir lista de destinatarios desde la selección gestionada
            correo[24] = string.Join(";", _destinatarios.Select(d => d.Correo));
            correo[25] = TxtMotivo.Text;

            // Recopilar rutas de archivos adjuntos para enviar con el correo
            if (validarChech(ChbAdjuntosSi).Equals("Si") && ChbAnexarCorreo.Checked && dataGridView1.Rows.Count > 0)
            {
                var rutas = new System.Collections.Generic.List<string>();
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow) continue;
                    string ruta = Convert.ToString(row.Cells[1].Value ?? "").Trim();
                    if (!string.IsNullOrEmpty(ruta) && System.IO.File.Exists(ruta))
                        rutas.Add(ruta);
                }
                correo[26] = string.Join("|", rutas);
            }
            else
            {
                correo[26] = "";
            }

        }

        public void CambiarColorCorreo()
        {
            foreach (var v in otcorreo)
            {
                if (v.Cliente != Convert.ToInt32(TxtCodigo.Text))
                {
                    colorCorreo[1] = "'orange'";
                }
                else
                {
                    colorCorreo[1] = "'#C0C0C0'";
                }

            }

            foreach (var p in otProyectos)
            {
                if (p.Descripcion != TxtDescriProyecto.Text)
                {
                    colorCorreo[2] = "'orange'";
                }
                else
                {
                    colorCorreo[2] = "'#C0C0C0'";
                }

                if (p.Estado != Cbestado.Text)
                {
                    colorCorreo[3] = "'orange'";
                }
                else
                {
                    colorCorreo[3] = "'#C0C0C0'";
                }


                if (p.Id_TipoEstructura != Convert.ToInt32(LbIdTipoestructura.Text))
                {
                    colorCorreo[4] = "'orange'";
                }
                else
                {
                    colorCorreo[4] = "'#C0C0C0'";
                }

                if (p.Peso != Convert.ToDouble(TxtPeso.Text))
                {
                    colorCorreo[6] = "'orange'";
                }
                else
                {
                    colorCorreo[6] = "'#C0C0C0'";
                }

                if (p.Coordinador != Convert.ToInt32(LbIdCoor.Text))
                {
                    colorCorreo[15] = "'orange'";
                }
                else
                {
                    colorCorreo[15] = "'#C0C0C0'";
                }

                if (p.Id_Contacto != Convert.ToInt32(LbIdContacto.Text))
                {
                    colorCorreo[16] = "'orange'";
                }
                else
                {
                    colorCorreo[16] = "'#C0C0C0'";
                }
                string acabdoEstructura = RiTxtAcabado.Rtf;
                if (!p.Acabado.Equals(acabdoEstructura))
                {
                    colorCorreo[22] = "'orange'";
                }
                else
                {
                    colorCorreo[22] = "'#C0C0C0'";
                }

                if (p.Observaciones != RitxtObservaciones.Rtf)
                {
                    colorCorreo[23] = "'orange'";
                }
                else
                {
                    colorCorreo[23] = "'#C0C0C0'";
                }


            }

            foreach (var p in otAlcan)
            {
                if (p.Servicio == "Total")
                {
                    if (p.Fecha_Inc == DtFechaInicial.Value)
                        colorCorreo[18] = "'#C0C0C0'";
                    else
                        colorCorreo[18] = "'orange'";

                    if (p.Fecha_Fin == DtFechaFinal.Value)
                        colorCorreo[19] = "'#C0C0C0'";
                    else
                        colorCorreo[19] = "'orange'";
                }

            }

            foreach (var p in otSitio)
            {
                string sitio = CbPais.Text + " " + ObtenerDepartamentoParaGuardar() + " " + ObtenerCiudadParaGuardar() + " " + TxtAcceso.Text + " " + TxtDireccion.Text;
                string sitioBase = p.Pais + " " + p.Departamento + " " + p.Ciudad + " " + p.Acceso + " " + (p.Direccion ?? "");
                if (!sitio.Equals(sitioBase))
                {
                    colorCorreo[17] = "'orange'";
                }
                else
                {
                    colorCorreo[17] = "'#C0C0C0'";
                }
            }


            foreach (var p in otAlcan)
            {
                //if (p.Diseño != ChbDiseño.Checked)
                //{
                //    colorCorreo[7] = "'orange'";
                //}
                //else
                //{
                //    colorCorreo[7] = "'#C0C0C0'";
                //}

                //if (p.Plano != ChbPlanos.Checked)
                //{
                //    colorCorreo[8] = "'orange'";
                //}
                //else
                //{
                //    colorCorreo[8] = "'#C0C0C0'";
                //}
                //if (p.Fabricacion != ChbFabricacion.Checked)
                //{
                //    colorCorreo[9] = "'orange'";
                //}
                //else
                //{
                //    colorCorreo[9] = "'#C0C0C0'";
                //}

                //if (p.Cnc != ChbCnc.Checked)
                //{
                //    colorCorreo[10] = "'orange'";
                //}
                //else
                //{
                //    colorCorreo[10] = "'#C0C0C0'";
                //}

                //if (p.Transporte != ChbTransporte.Checked)
                //{
                //    colorCorreo[11] = "'orange'";
                //}
                //else
                //{
                //    colorCorreo[11] = "'#C0C0C0'";
                //}

                //if (p.Montaje != ChbMontaje.Checked)
                //{
                //    colorCorreo[12] = "'orange'";
                //}
                //else
                //{
                //    colorCorreo[12] = "'#C0C0C0'";
                //}

                //if (p.ObrasCiviles != ChbObrasCiviles.Checked)
                //{
                //    colorCorreo[13] = "'orange'";
                //}
                //else
                //{
                //    colorCorreo[13] = "'#C0C0C0'";
                //}

                //if (p.ObrasElectricas != ChbObrasElectricas.Checked)
                //{
                //    colorCorreo[14] = "'orange'";
                //}
                //else
                //{
                //    colorCorreo[14] = "'#C0C0C0'";
                //}

                //if (ChbOtro.Checked == true)
                //{
                //    if (p.Otro != TxtIndiqueCual.Text)
                //    {
                //        colorCorreo[26] = "'orange'";
                //    }
                //    else
                //    {
                //        colorCorreo[26] = "'#C0C0C0'";
                //    }
                //}
                //else
                //{
                //    colorCorreo[26] = "'#C0C0C0'";
                //}

            }


        }


        public string validarChech(CheckBox ch)
        {
            string dato = "";
            if (ch.Checked == true)
                dato = "Si";
            else
                dato = "No";
            return dato;

        }


        #endregion

        #region Barcode
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawImage(PbBarCode.Image, 0, 0);
        }

        private void BtImprimirCodigo_Click(object sender, EventArgs e)
        {
            if (PbBarCode.Image == global::GesProDiseño.Properties.Resources.imagenNodisponible)
            {
                MessageBox.Show("No hay imagen disponible para imprimir", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                printDialog1.Document = printDocument1;
                if (printDialog1.ShowDialog() == DialogResult.OK)
                {
                    printDocument1.Print();
                }
            }
        }

        private void TbBtnGuardarCode_Click(object sender, EventArgs e)
        {
            if (PbBarCode.Image == global::GesProDiseño.Properties.Resources.imagenNodisponible)
            {
                MessageBox.Show("Debe seleccionar un proyecto para guardar la imagen", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                SaveFileDialog svImagen = new SaveFileDialog();
                svImagen.Filter = "JPeg Image|*.jpg|Bitmap Image|*.bmp|Gif Image|*.gif|PNG Image|*.png";
                svImagen.Title = "Guardar QBarCode";
                svImagen.FileName = LbCodigoProyecto.Text;
                if (svImagen.ShowDialog() == DialogResult.OK)
                {
                    switch (svImagen.FilterIndex)
                    {
                        case 1:
                            PbBarCode.Image.Save(svImagen.FileName, System.Drawing.Imaging.ImageFormat.Jpeg);
                            break;
                        case 2:
                            PbBarCode.Image.Save(svImagen.FileName, System.Drawing.Imaging.ImageFormat.Bmp);
                            break;
                        case 3:
                            PbBarCode.Image.Save(svImagen.FileName, System.Drawing.Imaging.ImageFormat.Gif);
                            break;
                        case 4:
                            PbBarCode.Image.Save(svImagen.FileName, System.Drawing.Imaging.ImageFormat.Png);
                            break;
                    }
                }
            }




        }
        #endregion

        private void button1_Click(object sender, EventArgs e)
        {
            // correo[0] = "13-CMA-0961-1-MED";
            // correo[1] = "CMA INGENIERIA Y CONSTRUCCION S.A.S";
            // correo[2] = "ESTRUCTURA METALICA PARA BODEGA";
            // correo[3] = "ACTIVO";
            // correo[4] = "ESTRUCTURA METALICA MEDIANA";
            // correo[5] = "MED";
            // correo[6] = "55469.23";
            // correo[7] = "SI";
            // correo[8] = "SI";
            // correo[9] = "SI";
            // correo[10] = "SI";
            // correo[11] = "SI";
            // correo[12] = "SI";
            // correo[13] = "SI";
            // correo[14] = "SI";
            // correo[15] = "HARRY LOPEZ VARGAS";
            // correo[16] = "JUAN ANGEL" + " " + "MARTINEZ" + ",<br> Cargo: " + "INGENIERO" + ",<br>  @Email: " + "JMARTINEZ@CMA.COM.CO";
            // correo[17] = "Municipio: " + "BOGOTA" + ",<br> Departamento: " + "CUNDINAMARCA " + ", <br>Descripcion Acceso: " + "ENTRADA EN PLANTA POR LA PARTE POSTERIOR";
            // DateTime fechaPro = DtFechaInicial.Value;
            // string fechaFormato = fechaPro.ToString("dd/MM/yyyy");
            // correo[18] = fechaFormato;
            // fechaPro = DtFechaFinal.Value;
            // fechaFormato = fechaPro.ToString("dd/MM/yyyy");
            // correo[19] = fechaFormato;
            // correo[20] = validarChech(ChbAdjuntosSi);
            // DateTime año = DateTime.Now;
            // string añoRe = año.ToString("yy");

            // if (validarChech(ChbAdjuntosSi).Equals("Si"))
            // {
            //     correo[21] = @"\\SERVER01\Provisional\COMERCIAL02\" + TxtRazonSocial.Text + @"\" + añoRe + @"\" + "13-CMA-0961-1-MED";
            // }
            // else
            // {
            //     correo[21] = "N/A";
            // }
            // correo[22] = RiTxtAcabado.Text;
            // correo[23] = RitxtObservaciones.Text;
            // string correodata = "";
            // int contadorCorreo = 0;
            // foreach (DataGridViewRow row in DtCorreoCma.Rows)
            // {
            //     bool dato = Convert.ToBoolean(row.Cells["ColumnCorreo"].Value);
            //     if (dato == true)
            //     {
            //         //row.Cells["correo"].Value = true;
            //         if (contadorCorreo == 0)
            //         {
            //             correodata = Convert.ToString(row.Cells["correo"].Value);
            //         }
            //         else
            //         {
            //             correodata += ";" + Convert.ToString(row.Cells["correo"].Value);
            //         }
            //         contadorCorreo += 1;
            //     }
            // }

            // correo[24] = correodata;
            // EnvioCorreo dc = new EnvioCorreo();
            // string correoWeb = dc.ENVIAR_CORREo(correo, "correo");
            //webBrowser1.DocumentText = correoWeb;


            //RiTxtAcabado.Text =   dc.pruebacorreo(correo);


        }


    }
}
