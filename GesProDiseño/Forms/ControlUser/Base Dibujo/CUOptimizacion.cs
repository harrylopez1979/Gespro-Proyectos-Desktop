using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using GesProDiseño.Forms.ControlUser.Base_Dibujo.Clases;
using GesProDiseño.Forms.Principal;
using System.Configuration;
using System.Data.SqlClient;
using DaoLibrary;



namespace GesProDiseño.Forms.ControlUser.Base_Dibujo
{
    public partial class CUOptimizacion : UserControl
    {
        #region List<> Variables
        List<Optimizacion> listOpti = new List<Optimizacion>();
        List<Optimizacion> listOptiFil = new List<Optimizacion>();
        List<BaseRetalAlmacenCma> retal = new List<BaseRetalAlmacenCma>();
        #endregion

        #region variables Globales
        int cantAcumulada;
        string[] datoOpti = new string[7];
        int id, idMa, idMaUti, cant, longi, cont, o = 0, idPosicio, codAlmacen, barra, codMaterial, retalBarra;
        string posicion, descri, codigo;
        string nombreGrupo;
        int[] DatosLon = new int[3];
        ListViewItem item;
        #endregion

        #region Contructores
        public CUOptimizacion()
        {
            InitializeComponent();
        }

        public CUOptimizacion(List<Optimizacion> opti, List<BaseRetalAlmacenCma> retal, string codigo) : this()
        {
            this.codigo = codigo;
            this.listOpti = opti;
            this.retal = retal;

        }
        #endregion

        #region Eventos Controles
        #region Formulario
        private void CUOptimizacion_Load(object sender, EventArgs e)
        {

            agrupar_retal();
            agrupar_esquema();
        }
        #endregion

        #region ListView
        private void listView1_MouseDown(object sender, MouseEventArgs e)
        {
            item = listView1.GetItemAt(e.X, e.Y);
        }
        #endregion

        #region ToolSrip
        private void optimizarPorBarraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (item != null)
            {
                codMaterial = Convert.ToInt32(item.SubItems[1].Text);
                barra = Convert.ToInt32(item.SubItems[3].Text);
            }

            List<Optimizacion> listOptiBarra = new List<Optimizacion>();
            foreach (var k in listOptiFil)
            {
                if (k.Id_material == codMaterial && k.Id_Material_Utilizado == barra)
                {
                    listOptiBarra.Add(new Optimizacion(k.Id_utilizacion, k.Id_material, k.Pos_especifica, k.Descripcion, k.Id_Material_Utilizado, k.Cantidad, k.Longitud, k.CodigoAlmacen));
                }


            }



            foreach (var h in retal)
            {
                if (h.Id_Material == codMaterial && h.Id_MaterialUtilizado == barra)
                {
                    retalBarra = h.Longitud;
                }
            }


            CUOptimizacionBarra cu = new CUOptimizacionBarra(listOptiBarra, retalBarra, codigo);
            SplitContainer sp = this.Parent.Parent.Parent.Parent.Parent.Parent as SplitContainer;
            sp.Panel2.Controls.Clear();
            cu.Dock = DockStyle.Fill;
            cu.BackColor = System.Drawing.Color.White;
            sp.Panel2.Controls.Add(cu);
            sp.SplitterDistance = 35;
            retalBarra = 0;

        }
        #endregion
        #endregion

