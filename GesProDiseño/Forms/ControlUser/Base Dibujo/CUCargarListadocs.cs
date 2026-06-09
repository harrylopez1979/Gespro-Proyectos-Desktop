using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;
using GesProDiseño.Forms.ControlUser.Base_Dibujo.Clases;
using GesProDiseño.Forms.Principal;
using System.Configuration;
using System.Data.SqlClient;
using System.Threading;
using DaoLibrary;


namespace GesProDiseño.Forms.ControlUser.Base_Dibujo
{

    public partial class CUCargarListadocs : UserControl
    {

        #region Variables Globales

        public Excel.Application ExcelApp;
        public Excel.Workbook Libro;
        public Excel.Worksheet Hoja;
        public object opc = Type.Missing;
        string[,] valores = new string[100, 7];
        int cantItem, fila, codigo;
        double pesolist;
        string ruta, codigoProyecto, Descripcion, tipo, dato, planoPosicion;
        int cuenta;
        int Maximo;
        string decimalSeparator = System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
        BaseElementosSql bs = new BaseElementosSql();
        BindingSource source1 = new BindingSource();
        #endregion

        #region Variable List<> Globales
        List<descripList> partes_lista = new List<descripList>();
        List<ListadoGenPartes> datos_listado = new List<ListadoGenPartes>();
        public List<ListadoResumen> resumen = new List<ListadoResumen>();
        #endregion

        #region Constructores
        public CUCargarListadocs()
        {
            InitializeComponent();
        }

        public CUCargarListadocs(string ruta, int fila, string codigoProyecto, string Descripcion, string tipo, int codigo)
        {
            InitializeComponent();
            this.ruta = ruta;
            this.fila = fila;
            this.cuenta = fila;
            this.codigoProyecto = codigoProyecto;
            this.Descripcion = Descripcion;
            this.tipo = tipo;
            this.codigo = codigo;
            LbTipoListado.Text = tipo;
            TxtDescripcion.Text = Descripcion;
            TxtCodigo.Text = codigoProyecto;
            CargarListado(ruta, fila);
        }
        #endregion

        #region Metodos Carga Listado
        public List<ListadoGenPartes> cargar_Data_ListaMateriales(string ruta, int filas)

