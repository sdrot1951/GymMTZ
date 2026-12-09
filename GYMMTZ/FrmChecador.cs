//using System;
//using System.Drawing;
//using System.Windows.Forms;
//using DPFP;
//using DPFP.Capture;
//using GymApp.BLL; // Tu capa de negocio

//namespace GYMMTZ
//{
//    public partial class FrmChecador : Form, DPFP.Capture.EventHandler
//    {
//        private Capture Capturer;
//        private AccesoBLL _accesoBLL;
//        private PictureBox picFotoCliente;

//        // Controles de la UI
//        private Label lblReloj;
//        private Label lblFecha;
//        private Label lblNombre;
//        private Label lblMensaje;
//        private Panel pnlEstado;
//        private Label lblIcono;

//        // Timers
//        private Timer tmrReloj;
//        private Timer tmrLimpiar;

//        private TextBox txtBuscadorManual;
//        private ListBox lstResultadosBusqueda;


//        private Button btnRenovarMembresia;
//        private int _clienteActualId;
//        private string _clienteActualNombre;

//        public FrmChecador()
//        {
//            // 1. Cargamos el motor de base de datos a la RAM
//            _accesoBLL = new AccesoBLL();

//            // 2. Construimos la Interfaz Gráfica al vuelo
//            ConfigurarUI();

//            // 3. Encendemos el lector
//            IniciarLector();
//        }

//        private void ConfigurarUI()
//        {
//            // Ventana en pantalla completa, sin bordes y fondo oscuro
//            this.FormBorderStyle = FormBorderStyle.None;
//            this.WindowState = FormWindowState.Maximized;

//            this.Dock = DockStyle.Fill;
//            this.BackColor = Color.FromArgb(18, 18, 20); // El color oscuro de tu menú principal

//            // Botón discreto para cerrar el checador (solo administradores)
//            Button btnCerrar = new Button
//            {
//                Text = "✖ Salir del Checador",
//                FlatStyle = FlatStyle.Flat,
//                ForeColor = Color.DarkGray,
//                BackColor = Color.Transparent,
//                Font = new Font("Segoe UI", 10f),
//                Size = new Size(160, 40),
//                Location = new Point(Screen.PrimaryScreen.Bounds.Width - 180, 20),
//                Cursor = Cursors.Hand
//            };
//            btnCerrar.FlatAppearance.BorderSize = 0;
//            btnCerrar.Click += (s, e) => this.Close();
//            this.Controls.Add(btnCerrar);

//            // Reloj Digital Gigante
//            lblReloj = new Label
//            {
//                Text = "00:00",
//                Font = new Font("Segoe UI", 80f, FontStyle.Bold),
//                ForeColor = Color.White,
//                AutoSize = false,
//                Size = new Size(Screen.PrimaryScreen.Bounds.Width, 120),
//                Location = new Point(0, 80),
//                TextAlign = ContentAlignment.MiddleCenter
//            };
//            this.Controls.Add(lblReloj);

//            // Fecha debajo del reloj
//            lblFecha = new Label
//            {
//                Text = "Cargando fecha...",
//                Font = new Font("Segoe UI", 20f),
//                ForeColor = Color.FromArgb(255, 69, 0), // Naranja Gym MTZ
//                AutoSize = false,
//                Size = new Size(Screen.PrimaryScreen.Bounds.Width, 40),
//                Location = new Point(0, 200),
//                TextAlign = ContentAlignment.MiddleCenter
//            };
//            this.Controls.Add(lblFecha);

//            // ==========================================
//            // PANEL DE ESTADO (Ajustado para foto grande)
//            // ==========================================
//            pnlEstado = new Panel
//            {
//                Size = new Size(900, 540), // Ampliamos la altura de 350 a 450
//                Location = new Point((Screen.PrimaryScreen.Bounds.Width - 800) / 2, 250), // Lo subimos ligeramente
//                BackColor = Color.FromArgb(30, 30, 35) // Gris un poco más claro
//            };

//            lblIcono = new Label
//            {
//                Text = "👆",
//                Font = new Font("Segoe UI", 70f),
//                ForeColor = Color.White,
//                AutoSize = false,
//                Size = new Size(800, 100),
//                Location = new Point(0, 100), // Bajamos el icono a la altura del rostro
//                TextAlign = ContentAlignment.MiddleCenter,
//                BackColor = Color.Transparent
//            };
//            pnlEstado.Controls.Add(lblIcono);

//            picFotoCliente = new PictureBox
//            {
//                Size = new Size(240, 240), // Tamaño Premium
//                Location = new Point((pnlEstado.Width - 240) / 2, 40), // Centrado perfecto
//                BackColor = Color.Transparent,
//                SizeMode = PictureBoxSizeMode.Zoom,
//                Visible = false
//            };

//            // Corte circular
//            picFotoCliente.Paint += (s, ev) => {
//                System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath();
//                gp.AddEllipse(0, 0, picFotoCliente.Width - 1, picFotoCliente.Height - 1);
//                picFotoCliente.Region = new Region(gp);
//            };
//            pnlEstado.Controls.Add(picFotoCliente);

//            lblNombre = new Label
//            {
//                Text = "Esperando Huella...",
//                Font = new Font("Segoe UI", 28f, FontStyle.Bold),
//                ForeColor = Color.White,
//                AutoSize = false, // Magia para el centrado
//                Size = new Size(800, 50),
//                Location = new Point(0, 300), // Empujado debajo de la foto (40 + 240 + 20)
//                TextAlign = ContentAlignment.MiddleCenter,
//                BackColor = Color.Transparent
//            };
//            pnlEstado.Controls.Add(lblNombre);

