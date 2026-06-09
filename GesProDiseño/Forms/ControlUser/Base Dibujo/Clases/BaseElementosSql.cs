using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using GesProDiseño.Forms.ControlUser.Base_Dibujo.Clases;
using System.Windows.Forms;
using DaoLibrary;

namespace GesProDiseño.Forms.ControlUser.Base_Dibujo.Clases
{
    public class BaseElementosSql
    {


        #region variables globale
        string sentenciaSql;
        #endregion


        #region consulta sql calidadamteriales
        public static List<CategoriaCalidadMateriales> ObtenerDecripcionCalidad()
        {

            string senetenciaSql = @"select  Codigo  from CalidadMateriales";
            List<CategoriaCalidadMateriales> codigoCalidad = new List<CategoriaCalidadMateriales>();

            ConexionClass ConexionClass = new ConexionClass();
            
            SqlCommand cmd = new SqlCommand(senetenciaSql, ConexionClass.Conexion("Conexion1"));
            ConexionClass.AbrirConexion();
            IDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                codigoCalidad.Add(ConvertirCalidadMateriales(reader));
            }


            return codigoCalidad;
        }



        private static CategoriaCalidadMateriales ConvertirCalidadMateriales(IDataReader reader)
        {

            return new CategoriaCalidadMateriales()
            {
                descripcionCma = Convert.ToString(reader["Codigo"]),

            };
        }
        #endregion

        #region consulta tipo perfil

        public static List<TipoPerfil> ObtenerTipoPerfil()
        {

            string senetenciaSql = @"select  Nomenclatura  from Tipo_Perfil";
            List<TipoPerfil> tipoPerfil = new List<TipoPerfil>();


            ConexionClass ConexionClass = new ConexionClass();
            ConexionClass.AbrirConexion();
            SqlCommand cmd = new SqlCommand(senetenciaSql, ConexionClass.Conexion("Conexion1"));
            ConexionClass.AbrirConexion();
            IDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                tipoPerfil.Add(ConvertirTipoPerfil(reader));
            }


