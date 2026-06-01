using CONCESIONARIA3.Entidades;
using CONCESIONARIA3.Repositorios;
using System;
using System.Windows.Forms;

namespace CONCESIONARIA3._1.Formularios
{
    public partial class FrmBuscarCliente : Form
    {
        private readonly ClienteRepo _clienteRepo = new ClienteRepo();

        // El formulario que llama lee esta propiedad al cerrar
        public Cliente ClienteSeleccionado { get; private set; }

        public FrmBuscarCliente()
        {
            InitializeComponent();
        }

        private void FrmBuscarCliente_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
            CargarClientes("");
        }

        private void ConfigurarGrid()
        {
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.RowHeadersVisible = false;
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.ReadOnly = true;
            dgvClientes.MultiSelect = false;

            // Doble clic en fila = seleccionar directo
            dgvClientes.CellDoubleClick += dgvClientes_CellDoubleClick;
        }

        private void CargarClientes(string filtro)
        {
            dgvClientes.DataSource = _clienteRepo.Buscar(filtro);
        }

        // ── Buscar al escribir ─────────────────────────────────────────────
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarClientes(txtBuscar.Text.Trim());
        }

        // También buscar al presionar Enter en el TextBox
        private void txtBuscar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                CargarClientes(txtBuscar.Text.Trim());
        }

        // ── Seleccionar con botón ──────────────────────────────────────────
        private void btnSeleccionar_Click(object sender, EventArgs e)
        {
            SeleccionarFila();
        }

        // ── Seleccionar con doble clic ─────────────────────────────────────
        private void dgvClientes_CellDoubleClick(object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                SeleccionarFila();
        }

        private void SeleccionarFila()
        {
            if (dgvClientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un cliente de la lista.",
                    "Sin selección", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Leer el ID de la fila seleccionada y traer el objeto completo
            string idCli = dgvClientes.SelectedRows[0]
                .Cells["IdCli"].Value?.ToString();

            ClienteSeleccionado = _clienteRepo.ObtenerPorId(idCli);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}