//            lblMensaje = new Label
//            {
//                Text = "Coloque su dedo sobre el lector biométrico",
//                Font = new Font("Segoe UI", 18f),
//                ForeColor = Color.DarkGray,
//                AutoSize = false,
//                Size = new Size(800, 60),
//                Location = new Point(0, 360), // Empujado debajo del nombre
//                TextAlign = ContentAlignment.TopCenter,
//                BackColor = Color.Transparent
//            };
//            pnlEstado.Controls.Add(lblMensaje);

//            int buscadorWidth = 600; // Lo hacemos el doble de ancho
//            int buscadorX = (Screen.PrimaryScreen.Bounds.Width - buscadorWidth) / 2; // Centrado perfecto
//            int buscadorYBase = pnlEstado.Location.Y + pnlEstado.Height + 40; // 40 píxeles debajo del panel de la huella

//            Label lblBuscar = new Label
//            {
//                Text = "🔍 Búsqueda de Miembro (Ingreso Manual):",
//                Location = new Point(buscadorX, buscadorYBase),
//                ForeColor = Color.DarkGray,
//                Font = new Font("Segoe UI", 12f, FontStyle.Bold), // Letra más grande y en negrita
//                AutoSize = true,
//                BackColor = Color.Transparent
//            };
//            this.Controls.Add(lblBuscar);

//            txtBuscadorManual = new TextBox
//            {
//                Location = new Point(buscadorX, buscadorYBase + 30),
//                Width = buscadorWidth,
//                Font = new Font("Segoe UI", 18f), // Letra enorme para fácil lectura
//                BackColor = Color.FromArgb(35, 35, 40),
//                ForeColor = Color.White,
//                BorderStyle = BorderStyle.FixedSingle
//            };
//            txtBuscadorManual.TextChanged += TxtBuscadorManual_TextChanged;
//            this.Controls.Add(txtBuscadorManual);

//            // Ajustamos la lista desplegable al nuevo ancho y posición
//            lstResultadosBusqueda = new ListBox
//            {
//                // Se coloca justo debajo del TextBox, calculando su altura dinámica
//                Location = new Point(buscadorX, txtBuscadorManual.Location.Y + txtBuscadorManual.Height + 2),
//                Width = buscadorWidth,
//                Height = 220,
//                Font = new Font("Segoe UI", 14f),
//                BackColor = Color.FromArgb(30, 30, 35),
//                ForeColor = Color.White,
//                BorderStyle = BorderStyle.FixedSingle,
//                Visible = false,
//                DisplayMember = "NombreCliente",
//                Cursor = Cursors.Hand
//            };
//            lstResultadosBusqueda.Click += LstResultadosBusqueda_Click;
//            this.Controls.Add(lstResultadosBusqueda);

//            // Aseguramos que los controles no queden ocultos detrás de nada
//            lblBuscar.BringToFront();
//            txtBuscadorManual.BringToFront();
//            lstResultadosBusqueda.BringToFront();


//            // ====== NUEVO: BOTÓN DE RENOVACIÓN (OCULTO POR DEFECTO) ======
//            btnRenovarMembresia = new Button
//            {
//                Text = "🛒 Renovar Membresía",
//                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
//                BackColor = Color.FromArgb(255, 69, 0),
//                ForeColor = Color.White,
//                FlatStyle = FlatStyle.Flat,
//                Size = new Size(300, 45),
//                Location = new Point(250, 450), // <-- ASEGÚRATE DE QUE LA POSICIÓN SEA ESTA
//                Cursor = Cursors.Hand,
//                Visible = false
//            };
//            btnRenovarMembresia.FlatAppearance.BorderSize = 0;
//            btnRenovarMembresia.Click += BtnRenovarMembresia_Click;
//            pnlEstado.Controls.Add(btnRenovarMembresia);
//            btnRenovarMembresia.BringToFront();


//            this.Controls.Add(pnlEstado);

//            // ==========================================
//            // TIMERS
//            // ==========================================
//            tmrReloj = new Timer { Interval = 1000 };
//            tmrReloj.Tick += (s, e) => {
//                lblReloj.Text = DateTime.Now.ToString("HH:mm:ss");
//                lblFecha.Text = DateTime.Now.ToString("dddd, dd 'de' MMMM 'de' yyyy").ToUpper();
//            };
//            tmrReloj.Start();

//            // Configurar Timer para Limpiar Pantalla (se activa después de leer una huella)
//            tmrLimpiar = new Timer { Interval = 4000 }; // 4 segundos de mensaje
//            tmrLimpiar.Tick += (s, e) => ResetearPantalla();
//        }


//        private void BtnRenovarMembresia_Click(object sender, EventArgs e)
//        {
//            // 1. Detenemos el timer para que la pantalla no parpadee ni se borre sola
//            tmrLimpiar.Stop();

//            // 2. Abrimos la ventana de ventas usando tu constructor especializado!
//            using (var frm = new FrmVenta(_clienteActualId, _clienteActualNombre))
//            {
//                frm.ShowDialog();
//            }

//            // 3. Cuando terminen la venta y cierren la ventana, limpiamos el checador
//            ResetearPantalla();
//            this.Focus();
//        }