            return tipoPerfil;
        }

        private static TipoPerfil ConvertirTipoPerfil(IDataReader reader)
        {

            return new TipoPerfil()
            {
                Nomenclatura = Convert.ToString(reader["Nomenclatura"]),

            };
        }

        #endregion

        #region Tipo de Estructura

        public void InsertarTipoestruc(string descr, string sigla)
        {
            TipoEstructuraClase pc = new TipoEstructuraClase();
            pc.Descripcion = descr;
            pc.Sigla = sigla;
            sentenciaSql = @"insert into Tipo_Estructura values(@desc,@sig)";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@desc", pc.Descripcion);
                cmd.Parameters.AddWithValue("@sig", pc.Sigla);
                ConexionClass.AbrirConexion();
                cmd.ExecuteNonQuery();
                ConexionClass.CerraConexion();
                MessageBox.Show("Los datos fueron ingresados correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception e)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(e.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        public void ActualizarTipoestruc(int id, string descr, string sigla)
        {
            TipoEstructuraClase pc = new TipoEstructuraClase();
            pc.Id_TipoEstructura = id;
            pc.Descripcion = descr;
            pc.Sigla = sigla;
            sentenciaSql = @"Update  Tipo_Estructura set
                                        Descripcion=@desc,
                                        Sigla=@sig
                                        where Id_TipoEstructura=@id";

            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", pc.Id_TipoEstructura);
                cmd.Parameters.AddWithValue("@desc", pc.Descripcion);
                cmd.Parameters.AddWithValue("@sig", pc.Sigla);
                ConexionClass.AbrirConexion();
                cmd.ExecuteNonQuery();
                ConexionClass.CerraConexion();
                MessageBox.Show("Los datos fueron actualizados correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception e)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(e.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }


        public int validar_nomenclatura(string nomenclatura)
        {
            sentenciaSql = @"SELECT COUNT(Sigla) from Tipo_Estructura WHERE Sigla=@Sig";
            int nomEncontrada = 0;
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@Sig", nomenclatura);
                ConexionClass.AbrirConexion();
                nomEncontrada = Convert.ToInt32(cmd.ExecuteScalar());
                ConexionClass.CerraConexion();
            }
            catch (Exception)
            {

                ConexionClass.CerraConexion();
            }

            return nomEncontrada;
        }

        #endregion


        #region Consultas Sql 
        #region Crear Materiales
        public void insertMateriales(string descriCma, string descriTk, double peso, int longi, string uni, int calida, int perfil, int corte)
        {
            sentenciaSql = @"insert into Base_Materiales_Cma Values(@desCma, @desek, @peso, @long, @undMe,@cali,@tipo,@corte)";
            BaseMateriales bm = new BaseMateriales();
            bm.descripcionCma = descriCma;
            bm.descripcionTekla = descriTk;
            bm.peso_m = peso;
            bm.longitud = longi;
            bm.undMedidad = uni;
            bm.calidadMaterial = calida;
            bm.tipoPerfil = perfil;
            bm.corte = corte;

            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@desCma", bm.descripcionCma);
                cmd.Parameters.AddWithValue("@desek", bm.descripcionTekla);
                cmd.Parameters.AddWithValue("@peso", bm.peso_m);
                cmd.Parameters.AddWithValue("@long", bm.longitud);
                cmd.Parameters.AddWithValue("@undMe", bm.undMedidad);
                cmd.Parameters.AddWithValue("@cali", bm.calidadMaterial);
                cmd.Parameters.AddWithValue("@tipo", bm.tipoPerfil);
                cmd.Parameters.AddWithValue("@corte", bm.corte);
                ConexionClass.AbrirConexion();
                cmd.ExecuteNonQuery();
                ConexionClass.CerraConexion();
                MessageBox.Show("Los datos fueron ingresados correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception)
            {
                MessageBox.Show("Error al ingresar los datos contactese con el administrador", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ConexionClass.CerraConexion();
            }

        }
        #endregion

        #region actualizar materiales

        public void ActualizartMateriales(int id, string descriCma, string descriTk, double peso, int longi, string uni, int calida, int perfil, int corte)
        {
            sentenciaSql = @"Update  Base_Materiales_Cma SET
                                        Descripcion_CMA=@desCma, 
                                        Descripcion_tekla=@desek, 
                                        Peso_M=@peso, 
                                        Longitud=@long, 
                                        UndMedidad=@undMe,
                                        Id_Calidad_Material=@cali,
                                        Id_Tipo_Perfil=@tipo,
                                        id_Corte=@corte
                                        where Id_Material=@id";
            BaseMateriales bm = new BaseMateriales();
            bm.id_Material = id;
            bm.descripcionCma = descriCma;
            bm.descripcionTekla = descriTk;
            bm.peso_m = peso;
            bm.longitud = longi;
            bm.undMedidad = uni;
            bm.calidadMaterial = calida;
            bm.tipoPerfil = perfil;
            bm.corte = corte;

            ConexionClass ConexionClass = new ConexionClass();

            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", bm.id_Material);
                cmd.Parameters.AddWithValue("@desCma", bm.descripcionCma);
                cmd.Parameters.AddWithValue("@desek", bm.descripcionTekla);
                cmd.Parameters.AddWithValue("@peso", bm.peso_m);
                cmd.Parameters.AddWithValue("@long", bm.longitud);
                cmd.Parameters.AddWithValue("@undMe", bm.undMedidad);
                cmd.Parameters.AddWithValue("@cali", bm.calidadMaterial);
                cmd.Parameters.AddWithValue("@tipo", bm.tipoPerfil);
                cmd.Parameters.AddWithValue("@corte", bm.corte);
                ConexionClass.AbrirConexion();
                cmd.ExecuteNonQuery();
                ConexionClass.CerraConexion();
                MessageBox.Show("Los datos fueron actualizados correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception)
            {
                MessageBox.Show("Error al ingresar los datos contactese con el administrador", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ConexionClass.CerraConexion();
            }

        }
        #endregion

        #region Cargar Combo

        public ParametrosCorte ConsultaParametros(int id)
        {
            ParametrosCorte pc = new ParametrosCorte();
            pc.IdCorte = id;
            sentenciaSql = @"select * from ParametrosCorte where id_Corte=@id";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", pc.IdCorte);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    pc.Despunte = dr.GetInt32(1);
                    pc.Espesor = dr.GetInt32(2);

                }
                ConexionClass.CerraConexion();

            }
            catch (Exception)
            {
                MessageBox.Show("La consulta no s epudo realizar consulte al administrador", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ConexionClass.CerraConexion();
            }

            return pc;
        }

        public void insertarParametros(int despunte, int espesor)
        {
            ParametrosCorte pc = new ParametrosCorte();
            pc.Despunte = despunte;
            pc.Espesor = espesor;
            sentenciaSql = @"insert into ParametrosCorte Values(@des, @espe)";

            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@des", pc.Despunte);
                cmd.Parameters.AddWithValue("@espe", pc.Espesor);
                ConexionClass.AbrirConexion();
                cmd.ExecuteNonQuery();
                ConexionClass.CerraConexion();
                MessageBox.Show("Los datos fueron agregados correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception)
            {
                MessageBox.Show("Error al ingresar los datos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {

                ConexionClass.CerraConexion();
            }



        }

        public void ActualizarParametros(int id, int despunte, int espesor)
        {
            ParametrosCorte pc = new ParametrosCorte();
            pc.IdCorte = id;
            pc.Despunte = despunte;
            pc.Espesor = espesor;
            sentenciaSql = @"Update ParametrosCorte SET Despunte=@des, 
                                                        EspesorDeCorte=@espe
                                                        where id_Corte=@id";

            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", pc.IdCorte);
                cmd.Parameters.AddWithValue("@des", pc.Despunte);
                cmd.Parameters.AddWithValue("@espe", pc.Espesor);
                ConexionClass.AbrirConexion();
                cmd.ExecuteNonQuery();
                ConexionClass.CerraConexion();
                MessageBox.Show("Los datos fueron actualizados correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception)
            {
                MessageBox.Show("Error al ingresar los datos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {

                ConexionClass.CerraConexion();
             }



        }


        public void EliminarParametros(int id)
        {
            ParametrosCorte pc = new ParametrosCorte();
            pc.IdCorte = id;

            sentenciaSql = @"Delete from ParametrosCorte where id_Corte=@id";

            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", pc.IdCorte);

                ConexionClass.AbrirConexion();
                cmd.ExecuteNonQuery();
                ConexionClass.CerraConexion();
                MessageBox.Show("Los datos fueron actualizados correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception)
            {
                MessageBox.Show("Error al ingresar los datos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ConexionClass.CerraConexion();
            }



        }


        #endregion
        #endregion



        #region Insertar Datos Listado

        public int InsertarControlListado(int id_Proyecto, DateTime fecha_inicio, DateTime fecha_tramite, string estado, double peso_total)
        {
            ControlListados cl = new ControlListados();
            cl.IdProyecto = id_Proyecto;
            cl.Fecha_inicio = fecha_inicio;
            cl.Fecha_tramite = fecha_tramite;
            cl.Estado = estado;
            cl.Peso_total = peso_total;
            int idIngresado = 0;
            sentenciaSql = @"Insert into Control_Listados values (@idProy, 
                                                                  @fechin, 
                                                                  @fechtra, 
                                                                  @est, 
                                                                  @peso) 
                                                                  SELECT SCOPE_IDENTITY() ";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {

                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@idProy", cl.IdProyecto);
                cmd.Parameters.AddWithValue("@fechin", cl.Fecha_inicio);
                cmd.Parameters.AddWithValue("@fechtra", cl.Fecha_tramite);
                cmd.Parameters.AddWithValue("@est", cl.Estado);
                cmd.Parameters.AddWithValue("@peso", cl.Peso_total);
                ConexionClass.AbrirConexion();
                idIngresado = Convert.ToInt32(cmd.ExecuteScalar());
                ConexionClass.CerraConexion();
            }
            catch
            {
                MessageBox.Show("Error al ingresar los datos, contacte al administrador", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {

                ConexionClass.CerraConexion();
            }
            return idIngresado;

        }

        public int InsertarListadogeneral(string Posicion, Double Ancho, Double Long, Double Area, int Cantidad, Double Peso, int Id_Tipo_Elementos, string Plano, int Id_Listado)
        {
            ListadoGenPartes lg = new ListadoGenPartes();
            lg.Posicion = Posicion;
            lg.Ancho = Ancho;
            lg.Longitud = Long;
            lg.Area = Area;
            lg.Cantidad = Cantidad;
            lg.Peso = Peso;
            lg.Tipo = Id_Tipo_Elementos;
            lg.Plano = Plano;
            lg.Id_Listado = Id_Listado;

            sentenciaSql = @"Insert into Listado_general_Partes Values (@pos, 
                                                                        @anc, 
                                                                        @long,
                                                                        @are, 
                                                                        @cant, 
                                                                        @peso, 
                                                                        @idTipo, 
                                                                        @plano, 
                                                                        @idList) 
                                                                        SELECT SCOPE_IDENTITY()";
            int idListaGen = 0;
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@pos", lg.Posicion);
                cmd.Parameters.AddWithValue("@anc", lg.Ancho);
                cmd.Parameters.AddWithValue("@long", lg.Longitud);
                cmd.Parameters.AddWithValue("@are", lg.Area);
                cmd.Parameters.AddWithValue("@cant", lg.Cantidad);
                cmd.Parameters.AddWithValue("@peso", lg.Peso);
                cmd.Parameters.AddWithValue("@idTipo", lg.Tipo);
                cmd.Parameters.AddWithValue("@plano", lg.Plano);
                cmd.Parameters.AddWithValue("@idList", lg.Id_Listado);
                ConexionClass.AbrirConexion();
                idListaGen = Convert.ToInt32(cmd.ExecuteScalar());
                ConexionClass.CerraConexion();

            }
            catch (Exception)
            {
                MessageBox.Show("Error al ingresar los datos, contacte al administrador", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ConexionClass.CerraConexion();
            }

            return idListaGen;
        }

        public void InsertarDetalleListado(string Posicion, string Descripcion, double Ancho, double Largo, double Area, int CantUni, double PesoUni, int CantTotal, double PesoTotal, int Id_Elemento)
        {
            descripList dl = new descripList();
            dl.Posicion = Posicion;
            int idPosicion = buscarIdPosicionMaterial(Descripcion);
            dl.Descripcion = Descripcion;
            dl.Ancho = Ancho;
            dl.Largo = Largo;
            dl.Area = Area;
            dl.CantUnid = CantUni;
            dl.PesoUnit = PesoUni;
            dl.CantTotal = CantTotal;
            dl.PesoTotal = PesoTotal;
            dl.Id_Elemento = Id_Elemento;
            sentenciaSql = @"Insert Into Detalle_Listado Values        (@pos, 
                                                                        @des, 
                                                                        @anch, 
                                                                        @larg, 
                                                                        @area, 
                                                                        @cantU, 
                                                                        @pesoUni,
                                                                        @cantTo, 
                                                                        @pesoT, 
                                                                        @idElem) 
                                                                        SELECT SCOPE_IDENTITY()";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@pos", dl.Posicion);
                cmd.Parameters.AddWithValue("@des", idPosicion);
                cmd.Parameters.AddWithValue("@anch", dl.Ancho);
                cmd.Parameters.AddWithValue("@larg", dl.Largo);
                cmd.Parameters.AddWithValue("@area", dl.Area);
                cmd.Parameters.AddWithValue("@cantU", dl.CantUnid);
                cmd.Parameters.AddWithValue("@pesoUni", dl.PesoUnit);
                cmd.Parameters.AddWithValue("@cantTo", dl.CantTotal);
                cmd.Parameters.AddWithValue("@pesoT", dl.PesoTotal);
                cmd.Parameters.AddWithValue("@idElem", dl.Id_Elemento);
                ConexionClass.AbrirConexion();
                cmd.ExecuteNonQuery();
                ConexionClass.CerraConexion();
            }
            catch (Exception)
            {
                MessageBox.Show("Error al ingresar los datos, contacte al administrador", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {

                ConexionClass.CerraConexion();
            }
        }

        public int buscarIdPosicionMaterial(string descripcion)
        {
            sentenciaSql = @"select Id_Material FROM Base_Materiales_Cma WHERE Descripcion_CMA=@descri";
            int idBase = 0;
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@descri", descripcion);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    idBase = dr.GetInt32(0);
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

            return idBase;

        }
        #endregion

    }


}