        #region metodos
        public void agrupar_retal()
        {
            var agrupar = retal.GroupBy(datos => datos.Descripcion);
            listView2.Items.Clear();
            string group = "";
            ListViewGroup g = new ListViewGroup();

            foreach (var p in agrupar)
            {
                if (p.Key.ToString() != group)
                {
                    g = new ListViewGroup(p.Key.ToString());
                    group = p.Key.ToString();
                    listView2.Groups.Add(g);
                }

                foreach (var d in p)
                {
                    //int c = 0;
                    ListViewItem item = new ListViewItem("");
                    item.SubItems.Add(d.Id_Retal.ToString());
                    item.SubItems.Add(d.Id_Material.ToString());
                    item.SubItems.Add(d.Id_MaterialUtilizado.ToString());
                    item.SubItems.Add(d.Longitud.ToString());
                    item.SubItems.Add(d.CodigoAlmacen.ToString());
                    item.Group = g;
                    listView2.Items.Add(item);

                }

            }
        }
        public void agrupar_esquema()
        {
            ObtenerItem();

            var agrupar = listOptiFil.GroupBy(datos => datos.Descripcion);
            listView1.Items.Clear();
            string group = "";
            ListViewGroup g = new ListViewGroup();

            foreach (var p in agrupar)
            {
                if (p.Key.ToString() != group)
                {
                    g = new ListViewGroup(p.Key.ToString());
                    group = p.Key.ToString();
                    listView1.Groups.Add(g);
                }

                var m = p.OrderBy(j => j.Id_Material_Utilizado).ToList();

                //var e = m.(s => s.Pos_especifica).ToList();

                foreach (var d in m)
                {
                    //int c = 0;
                    ListViewItem item = new ListViewItem(d.Id_utilizacion.ToString());
                    //if (d.Longitud == 6000)
                    //{
                    //    item.BackColor = Color.YellowGreen;
                    //}
                    //item.BackColor = Color.RoyalBlue;
                    item.SubItems.Add(d.Id_material.ToString());
                    item.SubItems.Add(d.Pos_especifica.ToString());
                    item.SubItems.Add(d.Id_Material_Utilizado.ToString());
                    item.SubItems.Add(d.Cantidad.ToString());
                    item.SubItems.Add(d.Longitud.ToString());
                    item.SubItems.Add(d.CodigoAlmacen.ToString());
                    item.Group = g;
                    listView1.Items.Add(item);

                }



            }
        }
        public void datosExistenciaRetal(int id, int idMa, string posicion, string descri, int idMaUti, int cant, int longi, int codAlma)
        {
            int cont;

            //Optimizacion datoOptimi = listOptiFil.Find(
            //    delegate(Optimizacion rt)
            //    {
            //        return rt.Pos_especifica == posicion && rt.Id_Material_Utilizado == idMaUti;
            //    }
            //    );

            bool siEsta = saberEsta(posicion, idMaUti);

            if (siEsta == false)
            {
                cont = listOptiFil.Count();
                listOptiFil.Add(new Optimizacion(cont, idMa, posicion, descri, idMaUti, cant, longi, codAlma));
            }
            else
            {
                int cantidMCanti = cant + 1;
                listOptiFil.RemoveAll(X => X.Pos_especifica == posicion && X.Id_Material_Utilizado == idMaUti);
                cont = listOptiFil.Count();
                listOptiFil.Add(new Optimizacion(cont, idMa, posicion, descri, idMaUti, cantAcumulada + 1, longi, codAlma));
                cantAcumulada = 0;
            }

        }
        public bool saberEsta(string pos, int id)
        {
            int contador = 0;
            foreach (var h in listOptiFil)
            {

                if (h.Pos_especifica.Equals(pos) && h.Id_Material_Utilizado == id)
                {
                    cantAcumulada = h.Cantidad;
                    contador += 1;
                }
            }
            if (contador > 0)
                return true;
            else
                return false;

        }
        public void ObtenerItem()
        {
            foreach (var j in listOpti)
            {


                posicion = j.Pos_especifica;

                idMaUti = Convert.ToInt32(j.Id_Material_Utilizado);
                longi = Convert.ToInt32(j.Longitud);

                if (validarPosicion(posicion, idMaUti, longi) == true)
                {
                }
                else
                {
                    id = j.Id_utilizacion;
                    idMa = j.Id_material;
                    descri = j.Descripcion;
                    codAlmacen = j.CodigoAlmacen;

                    cant = sumarItem(posicion, idMaUti, longi);
                    cont = listOptiFil.Count();
                    listOptiFil.Add(new Optimizacion(cont, idMa, posicion, descri, idMaUti, cant, longi, codAlmacen));


                }


                contado = 0;
                sumaItem = 0;

            }
        }
        int contado;
        public bool validarPosicion(string posi, int idMaUtili, int longitud)
        {

            for (int i = 0; i <= listOptiFil.Count - 1; i++)
            {
                string pos = listOptiFil[i].Pos_especifica;
                int idMate = Convert.ToInt32(listOptiFil[i].Id_Material_Utilizado);
                int longg = Convert.ToInt32(listOptiFil[i].Longitud);
                if (pos.Equals(posi) && idMate == idMaUtili && longg == longitud)
                {
                    contado += 1;
                }
            }

            if (contado > 0)
                return true;
            else
                return false;


        }
        int sumaItem;
        public int sumarItem(string posicion, int idMaterial, int longitud)
        {
            for (int i = 0; i <= listOpti.Count - 1; i++)
            {
                string pos = listOpti[i].Pos_especifica;
                int idMate = Convert.ToInt32(listOpti[i].Id_Material_Utilizado);
                int longg = Convert.ToInt32(listOpti[i].Longitud);
                if (pos.Equals(posicion) && idMate == idMaterial && longg == longitud)
                {
                    sumaItem += 1;
                }
            }


            return sumaItem;
        }
        private void optimizarGeneralToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (item != null)
            {
                nombreGrupo = item.SubItems[1].Text;


            }

            o = Convert.ToInt32(nombreGrupo);

            var resultado = listOptiFil.FindLast(
                 delegate (Optimizacion lt)
                 {
                     idPosicio = lt.Id_material;
                     nombreGrupo = lt.Descripcion;
                     return o == lt.Id_material;
                 });

            consultasParametrosCorte(nombreGrupo);
            SplitContainer sp = this.Parent.Parent.Parent.Parent.Parent.Parent as SplitContainer;
            sp.Panel2.Controls.Clear();
            CUDibujo fp = new CUDibujo(listOptiFil, nombreGrupo, DatosLon[2], DatosLon[0], idPosicio);
            fp.Dock = DockStyle.Fill;
            fp.BackColor = System.Drawing.Color.White;
            sp.Panel2.Controls.Add(fp);
            sp.SplitterDistance = 35;

        }

        #endregion

        #region Consultas sql
        public void consultasParametrosCorte(string material)
        {
            int[] datos = new int[2];
            string senetenciaSql = @"select  p.Despunte, p.EspesorDeCorte , b.Longitud
                                                from ParametrosCorte AS p
                                                JOIN Base_Materiales_Cma AS b
                                                ON b.id_Corte=p.id_Corte 
                                                where b.Descripcion_CMA=@descri";

            ConexionClass ConexionClass = new ConexionClass();


            SqlCommand cmd = new SqlCommand(senetenciaSql, ConexionClass.Conexion("Conexion1"));
            cmd.Parameters.AddWithValue("@descri", material);
            ConexionClass.AbrirConexion();
            SqlDataReader dr;
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                DatosLon[0] = dr.GetInt32(0);
                DatosLon[1] = dr.GetInt32(1);
                DatosLon[2] = dr.GetInt32(2);

            }

        }

        #endregion

    }
}
