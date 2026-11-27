namespace Calderón_Kenneth_BoletinCalificaciones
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
            groupBox1 = new GroupBox();
            rdbVespertina = new RadioButton();
            rdbMatutina = new RadioButton();
            txtEstudiante = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            btnRegistrar = new Button();
            chkAsistencia = new CheckBox();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            txtP4 = new TextBox();
            txtP3 = new TextBox();
            txtP2 = new TextBox();
            txtP1 = new TextBox();
            cmbAsignatura = new ComboBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            groupBox3 = new GroupBox();
            lstBoletín = new ListBox();
            label11 = new Label();
            groupBox4 = new GroupBox();
            lblSituación = new Label();
            lblReprobada = new Label();
            lblRecuperación = new Label();
            lblAprobadas = new Label();
            lblPromedioGeneral = new Label();
            label12 = new Label();
            btnResumen = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rdbVespertina);
            groupBox1.Controls.Add(rdbMatutina);
            groupBox1.Controls.Add(txtEstudiante);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(26, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(615, 289);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // rdbVespertina
            // 
            rdbVespertina.AutoSize = true;
            rdbVespertina.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdbVespertina.Location = new Point(378, 219);
            rdbVespertina.Name = "rdbVespertina";
            rdbVespertina.Size = new Size(115, 29);
            rdbVespertina.TabIndex = 5;
            rdbVespertina.TabStop = true;
            rdbVespertina.Text = "Vespertina";
            rdbVespertina.UseVisualStyleBackColor = true;
            rdbVespertina.CheckedChanged += rdbVespertina_CheckedChanged;
            // 
            // rdbMatutina
            // 
            rdbMatutina.AutoSize = true;
            rdbMatutina.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdbMatutina.Location = new Point(191, 219);
            rdbMatutina.Name = "rdbMatutina";
            rdbMatutina.Size = new Size(103, 29);
            rdbMatutina.TabIndex = 4;
            rdbMatutina.TabStop = true;
            rdbMatutina.Text = "Matutina";
            rdbMatutina.UseVisualStyleBackColor = true;
            rdbMatutina.CheckedChanged += rdbMatutina_CheckedChanged;
            // 
            // txtEstudiante
            // 
            txtEstudiante.Location = new Point(214, 123);
            txtEstudiante.Name = "txtEstudiante";
            txtEstudiante.Size = new Size(279, 27);
            txtEstudiante.TabIndex = 3;
            txtEstudiante.TextChanged += txtEstudiante_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(42, 219);
            label3.Name = "label3";
            label3.Size = new Size(62, 25);
            label3.TabIndex = 2;
            label3.Text = "Tanda:";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(42, 122);
            label2.Name = "label2";
            label2.Size = new Size(82, 25);
            label2.TabIndex = 1;
            label2.Text = "Nombre:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 37);
            label1.Name = "label1";
            label1.Size = new Size(362, 41);
            label1.TabIndex = 0;
            label1.Text = "Boletin de Calificaciones";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnRegistrar);
            groupBox2.Controls.Add(chkAsistencia);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(txtP4);
            groupBox2.Controls.Add(txtP3);
            groupBox2.Controls.Add(txtP2);
            groupBox2.Controls.Add(txtP1);
            groupBox2.Controls.Add(cmbAsignatura);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Location = new Point(26, 339);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(615, 518);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "groupBox2";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrar.Location = new Point(30, 418);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(526, 59);
            btnRegistrar.TabIndex = 14;
            btnRegistrar.Text = "Registrar Asignatura";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // chkAsistencia
            // 
            chkAsistencia.AutoSize = true;
            chkAsistencia.Location = new Point(42, 355);
            chkAsistencia.Name = "chkAsistencia";
            chkAsistencia.Size = new Size(262, 24);
            chkAsistencia.TabIndex = 13;
            chkAsistencia.Text = "Cumple la asistencia mínima (80%)";
            chkAsistencia.UseVisualStyleBackColor = true;
            chkAsistencia.CheckedChanged += chkAsistencia_CheckedChanged;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(525, 237);
            label10.Name = "label10";
            label10.Size = new Size(25, 20);
            label10.TabIndex = 11;
            label10.Text = "P4";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(367, 237);
            label9.Name = "label9";
            label9.Size = new Size(25, 20);
            label9.TabIndex = 10;
            label9.Text = "P3";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(229, 237);
            label8.Name = "label8";
            label8.Size = new Size(25, 20);
            label8.TabIndex = 9;
            label8.Text = "P2";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(75, 237);
            label7.Name = "label7";
            label7.Size = new Size(25, 20);
            label7.TabIndex = 8;
            label7.Text = "P1";
            // 
            // txtP4
            // 
            txtP4.Location = new Point(485, 281);
            txtP4.Name = "txtP4";
            txtP4.Size = new Size(95, 27);
            txtP4.TabIndex = 7;
            txtP4.TextChanged += txtP4_TextChanged;
            // 
            // txtP3
            // 
            txtP3.Location = new Point(337, 281);
            txtP3.Name = "txtP3";
            txtP3.Size = new Size(95, 27);
            txtP3.TabIndex = 6;
            txtP3.TextChanged += txtP3_TextChanged;
            // 
            // txtP2
            // 
            txtP2.Location = new Point(191, 281);
            txtP2.Name = "txtP2";
            txtP2.Size = new Size(95, 27);
            txtP2.TabIndex = 5;
            txtP2.TextChanged += txtP2_TextChanged;
            // 
            // txtP1
            // 
            txtP1.Location = new Point(42, 281);
            txtP1.Name = "txtP1";
            txtP1.Size = new Size(95, 27);
            txtP1.TabIndex = 4;
            txtP1.TextChanged += txtP1_TextChanged;
            // 
            // cmbAsignatura
            // 
            cmbAsignatura.FormattingEnabled = true;
            cmbAsignatura.Items.AddRange(new object[] { "Matemática", "Lengua Española", "Ciencias Naturales", "Inglés", "Informática" });
            cmbAsignatura.Location = new Point(129, 98);
            cmbAsignatura.Name = "cmbAsignatura";
            cmbAsignatura.Size = new Size(409, 28);
            cmbAsignatura.TabIndex = 3;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(23, 167);
            label6.Name = "label6";
            label6.Size = new Size(249, 20);
            label6.TabIndex = 2;
            label6.Text = "Calificaciones por período (0 a 100):";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(23, 103);
            label5.Name = "label5";
            label5.Size = new Size(83, 20);
            label5.TabIndex = 1;
            label5.Text = "Asignatura:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(23, 35);
            label4.Name = "label4";
            label4.Size = new Size(341, 41);
            label4.TabIndex = 0;
            label4.Text = "Registro de Asignatura";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lstBoletín);
            groupBox3.Controls.Add(label11);
            groupBox3.Location = new Point(685, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(632, 434);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "groupBox3";
            // 
            // lstBoletín
            // 
            lstBoletín.FormattingEnabled = true;
            lstBoletín.Items.AddRange(new object[] { "Matemática", "Lengua Española", "Ciencias Naturales", "Inglés", "Informática" });
            lstBoletín.Location = new Point(47, 106);
            lstBoletín.Name = "lstBoletín";
            lstBoletín.Size = new Size(524, 284);
            lstBoletín.TabIndex = 1;
            lstBoletín.SelectedIndexChanged += lstBoletín_SelectedIndexChanged;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(63, 37);
            label11.Name = "label11";
            label11.Size = new Size(328, 41);
            label11.TabIndex = 0;
            label11.Text = "Boletín del estudiante";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(lblSituación);
            groupBox4.Controls.Add(lblReprobada);
            groupBox4.Controls.Add(lblRecuperación);
            groupBox4.Controls.Add(lblAprobadas);
            groupBox4.Controls.Add(lblPromedioGeneral);
            groupBox4.Controls.Add(label12);
            groupBox4.Location = new Point(685, 473);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(632, 384);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            groupBox4.Text = "groupBox4";
            // 
            // lblSituación
            // 
            lblSituación.AutoSize = true;
            lblSituación.Location = new Point(46, 284);
            lblSituación.Name = "lblSituación";
            lblSituación.Size = new Size(73, 20);
            lblSituación.TabIndex = 5;
            lblSituación.Text = "Situación:";
            lblSituación.Click += lblSituación_Click;
            // 
            // lblReprobada
            // 
            lblReprobada.AutoSize = true;
            lblReprobada.Location = new Point(47, 243);
            lblReprobada.Name = "lblReprobada";
            lblReprobada.Size = new Size(86, 20);
            lblReprobada.TabIndex = 4;
            lblReprobada.Text = "Reprobada:";
            lblReprobada.Click += lblReprobada_Click;
            // 
            // lblRecuperación
            // 
            lblRecuperación.AutoSize = true;
            lblRecuperación.Location = new Point(47, 199);
            lblRecuperación.Name = "lblRecuperación";
            lblRecuperación.Size = new Size(122, 20);
            lblRecuperación.TabIndex = 3;
            lblRecuperación.Text = "En Recuperación:";
            lblRecuperación.Click += label15_Click;
            // 
            // lblAprobadas
            // 
            lblAprobadas.AutoSize = true;
            lblAprobadas.Location = new Point(46, 150);
            lblAprobadas.Name = "lblAprobadas";
            lblAprobadas.Size = new Size(85, 20);
            lblAprobadas.TabIndex = 2;
            lblAprobadas.Text = "Aprobadas:";
            lblAprobadas.Click += lblAprobadas_Click;
            // 
            // lblPromedioGeneral
            // 
            lblPromedioGeneral.AutoSize = true;
            lblPromedioGeneral.Location = new Point(46, 103);
            lblPromedioGeneral.Name = "lblPromedioGeneral";
            lblPromedioGeneral.Size = new Size(132, 20);
            lblPromedioGeneral.TabIndex = 1;
            lblPromedioGeneral.Text = "Promedio General:";
            lblPromedioGeneral.Click += lblPromedioGeneral_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(37, 39);
            label12.Name = "label12";
            label12.Size = new Size(145, 41);
            label12.TabIndex = 0;
            label12.Text = "Resumen";
            // 
            // btnResumen
            // 
            btnResumen.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnResumen.ForeColor = SystemColors.ControlDarkDark;
            btnResumen.Location = new Point(101, 901);
            btnResumen.Name = "btnResumen";
            btnResumen.Size = new Size(319, 109);
            btnResumen.TabIndex = 4;
            btnResumen.Text = "Mostrar Resumen";
            btnResumen.UseVisualStyleBackColor = true;
            btnResumen.Click += btnResumen_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.ForeColor = SystemColors.ControlDarkDark;
            btnLimpiar.Location = new Point(499, 901);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(319, 109);
            btnLimpiar.TabIndex = 5;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalir.ForeColor = SystemColors.ControlDarkDark;
            btnSalir.Location = new Point(902, 901);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(319, 109);
            btnSalir.TabIndex = 6;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1633, 1055);
            Controls.Add(btnSalir);
            Controls.Add(btnLimpiar);
            Controls.Add(btnResumen);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private RadioButton rdbVespertina;
        private RadioButton rdbMatutina;
        private TextBox txtEstudiante;
        private Label label3;
        private Label label2;
        private GroupBox groupBox2;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label7;
        private TextBox txtP4;
        private TextBox txtP3;
        private TextBox txtP2;
        private TextBox txtP1;
        private ComboBox cmbAsignatura;
        private CheckBox chkAsistencia;
        private Label label10;
        private Label label9;
        private Label label8;
        private Button btnRegistrar;
        private GroupBox groupBox3;
        private ListBox lstBoletín;
        private Label label11;
        private GroupBox groupBox4;
        private Label label12;
        private Label lblSituación;
        private Label lblReprobada;
        private Label lblRecuperación;
        private Label lblAprobadas;
        private Label lblPromedioGeneral;
        private Button btnResumen;
        private Button btnLimpiar;
        private Button btnSalir;
    }
}
