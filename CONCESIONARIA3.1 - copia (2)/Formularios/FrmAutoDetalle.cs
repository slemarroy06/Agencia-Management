using CONCESIONARIA3._1.Entidades;
using CONCESIONARIA3.Entidades;
using CONCESIONARIA3.Repositorios;
using System;
using System.Windows.Forms;

namespace CONCESIONARIA3._1.Formularios
{
    public partial class FrmAutoDetalle : Form
    {
        private readonly Auto _autoEditar;
        private readonly AutoRepo _autoRepo = new AutoRepo();
        public Auto AutoGuardado { get; private set; }

        public FrmAutoDetalle()
        {
            InitializeComponent();
            _autoEditar = null;
        }

        public FrmAutoDetalle(Auto autoExistente)
        {
            InitializeComponent();
            _autoEditar = autoExistente;
        }

        private void FrmAutoDetalle_Load(object sender, EventArgs e)
        {
            // 1. CONFIGURACIÓN PARA EL AÑO
            nudAnio.Minimum = 1900;
            nudAnio.Maximum = DateTime.Now.Year + 1;
            nudAnio.Value = DateTime.Now.Year;

            // 2. CONFIGURACIÓN PARA EL PRECIO
            nudPrecio.Minimum = 1000;
            nudPrecio.Maximum = 100000000;
            nudPrecio.DecimalPlaces = 2;
            nudPrecio.ThousandsSeparator = true;
            nudPrecio.Value = 150000;

            // 3. ASIGNAR LOS TEXTOS AL COMBOBOX
            cmbTipo.DataSource = Enum.GetValues(typeof(TipoAuto));

            // 4. EVALUAR EL MODO DE LA PANTALLA
            if (_autoEditar != null)
            {
                CargarDatosParaEditar();
            }
            else
            {
                this.Text = "Nuevo auto";
            }
        }

        private void CargarDatosParaEditar()
        {
            this.Text = "Editar auto";
            txtMarca.Text = _autoEditar.Marca;
            txtModelo.Text = _autoEditar.Modelo;
            nudAnio.Value = _autoEditar.Año;
            txtColor.Text = _autoEditar.Color ?? "";
            txtNumSerie.Text = _autoEditar.NumSerie;
            nudPrecio.Value = _autoEditar.Precio;
            cmbTipo.SelectedIndex = cmbTipo.FindStringExact(_autoEditar.Tipo.ToString());
            txtNumSerie.ReadOnly = true;
            txtNumSerie.BackColor = System.Drawing.SystemColors.Control;
        }

        private bool ValidarCampos()
        {
            errorProvider1.Clear();
            bool valido = true;

            if (string.IsNullOrWhiteSpace(txtMarca.Text))
            { errorProvider1.SetError(txtMarca, "Obligatorio."); valido = false; }

            if (string.IsNullOrWhiteSpace(txtModelo.Text))
            { errorProvider1.SetError(txtModelo, "Obligatorio."); valido = false; }

            if (string.IsNullOrWhiteSpace(txtNumSerie.Text))
            { errorProvider1.SetError(txtNumSerie, "Obligatorio."); valido = false; }
            else if (txtNumSerie.Text.Trim().Length < 5)
            { errorProvider1.SetError(txtNumSerie, "Mínimo 5 caracteres."); valido = false; }

            if (nudPrecio.Value <= 0)
            { errorProvider1.SetError(nudPrecio, "Debe ser mayor a 0."); valido = false; }

            return valido;
        }

        private void LimpiarCampos()
        {
            txtMarca.Clear();
            txtModelo.Clear();
            txtColor.Clear();
            txtNumSerie.Clear();
            nudAnio.Value = DateTime.Now.Year;
            nudPrecio.Value = 150000;

            if (cmbTipo.Items.Count > 0)
                cmbTipo.SelectedIndex = 0;
        }

        // BOTÓN GUARDAR (Corregido y conectado al DialogResult)
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarCampos()) return;

                Auto nuevoAuto = new Auto
                {
                    Marca = txtMarca.Text.Trim(),
                    Modelo = txtModelo.Text.Trim(),
                    Color = txtColor.Text.Trim(),
                    NumSerie = txtNumSerie.Text.Trim().ToUpper(),
                    Año = (int)nudAnio.Value,
                    Precio = nudPrecio.Value,
                    Tipo = (TipoAuto)Enum.Parse(typeof(TipoAuto), cmbTipo.Text),
                    Estado = EstadoAuto.Disponible
                };

                if (_autoEditar != null)
                {
                    nuevoAuto.IdAuto = _autoEditar.IdAuto;
                    _autoRepo.Actualizar(nuevoAuto);
                }
                else
                {
                    _autoRepo.Guardar(nuevoAuto);
                }

                AutoGuardado = nuevoAuto;

                // LE AVISAMOS A FRMAUTO QUE SÍ GUARDAMOS CORRECTAMENTE
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // BOTÓN CANCELAR
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // BOTÓN LIMPIAR
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }
    }
}