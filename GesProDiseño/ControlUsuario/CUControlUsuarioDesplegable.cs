using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SUVISOFT.CLASES.Usuarios.Usuarios
{
    public partial class CUControlUsuarioDesplegable : UserControl

    {


        int localizacionX, localizacionY;
        public CUControlUsuarioDesplegable()
        {
            InitializeComponent();
        }

        private void BtExpandirUsuario_Click(object sender, EventArgs e)
        {

            if (groupBox1.Size == new System.Drawing.Size(503, 100))
            {
                button1.BackgroundImage = global::SUVISOFT.Properties.Resources.bullet_arrow_down;
                groupBox1.Size = new System.Drawing.Size(503, 10);
                contraerControles(1);
                return;
            }
            if (groupBox1.Size == new System.Drawing.Size(503, 10))
            {
                button1.BackgroundImage = global::SUVISOFT.Properties.Resources.bullet_arrow_up;
                groupBox1.Size = new System.Drawing.Size(503, 100);
                expandirControles(1);
                return;
            }

        }


        public void contraerControles(int control)
        {
           
                    for (int i = control + 1; i <= 4; i++)
                    {
                        cambiaLOcalizacionMenos(i);
                    }

          
        }


        public void expandirControles(int control)
        {

                            for (int i = control + 1; i <= 4; i++)
                            {
                                cambiaLOcalizacionMas(i);
                            }

        }


        public void cambiaLOcalizacionMenos(int conNumero)
        {
            foreach (Control control in Controls)
            {
                if (control.HasChildren)
                    foreach (Control hijo in control.Controls)
                    {
                        if (hijo is GroupBox)
                        {
                            if (hijo.Name == "groupBox" + conNumero)
                            {
                                localizacionY = hijo.Location.Y;
                                hijo.Location = new System.Drawing.Point(19,  localizacionY-90);

                            }

                        }

                        if (hijo is Label)
                        {
                            if (hijo.Name == "label" + conNumero)
                            {
                                localizacionY = hijo.Location.Y;
                                hijo.Location = new System.Drawing.Point(9, localizacionY - 90); ;
                            }

                        }

                        if (hijo is Label)
                        {
                            if (hijo.Name == "label" + conNumero + "1")
                            {
                                localizacionY = hijo.Location.Y;
                                hijo.Location = new System.Drawing.Point(12, localizacionY - 90); 
                            }

                        }

                        if (hijo is Button)
                        {
                            if (hijo.Name == "button" + conNumero)
                            {
                                localizacionY = hijo.Location.Y;
                                hijo.Location = new System.Drawing.Point(494, localizacionY - 90); 
                            }
                        }
                                



                    }

            }
        }


        public void cambiaLOcalizacionMas(int conNumero)
        {
            foreach (Control control in Controls)
            {
                if (control.HasChildren)
                    foreach (Control hijo in control.Controls)
                    {
                        if (hijo is GroupBox)
                        {
                            if (hijo.Name == "groupBox" + conNumero)
                            {
                                localizacionY = hijo.Location.Y;
                                hijo.Location = new System.Drawing.Point(19, localizacionY + 90);

                            }

                        }

                        if (hijo is Label)
                        {
                            if (hijo.Name == "label" + conNumero)
                            {
                                localizacionY = hijo.Location.Y;
                                hijo.Location = new System.Drawing.Point(9, localizacionY + 90); ;
                            }

                        }

                        if (hijo is Label)
                        {
                            if (hijo.Name == "label" + conNumero + "1")
                            {
                                localizacionY = hijo.Location.Y;
                                hijo.Location = new System.Drawing.Point(12, localizacionY + 90);
                            }

                        }

                        if (hijo is Button)
                        {
                            if (hijo.Name == "button" + conNumero)
                            {
                                localizacionY = hijo.Location.Y;
                                hijo.Location = new System.Drawing.Point(494, localizacionY + 90);
                            }
                        }




                    }

            }
        }


        private void button2_Click_1(object sender, EventArgs e)
        {
            if (groupBox2.Size == new System.Drawing.Size(503, 100))
            {
                button2.BackgroundImage = global::SUVISOFT.Properties.Resources.bullet_arrow_down;
                groupBox2.Size = new System.Drawing.Size(503, 10);
                contraerControles(2);
                return;
            }
            if (groupBox2.Size == new System.Drawing.Size(503, 10))
            {
                button2.BackgroundImage = global::SUVISOFT.Properties.Resources.bullet_arrow_up;
                groupBox2.Size = new System.Drawing.Size(503, 100);
                expandirControles(2);
                return;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (groupBox3.Size == new System.Drawing.Size(503, 100))
            {
                button3.BackgroundImage = global::SUVISOFT.Properties.Resources.bullet_arrow_down;
                groupBox3.Size = new System.Drawing.Size(503, 10);
                contraerControles(3);
                return;
            }
            if (groupBox3.Size == new System.Drawing.Size(503, 10))
            {
                button3.BackgroundImage = global::SUVISOFT.Properties.Resources.bullet_arrow_up;
                groupBox3.Size = new System.Drawing.Size(503, 100);
                expandirControles(3);
                return;
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (groupBox4.Size == new System.Drawing.Size(503, 100))
            {
                button4.BackgroundImage = global::SUVISOFT.Properties.Resources.bullet_arrow_down;
                groupBox4.Size = new System.Drawing.Size(503, 10);
                return;
            }
            if (groupBox4.Size == new System.Drawing.Size(503, 10))
            {
                button4.BackgroundImage = global::SUVISOFT.Properties.Resources.bullet_arrow_up;
                groupBox4.Size = new System.Drawing.Size(503, 100);
                return;
            }
        }

        private void CUControlUsuarioDesplegable_Load(object sender, EventArgs e)
        {
            groupBox4.Size = new System.Drawing.Size(503, 10);
            groupBox3.Size = new System.Drawing.Size(503, 10);
            contraerControles(3);
            groupBox2.Size = new System.Drawing.Size(503, 10);
            contraerControles(2);
            groupBox1.Size = new System.Drawing.Size(503, 10);
            contraerControles(1);
            

        }
        
    }
}
