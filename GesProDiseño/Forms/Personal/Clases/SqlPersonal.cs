using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using DaoLibrary;

namespace GesProDiseño.Forms.Personal.Clases
{
    public class SqlPersonal
    {
        #region Variables Globales
        string sentenciaSql = "";
        #endregion

        #region Obtener Nuevo Id
        public int ObtenerNuevoId()
        {
            sentenciaSql = @"SELECT ISNULL(MAX(id), 0) + 1 FROM Datos_Personal";
            ConexionClass ConexionClass = new ConexionClass();
            int nuevoId = 1;
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                ConexionClass.AbrirConexion();
                nuevoId = Convert.ToInt32(cmd.ExecuteScalar());
                ConexionClass.CerraConexion();
            }
            catch (Exception)
            {
                ConexionClass.CerraConexion();
            }
            return nuevoId;
        }
        #endregion

        #region Validar Cedula Duplicada
        public bool ExisteCedula(double cedula)
        {
            sentenciaSql = @"SELECT COUNT(*) FROM Datos_Personal WHERE CEDULA = @cedula";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@cedula", cedula);
                ConexionClass.AbrirConexion();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                ConexionClass.CerraConexion();
                return count > 0;
            }
            catch (Exception)
            {
                ConexionClass.CerraConexion();
                return false;
            }
        }
        #endregion

        #region Insertar Persona
        public bool InsertarPersona(string apellidosNombre, double cedula, string celular,
            string eps, string arp, string afp, int cargo, string direccion,
            string contacto, string telContacto, string contacto2, string telContacto2,
            string estadoCivil, DateTime? fechaNacimiento, string rh, DateTime? fechaIngreso)
        {
            int nuevoId = ObtenerNuevoId();

            sentenciaSql = @"INSERT INTO Datos_Personal
                (id, Apellidos_Nombre, CEDULA, NO_CEL, EPS, ARP, AFP, CARGO,
                 Direccion, Contacto, Tel_Contacto, Activo, Fec_Ret_Ingre,
                 Jefe_inmediato, Contacto2, Tel_Contacto2, EstadoCivil,
                 Fecha_Nacimiento, RH)
                VALUES
                (@id, @nombre, @cedula, @celular, @eps, @arp, @afp, @cargo,
                 @direccion, @contacto, @telContacto, @activo, @fechaIngreso,
                 @jefe, @contacto2, @telContacto2, @estadoCivil,
                 @fechaNacimiento, @rh)";

            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", nuevoId);
                cmd.Parameters.AddWithValue("@nombre", apellidosNombre);
                cmd.Parameters.AddWithValue("@cedula", cedula);
                cmd.Parameters.AddWithValue("@celular", celular);
                cmd.Parameters.AddWithValue("@eps", eps);
                cmd.Parameters.AddWithValue("@arp", arp);
                cmd.Parameters.AddWithValue("@afp", afp);
                cmd.Parameters.AddWithValue("@cargo", cargo);
                cmd.Parameters.AddWithValue("@direccion", direccion);
                cmd.Parameters.AddWithValue("@contacto", contacto);
                cmd.Parameters.AddWithValue("@telContacto", telContacto);
                cmd.Parameters.AddWithValue("@activo", true);
                cmd.Parameters.AddWithValue("@fechaIngreso", (object)fechaIngreso ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@jefe", 0);
                cmd.Parameters.AddWithValue("@contacto2", contacto2);
                cmd.Parameters.AddWithValue("@telContacto2", telContacto2);
                cmd.Parameters.AddWithValue("@estadoCivil", estadoCivil);
                cmd.Parameters.AddWithValue("@fechaNacimiento", (object)fechaNacimiento ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@rh", rh);

                ConexionClass.AbrirConexion();
                cmd.ExecuteNonQuery();
                ConexionClass.CerraConexion();
                MessageBox.Show("La persona fue creada correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al crear la persona: " + ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                ConexionClass.CerraConexion();
            }
        }
        #endregion

        #region Consultar Personal (Grid)
        public DataTable ConsultarPersonal(int codProceso, string busqueda, int filtroEstado)
        {
            sentenciaSql = @"SELECT d.id, d.Apellidos_Nombre AS Nombre,
                    CAST(d.CEDULA AS BIGINT) AS Cedula,
                    ISNULL(c.Descripcion, '') AS Cargo,
                    ISNULL(p.DESCRIPCION, '') AS Proceso,
                    CASE WHEN d.Activo = 1 THEN 'Activo' ELSE 'Inactivo' END AS Estado,
                    d.Activo
                FROM Datos_Personal d
                LEFT JOIN Cargos c ON d.CARGO = c.Cod_cargo
                LEFT JOIN Procesos p ON c.cod_proceso = p.COD_PRO
                WHERE (0 = @codProceso OR c.cod_proceso = @codProceso)
                  AND ('' = @busqueda OR d.Apellidos_Nombre LIKE '%' + @busqueda + '%'
                       OR CAST(d.CEDULA AS VARCHAR) LIKE '%' + @busqueda + '%')
                  AND (2 = @filtroEstado OR d.Activo = @filtroEstado)
                ORDER BY d.Apellidos_Nombre";

            ConexionClass ConexionClass = new ConexionClass();
            DataTable dt = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@codProceso", codProceso);
                cmd.Parameters.AddWithValue("@busqueda", busqueda ?? "");
                cmd.Parameters.AddWithValue("@filtroEstado", filtroEstado);
                ConexionClass.AbrirConexion();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                ConexionClass.CerraConexion();
            }
            catch (Exception)
            {
                ConexionClass.CerraConexion();
            }
            return dt;
        }
        #endregion

        #region Activar / Desactivar Persona
        public bool ActualizarEstado(int id, bool activo)
        {
            sentenciaSql = @"UPDATE Datos_Personal SET Activo = @activo WHERE id = @id";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@activo", activo);
                cmd.Parameters.AddWithValue("@id", id);
                ConexionClass.AbrirConexion();
                cmd.ExecuteNonQuery();
                ConexionClass.CerraConexion();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar estado: " + ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                ConexionClass.CerraConexion();
            }
        }
        #endregion
    }
}
