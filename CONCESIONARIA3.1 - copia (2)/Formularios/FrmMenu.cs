using CONCESIONARIA3._1.Formularios;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CONCESIONARIA3._1
{
    public partial class FrmMenu : Form
    {
        // 1. Instanciamos tu repositorio de clientes para usarlo en todo el formulario
        private readonly CONCESIONARIA3.Repositorios.ClienteRepo _clienteRepo = new CONCESIONARIA3.Repositorios.ClienteRepo();

        public FrmMenu()
        {
            InitializeComponent();
        }

        // CORREGIDO: Este es el evento que se ejecuta al arrancar el menú
        private void Form1_Load(object sender, EventArgs e)
        {
            // Forzamos al DataGridView a crear las columnas basadas en el DataTable de la consulta
            dgvClientes.AutoGenerateColumns = true;

            // Le damos el toque oscuro/profesional
            ConfigurarEstiloOscuroGrid(dgvClientes);

            // Cargamos los datos por primera vez
            RefrescarGridClientes();
        }

        // Método para ir a PostgreSQL y pintar los clientes con sus ventas acumuladas
        private void RefrescarGridClientes()
        {
            try
            {
                // Llamamos al nuevo método que metiste en tu repositorio
                DataTable dt = _clienteRepo.ObtenerClientesConResumenVentas();

                dgvClientes.DataSource = null;
                dgvClientes.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el resumen de clientes: {ex.Message}", "Agencia Mendoza", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Configuración estética para tu diseño oscuro
        private void ConfigurarEstiloOscuroGrid(DataGridView dgv)
        {
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = Color.FromArgb(30, 30, 38);
            dgv.BorderStyle = BorderStyle.None;
            dgv.GridColor = Color.FromArgb(60, 60, 70);
            dgv.EnableHeadersVisualStyles = false;

            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            headerStyle.BackColor = Color.FromArgb(26, 26, 46);
            headerStyle.ForeColor = Color.FromArgb(196, 154, 60);
            headerStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.ColumnHeadersDefaultCellStyle = headerStyle;

            DataGridViewCellStyle rowStyle = new DataGridViewCellStyle();
            rowStyle.BackColor = Color.FromArgb(35, 35, 45);
            rowStyle.ForeColor = Color.White;
            rowStyle.Font = new Font("Segoe UI", 9F);
            rowStyle.SelectionBackColor = Color.FromArgb(41, 53, 75);
            rowStyle.SelectionForeColor = Color.White;
            dgv.RowsDefaultCellStyle = rowStyle;

            DataGridViewCellStyle altRowStyle = new DataGridViewCellStyle();
            altRowStyle.BackColor = Color.FromArgb(40, 40, 50);
            altRowStyle.ForeColor = Color.White;
            altRowStyle.Font = new Font("Segoe UI", 9F);
            altRowStyle.SelectionBackColor = Color.FromArgb(41, 53, 75);
            altRowStyle.SelectionForeColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle = altRowStyle;
        }

        private Form formHijoActivo = null;

        private void AbrirFormInPanel(Form formHijo)
        {
            // Si ya había un formulario abierto, lo cerramos para liberar memoria
            if (formHijoActivo != null)
            {
                formHijoActivo.Close();
            }

            // Guardamos la referencia del nuevo formulario que se va a abrir
            formHijoActivo = formHijo;

            formHijo.TopLevel = false;
            formHijo.FormBorderStyle = FormBorderStyle.None;
            formHijo.Dock = DockStyle.Fill;

            // Lo agregamos al panel, pero ENCIMA de lo que ya existe (tu dgvClientes se queda abajo)
            this.panelContenedor.Controls.Add(formHijo);
            this.panelContenedor.Tag = formHijo;

            // Lo traemos al frente para que tape temporalmente la lista de clientes
            formHijo.BringToFront();
            formHijo.Show();
        }

        private void btnAutos_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new FrmAuto());
        }

        private void btnCaja_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new FrmCaja());
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            AbrirFormInPanel(new FrmReportes());
        }

        // BOTÓN: "Agregar Cliente" (Ventana emergente)
        private void btnAgregarCliente_Click(object sender, EventArgs e)
        {
            using (CONCESIONARIA3._1.Formularios.FormAgregarCliente frmAgregar = new CONCESIONARIA3._1.Formularios.FormAgregarCliente())
            {
                DialogResult resultado = frmAgregar.ShowDialog();

                if (resultado == DialogResult.OK)
                {
                    // CORREGIDO: Al dar de alta un cliente, volvemos a ejecutar la consulta relacional 
                    // para que el nuevo aparezca inmediatamente en la lista con 0 ventas.
                    RefrescarGridClientes();
                }
            }
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            // Al regresar al inicio, simplemente refrescamos y volvemos a pintar el DGV
            RefrescarGridClientes();

            // Si tenías los controles en el menú base, quitamos los formularios hijos 
            // para que tu diseño original vuelva a ser visible
            this.panelContenedor.Controls.Clear();
        }
    }
}