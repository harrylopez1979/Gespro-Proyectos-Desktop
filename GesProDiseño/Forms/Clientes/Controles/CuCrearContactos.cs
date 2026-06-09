using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using GesProDiseño.Forms.Clientes.Clases;
using System.Drawing.Imaging;
using System.IO;

namespace GesProDiseño.Forms.Clientes.Controles
{
    public partial class CuCrearContactos : UserControl
    {
        CargarControlesGenerales cc = new CargarControlesGenerales();
        Byte[] ByteImage;

        /// <summary>
        /// Cuando es > 0, el cliente fue pre-seleccionado externamente (desde proyecto).
        /// Se usa directamente al guardar en lugar de leer SelectedValue del combo,
        /// que es poco fiable con DataView + Sorted=true.
        /// </summary>
        private int _codClienteFijo = 0;
        
        #region constructores
        public CuCrearContactos()
        {
            InitializeComponent();
            cargarCombo();
            TsBtActualizar.Enabled = false;
           
        }


        public CuCrearContactos(int codigo)
        {
            InitializeComponent();
            cargarCombo();
            consultaSqlContacto(codigo);
            TsBtCrear.Enabled = false;

        }
        #endregion

        #region sentencias sql
        public void cargarCombo()
        {
            cc.cargar_combo_general(CbRazonSocial, "Codigo_cliente", "Nombre_Cliente", "Clientes");
        }

