using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using GesProDiseño.Forms.ControlUser.Base_Dibujo.Clases;
using System.Drawing.Printing;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using Microsoft.VisualBasic.PowerPacks.Printing;

namespace GesProDiseño.Forms.ControlUser.Base_Dibujo
{
    public partial class CUDibujo : UserControl
    {
        List<Optimizacion> Esquema = new List<Optimizacion>();
        List<Optimizacion> EsquemaFiltrado = new List<Optimizacion>();
        int izquierda = 12, ancho = 0, localizacion = 88, sumaLong, sumaTotal, resta, longElemento, despunte, idPosici;
        string posicionFiltro;
        [System.Runtime.InteropServices.DllImport("gdi32.dll")]
        public static extern long BitBlt(IntPtr hdcDest, int nXDest, int nYDest, int nWidth, int nHeight, IntPtr hdcSrc, int nXSrc, int nYSrc, int dwRop);
        private Bitmap memoryImage;
        

        public CUDibujo()
        {
            InitializeComponent();
        }


        public CUDibujo(List<Optimizacion> datos, string posicionFiltro, int lognElemento, int despunte, int idPosici)
            
        {
            this.longElemento = lognElemento;
            this.Esquema = datos;
            this.posicionFiltro = posicionFiltro;
            this.despunte = despunte;
            this.idPosici = idPosici;
            InitializeComponent();
           
        }


        public void crear_controles()
        {
            GroupBox gb = new GroupBox();
            gb.Name = "gbEjecucion";
            gb.Location = new System.Drawing.Point(22, localizacion); //128
            gb.Size = new System.Drawing.Size(1230, 128);
            gb.TabStop = false;
            gb.BackColor = System.Drawing.Color.White;
            //int barra = k + 1;
            gb.Text = "Barra No: ";
            gb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            gb.ForeColor = System.Drawing.Color.DimGray;


            Label lb = new Label();
            lb.Name = "lb1";
            lb.Location = new System.Drawing.Point(11, 88);
            lb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            lb.Size = new System.Drawing.Size(172, 20);
            lb.AutoSize = true;
            lb.Text = "Longitud del Elemento:";



            Label lb1 = new Label();
            lb1.Name = "lb2";
            lb1.Location = new System.Drawing.Point(184, 88);
            lb1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            lb1.Size = new System.Drawing.Size(172, 20);
            lb1.AutoSize = true;
            lb1.Text = "Longitud del Elemento:";
            gb.Controls.Add(lb);

            Microsoft.VisualBasic.PowerPacks.ShapeContainer canvas =
              new Microsoft.VisualBasic.PowerPacks.ShapeContainer();
            canvas.Name = "can";
            Microsoft.VisualBasic.PowerPacks.RectangleShape rect2 =
                new Microsoft.VisualBasic.PowerPacks.RectangleShape();


            canvas.Parent = this;
            // Set the ShapeContainer as the parent of the RectangleShape.
            rect2.FillGradientStyle = Microsoft.VisualBasic.PowerPacks.FillGradientStyle.Horizontal;
            rect2.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.Percent30;
            rect2.Name = "Rect";
            rect2.Parent = canvas;
            // Set the location and size of the rectangle.
            rect2.Left = izquierda;
            rect2.Top = 10;
            rect2.Width = ancho;
            rect2.Height = 36;




            gb.Controls.Add(lb);
            gb.Controls.Add(lb1);
            gb.Controls.Add(canvas);
            panel1.Controls.Add(gb);
        }



