using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using GesProDiseño.Forms.ControlUser.Base_Dibujo.Clases;
using System.Threading;
using System.Configuration;
using DaoLibrary;
using System.Data.SqlClient;

namespace GesProDiseño.Forms.ControlUser.Base_Dibujo
{
    public partial class CUListadoResumen : UserControl
    {
        #region Variables List<>
        List<ListadoResumen> datos = new List<ListadoResumen>();
        List<descripList> detalleDatos = new List<descripList>();
        List<Optimizacion> OptimizacionList = new List<Optimizacion>();
        List<BaseRetalAlmacenCma> RetalList = new List<BaseRetalAlmacenCma>();
        List<MaterialUtilizacion> MaterialesList = new List<MaterialUtilizacion>();

        #endregion

        #region Variables Globales
        string pos_especifica, descripcion, nomenclatura, codigo;
        int pos_lista, cant, longitudMaterial, ID_material, longMili, contador = 0, idOpti, idReta, IdMate,
            cantTotal = 0, canTotalItems, Maximo, restaRetal, despedicioElemento, maxMaterial, tramo1, tramo2, contadorPrueba = 0;
        int[] datoRetal = new int[5];
        bool oktramo1 = false, oktramo2 = false;
        BaseElementosSql bs = new BaseElementosSql();

        #endregion

        #region Constructores

        public CUListadoResumen()
        {
            InitializeComponent();
        }

        public CUListadoResumen(List<ListadoResumen> datos, List<descripList> detalleDatos, string codigo) : this()

        {
            this.datos = datos;
            this.detalleDatos = detalleDatos;
            this.codigo = codigo;
            TxtCodigo.Text = codigo;
            List<ListadoResumen> datos_finales = new List<ListadoResumen>();
            datos_finales = datos.OrderBy(x => x.Descripcion).ToList();
            dataGridView1.DataSource = datos_finales;
            //cargar_datosRetalAlmacen();
        }

        #endregion

        #region Eventos Controles
        #region Datagrid
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView2.DataSource = null;
            int fila = this.dataGridView1.CurrentRow.Index;
            string testValue1 = (string)dataGridView1[1, fila].Value;
            int idElemento = bs.buscarIdPosicionMaterial(testValue1);
            List<descripList> filtro_data = detalleDatos.FindAll(x => x.Descripcion == testValue1);
            dataGridView2.DataSource = filtro_data.OrderByDescending(x => x.Largo).ToList();
        }
        #endregion

        #region ToolStrip
        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            this.backgroundWorker1.RunWorkerAsync();
            int borraLIstRetal = OptimizacionList.Count + 1;
            OptimizacionList.RemoveAll(x => x.Id_utilizacion < borraLIstRetal);

