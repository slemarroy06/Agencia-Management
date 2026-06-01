namespace CONCESIONARIA3._1.Formularios
{
    partial class FormAgregarCliente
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
            txtIdCliente = new TextBox();
            txtNombre = new TextBox();
            txtApPaterno = new TextBox();
            txtApMaterno = new TextBox();
            txtIne = new TextBox();
            txtCorreo = new TextBox();
            txtTelefono = new TextBox();
            cmbTipoTelefono = new ComboBox();
            lstTelefonosVisual = new ListBox();
            btnAgregarTel = new Button();
            btnGuardar = new Button();
            btnCancelar = new Button();
            errorProvider1 = new ErrorProvider(components);
            dgvClientes = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();
            // 
            // txtIdCliente
            // 
            txtIdCliente.BackColor = Color.FromArgb(45, 45, 55);
            txtIdCliente.BorderStyle = BorderStyle.FixedSingle;
            txtIdCliente.Font = new Font("Segoe UI", 10F);
            txtIdCliente.ForeColor = Color.White;
            txtIdCliente.Location = new Point(26, 57);
            txtIdCliente.Name = "txtIdCliente";
            txtIdCliente.PlaceholderText = "Subir ID de cliente (8 caracteres)";
            txtIdCliente.Size = new Size(224, 30);
            txtIdCliente.TabIndex = 0;
            // 
            // txtNombre
            // 
            txtNombre.BackColor = Color.FromArgb(45, 45, 55);
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.Font = new Font("Segoe UI", 10F);
            txtNombre.ForeColor = Color.White;
            txtNombre.Location = new Point(26, 104);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "Nombre(s):";
            txtNombre.Size = new Size(224, 30);
            txtNombre.TabIndex = 1;
            // 
            // txtApPaterno
            // 
            txtApPaterno.BackColor = Color.FromArgb(45, 45, 55);
            txtApPaterno.BorderStyle = BorderStyle.FixedSingle;
            txtApPaterno.Font = new Font("Segoe UI", 10F);
            txtApPaterno.ForeColor = Color.White;
            txtApPaterno.Location = new Point(26, 150);
            txtApPaterno.Name = "txtApPaterno";
            txtApPaterno.PlaceholderText = "Apellido Paterno";
            txtApPaterno.Size = new Size(224, 30);
            txtApPaterno.TabIndex = 2;
            // 
            // txtApMaterno
            // 
            txtApMaterno.BackColor = Color.FromArgb(45, 45, 55);
            txtApMaterno.BorderStyle = BorderStyle.FixedSingle;
            txtApMaterno.Font = new Font("Segoe UI", 10F);
            txtApMaterno.ForeColor = Color.White;
            txtApMaterno.Location = new Point(26, 200);
            txtApMaterno.Name = "txtApMaterno";
            txtApMaterno.PlaceholderText = "Apellido Materno";
            txtApMaterno.Size = new Size(224, 30);
            txtApMaterno.TabIndex = 3;
            // 
            // txtIne
            // 
            txtIne.BackColor = Color.FromArgb(45, 45, 55);
            txtIne.BorderStyle = BorderStyle.FixedSingle;
            txtIne.Font = new Font("Segoe UI", 10F);
            txtIne.ForeColor = Color.White;
            txtIne.Location = new Point(26, 244);
            txtIne.Name = "txtIne";
            txtIne.PlaceholderText = "Identificación oficial (18 caracteres)";
            txtIne.Size = new Size(224, 30);
            txtIne.TabIndex = 4;
            // 
            // txtCorreo
            // 
            txtCorreo.BackColor = Color.FromArgb(45, 45, 55);
            txtCorreo.BorderStyle = BorderStyle.FixedSingle;
            txtCorreo.Font = new Font("Segoe UI", 10F);
            txtCorreo.ForeColor = Color.White;
            txtCorreo.Location = new Point(26, 294);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.PlaceholderText = "Correo:(hola@gmail.com)";
            txtCorreo.Size = new Size(224, 30);
            txtCorreo.TabIndex = 5;
            // 
            // txtTelefono
            // 
            txtTelefono.BackColor = Color.FromArgb(45, 45, 55);
            txtTelefono.BorderStyle = BorderStyle.FixedSingle;
            txtTelefono.Font = new Font("Segoe UI", 10F);
            txtTelefono.ForeColor = Color.White;
            txtTelefono.Location = new Point(278, 57);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.PlaceholderText = "Teléfono";
            txtTelefono.Size = new Size(180, 30);
            txtTelefono.TabIndex = 6;
            // 
            // cmbTipoTelefono
            // 
            cmbTipoTelefono.BackColor = Color.FromArgb(45, 45, 55);
            cmbTipoTelefono.FlatStyle = FlatStyle.Flat;
            cmbTipoTelefono.Font = new Font("Segoe UI", 10F);
            cmbTipoTelefono.ForeColor = Color.White;
            cmbTipoTelefono.FormattingEnabled = true;
            cmbTipoTelefono.Items.AddRange(new object[] { "Personal", "Casa", "Oficina", "Movil" });
            cmbTipoTelefono.Location = new Point(278, 103);
            cmbTipoTelefono.Name = "cmbTipoTelefono";
            cmbTipoTelefono.Size = new Size(180, 31);
            cmbTipoTelefono.TabIndex = 7;
            // 
            // lstTelefonosVisual
            // 
            lstTelefonosVisual.BackColor = Color.FromArgb(45, 45, 55);
            lstTelefonosVisual.BorderStyle = BorderStyle.FixedSingle;
            lstTelefonosVisual.Font = new Font("Segoe UI", 10F);
            lstTelefonosVisual.ForeColor = Color.White;
            lstTelefonosVisual.FormattingEnabled = true;
            lstTelefonosVisual.Location = new Point(478, 57);
            lstTelefonosVisual.Name = "lstTelefonosVisual";
            lstTelefonosVisual.Size = new Size(186, 124);
            lstTelefonosVisual.TabIndex = 8;
            // 
            // btnAgregarTel
            // 
            btnAgregarTel.BackColor = Color.FromArgb(41, 53, 75);
            btnAgregarTel.FlatAppearance.BorderColor = Color.FromArgb(196, 154, 60);
            btnAgregarTel.FlatAppearance.BorderSize = 1;
            btnAgregarTel.FlatStyle = FlatStyle.Flat;
            btnAgregarTel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAgregarTel.ForeColor = Color.White;
            btnAgregarTel.Location = new Point(278, 150);
            btnAgregarTel.Name = "btnAgregarTel";
            btnAgregarTel.Size = new Size(180, 42);
            btnAgregarTel.TabIndex = 9;
            btnAgregarTel.Text = "Agregar Teléfono";
            btnAgregarTel.UseVisualStyleBackColor = false;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(39, 174, 96);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(655, 287);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(130, 42);
            btnGuardar.TabIndex = 10;
            btnGuardar.Text = "Guardar Cliente";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(192, 57, 43);
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(517, 287);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(130, 42);
            btnCancelar.TabIndex = 11;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click_1;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // dgvClientes
            // 
            dgvClientes.BackgroundColor = Color.FromArgb(30, 30, 38);
            dgvClientes.BorderStyle = BorderStyle.None;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.EnableHeadersVisualStyles = false;
            dgvClientes.GridColor = Color.FromArgb(60, 60, 70);
            dgvClientes.Location = new Point(26, 348);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.RowHeadersWidth = 51;
            dgvClientes.Size = new Size(738, 76);
            dgvClientes.TabIndex = 12;
            // 
            // FormAgregarCliente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(22, 22, 30);
            ClientSize = new Size(800, 450);
            Controls.Add(dgvClientes);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(btnAgregarTel);
            Controls.Add(lstTelefonosVisual);
            Controls.Add(cmbTipoTelefono);
            Controls.Add(txtTelefono);
            Controls.Add(txtCorreo);
            Controls.Add(txtIne);
            Controls.Add(txtApMaterno);
            Controls.Add(txtApPaterno);
            Controls.Add(txtNombre);
            Controls.Add(txtIdCliente);
            Name = "FormAgregarCliente";
            Text = "Agencia Mendoza — Agregar Cliente";
            Load += FormAgregarCliente_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtIdCliente;
        private TextBox txtNombre;
        private TextBox txtApPaterno;
        private TextBox txtApMaterno;
        private TextBox txtIne;
        private TextBox txtCorreo;
        private TextBox txtTelefono;
        private ComboBox cmbTipoTelefono;
        private ListBox lstTelefonosVisual;
        private Button btnAgregarTel;
        private Button btnGuardar;
        private Button btnCancelar;
        private ErrorProvider errorProvider1;
        private DataGridView dgvClientes;
    }
}