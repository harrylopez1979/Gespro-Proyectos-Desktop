using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;
using GesProDiseño.Forms.ControlUser.Base_Dibujo.Clases;
using System.Globalization;

namespace GesProDiseño.Forms.ControlUser.Base_Dibujo
{
    public partial class FrmCrearMateriales : UserControl
    {
        #region Variables
        string decimalSeparator = System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
        #endregion

        #region Instancias de Clase
        CargarControlesGenerales cc = new CargarControlesGenerales();
        BaseElementosSql bes = new BaseElementosSql();
        BaseMateriales bm = new BaseMateriales();
        #endregion

        #region Constructores
        public FrmCrearMateriales()
        {
            InitializeComponent();
        }
        #endregion

        #region Eventos Controles
        #region Eventos Formulario
        private void FrmCrearMateriales_Load(object sender, EventArgs e)
        {
            CargarControlesGenerales cc = new CargarControlesGenerales();
            cc.cargar_combo_general(CbCalidadMaterial, "Id_Calidad_Material","Codigo", "CalidadMateriales");
            cc.cargar_combo_general(CbTipoPerfil, "Id_Tipo_Perfil", "Nomenclatura", "Tipo_Perfil");
            cc.cargar_combo_general(CbCodigoEsquema, "id_Corte", "id_Corte", "ParametrosCorte");
            txtDespunte.Clear();
            TxtEspesor.Clear();
        }
        #endregion

        #region Eventos Botones
        private void TsAbrirConsulta_Click(object sender, EventArgs e)
        {
            FrmConsultaMateriales fcm = new FrmConsultaMateriales();
            fcm.Show(this);
        }

        private void TsBtLimpiar_Click(object sender, EventArgs e)
        {
            BorrarControles();
        }

        private void CbCodigoEsquema_SelectedIndexChanged(object sender, EventArgs e)
        {
            ParametrosCorte pc;
            int i = 0;
            string dato = CbCodigoEsquema.Text;
            bool result = int.TryParse(dato, out i);

            if (result == true)
            {
                pc = bes.ConsultaParametros(Convert.ToInt32(dato));
                if (pc != null)
                {
                    txtDespunte.Text = pc.Despunte + "";
                    TxtEspesor.Text = pc.Espesor + "";
                }
            }

        }

