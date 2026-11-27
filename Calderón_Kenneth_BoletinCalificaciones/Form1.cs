namespace Calderón_Kenneth_BoletinCalificaciones
{
    public partial class Form1 : Form
    {
        // CONSTANTES OBLIGATORIAS 
        private const double NOTA_APROBACION = 70.0;
        private const double NOTA_RECUPERACION = 60.0;
        private const int CANTIDAD_PERIODOS = 4;

        // VARIABLES A NIVEL DE FORMULARIO
        private string tandaSeleccionada = "";
        private bool cumpleAsistencia = true;
        private double sumaPromedios = 0;
        private int totalAsignaturas = 0;
        private int contAprobadas = 0;
        private int contRecuperacion = 0;
        private int contReprobadas = 0;

        public Form1()
        {
            InitializeComponent();
        }

        // Carga inicial de las 5 asignaturas en el ComboBox al abrir el formulario
        private void Form1_Load(object sender, EventArgs e)
        {
            cmbAsignatura.Items.Add("Matemática");
            cmbAsignatura.Items.Add("Lengua Española");
            cmbAsignatura.Items.Add("Ciencias Naturales");
            cmbAsignatura.Items.Add("Inglés");
            cmbAsignatura.Items.Add("Informática");
            chkAsistencia.Checked = true;
        }

        // REGLA 1: Promedio = suma de las 4 calificaciones / 4
        private double CalcularPromedioAsignatura(double p1, double p2, double p3, double p4)
        {
            return (p1 + p2 + p3 + p4) / CANTIDAD_PERIODOS;
        }

        // REGLAS 2 y 3: Determinar situación de la asignatura y actualizar contadores
        private string DeterminarSituacionAsignatura(double promedio, bool asistenciaMinima)
        {
            // Regla 3: Sin asistencia mínima (80%): Reprobada por asistencia, sin importar el promedio
            if (!asistenciaMinima)
            {
                contReprobadas++;
                return "Reprobada por asistencia";
            }

            // Regla 2: 70 o más: Aprobada; de 60 a 69.99: En recuperación; menos de 60: Reprobada
            if (promedio >= NOTA_APROBACION)
            {
                contAprobadas++;
                return "Aprobada";
            }
            else if (promedio >= NOTA_RECUPERACION)
            {
                contRecuperacion++;
                return "En recuperación";
            }
            else
            {
                contReprobadas++;
                return "Reprobada";
            }
        }

        // REGLA 4: Promedio general = promedio de los promedios registrados
        private double CalcularPromedioGeneral()
        {
            return totalAsignaturas == 0 ? 0 : sumaPromedios / totalAsignaturas;
        }

        // REGLA 5: Situación general del estudiante
        private string DeterminarSituacionGeneral()
        {
            if (contReprobadas > 0)
            {
                return "Reprobada";
            }
            else if (contRecuperacion > 0)
            {
                return "Recuperación";
            }
            else
            {
                return "Aprobada";
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {
        }

        private void ActualizarRecuperacion(int cantidad)
        {
            lblRecuperación.Text = cantidad.ToString();
        }

        private void txtEstudiante_TextChanged(object sender, EventArgs e)
        {
            // Evento al perder el foco del nombre del estudiante
            txtEstudiante_Leave(sender, EventArgs.Empty);
        }

        private void txtEstudiante_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEstudiante.Text))
            {
                MessageBox.Show("Debe ingresar el nombre del estudiante.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void rdbMatutina_CheckedChanged(object sender, EventArgs e)
        {
            // Evento al seleccionar la tanda Matutina
            if (rdbMatutina.Checked)
            {
                tandaSeleccionada = "Matutina";
            }
        }

        private void rdbVespertina_CheckedChanged(object sender, EventArgs e)
        {
            // Evento al seleccionar la tanda Vespertina
            if (rdbVespertina.Checked)
            {
                tandaSeleccionada = "Vespertina";
            }
        }
        // Evento al cambiar la asignatura seleccionada en el ComboBox
        private void cmbAsignatura_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAsignatura.SelectedIndex != -1)
            {
                txtP1.Clear();
                txtP2.Clear();
                txtP3.Clear();
                txtP4.Clear();
                chkAsistencia.Checked = true;
                txtP1.Focus();
            }
        }

        private void txtP1_TextChanged(object sender, EventArgs e)
        {
            // Evento al salir del campo Período 1
            if (!string.IsNullOrWhiteSpace(txtP1.Text))
            {
                if (!double.TryParse(txtP1.Text, out double nota) || nota < 0 || nota > 100)
                {
                    MessageBox.Show("La calificación de P1 debe ser un número entre 0 y 100.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtP1.Focus();
                }
            }
        }

        private void txtP2_TextChanged(object sender, EventArgs e)
        {
            // Evento al salir del campo Período 2
            if (!string.IsNullOrWhiteSpace(txtP2.Text))
            {
                if (!double.TryParse(txtP2.Text, out double nota) || nota < 0 || nota > 100)
                {
                    MessageBox.Show("La calificación de P2 debe ser un número entre 0 y 100.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtP2.Focus();
                }
            }
        }

        private void txtP3_TextChanged(object sender, EventArgs e)
        {
            // Evento al salir del campo Período 3
            if (!string.IsNullOrWhiteSpace(txtP3.Text))
            {
                if (!double.TryParse(txtP3.Text, out double nota) || nota < 0 || nota > 100)
                {
                    MessageBox.Show("La calificación de P3 debe ser un número entre 0 y 100.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtP3.Focus();
                }
            }
        }

        private void txtP4_TextChanged(object sender, EventArgs e)
        {
            // Evento al salir del campo Período 4
            if (!string.IsNullOrWhiteSpace(txtP4.Text))
            {
                if (!double.TryParse(txtP4.Text, out double nota) || nota < 0 || nota > 100)
                {
                    MessageBox.Show("La calificación de P4 debe ser un número entre 0 y 100.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtP4.Focus();
                }
            }
        }

        private void chkAsistencia_CheckedChanged(object sender, EventArgs e)
        {
            // Evento al marcar o desmarcar la casilla de asistencia mínima
            cumpleAsistencia = chkAsistencia.Checked;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // Evento Click del botón Registrar asignatura
            // 1. Validar nombre del estudiante
            if (string.IsNullOrWhiteSpace(txtEstudiante.Text))
            {
                MessageBox.Show("Ingrese el nombre del estudiante.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEstudiante.Focus();
                return;
            }

            // 2. Validar tanda seleccionada
            if (!rdbMatutina.Checked && !rdbVespertina.Checked)
            {
                MessageBox.Show("Seleccione la tanda (Matutina o Vespertina).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Validar asignatura seleccionada
            if (cmbAsignatura.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione una asignatura.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbAsignatura.Focus();
                return;
            }

            // 4. Validar las 4 calificaciones con double.TryParse entre 0 y 100
            if (!double.TryParse(txtP1.Text, out double p1) || p1 < 0 || p1 > 100 ||
                !double.TryParse(txtP2.Text, out double p2) || p2 < 0 || p2 > 100 ||
                !double.TryParse(txtP3.Text, out double p3) || p3 < 0 || p3 > 100 ||
                !double.TryParse(txtP4.Text, out double p4) || p4 < 0 || p4 > 100)
            {
                MessageBox.Show("Todas las calificaciones deben ser números válidos entre 0 y 100.", "Error en notas", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 5. Ejecutar cálculo usando las reglas del PDF
            string asignatura = cmbAsignatura.SelectedItem.ToString();
            double promedioAsignatura = CalcularPromedioAsignatura(p1, p2, p3, p4);
            string situacionAsignatura = DeterminarSituacionAsignatura(promedioAsignatura, chkAsistencia.Checked);

            

            // 6. Agregar al ListBox y actualizar acumuladores/contadores
            lstBoletín.Items.Add($"{asignatura} · {promedioAsignatura:F2} · {situacionAsignatura}");
            sumaPromedios += promedioAsignatura;
            totalAsignaturas++;

            // Limpiar campos de notas para la siguiente asignatura
            txtP1.Clear();
            txtP2.Clear();
            txtP3.Clear();
            txtP4.Clear();
            cmbAsignatura.SelectedIndex = -1;
            chkAsistencia.Checked = true;
        }

        private void lstBoletín_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Evento al hacer doble clic sobre una asignatura registrada en el ListBox
            if (lstBoletín.SelectedItem != null)
            {
                MessageBox.Show("Detalle del registro:\n" + lstBoletín.SelectedItem.ToString(), "Boletín", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void lblPromedioGeneral_Click(object sender, EventArgs e)
        {
        }

        private void ActualizarPromedioGeneral(double promedioGeneral)
        {
            lblPromedioGeneral.Text = promedioGeneral.ToString("F2");
        }

        private void lblAprobadas_Click(object sender, EventArgs e)
        {
        }

        private void ActualizarAprobadas(int cantidad)
        {
            lblAprobadas.Text = cantidad.ToString();
        }

        private void lblReprobada_Click(object sender, EventArgs e)
        {
        }

        private void ActualizarReprobadas(int cantidad)
        {
            lblReprobada.Text = cantidad.ToString();
        }

        private void lblSituación_Click(object sender, EventArgs e)
        {
        }

        private void ActualizarSituacion(string mensajeSituacion)
        {
            lblSituación.Text = mensajeSituacion;
        }

        private void btnResumen_Click(object sender, EventArgs e)
        {
            // Evento Click del botón Mostrar resumen
            if (totalAsignaturas == 0)
            {
                MessageBox.Show("No hay asignaturas registradas para generar un resumen.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            double promedioGeneral = CalcularPromedioGeneral();
            string situacionGeneral = DeterminarSituacionGeneral();

            lblPromedioGeneral.Text = promedioGeneral.ToString("F2");
            lblAprobadas.Text = contAprobadas.ToString();
            lblRecuperación.Text = contRecuperacion.ToString();
            lblReprobada.Text = contReprobadas.ToString();
            lblSituación.Text = situacionGeneral;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Evento Click del botón Limpiar
            txtEstudiante.Clear();
            rdbMatutina.Checked = false;
            rdbVespertina.Checked = false;
            cmbAsignatura.SelectedIndex = -1;
            txtP1.Clear();
            txtP2.Clear();
            txtP3.Clear();
            txtP4.Clear();
            chkAsistencia.Checked = true;
            lstBoletín.Items.Clear();

            lblPromedioGeneral.Text = "0.00";
            lblAprobadas.Text = "0";
            lblRecuperación.Text = "0";
            lblReprobada.Text = "0";
            lblSituación.Text = "";

            // Reiniciar variables de formulario
            sumaPromedios = 0;
            totalAsignaturas = 0;
            contAprobadas = 0;
            contRecuperacion = 0;
            contReprobadas = 0;
            txtEstudiante.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            // Evento Click del botón Salir
            Application.Exit();
        }
    }
}