        public void filtraList(string posicion)
        {
            foreach (var k in Esquema)
            {
                if (idPosici == k.Id_material)
                {
                    EsquemaFiltrado.Add(new Optimizacion(k.Id_utilizacion, k.Id_material, k.Pos_especifica, k.Descripcion, k.Id_Material_Utilizado, k.Cantidad, k.Longitud, k.CodigoAlmacen));
                }
            }
            var maximo = EsquemaFiltrado.Max(x => x.Id_Material_Utilizado);


            for (int i = 0; i <= maximo - 1; i++)
            {
                GroupBox gb = new GroupBox();
                gb.Name = "gbEjecucion" + i.ToString();
                gb.Location = new System.Drawing.Point(22, localizacion); //128
                gb.Size = new System.Drawing.Size(1230, 128);
                gb.TabStop = false;
                gb.BackColor = System.Drawing.Color.White;
                int barra = i + 1;
                gb.Text = "Barra No: " + barra;
                gb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                gb.ForeColor = System.Drawing.Color.DimGray;


                foreach (var j in EsquemaFiltrado)
                {
                    //for (int k = 0; k <= i; k++)
                    //{
                        int catPo = j.Cantidad;
                        if (i + 1 == j.Id_Material_Utilizado)
                        {
                        for (int p = 0; p <= catPo - 1; p++)
                        {

                            
                                sumaLong += j.Longitud;
                                ancho = Convert.ToInt32(j.Longitud / 10);
                                  Microsoft.VisualBasic.PowerPacks.ShapeContainer canvas =
                         new Microsoft.VisualBasic.PowerPacks.ShapeContainer();
                                canvas.Name = "can";
                                Microsoft.VisualBasic.PowerPacks.RectangleShape rect2 =
                                    new Microsoft.VisualBasic.PowerPacks.RectangleShape();
                                canvas.Parent = this;
                                rect2.FillGradientStyle = Microsoft.VisualBasic.PowerPacks.FillGradientStyle.Horizontal;
                                rect2.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.Percent30;
                                rect2.Name = "Rect";
                                rect2.Parent = canvas;
                                rect2.Left = izquierda;
                                rect2.Top = 10;
                                rect2.Width = ancho;
                                rect2.Height = 36;
                                izquierda += ancho;
                                gb.Controls.Add(canvas);
                                sumaTotal += ancho;
                            }
                        }
                        
                    //}
                    
                }

                if (maximo != (longElemento *100) - (despunte/10))
                {
                    resta = (((longElemento*1000)-despunte)/10) - sumaTotal;
                    Microsoft.VisualBasic.PowerPacks.ShapeContainer canvas =
                         new Microsoft.VisualBasic.PowerPacks.ShapeContainer();
                    canvas.Name = "can";
                    Microsoft.VisualBasic.PowerPacks.RectangleShape rect2 =
                        new Microsoft.VisualBasic.PowerPacks.RectangleShape();
                    canvas.Parent = this;
                    // Set the ShapeContainer as the parent of the RectangleShape.
                    rect2.FillGradientStyle = Microsoft.VisualBasic.PowerPacks.FillGradientStyle.Horizontal;
                    rect2.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.DiagonalBrick;
                    rect2.Name = "Rect";
                    rect2.Parent = canvas;
                    // Set the location and size of the rectangle.
                    rect2.Left = izquierda;
                    rect2.Top = 10;
                    rect2.Width = resta;
                    rect2.Height = 36;
                    izquierda += ancho;
                    gb.Controls.Add(canvas);
                }
                sumaTotal = 0;

                Label lb = new Label();
                lb.Name = "lb1";
                lb.Location = new System.Drawing.Point(11, 88);
                lb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                lb.Size = new System.Drawing.Size(172, 20);
                lb.AutoSize = true;
                lb.Text = "Longitud del Elemento:";

                Label lb1 = new Label();
                lb1.Name = "lb2";
                lb1.Location = new System.Drawing.Point(184, 88);
                lb1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                lb1.Size = new System.Drawing.Size(172, 20);
                lb1.AutoSize = true;
                int longitElem = (longElemento * 1000) - despunte;
                //MessageBox.Show(longElemento + " mm");
                lb1.Text = longitElem + " mm";
                gb.Controls.Add(lb);
                gb.Controls.Add(lb);
                gb.Controls.Add(lb1);
                panel1.Controls.Add(gb);
                localizacion += 128;
                izquierda = 12;

            }

        }

       

        private void CUDibujo_Load(object sender, EventArgs e)
        {
            filtraList(posicionFiltro);
            label3.Text = posicionFiltro;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            crear_controles();
        }

        private void BtImprimir_Click(object sender, EventArgs e)
        {
            CapturadePantalla();
            printDocument1.Print();
        }

        Bitmap imagen;
        private void CapturadePantalla()
        {
            {
                ////Graphics mygraphics = this.CreateGraphics();
                ////Size s = this.Size;
                ////memoryImage = new Bitmap(s.Width, s.Height, mygraphics);
                ////Graphics memoryGraphics = Graphics.FromImage(memoryImage);
                ////IntPtr dc1 = mygraphics.GetHdc();
                ////IntPtr dc2 = memoryGraphics.GetHdc();
                ////BitBlt(dc2, 0, 0, this.ClientRectangle.Width, this.ClientRectangle.Height, dc1, 0, 0, 13369376);
                ////mygraphics.ReleaseHdc(dc1);
                ////memoryGraphics.ReleaseHdc(dc2);
                //Graphics myGraphics = this.CreateGraphics();
                //Size s = this.Size;
                //memoryImage = new Bitmap(s.Width, s.Height, myGraphics);
                //Graphics memoryGraphics = Graphics.FromImage(memoryImage);
                //memoryGraphics.CopyFromScreen(this.Location.X, this.Location.Y, 0, 0, s);
                PrintForm pf = new PrintForm();
                //pf.Form =;
                


                
            }

        }

     
        private void printDocument1_PrintPage_1(object sender, PrintPageEventArgs e)
        {
            e.Graphics.DrawImage(memoryImage, 0, 0);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
       

        //private void printD

    }
}
