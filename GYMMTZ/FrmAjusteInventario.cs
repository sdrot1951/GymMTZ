using GymApp.BLL; // <--- Importante para acceder a ProductoBLL
using System;
using System.Drawing;
using System.Windows.Forms;

namespace GYMMTZ
{
    public partial class FrmAjusteInventario : Form
    {
        private ComboBox cmbProductos, cmbTipoMovimiento;
        private TextBox txtCantidad, txtReferencia;
        private Button btnGuardar, btnCancelar;
        private InventarioBLL inventarioBLL = new InventarioBLL();

        // Variable para guardar el ID si lo pasamos desde el menú
        private int _idProductoPreseleccionado = 0;

        // Constructor estándar
        public FrmAjusteInventario()
        {
            InitializeComponent();
            ConfigurarUI();
        }

        // Constructor sobrecargado (Para cuando seleccionas el producto desde el Grid)
        public FrmAjusteInventario(int idProducto)
        {
            InitializeComponent();
            ConfigurarUI();
            _idProductoPreseleccionado = idProducto;
        }

        private void FrmAjusteInventario_Load(object sender, EventArgs e)
        {
            CargarDatosIniciales();
        }

        private void ConfigurarUI()
        {
            // Fondo oscuro sin bordes nativos
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(20, 20, 20);
            this.ForeColor = Color.White;
            this.Size = new Size(380, 530);
            this.StartPosition = FormStartPosition.CenterParent;

            // Borde del formulario (AHORA EN NARANJA 255, 69, 0 para igualar a FrmDevoluciones)
            this.Paint += (s, e) => { ControlPaint.DrawBorder(e.Graphics, this.ClientRectangle, Color.FromArgb(255, 69, 0), ButtonBorderStyle.Solid); };

            // Título (AHORA EN NARANJA)
            Label lblTitulo = new Label { Text = "📦 Ajuste de Inventario", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.FromArgb(255, 69, 0), Location = new Point(20, 20), AutoSize = true };
            Label lblAviso = new Label { Text = "Registra entradas, salidas o mermas\npara mantener el stock actualizado.", ForeColor = Color.DarkGray, Font = new Font("Segoe UI", 9), Location = new Point(23, 55), AutoSize = true };

            // Controles...
            Label lblProducto = new Label { Text = "Seleccionar Producto:", Location = new Point(20, 100), AutoSize = true };
            cmbProductos = new ComboBox { Location = new Point(20, 120), Width = 340, BackColor = Color.FromArgb(35, 35, 40), ForeColor = Color.White, Font = new Font("Segoe UI", 12), DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };

            Label lblMovimiento = new Label { Text = "Tipo de Movimiento:", Location = new Point(20, 170), AutoSize = true };
            cmbTipoMovimiento = new ComboBox { Location = new Point(20, 190), Width = 340, BackColor = Color.FromArgb(35, 35, 40), ForeColor = Color.White, Font = new Font("Segoe UI", 12), DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };

            Label lblCantidad = new Label { Text = "Cantidad (Ej. 5 o -2):", Location = new Point(20, 240), AutoSize = true };
            txtCantidad = new TextBox { Location = new Point(20, 260), Width = 340, BackColor = Color.FromArgb(35, 35, 40), ForeColor = Color.LimeGreen, Font = new Font("Segoe UI", 12, FontStyle.Bold) };

            Label lblReferencia = new Label { Text = "Referencia o Motivo (Obligatorio):", Location = new Point(20, 310), AutoSize = true };
            txtReferencia = new TextBox { Location = new Point(20, 330), Width = 340, Height = 60, Multiline = true, BackColor = Color.FromArgb(35, 35, 40), ForeColor = Color.White };

            // Botón Guardar (AHORA EN NARANJA)
            btnGuardar = new Button { Text = "💾 GUARDAR AJUSTE", Location = new Point(20, 420), Width = 340, Height = 40, BackColor = Color.FromArgb(255, 69, 0), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += BtnGuardar_Click;

            // Botón Cancelar (Gris oscuro)
            btnCancelar = new Button { Text = "Cerrar", Location = new Point(20, 470), Width = 340, Height = 35, BackColor = Color.FromArgb(45, 45, 50), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] { lblTitulo, lblAviso, lblProducto, cmbProductos, lblMovimiento, cmbTipoMovimiento, lblCantidad, txtCantidad, lblReferencia, txtReferencia, btnGuardar, btnCancelar });
        }

        private void CargarDatosIniciales()
        {
            try
            {
                // 1. Cargar tipos de movimiento estáticos
                cmbTipoMovimiento.Items.AddRange(new string[] { "Entrada", "Salida", "Ajuste por Merma" });
                cmbTipoMovimiento.SelectedIndex = 0;

                // 2. MAGIA AQUÍ: Cargar productos reales desde BD
                var bllProd = new ProductoBLL();
                var listaProductos = bllProd.ObtenerTodos();

                cmbProductos.DataSource = listaProductos;
                cmbProductos.DisplayMember = "fcDescripcion"; // Lo que el usuario ve
                cmbProductos.ValueMember = "fiProducto";      // El ID real oculto

                // 3. Autoseleccionar si venimos del Grid en el menú
                if (_idProductoPreseleccionado > 0)
                {
                    cmbProductos.SelectedValue = _idProductoPreseleccionado;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los productos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validación básica
                if (cmbProductos.SelectedValue == null)
                {
                    MessageBox.Show("Por favor seleccione un producto.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int idProducto = Convert.ToInt32(cmbProductos.SelectedValue);

                if (!int.TryParse(txtCantidad.Text, out int cantidad) || cantidad == 0)
                {
                    MessageBox.Show("Ingrese una cantidad numérica válida (distinta de 0).", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtReferencia.Text))
                {
                    MessageBox.Show("El motivo o referencia es obligatorio para la auditoría.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string tipoMovimiento = cmbTipoMovimiento.SelectedItem.ToString();
                string referencia = txtReferencia.Text.Trim();

                // Confirmación y guardado
                if (MessageBox.Show($"¿Confirmar movimiento de tipo '{tipoMovimiento}' por {cantidad} unidades?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int idUsuarioActual = GymApp.Core.SesionGlobal.IdEmpleado;
                    bool exito = inventarioBLL.RegistrarAjuste(idProducto, cantidad, tipoMovimiento, referencia, idUsuarioActual); 

                    if (exito)
                    {
                        MessageBox.Show("El inventario ha sido ajustado correctamente.", "Operación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}