        {
            this.backgroundWorker1.RunWorkerAsync();
            Excel.Workbooks Libros;
            Excel.Sheets Hojas;

            ExcelApp = new Excel.Application();
            Libros = ExcelApp.Workbooks;
            Libro = Libros.Open(ruta);
            Hojas = Libro.Worksheets;
            Hoja = Hojas.get_Item(1);

            for (int i = 35; i <= filas; i++)
            {
                Maximo = i;
                string valor = Convert.ToString(Hoja.Cells[i, 4].Value);
                if (Hoja.Cells[i, 4].Value != null)
                {

                    if (valor.Equals("Tipo"))
                    {

                        double pesoNormal, pesoMasTres;
                        pesoNormal = Convert.ToDouble(Hoja.Cells[i + 1, 12].Value);
                        pesoMasTres = (Convert.ToDouble(Hoja.Cells[i + 1, 12].Value) * 3) / 100;
                        pesoMasTres = pesoMasTres + Convert.ToDouble(Hoja.Cells[i + 1, 12].Value);
                        string valorPesoNormal = pesoNormal.ToString("0.00");
                        pesoNormal = Convert.ToDouble(valorPesoNormal);
                        valorPesoNormal = pesoMasTres.ToString("0.00");
                        pesoMasTres = Convert.ToDouble(valorPesoNormal);
                        datos_listado.Add(new ListadoGenPartes(i, Convert.ToString(Hoja.Cells[i, 3].Value), Convert.ToString(Hoja.Cells[i + 1, 2].Value),
                            Convert.ToDouble(Hoja.Cells[i + 1, 4].Value), Convert.ToDouble(Hoja.Cells[i + 1, 5].Value), Convert.ToDouble(Hoja.Cells[i + 1, 6].Value),
                            Convert.ToInt32(Hoja.Cells[i + 1, 9].Value), pesoNormal, pesoMasTres,
                            Convert.ToInt32(Hoja.Cells[i, 5].Value)));

                        int cont = i + 2;
                        string valor2 = Hoja.Cells[cont, 4].Value + "";
                        string posCon = Hoja.Cells[i + 1, 2].Value + "";
                        string dato = Hoja.Cells[cont, 4].Value + "";
                        while (dato != "Tipo" && i <= filas)
                        {
                            string posicion = Hoja.Cells[cont, 2].Value + "";
                            string descripcion = Hoja.Cells[cont, 3].Value + "";
                            int valorId = bs.buscarIdPosicionMaterial(descripcion);

                            if (posicion != "" && valorId != 0)
                            {

                                double ancho;
                                double largo;
                                double area;
                                double pu;
                                //string pu2 = Hoja.Cells[cont, 8].Value;
                                if (Hoja.Cells[cont, 8].Value == null)
                                {
                                    pu = 0;
                                }
                                else
                                {
                                    pu = Convert.ToDouble(Hoja.Cells[cont, 8].Value);
                                }
                                string pu2 = pu.ToString("0.00");

                                dato = Hoja.Cells[cont, 4].Value + "";

                                if (dato != "")
                                {
                                    ancho = Convert.ToDouble(Hoja.Cells[cont, 4].Value);
                                }
                                else
                                {
                                    ancho = 0;
                                }

                                dato = Hoja.Cells[cont, 5].Value + "";

                                if (dato != "")
                                {
                                    largo = Convert.ToDouble(Hoja.Cells[cont, 5].Value);
                                }
                                else
                                {
                                    largo = 0;
                                }


                                dato = Hoja.Cells[cont, 6].Value + "";
                                if (dato != "")
                                {
                                    pu = Hoja.Cells[cont, 6].Value;
                                    pu2 = pu.ToString("0.00");
                                    //area = Convert.ToDouble(Hoja.Cells[cont, 6].Value);
                                    area = Convert.ToDouble(pu2);
                                }
                                else
                                {
                                    area = 0;
                                }

                                int cantUnid = Convert.ToInt32(Hoja.Cells[cont, 7].Value);
                                if (Hoja.Cells[cont, 8].Value == null)
                                {
                                    pu = 0;
                                }
                                else
                                {
                                    pu = Convert.ToDouble(Hoja.Cells[cont, 8].Value);
                                }
                                pu2 = pu.ToString("0.00");
                                //double pesoUnit = Convert.ToDouble(Hoja.Cells[cont, 8].Value);
                                double pesoUnit = Convert.ToDouble(pu2);


                                int cantTotal = Convert.ToInt32(Hoja.Cells[cont, 9].Value);

                                if (Hoja.Cells[cont, 10].Value == null)
                                {
                                    pu = 0;
                                }
                                else
                                {
                                    pu = Hoja.Cells[cont, 10].Value;
                                }
                                //pu = Hoja.Cells[cont, 10].Value;
                                pu2 = pu.ToString("0.00");
                                //double pesoTotal = Convert.ToDouble(Hoja.Cells[cont, 10].Value);
                                double pesoTotal = Convert.ToDouble(pu2);

                                partes_lista.Add(new descripList(i, posicion, descripcion, ancho, largo, area, cantUnid, pesoUnit, cantTotal, pesoTotal));



                            }
                            posicion = "";
                            cont += 1;
                            dato = Hoja.Cells[cont, 4].Value + "";
                        }


                    }

                }

            }
            Libros.Close();
            ExcelApp.Quit();
            ReleaseCom(ExcelApp);
            ExcelApp = null;
            dataGridView1.Visible = true;
            return datos_listado;


        }

        public void CargarListado(string direccion, int fila)
        {
            //try
            //{
            List<ListadoGenPartes> lista = cargar_Data_ListaMateriales(direccion, fila);
            dataGridView1.DataSource = lista;
            dataGridView1.Visible = true;
            TsBtResumen.Enabled = true;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                cantItem += (int)row.Cells[6].Value;

                pesolist += (double)row.Cells[7].Value;
            }

            TxtPesoListado.Text = Convert.ToString(pesolist);
            //}
            //catch
            //{

            //}
        }

        #endregion

        #region Metodo Back Segundo plano
        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                FrmProgressBar dp = new FrmProgressBar();
                int i = 0;
                dp.Show();
                while (i <= cuenta)
                {
                    //backgroundWorker1.ReportProgress(i);
                    Thread.Sleep(50);
                    dp.InformarAvance(Maximo, cuenta);
                    i += 1;
                }

