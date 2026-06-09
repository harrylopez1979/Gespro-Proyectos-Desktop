using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;
using System.Data;
using DaoLibrary;
using EntidadesClass.General;
using EntidadesClass;

namespace GesProDiseño.Forms.Proyectos.Clases
{
    class SentenciasSqlProyectosClase
    {
        #region Variables GLobales

        string sentenciaSql;
        int idFechas, idalcance, idSitio;
        #endregion

        #region Instancias de Clase


        #endregion

        #region Proyectos

        public int InsertarProyecto(int ot, string descri, int cont, int alcan, int cant, int tipoEs, int sitioEn, string acaba, string obser, double peso, string estado, int cod, string codTotal, int coordi, string comentario, int idUsuario, int idCorreo)
        {
            ProyectosClase pc = new ProyectosClase();
            pc.Id_ot = ot;
            pc.Descripcion = descri;
            pc.Id_Contacto = cont;
            pc.Id_Alcance = alcan;
            pc.Cantidad = cant;
            pc.Id_TipoEstructura = tipoEs;
            pc.Id_SitioEntrega = sitioEn;
            pc.Acabado = acaba;
            pc.Observaciones = obser;
            pc.Peso = peso;
            pc.Estado = estado;
            pc.CodProyecto = cod;
            pc.CodProyeLetras = codTotal;
            pc.Coordinador = coordi;
            pc.Comentario = comentario;
            pc.IdUsuario = idUsuario;
            pc.IdCorreo = idCorreo;

            sentenciaSql = @"insert into Proyectos (Id_ot,
                                                    Descripcion,
                                                    id_Contacto,
                                                    id_Alcance,
                                                    Cantidad,
                                                    Id_TipoEstructura,
                                                    Id_SitioEntrega,
                                                    Acabado,
                                                    Observaciones,
                                                    Peso,
                                                    Estado,
                                                    Codigo,
                                                    CodigoLetras,
                                                    id_coordinador,
                                                    Comentario,
                                                    id,
                                                    idCorreo) 
                                                    values
                                                    (@ot,
                                                     @des,
                                                     @idCon,
                                                     @idAl,
                                                     @cant, 
                                                     @tiEs,
                                                     @siEn,
                                                     @aca,
                                                     @obs,
                                                     @peso,
                                                     @esta,
                                                     @cod, 
                                                     @coTo,
                                                     @coor,
                                                     @coment,
                                                     @idusuario,
                                                     @idCor) SELECT SCOPE_IDENTITY()";

            int idProyecto = 0;
            ConexionClass ConexionClass = new ConexionClass();

            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                ConexionClass.AbrirConexion();
                cmd.Parameters.AddWithValue("@ot", pc.Id_ot);
                cmd.Parameters.AddWithValue("@des", pc.Descripcion);
                cmd.Parameters.AddWithValue("@idCon", pc.Id_Contacto);
                cmd.Parameters.AddWithValue("@idAl", pc.Id_Alcance);
                cmd.Parameters.AddWithValue("@cant", pc.Cantidad);
                cmd.Parameters.AddWithValue("@tiEs", pc.Id_TipoEstructura);
                cmd.Parameters.AddWithValue("@siEn", pc.Id_SitioEntrega);
                cmd.Parameters.AddWithValue("@aca", pc.Acabado);
                cmd.Parameters.AddWithValue("@obs", pc.Observaciones);
                cmd.Parameters.AddWithValue("@peso", pc.Peso);
                cmd.Parameters.AddWithValue("@esta", pc.Estado);
                cmd.Parameters.AddWithValue("@cod", pc.CodProyecto);
                cmd.Parameters.AddWithValue("@coTo", pc.CodProyeLetras);
                cmd.Parameters.AddWithValue("@coor", pc.Coordinador);
                cmd.Parameters.AddWithValue("@coment", pc.Comentario);
                cmd.Parameters.AddWithValue("@idusuario", pc.IdUsuario);
                cmd.Parameters.AddWithValue("@idCor", pc.IdCorreo);
                idProyecto = Convert.ToInt32(cmd.ExecuteScalar());
                ConexionClass.CerraConexion();
                MessageBox.Show("Los datos fueron ingresados correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception e)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(e.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            return idProyecto;
        }