            for (int d1 = 0; d1 <= dataGridView1.RowCount - 1; d1++)
            {
                Maximo = d1;
                string valorData;
                int fila = (int)dataGridView1[2, d1].Value;

                if (fila >= 6)
                {
                    dataGridView2.DataSource = null;
                    valorData = (string)dataGridView1[1, d1].Value;
                    //int idElemento = bs.buscarIdPosicionMaterial(valorData);
                    List<descripList> filtro_data = detalleDatos.FindAll(x => x.Descripcion == valorData);
                    dataGridView2.DataSource = filtro_data.OrderByDescending(x => x.Largo).ToList();


                    for (int p = 0; p <= dataGridView2.RowCount - 1; p++)
                    {

                        int final = dataGridView2.RowCount - 1;

                        pos_lista = (int)dataGridView2[0, p].Value;
                        pos_especifica = (string)dataGridView2[1, p].Value;
                        descripcion = (string)dataGridView2[2, p].Value;
                        longitudMaterial = Convert.ToInt32(dataGridView2[4, p].Value);
                        cant = Convert.ToInt32(dataGridView2[8, p].Value);

                        string dato_posicion = Convert.ToString(dataGridView1[1, contador].Value);
                        while (dato_posicion != descripcion)
                        {
                            contador += 1;
                            dato_posicion = Convert.ToString(dataGridView1[1, contador].Value);
                        }
                        ID_material = (int)dataGridView1[0, contador].Value;
                        longMili = (int)dataGridView1[2, contador].Value;
                        contador = 0;

                        if (longMili == 6)
                        {
                            longMili = 6000;
                        }
                        if (longMili == 12)
                        {
                            longMili = 12000;
                        }



                        for (int k = 0; k <= cant - 1; k++)
                        {
                            //if (ID_material == 731)
                            //{
                            //    MessageBox.Show("");
                            //}

                            switch (longMili)
                            {
                                case 12000:
                                    despedicioElemento = 120;
                                    longMili = longMili - despedicioElemento;
                                    optimizarXDoce();
                                    break;
                                case 6000:
                                    despedicioElemento = 50;
                                    longMili = longMili - despedicioElemento;

                                    if (longitudMaterial > 6000)
                                    {
                                        optimizarXSeis(longitudMaterial);

                                    }
                                    if (longitudMaterial < 6000)
                                    {
                                        optimizarXDoce();
                                    }
                                    break;

                            }

                            datoRetal[0] = 0;
                            datoRetal[1] = 0;
                            datoRetal[2] = 0;
                            datoRetal[3] = 0;
                            datoRetal[4] = 0;
                            cantTotal = 0;
                            int contadorRetal = 0;
                            for (int j = 0; j <= RetalList.Count - 1; j++)
                            {
                                RetalList[j].Id_Retal = contadorRetal;
                                contadorRetal += 1;
                            }

                        }

                        cant = 0;

                    }

                }

            }