        public void slqConsultas(int raz, string nombre, string apellido, string cel, string cargo, string mail, string tipo, string estado)
        {
            COntactoClienteClase CC = new COntactoClienteClase();
            CuCrearClientes CCl = new CuCrearClientes();
            SqlCliente sc = new SqlCliente();
            


            if (PbFotoContacto.Image == null)
            {
               ByteImage = CCl.ConvertImageToByteArray(global::GesProDiseño.Properties.Resources.imagenNodisponible, ImageFormat.Jpeg);
            }
            else
            {
                ByteImage = CCl.ConvertImageToByteArray(PbFotoContacto.Image, ImageFormat.Jpeg);
            }
            CC.Id = Convert.ToInt32(LbId.Text);
            CC.CodCliente = raz;
            CC.Nombre = nombre;
            CC.Apellido = apellido;
            CC.Celular = cel;
            CC.Cargo = cargo;
            CC.Email = mail;
            CC.Foto = ByteImage;
            CC.Estado = estado;

            if (tipo.Equals("Agregar"))
            {
                sc.insertarContacto(CC.CodCliente, CC.Nombre, CC.Apellido, CC.Celular, CC.Cargo, CC.Email, CC.Foto, CC.Estado);
                borrar_Controles();
                MessageBox.Show("Contacto creado exitosamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            if (tipo.Equals("Actualizar"))
            {
                sc.ActualizarContacto(CC.Id, CC.CodCliente, CC.Nombre, CC.Apellido, CC.Celular, CC.Cargo, CC.Email, CC.Foto, CC.Estado);
                MessageBox.Show("Contacto actualizado exitosamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            // Navegar de vuelta según el contexto (SplitContainer o TabControl)
            SplitContainer sp = this.Parent.Parent as SplitContainer;
            if (sp != null)
            {
                CuConsultaContactos cco = new CuConsultaContactos();
                cco.Dock = System.Windows.Forms.DockStyle.Fill;
                sp.Panel2.Controls.Clear();
                sp.Panel2.Controls.Add(cco);
                cco.ampliar_data();
            }
            else
            {
                // Viene desde FrmConsultaContactos con TabControl — cambiar a pestaña Buscar y refrescar
                TabPage tabPage = this.Parent as TabPage;
                if (tabPage != null)
                {
                    TabControl tabControl = tabPage.Parent as TabControl;
                    if (tabControl != null && tabControl.TabPages.Count > 0)
                    {
                        tabControl.SelectedIndex = 0;
                        // Buscar el form padre para refrescar el grid
                        Form formPadre = this.FindForm();
                        if (formPadre != null)
                        {
                            formPadre.GetType().GetMethod("RefrescarGrid",
                                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)?.Invoke(formPadre, null);
                        }
                    }
                }
            }
        }


        private void consultaSqlContacto(int codigo)
        {
            SqlCliente sc = new SqlCliente();
            COntactoClienteClase cc = new COntactoClienteClase();

            cc = sc.ConsultaSqlContactos(codigo);
            LbId.Text = cc.Id +"";
            CbRazonSocial.Text = cc.NomCliente;
            txtNombre.Text = cc.Nombre;
            txtApellido.Text = cc.Apellido;
            txtCargo.Text = cc.Cargo;
            TxtTelefono.Text = cc.Celular;
            TxtEmail.Text = cc.Email;
            CbEstado.Text = cc.Estado;
            if (cc.Foto != null)
            {

                ByteImage = cc.Foto;
                MemoryStream ms = new MemoryStream(ByteImage);
                Image img = System.Drawing.Image.FromStream(ms);
                PbFotoContacto.Image = img;
            }
        }


        /// <summary>
        /// Pre-selecciona el cliente en el ComboBox y lo deshabilita
        /// para que no pueda ser modificado. Se usa cuando el formulario
        /// se abre desde el contexto de un proyecto con cliente ya elegido.
        /// Itera explícitamente sobre el DataView para evitar fallos silenciosos
        /// de SelectedValue cuando el tipo de dato no coincide exactamente.
        /// </summary>
        public void PreseleccionarCliente(int codCliente)
        {
            _codClienteFijo = codCliente;   // <-- fuente de verdad al guardar

            for (int i = 0; i < CbRazonSocial.Items.Count; i++)
            {
                DataRowView fila = CbRazonSocial.Items[i] as DataRowView;
                if (fila != null && Convert.ToInt32(fila["Codigo_cliente"]) == codCliente)
                {
                    CbRazonSocial.SelectedIndex = i;
                    break;
                }
            }
            CbRazonSocial.Enabled = false;
        }

        private void borrar_Controles()
        {
            // Si el combo está bloqueado (cliente pre-seleccionado desde proyecto),
            // conservar la selección para que el siguiente contacto sea del mismo cliente.
            if (CbRazonSocial.Enabled)
                CbRazonSocial.SelectedIndex = -1;

            txtNombre.Clear();
            txtApellido.Clear();
            txtCargo.Clear();
            TxtEmail.Clear();
            TxtTelefono.Clear();
            PbFotoContacto.Image = global::GesProDiseño.Properties.Resources.imagenNodisponible;
            CbEstado.Text = "";
        }


        #endregion

        #region errorProvider

        public int validarControles()
        {
            CuCrearClientes cc = new CuCrearClientes();
            int contador = 0;
            errorProvider1.Clear();
            if (CbRazonSocial.Text == "")
            {
                errorProvider1.SetError(CbRazonSocial, "Debe seleccionar el cliente");
                contador += 1;
            }else{
                errorProvider1.SetError(CbRazonSocial, "");
            }

            if (txtNombre.Text == "")
            {
                errorProvider1.SetError(txtNombre, "Debe ingresar el nombre de contacto");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(txtNombre, "");
            }

            if (txtApellido.Text == "")
            {
                errorProvider1.SetError(txtApellido, "Debe ingresar el apellido del contacto");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(txtApellido, "");
            }


            if (txtCargo.Text == "")
            {
                errorProvider1.SetError(txtApellido, "Debe ingresar el cargo del contacto");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(txtApellido, "");
            }

            if (TxtTelefono.Text == "")
            {
                errorProvider1.SetError(TxtTelefono, "Debe ingresar el No de teléfono o celular del contacto");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(TxtTelefono, "");
            }


            if (TxtTelefono.Text == "")
            {
                errorProvider1.SetError(TxtTelefono, "Debe ingresar el No de teléfono o celular del contacto");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(TxtTelefono, "");
            }

            string corre = TxtEmail.Text;
            if (cc.email_bien_escrito(corre)==false)
            {
                errorProvider1.SetError(TxtEmail, "!!la dirección de correo no es valida¡¡, Ejemplo: correo@empresa.com");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(TxtEmail, "");
            }


            if (CbEstado.Text == "")
            {
                errorProvider1.SetError(CbEstado, "Debe seleccionar el estado del contacto: Activo,Retirado, Vacaciones");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(CbEstado, "");
            }

            return contador;
        }
        #endregion

        /// <summary>
        /// Devuelve el código de cliente que debe usarse al insertar/actualizar.
        /// Si el combo fue bloqueado externamente, usa el campo fijo;
        /// de lo contrario lee el ítem seleccionado directamente del DataRowView
        /// (más fiable que SelectedValue con DataView + Sorted=true).
        /// </summary>
        private int ObtenerCodCliente()
        {
            if (_codClienteFijo > 0)
                return _codClienteFijo;

            DataRowView fila = CbRazonSocial.SelectedItem as DataRowView;
            if (fila != null)
                return Convert.ToInt32(fila["Codigo_cliente"]);

            return 0;
        }

        #region Eventos Botones

        private void TsBtCrear_Click(object sender, EventArgs e)
        {
            if (validarControles() > 0)
            {
                MessageBox.Show("Los datos no han sido ingresados correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                slqConsultas(ObtenerCodCliente(), txtNombre.Text, txtApellido.Text,
                             TxtTelefono.Text, txtCargo.Text, TxtEmail.Text, "Agregar", CbEstado.Text);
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
                PbFotoContacto.Image = Image.FromFile(opcion);
            }
        }


        private void TsBtActualizar_Click(object sender, EventArgs e)
        {
            if (validarControles() > 0)
            {
                MessageBox.Show("Los datos no han sido ingresados correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                slqConsultas(ObtenerCodCliente(), txtNombre.Text, txtApellido.Text,
                             TxtTelefono.Text, txtCargo.Text, TxtEmail.Text, "Actualizar", CbEstado.Text);
            }

        }

        #endregion

        
    }
}
