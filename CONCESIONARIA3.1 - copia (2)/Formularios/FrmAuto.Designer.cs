namespace CONCESIONARIA3._1.Formularios
{
    partial class FrmAuto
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
            btnNuevo = new Button();
            btnEditarPrecio = new Button();
            btnMarcarVendido = new Button();
            cmbFiltro = new ComboBox();
            panel1 = new Panel();
            btnCancelar = new Button();
            dvgAutos = new DataGridView();
            npgsqlDataAdapter1 = new Npgsql.NpgsqlDataAdapter();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dvgAutos).BeginInit();
            SuspendLayout();
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = Color.FromArgb(39, 174, 96);
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnNuevo.ForeColor = Color.White;
            btnNuevo.Location = new Point(120, 50);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(160, 42);
            btnNuevo.TabIndex = 0;
            btnNuevo.Text = "+ Agregar Auto";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Click += btnAgregarNuevo_Click;
            // 
            // btnEditarPrecio
            // 
            btnEditarPrecio.BackColor = Color.FromArgb(41, 53, 75);
            btnEditarPrecio.FlatAppearance.BorderColor = Color.FromArgb(196, 154, 60);
            btnEditarPrecio.FlatStyle = FlatStyle.Flat;
            btnEditarPrecio.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEditarPrecio.ForeColor = Color.White;
            btnEditarPrecio.Location = new Point(296, 50);
            btnEditarPrecio.Name = "btnEditarPrecio";
            btnEditarPrecio.Size = new Size(140, 42);
            btnEditarPrecio.TabIndex = 1;
            btnEditarPrecio.Text = "Editar Precio";
            btnEditarPrecio.UseVisualStyleBackColor = false;
            btnEditarPrecio.Click += btnEditarPrecio_Click;
            // 
            // btnMarcarVendido
            // 
            btnMarcarVendido.BackColor = Color.FromArgb(192, 57, 43);
            btnMarcarVendido.FlatAppearance.BorderSize = 0;
            btnMarcarVendido.FlatStyle = FlatStyle.Flat;
            btnMarcarVendido.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnMarcarVendido.ForeColor = Color.White;
            btnMarcarVendido.Location = new Point(452, 50);
            btnMarcarVendido.Name = "btnMarcarVendido";
            btnMarcarVendido.Size = new Size(155, 42);
            btnMarcarVendido.TabIndex = 2;
            btnMarcarVendido.Text = "Marcar Vendido";
            btnMarcarVendido.UseVisualStyleBackColor = false;
            btnMarcarVendido.Click += btnMarcarVendido_Click;
            // 
            // cmbFiltro
            // 
            cmbFiltro.AccessibleDescription = "";
            cmbFiltro.AccessibleName = "";
            cmbFiltro.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbFiltro.BackColor = Color.FromArgb(26, 26, 46);
            cmbFiltro.FlatStyle = FlatStyle.Flat;
            cmbFiltro.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            cmbFiltro.ForeColor = Color.FromArgb(196, 154, 60);
            cmbFiltro.FormattingEnabled = true;
            cmbFiltro.Items.AddRange(new object[] { "Todos ", "Disponibles", "Vendido" });
            cmbFiltro.Location = new Point(620, 20);
            cmbFiltro.Name = "cmbFiltro";
            cmbFiltro.Size = new Size(150, 36);
            cmbFiltro.TabIndex = 3;
            cmbFiltro.UseWaitCursor = true;
            cmbFiltro.SelectedIndexChanged += cmbFiltro_SelectedIndexChanged;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(28, 28, 36);
            panel1.Controls.Add(btnCancelar);
            panel1.Controls.Add(dvgAutos);
            panel1.Controls.Add(btnNuevo);
            panel1.Controls.Add(btnEditarPrecio);
            panel1.Controls.Add(cmbFiltro);
            panel1.Controls.Add(btnMarcarVendido);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 450);
            panel1.TabIndex = 5;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(192, 57, 43);
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(12, 12);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(85, 30);
            btnCancelar.TabIndex = 6;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // dvgAutos
            // 
            dvgAutos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            dvgAutos.BackgroundColor = Color.FromArgb(30, 30, 38);
            dvgAutos.BorderStyle = BorderStyle.None;
            dvgAutos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgAutos.EnableHeadersVisualStyles = false;
            dvgAutos.GridColor = Color.FromArgb(60, 60, 70);
            dvgAutos.Location = new Point(27, 110);
            dvgAutos.Name = "dvgAutos";
            dvgAutos.RowHeadersWidth = 51;
            dvgAutos.Size = new Size(746, 310);
            dvgAutos.TabIndex = 5;
            // 
            // npgsqlDataAdapter1
            // 
            npgsqlDataAdapter1.DeleteCommand = null;
            npgsqlDataAdapter1.InsertCommand = null;
            npgsqlDataAdapter1.SelectCommand = null;
            npgsqlDataAdapter1.UpdateCommand = null;
            // 
            // FrmAuto
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(22, 22, 30);
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "FrmAuto";
            Text = "Agencia Mendoza — Inventario";
            WindowState = FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dvgAutos).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button btnNuevo;
        private Button btnEditarPrecio;
        private Button btnMarcarVendido;
        private ComboBox cmbFiltro;
        private Panel panel1;
        private DataGridView dvgAutos;
        private Npgsql.NpgsqlDataAdapter npgsqlDataAdapter1;
        private Button btnCancelar;
    }
}