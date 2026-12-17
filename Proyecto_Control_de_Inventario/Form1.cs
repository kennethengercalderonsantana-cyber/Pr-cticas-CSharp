namespace Proyecto_Control_de_Inventario
{
    public partial class Form1 : Form
    {
        bool productoRegistrado = false;
        string codigo = "";
        string producto = "";
        decimal costo = 0;
        int existencia = 0;
        int minimo = 0;
        private readonly ErrorProvider errorProvider1 = new ErrorProvider();

        public Form1()
        {
            InitializeComponent();
        }


        private void txtCódigo_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCódigo.Text) || !txtCódigo.Text.All(char.IsDigit))
            {
                errorProvider1.SetError(txtCódigo, "El código debe contener solo dígitos.");
            }
            else
            {
                errorProvider1.SetError(txtCódigo, "");
            }
        }

        private void txtProducto_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProducto.Text))
            {
                errorProvider1.SetError(txtProducto, "El nombre del producto no puede estar vacío.");
            }
            else
            {
                errorProvider1.SetError(txtProducto, "");
            }
        }

        private void txtCosto_TextChanged(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtCosto.Text, out decimal c) || c <= 0)
            {
                errorProvider1.SetError(txtCosto, "El costo debe ser un decimal mayor que 0.");
            }
            else
            {
                errorProvider1.SetError(txtCosto, "");
            }
        }

        private void txtExistencia_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(txtExistencia.Text, out int ex) || ex < 0)
            {
                errorProvider1.SetError(txtExistencia, "La existencia debe ser un entero mayor o igual a 0.");
            }
            else
            {
                errorProvider1.SetError(txtExistencia, "");
            }
        }

        private void txtMínimo_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMínimo.Text, out int min) || min <= 0)
            {
                errorProvider1.SetError(txtMínimo, "El mínimo debe ser un entero mayor que 0.");
            }
            else
            {
                errorProvider1.SetError(txtMínimo, "");
            }
        }

        private void txtMovimiento_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMovimiento.Text, out int mov) || mov <= 0)
            {
                errorProvider1.SetError(txtMovimiento, "El movimiento debe ser un entero mayor que 0.");
            }
            else if (rdbSalida.Checked && productoRegistrado && mov > existencia)
            {
                errorProvider1.SetError(txtMovimiento, "La salida supera la existencia actual.");
            }
            else
            {
                errorProvider1.SetError(txtMovimiento, "");
            }
        }

        private void lblExistencia_Click(object sender, EventArgs e)
        {
            lblExistencia.Text = existencia.ToString() + " unidades";

        }

        private void lblValor_Click(object sender, EventArgs e)
        {
            decimal valorTotal = existencia * costo;
            lblValor.Text = "RD$ " + valorTotal.ToString("N2");

        }

        private void rdbEntrada_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbEntrada.Checked)
            {
                errorProvider1.SetError(txtMovimiento, "");
            }
        }

        private void rdbSalida_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbSalida.Checked && productoRegistrado && int.TryParse(txtMovimiento.Text, out int mov) && mov > existencia)
            {
                errorProvider1.SetError(txtMovimiento, "La salida supera la existencia actual.");
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            bool valido = true;

            // Validar Código
            if (string.IsNullOrWhiteSpace(txtCódigo.Text) || !txtCódigo.Text.All(char.IsDigit))
            {
                errorProvider1.SetError(txtCódigo, "El código debe contener solo dígitos.");
                valido = false;
            }
            else errorProvider1.SetError(txtCódigo, "");

            // Validar Producto
            if (string.IsNullOrWhiteSpace(txtProducto.Text))
            {
                errorProvider1.SetError(txtProducto, "El nombre del producto es obligatorio.");
                valido = false;
            }
            else errorProvider1.SetError(txtProducto, "");

            // Validar Costo
            if (!decimal.TryParse(txtCosto.Text, out decimal c) || c <= 0)
            {
                errorProvider1.SetError(txtCosto, "Debe ser un decimal mayor que 0.");
                valido = false;
            }
            else errorProvider1.SetError(txtCosto, "");

            // Validar Existencia
            if (!int.TryParse(txtExistencia.Text, out int ex) || ex < 0)
            {
                errorProvider1.SetError(txtExistencia, "Debe ser un entero mayor o igual a 0.");
                valido = false;
            }
            else errorProvider1.SetError(txtExistencia, "");

            // Validar Mínimo
            if (!int.TryParse(txtMínimo.Text, out int min) || min <= 0)
            {
                errorProvider1.SetError(txtMínimo, "Debe ser un entero mayor que 0.");
                valido = false;
            }
            else errorProvider1.SetError(txtMínimo, "");

            if (!valido)
            {
                MessageBox.Show("Hay campos inválidos. Revise los errores marcados.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Guardar datos
            codigo = txtCódigo.Text.Trim();
            producto = txtProducto.Text.Trim();
            costo = c;
            existencia = ex;
            minimo = min;
            productoRegistrado = true;

            // Actualizar Labels
            lblExistencia.Text = existencia.ToString() + " unidades";
            lblValor.Text = "RD$ " + (existencia * costo).ToString("N2");

            MessageBox.Show("Producto registrado correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnAplicar_Click(object sender, EventArgs e)
        {
            if (!productoRegistrado)
            {
                MessageBox.Show("Debe registrar un producto antes de aplicar un movimiento.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtMovimiento.Text, out int mov) || mov <= 0)
            {
                errorProvider1.SetError(txtMovimiento, "El movimiento debe ser un entero mayor que 0.");
                MessageBox.Show("Hay campos inválidos. Ingrese un movimiento válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!rdbEntrada.Checked && !rdbSalida.Checked)
            {
                MessageBox.Show("Seleccione si el movimiento es de Entrada o Salida.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (rdbSalida.Checked)
            {
                if (mov > existencia)
                {
                    errorProvider1.SetError(txtMovimiento, "La salida supera la existencia actual.");
                    MessageBox.Show("No hay suficiente existencia para realizar esta salida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult confirmacion = MessageBox.Show(
                    $"¿Está seguro de registrar una salida de {mov} unidades de {producto}?",
                    "Confirmar salida",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirmacion == DialogResult.No) return;

                existencia -= mov;
            }
            else if (rdbEntrada.Checked)
            {
                existencia += mov;
            }

            errorProvider1.SetError(txtMovimiento, "");

            // Actualizar Labels
            lblExistencia.Text = existencia.ToString() + " unidades";
            lblValor.Text = "RD$ " + (existencia * costo).ToString("N2");

            MessageBox.Show("Movimiento aplicado correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Alerta si el producto queda por debajo del mínimo
            if (existencia <= minimo)
            {
                MessageBox.Show($"¡Atención! El producto '{producto}' está por reponer (Existencia: {existencia}, Mínimo: {minimo}).", "Producto por reponer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            txtMovimiento.Clear();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            txtCódigo.Clear();
            txtProducto.Clear();
            txtCosto.Clear();
            txtExistencia.Clear();
            txtMínimo.Clear();
            txtMovimiento.Clear();

            lblExistencia.Text = "0 unidades";
            lblValor.Text = "RD$ 0.00";

            rdbEntrada.Checked = false;
            rdbSalida.Checked = false;

            errorProvider1.Clear();
            productoRegistrado = false;
            codigo = "";
            producto = "";
            costo = 0;
            existencia = 0;
            minimo = 0;

            txtCódigo.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Desea salir de la aplicación?",
                "Salir",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