        private void TxtPeso_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (TxtPeso.Text.Contains('.'))
            {
                if (!char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
            else
            {
                if (!char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }

                if (e.KeyChar == '.')
                {
                    e.Handled = false;
                }
            }

        }

        #endregion
        #endregion

        #region Validar Controles

        private Boolean validar_datos_controles()
        {
            errorProvider1.Clear();
            int contador = 0;
            if (TxtDescripcion.Text == String.Empty)
            {
                errorProvider1.SetError(TxtDescripcion, "Debe Ingresar la descripcion del Material");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(TxtDescripcion, "");
            }

            if (TxtDescripcionTekla.Text == String.Empty)
            {
                errorProvider1.SetError(TxtDescripcionTekla, "Debe Ingresar la descripcion del Material");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(TxtDescripcionTekla, "");
            }


            if (TxtPeso.Text == String.Empty)
            {
                errorProvider1.SetError(TxtPeso, "Debe ingresar el peso deacuerdo a la unidad de medida");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(TxtPeso, "");
            }

            if (CbLongitud.Text == string.Empty)
            {
                errorProvider1.SetError(CbLongitud, "Debe seleccionar la longitud del material");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(CbLongitud, "");
            }



            if (CbUnidad.Text == string.Empty)
            {
                errorProvider1.SetError(CbUnidad, "Debe seleccionar el tipo de unidad para este material");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(CbUnidad, "");
            }


            if (CbCalidadMaterial.Text == string.Empty)
            {
                errorProvider1.SetError(CbCalidadMaterial, "Debe seleccionar la calidad  para este material");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(CbCalidadMaterial, "");
            }


            if (CbTipoPerfil.Text == string.Empty)
            {
                errorProvider1.SetError(CbTipoPerfil, "Debe seleccionar el tipo de perfil para este material");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(CbTipoPerfil, "");
            }


            if (CbCodigoEsquema.Text == string.Empty)
            {
                errorProvider1.SetError(CbCodigoEsquema, "Debe seleccionar el tipo de parametro de corte");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(CbCodigoEsquema, "");
            }

            if (contador > 0)
                return true;
            else
                return false;

       }

        private bool validar_controles_para()
        {
            errorProvider1.Clear();
            int cont = 0;
            
            if (TxtEspesor.Text == "")
            {
                errorProvider1.SetError(TxtEspesor, "Debe Ingresar un espesor de corte o 0");
                cont += 1;
            }
            else
            {
                errorProvider1.SetError(TxtEspesor, "");
            }

            if (txtDespunte.Text == "")
            {
                errorProvider1.SetError(txtDespunte, "Debe Ingresar un valor de despunte en la maquina o 0");
                cont += 1;
            }
            else
            {
                errorProvider1.SetError(txtDespunte, "");
            }
            if (cont > 0)
                return true;
            else
                return false;

        }
        #endregion

        #region Propiedades Control
        public string Codigo
        {
            get { return TxtCodigo.Text;}
            set { TxtCodigo.Text = value;}
        }

        public string Descripcion
        {
            get { return TxtDescripcion.Text; }
            set { TxtDescripcion.Text = value; }
        }

        public string DescripcionTekla
        {
            get { return TxtDescripcionTekla.Text; }
            set { TxtDescripcionTekla.Text = value; }
        }

        public string Peso
        {
            get { return TxtPeso.Text; }
            set { TxtPeso.Text = value; }
        }

        public string Longitud
        {
            get { return CbLongitud.Text; }
            set { CbLongitud.Text = value; }
        }

        public string Unidad
        {
            get { return CbUnidad.Text; }
            set { CbUnidad.Text = value; }
        }

        public string Calidad
        {
            get { return CbCalidadMaterial.Text; }
            set { CbCalidadMaterial.Text = value; }
        }

        public string Tipo
        {
            get { return CbTipoPerfil.Text; }
            set { CbTipoPerfil.Text = value; }
        }


        public string Esquema
        {
            get { return CbCodigoEsquema.Text; }
            set { CbCodigoEsquema.Text = value;
            ParametrosCorte pc;
            int i = 0;
            string dato = CbCodigoEsquema.Text;
            bool result = int.TryParse(dato, out i);

            if (result == true)
            {
                pc = bes.ConsultaParametros(Convert.ToInt32(dato));
                if (pc != null)
                {
                    txtDespunte.Text = pc.Despunte + "";
                    TxtEspesor.Text = pc.Espesor + "";
                }
            }
            }
        }
    
        #endregion

        #region Borrar controles
        public void BorrarControles()
        {
            TxtCodigo.Clear();
            TxtDescripcion.Clear();
            TxtDescripcionTekla.Clear();
            TxtPeso.Clear();
            CbLongitud.Text = "";
            CbUnidad.Text = "";
            CbCalidadMaterial.Text = "";
            CbTipoPerfil.Text = "";
            CbCodigoEsquema.Text = "";
            txtDespunte.Clear();
            TxtEspesor.Clear();


        }

        public void BorrarParametros()
        {
            txtDespunte.Clear();
            TxtEspesor.Clear();
            CbCodigoEsquema.Text = "";
        }
        #endregion

        #region COntroles Parametros de Corte

        private void TsAgregarParametro_Click(object sender, EventArgs e)
        {
            if (validar_controles_para() == false)
            {
                bes.insertarParametros(Convert.ToInt32(txtDespunte.Text), Convert.ToInt32(TxtEspesor.Text));
                CbCodigoEsquema.DataSource = null;
                cc.cargar_combo_general(CbCodigoEsquema, "id_Corte", "id_Corte", "ParametrosCorte");
                BorrarParametros();

            }

        }

        #endregion

        #region Botones Parametros Corte
        private void TsActualizarParametro_Click(object sender, EventArgs e)
        {
            if (validar_controles_para() == false)
            {
                bes.ActualizarParametros(Convert.ToInt32(CbCodigoEsquema.Text), Convert.ToInt32(txtDespunte.Text), Convert.ToInt32(TxtEspesor.Text));
            }
        }

        private void TsBorrarDatosPara_Click(object sender, EventArgs e)
        {
            BorrarParametros();
        }

        private void TsCrearMateriales_Click(object sender, EventArgs e)
        {
            
            if (validar_datos_controles() == false)
            {
                if (MessageBox.Show("¿Desea crear el registro?", "Aviso", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    string PESO = (TxtPeso.Text).Replace(".", decimalSeparator);
                    double pesoCon = Convert.ToDouble(PESO);
                    bes.insertMateriales(TxtDescripcion.Text, TxtDescripcionTekla.Text, pesoCon, Convert.ToInt32(CbLongitud.SelectedValue),
                        CbUnidad.Text, Convert.ToInt32(CbCalidadMaterial.SelectedValue), Convert.ToInt32(CbTipoPerfil.SelectedValue), Convert.ToInt32(CbCodigoEsquema.Text));
                    BorrarControles();
                }
            }
            else
            {
                MessageBox.Show("!!Debe Diligenciar todos los campos¡¡", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void TsActualizar_Click(object sender, EventArgs e)
        {
            if (validar_datos_controles() == false)
            {
                if (MessageBox.Show("¿Desea Actualizar el registro?", "Aviso", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    
                    string PESO = (TxtPeso.Text).Replace(".", decimalSeparator);
                    double pesoCon = Convert.ToDouble(PESO);
                    bes.ActualizartMateriales(Convert.ToInt32(TxtCodigo.Text), TxtDescripcion.Text, TxtDescripcionTekla.Text, pesoCon, Convert.ToInt32(CbLongitud.SelectedValue),
                        CbUnidad.Text, Convert.ToInt32(CbCalidadMaterial.SelectedValue), Convert.ToInt32(CbTipoPerfil.SelectedValue), Convert.ToInt32(CbCodigoEsquema.Text));
                    BorrarControles();
                }
            }
            else
            {
                MessageBox.Show("!!Debe Diligenciar todos los campos¡¡", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        #endregion

        

       
    
    }
}
