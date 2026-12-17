namespace Proyecto_Control_de_Inventario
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
            if (disposing)
            {
                errorProvider1.Dispose();

                if (components != null)
                {
                    components.Dispose();
                }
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            btnRegistrar = new Button();
            btnAplicar = new Button();
            btnNuevo = new Button();
            btnSalir = new Button();
            label8 = new Label();
            label9 = new Label();
            groupBox1 = new GroupBox();
            rdbSalida = new RadioButton();
            rdbEntrada = new RadioButton();
            txtCódigo = new TextBox();
            txtCosto = new TextBox();
            txtMovimiento = new TextBox();
            txtProducto = new TextBox();
            txtExistencia = new TextBox();
            txtMínimo = new TextBox();
            lblExistencia = new Label();
            lblValor = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(51, 26);
            label1.Name = "label1";
            label1.Size = new Size(822, 46);
            label1.TabIndex = 0;
            label1.Text = "Almacén La Economía - Inventario (frmInventario)";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.AppWorkspace;
            label2.Location = new Point(67, 115);
            label2.Name = "label2";
            label2.Size = new Size(97, 31);
            label2.TabIndex = 1;
            label2.Text = "Código:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.AppWorkspace;
            label3.Location = new Point(83, 189);
            label3.Name = "label3";
            label3.Size = new Size(81, 31);
            label3.TabIndex = 2;
            label3.Text = "Costo:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.AppWorkspace;
            label4.Location = new Point(12, 271);
            label4.Name = "label4";
            label4.Size = new Size(152, 31);
            label4.TabIndex = 3;
            label4.Text = "Movimiento:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.AppWorkspace;
            label5.Location = new Point(476, 115);
            label5.Name = "label5";
            label5.Size = new Size(119, 31);
            label5.TabIndex = 4;
            label5.Text = "Producto:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.AppWorkspace;
            label6.Location = new Point(476, 189);
            label6.Name = "label6";
            label6.Size = new Size(127, 31);
            label6.TabIndex = 5;
            label6.Text = "Existencia:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.AppWorkspace;
            label7.Location = new Point(490, 271);
            label7.Name = "label7";
            label7.Size = new Size(105, 31);
            label7.TabIndex = 6;
            label7.Text = "Mínimo:";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrar.ForeColor = Color.Red;
            btnRegistrar.Location = new Point(29, 584);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(326, 74);
            btnRegistrar.TabIndex = 7;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnAplicar
            // 
            btnAplicar.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAplicar.ForeColor = Color.Red;
            btnAplicar.Location = new Point(366, 584);
            btnAplicar.Name = "btnAplicar";
            btnAplicar.Size = new Size(326, 74);
            btnAplicar.TabIndex = 8;
            btnAplicar.Text = "Aplicar";
            btnAplicar.UseVisualStyleBackColor = true;
            btnAplicar.Click += btnAplicar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNuevo.ForeColor = Color.Red;
            btnNuevo.Location = new Point(715, 584);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(326, 74);
            btnNuevo.TabIndex = 9;
            btnNuevo.Text = "Nuevo producto";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalir.ForeColor = Color.Red;
            btnSalir.Location = new Point(1210, 584);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(150, 74);
            btnSalir.TabIndex = 10;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(65, 356);
            label8.Name = "label8";
            label8.Size = new Size(259, 41);
            label8.TabIndex = 11;
            label8.Text = "Existencia actual:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(29, 443);
            label9.Name = "label9";
            label9.Size = new Size(295, 41);
            label9.TabIndex = 12;
            label9.Text = "Valor de Inventario:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rdbSalida);
            groupBox1.Controls.Add(rdbEntrada);
            groupBox1.Location = new Point(620, 346);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(364, 168);
            groupBox1.TabIndex = 13;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // rdbSalida
            // 
            rdbSalida.AutoSize = true;
            rdbSalida.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdbSalida.ForeColor = SystemColors.AppWorkspace;
            rdbSalida.Location = new Point(29, 110);
            rdbSalida.Name = "rdbSalida";
            rdbSalida.Size = new Size(100, 35);
            rdbSalida.TabIndex = 1;
            rdbSalida.TabStop = true;
            rdbSalida.Text = "Salida";
            rdbSalida.UseVisualStyleBackColor = true;
            rdbSalida.CheckedChanged += rdbSalida_CheckedChanged;
            // 
            // rdbEntrada
            // 
            rdbEntrada.AutoSize = true;
            rdbEntrada.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdbEntrada.ForeColor = SystemColors.AppWorkspace;
            rdbEntrada.Location = new Point(29, 40);
            rdbEntrada.Name = "rdbEntrada";
            rdbEntrada.Size = new Size(117, 35);
            rdbEntrada.TabIndex = 0;
            rdbEntrada.TabStop = true;
            rdbEntrada.Text = "Entrada";
            rdbEntrada.UseVisualStyleBackColor = true;
            rdbEntrada.CheckedChanged += rdbEntrada_CheckedChanged;
            // 
            // txtCódigo
            // 
            txtCódigo.Location = new Point(187, 121);
            txtCódigo.Name = "txtCódigo";
            txtCódigo.Size = new Size(243, 27);
            txtCódigo.TabIndex = 14;
            txtCódigo.TextChanged += txtCódigo_TextChanged;
            // 
            // txtCosto
            // 
            txtCosto.Location = new Point(187, 195);
            txtCosto.Name = "txtCosto";
            txtCosto.Size = new Size(243, 27);
            txtCosto.TabIndex = 15;
            txtCosto.TextChanged += txtCosto_TextChanged;
            // 
            // txtMovimiento
            // 
            txtMovimiento.Location = new Point(187, 275);
            txtMovimiento.Name = "txtMovimiento";
            txtMovimiento.Size = new Size(243, 27);
            txtMovimiento.TabIndex = 16;
            txtMovimiento.TextChanged += txtMovimiento_TextChanged;
            // 
            // txtProducto
            // 
            txtProducto.Location = new Point(630, 121);
            txtProducto.Name = "txtProducto";
            txtProducto.Size = new Size(243, 27);
            txtProducto.TabIndex = 17;
            txtProducto.TextChanged += txtProducto_TextChanged;
            // 
            // txtExistencia
            // 
            txtExistencia.Location = new Point(630, 193);
            txtExistencia.Name = "txtExistencia";
            txtExistencia.Size = new Size(243, 27);
            txtExistencia.TabIndex = 18;
            txtExistencia.TextChanged += txtExistencia_TextChanged;
            // 
            // txtMínimo
            // 
            txtMínimo.Location = new Point(630, 275);
            txtMínimo.Name = "txtMínimo";
            txtMínimo.Size = new Size(243, 27);
            txtMínimo.TabIndex = 19;
            txtMínimo.TextChanged += txtMínimo_TextChanged;
            // 
            // lblExistencia
            // 
            lblExistencia.AutoSize = true;
            lblExistencia.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblExistencia.ForeColor = SystemColors.Highlight;
            lblExistencia.Location = new Point(366, 356);
            lblExistencia.Name = "lblExistencia";
            lblExistencia.Size = new Size(42, 41);
            lblExistencia.TabIndex = 20;
            lblExistencia.Text = "...";
            lblExistencia.Click += lblExistencia_Click;
            // 
            // lblValor
            // 
            lblValor.AutoSize = true;
            lblValor.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblValor.ForeColor = SystemColors.Highlight;
            lblValor.Location = new Point(361, 443);
            lblValor.Name = "lblValor";
            lblValor.Size = new Size(77, 41);
            lblValor.TabIndex = 21;
            lblValor.Text = "RD$";
            lblValor.Click += lblValor_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1554, 833);
            Controls.Add(lblValor);
            Controls.Add(lblExistencia);
            Controls.Add(txtMínimo);
            Controls.Add(txtExistencia);
            Controls.Add(txtProducto);
            Controls.Add(txtMovimiento);
            Controls.Add(txtCosto);
            Controls.Add(txtCódigo);
            Controls.Add(groupBox1);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(btnSalir);
            Controls.Add(btnNuevo);
            Controls.Add(btnAplicar);
            Controls.Add(btnRegistrar);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Button btnRegistrar;
        private Button btnAplicar;
        private Button btnNuevo;
        private Button btnSalir;
        private Label label8;
        private Label label9;
        private GroupBox groupBox1;
        private RadioButton rdbSalida;
        private RadioButton rdbEntrada;
        private TextBox txtCódigo;
        private TextBox txtCosto;
        private TextBox txtMovimiento;
        private TextBox txtProducto;
        private TextBox txtExistencia;
        private TextBox txtMínimo;
        private Label lblExistencia;
        private Label lblValor;
    }
}
