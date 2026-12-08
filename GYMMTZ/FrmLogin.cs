using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GymApp.BLL;
using GymApp.Core;

namespace GYMMTZ
{
    public partial class FrmLogin : Form
    {
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnIngresar;
        private Button btnCancelar;
        private Label lblUser;
        private Label lblPass;
        private PictureBox picLogo;

        private Timer tmrAnimacion;
        private int _tickAnimacion;
        private bool _focoListo;

        // Posición final de cada control que aparece de forma escalonada
        private readonly Dictionary<Control, int> _posicionesFinales = new Dictionary<Control, int>();

        public FrmLogin()
        {
            InitializeComponent();
            AplicarEstiloOscuro();
        }

        private void AplicarEstiloOscuro()
        {
            this.BackColor = Color.FromArgb(25, 25, 25);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(400, 380);

            // ====== LOGO (se anima desde arriba) ======
            picLogo = new PictureBox
            {
                Size = new Size(140, 140),
                Location = new Point((this.ClientSize.Width - 140) / 2, -140),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            try { picLogo.Image = CargarLogo(); }
            catch { picLogo.Image = null; }
            this.Controls.Add(picLogo);

            // ====== USUARIO ======
            txtUser = new TextBox() { Location = new Point(100, 185), Size = new Size(200, 28) };
            EstilizarTextBox(txtUser);
            RegistrarControl(txtUser, 185);
            this.Controls.Add(txtUser);

            // ====== CONTRASEÑA ======
            txtPass = new TextBox() { Location = new Point(100, 250), Size = new Size(200, 28), PasswordChar = '●' };
            EstilizarTextBox(txtPass);
            RegistrarControl(txtPass, 250);
            this.Controls.Add(txtPass);

            // ====== BOTONES ======
            btnIngresar = new Button()
            {
                Text = "Ingresar",
                Location = new Point(100, 300),
                Size = new Size(100, 38),
                BackColor = Color.FromArgb(255, 69, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnIngresar.FlatAppearance.BorderSize = 0;
            btnIngresar.Click += btnIngresar_Click;
            RegistrarControl(btnIngresar, 300);
            this.Controls.Add(btnIngresar);

            btnCancelar = new Button()
            {
                Text = "Cancelar",
                Location = new Point(210, 300),
                Size = new Size(100, 38),
                BackColor = Color.FromArgb(255, 69, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += (s, e) => { this.Close(); };
            RegistrarControl(btnCancelar, 300);
            this.Controls.Add(btnCancelar);

            AgregarEtiquetas();
        }

        // Carga logo.jpg desde la carpeta de ejecución. Si no existe, genera
        // un logo de respaldo para que el login nunca quede vacío.
        private Image CargarLogo()
        {
            string ruta = Path.Combine(Application.StartupPath, "logo.jpg");

            if (File.Exists(ruta))
            {
                using (var ms = new MemoryStream(File.ReadAllBytes(ruta)))
                    return new Bitmap(ms); // copia en memoria: no bloquea el archivo
            }

            var respaldo = new Bitmap(280, 280);
            using (var g = Graphics.FromImage(respaldo))
            using (var fuente = new Font("Segoe UI", 38, FontStyle.Bold))
            {
                g.Clear(this.BackColor);
                g.DrawString("GYM MTZ", fuente, Brushes.Orange, new PointF(8, 110));
            }
            return respaldo;
        }

        private void RegistrarControl(Control control, int yFinal)
        {
            _posicionesFinales[control] = yFinal;
            control.Top = yFinal + 12;
            control.Visible = false;
        }

        private void AgregarEtiquetas()
        {
            lblUser = new Label()
            {
                Text = "USUARIO",
                Location = new Point(100, 160),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            RegistrarControl(lblUser, 160);
            this.Controls.Add(lblUser);
            lblUser.BringToFront();

            lblPass = new Label()
            {
                Text = "CONTRASEÑA",
                Location = new Point(100, 225),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            RegistrarControl(lblPass, 225);
            this.Controls.Add(lblPass);
            lblPass.BringToFront();
        }

        private void EstilizarTextBox(TextBox txt)
        {
            txt.BackColor = Color.FromArgb(40, 40, 40);
            txt.ForeColor = Color.White;
            txt.BorderStyle = BorderStyle.None;
            txt.Padding = new Padding(5);
        }

        // ====== ANIMACIÓN ======
        private void IniciarAnimacion()
        {
            if (components == null) components = new Container();

            _tickAnimacion = 0;
            _focoListo = false;
            this.Opacity = 0;

            tmrAnimacion = new Timer(components) { Interval = 30 };
            tmrAnimacion.Tick += TmrAnimacion_Tick;
            tmrAnimacion.Start();
        }

        private void TmrAnimacion_Tick(object sender, EventArgs e)
        {
            _tickAnimacion++;

            // 1) El logo entra deslizándose desde arriba y la ventana aparece
            if (_tickAnimacion <= 20)
            {
                picLogo.Top = -140 + (160 * _tickAnimacion / 20); // de -140 a 20
                this.Opacity = Math.Min(1.0, _tickAnimacion / 10.0);
            }
            else
            {
                // 2) Movimiento suave y continuo del logo
                picLogo.Top = 20 + (int)(Math.Sin((_tickAnimacion - 20) / 12.0) * 5);
            }

            // 3) Después del logo, aparecen los datos de usuario y contraseña
            if (_tickAnimacion >= 20) MostrarControl(lblUser);
            if (_tickAnimacion >= 21) MostrarControl(txtUser);
            if (_tickAnimacion >= 27) MostrarControl(lblPass);
            if (_tickAnimacion >= 28) MostrarControl(txtPass);
            if (_tickAnimacion >= 34)
            {
                MostrarControl(btnIngresar);
                MostrarControl(btnCancelar);
            }

            if (_tickAnimacion >= 45 && !_focoListo)
            {
                _focoListo = true;
                txtUser.Focus();
            }
        }

        private void MostrarControl(Control control)
        {
            int yFinal = _posicionesFinales[control];

            if (!control.Visible)
            {
                control.Top = yFinal + 12;
                control.Visible = true;
            }

            if (control.Top > yFinal)
                control.Top = Math.Max(yFinal, control.Top - 2);
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            var bll = new GymApp.BLL.UsuarioBLL();

            var empleadoLogueado = bll.ValidarLogin(txtUser.Text, txtPass.Text);

            if (empleadoLogueado != null)
            {
                GymApp.Core.SesionGlobal.IniciarSesion(empleadoLogueado);

                this.Hide();
                FrmMenuPrincipal menu = new FrmMenuPrincipal();

                menu.FormClosed += (s, args) => this.Close();
                menu.Show();
            }
            else
            {
                FrmMensaje errorMsg = new FrmMensaje("Usuario o contraseña incorrectos.");
                errorMsg.ShowDialog();
            }
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
        }

        private void FrmLogin_Load_1(object sender, EventArgs e)
        {
            IniciarAnimacion();
        }
    }
}
