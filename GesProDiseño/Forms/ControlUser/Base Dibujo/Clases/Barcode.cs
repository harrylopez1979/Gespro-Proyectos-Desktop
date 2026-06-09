using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using iTextSharp.text.pdf;
using System.Drawing;
using System.Windows.Forms;

namespace GesProDiseño.Forms.ControlUser.Base_Dibujo.Clases
{
    class BarcodeGenerador
    {
        public Bitmap DataMatrix(string _code, int Scale)
        {
            if (_code.Equals(""))
            {
                return null;
            }

            BarcodeDatamatrix barcode = new BarcodeDatamatrix();
            int[] barcodeDimension = new int[] {10, 12, 14, 16, 18, 20, 22, 24, 26, 32, 36, 40, 44, 48, 52, 64, 72, 80, 88, 96, 104, 120, 132, 144};
            int returnResult = 0;
            Bitmap bm = null;
            try
            {
                
                for (int i = 0; i <= barcodeDimension.Length - 1; i++)
                {
                    barcode.Width = barcodeDimension[i];
                    barcode.Height = barcodeDimension[i];
                    returnResult = barcode.Generate(_code);
                    if (returnResult == BarcodeDatamatrix.DM_NO_ERROR)
                    {
                        bm = new System.Drawing.Bitmap(barcode.CreateDrawingImage(System.Drawing.Color.Black, System.Drawing.Color.White));
                        if (Scale != 1)
                        {
                            int finalW = Convert.ToInt32(bm.Width * Scale);
                            int finalH = Convert.ToInt32(bm.Height * Scale);
                            Bitmap retBitmap = new Bitmap(finalW, finalH);
                            Graphics retgr = Graphics.FromImage(retBitmap);
                            retgr.ScaleTransform(Scale, Scale);
                            retgr.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                            retgr.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
                            retgr.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

                            retgr.DrawImage(bm, new Point(0, 0));
                            return retBitmap;

                        }
                        break;
                    }

                }

                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al crear el código: " + ex.Message.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return bm;
        }
    }
}