        public int InsertarProyectoActualizado(ProyectosClase proyecto)
        {

            sentenciaSql = @"insert into Revisiones_Proyectos values(@idPro, 
                                                                        @idusuario,
                                                                        @fechaMod, 
                                                                        @motiMod,
                                                                        @revisio,
                                                                        @idCo)
                                                                        SELECT SCOPE_IDENTITY()";

            int idProyecto = 0;
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                ConexionClass.AbrirConexion();
                cmd.Parameters.AddWithValue("@idPro", proyecto.Id_Proyecto);
                cmd.Parameters.AddWithValue("@idusuario", proyecto.IdUsuario);
                cmd.Parameters.AddWithValue("@fechaMod", proyecto.FechaModificacion);
                cmd.Parameters.AddWithValue("@motiMod", proyecto.Motivo_modificacion);
                cmd.Parameters.AddWithValue("@revisio", proyecto.Revision);
                cmd.Parameters.AddWithValue("@idCo", proyecto.IdCorreo);
                idProyecto = Convert.ToInt32(cmd.ExecuteScalar());
                ConexionClass.CerraConexion();

            }
            catch (Exception)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show("Error en la base de datos comuniquese con el administrador", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            return idProyecto;
        }


        public void ActualizarProyecto(int proyec, int ot, string descri, int cont, int alcan, int cant, int tipoEs, int sitioEn, string acaba, string obser, double peso, string estado, int cod, string codTotal, int coor, string comentario)
        {
            ProyectosClase pc = new ProyectosClase();
            pc.Id_Proyecto = proyec;
            pc.Id_ot = ot;
            pc.Descripcion = descri;
            pc.Id_Contacto = cont;
            pc.Id_Alcance = alcan;
            pc.Cantidad = cant;
            pc.Id_TipoEstructura = tipoEs;
            pc.Id_SitioEntrega = sitioEn;
            pc.Acabado = acaba;
            pc.Observaciones = obser;
            pc.Peso = peso;
            pc.Estado = estado;
            pc.CodProyeLetras = codTotal;
            pc.Coordinador = coor;
            pc.Comentario = comentario;
            //pc.IdUsuario = idUsuario;
            pc.FechaModificacion = DateTime.Now;
            //pc.Motivo_modificacion = motivoModificacion;
            sentenciaSql = @"Update Proyectos set 
                                    Id_ot=@ot,
                                    Descripcion=@des,
                                    id_Contacto=@idCon,
                                    id_Alcance=@idAl,
                                    Cantidad=@cant, 
                                    Id_TipoEstructura=@tiEs,
                                    Id_SitioEntrega=@siEn,
                                    Acabado=@aca,
                                    Observaciones=@obs,
                                    Peso=@peso,
                                    Estado=@est,
                                    CodigoLetras=@codLe,
                                    id_coordinador=@coor,
                                    Comentario=@comen

                                    where Id_Proyecto=@id";


            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", pc.Id_Proyecto);
                cmd.Parameters.AddWithValue("@ot", pc.Id_ot);
                cmd.Parameters.AddWithValue("@des", pc.Descripcion);
                cmd.Parameters.AddWithValue("@idCon", pc.Id_Contacto);
                cmd.Parameters.AddWithValue("@idAl", pc.Id_Alcance);
                cmd.Parameters.AddWithValue("@cant", pc.Cantidad);
                cmd.Parameters.AddWithValue("@tiEs", pc.Id_TipoEstructura);
                cmd.Parameters.AddWithValue("@siEn", pc.Id_SitioEntrega);
                cmd.Parameters.AddWithValue("@aca", pc.Acabado);
                cmd.Parameters.AddWithValue("@obs", pc.Observaciones);
                cmd.Parameters.AddWithValue("@peso", pc.Peso);
                cmd.Parameters.AddWithValue("@est", pc.Estado);
                cmd.Parameters.AddWithValue("@codLe", pc.CodProyeLetras);
                cmd.Parameters.AddWithValue("@coor", pc.Coordinador);
                cmd.Parameters.AddWithValue("@comen", pc.Comentario);
                ConexionClass.AbrirConexion();
                cmd.ExecuteNonQuery();
                ConexionClass.CerraConexion();
                MessageBox.Show("Los Datos fueron actualizados correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception e)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(e.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        public ProyectosClase ConsultaProyectos(int id)
        {
            ProyectosClase pc = new ProyectosClase();
            string consSql = @"select * from Proyectos where Id_Proyecto=@id";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(consSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", id);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    pc.Id_Proyecto = dr.GetInt32(0);
                    pc.Id_ot = dr.GetInt32(1);
                    pc.Descripcion = dr.GetString(2);
                    pc.Id_Contacto = dr.GetInt32(3);
                    pc.Id_Alcance = dr.GetInt32(4);
                    pc.Cantidad = dr.GetInt32(5);
                    pc.Id_TipoEstructura = dr.GetInt32(6);
                    pc.Id_SitioEntrega = dr.GetInt32(7);
                    pc.Acabado = dr.GetString(8);
                    pc.Observaciones = dr.GetString(9);
                    pc.Peso = dr.GetDouble(10);

                }
                ConexionClass.CerraConexion();
            }
            catch (Exception)
            {
                ConexionClass.CerraConexion();
            }

            return pc;



        }

        public int ConsultaConsProyecto(int ot)
        {
            sentenciaSql = @"SELECT MAX(Codigo) FROM Proyectos WHERE Id_ot=@ot";
            int cod = 0;
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@ot", ot);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    cod = dr.GetInt32(0) + 1;
                }
                else
                {
                    cod = 1;
                }

            }
            catch (Exception)
            {
                cod = 1;
                ConexionClass.CerraConexion();
                //MessageBox.Show(e.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return cod;
        }


