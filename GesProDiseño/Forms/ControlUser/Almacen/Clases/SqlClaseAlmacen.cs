using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using System.Data.SqlClient;
using GesProDiseño.Forms.ControlUser.Base_Dibujo.Clases;
using System.Windows.Forms;
using DaoLibrary;

namespace GesProDiseño.Forms.ControlUser.Almacen.Clases
{
    class SqlClaseAlmacen
    {

        #region  Variables Globales

        string sentenciaSql;
        int[] parametros = new int[4];
        bool empalme;
        #endregion

        #region List<> Variables
        List<descripList> listadoResumen = new List<descripList>();
        List<ListadoResumen> resumen = new List<ListadoResumen>();
        List<BaseRetalAlmacen> retal = new List<BaseRetalAlmacen>();
        List<Optimizacion> Optimiza = new List<Optimizacion>();
        List<BaseRetalAlmacenCma> RetalList = new List<BaseRetalAlmacenCma>();
        #endregion

        #region Cargar Lista de partes

        public List<ControlListados> CargarList(string estado)
        {
            List<ControlListados> listadoAlmacen = new List<ControlListados>();
            sentenciaSql = @"select * from Control_Listados  where estado=@est";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@est", estado);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    listadoAlmacen.Add(new ControlListados(dr.GetInt32(0), dr.GetInt32(1), dr.GetDateTime(2), dr.GetDateTime(3), dr.GetString(4), dr.GetDouble(5)));
                }

            }
            catch (Exception)
            {
                MessageBox.Show("Error al realizar la consulta, consulte con el admistrador", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            finally
            {

                ConexionClass.CerraConexion();

            }


            return listadoAlmacen;
        }




        public List<descripList> ObtenerResumen(int idElemento)
        {
            sentenciaSql = @"Select d.Id_Destalle,
                                    d.Posicion,
                                    d.Descripcion,
                                    d.Ancho,
                                    d.Largo,
                                    d.Area,
                                    d.CantUni,
                                    d.PesoUni,
                                    d.CantTotal,
                                    d.PesoTotal,
                                    d.Id_Elemento
                                    FROM Detalle_Listado AS d
                                    JOIN  Listado_general_Partes AS l
                                    ON l.Id_Elemento=d.Id_Elemento
                                    JOIN Control_Listados AS c
                                    ON c.Id_Listado=l.Id_Listado
                                    WHERE c.Id_Listado=@id";

            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", idElemento);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    string descripcionMaterial = buscarDescripcionMaterial(dr.GetInt32(2));
                    listadoResumen.Add(new descripList(dr.GetInt32(0), dr.GetString(1), descripcionMaterial, dr.GetDouble(3), dr.GetDouble(4), dr.GetDouble(5), dr.GetInt32(6),
                        dr.GetDouble(7), dr.GetInt32(8), dr.GetDouble(9), dr.GetInt32(10)));
                }
                ConexionClass.CerraConexion();

            }
            catch
            {
                MessageBox.Show("Error al realizar la consulta, consulte con el admistrador", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {

                ConexionClass.CerraConexion();

            }
            return listadoResumen;

        }


        #region metodoObtenerListado
        public List<ListadoResumen> ObtenerListado(List<descripList> listaGeneral)
        {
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


                var q = from p in listaGeneral
                        group p by p.Descripcion into g
                        select new
                        {
                            g.Key,
                            Max = g.Sum(p => p.PesoTotal),
                            Cant = g.Sum(p => p.CantTotal)
                        };



                foreach (var grp in q)
                {

                    //string dato;
                    int cant;
                    double peso;
                    string valorPeso;
                    string dato;

                    dato = grp.Key;
                    peso = grp.Max;
                    cant = grp.Cant;

                    valorPeso = peso.ToString("0.00");
                    peso = Convert.ToDouble(valorPeso);


                    ConexionClass ConexionClass = new ConexionClass();

                    try
                    {

                        SqlCommand cmd = new SqlCommand(senetenciaSql, ConexionClass.Conexion("Conexion1"));
                        cmd.Parameters.AddWithValue("@descri", dato);
                        SqlDataReader dr;
                        ConexionClass.AbrirConexion();
                        dr = cmd.ExecuteReader();
                        if (dr.Read())
                        {

                            resumen.Add(new ListadoResumen(dr.GetInt32(0), dato, dr.GetInt32(1), dr.GetString(2), cant, peso, dr.GetString(3), dr.GetString(4)));
                        }
                        ConexionClass.CerraConexion();
                    }
                    catch (Exception)
                    {
                        ConexionClass.CerraConexion();

                    }


                }

            }
            catch (Exception i)
            {
                MessageBox.Show(i.ToString());
            }

            return resumen;
        }
        #endregion
        #endregion


