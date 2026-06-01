namespace CONCESIONARIA3._1.Formularios
{
    partial class FrmCaja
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
            txtIdCliente = new TextBox();
            label1 = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            label3 = new Label();
            pictureBox2 = new PictureBox();
            label4 = new Label();
            btnAgregarAlCarrito = new Button();
            dgvAutosDisponibles = new DataGridView();
            lblSubtotal = new Label();
            btnCancelar = new Button();
            btnCobrar = new Button();
            panelBotones = new Panel();
            dgvCarrito = new DataGridView();
            lblTotal = new Label();
            lblDescuentos = new Label();
            txtPrecioAuto = new TextBox();
            txtModeloAuto = new TextBox();
            txtDescuentoItem = new TextBox();
            numCantidad = new NumericUpDown();
            txtIdVehiculo = new TextBox();
            txtIdVendedor = new TextBox();
            pictureBox3 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAutosDisponibles).BeginInit();
            panelBotones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // txtIdCliente
            // 
            txtIdCliente.BackColor = Color.FromArgb(45, 45, 45);
            txtIdCliente.BorderStyle = BorderStyle.FixedSingle;
            txtIdCliente.Font = new Font("Segoe UI", 10F);
            txtIdCliente.ForeColor = Color.White;
            txtIdCliente.Location = new Point(108, 52);
            txtIdCliente.Name = "txtIdCliente";
            txtIdCliente.PlaceholderText = "CLI00004 — García López, Luis";
            txtIdCliente.Size = new Size(201, 30);
            txtIdCliente.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(0, 0, 0, 0);
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(196, 154, 60);
            label1.Location = new Point(29, 49);
            label1.Name = "label1";
            label1.Size = new Size(73, 23);
            label1.TabIndex = 1;
            label1.Text = "Clientes";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(196, 154, 60);
            label2.Location = new Point(315, 54);
            label2.Name = "label2";
            label2.Size = new Size(87, 23);
            label2.TabIndex = 4;
            label2.Text = "Vendedor";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(26, 26, 46);
            pictureBox1.Location = new Point(24, 7);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(965, 39);
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.FromArgb(26, 26, 46);
            label3.FlatStyle = FlatStyle.Flat;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(196, 154, 60);
            label3.Location = new Point(374, 14);
            label3.Name = "label3";
            label3.Size = new Size(282, 25);
            label3.TabIndex = 6;
            label3.Text = "Seleccionar cliente y vendedor";
            // 
            // pictureBox2
            // 
            pictureBox2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox2.BackColor = Color.FromArgb(26, 26, 46);
            pictureBox2.Location = new Point(24, 108);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(987, 30);
            pictureBox2.TabIndex = 7;
            pictureBox2.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.FromArgb(26, 26, 46);
            label4.FlatStyle = FlatStyle.Flat;
            label4.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(196, 154, 60);
            label4.Location = new Point(394, 111);
            label4.Name = "label4";
            label4.Size = new Size(215, 25);
            label4.TabIndex = 8;
            label4.Text = "Buscar auto disponible";
            // 
            // btnAgregarAlCarrito
            // 
            btnAgregarAlCarrito.BackColor = Color.FromArgb(39, 174, 96);
            btnAgregarAlCarrito.FlatAppearance.BorderSize = 0;
            btnAgregarAlCarrito.FlatStyle = FlatStyle.Flat;
            btnAgregarAlCarrito.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAgregarAlCarrito.ForeColor = Color.White;
            btnAgregarAlCarrito.Location = new Point(29, 144);
            btnAgregarAlCarrito.Name = "btnAgregarAlCarrito";
            btnAgregarAlCarrito.Size = new Size(168, 35);
            btnAgregarAlCarrito.TabIndex = 13;
            btnAgregarAlCarrito.Text = "Agregar al carrito";
            btnAgregarAlCarrito.UseVisualStyleBackColor = false;
            btnAgregarAlCarrito.Click += btnAgregarAlCarrito_Click;
            // 
            // dgvAutosDisponibles
            // 
            dgvAutosDisponibles.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvAutosDisponibles.BackgroundColor = Color.FromArgb(30, 30, 30);
            dgvAutosDisponibles.BorderStyle = BorderStyle.None;
            dgvAutosDisponibles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAutosDisponibles.EnableHeadersVisualStyles = false;
            dgvAutosDisponibles.GridColor = Color.FromArgb(60, 60, 60);
            dgvAutosDisponibles.Location = new Point(29, 185);
            dgvAutosDisponibles.Name = "dgvAutosDisponibles";
            dgvAutosDisponibles.RowHeadersWidth = 51;
            dgvAutosDisponibles.Size = new Size(982, 107);
            dgvAutosDisponibles.TabIndex = 14;
            dgvAutosDisponibles.CellClick += dgvAutosDisponibles_CellDoubleClick;
            dgvAutosDisponibles.CellDoubleClick += dgvAutosDisponibles_CellDoubleClick;
            // 
            // lblSubtotal
            // 
            lblSubtotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblSubtotal.AutoSize = true;
            lblSubtotal.BackColor = Color.FromArgb(26, 26, 46);
            lblSubtotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSubtotal.ForeColor = Color.FromArgb(241, 196, 15);
            lblSubtotal.Location = new Point(527, 417);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(230, 25);
            lblSubtotal.TabIndex = 17;
            lblSubtotal.Text = "Subtotal            $310,000";
            // 
            // btnCancelar
            // 
            btnCancelar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCancelar.BackColor = Color.FromArgb(192, 57, 43);
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(29, 10);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 35);
            btnCancelar.TabIndex = 18;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnCobrar
            // 
            btnCobrar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCobrar.BackColor = Color.FromArgb(39, 174, 96);
            btnCobrar.FlatAppearance.BorderSize = 0;
            btnCobrar.FlatStyle = FlatStyle.Flat;
            btnCobrar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCobrar.ForeColor = Color.White;
            btnCobrar.Location = new Point(823, 417);
            btnCobrar.Name = "btnCobrar";
            btnCobrar.Size = new Size(160, 45);
            btnCobrar.TabIndex = 19;
            btnCobrar.Text = "Generar Ticket";
            btnCobrar.UseVisualStyleBackColor = false;
            btnCobrar.Click += btnCobrar_Click;
            // 
            // panelBotones
            // 
            panelBotones.BackColor = Color.FromArgb(22, 22, 30);
            panelBotones.Controls.Add(dgvAutosDisponibles);
            panelBotones.Controls.Add(dgvCarrito);
            panelBotones.Controls.Add(lblTotal);
            panelBotones.Controls.Add(lblDescuentos);
            panelBotones.Controls.Add(txtPrecioAuto);
            panelBotones.Controls.Add(txtModeloAuto);
            panelBotones.Controls.Add(txtDescuentoItem);
            panelBotones.Controls.Add(numCantidad);
            panelBotones.Controls.Add(txtIdVehiculo);
            panelBotones.Controls.Add(txtIdVendedor);
            panelBotones.Controls.Add(btnCancelar);
            panelBotones.Controls.Add(btnAgregarAlCarrito);
            panelBotones.Controls.Add(lblSubtotal);
            panelBotones.Controls.Add(btnCobrar);
            panelBotones.Controls.Add(label4);
            panelBotones.Controls.Add(label1);
            panelBotones.Controls.Add(label3);
            panelBotones.Controls.Add(label2);
            panelBotones.Controls.Add(pictureBox3);
            panelBotones.Controls.Add(txtIdCliente);
            panelBotones.Controls.Add(pictureBox1);
            panelBotones.Controls.Add(pictureBox2);
            panelBotones.Dock = DockStyle.Fill;
            panelBotones.Location = new Point(0, 0);
            panelBotones.Name = "panelBotones";
            panelBotones.Size = new Size(1039, 537);
            panelBotones.TabIndex = 20;
            // 
            // dgvCarrito
            // 
            dgvCarrito.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvCarrito.BackgroundColor = Color.FromArgb(30, 30, 30);
            dgvCarrito.BorderStyle = BorderStyle.None;
            dgvCarrito.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCarrito.EnableHeadersVisualStyles = false;
            dgvCarrito.GridColor = Color.FromArgb(60, 60, 60);
            dgvCarrito.Location = new Point(29, 298);
            dgvCarrito.Name = "dgvCarrito";
            dgvCarrito.RowHeadersWidth = 51;
            dgvCarrito.Size = new Size(982, 100);
            dgvCarrito.TabIndex = 31;
            // 
            // lblTotal
            // 
            lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblTotal.AutoSize = true;
            lblTotal.BackColor = Color.FromArgb(26, 26, 46);
            lblTotal.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(241, 196, 15);
            lblTotal.Location = new Point(527, 467);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(269, 30);
            lblTotal.TabIndex = 30;
            lblTotal.Text = "Total                  $309,906\r\n";
            // 
            // lblDescuentos
            // 
            lblDescuentos.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblDescuentos.AutoSize = true;
            lblDescuentos.BackColor = Color.FromArgb(26, 26, 46);
            lblDescuentos.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDescuentos.ForeColor = Color.FromArgb(231, 76, 60);
            lblDescuentos.Location = new Point(527, 442);
            lblDescuentos.Name = "lblDescuentos";
            lblDescuentos.Size = new Size(200, 25);
            lblDescuentos.TabIndex = 29;
            lblDescuentos.Text = "Descuentos         -$94\r\n";
            // 
            // txtPrecioAuto
            // 
            txtPrecioAuto.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtPrecioAuto.BackColor = Color.FromArgb(45, 45, 45);
            txtPrecioAuto.BorderStyle = BorderStyle.FixedSingle;
            txtPrecioAuto.Font = new Font("Segoe UI", 10F);
            txtPrecioAuto.ForeColor = Color.White;
            txtPrecioAuto.Location = new Point(29, 444);
            txtPrecioAuto.Name = "txtPrecioAuto";
            txtPrecioAuto.Size = new Size(100, 30);
            txtPrecioAuto.TabIndex = 28;
            txtPrecioAuto.Visible = false;
            // 
            // txtModeloAuto
            // 
            txtModeloAuto.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtModeloAuto.BackColor = Color.FromArgb(45, 45, 45);
            txtModeloAuto.BorderStyle = BorderStyle.FixedSingle;
            txtModeloAuto.Font = new Font("Segoe UI", 10F);
            txtModeloAuto.ForeColor = Color.White;
            txtModeloAuto.Location = new Point(139, 404);
            txtModeloAuto.Name = "txtModeloAuto";
            txtModeloAuto.Size = new Size(100, 30);
            txtModeloAuto.TabIndex = 27;
            txtModeloAuto.Visible = false;
            // 
            // txtDescuentoItem
            // 
            txtDescuentoItem.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtDescuentoItem.BackColor = Color.FromArgb(45, 45, 45);
            txtDescuentoItem.BorderStyle = BorderStyle.FixedSingle;
            txtDescuentoItem.Font = new Font("Segoe UI", 10F);
            txtDescuentoItem.ForeColor = Color.White;
            txtDescuentoItem.Location = new Point(139, 444);
            txtDescuentoItem.Name = "txtDescuentoItem";
            txtDescuentoItem.Size = new Size(100, 30);
            txtDescuentoItem.TabIndex = 26;
            txtDescuentoItem.Visible = false;
            // 
            // numCantidad
            // 
            numCantidad.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            numCantidad.BackColor = Color.FromArgb(45, 45, 45);
            numCantidad.Font = new Font("Segoe UI", 10F);
            numCantidad.ForeColor = Color.White;
            numCantidad.Location = new Point(249, 404);
            numCantidad.Name = "numCantidad";
            numCantidad.Size = new Size(60, 30);
            numCantidad.TabIndex = 25;
            numCantidad.Visible = false;
            // 
            // txtIdVehiculo
            // 
            txtIdVehiculo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtIdVehiculo.BackColor = Color.FromArgb(45, 45, 45);
            txtIdVehiculo.BorderStyle = BorderStyle.FixedSingle;
            txtIdVehiculo.Font = new Font("Segoe UI", 10F);
            txtIdVehiculo.ForeColor = Color.White;
            txtIdVehiculo.Location = new Point(29, 404);
            txtIdVehiculo.Name = "txtIdVehiculo";
            txtIdVehiculo.Size = new Size(100, 30);
            txtIdVehiculo.TabIndex = 24;
            txtIdVehiculo.Visible = false;
            // 
            // txtIdVendedor
            // 
            txtIdVendedor.BackColor = Color.FromArgb(45, 45, 45);
            txtIdVendedor.BorderStyle = BorderStyle.FixedSingle;
            txtIdVendedor.Font = new Font("Segoe UI", 10F);
            txtIdVendedor.ForeColor = Color.White;
            txtIdVendedor.Location = new Point(408, 54);
            txtIdVendedor.Name = "txtIdVendedor";
            txtIdVendedor.PlaceholderText = "VND00001 — Mendoza, Carlos";
            txtIdVendedor.Size = new Size(201, 30);
            txtIdVendedor.TabIndex = 23;
            // 
            // pictureBox3
            // 
            pictureBox3.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            pictureBox3.BackColor = Color.FromArgb(26, 26, 46);
            pictureBox3.Location = new Point(525, 415);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(290, 95);
            pictureBox3.TabIndex = 20;
            pictureBox3.TabStop = false;
            // 
            // FrmCaja
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(22, 22, 30);
            ClientSize = new Size(1039, 537);
            Controls.Add(panelBotones);
            Name = "FrmCaja";
            ShowInTaskbar = false;
            Text = "Agencia Mendoza — Caja";
            WindowState = FormWindowState.Maximized;
            Load += FrmCaja_Load_1;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAutosDisponibles).EndInit();
            panelBotones.ResumeLayout(false);
            panelBotones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtIdCliente;
        private Label label1;
        private Label label2;
        private PictureBox pictureBox1;
        private Label label3;
        private PictureBox pictureBox2;
        private Label label4;
        private Button btnAgregarAlCarrito;
        private DataGridView dgvAutosDisponibles;
        private Label lblSubtotal;
        private Button btnCancelar;
        private Button btnCobrar;
        private Panel panelBotones;
        private PictureBox pictureBox3;
        private TextBox txtIdVendedor;
        private TextBox txtDescuentoItem;
        private NumericUpDown numCantidad;
        private TextBox txtIdVehiculo;
        private TextBox txtPrecioAuto;
        private TextBox txtModeloAuto;
        private Label lblTotal;
        private Label lblDescuentos;
        private DataGridView dgvCarrito;
    }
}