                //backgroundWorker1.ReportProgress(100, "Completado");
                e.Result = true;
            }
            catch (Exception)
            {
                e.Result = false;
            }

        }

        #endregion

        #region Eventos Controles
        private void TsBtAgregarArchivo_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Seleccione un archivo";

            if (ofd.ShowDialog() == DialogResult.OK)
            {


            }
        }

        private void TsBtResumen_Click(object sender, EventArgs e)
        {
            ConexionClass ConexionClass = new ConexionClass();
            try
            {

                string senetenciaSql = @"SELECT b.Id_Material,
                                            b.Longitud,
                                            b.UndMedidad,
                                            c.Codigo,
                                            t.Nomenclatura
                                            FROM Base_Materiales_Cma AS b
                                            JOIN CalidadMateriales AS c
                                            ON b.Id_Calidad_Material=c.Id_Calidad_Material
                                            JOIN Tipo_Perfil AS t
                                            ON b.Id_Tipo_Perfil=t.Id_Tipo_Perfil
                                            WHERE b.Descripcion_CMA=@descri";


                var q = from p in partes_lista
                        group p by p.Descripcion into g
                        select new
                        {
                            g.Key,
                            Max = g.Sum(p => p.PesoTotal)


                        };



                foreach (var grp in q)
                {

                    //string dato;
                    double peso;
                    string valorPeso;

                    dato = grp.Key;
                    peso = grp.Max;

                    valorPeso = peso.ToString("0.00");
                    peso = Convert.ToDouble(valorPeso);




                    try
                    {

                        SqlCommand cmd = new SqlCommand(senetenciaSql, ConexionClass.Conexion("Conexion1"));
                        cmd.Parameters.AddWithValue("@descri", dato);
                        SqlDataReader dr;
                        ConexionClass.AbrirConexion();
                        dr = cmd.ExecuteReader();
                        if (dr.Read())
                        {

                            resumen.Add(new ListadoResumen(dr.GetInt32(0), dato, dr.GetInt32(1), dr.GetString(2), 1, peso, dr.GetString(3), dr.GetString(4)));
                        }
                        ConexionClass.CerraConexion();
                    }
                    catch (Exception)
                    {
                        ConexionClass.CerraConexion();

                    }




                }

                TabControl obj = this.Parent.Parent as TabControl;
                TabPage tb = new TabPage();
                CUListadoResumen fp = new CUListadoResumen(resumen, partes_lista, TxtCodigo.Text);
                fp.Dock = DockStyle.Fill;
                tb.Padding = new System.Windows.Forms.Padding(3);
                tb.Text = "Resumen de Materiales: " + TxtCodigo.Text;
                tb.ToolTipText = "Crear Listado de Materiales";
                tb.Controls.Add(fp);
                obj.TabPages.Add(tb);
                obj.SelectedTab = tb;
            }
            catch (Exception i)
            {
                MessageBox.Show(i.ToString());
            }
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                dataGridView2.DataSource = null;

                int fila = this.dataGridView1.CurrentRow.Index;
                int testValue1 = (int)dataGridView1[0, fila].Value;

                //int id_Posicion = Convert.ToInt32(dataGridView1.CurrentCell.Value.ToString());
                int id_Posicion = Convert.ToInt32(testValue1);

                List<descripList> filtro_data = partes_lista.FindAll(x => x.PosCon == testValue1);
                dataGridView2.DataSource = filtro_data;
                dataGridView2.Visible = true;
                LabelPosicion.Text = "Plano";
                LbPosicionEspecifica.Text = (string)dataGridView1[1, fila].Value + "";
                LbPosicionCOnjunto.Text = Convert.ToString(dataGridView1[2, fila].Value);
                planoPosicion = Convert.ToString(dataGridView1[1, fila].Value);
                LbLongitud.Text = Convert.ToString(dataGridView1[4, fila].Value);
                LbCantidadElementos.Text = Convert.ToString(dataGridView1[6, fila].Value);
                LbPesoConjunto.Text = Convert.ToString(dataGridView1[8, fila].Value);
                LbTipo.Text = Convert.ToString(dataGridView1[9, fila].Value);

                if (LbTipo.Text == "1")
                {
                    BarcodeGenerador bc = new BarcodeGenerador();
                    StringBuilder datos = new StringBuilder();
                    Bitmap bm = null;
                    datos.Append("Cód: ");
                    datos.Append(TxtCodigo.Text + "\n");
                    datos.Append("Plano: ");
                    datos.Append(planoPosicion + "\n");
                    datos.Append("Pos: ");
                    datos.Append(LbPosicionCOnjunto.Text + "\n");
                    datos.Append("Cant: ");
                    datos.Append(LbCantidadElementos.Text + "\n");
                    datos.Append("Peso: " + LbPesoConjunto.Text);
                    //MessageBox.Show(datos.ToString());
                    bm = bc.DataMatrix(datos.ToString(), 3);
                    //bm = bc.DataMatrix("www.google.com.co", 3);
                    if (bm != null)
                    {
                        PbCodeBar.Image = bm;
                    }
                }
            }
            catch
            {
            }

        }

        private void dataGridView2_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            string plano = LbPosicionEspecifica.Text;
            int fila = this.dataGridView2.CurrentRow.Index;
            string testValue1 = (string)dataGridView2[1, fila].Value;
            int posicionConjunto = (int)dataGridView2[0, fila].Value;
            //string plano = 

            foreach (var j in partes_lista)
            {
                if (j.Posicion.Equals(testValue1))
                {
                    fila = j.PosCon;
                    foreach (var h in datos_listado)
                    {
                        if (h.Id == posicionConjunto)
                        {
                            LabelPosicion.Text = "Posición";
                            LbPosicionCOnjunto.Text = h.Posicion;
                            LbPosicionEspecifica.Text = j.Posicion;
                            LbLongitud.Text = Convert.ToString(j.Largo);
                            LbCantidadElementos.Text = j.CantTotal + "";
                            LbPesoConjunto.Text = j.PesoTotal + "";
                            if (h.Tipo == 2)
                            {
                                BarcodeGenerador bc = new BarcodeGenerador();
                                StringBuilder datos = new StringBuilder();
                                Bitmap bm = null;
                                datos.Append("Cód: ");
                                datos.Append(TxtCodigo.Text + "\n");
                                datos.Append("Plano: ");
                                datos.Append(planoPosicion + "\n");
                                datos.Append("Pos: ");
                                datos.Append(LbPosicionEspecifica.Text + "\n");
                                datos.Append("Cant: ");
                                datos.Append(LbCantidadElementos.Text + "\n");
                                datos.Append("Peso: " + LbPesoConjunto.Text);
                                //MessageBox.Show(datos.ToString());
                                bm = bc.DataMatrix(datos.ToString(), 3);
                                //bm = bc.DataMatrix("www.google.com.co", 3);
                                if (bm != null)
                                {
                                    PbCodeBar.Image = bm;
                                }

                            }
                        }

                    }
                }


            }

            //if (LbTipo.Text == "2")
            //{
            //    BarcodeGenerador bc = new BarcodeGenerador();
            //    StringBuilder datos = new StringBuilder();
            //    Bitmap bm = null;
            //    datos.Append("Cód: ");
            //    datos.Append(TxtCodigo.Text + "\n");
            //    datos.Append("Plano: ");
            //    datos.Append(LbPosicionEspecifica.Text + "\n");
            //    datos.Append("Pos: ");
            //    datos.Append(LbPosicionCOnjunto.Text + "\n");
            //    datos.Append("Cant: ");
            //    datos.Append(LbCantidadElementos.Text + "\n");
            //    datos.Append("Peso: " + LbPesoConjunto.Text);
            //    //MessageBox.Show(datos.ToString());
            //    bm = bc.DataMatrix(datos.ToString(), 3);
            //    //bm = bc.DataMatrix("www.google.com.co", 3);
            //    if (bm != null)
            //    {
            //        PbCodeBar.Image = bm;
            //    }
            //}
        }


        #endregion

        #region Cerrar Office
        public void ReleaseCom(Object o)
        {
            try
            {
                System.Runtime.InteropServices.Marshal.ReleaseComObject(o);
            }
            catch (Exception)
            {

            }

            finally
            {
                o = null;
            }



        }
        #endregion

        private void BtAgregarListado_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea Ingresar el listado a la base de datos?", "Aviso", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
            {
                try
                {
                    //this.backgroundWorker1.RunWorkerAsync();
                    BaseElementosSql bs = new BaseElementosSql();
                    DateTime fecha = DateTime.Now;
                    string PESO = (TxtPesoListado.Text).Replace(".", decimalSeparator);
                    double pesoCon = Convert.ToDouble(PESO);
                    int id = bs.InsertarControlListado(codigo, fecha, fecha, LbTipoListado.Text, pesoCon);

                    for (int i = 0; i <= dataGridView1.RowCount - 1; i++)
                    {
                        string posicion = Convert.ToString(dataGridView1[2, i].Value);
                        //if (posicion.Equals("E2-CP6"))
                        //{
                        //    MessageBox.Show("");
                        //}
                        PESO = Convert.ToString(dataGridView1[3, i].Value);
                        pesoCon = Convert.ToDouble(PESO);
                        Double Ancho = pesoCon;
                        PESO = Convert.ToString(dataGridView1[4, i].Value);
                        pesoCon = Convert.ToDouble(PESO);
                        Double Longitud = pesoCon;
                        PESO = Convert.ToString(dataGridView1[5, i].Value);
                        pesoCon = Convert.ToDouble(PESO);
                        Double Area = pesoCon;
                        int Cant = Convert.ToInt32(dataGridView1[6, i].Value);
                        PESO = Convert.ToString(dataGridView1[7, i].Value);
                        pesoCon = Convert.ToDouble(PESO);
                        Double Peso = pesoCon;
                        int idTipo = Convert.ToInt32(dataGridView1[9, i].Value);
                        string plano = Convert.ToString(dataGridView1[1, i].Value);

                        int id2 = bs.InsertarListadogeneral(posicion, Ancho, Longitud, Area, Cant, Peso, idTipo, plano, id);
                        int testValue1 = (int)dataGridView1[0, i].Value;
                        List<descripList> filtro_data = partes_lista.FindAll(x => x.PosCon == testValue1);
                        dataGridView2.DataSource = filtro_data;
                        for (int j = 0; j <= dataGridView2.RowCount - 1; j++)
                        {
                            //if (posicion.Equals("E2-P63"))
                            //{
                            //    MessageBox.Show("");
                            //}
                            posicion = Convert.ToString(dataGridView2[1, j].Value);
                            string descripcion = Convert.ToString(dataGridView2[2, j].Value);
                            int idDescripcion = bs.buscarIdPosicionMaterial(descripcion);
                            PESO = Convert.ToString(dataGridView2[3, j].Value);
                            pesoCon = Convert.ToDouble(PESO);
                            Double AnchoDet = pesoCon;

                            PESO = Convert.ToString(dataGridView2[4, j].Value);
                            pesoCon = Convert.ToDouble(PESO);
                            Double LargoDet = pesoCon;

                            PESO = Convert.ToString(dataGridView2[5, j].Value);
                            pesoCon = Convert.ToDouble(PESO);
                            Double AreaDet = pesoCon;

                            int CantDet = Convert.ToInt32(dataGridView2[6, j].Value);

                            PESO = Convert.ToString(dataGridView2[7, j].Value);
                            pesoCon = Convert.ToDouble(PESO);
                            Double PesoUnDet = pesoCon;

                            int CantToDet = Convert.ToInt32(dataGridView2[8, j].Value);

                            PESO = Convert.ToString(dataGridView2[9, j].Value);
                            pesoCon = Convert.ToDouble(PESO);
                            Double PesoTotDet = pesoCon;

                            bs.InsertarDetalleListado(posicion, descripcion, AnchoDet, LargoDet, AreaDet, CantDet, PesoUnDet, CantToDet, PesoTotDet, id2);


                        }

                    }
                    MessageBox.Show("Los datos fueron ingresados correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                catch (Exception)
                {
                    MessageBox.Show("Error al ingresar los datos, contacte al administrador", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }


            }
        }

        private void TsGuardarQbar_Click(object sender, EventArgs e)
        {
            SaveFileDialog svImagen = new SaveFileDialog();
            svImagen.Filter = "JPeg Image|*.jpg|Bitmap Image|*.bmp|Gif Image|*.gif|PNG Image|*.png";
            svImagen.Title = "Guardar QBarCode";
            svImagen.FileName = LbPosicionEspecifica.Text;
            if (svImagen.ShowDialog() == DialogResult.OK)
            {
                switch (svImagen.FilterIndex)
                {
                    case 1:
                        PbCodeBar.Image.Save(svImagen.FileName, System.Drawing.Imaging.ImageFormat.Jpeg);
                        break;
                    case 2:
                        PbCodeBar.Image.Save(svImagen.FileName, System.Drawing.Imaging.ImageFormat.Bmp);
                        break;
                    case 3:
                        PbCodeBar.Image.Save(svImagen.FileName, System.Drawing.Imaging.ImageFormat.Gif);
                        break;
                    case 4:
                        PbCodeBar.Image.Save(svImagen.FileName, System.Drawing.Imaging.ImageFormat.Png);
                        break;
                }
            }
        }






    }
}
