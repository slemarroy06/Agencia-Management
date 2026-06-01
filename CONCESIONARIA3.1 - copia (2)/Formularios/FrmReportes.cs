using CONCESIONARIA3.Repositorios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CONCESIONARIA3._1.Formularios
{
    public partial class FrmReportes : Form
    {
        private readonly ReportesRepo _reportesRepo = new ReportesRepo();

        public FrmReportes()
        {
            InitializeComponent();
        }

        private void FrmReportes_Load(object sender, EventArgs e)
        {
            // 1. Aplicamos el estilo profesional y oscuro a tus tablas de estadísticas
            ConfigurarEstiloOscuroGrid(dgvVendedores);
            ConfigurarEstiloOscuroGrid(dgvModelos);

            // 2. Cargamos las métricas desde PostgreSQL
            CargarTodosLosReportes();
        }

        private void CargarTodosLosReportes()
        {
            try
            {
                lblTotalFacturado.Text = _reportesRepo.ObtenerTotalFacturado();
                lblTickets.Text = _reportesRepo.ObtenerTotalTickets();
                lblDisponibles.Text = _reportesRepo.ObtenerAutosDisponibles();
                lblAutoTop.Text = _reportesRepo.ObtenerAutoMasVendido();

                dgvVendedores.DataSource = _reportesRepo.ObtenerRankingVendedores();
                dgvModelos.DataSource = _reportesRepo.ObtenerModelosMasVendidos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al procesar las métricas de la agencia: {ex.Message}",
                    "Agencia Mendoza", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método auxiliar para mantener la consistencia visual oscura en tus grids de reportes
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

        // BOTÓN: "Cancelar / Regresar" -> Rompe el cascarón en el panel y avisa al FrmMenu
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}