namespace CONCESIONARIA3._1
{
    partial class FrmMenu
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            btnAutos = new Button();
            btnCaja = new Button();
            btnReportes = new Button();
            dataGridView1 = new DataGridView();
            panelC = new Panel();
            btnInicio = new Button();
            btnAgregarCliente = new Button();
            panelContenedor = new Panel();
            dgvClientes = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panelC.SuspendLayout();
            panelContenedor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();
            // 
            // btnAutos
            // 
            btnAutos.BackColor = Color.FromArgb(41, 53, 75);
            btnAutos.FlatAppearance.BorderColor = Color.FromArgb(196, 154, 60);
            btnAutos.FlatStyle = FlatStyle.Flat;
            btnAutos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAutos.ForeColor = Color.White;
            btnAutos.Location = new Point(276, 20);
            btnAutos.Name = "btnAutos";
            btnAutos.Size = new Size(130, 42);
            btnAutos.TabIndex = 0;
            btnAutos.Text = "Inventario";
            btnAutos.UseVisualStyleBackColor = false;
            btnAutos.Click += btnAutos_Click;
            // 
            // btnCaja
            // 
            btnCaja.BackColor = Color.FromArgb(41, 53, 75);
            btnCaja.FlatAppearance.BorderColor = Color.FromArgb(196, 154, 60);
            btnCaja.FlatStyle = FlatStyle.Flat;
            btnCaja.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCaja.ForeColor = Color.White;
            btnCaja.Location = new Point(412, 20);
            btnCaja.Name = "btnCaja";
            btnCaja.Size = new Size(130, 42);
            btnCaja.TabIndex = 1;
            btnCaja.Text = "Caja";
            btnCaja.UseVisualStyleBackColor = false;
            btnCaja.Click += btnCaja_Click;
            // 
            // btnReportes
            // 
            btnReportes.BackColor = Color.FromArgb(41, 53, 75);
            btnReportes.FlatAppearance.BorderColor = Color.FromArgb(196, 154, 60);
            btnReportes.FlatStyle = FlatStyle.Flat;
            btnReportes.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnReportes.ForeColor = Color.White;
            btnReportes.Location = new Point(548, 20);
            btnReportes.Name = "btnReportes";
            btnReportes.Size = new Size(130, 42);
            btnReportes.TabIndex = 2;
            btnReportes.Text = "Reportes";
            btnReportes.UseVisualStyleBackColor = false;
            btnReportes.Click += btnReportes_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.FromArgb(22, 22, 30);
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(26, 26, 46);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(196, 154, 60);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(41, 53, 75);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(35, 35, 45);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(41, 53, 75);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(15, 15);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(832, 488);
            dataGridView1.TabIndex = 3;
            // 
            // panelC
            // 
            panelC.BackColor = Color.FromArgb(26, 26, 46);
            panelC.Controls.Add(btnInicio);
            panelC.Controls.Add(btnReportes);
            panelC.Controls.Add(btnCaja);
            panelC.Controls.Add(btnAgregarCliente);
            panelC.Controls.Add(btnAutos);
            panelC.Dock = DockStyle.Top;
            panelC.Location = new Point(15, 15);
            panelC.Name = "panelC";
            panelC.Size = new Size(832, 78);
            panelC.TabIndex = 4;
            // 
            // btnInicio
            // 
            btnInicio.BackColor = Color.FromArgb(192, 57, 43);
            btnInicio.FlatAppearance.BorderSize = 0;
            btnInicio.FlatStyle = FlatStyle.Flat;
            btnInicio.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnInicio.ForeColor = Color.White;
            btnInicio.Location = new Point(14, 20);
            btnInicio.Name = "btnInicio";
            btnInicio.Size = new Size(120, 42);
            btnInicio.TabIndex = 7;
            btnInicio.Text = "Inicio";
            btnInicio.UseVisualStyleBackColor = false;
            btnInicio.Click += btnInicio_Click;
            // 
            // btnAgregarCliente
            // 
            btnAgregarCliente.BackColor = Color.FromArgb(39, 174, 96);
            btnAgregarCliente.FlatAppearance.BorderSize = 0;
            btnAgregarCliente.FlatStyle = FlatStyle.Flat;
            btnAgregarCliente.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAgregarCliente.ForeColor = Color.White;
            btnAgregarCliente.Location = new Point(140, 20);
            btnAgregarCliente.Name = "btnAgregarCliente";
            btnAgregarCliente.Size = new Size(130, 42);
            btnAgregarCliente.TabIndex = 6;
            btnAgregarCliente.Text = "+ Alta Cliente";
            btnAgregarCliente.UseVisualStyleBackColor = false;
            btnAgregarCliente.Click += btnAgregarCliente_Click;
            // 
            // panelContenedor
            // 
            panelContenedor.Controls.Add(dgvClientes);
            panelContenedor.Dock = DockStyle.Fill;
            panelContenedor.Location = new Point(15, 93);
            panelContenedor.Name = "panelContenedor";
            panelContenedor.Size = new Size(832, 410);
            panelContenedor.TabIndex = 5;
            // 
            // dgvClientes
            // 
            dgvClientes.BackgroundColor = Color.FromArgb(30, 30, 38);
            dgvClientes.BorderStyle = BorderStyle.None;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.EnableHeadersVisualStyles = false;
            dgvClientes.GridColor = Color.FromArgb(60, 60, 70);
            dgvClientes.Location = new Point(24, 6);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.RowHeadersWidth = 51;
            dgvClientes.Size = new Size(766, 358);
            dgvClientes.TabIndex = 0;
            // 
            // FrmMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 30);
            ClientSize = new Size(862, 518);
            Controls.Add(panelContenedor);
            Controls.Add(panelC);
            Controls.Add(dataGridView1);
            Name = "FrmMenu";
            Padding = new Padding(15);
            Text = "FrmMenu";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panelC.ResumeLayout(false);
            panelContenedor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnAutos;
        private Button btnCaja;
        private Button btnReportes;
        private DataGridView dataGridView1;
        private Panel panelC;
        private Panel panelContenedor;
        private Button btnAgregarCliente;
        private DataGridView dgvClientes;
        private Button btnInicio;
    }
}
