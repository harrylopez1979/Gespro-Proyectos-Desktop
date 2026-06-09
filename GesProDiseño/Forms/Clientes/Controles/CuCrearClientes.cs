using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using System.Drawing.Imaging;
using GesProDiseño.Forms.Clientes.Clases;
using System.Text.RegularExpressions;

namespace GesProDiseño.Forms.Clientes.Controles
{
    public partial class CuCrearClientes : UserControl
    {

        #region Desclaracion Variables Globales
        System.Drawing.Image img = new Bitmap(global::GesProDiseño.Properties.Resources.imagenNodisponible);
        int codCliente;
        byte[] ByteImage;
        public event EventHandler ClienteCreado;
        #endregion

        #region Instancia de Clases
        ClientesClase cli = new ClientesClase();
        SqlCliente sc = new SqlCliente();
        #endregion

        #region Constructores
        public CuCrearClientes()
        {
            InitializeComponent();
            TsBtActualizar.Enabled = false;
        }

        public CuCrearClientes(int codCliente)
        {
            this.codCliente = codCliente;
            InitializeComponent();
            consultaSql(codCliente);
            TsBtCrear.Enabled = false;
  
        }

        #endregion

        #region validar botones
        public int validadBotones()
        {
            int contador = 0;
            errorProvider1.Clear();
            if (TxtRazonSocial.Text == "")
            {
                errorProvider1.SetError(TxtRazonSocial, "Debe Ingresar la razón social del cliente");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(TxtRazonSocial, "");
            }

            if (TxtDireccion.Text == "")
            {
                errorProvider1.SetError(TxtDireccion, "Debe Ingresar la direcciond del cliente");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(TxtDireccion, "");
            }


            if (TxtCiudad.Text == "")
            {
                errorProvider1.SetError(TxtCiudad, "Debe Ingresar la ciudad del cliente");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(TxtCiudad, "");
            }

            if (TxtPais.Text == "")
            {
                errorProvider1.SetError(TxtPais, "Debe Ingresar el pais del cliente");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(TxtPais, "");
            }

            if (TxtTelefono.Text == "")
            {
                errorProvider1.SetError(TxtTelefono, "Debe Ingresar el teléfono del cliente");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(TxtTelefono, "");
            }

            if (TxtEmail.Text == "")
            {
                errorProvider1.SetError(TxtEmail, "Debe Ingresar el e-mail del cliente");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(TxtEmail, "");
            }

            string corre = TxtEmail.Text;
            if (email_bien_escrito(corre) == false)
            {
                errorProvider1.SetError(TxtEmail, "!!la dirección de correo no es valida¡¡, Ejemplo: correo@empresa.com");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(TxtEmail, "");
            }

            if (TxtSigla.Text == "")
            {
                errorProvider1.SetError(TxtSigla, "Debe Ingresar una sigla que represente el cliente");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(TxtSigla, "");
            }


            if (txtNit.Text == "" || txtDigitoverificacion.Text == "")
            {
                errorProvider1.SetError(txtDigitoverificacion, "Debe ingresar el nit del cliente con digito de verificación");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(txtDigitoverificacion, "");
            }



            return contador;

        }
        #endregion

        #region eventos botones

