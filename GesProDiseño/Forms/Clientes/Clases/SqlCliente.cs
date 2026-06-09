using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Configuration;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using DaoLibrary;

namespace GesProDiseño.Forms.Clientes.Clases
{
    class SqlCliente
    {
        #region Variables Globales

        ClientesClase cc = new ClientesClase();
        COntactoClienteClase con = new COntactoClienteClase();

        #endregion

        public void insertar(string raz, string direccion, string cd, string pai, string tel, string mail, byte[] foto, string sigla, string nit)
        {
            string sentenciaSql = @"insert into Clientes values(@clien,@dire,@ciud,@pai,@tel,@ema,@log,@sig,@nit)";

            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@clien", raz);
                cmd.Parameters.AddWithValue("@dire", direccion);
                cmd.Parameters.AddWithValue("@ciud", cd);
                cmd.Parameters.AddWithValue("@pai", pai);
                cmd.Parameters.AddWithValue("@tel", tel);
                cmd.Parameters.AddWithValue("@ema", mail);
                cmd.Parameters.AddWithValue("@log", foto);
                cmd.Parameters.AddWithValue("@sig", sigla);
                cmd.Parameters.AddWithValue("@nit", nit);
                ConexionClass.AbrirConexion();
                cmd.ExecuteNonQuery();
                ConexionClass.CerraConexion();
                MessageBox.Show("Los datos fueron ingresados Correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception e)
            {

                ConexionClass.CerraConexion();
                MessageBox.Show(e.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }

        public ClientesClase ConsultaSql(int codCliente)
        {
            string sentenciaSql = @"select * from Clientes where Codigo_cliente=@cod";

            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@cod", codCliente);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    cc.CodCliente = codCliente;
                    cc.NomCLiente = dr.GetString(1);
                    cc.Direccion = dr.GetString(2);
                    cc.Ciudad = dr.GetString(3);
                    cc.Pais = dr.GetString(4);
                    cc.Telefono = dr.GetString(5);
                    cc.Email = dr.GetString(6);
                    cc.Sigla = dr.GetString(8);
                    cc.Nit = dr.GetString(9);
                    if (dr["Logo"] != DBNull.Value)
                    {
                        cc.Logo = (byte[])dr[7];
                    }
                    else
                    {
                        cc.Logo = null;
                    }


                }
                ConexionClass.CerraConexion();
            }
            catch (Exception e)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(e.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


            return cc;

        }


        public int validarSigla(ClientesClase sigla)
        {
            string sentenciaSql = @"SELECT COUNT(Sigla) FROM Clientes where Sigla=@sigla";
            int cantidad = 0;
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@sigla", sigla.Sigla);
                ConexionClass.AbrirConexion();
                cantidad = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception)
            {
                cantidad = 0;
            }
            finally
            {

                    ConexionClass.CerraConexion();
            }

            return cantidad;
        }


        public COntactoClienteClase ConsultaSqlContactos(int codContacto)
        {
            string sentenciaSql = @"select c.id_Contacto, 
                                    p.Nombre_Cliente,
                                    c.Nombre, 
                                    c.Apellido,
                                    c.celular,
                                    c.Cargo,
                                    c.email,
                                    c.foto,
                                    c.Estado 
                                    from Contactos_Clientes AS c
                                    JOIN Clientes as P
                                    ON c.Cod_cliente=p.Codigo_cliente
                                    where c.id_Contacto=@cod";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@cod", codContacto);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    con.Id = codContacto;
                    con.NomCliente = dr.GetString(1);
                    con.Nombre = dr.GetString(2);
                    con.Apellido = dr.GetString(3);
                    con.Celular = dr.GetString(4);
                    con.Cargo = dr.GetString(5);
                    con.Email = dr.GetString(6);
                    con.Estado = dr.GetString(8);
                    if (dr["foto"] != DBNull.Value)
                    {
                        con.Foto = (byte[])dr[7];
                    }
                    else
                    {
                        con.Foto = null;
                    }
                }
                ConexionClass.CerraConexion();
            }
            catch (Exception e)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(e.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            return con;

        }

        public void Actualizar(int cod, string raz, string direccion, string cd, string pai, string tel, string mail, byte[] foto, string sigla, string nit)
        {
            string sentenciaSql = @"UPDATE Clientes SET 
                                    Nombre_Cliente=@clien,
                                    Direccion=@dire,
                                    Ciudad=@ciud,
                                    Pais=@pai,
                                    Telefono=@tel,
                                    email=@ema,
                                    Logo=@log,
                                    Sigla=@sig,
                                    Nit=@nit
                                    Where Codigo_cliente=@cod";

            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@cod", cod);
                cmd.Parameters.AddWithValue("@clien", raz);
                cmd.Parameters.AddWithValue("@dire", direccion);
                cmd.Parameters.AddWithValue("@ciud", cd);
                cmd.Parameters.AddWithValue("@pai", pai);
                cmd.Parameters.AddWithValue("@tel", tel);
                cmd.Parameters.AddWithValue("@ema", mail);
                cmd.Parameters.AddWithValue("@log", foto);
                cmd.Parameters.AddWithValue("@sig", sigla);
                cmd.Parameters.AddWithValue("@nit", nit);
                ConexionClass.AbrirConexion();
                cmd.ExecuteNonQuery();
                ConexionClass.CerraConexion();
                MessageBox.Show("Los datos fueron actualizados Correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception e)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(e.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


        }

        public void insertarContacto(int codCliente, string Nombre, string Apelli, string cel, string carg, string mail, byte[] foto, string estado)
        {
            string sentenciaSql = @"insert into Contactos_Clientes values(@idClien,@Nom,@Ape,@cel,@Carg,@ema,@foto,@est)";

            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@idClien", codCliente);
                cmd.Parameters.AddWithValue("@Nom", Nombre);
                cmd.Parameters.AddWithValue("@Ape", Apelli);
                cmd.Parameters.AddWithValue("@cel", cel);
                cmd.Parameters.AddWithValue("@Carg", carg);
                cmd.Parameters.AddWithValue("@ema", mail);
                cmd.Parameters.AddWithValue("@foto", foto);
                cmd.Parameters.AddWithValue("@est", estado);
                ConexionClass.AbrirConexion();
                cmd.ExecuteNonQuery();
                ConexionClass.CerraConexion();
                MessageBox.Show("Los datos fueron ingresados Correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception e)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(e.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        public void ActualizarContacto(int id, int codCliente, string Nombre, string Apelli, string cel, string carg, string mail, byte[] foto, string estado)
        {
            string sentenciaSql = @"Update Contactos_Clientes set 
                                    Cod_cliente=@idClien,
                                    Nombre=@Nom,
                                    Apellido=@Ape,
                                    celular=@cel,
                                    Cargo=@Carg,
                                    email=@ema,
                                    foto=@foto,
                                    Estado=@est
                                    where id_Contacto=@id";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@idClien", codCliente);
                cmd.Parameters.AddWithValue("@Nom", Nombre);
                cmd.Parameters.AddWithValue("@Ape", Apelli);
                cmd.Parameters.AddWithValue("@cel", cel);
                cmd.Parameters.AddWithValue("@Carg", carg);
                cmd.Parameters.AddWithValue("@ema", mail);
                cmd.Parameters.AddWithValue("@foto", foto);
                cmd.Parameters.AddWithValue("@est", estado);
                ConexionClass.AbrirConexion();
                cmd.ExecuteNonQuery();
                ConexionClass.CerraConexion();
                MessageBox.Show("Los datos fueron Actualizados Correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception e)
            {

                ConexionClass.CerraConexion();
                MessageBox.Show(e.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }


    }
}