//        private void IniciarLector()
//        {
//            try
//            {
//                Capturer = new Capture();
//                Capturer.EventHandler = this;
//                Capturer.StartCapture();
//            }
//            catch
//            {
//                lblNombre.Text = "ERROR DE HARDWARE";
//                lblMensaje.Text = "Lector no conectado. Verifique el puerto USB.";
//                pnlEstado.BackColor = Color.DarkRed;
//            }
//        }

//        // --- EVENTO: CUANDO ALGUIEN PONE EL DEDO ---
//        //public void OnComplete(object Capture, string ReaderSerialNumber, Sample Sample)
//        //{
//        //    // Detenemos la limpieza automática si alguien pone el dedo muy rápido
//        //    this.BeginInvoke((Action)(() => tmrLimpiar.Stop()));

//        //    // 1. Extraemos características en MODO VERIFICACIÓN
//        //    FeatureSet features = ExtractFeatures(Sample, DPFP.Processing.DataPurpose.Verification);

//        //    if (features != null)
//        //    {
//        //        // 2. Mandamos la huella a la memoria RAM para buscar al cliente
//        //        var resultado = _accesoBLL.EvaluarAcceso(features);

//        //        // 3. Actualizamos la pantalla con el resultado
//        //        this.BeginInvoke((Action)(() => ProcesarResultadoVisual(resultado)));
//        //    }
//        //}




//        // --- EVENTO: CUANDO ALGUIEN PONE EL DEDO ---
//        public void OnComplete(object Capture, string ReaderSerialNumber, Sample Sample)
//        {
//            // 1. Interrumpimos el timer del cliente anterior y limpiamos la pantalla AL INSTANTE
//            this.BeginInvoke((Action)(() =>
//            {
//                tmrLimpiar.Stop();
//                ResetearPantalla(); // Borra la foto y datos del cliente anterior de la vista

//                // Opcional: Dar feedback visual de que se está leyendo la nueva huella
//                lblNombre.Text = "Procesando huella...";
//                lblMensaje.Text = "Por favor, espere un momento.";
//            }));

//            // 2. Extraemos características en MODO VERIFICACIÓN
//            FeatureSet features = ExtractFeatures(Sample, DPFP.Processing.DataPurpose.Verification); 

//             if (features != null)
//             {
//                // 3. Mandamos la huella a la memoria RAM para buscar al cliente[cite: 1]
//                var resultado = _accesoBLL.EvaluarAcceso(features);

//        // 4. Actualizamos la pantalla con el NUEVO resultado[cite: 1]
//             this.BeginInvoke((Action)(() => ProcesarResultadoVisual(resultado))); 
//             }
//        }


//        private void ProcesarResultadoVisual(ResultadoAcceso resultado)
//        {

//            if (picFotoCliente.Image != null)
//            {
//                picFotoCliente.Image.Dispose();
//                picFotoCliente.Image = null;
//            }

//            if (resultado.FotoBytes != null && resultado.FotoBytes.Length > 0)
//            {
//                using (var ms = new System.IO.MemoryStream(resultado.FotoBytes))
//                {
//                    picFotoCliente.Image = Image.FromStream(ms);
//                }
//                picFotoCliente.Visible = true;
//                lblIcono.Visible = false;
//            }
//            else
//            {
//                picFotoCliente.Visible = false;
//                lblIcono.Visible = true;
//            }

//            if (resultado.Encontrado)
//            {
//                lblNombre.Text = resultado.NombreCliente.ToUpper();
//                lblMensaje.Text = resultado.Mensaje;

//                switch (resultado.Estatus)
//                {
//                    case EstatusAcceso.PermitidoOK:
//                        pnlEstado.BackColor = Color.LimeGreen;
//                        lblNombre.ForeColor = Color.Black;
//                        lblMensaje.ForeColor = Color.Black;
//                        lblIcono.Text = "✅";
//                        break;

//                    case EstatusAcceso.PermitidoPorVencer:
//                        pnlEstado.BackColor = Color.Gold;
//                        lblNombre.ForeColor = Color.Black;
//                        lblMensaje.ForeColor = Color.Black;
//                        lblIcono.Text = "⚠️";
//                        break;

//                    case EstatusAcceso.DenegadoMembresiaVencida:
//                        pnlEstado.BackColor = Color.Crimson;
//                        lblNombre.ForeColor = Color.White;
//                        lblMensaje.ForeColor = Color.White;
//                        lblIcono.Text = "❌";
//                        break;
//                }
//                // Si está vencida o le quedan 0 días (vence hoy)
//                if (resultado.Estatus == EstatusAcceso.DenegadoMembresiaVencida || resultado.DiasRestantes <= 0)
//                {
//                    _clienteActualId = resultado.IdCliente;
//                    _clienteActualNombre = resultado.NombreCliente;
//                    btnRenovarMembresia.Visible = true;

//                    // Si hay que cobrar, le damos al admin 10 segundos para hacer clic antes de que se limpie la pantalla
//                    tmrLimpiar.Interval = 10000;
//                }
//                else
//                {
//                    btnRenovarMembresia.Visible = false;
//                    // Si entró normal, la pantalla se limpia rápido en 4 segundos
//                    tmrLimpiar.Interval = 4000;
//                }
//                // ======================================================

//            }
//            else
//            {
//                // Cliente no está en la base de datos
//                pnlEstado.BackColor = Color.FromArgb(45, 45, 50);
//                lblIcono.Text = "❓";
//                lblNombre.Text = "HUELLA NO RECONOCIDA";
//                lblNombre.ForeColor = Color.White;
//                lblMensaje.Text = "Por favor, acuda a recepción para registrarse.";
//                lblMensaje.ForeColor = Color.DarkGray;
//            }