            TabControl obj = this.Parent.Parent as TabControl;
            TabPage tb = new TabPage();
            CUOptimizacion fp = new CUOptimizacion(OptimizacionList, RetalList, codigo);
            fp.Dock = DockStyle.Fill;
            tb.BackColor = System.Drawing.Color.DimGray;
            tb.Padding = new System.Windows.Forms.Padding(3);
            tb.Text = "Ocl : " + codigo;
            tb.ToolTipText = "Resumen de Materiales";
            //tb.Padding = new System.Windows.Forms.Padding(3);
            //tb.Size = new System.Drawing.Size(841, 566);
            //tb.Location = new System.Drawing.Point(4, 24);
            tb.Controls.Add(fp);
            obj.TabPages.Add(tb);
            obj.SelectedTab = tb;
        }
        #endregion
        #endregion

        #region Metodos
        #region Metodo existencia retal
        public int[] datosExistenciaRetal(int longitudMate, int idMaterial)
        {

            BaseRetalAlmacenCma buscarRetal = RetalList.Find(
                delegate (BaseRetalAlmacenCma rt)
                {
                    datoRetal[0] = rt.Id_Retal;
                    datoRetal[1] = rt.Id_Material;
                    datoRetal[2] = rt.Id_MaterialUtilizado;
                    datoRetal[3] = rt.Longitud;
                    datoRetal[4] = rt.CodigoAlmacen;
                    return rt.Longitud >= longitudMate && rt.Id_Material == idMaterial;

                }
                );
            if (buscarRetal == null)
            {
                datoRetal[0] = 0;
                datoRetal[1] = 0;
                datoRetal[2] = 0;
                datoRetal[3] = 0;
                datoRetal[4] = 0;
            }

            return datoRetal;
        }
        #endregion
        #region Metodo Existencia vigas
        public int[] datosExistenciaRetVigas(int idMaterial)
        {

            var q = from p in RetalList
                    group p by p.Id_Material into g
                    where g.Key == idMaterial
                    select new
                    {
                        g.Key,
                        MaxLongitud = g.Max(p => p.Longitud)
                    };

            foreach (var h in q)
            {
                maxMaterial = h.MaxLongitud;
                int key = h.Key;
            }


            BaseRetalAlmacenCma buscarRetal = RetalList.Find(
                delegate (BaseRetalAlmacenCma rt)
                {

                    datoRetal[0] = rt.Id_Retal;
                    datoRetal[1] = rt.Id_Material;
                    datoRetal[2] = rt.Id_MaterialUtilizado;
                    datoRetal[3] = rt.Longitud;
                    datoRetal[4] = rt.CodigoAlmacen;

                    return rt.Longitud >= maxMaterial && rt.Id_Material == idMaterial;


                }
                );
            if (buscarRetal == null)
            {
                datoRetal[0] = 0;
                datoRetal[1] = 0;
                datoRetal[2] = 0;
                datoRetal[3] = 0;
                datoRetal[4] = 0;
            }

            return datoRetal;
        }
        #endregion
        #region Metodo sumar_registros
        public int sumar_registros()
        {

            foreach (var grp in detalleDatos)
            {
                if (grp.PosCon != 902)
                    canTotalItems += grp.CantTotal;
            }

            return canTotalItems;
        }
        #endregion
        #region Metodo Ultimo registro
        public int ultimo_registros(int codigoMaterial)
        {
            foreach (var grp in MaterialesList)
            {
                if (codigoMaterial == grp.IdCodMaterial)
                    cantTotal += 1;
            }

            return cantTotal;
        }
        #endregion
        #region Optimizacion x 12
        public void optimizarXDoce()
        {
            //if (ID_material == 731)
            //{
            //    contadorPrueba += 1;
            //    if (contadorPrueba == 7)
            //    {
            //        MessageBox.Show("");
            //    }
            //}
            if (tipoPerfil(ID_material).Equals("L"))
            {
                datosExistenciaRetal(longitudMaterial, ID_material);
            }
            else
            {
                datosExistenciaRetVigas(ID_material);
            }


            if (datoRetal[3] != 0 && datoRetal[1] != 0 && datoRetal[2] != 0)
            {

                RetalList.RemoveAll(X => X.Id_Retal == datoRetal[0] &&
                     X.Id_Material == datoRetal[1] &&
                      X.Id_MaterialUtilizado == datoRetal[2] &&
                       X.Longitud == datoRetal[3] && X.CodigoAlmacen == datoRetal[4]);
                idOpti = OptimizacionList.Count + 1;
                //IdMate = ultimo_registros(ID_material) + 1;
                //if (longitudMaterial > datoRetal[3] && datoRetal[3] > 1000)
                if (longitudMaterial > datoRetal[3])
                {
                    int restante = longitudMaterial - datoRetal[3];

                    OptimizacionList.Add(new Optimizacion(idOpti, datoRetal[1], pos_especifica, descripcion, datoRetal[2], 1, datoRetal[3], datoRetal[4]));
                    IdMate = ultimo_registros(ID_material) + 1;
                    MaterialesList.Add(new MaterialUtilizacion(IdMate, ID_material, longMili));

                    OptimizacionList.Add(new Optimizacion(idOpti + 1, datoRetal[1], pos_especifica, descripcion, IdMate, 1, restante, datoRetal[4]));
                    restaRetal = longMili - restante;
                    if (restaRetal > 0)
                    {
                        idReta = RetalList.Count + 1;
                        RetalList.Add(new BaseRetalAlmacenCma(idReta, datoRetal[1], descripcion, IdMate, restaRetal, datoRetal[4]));
                    }

                }

                else
                {

                    OptimizacionList.Add(new Optimizacion(idOpti, datoRetal[1], pos_especifica, descripcion, datoRetal[2], 1, longitudMaterial, datoRetal[4]));
                    //IdMate = ultimo_registros(ID_material) + 1;
                    //MaterialesList.Add(new MaterialUtilizacion(IdMate, ID_material, longMili));
                    restaRetal = datoRetal[3] - longitudMaterial;
                    if (restaRetal > 0)
                    {
                        idReta = RetalList.Count + 1;
                        RetalList.Add(new BaseRetalAlmacenCma(idReta, datoRetal[1], descripcion, datoRetal[2], restaRetal, datoRetal[4]));
                    }
                }



            }
            else
            {
                IdMate = ultimo_registros(ID_material) + 1;
                MaterialesList.Add(new MaterialUtilizacion(IdMate, ID_material, longMili));
                restaRetal = longMili - longitudMaterial;
                idOpti = OptimizacionList.Count + 1;
                OptimizacionList.Add(new Optimizacion(idOpti, ID_material, pos_especifica, descripcion, IdMate, 1, longitudMaterial, datoRetal[4]));
                if (restaRetal > 0)
                {
                    idReta = RetalList.Count + 1;
                    RetalList.Add(new BaseRetalAlmacenCma(idReta, ID_material, descripcion, IdMate, restaRetal, datoRetal[4]));
                }
            }
            cantTotal = 0;
            longMili = 12000;
        }
        #endregion
        #region optimizacion x 6
        public void optimizarXSeis(int longitudTramo)
        {
            //datosExistenciaRetVigas(ID_material);
            //if (IdMate == 731)
            //{
            //    MessageBox.Show("");
            //}


            if (datoRetal[3] != 0 && datoRetal[1] != 0 && datoRetal[2] != 0 && datoRetal[3] > 1000)
            {

                tramo1 = datoRetal[3];

                if (tramo1 <= 6000 && tramo1 > 1000)
                {
                    RetalList.RemoveAll(X => X.Id_Retal == datoRetal[0] &&
                         X.Id_Material == datoRetal[1] &&
                          X.Id_MaterialUtilizado == datoRetal[2] &&
                           X.Longitud == datoRetal[3] && X.CodigoAlmacen == datoRetal[4]);
                    idOpti = OptimizacionList.Count + 1;
                    OptimizacionList.Add(new Optimizacion(idOpti, datoRetal[1], pos_especifica, descripcion, datoRetal[2], 1, datoRetal[3], datoRetal[4]));
                    oktramo1 = true;
                    //restaRetal = datoRetal[3] - tramo1;
                    //if (restaRetal > 0)
                    //{
                    //    idReta = RetalList.Count + 1;
                    //    RetalList.Add(new Retal(idReta, ID_material, descripcion, IdMate, longMili - restaRetal));
                    //}
                }

                datosExistenciaRetVigas(ID_material);
                tramo2 = longitudTramo - tramo1;

                if (datoRetal[3] != 0 && datoRetal[1] != 0 && datoRetal[2] != 0 && datoRetal[3] > 1000)
                {
                    if (tramo2 <= 6000 && tramo2 > 1000)
                    {
                        RetalList.RemoveAll(X => X.Id_Retal == datoRetal[0] &&
                             X.Id_Material == datoRetal[1] &&
                              X.Id_MaterialUtilizado == datoRetal[2] &&
                               X.Longitud == datoRetal[3]);
                        idOpti = OptimizacionList.Count + 1;
                        OptimizacionList.Add(new Optimizacion(idOpti, datoRetal[1], pos_especifica, descripcion, datoRetal[2], 1, tramo2, datoRetal[4]));
                        oktramo2 = true;
                    }
                    restaRetal = datoRetal[3] - tramo2;
                    if (restaRetal > 0)
                    {
                        idReta = RetalList.Count + 1;
                        RetalList.Add(new BaseRetalAlmacenCma(idReta, ID_material, descripcion, IdMate, longMili - restaRetal, datoRetal[4]));
                    }
                }
                else
                {
                    IdMate = ultimo_registros(ID_material) + 1;
                    MaterialesList.Add(new MaterialUtilizacion(IdMate, ID_material, longMili));
                    idOpti = OptimizacionList.Count + 1;
                    OptimizacionList.Add(new Optimizacion(idOpti, ID_material, pos_especifica, descripcion, IdMate, 1, tramo2, datoRetal[4]));
                    restaRetal = longMili - tramo2;
                    if (restaRetal > 0)
                    {
                        idReta = RetalList.Count + 1;
                        RetalList.Add(new BaseRetalAlmacenCma(idReta, ID_material, descripcion, IdMate, restaRetal, 0));
                    }
                    oktramo2 = true;
                }
            }

            else
            {
                tramo1 = 6000;
                cantTotal = 0;
                IdMate = ultimo_registros(ID_material) + 1;
                MaterialesList.Add(new MaterialUtilizacion(IdMate, ID_material, longMili));
                idOpti = OptimizacionList.Count + 1;
                OptimizacionList.Add(new Optimizacion(idOpti, ID_material, pos_especifica, descripcion, IdMate, 1, tramo1, datoRetal[4]));
                restaRetal = 0;
                oktramo1 = true;
            }


            if (oktramo2 == false)
            {

                datosExistenciaRetVigas(ID_material);
                tramo2 = longitudTramo - tramo1;

                if (datoRetal[3] != 0 && datoRetal[1] != 0 && datoRetal[2] != 0 && datoRetal[3] > 1000)
                {
                    if (tramo2 <= 6000 && tramo2 > 1000)
                    {
                        RetalList.RemoveAll(X => X.Id_Retal == datoRetal[0] &&
                             X.Id_Material == datoRetal[1] &&
                              X.Id_MaterialUtilizado == datoRetal[2] &&
                               X.Longitud == datoRetal[3]);
                        idOpti = OptimizacionList.Count + 1;
                        OptimizacionList.Add(new Optimizacion(idOpti, datoRetal[1], pos_especifica, descripcion, datoRetal[2], 1, tramo2, datoRetal[4]));
                        restaRetal = longMili - tramo2;
                        if (restaRetal > 0)
                        {
                            idReta = RetalList.Count + 1;
                            RetalList.Add(new BaseRetalAlmacenCma(idReta, ID_material, descripcion, IdMate, longMili - restaRetal, datoRetal[4]));
                        }

                    }
                }
                else
                {
                    if (longitudMaterial == 12000)
                    {
                        tramo2 = 6000;
                    }
                    cantTotal = 0;
                    IdMate = ultimo_registros(ID_material) + 1;
                    MaterialesList.Add(new MaterialUtilizacion(IdMate, ID_material, longMili));
                    idOpti = OptimizacionList.Count + 1;
                    OptimizacionList.Add(new Optimizacion(idOpti, ID_material, pos_especifica, descripcion, IdMate, 1, tramo2, datoRetal[4]));
                    restaRetal = longMili - tramo2;
                    if (restaRetal > 0)
                    {
                        idReta = RetalList.Count + 1;
                        RetalList.Add(new BaseRetalAlmacenCma(idReta, ID_material, descripcion, IdMate, restaRetal, 0));
                    }
                }

            }

            oktramo1 = false;
            oktramo2 = false;
            longMili = 6000;
        }
        #endregion
        #endregion

        #region Consultas sql
        #region cargar_datosRetalAlmacen
        public void cargar_datosRetalAlmacen()
        {
            string consultaSql = @"select r.id, r.id_material, b.Descripcion_CMA, r.longitud, t.Nomenclatura
                                            from Retal_Almacen AS r
                                            JOIN Base_Materiales_Cma AS b
                                            ON r.id_material=b.Id_Material
                                            JOIN Tipo_Perfil as t
                                            ON b.Id_Tipo_Perfil=t.Id_Tipo_Perfil";

            int conRetal = 1;
            ConexionClass ConexionClass = new ConexionClass();


            SqlCommand cmd = new SqlCommand(consultaSql, ConexionClass.Conexion("Conexion1"));
            ConexionClass.AbrirConexion();
            SqlDataReader dr;
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {

                RetalList.Add(new BaseRetalAlmacenCma(conRetal, dr.GetInt32(1), dr.GetString(2), 0, dr.GetInt32(3), dr.GetInt32(0)));
                conRetal += 1;

            }

        }
        #endregion
        #region Tipo Perfil
        public string tipoPerfil(int idRetal)
        {

            string consultaSql = @"select t.Nomenclatura
                                    from Base_Materiales_Cma as b
                                    JOIN Tipo_Perfil AS t
                                    ON t.Id_Tipo_Perfil=b.Id_Tipo_Perfil
                                    where b.Id_Material=@id";

            ConexionClass ConexionClass = new ConexionClass();


            SqlCommand cmd = new SqlCommand(consultaSql, ConexionClass.Conexion("Conexion1"));

            cmd.Parameters.AddWithValue("@id", idRetal);
            ConexionClass.AbrirConexion();
            SqlDataReader dr;
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                nomenclatura = dr.GetString(0);
            }



            return nomenclatura;
        }
        #endregion

        #endregion

        #region Back segundo Plano
        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                FrmProgressBar dp = new FrmProgressBar();
                int i = 0;
                int cuenta = sumar_registros();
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


    }

}


