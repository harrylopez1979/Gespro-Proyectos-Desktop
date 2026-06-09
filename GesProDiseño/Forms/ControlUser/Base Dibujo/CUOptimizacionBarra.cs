using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using GesProDiseño.Forms.ControlUser.Base_Dibujo.Clases;

namespace GesProDiseño.Forms.ControlUser.Base_Dibujo
{
    public partial class CUOptimizacionBarra : UserControl
    {
        #region Variables List<>
        List<Optimizacion> ListOptimi = new List<Optimizacion>();
        #endregion

        #region Variables Globales
        int izquierda = 12, ancho = 0, sumaLong,   LdId=46, contador=1,  longAcumulada, cantAculu, retal, contTotal;
        string codigo;
        #endregion

        #region Constructores
        public CUOptimizacionBarra()
        {
            InitializeComponent();
        }

        public CUOptimizacionBarra( List<Optimizacion>ListOptimi,  int retal, string  codigo)
        {
            
            this.ListOptimi = ListOptimi;
            this.retal = retal;
            this.codigo = codigo;
            InitializeComponent();
            LbCodigo.Text = codigo;
            //crearDiseño();
        }

        #endregion

        #region Crear Diseño
        public void crearDiseño()
        {


            contTotal = ListOptimi.Count;
            foreach (var f in ListOptimi)
            {

                for (int i = 0; i <= f.Cantidad - 1; i++ )
                {
                    Microsoft.VisualBasic.PowerPacks.ShapeContainer canvas =
                 new Microsoft.VisualBasic.PowerPacks.ShapeContainer();
                    canvas.Name = "can";
                    Microsoft.VisualBasic.PowerPacks.RectangleShape rect2 =
                        new Microsoft.VisualBasic.PowerPacks.RectangleShape();
                    canvas.Parent = this;
                    sumaLong += f.Longitud;
                    ancho = Convert.ToInt32(f.Longitud / 10);

                    rect2.FillGradientStyle = Microsoft.VisualBasic.PowerPacks.FillGradientStyle.Horizontal;
                    rect2.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.Percent30;
                    rect2.Name = "Rect";
                    rect2.Parent = canvas;
                    rect2.Left = izquierda;
                    rect2.Top = 10;
                    rect2.Width = ancho;
                    rect2.Height = 36;
                    izquierda += ancho;
                    GbImagen.Controls.Add(canvas);

                    longAcumulada += ancho;
                   

                }


                if (contador == cantAculu - 1)
                {
                    Microsoft.VisualBasic.PowerPacks.ShapeContainer canvas =
                 new Microsoft.VisualBasic.PowerPacks.ShapeContainer();
                    canvas.Name = "can";
                    Microsoft.VisualBasic.PowerPacks.RectangleShape rect2 =
                        new Microsoft.VisualBasic.PowerPacks.RectangleShape();
                    canvas.Parent = this;
                    ancho = Convert.ToInt32(retal / 10);
                    rect2.FillGradientStyle = Microsoft.VisualBasic.PowerPacks.FillGradientStyle.Horizontal;
                    rect2.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.DiagonalBrick;
                    rect2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
                    rect2.FillGradientColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
                    rect2.FillGradientStyle = Microsoft.VisualBasic.PowerPacks.FillGradientStyle.ForwardDiagonal;
                    rect2.Name = "Rect";
                    rect2.Parent = canvas;
                    rect2.Left = izquierda;
                    rect2.Top = 10;
                    rect2.Width = ancho;
                    rect2.Height = 36;
                    izquierda += ancho;
                    GbImagen.Controls.Add(canvas);
                    toolTip1.SetToolTip(PnDatos, "HOla");

                }


                

                
                Label lbIdPos = new Label();
                lbIdPos.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                lbIdPos.ForeColor = System.Drawing.Color.White;
                lbIdPos.Location = new System.Drawing.Point(12, LdId);
                lbIdPos.Name = "LbLOng";
                //lbIdPos.Size = new System.Drawing.Size(50, 24);
                lbIdPos.Text = contador.ToString();
                PnDatos.Controls.Add(lbIdPos);

                Label lbPos = new Label();
                lbPos.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                lbPos.ForeColor = System.Drawing.Color.White;
                lbPos.Location = new System.Drawing.Point(115, LdId);
                lbPos.Name = "LbLPos";
                //lbPos.Size = new System.Drawing.Size(50, 24);
                lbPos.Text = f.Pos_especifica.ToString();
                PnDatos.Controls.Add(lbPos);


                Label lbLong = new Label();
                lbLong.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                lbLong.ForeColor = System.Drawing.Color.White;
                lbLong.Location = new System.Drawing.Point(310, LdId);
                lbLong.Name = "LbLLOng";
                //lbLong.Size = new System.Drawing.Size(50, 24);
                lbLong.Text = f.Longitud.ToString();
                PnDatos.Controls.Add(lbLong);



                Label lbCanti = new Label();
                lbCanti.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                lbCanti.ForeColor = System.Drawing.Color.White;
                lbCanti.Location = new System.Drawing.Point(450, LdId);
                lbCanti.Name = "LbLCan";
                //lbLong.Size = new System.Drawing.Size(50, 24);
                lbCanti.Text = f.Cantidad.ToString();
                PnDatos.Controls.Add(lbCanti);

                LdId += 24;

                
                cantAculu  += Convert.ToInt32(f.Cantidad);
                contador += 1;
                LbTipoMaterial.Text = f.Descripcion.ToString();
                LbBarra.Text = "Barra No: " + f.Id_Material_Utilizado.ToString();
            }
            Microsoft.VisualBasic.PowerPacks.ShapeContainer canvas1 =
                 new Microsoft.VisualBasic.PowerPacks.ShapeContainer();
            canvas1.Name = "can";
            Microsoft.VisualBasic.PowerPacks.RectangleShape rect3 =
                new Microsoft.VisualBasic.PowerPacks.RectangleShape();
            canvas1.Parent = this;
            ancho = Convert.ToInt32(retal / 10);
            rect3.FillGradientStyle = Microsoft.VisualBasic.PowerPacks.FillGradientStyle.Horizontal;
            rect3.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.DiagonalBrick;
            rect3.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            rect3.FillGradientColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            rect3.FillGradientStyle = Microsoft.VisualBasic.PowerPacks.FillGradientStyle.ForwardDiagonal;
            rect3.Name = "Rect";
            rect3.Parent = canvas1;
            rect3.Left = izquierda;
            rect3.Top = 10;
            rect3.Width = ancho;
            rect3.Height = 36;
            izquierda += ancho;
            GbImagen.Controls.Add(canvas1);

            LBCantidaPiezas.Text = cantAculu.ToString();
            LBLOngitudRetal.Text = retal.ToString();
            //MessageBox.Show(longAcumulada.ToString());
            
        }
        #endregion

        #region Eventos Controles
        private void CUOptimizacionBarra_Load(object sender, EventArgs e)
        {
            crearDiseño();
        }
        #endregion
    }
}