//            // Iniciamos la cuenta regresiva para borrar el nombre
//            tmrLimpiar.Start();
//        }

//        private void ResetearPantalla()
//        {
//            tmrLimpiar.Stop();
//            pnlEstado.BackColor = Color.FromArgb(30, 30, 35);
//            lblIcono.Text = "👆";
//            lblIcono.Visible = true;       // <-- Vuelve el dedito
//            picFotoCliente.Visible = false; // <-- Se oculta la foto
//            btnRenovarMembresia.Visible = false; // <--- AGREGA ESTA LÍNEA
//            lblNombre.Text = "Esperando Huella...";
//            lblNombre.ForeColor = Color.White;
//            lblMensaje.Text = "Coloque su dedo sobre el lector biométrico";
//            lblMensaje.ForeColor = Color.DarkGray;
//        }

//        private FeatureSet ExtractFeatures(Sample Sample, DPFP.Processing.DataPurpose Purpose)
//        {
//            DPFP.Processing.FeatureExtraction Extractor = new DPFP.Processing.FeatureExtraction();
//            CaptureFeedback feedback = CaptureFeedback.None;
//            FeatureSet features = new FeatureSet();
//            Extractor.CreateFeatureSet(Sample, Purpose, ref feedback, ref features);
//            return (feedback == CaptureFeedback.Good) ? features : null;
//        }

//        // Interfaces obligatorias del SDK
//        public void OnFingerGone(object Capture, string ReaderSerialNumber) { }
//        public void OnFingerTouch(object Capture, string ReaderSerialNumber) { }
//        public void OnReaderConnect(object Capture, string ReaderSerialNumber) { }
//        public void OnReaderDisconnect(object Capture, string ReaderSerialNumber) { }
//        public void OnSampleQuality(object Capture, string ReaderSerialNumber, CaptureFeedback CaptureFeedback) { }

//        // Apagar lector y reloj al cerrar para limpiar RAM

//        private void FrmChecador_Load(object sender, EventArgs e)
//        {

//        }

//        private void TxtBuscadorManual_TextChanged(object sender, EventArgs e)
//        {
//            string texto = txtBuscadorManual.Text.Trim();
//            if (texto.Length >= 3) // Evitar búsquedas con 1 sola letra
//            {
//                var bll = new GymApp.BLL.AccesoBLL();
//                var resultados = bll.BuscarClientesManual(texto);

//                if (resultados.Count > 0)
//                {
//                    lstResultadosBusqueda.DataSource = resultados;
//                    lstResultadosBusqueda.Visible = true;
//                }
//                else
//                {
//                    lstResultadosBusqueda.Visible = false;
//                }
//            }
//            else
//            {
//                lstResultadosBusqueda.Visible = false;
//            }
//        }

//        private void LstResultadosBusqueda_Click(object sender, EventArgs e)
//        {
//            if (lstResultadosBusqueda.SelectedItem != null)
//            {
//                // 1. Extraemos al cliente seleccionado
//                var clienteSeleccionado = (GymApp.BLL.ResultadoAcceso)lstResultadosBusqueda.SelectedItem;

//                // 2. Lo pasamos por el semáforo y registramos asistencia
//                var bll = new GymApp.BLL.AccesoBLL();
//                var resultadoFinal = bll.EvaluarAccesoManual(clienteSeleccionado);

//                // 3. ¡Magia! Se lo mandamos a tu función visual que ya hace el cambio de panel y foto gigante
//                ProcesarResultadoVisual(resultadoFinal);

//                // 4. Limpiamos y ocultamos el buscador
//                txtBuscadorManual.Text = "";
//                lstResultadosBusqueda.Visible = false;

//                // Volvemos a enfocar el foco principal al formulario
//                this.Focus();
//            }
//        }

//        // ===== NUEVO MÉTODO PARA DESTRUIR EL LECTOR =====
//        public void ApagarLector()
//        {
//            if (Capturer != null)
//            {
//                try
//                {
//                    Capturer.StopCapture();
//                    Capturer.EventHandler = null; // Desconecta los eventos
//                    Capturer = null; // Libera el USB
//                }
//                catch { }
//            }
//            if (tmrReloj != null) tmrReloj.Stop();
//            if (tmrLimpiar != null) tmrLimpiar.Stop();
//        }

//        // Apagar lector y reloj al cerrar para limpiar RAM
//        protected override void OnFormClosing(FormClosingEventArgs e)
//        {
//            ApagarLector(); // Llamamos al método de arriba
//            base.OnFormClosing(e);
//        }
//    }
//}


using System;
using System.Drawing;
using System.Windows.Forms;
using DPFP;
using DPFP.Capture;
using GymApp.BLL; // Tu capa de negocio

namespace GYMMTZ
{
    public partial class FrmChecador : Form, DPFP.Capture.EventHandler
    {
        private Capture Capturer;
        private AccesoBLL _accesoBLL;
        private PictureBox picFotoCliente;

        // Controles de la UI
        private Label lblReloj;
        private Label lblFecha;
        private Label lblNombre;
        private Label lblMensaje;
        private Label lblVencimiento; // <-- NUEVO: Control para mostrar la fecha de vencimiento
        private Label lblUltimoPago;  // <-- NUEVO: Control para mostrar el monto del último pago
        private Panel pnlEstado;
        private Label lblIcono;
        private Button btnCerrar;
        private Label lblBuscar; // Etiqueta del buscador manual (se reposiciona al redimensionar)

