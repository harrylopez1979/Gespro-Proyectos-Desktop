using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;
using System.Data;
using DaoLibrary;

namespace GesProDiseño.Forms.Inicio.Clases
{
    class LoginUser
    {
        #region Variables Globales

        #endregion

        public int Autenticar(string usuario, string password)
        {
            string sql = @"SELECT id
                              FROM UsuariosGespro
                              WHERE Nomusuario = @nombre AND Password = @password";
            int id = 0;
            ConexionClass ConexionClass = new ConexionClass();
            try
            {

                using (SqlCommand command = new SqlCommand(sql, ConexionClass.Conexion("Conexion1")))
                {
                    ConexionClass.AbrirConexion();
                    command.Parameters.AddWithValue("@nombre", usuario);

                    string hash = Helper.EncodePassword(string.Concat(usuario, password));
                    command.Parameters.AddWithValue("@password", hash);
                    SqlDataReader dr = command.ExecuteReader();
                    if (dr.Read())
                    {
                        id = dr.GetInt32(0);
                    }
                    ConexionClass.CerraConexion();
                }


            }
            catch (Exception)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show("No es posible realizar la conexión contactese con el administrador", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return id;
        }

        public UsuarioEntity Insert(int idUsuario, string nombre, string password)
        {
            UsuarioEntity usuario = new UsuarioEntity();
            usuario.Idusuario = idUsuario;
            usuario.Nombre = nombre;
            usuario.Password = password;
            return Insert(usuario);
        }

        public UsuarioEntity Insert(UsuarioEntity usuario)
        {

            ConexionClass ConexionClass = new ConexionClass();

            string sql = @"INSERT INTO UsuariosGespro
                              VALUES (@id,@nom,@pass)
                            SELECT SCOPE_IDENTITY()";
            try
            {
                using (SqlCommand command = new SqlCommand(sql, ConexionClass.Conexion("Conexion1")))
                {
                    command.Parameters.AddWithValue("@id", usuario.Idusuario);
                    command.Parameters.AddWithValue("@nom", usuario.Nombre);
                    string password = Helper.EncodePassword(string.Concat(usuario.Nombre, usuario.Password));
                    command.Parameters.AddWithValue("@pass", password);
                    ConexionClass.AbrirConexion();
                    usuario.Id = Convert.ToInt32(command.ExecuteScalar());
                }
                MessageBox.Show("Los datos fueron agregados con exito", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Creando Usuario:" + ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return usuario;
        }


        public UsuarioEntity Update(UsuarioEntity usuario)
        {
            string sql = @"Update UsuariosGespro SET
                                    id=@iddatos,
                                    Nomusuario=@nom,
                                    Password=@Pass
                                    WHERE id_user=@id";
            ConexionClass ConexionClass = new ConexionClass();


            try
            {

                using (SqlCommand cmd = new SqlCommand(sql, ConexionClass.Conexion("Conexion1")))
                {
                    cmd.Parameters.AddWithValue("@id", usuario.Id);
                    cmd.Parameters.AddWithValue("@iddatos", usuario.Idusuario);
                    cmd.Parameters.AddWithValue("@nom", usuario.Nombre);
                    string password = Helper.EncodePassword(string.Concat(usuario.Nombre, usuario.Password));
                    cmd.Parameters.AddWithValue("@Pass", password);
                    ConexionClass.AbrirConexion();
                    cmd.ExecuteNonQuery();
                    ConexionClass.CerraConexion();
                }
                MessageBox.Show("Los datos fueron actualizados con exito", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Actualizando Usuario:" + ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


            return usuario;
        }

        public bool AutenticarExistenciaUsuario(UsuarioEntity usuario)
        {
            string sql = @"SELECT COUNT(*)
                              FROM UsuariosGespro
                              WHERE Nomusuario = @nombre ";

            ConexionClass ConexionClass = new ConexionClass();


            using (SqlCommand command = new SqlCommand(sql, ConexionClass.Conexion("Conexion1")))
            {
                command.Parameters.AddWithValue("@nombre", usuario.Nombre);
                ConexionClass.AbrirConexion();
                int count = Convert.ToInt32(command.ExecuteScalar());
                ConexionClass.CerraConexion();
                if (count == 0)
                    return false;
                else
                    return true;
            }

        }


        public string AutenticarExistenciaUsuarioUpdate(UsuarioEntity usuario)
        {
            string sql = @"SELECT id
                              FROM UsuariosGespro
                              WHERE Nomusuario = @nombre";
            string idusuario = "0";

            ConexionClass ConexionClass = new ConexionClass();


            try
            {

                using (SqlCommand command = new SqlCommand(sql, ConexionClass.Conexion("Conexion1")))
                {
                    command.Parameters.AddWithValue("@nombre", usuario.Nombre);
                    ConexionClass.AbrirConexion();
                    SqlDataReader dr = command.ExecuteReader();
                    if (dr.Read())
                    {
                        idusuario = Convert.ToString(dr.GetInt32(0));
                    }
                    ConexionClass.CerraConexion();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Autenticamdo al usuario:" + ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



            return idusuario;
        }


        public bool AutenticarExistenciaIdUsuario(UsuarioEntity usuario)
        {
            string sql = @"SELECT COUNT(*)
                              FROM Correos_Cma
                              WHERE id=@id ";

            ConexionClass ConexionClass = new ConexionClass();
            using (SqlCommand command = new SqlCommand(sql, ConexionClass.Conexion("Conexion1")))
            {
                command.Parameters.AddWithValue("@id", usuario.Idusuario);
                ConexionClass.AbrirConexion();
                int count = Convert.ToInt32(command.ExecuteScalar());
                ConexionClass.CerraConexion();

                if (count == 0)
                    return false;
                else
                    return true;
            }

        }


        public string[] datosUsuario(int id)
        {
            string sentenciaSql = @"SELECT 
                                    p.DESCRIPCION,
                                    p.LETRA,
                                    d.Apellidos_Nombre,
                                    c.Descripcion
                                    FROM Datos_Personal AS d
                                    JOIN Cargos AS c
                                    ON c.Cod_cargo=d.CARGO
                                    JOIN Procesos AS p
                                    ON p.COD_PRO=c.cod_proceso
                                    WHERE d.id=@id";
            string[] datos = new string[5];

            ConexionClass ConexionClass = new ConexionClass();


            try
            {
                using (SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1")))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    ConexionClass.AbrirConexion();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        datos[0] = dr.GetString(0);
                        datos[1] = dr.GetString(1);
                        datos[2] = dr.GetString(2);
                        datos[3] = dr.GetString(3);

                    }
                    ConexionClass.CerraConexion();
                }
            }
            catch
            {
                ConexionClass.CerraConexion();
            }


            return datos;
        }


    }
}
