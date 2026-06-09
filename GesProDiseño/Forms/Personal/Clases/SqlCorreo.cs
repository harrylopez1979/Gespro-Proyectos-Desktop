using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;
using System.Data;
using DaoLibrary;

namespace GesProDiseño.Forms.Personal.Clases
{
    public class SqlCorreo
    {
        private int idCorreo;
        private string correo;
        private int id;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public string Correo
        {
            get { return correo; }
            set { correo = value; }
        }
        public int IdCorreo
        {
            get { return idCorreo; }
            set { idCorreo = value; }
        }


        public SqlCorreo(int idCorreo, string correo, int id)
        {
            IdCorreo = idCorreo;
            Correo = correo;
            Id = id;
        }

        public SqlCorreo()
        {
        }

    }

    public class SqlSentenciaCorreo : SqlCorreo
    {
        #region Variables Globales
        string sentenciaSql = "";

        #endregion

        #region Constructores
        public SqlSentenciaCorreo(int idCorreo, string correo, int id)
            : base(idCorreo, correo, id)
        {
            IdCorreo = idCorreo;

        }

        public SqlSentenciaCorreo() : base()
        {
        }
        #endregion


        #region InsertarCorreo Actualizar
        public void insertarCorreousuario(string correo, int id)
        {
            Correo = correo;
            Id = id;
            sentenciaSql = @"insert Into Correos_Cma Values(@correo,@id)";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@correo", Correo);
                cmd.Parameters.AddWithValue("Id", Id);
                ConexionClass.AbrirConexion();
                cmd.ExecuteNonQuery();
                ConexionClass.CerraConexion();
                MessageBox.Show("Los Datos fueron ingresados correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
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




        public void ActualizarCorreousuario(int idCorreo, string correo, int id)
        {
            Correo = correo;
            Id = id;
            IdCorreo = idCorreo;

            sentenciaSql = @"UPDATE  Correos_Cma  SET
                                        correo=@correo,
                                        id=@id
                                        WHERE id_correo=@idCorreo";

            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@correo", Correo);
                cmd.Parameters.AddWithValue("Id", Id);
                cmd.Parameters.AddWithValue("@idCorreo", IdCorreo);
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

    }


    public class correHtml
    {
        #region Variables Globales
        string sentenciaSql = "";


        #endregion

        private int id_correo;
        private int id_Proyecto;
        private string correoHtml;
        private int idActualizacion;

        public int Id_correo
        {
            get { return id_correo; }
            set { id_correo = value; }
        }
        public int Id_Proyecto
        {
            get { return id_Proyecto; }
            set { id_Proyecto = value; }
        }
        public string CorreoHtml
        {
            get { return correoHtml; }
            set { correoHtml = value; }
        }
        public int IdActualizacion
        {
            get { return idActualizacion; }
            set { idActualizacion = value; }
        }


        public int insertarCorreoHtlm(correHtml correo)
        {
            sentenciaSql = @"insert into Correo_Divulgacion Values(@correohtm)SELECT SCOPE_IDENTITY()";
            int idCorreo = 0;
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@correohtm", correo.CorreoHtml);
                ConexionClass.AbrirConexion();
                idCorreo = Convert.ToInt32(cmd.ExecuteScalar());
                ConexionClass.CerraConexion();

            }
            catch (Exception)
            {
                ConexionClass.CerraConexion();
            }

            return idCorreo;
        }


        public string consultarCorreo(string codProyecto)
        {
            sentenciaSql = @"select c.correoHtml from
                                Proyectos AS p
                                JOIN Correo_Divulgacion AS c
                                ON c.id_correo=p.idCorreo
                                WHERE p.CodigoLetras=@cod";
            string correo = "";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@cod", codProyecto);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    correo = dr.GetString(0);
                }
            }
            catch (Exception)
            {
            }
            finally
            {
                ConexionClass.CerraConexion();
            }

            return correo;
        }
    }
}