        // Timers
        private Timer tmrReloj;
        private Timer tmrLimpiar;

        private TextBox txtBuscadorManual;
        private ListBox lstResultadosBusqueda;

        private Button btnRenovarMembresia;
        private Button btnVender;
        private int _clienteActualId;
        private string _clienteActualNombre;

        public FrmChecador()
        {
            // 1. Cargamos el motor de base de datos a la RAM
            _accesoBLL = new AccesoBLL();

            // 2. Construimos la Interfaz Gráfica al vuelo
            ConfigurarUI();

            // 3. Encendemos el lector
            IniciarLector();
        }

        private void ConfigurarUI()
        {
            // Se usa como control hijo dentro del panel principal: Dock=Fill
            // (WindowState no aplica cuando TopLevel=false).
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(18, 18, 20);

            // Botón discreto para cerrar el checador
            btnCerrar = new Button
            {
                Text = "✖ Salir del Checador",
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.DarkGray,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10f),
                Size = new Size(160, 40),
                Location = new Point(this.ClientSize.Width - 180, 20),
                Cursor = Cursors.Hand
            };
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.Click += (s, e) => this.Close();
            this.Controls.Add(btnCerrar);

            // Botón de Venta (fuera del panel de la huella, siempre disponible)
            btnVender = new Button
            {
                Text = "🛒 Venta",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                BackColor = Color.FromArgb(255, 100, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(160, 40),
                Location = new Point(20, 15),
                Cursor = Cursors.Hand
            };
            btnVender.FlatAppearance.BorderSize = 0;
            btnVender.Click += BtnVender_Click;
            this.Controls.Add(btnVender);

            // Reloj Digital Gigante
            lblReloj = new Label
            {
                Text = "00:00",
                Font = new Font("Segoe UI", 80f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(this.ClientSize.Width, 120),
                Location = new Point(0, 80),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblReloj);

            // Fecha debajo del reloj
            lblFecha = new Label
            {
                Text = "Cargando fecha...",
                Font = new Font("Segoe UI", 20f),
                ForeColor = Color.FromArgb(255, 69, 0),
                AutoSize = false,
                Size = new Size(this.ClientSize.Width, 40),
                Location = new Point(0, 200),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblFecha);

            // ==========================================
            // PANEL DE ESTADO
            // ==========================================
            pnlEstado = new Panel
            {
                Size = new Size(900, 540),
                Location = new Point((this.ClientSize.Width - 900) / 2, 250),
                BackColor = Color.FromArgb(30, 30, 35)
            };

            lblIcono = new Label
            {
                Text = "👆",
                Font = new Font("Segoe UI", 70f),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(900, 100),
                Location = new Point(0, 120),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            pnlEstado.Controls.Add(lblIcono);

            picFotoCliente = new PictureBox
            {
                Size = new Size(240, 240),
                Location = new Point((pnlEstado.Width - 240) / 2, 40),
                BackColor = Color.Transparent,
                SizeMode = PictureBoxSizeMode.Zoom,
                Visible = false
            };

            picFotoCliente.Paint += (s, ev) => {
                System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath();
                gp.AddEllipse(0, 0, picFotoCliente.Width - 1, picFotoCliente.Height - 1);
                picFotoCliente.Region = new Region(gp);
            };
            pnlEstado.Controls.Add(picFotoCliente);

            lblNombre = new Label
            {
                Text = "Esperando Huella...",
                Font = new Font("Segoe UI", 28f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(900, 50),
                Location = new Point(0, 250),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            pnlEstado.Controls.Add(lblNombre);

            lblMensaje = new Label
            {
                Text = "Coloque su dedo sobre el lector biométrico",
                Font = new Font("Segoe UI", 18f),
                ForeColor = Color.DarkGray,
                AutoSize = false,
                Size = new Size(900, 75),
                Location = new Point(0, 310),
                TextAlign = ContentAlignment.TopCenter,
                BackColor = Color.Transparent
            };
            pnlEstado.Controls.Add(lblMensaje);

            // ====== CONFIGURACIÓN DEL LABEL DE VENCIMIENTO ======
            lblVencimiento = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(900, 30),
                Location = new Point(0, 378),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            pnlEstado.Controls.Add(lblVencimiento);

            // ====== NUEVO: LABEL DEL ÚLTIMO PAGO ======
            lblUltimoPago = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 15f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(900, 28),
                Location = new Point(0, 408),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            pnlEstado.Controls.Add(lblUltimoPago);

            // Botón de Renovación
            btnRenovarMembresia = new Button
            {
                Text = "🛒 Renovar Membresía",
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                BackColor = Color.FromArgb(255, 69, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(300, 45),
                Location = new Point((pnlEstado.Width - 300) / 2, 440),
                Cursor = Cursors.Hand,
                Visible = false
            };
            btnRenovarMembresia.FlatAppearance.BorderSize = 0;
            btnRenovarMembresia.Click += BtnRenovarMembresia_Click;
            pnlEstado.Controls.Add(btnRenovarMembresia);
            btnRenovarMembresia.BringToFront();

            this.Controls.Add(pnlEstado);

            // ==========================================
            // BÚSQUEDA MANUAL
            // ==========================================
            int buscadorWidth = Math.Min(900, this.ClientSize.Width - 60);
            int buscadorX = (this.ClientSize.Width - buscadorWidth) / 2;
            int buscadorYBase = pnlEstado.Location.Y + pnlEstado.Height + 20;

            lblBuscar = new Label
            {
                Text = "🔍 Búsqueda de Miembro (Ingreso Manual):",
                Location = new Point(buscadorX, buscadorYBase),
                Size = new Size(buscadorWidth, 30), // <-- Le damos el mismo ancho
                AutoSize = false, // <-- Quitamos el AutoSize para poder centrarlo
                TextAlign = ContentAlignment.MiddleCenter, // <-- Centramos el texto con el reloj y la huella
                ForeColor = Color.DarkGray,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                BackColor = Color.Transparent
            };
            this.Controls.Add(lblBuscar);

            txtBuscadorManual = new TextBox
            {
                Location = new Point(buscadorX, buscadorYBase + 30),
                Width = buscadorWidth,
                Font = new Font("Segoe UI", 18f),
                BackColor = Color.FromArgb(35, 35, 40),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = HorizontalAlignment.Center
            };
            txtBuscadorManual.TextChanged += TxtBuscadorManual_TextChanged;
            this.Controls.Add(txtBuscadorManual);

            lstResultadosBusqueda = new ListBox
            {
                Location = new Point(buscadorX, txtBuscadorManual.Location.Y + txtBuscadorManual.Height + 2),
                Width = buscadorWidth,
                Height = 220,
                Font = new Font("Segoe UI", 14f),
                BackColor = Color.FromArgb(30, 30, 35),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false,
                DisplayMember = "NombreCliente",
                Cursor = Cursors.Hand
            };
            lstResultadosBusqueda.Click += LstResultadosBusqueda_Click;
            this.Controls.Add(lstResultadosBusqueda);

            lblBuscar.BringToFront();
            txtBuscadorManual.BringToFront();
            lstResultadosBusqueda.BringToFront();

            // ==========================================
            // TIMERS
            // ==========================================
            tmrReloj = new Timer { Interval = 1000 };
            tmrReloj.Tick += (s, e) => {
                lblReloj.Text = DateTime.Now.ToString("HH:mm:ss");
                lblFecha.Text = DateTime.Now.ToString("dddd, dd 'de' MMMM 'de' yyyy").ToUpper();
            };
            tmrReloj.Start();

            // Configurar Timer para Limpiar Pantalla (45 segundos = 45000 ms)
            tmrLimpiar = new Timer { Interval = 45000 };
            tmrLimpiar.Tick += (s, e) => ResetearPantalla();

            // El checador se hospeda dentro del panel del menú: hay que
            // recalcular las posiciones cuando cambia el tamaño disponible.
            this.Resize += (s, e) => AjustarDiseno();
        }

        // Centra todos los elementos usando el ancho REAL del control contenedor
        // (no el de la pantalla completa, porque el menú ocupa la barra lateral).
        private void AjustarDiseno()
        {
            if (lblReloj == null || pnlEstado == null || lblBuscar == null) return;

            int ancho = Math.Max(this.ClientSize.Width, 500);
            int alto = Math.Max(this.ClientSize.Height, 500);

            // Cabecera: venta (izquierda), reloj, fecha y salir (derecha)
            btnVender.Location = new Point(20, 15);
            btnVender.BringToFront();
            btnCerrar.Location = new Point(ancho - btnCerrar.Width - 20, 15);
            btnCerrar.BringToFront();
            lblReloj.Size = new Size(ancho, 120);
            lblReloj.Location = new Point(0, 80);
            lblFecha.Size = new Size(ancho, 40);
            lblFecha.Location = new Point(0, 200);

            // Espacio disponible para el panel entre la fecha y el buscador
            int yPanel = 250;
            int espacioBuscador = 110; // etiqueta + caja + margen
            int altoDisponible = Math.Max(alto - yPanel - espacioBuscador, 440);
            int panelAlto = Math.Min(540, altoDisponible);
            int panelAncho = Math.Min(900, Math.Max(ancho - 60, 320));

            pnlEstado.Size = new Size(panelAncho, panelAlto);
            pnlEstado.Location = new Point((ancho - panelAncho) / 2, yPanel);
            AjustarContenidoPanel(panelAlto);

            // Buscador manual, alineado con el panel
            int buscadorAncho = panelAncho;
            int x = (ancho - buscadorAncho) / 2;
            int yBuscador = pnlEstado.Bottom + 12;

            lblBuscar.Size = new Size(buscadorAncho, 30);
            lblBuscar.Location = new Point(x, yBuscador);

            txtBuscadorManual.Width = buscadorAncho;
            txtBuscadorManual.Location = new Point(x, yBuscador + 30);

            lstResultadosBusqueda.Width = buscadorAncho;
            lstResultadosBusqueda.Location = new Point(x, txtBuscadorManual.Bottom + 2);
            lstResultadosBusqueda.Height = Math.Min(220, Math.Max(80, alto - lstResultadosBusqueda.Top - 20));
        }

        // Adapta los controles internos del panel cuando este es más bajo que 540 px
        private void AjustarContenidoPanel(int panelAlto)
        {
            double escala = Math.Min(1.0, panelAlto / 540.0);
            int ancho = pnlEstado.Width;

            lblIcono.Size = new Size(ancho, Escalar(100, escala));
            lblIcono.Location = new Point(0, Escalar(120, escala));

            int tamFoto = Escalar(240, escala);
            picFotoCliente.Size = new Size(tamFoto, tamFoto);
            picFotoCliente.Location = new Point((ancho - tamFoto) / 2, Escalar(40, escala));

            lblNombre.Size = new Size(ancho, Escalar(50, escala));
            lblNombre.Location = new Point(0, Escalar(250, escala));

            lblMensaje.Size = new Size(ancho, Escalar(75, escala));
            lblMensaje.Location = new Point(0, Escalar(310, escala));

            lblVencimiento.Size = new Size(ancho, Escalar(30, escala));
            lblVencimiento.Location = new Point(0, Escalar(378, escala));

            lblUltimoPago.Size = new Size(ancho, Escalar(28, escala));
            lblUltimoPago.Location = new Point(0, Escalar(408, escala));

            int yBoton = Escalar(440, escala);
            btnRenovarMembresia.Location = new Point((ancho - btnRenovarMembresia.Width) / 2, yBoton);
        }

        private int Escalar(int valor, double escala)
        {
            return (int)Math.Round(valor * escala);
        }

        private void BtnRenovarMembresia_Click(object sender, EventArgs e)
        {
            AbrirVenta(ventaProductos: false);
        }


        private void BtnVender_Click(object sender, EventArgs e)
        {
            // Después de checar su entrada, el socio puede pedir agua, dulce, etc.
            AbrirVenta(ventaProductos: true);
        }

        // Abre el punto de venta con el último socio identificado por huella.
        // ventaProductos=true -> catálogo normal; false -> alta/renovación de membresía.
        private void AbrirVenta(bool ventaProductos)
        {
            tmrLimpiar.Stop();

            if (_clienteActualId > 0)
            {
                using (var frm = ventaProductos
                    ? new FrmVenta(_clienteActualId, _clienteActualNombre, true)
                    : new FrmVenta(_clienteActualId, _clienteActualNombre))
                {
                    frm.ShowDialog();
                }
            }
            else
            {
                using (var frm = new FrmVenta())
                {
                    frm.ShowDialog();
                }
            }

            ResetearPantalla();
            this.Focus();
        }



        private void IniciarLector()
        {
            try
            {
                Capturer = new Capture();
                Capturer.EventHandler = this;
                Capturer.StartCapture();
            }
            catch
            {
                lblNombre.Text = "ERROR DE HARDWARE";
                lblMensaje.Text = "Lector no conectado. Verifique el puerto USB.";
                pnlEstado.BackColor = Color.DarkRed;
            }
        }

        // --- EVENTO: CUANDO ALGUIEN PONE EL DEDO ---
        public void OnComplete(object Capture, string ReaderSerialNumber, Sample Sample)
        {
            // 1. Limpieza instantánea e interrupción del timer para dar paso al nuevo socio
            this.BeginInvoke((Action)(() =>
            {
                tmrLimpiar.Stop();
                ResetearPantalla();
                lblNombre.Text = "Procesando huella...";
                lblMensaje.Text = "Por favor, espere un momento.";
            }));

            // 2. Extraemos características en MODO VERIFICACIÓN
            FeatureSet features = ExtractFeatures(Sample, DPFP.Processing.DataPurpose.Verification);

            if (features != null)
            {
                // 3. Evaluamos huella contra la BLL
                var resultado = _accesoBLL.EvaluarAcceso(features);

                // 4. Mostramos el resultado
                this.BeginInvoke((Action)(() => ProcesarResultadoVisual(resultado)));
            }
        }

        private void ProcesarResultadoVisual(ResultadoAcceso resultado)
        {
            if (picFotoCliente.Image != null)
            {
                picFotoCliente.Image.Dispose();
                picFotoCliente.Image = null;
            }

            if (resultado.FotoBytes != null && resultado.FotoBytes.Length > 0)
            {
                using (var ms = new System.IO.MemoryStream(resultado.FotoBytes))
                {
                    picFotoCliente.Image = Image.FromStream(ms);
                }
                picFotoCliente.Visible = true;
                lblIcono.Visible = false;
            }
            else
            {
                picFotoCliente.Visible = false;
                lblIcono.Visible = true;
            }

            if (resultado.Encontrado)
            {
                lblNombre.Text = resultado.NombreCliente.ToUpper();
                lblMensaje.Text = resultado.Mensaje;

                // Mostramos la fecha de vencimiento formateada
                lblVencimiento.Text = $"Vence: {resultado.FechaVencimiento:dd/MM/yyyy}";

                // Mostramos el monto del último pago del socio
                MostrarUltimoPago(resultado);

                switch (resultado.Estatus)
                {
                    case EstatusAcceso.PermitidoOK:
                        pnlEstado.BackColor = Color.LimeGreen;
                        lblNombre.ForeColor = Color.Black;
                        lblMensaje.ForeColor = Color.Black;
                        lblVencimiento.ForeColor = Color.FromArgb(20, 20, 20);
                        lblUltimoPago.ForeColor = Color.FromArgb(20, 20, 20);
                        lblIcono.Text = "✅";
                        break;

                    case EstatusAcceso.PermitidoPorVencer:
                        pnlEstado.BackColor = Color.Gold;
                        lblNombre.ForeColor = Color.Black;
                        lblMensaje.ForeColor = Color.Black;
                        lblVencimiento.ForeColor = Color.FromArgb(20, 20, 20);
                        lblUltimoPago.ForeColor = Color.FromArgb(20, 20, 20);
                        lblIcono.Text = "⚠️";
                        break;

                    case EstatusAcceso.DenegadoMembresiaVencida:
                        pnlEstado.BackColor = Color.Crimson;
                        lblNombre.ForeColor = Color.White;
                        lblMensaje.ForeColor = Color.White;
                        lblVencimiento.ForeColor = Color.White;
                        lblUltimoPago.ForeColor = Color.White;
                        lblIcono.Text = "❌";
                        break;
                }

                // El botón de renovación se muestra para TODOS los socios reconocidos,
                // sin importar si su membresía está activa, por vencer o vencida.
                _clienteActualId = resultado.IdCliente;
                _clienteActualNombre = resultado.NombreCliente;
                btnRenovarMembresia.Visible = true;

                // Temporizador configurado a 45 segundos (45000 ms)
                tmrLimpiar.Interval = 45000;
            }
            else
            {
                // Cliente no reconocido
                pnlEstado.BackColor = Color.FromArgb(45, 45, 50);
                lblIcono.Text = "❓";
                lblNombre.Text = "HUELLA NO RECONOCIDA";
                lblNombre.ForeColor = Color.White;
                lblMensaje.Text = "Por favor, acuda a recepción para registrarse.";
                lblMensaje.ForeColor = Color.DarkGray;
                lblVencimiento.Text = "";
                lblUltimoPago.Text = "";
                btnRenovarMembresia.Visible = false;

                // Para huellas no reconocidas, 5 segundos son suficientes para no bloquear la pantalla
                tmrLimpiar.Interval = 5000;
            }

            // Arrancamos la cuenta regresiva
            tmrLimpiar.Start();
        }

        private void MostrarUltimoPago(ResultadoAcceso resultado)
        {
            if (resultado.MontoUltimoPago.HasValue && resultado.MontoUltimoPago.Value > 0)
            {
                string texto = $"Último pago: {resultado.MontoUltimoPago.Value.ToString("$#,##0.00")}";

                if (resultado.FechaUltimoPago.HasValue && resultado.FechaUltimoPago.Value.Year > 1)
                    texto += $" ({resultado.FechaUltimoPago.Value:dd/MM/yyyy})";

                lblUltimoPago.Text = texto;
            }
            else
            {
                lblUltimoPago.Text = "Último pago: Sin registros";
            }
        }

        private void ResetearPantalla()
        {
            tmrLimpiar.Stop();
            pnlEstado.BackColor = Color.FromArgb(30, 30, 35);
            lblIcono.Text = "👆";
            lblIcono.Visible = true;
            picFotoCliente.Visible = false;
            btnRenovarMembresia.Visible = false;
            lblVencimiento.Text = ""; // <-- Limpiamos el texto de vencimiento
            lblUltimoPago.Text = "";  // <-- Limpiamos el texto del último pago
            lblNombre.Text = "Esperando Huella...";
            lblNombre.ForeColor = Color.White;
            lblMensaje.Text = "Coloque su dedo sobre el lector biométrico";
            lblMensaje.ForeColor = Color.DarkGray;
        }

        private FeatureSet ExtractFeatures(Sample Sample, DPFP.Processing.DataPurpose Purpose)
        {
            DPFP.Processing.FeatureExtraction Extractor = new DPFP.Processing.FeatureExtraction();
            CaptureFeedback feedback = CaptureFeedback.None;
            FeatureSet features = new FeatureSet();
            Extractor.CreateFeatureSet(Sample, Purpose, ref feedback, ref features);
            return (feedback == CaptureFeedback.Good) ? features : null;
        }

        // Interfaces obligatorias del SDK
        public void OnFingerGone(object Capture, string ReaderSerialNumber) { }
        public void OnFingerTouch(object Capture, string ReaderSerialNumber) { }
        public void OnReaderConnect(object Capture, string ReaderSerialNumber) { }
        public void OnReaderDisconnect(object Capture, string ReaderSerialNumber) { }
        public void OnSampleQuality(object Capture, string ReaderSerialNumber, CaptureFeedback CaptureFeedback) { }

        private void FrmChecador_Load(object sender, EventArgs e)
        {
            // Aquí el formulario ya está dentro de _content y tiene su tamaño real.
            AjustarDiseno();
        }

        private void TxtBuscadorManual_TextChanged(object sender, EventArgs e)
        {
            string texto = txtBuscadorManual.Text.Trim();
            if (texto.Length >= 3)
            {
                var bll = new GymApp.BLL.AccesoBLL();
                var resultados = bll.BuscarClientesManual(texto);

                if (resultados.Count > 0)
                {
                    lstResultadosBusqueda.DataSource = resultados;
                    lstResultadosBusqueda.Visible = true;
                }
                else
                {
                    lstResultadosBusqueda.Visible = false;
                }
            }
            else
            {
                lstResultadosBusqueda.Visible = false;
            }
        }

        private void LstResultadosBusqueda_Click(object sender, EventArgs e)
        {
            if (lstResultadosBusqueda.SelectedItem != null)
            {
                var clienteSeleccionado = (GymApp.BLL.ResultadoAcceso)lstResultadosBusqueda.SelectedItem;
                var bll = new GymApp.BLL.AccesoBLL();
                var resultadoFinal = bll.EvaluarAccesoManual(clienteSeleccionado);

                ProcesarResultadoVisual(resultadoFinal);

                txtBuscadorManual.Text = "";
                lstResultadosBusqueda.Visible = false;
                this.Focus();
            }
        }

        public void ApagarLector()
        {
            if (Capturer != null)
            {
                try
                {
                    Capturer.StopCapture();
                    Capturer.EventHandler = null;
                    Capturer = null;
                }
                catch { }
            }
            if (tmrReloj != null) tmrReloj.Stop();
            if (tmrLimpiar != null) tmrLimpiar.Stop();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            ApagarLector();
            base.OnFormClosing(e);
        }
    }
}