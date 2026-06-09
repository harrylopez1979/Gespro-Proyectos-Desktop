using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using GesProDiseño.Forms.Generales.Clases;

namespace GesProDiseño.Forms.Gestion_Produccion.Controles
{
    public partial class CUContratistas : UserControl
    {
        #region Variables Globales
        ExpresionesRegulares er = new ExpresionesRegulares();
        #endregion
        #region Constructores
        public CUContratistas()
        {
            InitializeComponent();
        }

        #endregion


        #region Validar Controles
        int validar_controles()
        {
            int cantidad = 0;
            if (TxtNit.Text == "")
            {
                errorProvider1.SetError(TxtNit, "Debe Ingresar un Nit para el contratista");
                cantidad += 1;
            }
            else
            {
                errorProvider1.SetError(TxtNit, "");
            }
            if (TxtRazonSocial.Text == "")
            {
                errorProvider1.SetError(TxtRazonSocial, "Debe Ingresar la razón social del contratista");
                cantidad += 1;
            }
            else
            {
                errorProvider1.SetError(TxtRazonSocial, "");
            }

            if (TxtDireccion.Text == "")
            {
                errorProvider1.SetError(TxtDireccion, "Debe Ingresar la dirección del Contrartista");
                cantidad += 1;
            }
            else
            {
                errorProvider1.SetError(TxtDireccion, "");
            }

            if (TxtTelefono.Text == "")
            {
                errorProvider1.SetError(TxtTelefono, "Debe Ingresar el número de teléfono del contratista");
                cantidad += 1;
            }
            else
            {
                errorProvider1.SetError(TxtTelefono, "");
            }

            if (er.email_bien_escrito(Convert.ToString(TxtEmail.Text))==false)
            {
                errorProvider1.SetError(TxtEmail, "El mail debe ingresarse con el siguiente formato: sucorreo@cma.com");
                cantidad += 1;
            }
            else
            {
                errorProvider1.SetError(TxtEmail, "");
            }
            if (TxtSigla.Text == "")
            {
                errorProvider1.SetError(TxtSigla, "Debe Asignarle una sigla al contratista");
                cantidad += 1;
            }
            else
            {
                errorProvider1.SetError(TxtSigla, "");
            }
            return cantidad;
        }
        #endregion

        

        #region Eventos Controles
        private void BtAgregarContratista_Click(object sender, EventArgs e)
        {
            if (validar_controles() > 0)
            {
                MessageBox.Show("Debe ingresar los datos completos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {

            }

        }
        #endregion

    }
}
