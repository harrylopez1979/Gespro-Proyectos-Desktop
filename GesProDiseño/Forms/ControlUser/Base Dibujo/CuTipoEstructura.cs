using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using GesProDiseño.Forms.ControlUser.Base_Dibujo.Clases;
using GesProDiseño.Forms.Proyectos.Clases;
using GesProDiseño.Forms.ControlUser.Almacen.Clases;

namespace GesProDiseño.Forms.ControlUser.Base_Dibujo
{
    public partial class CuTipoEstructura : UserControl
    {
        #region variables
        public event EventHandler EstructuraCreada;
        #endregion

        #region instancias declase
        BaseElementosSql sq = new BaseElementosSql();
        CargarControlesGenerales cCont = new CargarControlesGenerales();
        #endregion

        #region constructores
        public CuTipoEstructura()
        {
            InitializeComponent();
        }
        #endregion

        #region validar controles
        public int validarControles()
        {
            int conta = 0;
            if (TxtDescripcion.Text == "")
            {
                errorProvider1.SetError(TxtDescripcion, "Debe Ingresar la descripción de la estructura");
                conta += 1;
            }
            else
            {
                errorProvider1.SetError(TxtDescripcion, "");
            }

            if (TxtSiglaEstructura.Text == "")
            {
                errorProvider1.SetError(TxtSiglaEstructura, "Debe Ingresar la sigla de la estructura");
                conta += 1;
            }
            else
            {
                errorProvider1.SetError(TxtSiglaEstructura, "");
            }
            return conta;

        }
        #endregion

        #region Eventos Botones
        private void TsBtAgregar_Click(object sender, EventArgs e)
        {
            if (validarControles() > 0)
            {
                MessageBox.Show("Debe ingresar los datos completos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                if (sq.validar_nomenclatura(TxtSiglaEstructura.Text) > 0)
                {
                    MessageBox.Show("La Sigla ingresada existe, por favor cambie los caracteres", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    sq.InsertarTipoestruc(TxtDescripcion.Text, TxtSiglaEstructura.Text);
                    limpiarControles();
                    string sentSql = @"select * from Tipo_Estructura";
                    cCont.cargarDataGridGeneral(dataGridView1, sentSql, 20);
                    EstructuraCreada?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        private void TsBtBorrar_Click(object sender, EventArgs e)
        {
            limpiarControles();
            TsBtAgregar.Enabled = true;
        }

        private void TsBtActualizar_Click(object sender, EventArgs e)
        {
            if (validarControles() > 0)
            {
                MessageBox.Show("Debe ingresar los datos completos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                sq.ActualizarTipoestruc(Convert.ToInt32(txtCodigo.Text), TxtDescripcion.Text, TxtSiglaEstructura.Text);
                limpiarControles();
                string sentSql = @"select * from Tipo_Estructura";
                cCont.cargarDataGridGeneral(dataGridView1, sentSql, 20);
            }

        }
        #endregion

        #region Limpiar Controles
        private void limpiarControles()
        {
            txtCodigo.Clear();
            TxtDescripcion.Clear();
            TxtSiglaEstructura.Clear();
        }
        #endregion

        private void CuTipoEstructura_Load(object sender, EventArgs e)
        {
            string sentSql = @"select * from Tipo_Estructura";
            cCont.cargarDataGridGeneral(dataGridView1, sentSql, 20);
        }

        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int fila = this.dataGridView1.CurrentRow.Index;
                txtCodigo.Text = Convert.ToString(dataGridView1[0, fila].Value);
                TxtDescripcion.Text = Convert.ToString(dataGridView1[1, fila].Value);
                TxtSiglaEstructura.Text = Convert.ToString(dataGridView1[2, fila].Value);
                TsBtAgregar.Enabled = false;
            }
            catch
            {
            }

        }




    }
}
