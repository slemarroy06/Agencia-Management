using CONCESIONARIA3.Repositorios;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace CONCESIONARIA3._1.Formularios
{
    public partial class FormAgregarCliente : Form
    {
        private readonly ClienteRepo _clienteRepo = new ClienteRepo();
        private readonly List<string[]> _telefonosTemporales = new List<string[]>();

        public FormAgregarCliente()
        {
            InitializeComponent();

            // Forzamos la conexión de los eventos para que no fallen jamás
            this.btnAgregarTel.Click += new System.EventHandler(this.btnAgregarTel_Click);
        }

        private void FormAgregarCliente_Load(object sender, EventArgs e)
        {
            cmbTipoTelefono.Items.Clear();
            cmbTipoTelefono.Items.AddRange(new string[] { "Personal", "Casa", "Oficina", "Movil" });
            cmbTipoTelefono.SelectedIndex = 0;
        }

        private void btnAgregarTel_Click(object sender, EventArgs e)
        {
            // Eliminamos espacios en blanco para que "823 938 2383" se convierta en "8239382383"
            string numero = txtTelefono.Text.Trim().Replace(" ", "").Replace("-", "");

            Regex regexTel = new Regex(@"^[0-9]{7,15}$");

            if (string.IsNullOrWhiteSpace(numero) || !regexTel.IsMatch(numero))
            {
                MessageBox.Show("El teléfono debe contener únicamente números (entre 7 y 15 dígitos). No incluya espacios ni guiones.",
                    "Teléfono Inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar duplicados en la lista local
            foreach (var t in _telefonosTemporales)
            {
                if (t[0] == numero)
                {
                    MessageBox.Show("Este número de teléfono ya fue agregado a la lista.",
                        "Número Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            string tipo = cmbTipoTelefono.SelectedItem.ToString();
            _telefonosTemporales.Add(new string[] { numero, tipo });

            // Se agrega visualmente al ListBox
            lstTelefonosVisual.Items.Add($"{numero} ({tipo})");

            txtTelefono.Clear();
            txtTelefono.Focus();
        }

        private bool ValidarCamposCliente()
        {
            errorProvider1.Clear();
            bool valido = true;

            if (string.IsNullOrWhiteSpace(txtIdCliente.Text) || txtIdCliente.Text.Trim().Length > 8)
            {
                errorProvider1.SetError(txtIdCliente, "El ID es obligatorio y no debe superar los 8 caracteres.");
                valido = false;
            }

            Regex regexNombre = new Regex(@"^[A-Za-zÁÉÍÓÚáéíóúÑñ ]+$");

            if (string.IsNullOrWhiteSpace(txtNombre.Text) || !regexNombre.IsMatch(txtNombre.Text))
            {
                errorProvider1.SetError(txtNombre, "Nombre no válido. Solo se permiten letras.");
                valido = false;
            }
            if (string.IsNullOrWhiteSpace(txtApPaterno.Text) || !regexNombre.IsMatch(txtApPaterno.Text))
            {
                errorProvider1.SetError(txtApPaterno, "Apellido paterno obligatorio.");
                valido = false;
            }
            if (string.IsNullOrWhiteSpace(txtApMaterno.Text) || !regexNombre.IsMatch(txtApMaterno.Text))
            {
                errorProvider1.SetError(txtApMaterno, "Apellido materno obligatorio.");
                valido = false;
            }

            if (string.IsNullOrWhiteSpace(txtIne.Text) || txtIne.Text.Trim().Length != 18)
            {
                errorProvider1.SetError(txtIne, "El INE debe tener exactamente 18 caracteres.");
                valido = false;
            }

            Regex regexEmail = new Regex(@"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$");
            if (string.IsNullOrWhiteSpace(txtCorreo.Text) || !regexEmail.IsMatch(txtCorreo.Text))
            {
                errorProvider1.SetError(txtCorreo, "Formato de correo electrónico no válido.");
                valido = false;
            }

            // NOTA: El validador ahora revisa la lista de teléfonos agregados, no la caja de texto vacía
            if (_telefonosTemporales.Count == 0)
            {
                errorProvider1.SetError(txtTelefono, "Debe agregar al menos un número de teléfono a la lista antes de guardar.");
                valido = false;
            }

            return valido;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCamposCliente()) return;

            try
            {
                CONCESIONARIA3.Entidades.Cliente nuevoCliente = new CONCESIONARIA3.Entidades.Cliente
                {
                    IdCli = txtIdCliente.Text.Trim(),
                    NombreCli = txtNombre.Text.Trim(),
                    ApPaterno = txtApPaterno.Text.Trim(),
                    ApMaterno = txtApMaterno.Text.Trim(),
                    IneCli = txtIne.Text.Trim(),
                    Correo = txtCorreo.Text.Trim()
                };

                _clienteRepo.GuardarClienteConTelefonos(nuevoCliente, _telefonosTemporales);

                MessageBox.Show("¡Cliente registrado con éxito!", "Agencia Mendoza", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCancelar_Click_1(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;

            // 2. Cerramos esta ventana. Al destruirse, el frmMenu vuelve a tomar el foco de inmediato
            this.Close();
        }
    }
}