        #region esquema Corte
        //public List<Optimizacion> esquemaCorteResumen(List<descripList> ls, List<ListadoResumen> res)
        //{

        //    foreach (var j in res)
        //    {
        //        ObtenerParametros(j.Referencia);
        //        if (parametros[2] > 6000)
        //        {
        //            foreach(var m in ls)
        //            {
        //                string descripcion = buscarDescripcionMaterial(j.Referencia);
        //                if(m.Descripcion.Equals(descripcion))
        //                {
        //                    double longitud = m.Largo;

        //                }
        //            }
        //        }
        //    }

        //}

        public void obtenerRetal(string descripcion, double longitud)
        {

            foreach (var p in RetalList)
            {

            }
        }


        public void cargar_datosRetalAlmacen()
        {
            string consultaSql = @"select r.id, 
                                            r.id_material, 
                                            b.Descripcion_CMA, 
                                            r.longitud, 
                                            t.Nomenclatura
                                            from Retal_Almacen AS r
                                            JOIN Base_Materiales_Cma AS b
                                            ON r.id_material=b.Id_Material
                                            JOIN Tipo_Perfil as t
                                            ON b.Id_Tipo_Perfil=t.Id_Tipo_Perfil";

            int conRetal = 1;
            ConexionClass ConexionClass = new ConexionClass();
            ConexionClass.AbrirConexion();
            SqlCommand cmd = new SqlCommand(consultaSql, ConexionClass.Conexion("Conexion1"));
            SqlDataReader dr;
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {

                RetalList.Add(new BaseRetalAlmacenCma(conRetal, dr.GetInt32(1), dr.GetString(2), 0, dr.GetInt32(3), dr.GetInt32(0)));
                conRetal += 1;

            }


        }

        #endregion



        #region Seentencias sql
        public string buscarDescripcionMaterial(int id)
        {
            sentenciaSql = @"select Descripcion_CMA FROM Base_Materiales_Cma WHERE Id_Material=@id";
            string descripcion = String.Empty;
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", id);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    descripcion = dr.GetString(0);
                }

            }
            catch
            {
                MessageBox.Show("Error de base de datos, contacte al adminsitrador", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ConexionClass.CerraConexion();

            }

            return descripcion;

        }

        public string ObtenerCodigoProyecto(int codigo)
        {
            string codigoletras = "";
            sentenciaSql = @"select CodigoLetras from Proyectos  where Id_Proyecto=@id";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", codigo);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    codigoletras = dr.GetString(0);
                }

            }
            catch (Exception)
            {
                MessageBox.Show("Error al realizar la consulta, consulte con el admistrador", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            finally
            {

                ConexionClass.CerraConexion();
            }


            return codigoletras;
        }

        public int[] ObtenerParametros(int codigo)
        {

            sentenciaSql = @"select p.Despunte, 
                                    p.EspesorDeCorte,
                                    b.Longitud,
                                    p.Empalme,
                                    p.MinEmpalme
                                    from Base_Materiales_Cma as b
                                    JOIN ParametrosCorte AS p
                                    on p.id_Corte=b.id_Corte
                                    where b.Id_Material=@id";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", codigo);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    parametros[0] = dr.GetInt32(0);
                    parametros[1] = dr.GetInt32(1);
                    parametros[2] = dr.GetInt32(2) * 1000;
                    empalme = dr.GetBoolean(3);
                    parametros[3] = dr.GetInt32(4);
                }

            }
            catch (Exception)
            {
                MessageBox.Show("Error al realizar la consulta, consulte con el admistrador", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            finally
            {
                ConexionClass.CerraConexion();
            }



            return parametros;
        }

        #endregion
    }
}