        public int ConsultaRevProyecto(int idProyecto)
        {
            sentenciaSql = @"SELECT MAX(revision_Numero) FROM Revisiones_Proyectos WHERE Id_Proyecto=@ot";
            int cod = 0;
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@ot", idProyecto);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    cod = dr.GetInt32(0) + 1;
                }
                else
                {
                    cod = 1;
                }

            }
            catch (Exception)
            {
                cod = 1;
                ConexionClass.CerraConexion();
                //MessageBox.Show(e.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return cod;
        }

        #endregion

        #region Orden de Trabajo

        public void InsertarOrdenTrabajo(int id, int fechas, int cliente, string coti, string noCont, int director)
        {
            OtClase pc = new OtClase();
            pc.Id_ot = id;
            pc.Id_FechasProyecto = fechas;
            pc.Cliente = cliente;
            pc.Cotizacion = coti;
            pc.No_Contrato = noCont;
            pc.Director = director;
            sentenciaSql = @"insert into Orden_Trabajo values
                                        (@id,@idfe,@cli,@cot,@noCon,@dire)
                                        SELECT SCOPE_IDENTITY()";

            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", pc.Id_ot);
                cmd.Parameters.AddWithValue("@idfe", pc.Id_FechasProyecto);
                cmd.Parameters.AddWithValue("@idAl", pc.Id_Alcance);
                cmd.Parameters.AddWithValue("@cli", pc.Cliente);
                cmd.Parameters.AddWithValue("@cot", pc.Cotizacion);
                cmd.Parameters.AddWithValue("@noCon", pc.No_Contrato);
                cmd.Parameters.AddWithValue("@dire", pc.Director);
                ConexionClass.AbrirConexion();
                cmd.ExecuteNonQuery();
                ConexionClass.CerraConexion();

            }
            catch (Exception e)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(e.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


        }

        public void ActualizarOrdenTrabajo(int idOt, int fechas, int cliente, string coti, string noCont, int director)
        {
            OtClase pc = new OtClase();
            pc.Id_ot = idOt;
            pc.Id_FechasProyecto = fechas;
            pc.Cliente = cliente;
            pc.Cotizacion = coti;
            pc.No_Contrato = noCont;
            pc.Director = director;
            sentenciaSql = @"update  Orden_Trabajo set 
                                        Id_FechasProyecto=@idfe,
                                        Cliente=@cli,
                                        Cotizacion=@cot,
                                        No_Contrato=@noCon,
                                        id=@idDire
                                        where Id_ot=@id";

            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", pc.Id_ot = idOt);
                cmd.Parameters.AddWithValue("@idfe", pc.Id_FechasProyecto);
                cmd.Parameters.AddWithValue("@cli", pc.Cliente);
                cmd.Parameters.AddWithValue("@cot", pc.Cotizacion);
                cmd.Parameters.AddWithValue("@noCon", pc.No_Contrato);
                cmd.Parameters.AddWithValue("@idDire", pc.Director);
                ConexionClass.AbrirConexion();
                cmd.ExecuteNonQuery();
                ConexionClass.CerraConexion();

            }
            catch (Exception e)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(e.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        public int onteberidOt()
        {
            sentenciaSql = @"select MAX(Id_ot) from Orden_Trabajo";
            int id = 0;
            ConexionClass ConexionClass = new ConexionClass();

            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                    id = dr.GetInt32(0);
            }
            catch (Exception e)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(e.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


            return id;

        }

        public OtClase ConsultaOtProyecto(int id)
        {
            OtClase pc = new OtClase();
            string consSql = @"select * from Orden_Trabajo where Id_ot=@id";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(consSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", id);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    pc.Id_ot = dr.GetInt32(0);
                    pc.Id_FechasProyecto = dr.GetInt32(1);
                    pc.Cliente = dr.GetInt32(2);
                    //pc.Codigo_proyecto = dr.GetString(3);
                    pc.Cotizacion = dr.GetString(4);
                    pc.No_Contrato = dr.GetString(5);


                }
                ConexionClass.CerraConexion();
            }
            catch (Exception)
            {
                ConexionClass.CerraConexion();
            }

            return pc;



        }

        public int VerificarOt(int ot)
        {
            sentenciaSql = "Select COUNT(Id_ot) FROM  Orden_Trabajo WHERE Id_ot=@OT";
            int otEncontrada = 0;
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@OT", ot);
                ConexionClass.AbrirConexion();
                otEncontrada = Convert.ToInt32(cmd.ExecuteScalar());
                ConexionClass.CerraConexion();

            }
            catch (Exception)
            {

                ConexionClass.CerraConexion();

            }

            return otEncontrada;

        }


        #endregion


        #region Crear Orden De trabajo Gespro 1

        /// <summary>
        /// Crear la información e un proyecto en base de datos Gespro 1
        /// </summary>
        /// <param name="dataGesproOt">Datos para crear el proyecto</param>
        /// <returns>True si se realiza exitosamente</returns>
        public bool CrearOtGesproUno(DataProyectoGespro dataGesproOt)
        {
            MetodosSql sql = new MetodosSql();
            return sql.InsertDataObject("INSERT_PROYECTO_GESPRO", dataGesproOt, "Conexion");
        }

        #endregion

        #region Obras Proyecto

        public void InsertarObrasProyecto(int idProyec, int cons, string nombre, int idFechas, int alcan, int sitio, double peso)
        {
            ObrasProyectoClase pc = new ObrasProyectoClase();
            pc.Id_Proyecto = idProyec;
            pc.Consecutivo = cons;
            pc.Nombre = nombre;
            pc.Id_FechasProyecto = idFechas;
            pc.Id_Alcance = alcan;
            pc.Id_SitioEntrega = sitio;
            pc.Peso = peso;
            sentenciaSql = @"insert into Obras_Proyecto values(@pro,@con,@nomb,@feh,@alc,@sitio,@peso)";


            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@pro", pc.Id_Proyecto);
                cmd.Parameters.AddWithValue("@con", pc.Consecutivo);
                cmd.Parameters.AddWithValue("@nomb", pc.Nombre);
                cmd.Parameters.AddWithValue("@feh", pc.Id_FechasProyecto);
                cmd.Parameters.AddWithValue("@alc", pc.Id_Alcance);
                cmd.Parameters.AddWithValue("@sitio", pc.Id_SitioEntrega);
                cmd.Parameters.AddWithValue("@peso", pc.Peso);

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


        public void ActualizarObrasProyecto(int id, int idProyec, int cons, string nombre, int idFechas, int alcan, int sitio, double peso)
        {
            ObrasProyectoClase pc = new ObrasProyectoClase();
            pc.Id_Obra = id;
            pc.Id_Proyecto = idProyec;
            pc.Consecutivo = cons;
            pc.Nombre = nombre;
            pc.Id_FechasProyecto = idFechas;
            pc.Id_Alcance = alcan;
            pc.Id_SitioEntrega = sitio;
            pc.Peso = peso;

            sentenciaSql = @"Update Obras_Proyecto SET
                                    Id_Proyecto=@pro,
                                    Consecutivo=@con,
                                    Nombre=@nomb,
                                    Id_FechasProyecto=@feh,
                                    Id_Alcance=@alc,
                                    Id_SitioEntrega=@sitio,
                                    Peso=@peso
                                    WHERE Id_Obra=@id";

            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", pc.Id_Obra);
                cmd.Parameters.AddWithValue("@pro", pc.Id_Proyecto);
                cmd.Parameters.AddWithValue("@con", pc.Consecutivo);
                cmd.Parameters.AddWithValue("@nomb", pc.Nombre);
                cmd.Parameters.AddWithValue("@feh", pc.Id_FechasProyecto);
                cmd.Parameters.AddWithValue("@alc", pc.Id_Alcance);
                cmd.Parameters.AddWithValue("@sitio", pc.Id_SitioEntrega);
                cmd.Parameters.AddWithValue("@peso", pc.Peso);

                ConexionClass.AbrirConexion();
                cmd.ExecuteNonQuery();
                ConexionClass.CerraConexion();

            }
            catch (Exception e)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(e.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        //public ObrasProyectoClase ConsultaProyectos(int id)
        //{
        //    ObrasProyectoClase pc = new ObrasProyectoClase();
        //    string consSql = @"select * from Orden_Trabajo where Id_ot=@id";
        //    using (SqlConnection cn = new SqlConnection(cnn))
        //    {
        //        try
        //        {
        //            SqlCommand cmd = new SqlCommand(consSql, cn);
        //            cmd.Parameters.AddWithValue("@id", id);
        //            ConexionClass.AbrirConexion();
        //            SqlDataReader dr = cmd.ExecuteReader();
        //            if (dr.Read())
        //            {
        //                pc.Id_ot = dr.GetInt32(0);
        //                pc.Id_FechasProyecto = dr.GetInt32(1);
        //                pc.Cliente = dr.GetInt32(2);
        //                pc.Codigo_proyecto = dr.GetString(3);
        //                pc.Cotizacion = dr.GetString(4);
        //                pc.No_Contrato = dr.GetString(5);


        //            }
        //            ConexionClass.CerraConexion();
        //        }
        //        catch (Exception e)
        //        {
        //            ConexionClass.CerraConexion();
        //        }

        //        return pc;

        //    }

        //}

        #endregion

        #region AlcanceProyecto



        public void InsertarAlcancePro(AlcanceProyectoClase alcance)
        {
            sentenciaSql = @"Insert Into AlcanceProyectos Values(@pro,@ser,@fi,@ff,@di)";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@pro", alcance.Id_Proyecto);
                cmd.Parameters.AddWithValue("@ser", alcance.Servicio);
                cmd.Parameters.AddWithValue("@fi", alcance.Fecha_Inc);
                cmd.Parameters.AddWithValue("@ff", alcance.Fecha_Fin);
                cmd.Parameters.AddWithValue("@di", alcance.Dias);
                ConexionClass.AbrirConexion();
                cmd.ExecuteNonQuery();
                ConexionClass.CerraConexion();

            }
            catch
            {
                ConexionClass.CerraConexion();
            }

        }

        public void EliminarAlcance(AlcanceProyectoClase alcance)
        {
            sentenciaSql = @"Delete from AlcanceProyectos where Id_Proyecto=@idPro";
            ConexionClass ConexionClass = new ConexionClass();

            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@idPro", alcance.Id_Proyecto);
                ConexionClass.AbrirConexion();
                cmd.ExecuteNonQuery();
                ConexionClass.CerraConexion();
            }
            catch
            {
                ConexionClass.CerraConexion();
            }

        }


        #endregion

        #region Fechas Proyecto
        public int InsertarFechaProyecto(DateTime fi, DateTime ff, DateTime fid, DateTime ffd, DateTime fif, DateTime fff, DateTime fide, DateTime ffde)
        {
            FechasProyectoClase pc = new FechasProyectoClase();
            pc.FechaInicial = fi;
            pc.FechaFinal = ff;
            pc.FechaInDiseño = fid;
            pc.FechaFinDiseño = ffd;
            pc.FechaInFabricacion = fif;
            pc.FechaFInFabricacion = fff;
            pc.FechaInDespachos = fide;
            pc.FechaFinDespachos = ffde;


            sentenciaSql = @"insert into Fechas_proyecto values(@fi,@ff,@fid,@ffd,@fif,@fff,@fide,@ffde)SELECT SCOPE_IDENTITY()";
            ConexionClass ConexionClass = new ConexionClass();

            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@fi", pc.FechaInicial);
                cmd.Parameters.AddWithValue("@ff", pc.FechaFinal);
                cmd.Parameters.AddWithValue("@fid", pc.FechaInDiseño);
                cmd.Parameters.AddWithValue("@ffd", pc.FechaFinDiseño);
                cmd.Parameters.AddWithValue("@fif", pc.FechaInFabricacion);
                cmd.Parameters.AddWithValue("@fff", pc.FechaFInFabricacion);
                cmd.Parameters.AddWithValue("@fide", pc.FechaInDespachos);
                cmd.Parameters.AddWithValue("@ffde", pc.FechaFinDespachos);
                ConexionClass.AbrirConexion();
                idFechas = Convert.ToInt32(cmd.ExecuteScalar());
                ConexionClass.CerraConexion();

            }
            catch (Exception e)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(e.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            return idFechas;
        }
        public void ActulizarFechaProyecto(int id, DateTime fi, DateTime ff, DateTime fid, DateTime ffd, DateTime fif, DateTime fff, DateTime fide, DateTime ffde)
        {
            FechasProyectoClase pc = new FechasProyectoClase();
            pc.Id_FechasProyecto = id;
            pc.FechaInicial = fi;
            pc.FechaFinal = ff;
            pc.FechaInDiseño = fid;
            pc.FechaFinDiseño = ffd;
            pc.FechaInFabricacion = fif;
            pc.FechaFInFabricacion = fff;
            pc.FechaInDespachos = fide;
            pc.FechaFinDespachos = ffde;

            sentenciaSql = @"Update Fechas_proyecto SET 
                                    FechaInicial=@fi,
                                    FechaFinal=@ff,
                                    FechaInDiseño=@fid,
                                    FechaFinDiseño=@ffd,
                                    FechaInFabricacion=@fif,
                                    FechaFInFabricacion=@fff,
                                    FechaInDespachos=@fide,
                                    FechaFinDespachos=@ffde
                                    where Id_FechasProyecto=@id";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", pc.Id_FechasProyecto);
                cmd.Parameters.AddWithValue("@fi", pc.FechaInicial);
                cmd.Parameters.AddWithValue("@ff", pc.FechaFinal);
                cmd.Parameters.AddWithValue("@fid", pc.FechaInDiseño);
                cmd.Parameters.AddWithValue("@ffd", pc.FechaFinDiseño);
                cmd.Parameters.AddWithValue("@fif", pc.FechaInFabricacion);
                cmd.Parameters.AddWithValue("@fff", pc.FechaFInFabricacion);
                cmd.Parameters.AddWithValue("@fide", pc.FechaInDespachos);
                cmd.Parameters.AddWithValue("@ffde", pc.FechaFinDespachos);
                ConexionClass.AbrirConexion();
                cmd.ExecuteNonQuery();
                ConexionClass.CerraConexion();
            }
            catch (Exception e)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(e.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }
        public FechasProyectoClase ConsultaFechasProyecto(int id)
        {
            FechasProyectoClase pc = new FechasProyectoClase();
            string consSql = @"select * from Fechas_proyecto where Id_FechasProyecto=@id";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(consSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", id);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    pc.Id_FechasProyecto = dr.GetInt32(0);
                    pc.FechaInicial = dr.GetDateTime(1);
                    pc.FechaFinal = dr.GetDateTime(2);
                    pc.FechaInDiseño = dr.GetDateTime(3);
                    pc.FechaFinDiseño = dr.GetDateTime(4);
                    pc.FechaInFabricacion = dr.GetDateTime(5);
                    pc.FechaFInFabricacion = dr.GetDateTime(3);
                    pc.FechaInDespachos = dr.GetDateTime(4);
                    pc.FechaFinDespachos = dr.GetDateTime(5);

                }
                ConexionClass.CerraConexion();
            }
            catch (Exception)
            {
                ConexionClass.CerraConexion();
            }
            return pc;

        }

        #endregion

        #region Sitio de Entrega

        public int InsertarSitioEntrega(string pais, string depto, string ciuda, string acceso, string direccion)
        {
            SitioEntregaClase pc = new SitioEntregaClase();
            pc.Pais = pais;
            pc.Departamento = depto;
            pc.Ciudad = ciuda;
            pc.Acceso = acceso;
            pc.Direccion = direccion;


            sentenciaSql = @"insert into SitioEntrega(Pais, Departamento, Ciudad, Acceso, Direccion) values(@pa,@de,@ci,@acc,@dir) SELECT SCOPE_IDENTITY()";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@pa", pc.Pais);
                cmd.Parameters.AddWithValue("@de", pc.Departamento);
                cmd.Parameters.AddWithValue("@ci", pc.Ciudad);
                cmd.Parameters.AddWithValue("@acc", pc.Acceso);
                cmd.Parameters.AddWithValue("@dir", pc.Direccion ?? "");
                ConexionClass.AbrirConexion();
                idSitio = Convert.ToInt32(cmd.ExecuteScalar());
                ConexionClass.CerraConexion();

            }
            catch (Exception e)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(e.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


            return idSitio;
        }

        public void ActualizarSitioEntrega(int id, string pais, string depto, string ciuda, string acceso, string direccion)
        {
            SitioEntregaClase pc = new SitioEntregaClase();
            pc.Id_SitioEntrega = id;
            pc.Pais = pais;
            pc.Departamento = depto;
            pc.Ciudad = ciuda;
            pc.Acceso = acceso;
            pc.Direccion = direccion;


            sentenciaSql = @"Update SitioEntrega SET
                                    Pais=@pa,
                                    Departamento=@de,
                                    Ciudad=@ci,
                                    Acceso=@acc,
                                    Direccion=@dir
                                    where Id_SitioEntrega=@id";
            ConexionClass ConexionClass = new ConexionClass();

            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", pc.Id_SitioEntrega);
                cmd.Parameters.AddWithValue("@pa", pc.Pais);
                cmd.Parameters.AddWithValue("@de", pc.Departamento);
                cmd.Parameters.AddWithValue("@ci", pc.Ciudad);
                cmd.Parameters.AddWithValue("@acc", pc.Acceso);
                cmd.Parameters.AddWithValue("@dir", pc.Direccion ?? "");

                ConexionClass.AbrirConexion();
                cmd.ExecuteNonQuery();
                ConexionClass.CerraConexion();
            }
            catch (Exception e)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(e.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        public SitioEntregaClase ConsultaSitioEntrega(int id)
        {
            SitioEntregaClase pc = new SitioEntregaClase();
            string consSql = @"select * from SitioEntrega where Id_SitioEntrega=@id";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(consSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", id);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    pc.Id_SitioEntrega = dr.GetInt32(0);
                    pc.Pais = dr.GetString(1);
                    pc.Departamento = dr.GetString(2);
                    pc.Ciudad = dr.GetString(3);
                    pc.Acceso = dr.GetString(4);
                    pc.Direccion = dr.IsDBNull(5) ? "" : dr.GetString(5);

                }
                ConexionClass.CerraConexion();
            }
            catch (Exception)
            {
                ConexionClass.CerraConexion();
            }

            return pc;


        }


        #endregion

        #region combo tipo estructura

        public void cargar_combo_tipo(ComboBox combo, string id, string campo, string tabla)
        {

            string sentenciaSql = @"select " + id + "," + campo + " from " + tabla;
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                DataSet ds = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                da.Fill(ds, tabla);
                combo.DataSource = ds.Tables[0].DefaultView;
                combo.ValueMember = id;
                combo.DisplayMember = campo;
                combo.Text = "";
            }
            catch (Exception e)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(e.Message.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        #endregion
    }
}