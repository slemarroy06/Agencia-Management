namespace CONCESIONARIA3._1.Formularios
{
    partial class FrmReportes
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
            lblTotalFacturado = new Label();
            lblTickets = new Label();
            lblAutoTop = new Label();
            lblDisponibles = new Label();
            dgvVendedores = new DataGridView();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            panel1 = new Panel();
            btnCancelar = new Button();
            dgvModelos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvVendedores).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvModelos).BeginInit();
            SuspendLayout();
            // 
            // lblTotalFacturado
            // 
            lblTotalFacturado.AutoSize = true;
            lblTotalFacturado.BackColor = Color.FromArgb(26, 26, 46);
            lblTotalFacturado.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalFacturado.ForeColor = Color.FromArgb(241, 196, 15);
            lblTotalFacturado.Location = new Point(109, 38);
            lblTotalFacturado.Name = "lblTotalFacturado";
            lblTotalFacturado.Size = new Size(153, 69);
            lblTotalFacturado.TabIndex = 0;
            lblTotalFacturado.Text = " Total facturado\r\n$1,245,000\r\nTodos los tiempos\r\n";
            // 
            // lblTickets
            // 
            lblTickets.AutoSize = true;
            lblTickets.BackColor = Color.FromArgb(26, 26, 46);
            lblTickets.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTickets.ForeColor = Color.FromArgb(241, 196, 15);
            lblTickets.Location = new Point(330, 38);
            lblTickets.Name = "lblTickets";
            lblTickets.Size = new Size(146, 69);
            lblTickets.TabIndex = 1;
            lblTickets.Text = " Tickets emitidos\r\n38\r\nEste mes\r\n";
            // 
            // lblAutoTop
            // 
            lblAutoTop.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblAutoTop.AutoSize = true;
            lblAutoTop.BackColor = Color.FromArgb(26, 26, 46);
            lblAutoTop.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAutoTop.ForeColor = Color.FromArgb(241, 196, 15);
            lblAutoTop.Location = new Point(537, 38);
            lblAutoTop.Name = "lblAutoTop";
            lblAutoTop.Size = new Size(157, 69);
            lblAutoTop.TabIndex = 2;
            lblAutoTop.Text = " Autos disponibles\r\n12\r\nEn inventario\r\n";
            // 
            // lblDisponibles
            // 
            lblDisponibles.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDisponibles.AutoSize = true;
            lblDisponibles.BackColor = Color.FromArgb(26, 26, 46);
            lblDisponibles.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDisponibles.ForeColor = Color.FromArgb(241, 196, 15);
            lblDisponibles.Location = new Point(760, 38);
            lblDisponibles.Name = "lblDisponibles";
            lblDisponibles.Size = new Size(156, 69);
            lblDisponibles.TabIndex = 3;
            lblDisponibles.Text = "Auto más vendido\r\nToyota Corolla\r\n9 unidades\r\n";
            // 
            // dgvVendedores
            // 
            dgvVendedores.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dgvVendedores.BackgroundColor = Color.FromArgb(30, 30, 38);
            dgvVendedores.BorderStyle = BorderStyle.None;
            dgvVendedores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVendedores.EnableHeadersVisualStyles = false;
            dgvVendedores.GridColor = Color.FromArgb(60, 60, 70);
            dgvVendedores.Location = new Point(25, 124);
            dgvVendedores.Name = "dgvVendedores";
            dgvVendedores.RowHeadersWidth = 51;
            dgvVendedores.Size = new Size(919, 178);
            dgvVendedores.TabIndex = 4;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(26, 26, 46);
            pictureBox1.Location = new Point(94, 15);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(176, 103);
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.FromArgb(26, 26, 46);
            pictureBox2.Location = new Point(310, 12);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(167, 103);
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pictureBox3.BackColor = Color.FromArgb(26, 26, 46);
            pictureBox3.Location = new Point(513, 12);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(195, 103);
            pictureBox3.TabIndex = 7;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pictureBox4.BackColor = Color.FromArgb(26, 26, 46);
            pictureBox4.Location = new Point(736, 12);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(195, 103);
            pictureBox4.TabIndex = 8;
            pictureBox4.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(28, 28, 36);
            panel1.Controls.Add(btnCancelar);
            panel1.Controls.Add(dgvModelos);
            panel1.Controls.Add(lblDisponibles);
            panel1.Controls.Add(lblTickets);
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(lblAutoTop);
            panel1.Controls.Add(dgvVendedores);
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(lblTotalFacturado);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(992, 525);
            panel1.TabIndex = 9;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(192, 57, 43);
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(3, 12);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(85, 32);
            btnCancelar.TabIndex = 10;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // dgvModelos
            // 
            dgvModelos.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvModelos.BackgroundColor = Color.FromArgb(30, 30, 38);
            dgvModelos.BorderStyle = BorderStyle.None;
            dgvModelos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvModelos.EnableHeadersVisualStyles = false;
            dgvModelos.GridColor = Color.FromArgb(60, 60, 70);
            dgvModelos.Location = new Point(25, 308);
            dgvModelos.Name = "dgvModelos";
            dgvModelos.RowHeadersWidth = 51;
            dgvModelos.Size = new Size(919, 188);
            dgvModelos.TabIndex = 9;
            // 
            // FrmReportes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(22, 22, 30);
            ClientSize = new Size(1016, 549);
            Controls.Add(panel1);
            Name = "FrmReportes";
            Text = "Agencia Mendoza — Reportes";
            WindowState = FormWindowState.Maximized;
            Load += FrmReportes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvVendedores).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvModelos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTotalFacturado;
        private Label lblTickets;
        private Label lblAutoTop;
        private Label lblDisponibles;
        private DataGridView dgvVendedores;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private Panel panel1;
        private DataGridView dgvModelos;
        private Button btnCancelar;
    }
}