using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;
using System.Drawing;
using DaoLibrary;

namespace GesProDiseño
{
    public class CargarControlesGenerales
    {


        int id_tabla;

        public void cargar_combo_general(ComboBox combo, string id, string campo, string tabla)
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




        public void cargar_combo_general_ConParametro(ComboBox combo, string id, string campo, string tabla, string parametro, int idParametro)
        {

            string sentenciaSql = @"select " + id + "," + campo + " from " + tabla + " where " + parametro + "=@paramet";
            ConexionClass ConexionClass = new ConexionClass();

            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@paramet", idParametro);
                DataSet ds = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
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

        public void cargar_combo_general_Id(ComboBox combo, string id, string campo, string tabla, int idProceso, string sentenciaSql)
        {

            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", idProceso);
                DataSet ds = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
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

        public int mayor_valor_id_tabla(string tabla, string campo)
        {
            string sentenciaSql = @"SELECT MAX(" + campo + ") FROM " + tabla;

            ConexionClass ConexionClass = new ConexionClass();

            SqlCommand CMD = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
            SqlDataReader dr;
            ConexionClass.AbrirConexion();

            dr = CMD.ExecuteReader();
            if (dr.Read())
                id_tabla = Convert.ToInt32(dr.GetInt32(0));
            ConexionClass.CerraConexion();


            return id_tabla;

        }

        public void crear_tab_NuevaFor(TabControl tab, string titulo)
        {


            TabPage tb = new TabPage();
            tb.BackColor = System.Drawing.Color.DimGray;
            tb.Padding = new System.Windows.Forms.Padding(3);
            tb.Text = titulo;
            tb.ToolTipText = titulo;
            tb.Padding = new System.Windows.Forms.Padding(3);
            tb.Size = new System.Drawing.Size(841, 566);
            tb.Location = new System.Drawing.Point(4, 24);
            //tb.Controls.Add(nom);
            tab.TabPages.Add(tb);
            tab.SelectedTab = tb;
        }

        public void cargarDataGridGeneral(DataGridView data, string sentenciaSql, int alturaFila)
        {
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dr);
                data.DataSource = dt;
                ConexionClass.CerraConexion();
                //data.DefaultCellStyle.ForeColor = Color.Black;
            }
            catch (Exception e)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(e.Message.ToString(), "Error Cargando Los Datos Tabla Base", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


            foreach (DataGridViewRow row in data.Rows)
            {
                row.Height = alturaFila;

            }

        }

        public void registroMovimientosGespro(RegistroMovimientos registro)
        {
            string sentenciaSql = @"insert into Reg_Movi_Gespro Values(@id,@cod, @tab, @fec,@tipo, @equi)";
            ConexionClass ConexionClass = new ConexionClass();

            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", registro.Id);
                cmd.Parameters.AddWithValue("@cod", registro.CodigoRegistro);
                cmd.Parameters.AddWithValue("@tab", registro.TablaAfectada);
                cmd.Parameters.AddWithValue("@fec", registro.Fecha);
                cmd.Parameters.AddWithValue("@tipo", registro.TipoMovimiento);
                cmd.Parameters.AddWithValue("@equi", registro.Equipo);
                ConexionClass.AbrirConexion();
                cmd.ExecuteNonQuery();
                ConexionClass.CerraConexion();

            }
            catch (Exception)
            {
                ConexionClass.CerraConexion();
            }

        }

        public List<DatosUsuario> datosEmpleadoCma()
        {

            string sentenciaSql = @"SELECT id, Apellidos_Nombre, CARGO From Datos_Personal WHERE 
                                                                CARGO=@CAR1 OR 
                                                                CARGO=@CAR2 OR 
                                                                CARGO=@CAR3 OR 
                                                                CARGO=@CAR4 OR 
                                                                CARGO=@CAR5 OR 
                                                                CARGO=@CAR6 OR 
                                                                CARGO=@CAR7 OR 
                                                                CARGO=@CAR8 OR 
                                                                CARGO=@CAR9";
            List<DatosUsuario> list = new List<DatosUsuario>();

            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@CAR1", 1);
                cmd.Parameters.AddWithValue("@CAR2", 2);
                cmd.Parameters.AddWithValue("@CAR3", 3);
                cmd.Parameters.AddWithValue("@CAR4", 5);
                cmd.Parameters.AddWithValue("@CAR5", 8);
                cmd.Parameters.AddWithValue("@CAR6", 7);
                cmd.Parameters.AddWithValue("@CAR7", 9);
                cmd.Parameters.AddWithValue("@CAR8", 10);
                cmd.Parameters.AddWithValue("@CAR9", 23);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new DatosUsuario(dr.GetInt32(0), dr.GetString(1)));
                }
                ConexionClass.CerraConexion();

            }
            catch (Exception)
            {
                ConexionClass.CerraConexion();
                //MessageBox.Show(e.Message.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


            return list;
        }


    }

    public class RegistroMovimientos
    {
        private int id;
        private string codigoRegistro;
        private string tablaAfectada;
        DateTime fecha;
        private string tipoMovimiento;
        private string equipo;


        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public string CodigoRegistro
        {
            get { return codigoRegistro; }
            set { codigoRegistro = value; }
        }
        public string TablaAfectada
        {
            get { return tablaAfectada; }
            set { tablaAfectada = value; }
        }
        public DateTime Fecha
        {
            get { return fecha; }
            set { fecha = value; }
        }
        public string TipoMovimiento
        {
            get { return tipoMovimiento; }
            set { tipoMovimiento = value; }
        }
        public string Equipo
        {
            get { return equipo; }
            set { equipo = value; }
        }

    }

    public class DatosUsuario
    {
        string nombre;
        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        int idUsuario;
        public int IdUsuario
        {
            get { return idUsuario; }
            set { idUsuario = value; }
        }

        public DatosUsuario(int id, string nombre)
        {
            this.Nombre = nombre;
            this.IdUsuario = id;
        }
    }

}
