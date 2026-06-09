using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;
using GesProDiseño.Forms.Principal;
using GesProDiseño.Forms.Inicio.Clases;

namespace GesProDiseño.Forms.Inicio
{
    public partial class Login : Form
    {
        // Colores para el efecto de foco en los campos
        private static readonly Color BorderNormal = Color.FromArgb(175, 200, 228);
        private static readonly Color BorderFocus  = Color.FromArgb(70, 130, 180);  // SteelBlue

        public Login()
        {
            InitializeComponent();
        }

        // ── Eventos del formulario ─────────────────────────────────────────────

        private void Login_Load(object sender, EventArgs e)
        {
            try
            {
                Version v = Assembly.GetExecutingAssembly().GetName().Version;
                lblVersion.Text = string.Format("versión {0}.{1}.{2}", v.Major, v.Minor, v.Build);
            }
            catch
            {
                lblVersion.Text = "versión 2.1.0";
            }

            lblCopyright.Text = string.Format(
                "© {0} CMA Ingeniería y Construcción. Todos los derechos reservados.",
                DateTime.Now.Year);
        }

        // ── Gradiente y decoración del panel izquierdo ─────────────────────────

        private void pnlLeft_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = pnlLeft.ClientRectangle;

            // Gradiente vertical: azul muy oscuro → azul marino medio
            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                Color.FromArgb(10, 22, 50),
                Color.FromArgb(22, 52, 100),
                LinearGradientMode.Vertical))
            {
                g.FillRectangle(brush, rect);
            }

            // Elemento geométrico decorativo — franja diagonal inferior (sutil)
            Point[] pts1 = new Point[]
            {
                new Point(0,   310),
                new Point(245, 245),
                new Point(245, 440),
                new Point(0,   440)
            };
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(18, 255, 255, 255)))
                g.FillPolygon(brush, pts1);

            // Segunda capa — sombra diagonal
            Point[] pts2 = new Point[]
            {
                new Point(0,   370),
                new Point(245, 310),
                new Point(245, 440),
                new Point(0,   440)
            };
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(15, 0, 0, 0)))
                g.FillPolygon(brush, pts2);
        }

        // ── Efecto de foco en campos ───────────────────────────────────────────

        private void Campo_Enter(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;
            if (txt != null && txt.Parent is Panel)
                ((Panel)txt.Parent).BackColor = BorderFocus;
        }

        private void Campo_Leave(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;
            if (txt != null && txt.Parent is Panel)
                ((Panel)txt.Parent).BackColor = BorderNormal;
        }

        // ── Enter en contraseña dispara login ──────────────────────────────────

        private void TxtContraseña_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BTAceptar_Click(sender, EventArgs.Empty);
            }
        }

        // ── Lógica de autenticación ────────────────────────────────────────────

        private void BTAceptar_Click(object sender, EventArgs e)
        {
#if DEBUG
            if (string.IsNullOrEmpty(TxtUsuario.Text))
                TxtUsuario.Text = "admin";
            if (string.IsNullOrEmpty(TxtContraseña.Text))
                TxtContraseña.Text = "12345";
#endif
            try
            {
                if (!validarcontroles()) return;

                LoginUser lg = new LoginUser();
                int id = lg.Autenticar(TxtUsuario.Text, TxtContraseña.Text);

                if (id > 0)
                {
                    string[] datos = lg.datosUsuario(id);
                    string proceso = datos[0] + " " + datos[1];
                    string nombre  = datos[2];
                    string cargo   = datos[3];

                    this.Hide();
                    FrmDiseñoPrincipalcs fp = new FrmDiseñoPrincipalcs(proceso, nombre, cargo, id);
                    fp.Show();
                }
                else
                {
                    MessageBox.Show(
                        "El usuario o la contraseña son incorrectos.",
                        "Acceso denegado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    TxtContraseña.Clear();
                    TxtUsuario.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al conectar con la aplicación. Contacte al administrador.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ── Validación de campos ───────────────────────────────────────────────

        public bool validarcontroles()
        {
            bool esValido = true;

            if (string.IsNullOrWhiteSpace(TxtUsuario.Text))
            {
                errorProvider1.SetError(TxtUsuario, "Debe ingresar el nombre de usuario");
                esValido = false;
            }
            else
            {
                errorProvider1.SetError(TxtUsuario, "");
            }

            if (string.IsNullOrWhiteSpace(TxtContraseña.Text))
            {
                errorProvider1.SetError(TxtContraseña, "Debe ingresar la contraseña");
                esValido = false;
            }
            else
            {
                errorProvider1.SetError(TxtContraseña, "");
            }

            return esValido;
        }

        private void lblEmpresa_Click(object sender, EventArgs e)
        {

        }
    }
}
