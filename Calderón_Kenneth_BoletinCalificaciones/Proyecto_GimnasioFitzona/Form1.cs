namespace Proyecto_GimnasioFitzona
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InicializarFormulario();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            // Limpia espacios innecesarios al validar o al leer el nombre
            string nombreActual = txtNombre.Text.Trim();
        }

        private void txtTeléfono_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permite dígitos, tecla de retroceso y guion para formato telefónico
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != '-')
            {
                e.Handled = true;
            }
        }

        private void nudEdad_ValueChanged(object sender, EventArgs e)
        {
        }

        private void ConfigurarEdad()
        {
            // Requisito 3: mínimo 14 y máximo 80
            nudEdad.Minimum = 14;
            nudEdad.Maximum = 80;
            nudEdad.Value = 18;
        }

        private void rbBásico_CheckedChanged(object sender, EventArgs e)
        {
            if (rbBásico.Checked)
            {
                HabilitarServicios();
            }
        }

        private void HabilitarServicios()
        {
            chkSpinning.Enabled = true;
            chkCasillero.Enabled = true;
            chkEntrenador.Enabled = true;
            grpServicios.Enabled = true;
        }

        private void rbEstándar_CheckedChanged(object sender, EventArgs e)
        {
            if (rbEstándar.Checked)
            {
                HabilitarServicios();
            }
        }

        private void rbPremium_CheckedChanged(object sender, EventArgs e)
        {
            if (rbPremium.Checked)
            {
                HabilitarServicios();
            }
        }

        private void chkEntrenador_CheckedChanged(object sender, EventArgs e)
        {
        }

        private decimal ObtenerMontoEntrenador()
        {
            return chkEntrenador.Checked ? 1000m : 0m;
        }

        private void chkCasillero_CheckedChanged(object sender, EventArgs e)
        {
        }

        private decimal ObtenerMontoCasillero()
        {
            return chkCasillero.Checked ? 300m : 0m;
        }

        private void chkSpinning_CheckedChanged(object sender, EventArgs e)
        {
        }

        private decimal ObtenerMontoSpinning()
        {
            return chkSpinning.Checked ? 500m : 0m;
        }

        private void rbEfectivo_CheckedChanged(object sender, EventArgs e)
        {
        }

        private decimal ObtenerPorcentajeDescuento()
        {
            // 5% de descuento en efectivo
            return rbEfectivo.Checked ? 0.05m : 0m;
        }

        private void rbTarjeta_CheckedChanged(object sender, EventArgs e)
        {
        }

        private decimal ObtenerPorcentajeRecargo()
        {
            // 3% de recargo con tarjeta
            return rbTarjeta.Checked ? 0.03m : 0m;
        }

        private void rbTransferencia_CheckedChanged(object sender, EventArgs e)
        {
        }

        private bool EsTransferenciaSeleccionada()
        {
            // Sin cambio en descuento ni recargo
            return rbTransferencia.Checked;
        }

        private void lblSubtotal_Click(object sender, EventArgs e)
        {
        }

        private void MostrarSubtotal(decimal subtotal)
        {
            lblsubtotal.Text = $"RD$ {subtotal:N2}";
        }

        private void lblDescuento_Click(object sender, EventArgs e)
        {
        }

        private void MostrarDescuento(decimal descuento)
        {
            lblDescuento.Text = $"RD$ {descuento:N2}";
        }

        private void lblRecargo_Click(object sender, EventArgs e)
        {
        }

        private void MostrarRecargo(decimal recargo)
        {
            lblRecargo.Text = $"RD$ {recargo:N2}";
        }

        private void lblTotal_Click(object sender, EventArgs e)
        {
        }

        private void MostrarTotal(decimal total)
        {
            lblTotal.Text = $"RD$ {total:N2}";
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            CalcularInscripcion();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            RestablecerFormulario();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            // Requisito 8: pedir confirmación antes de cerrar
            DialogResult resultado = MessageBox.Show(
                "¿Deseas salir de la aplicación?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resultado == DialogResult.Yes)
            {
                Close();
            }
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
        private void InicializarFormulario()
        {
            nudEdad.Minimum = 14;
            nudEdad.Maximum = 80;
            RestablecerFormulario();
        }

        private void CalcularInscripcion()
        {
            // Requisito 2: validar nombre, teléfono, plan y forma de pago
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Debes ingresar el nombre del cliente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTeléfono.Text))
            {
                MessageBox.Show("Debes ingresar el teléfono del cliente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTeléfono.Focus();
                return;
            }

            bool planSeleccionado = rbBásico.Checked || rbEstándar.Checked || rbPremium.Checked;
            if (!planSeleccionado)
            {
                MessageBox.Show("Debes seleccionar un plan.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool pagoSeleccionado = rbEfectivo.Checked || rbTarjeta.Checked || rbTransferencia.Checked;
            if (!pagoSeleccionado)
            {
                MessageBox.Show("Debes seleccionar una forma de pago.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Cálculo de plan + servicios adicionales
            decimal plan = 0m;
            if (rbBásico.Checked) plan = 1200m;
            else if (rbEstándar.Checked) plan = 1800m;
            else if (rbPremium.Checked) plan = 2500m;

            decimal servicios = ObtenerMontoEntrenador() + ObtenerMontoCasillero() + ObtenerMontoSpinning();
            decimal subtotal = plan + servicios;

            decimal descuento = rbEfectivo.Checked ? subtotal * 0.05m : 0m;
            decimal recargo = rbTarjeta.Checked ? subtotal * 0.03m : 0m;
            decimal total = subtotal - descuento + recargo;

            // Requisito 4: mostrar montos con dos decimales
            MostrarSubtotal(subtotal);
            MostrarDescuento(descuento);
            MostrarRecargo(recargo);
            MostrarTotal(total);

            // Requisito 6: mostrar pnlResumen tras un cálculo válido
            panel2.Visible = true;
        }

        private void RestablecerFormulario()
        {
            // Requisito 7: devolver el formulario a su estado inicial
            txtNombre.Clear();
            txtTeléfono.Clear();
            nudEdad.Value = 14;

            rbBásico.Checked = false;
            rbEstándar.Checked = false;
            rbPremium.Checked = false;

            chkEntrenador.Checked = false;
            chkCasillero.Checked = false;
            chkSpinning.Checked = false;

            rbEfectivo.Checked = false;
            rbTarjeta.Checked = false;
            rbTransferencia.Checked = false;

            grpServicios.Enabled = false;
            panel2.Visible = false;

            lblsubtotal.Text = "RD$ 0.00";
            lblDescuento.Text = "RD$ 0.00";
            lblRecargo.Text = "RD$ 0.00";
            lblTotal.Text = "RD$ 0.00";

            txtNombre.Focus();
        }
    }
}
