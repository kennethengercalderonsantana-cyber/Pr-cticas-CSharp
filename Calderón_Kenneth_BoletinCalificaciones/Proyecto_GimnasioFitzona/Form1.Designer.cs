namespace Proyecto_GimnasioFitzona
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label2 = new Label();
            label1 = new Label();
            grpCliente = new GroupBox();
            nudEdad = new NumericUpDown();
            txtTeléfono = new TextBox();
            label4 = new Label();
            txtNombre = new TextBox();
            label5 = new Label();
            label3 = new Label();
            grpPlan = new GroupBox();
            rbPremium = new RadioButton();
            rbEstándar = new RadioButton();
            rbBásico = new RadioButton();
            grpServicios = new GroupBox();
            chkSpinning = new CheckBox();
            chkCasillero = new CheckBox();
            chkEntrenador = new CheckBox();
            grpPago = new GroupBox();
            rbTransferencia = new RadioButton();
            rbTarjeta = new RadioButton();
            rbEfectivo = new RadioButton();
            panel2 = new Panel();
            lblTotal = new Label();
            lblRecargo = new Label();
            lblDescuento = new Label();
            lblsubtotal = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            btnCalcular = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            panel1.SuspendLayout();
            grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudEdad).BeginInit();
            grpPlan.SuspendLayout();
            grpServicios.SuspendLayout();
            grpPago.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Red;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.ForeColor = Color.White;
            panel1.Location = new Point(31, 42);
            panel1.Name = "panel1";
            panel1.Size = new Size(1312, 142);
            panel1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(459, 84);
            label2.Name = "label2";
            label2.Size = new Size(471, 38);
            label2.TabIndex = 1;
            label2.Text = "Formulario de Inscripción Mensual";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Gold;
            label1.Location = new Point(459, 15);
            label1.Name = "label1";
            label1.Size = new Size(451, 60);
            label1.TabIndex = 0;
            label1.Text = "GIMNASIO FITZONA";
            label1.Click += label1_Click;
            // 
            // grpCliente
            // 
            grpCliente.Controls.Add(nudEdad);
            grpCliente.Controls.Add(txtTeléfono);
            grpCliente.Controls.Add(label4);
            grpCliente.Controls.Add(txtNombre);
            grpCliente.Controls.Add(label5);
            grpCliente.Controls.Add(label3);
            grpCliente.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpCliente.ForeColor = Color.DodgerBlue;
            grpCliente.Location = new Point(31, 217);
            grpCliente.Name = "grpCliente";
            grpCliente.Size = new Size(1312, 243);
            grpCliente.TabIndex = 1;
            grpCliente.TabStop = false;
            grpCliente.Text = "Datos del Cliente";
            // 
            // nudEdad
            // 
            nudEdad.Location = new Point(903, 82);
            nudEdad.Name = "nudEdad";
            nudEdad.Size = new Size(290, 43);
            nudEdad.TabIndex = 2;
            nudEdad.TextAlign = HorizontalAlignment.Center;
            nudEdad.ValueChanged += nudEdad_ValueChanged;
            // 
            // txtTeléfono
            // 
            txtTeléfono.Location = new Point(262, 171);
            txtTeléfono.Name = "txtTeléfono";
            txtTeléfono.Size = new Size(333, 43);
            txtTeléfono.TabIndex = 3;
            txtTeléfono.TextChanged += txtTeléfono_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlDarkDark;
            label4.Location = new Point(110, 179);
            label4.Name = "label4";
            label4.Size = new Size(113, 31);
            label4.TabIndex = 2;
            label4.Text = "Teléfono:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(262, 82);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(333, 43);
            txtNombre.TabIndex = 2;
            txtNombre.TextChanged += txtNombre_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ControlDarkDark;
            label5.Location = new Point(782, 89);
            label5.Name = "label5";
            label5.Size = new Size(72, 31);
            label5.TabIndex = 3;
            label5.Text = "Edad:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlDarkDark;
            label3.Location = new Point(115, 89);
            label3.Name = "label3";
            label3.Size = new Size(108, 31);
            label3.TabIndex = 0;
            label3.Text = "Nombre:";
            label3.Click += label3_Click;
            // 
            // grpPlan
            // 
            grpPlan.Controls.Add(rbPremium);
            grpPlan.Controls.Add(rbEstándar);
            grpPlan.Controls.Add(rbBásico);
            grpPlan.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpPlan.ForeColor = Color.RoyalBlue;
            grpPlan.Location = new Point(31, 521);
            grpPlan.Name = "grpPlan";
            grpPlan.Size = new Size(419, 238);
            grpPlan.TabIndex = 2;
            grpPlan.TabStop = false;
            grpPlan.Text = "Plan";
            // 
            // rbPremium
            // 
            rbPremium.AutoSize = true;
            rbPremium.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbPremium.ForeColor = SystemColors.ControlDarkDark;
            rbPremium.Location = new Point(96, 178);
            rbPremium.Name = "rbPremium";
            rbPremium.Size = new Size(133, 35);
            rbPremium.TabIndex = 2;
            rbPremium.TabStop = true;
            rbPremium.Text = "Premium";
            rbPremium.UseVisualStyleBackColor = true;
            rbPremium.CheckedChanged += rbPremium_CheckedChanged;
            // 
            // rbEstándar
            // 
            rbEstándar.AutoSize = true;
            rbEstándar.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbEstándar.ForeColor = SystemColors.ControlDarkDark;
            rbEstándar.Location = new Point(96, 125);
            rbEstándar.Name = "rbEstándar";
            rbEstándar.Size = new Size(127, 35);
            rbEstándar.TabIndex = 1;
            rbEstándar.TabStop = true;
            rbEstándar.Text = "Estándar";
            rbEstándar.UseVisualStyleBackColor = true;
            rbEstándar.CheckedChanged += rbEstándar_CheckedChanged;
            // 
            // rbBásico
            // 
            rbBásico.AutoSize = true;
            rbBásico.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbBásico.ForeColor = SystemColors.ControlDarkDark;
            rbBásico.Location = new Point(96, 68);
            rbBásico.Name = "rbBásico";
            rbBásico.Size = new Size(104, 35);
            rbBásico.TabIndex = 0;
            rbBásico.TabStop = true;
            rbBásico.Text = "Básico";
            rbBásico.UseVisualStyleBackColor = true;
            rbBásico.CheckedChanged += rbBásico_CheckedChanged;
            // 
            // grpServicios
            // 
            grpServicios.Controls.Add(chkSpinning);
            grpServicios.Controls.Add(chkCasillero);
            grpServicios.Controls.Add(chkEntrenador);
            grpServicios.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpServicios.ForeColor = Color.Gold;
            grpServicios.Location = new Point(490, 521);
            grpServicios.Name = "grpServicios";
            grpServicios.Size = new Size(414, 238);
            grpServicios.TabIndex = 3;
            grpServicios.TabStop = false;
            grpServicios.Text = "Servicios";
            // 
            // chkSpinning
            // 
            chkSpinning.AutoSize = true;
            chkSpinning.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chkSpinning.ForeColor = SystemColors.ControlDarkDark;
            chkSpinning.Location = new Point(70, 179);
            chkSpinning.Name = "chkSpinning";
            chkSpinning.Size = new Size(236, 35);
            chkSpinning.TabIndex = 2;
            chkSpinning.Text = "Clases de Spinning";
            chkSpinning.UseVisualStyleBackColor = true;
            chkSpinning.CheckedChanged += chkSpinning_CheckedChanged;
            // 
            // chkCasillero
            // 
            chkCasillero.AutoSize = true;
            chkCasillero.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chkCasillero.ForeColor = SystemColors.ControlDarkDark;
            chkCasillero.Location = new Point(70, 125);
            chkCasillero.Name = "chkCasillero";
            chkCasillero.Size = new Size(128, 35);
            chkCasillero.TabIndex = 1;
            chkCasillero.Text = "Casillero";
            chkCasillero.UseVisualStyleBackColor = true;
            chkCasillero.CheckedChanged += chkCasillero_CheckedChanged;
            // 
            // chkEntrenador
            // 
            chkEntrenador.AutoSize = true;
            chkEntrenador.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chkEntrenador.ForeColor = SystemColors.ControlDarkDark;
            chkEntrenador.Location = new Point(70, 68);
            chkEntrenador.Name = "chkEntrenador";
            chkEntrenador.Size = new Size(252, 35);
            chkEntrenador.TabIndex = 0;
            chkEntrenador.Text = "Entrenador Personal";
            chkEntrenador.UseVisualStyleBackColor = true;
            chkEntrenador.CheckedChanged += chkEntrenador_CheckedChanged;
            // 
            // grpPago
            // 
            grpPago.Controls.Add(rbTransferencia);
            grpPago.Controls.Add(rbTarjeta);
            grpPago.Controls.Add(rbEfectivo);
            grpPago.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpPago.ForeColor = Color.LimeGreen;
            grpPago.Location = new Point(946, 521);
            grpPago.Name = "grpPago";
            grpPago.Size = new Size(414, 238);
            grpPago.TabIndex = 3;
            grpPago.TabStop = false;
            grpPago.Text = "Forma de Pago";
            // 
            // rbTransferencia
            // 
            rbTransferencia.AutoSize = true;
            rbTransferencia.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbTransferencia.ForeColor = SystemColors.ControlDarkDark;
            rbTransferencia.Location = new Point(101, 179);
            rbTransferencia.Name = "rbTransferencia";
            rbTransferencia.Size = new Size(177, 35);
            rbTransferencia.TabIndex = 2;
            rbTransferencia.TabStop = true;
            rbTransferencia.Text = "Transferencia";
            rbTransferencia.UseVisualStyleBackColor = true;
            rbTransferencia.CheckedChanged += rbTransferencia_CheckedChanged;
            // 
            // rbTarjeta
            // 
            rbTarjeta.AutoSize = true;
            rbTarjeta.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbTarjeta.ForeColor = SystemColors.ControlDarkDark;
            rbTarjeta.Location = new Point(101, 125);
            rbTarjeta.Name = "rbTarjeta";
            rbTarjeta.Size = new Size(107, 35);
            rbTarjeta.TabIndex = 1;
            rbTarjeta.TabStop = true;
            rbTarjeta.Text = "Tarjeta";
            rbTarjeta.UseVisualStyleBackColor = true;
            rbTarjeta.CheckedChanged += rbTarjeta_CheckedChanged;
            // 
            // rbEfectivo
            // 
            rbEfectivo.AutoSize = true;
            rbEfectivo.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbEfectivo.ForeColor = SystemColors.ControlDarkDark;
            rbEfectivo.Location = new Point(101, 68);
            rbEfectivo.Name = "rbEfectivo";
            rbEfectivo.Size = new Size(121, 35);
            rbEfectivo.TabIndex = 0;
            rbEfectivo.TabStop = true;
            rbEfectivo.Text = "Efectivo";
            rbEfectivo.UseVisualStyleBackColor = true;
            rbEfectivo.CheckedChanged += rbEfectivo_CheckedChanged;
            // 
            // panel2
            // 
            panel2.Controls.Add(lblTotal);
            panel2.Controls.Add(lblRecargo);
            panel2.Controls.Add(lblDescuento);
            panel2.Controls.Add(lblsubtotal);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label6);
            panel2.Location = new Point(31, 789);
            panel2.Name = "panel2";
            panel2.Size = new Size(1329, 148);
            panel2.TabIndex = 4;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(930, 96);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(56, 31);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "RD$";
            lblTotal.Click += lblTotal_Click;
            // 
            // lblRecargo
            // 
            lblRecargo.AutoSize = true;
            lblRecargo.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRecargo.Location = new Point(930, 26);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new Size(56, 31);
            lblRecargo.TabIndex = 6;
            lblRecargo.Text = "RD$";
            lblRecargo.Click += lblRecargo_Click;
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = true;
            lblDescuento.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescuento.Location = new Point(212, 96);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(56, 31);
            lblDescuento.TabIndex = 5;
            lblDescuento.Text = "RD$";
            lblDescuento.Click += lblDescuento_Click;
            // 
            // lblsubtotal
            // 
            lblsubtotal.AutoSize = true;
            lblsubtotal.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblsubtotal.Location = new Point(212, 26);
            lblsubtotal.Name = "lblsubtotal";
            lblsubtotal.Size = new Size(56, 31);
            lblsubtotal.TabIndex = 4;
            lblsubtotal.Text = "RD$";
            lblsubtotal.Click += lblSubtotal_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.ControlDark;
            label9.Location = new Point(730, 96);
            label9.Name = "label9";
            label9.Size = new Size(158, 31);
            label9.TabIndex = 3;
            label9.Text = "Total a Pagar:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ControlDark;
            label8.Location = new Point(782, 26);
            label8.Name = "label8";
            label8.Size = new Size(106, 31);
            label8.TabIndex = 2;
            label8.Text = "Recargo:";
            label8.Click += label8_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ControlDark;
            label7.Location = new Point(44, 96);
            label7.Name = "label7";
            label7.Size = new Size(133, 31);
            label7.TabIndex = 1;
            label7.Text = "Descuento:";
            label7.Click += label7_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ControlDark;
            label6.Location = new Point(65, 26);
            label6.Name = "label6";
            label6.Size = new Size(112, 31);
            label6.TabIndex = 0;
            label6.Text = "Subtotal:";
            label6.Click += label6_Click;
            // 
            // btnCalcular
            // 
            btnCalcular.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCalcular.ForeColor = Color.DarkOrange;
            btnCalcular.Location = new Point(1419, 471);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(180, 80);
            btnCalcular.TabIndex = 5;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.ForeColor = Color.DarkOrange;
            btnLimpiar.Location = new Point(1419, 620);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(180, 80);
            btnLimpiar.TabIndex = 6;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalir.ForeColor = Color.DarkOrange;
            btnSalir.Location = new Point(1419, 777);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(180, 80);
            btnSalir.TabIndex = 7;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1636, 1055);
            Controls.Add(btnSalir);
            Controls.Add(btnLimpiar);
            Controls.Add(btnCalcular);
            Controls.Add(panel2);
            Controls.Add(grpPlan);
            Controls.Add(grpServicios);
            Controls.Add(grpPago);
            Controls.Add(grpCliente);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            grpCliente.ResumeLayout(false);
            grpCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudEdad).EndInit();
            grpPlan.ResumeLayout(false);
            grpPlan.PerformLayout();
            grpServicios.ResumeLayout(false);
            grpServicios.PerformLayout();
            grpPago.ResumeLayout(false);
            grpPago.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private GroupBox grpCliente;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtTeléfono;
        private TextBox txtNombre;
        private NumericUpDown nudEdad;
        private GroupBox grpPlan;
        private GroupBox grpServicios;
        private GroupBox grpPago;
        private RadioButton rbPremium;
        private RadioButton rbEstándar;
        private RadioButton rbBásico;
        private RadioButton rbTransferencia;
        private RadioButton rbTarjeta;
        private RadioButton rbEfectivo;
        private CheckBox chkSpinning;
        private CheckBox chkCasillero;
        private CheckBox chkEntrenador;
        private Panel panel2;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label lblsubtotal;
        private Label lblTotal;
        private Label lblRecargo;
        private Label lblDescuento;
        private Button btnCalcular;
        private Button btnLimpiar;
        private Button btnSalir;
    }
}
