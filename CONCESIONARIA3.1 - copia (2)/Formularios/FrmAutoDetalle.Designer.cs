namespace CONCESIONARIA3._1.Formularios
{
    partial class FrmAutoDetalle
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            txtMarca = new TextBox();
            txtModelo = new TextBox();
            panel1 = new Panel();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnCancelar = new Button();
            btnGuardar = new Button();
            cmbTipo = new ComboBox();
            nudPrecio = new NumericUpDown();
            nudAnio = new NumericUpDown();
            txtNumSerie = new TextBox();
            txtColor = new TextBox();
            errorProvider1 = new ErrorProvider(components);
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAnio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // txtMarca
            // 
            txtMarca.BackColor = Color.FromArgb(45, 45, 55);
            txtMarca.BorderStyle = BorderStyle.FixedSingle;
            txtMarca.Font = new Font("Segoe UI", 10F);
            txtMarca.ForeColor = Color.White;
            txtMarca.Location = new Point(46, 43);
            txtMarca.Name = "txtMarca";
            txtMarca.PlaceholderText = "Marca";
            txtMarca.Size = new Size(180, 30);
            txtMarca.TabIndex = 0;
            // 
            // txtModelo
            // 
            txtModelo.BackColor = Color.FromArgb(45, 45, 55);
            txtModelo.BorderStyle = BorderStyle.FixedSingle;
            txtModelo.Font = new Font("Segoe UI", 10F);
            txtModelo.ForeColor = Color.White;
            txtModelo.Location = new Point(46, 92);
            txtModelo.Name = "txtModelo";
            txtModelo.PlaceholderText = "Modelo";
            txtModelo.Size = new Size(180, 30);
            txtModelo.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(28, 28, 36);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnCancelar);
            panel1.Controls.Add(btnGuardar);
            panel1.Controls.Add(cmbTipo);
            panel1.Controls.Add(nudPrecio);
            panel1.Controls.Add(nudAnio);
            panel1.Controls.Add(txtNumSerie);
            panel1.Controls.Add(txtColor);
            panel1.Controls.Add(txtModelo);
            panel1.Controls.Add(txtMarca);
            panel1.Location = new Point(0, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(801, 446);
            panel1.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(196, 154, 60);
            label3.Location = new Point(244, 49);
            label3.Name = "label3";
            label3.Size = new Size(118, 20);
            label3.TabIndex = 11;
            label3.Text = "Tipo de vehiculo";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(196, 154, 60);
            label2.Location = new Point(46, 325);
            label2.Name = "label2";
            label2.Size = new Size(157, 20);
            label2.TabIndex = 10;
            label2.Text = "Monto (Valor) de la unidad";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(196, 154, 60);
            label1.Location = new Point(46, 245);
            label1.Name = "label1";
            label1.Size = new Size(159, 20);
            label1.TabIndex = 9;
            label1.Text = "Escribe el año del vehiculo";
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(192, 57, 43);
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(367, 142);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(110, 38);
            btnCancelar.TabIndex = 8;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(39, 174, 96);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(244, 142);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(110, 38);
            btnGuardar.TabIndex = 7;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // cmbTipo
            // 
            cmbTipo.BackColor = Color.FromArgb(45, 45, 55);
            cmbTipo.FlatStyle = FlatStyle.Flat;
            cmbTipo.Font = new Font("Segoe UI", 10F);
            cmbTipo.ForeColor = Color.White;
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Items.AddRange(new object[] { "Nuevo", "Seminuevo" });
            cmbTipo.Location = new Point(244, 91);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(180, 31);
            cmbTipo.TabIndex = 6;
            // 
            // nudPrecio
            // 
            nudPrecio.BackColor = Color.FromArgb(45, 45, 55);
            nudPrecio.DecimalPlaces = 2;
            nudPrecio.Font = new Font("Segoe UI", 10F);
            nudPrecio.ForeColor = Color.White;
            nudPrecio.Location = new Point(46, 355);
            nudPrecio.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudPrecio.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudPrecio.Name = "nudPrecio";
            nudPrecio.Size = new Size(180, 30);
            nudPrecio.TabIndex = 5;
            nudPrecio.ThousandsSeparator = true;
            nudPrecio.Value = new decimal(new int[] { 100000, 0, 0, 0 });
            // 
            // nudAnio
            // 
            nudAnio.BackColor = Color.FromArgb(45, 45, 55);
            nudAnio.Font = new Font("Segoe UI", 10F);
            nudAnio.ForeColor = Color.White;
            nudAnio.Location = new Point(46, 280);
            nudAnio.Maximum = new decimal(new int[] { 2027, 0, 0, 0 });
            nudAnio.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            nudAnio.Name = "nudAnio";
            nudAnio.Size = new Size(180, 30);
            nudAnio.TabIndex = 4;
            nudAnio.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            // 
            // txtNumSerie
            // 
            txtNumSerie.BackColor = Color.FromArgb(45, 45, 55);
            txtNumSerie.BorderStyle = BorderStyle.FixedSingle;
            txtNumSerie.Font = new Font("Segoe UI", 10F);
            txtNumSerie.ForeColor = Color.White;
            txtNumSerie.Location = new Point(46, 184);
            txtNumSerie.Name = "txtNumSerie";
            txtNumSerie.PlaceholderText = "Numero VIN";
            txtNumSerie.Size = new Size(180, 30);
            txtNumSerie.TabIndex = 3;
            // 
            // txtColor
            // 
            txtColor.BackColor = Color.FromArgb(45, 45, 55);
            txtColor.BorderStyle = BorderStyle.FixedSingle;
            txtColor.Font = new Font("Segoe UI", 10F);
            txtColor.ForeColor = Color.White;
            txtColor.Location = new Point(46, 142);
            txtColor.Name = "txtColor";
            txtColor.PlaceholderText = "Color";
            txtColor.Size = new Size(180, 30);
            txtColor.TabIndex = 2;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // FrmAutoDetalle
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(22, 22, 30);
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "FrmAutoDetalle";
            Text = "Agencia Mendoza — Detalle de Auto";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAnio).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtMarca;
        private TextBox txtModelo;
        private Panel panel1;
        private Button btnCancelar;
        private Button btnGuardar;
        private ComboBox cmbTipo;
        private NumericUpDown nudPrecio;
        private NumericUpDown nudAnio;
        private TextBox txtNumSerie;
        private TextBox txtColor;
        private ErrorProvider errorProvider1;
        private Label label2;
        private Label label1;
        private Label label3;
    }
}