        private void TsBtCrear_Click(object sender, EventArgs e)
        {

            if (validadBotones() > 0)
            {
                MessageBox.Show("!!Debe Diligenciar los datos correctamente¡¡", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                errorProvider1.Clear();
                SqlCliente sc = new SqlCliente();
                ClientesClase cc = new ClientesClase();
                cc.Sigla = TxtSigla.Text;
                if (sc.validarSigla(cc) > 0)
                {
                    MessageBox.Show("!!La sigla ya fue asignada a otro cliente, consulte la base de datos¡¡", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TxtSigla.Focus();
                    errorProvider1.SetError(TxtSigla, "!!La sigla ya fue asignada a otro cliente, por favor ingresar caracteres diferentes¡¡");
                }
                else
                {
                    slqConsultas(TxtRazonSocial.Text, TxtDireccion.Text, TxtCiudad.Text, TxtPais.Text, TxtTelefono.Text, TxtEmail.Text, "Agregar", TxtSigla.Text, txtNit.Text + "-" + txtDigitoverificacion.Text);
                }
            }
        }


        private void BtAgregar_Click(object sender, EventArgs e)
        {
            OpenFileDialog od = new OpenFileDialog();
            od.Filter = "Archivos de Imagen|*.jpg";
            od.Title = "Seleccione Imagen";
            od.FileName = "";
            if (od.ShowDialog() == DialogResult.OK)
            {
                string opcion = od.FileName;
                PbLogoEmpresa.Image = Image.FromFile(opcion);
            }
        }


        private void TsActualizar_Click(object sender, EventArgs e)
        {
            if (validadBotones() > 0)
            {
                MessageBox.Show("!!Debe Diligenciar los datos correctamente¡¡", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                slqConsultas(TxtRazonSocial.Text, TxtDireccion.Text, TxtCiudad.Text, TxtPais.Text, TxtTelefono.Text, TxtEmail.Text, "Actualizar", TxtSigla.Text, txtNit.Text + "-" +  txtDigitoverificacion.Text);
            }

        }
        #endregion

        #region Manejo Sql
        public void slqConsultas(string raz, string direccion, string cd, string pai, string tel, string mail, string tipo, string sigla, string nit)
        {
            int codiClinete;
            if(TxtCodigo.Text != "")
            {
            codiClinete = Convert.ToInt32(TxtCodigo.Text);
            }
            if (PbLogoEmpresa.Image == null)
            {
                ByteImage = ConvertImageToByteArray(global::GesProDiseño.Properties.Resources.imagenNodisponible, ImageFormat.Jpeg);
            }
            else
            {
                ByteImage = ConvertImageToByteArray(PbLogoEmpresa.Image, ImageFormat.Jpeg);
            }
            
            cli.NomCLiente = raz;
            cli.Direccion = direccion;
            cli.Ciudad = cd;
            cli.Pais = pai;
            cli.Telefono = tel;
            cli.Email = mail;
            cli.Logo = ByteImage;
            cli.Sigla = sigla;
            cli.Nit = nit;
            if (tipo.Equals("Agregar"))
            {
                sc.insertar(cli.NomCLiente, cli.Direccion, cli.Ciudad, cli.Pais, cli.Telefono, cli.Email, cli.Logo, cli.Sigla, cli.Nit);
                borrar_Controles();
                ClienteCreado?.Invoke(this, EventArgs.Empty);
            }

            if (tipo.Equals("Actualizar"))
            {
                sc.Actualizar(codCliente, cli.NomCLiente, cli.Direccion, cli.Ciudad, cli.Pais, cli.Telefono, cli.Email, cli.Logo, cli.Sigla, cli.Nit);
            }

            // Navegación en la pantalla principal (SplitContainer) — solo cuando no está en modal
            SplitContainer sp = this.Parent?.Parent as SplitContainer;
            if (sp != null)
            {
                CuConsultaClientes cco = new CuConsultaClientes();
                cco.Dock = System.Windows.Forms.DockStyle.Fill;
                cco.cargarDataClientes();
                sp.Panel2.Controls.Clear();
                sp.Panel2.Controls.Add(cco);
            }
        }


        public void consultaSql(int cod)
        {
            ClientesClase cli = new ClientesClase();
            cli = sc.ConsultaSql(cod);
            string codCli = Convert.ToString(cli.CodCliente);
            TxtCodigo.Text = codCli;
            TxtRazonSocial.Text = cli.NomCLiente;
            TxtDireccion.Text = cli.Direccion;
            TxtPais.Text = cli.Pais;
            TxtCiudad.Text = cli.Ciudad;
            TxtTelefono.Text = cli.Telefono;
            TxtEmail.Text = cli.Email;
            TxtSigla.Text = cli.Sigla;

            string digito = cli.Nit;
           string     digito1 = digito.Substring(0, 9);
           txtNit.Text = digito1;
           digito1 = digito.Substring(digito.Length - 1, 1);
           txtDigitoverificacion.Text = digito1;
            //MessageBox.Show(digito1); 
            if (cli.Logo != null)
            {
               
                ByteImage = cli.Logo;
                MemoryStream ms = new MemoryStream(ByteImage);
                Image img = System.Drawing.Image.FromStream(ms);
                PbLogoEmpresa.Image = img;
            }

        }

        #endregion

        #region expresiones regulares
        public Boolean email_bien_escrito(String email)
        {
            String expresion;
            expresion = "\\w+([-+.']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*";
            if (Regex.IsMatch(email, expresion))
            {
                if (Regex.Replace(email, expresion, String.Empty).Length == 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        #endregion

        #region metodos de conversion
        public byte[] ConvertImageToByteArray(System.Drawing.Image img, ImageFormat imageFormat)
        {
            byte[] ImageByte;
            try
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    img.Save(ms, imageFormat);
                    ImageByte = ms.ToArray();
                }
            }
            catch (Exception)
            {
                throw;
            }
            return ImageByte;
        }
        #endregion

        #region Borrar Datos

        public void borrar_Controles()
        {
            TxtCodigo.Clear();
            TxtRazonSocial.Clear();
            TxtDireccion.Clear();
            TxtCiudad.Clear();
            TxtEmail.Clear();
            TxtPais.Clear();
            TxtTelefono.Clear();
            TxtSigla.Clear();
            PbLogoEmpresa.Image = global::GesProDiseño.Properties.Resources.imagenNodisponible;
        }
        #endregion

        
    }
}
