using CONCESIONARIA3._1.Entidades;
using CONCESIONARIA3.Entidades;
using CONCESIONARIA3.Repositorios;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace CONCESIONARIA3._1.Formularios
{
    public partial class FrmAuto : Form
    {
        private readonly AutoRepo _autoRepo = new AutoRepo();

        public FrmAuto()
        {
            InitializeComponent();
            // Esto obliga al DataGridView a crear las columnas para Marca, Modelo, Precio, etc.
            dvgAutos.AutoGenerateColumns = true;
        }

        private void FrmAuto_Load(object sender, EventArgs e)
        {
            RefrescarTablaAutos();
        }

        // EL MÉTODO DE REFRESCAR VIVE AQUÍ
        private void RefrescarTablaAutos()
        {
            try
            {
                // 1. Apagamos momentáneamente el enlace
                dvgAutos.DataSource = null;

                // 2. Traemos la lista de Postgres
                var listaAutos = _autoRepo.ListarDisponibles();

                // 3. La convertimos en una lista de enlace dinámico para el DataGridView
                var bindingLista = new BindingList<Auto>(listaAutos);

                // 4. Asignamos y forzamos el redibujado visual de la tabla
                dvgAutos.DataSource = bindingLista;
                dvgAutos.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar autos: {ex.Message}", "Agencia Mendoza", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // EL BOTÓN QUE ABRE LA CAPTURA VIVE AQUÍ
        private void btnAgregarNuevo_Click(object sender, EventArgs e)
        {
            FrmAutoDetalle frm = new FrmAutoDetalle();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                // Al regresar con OK, refresca la tabla inmediatamente
                RefrescarTablaAutos();
            }
        }

        private void cmbFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFiltro.SelectedItem == null) return;

            try
            {
                // 1. Limpiamos espacios y pasamos a MAYÚSCULAS para que la comparación sea infalible
                string filtro = cmbFiltro.SelectedItem.ToString().Trim().ToUpper();

                dvgAutos.DataSource = null;
                List<Auto> listaFiltrada = new List<Auto>();

                // 2. Evaluamos usando el texto en mayúsculas
                if (filtro == "DISPONIBLES" || filtro == "DISPONIBLE")
                {
                    listaFiltrada = _autoRepo.ListarDisponibles();
                }
                else if (filtro == "VENDIDOS" || filtro == "VENDIDO") // <-- Entrará sí o sí
                {
                    listaFiltrada = _autoRepo.ListarVendidos();
                }
                else if (filtro == "TODOS" || filtro == "TODO")
                {
                    listaFiltrada = _autoRepo.ListarTodos();
                }
                else
                {
                    // Mensaje de emergencia: Si tu ítem se llama diferente en el diseño, este aviso te lo dirá
                    MessageBox.Show($"El filtro seleccionado '{filtro}' no coincide con ninguna regla de C#.",
                        "Aviso de Interfaz", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 3. Volvemos a enlazar los datos de forma segura
                dvgAutos.DataSource = new BindingList<Auto>(listaFiltrada);
                dvgAutos.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al filtrar la tabla:\n\n{ex.Message}",
                    "Agencia Mendoza", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditarPrecio_Click(object sender, EventArgs e)
        {
            // 1. Validar que el usuario haya seleccionado un auto en el DataGridView
            if (dvgAutos.CurrentRow == null)
            {
                MessageBox.Show("Por favor, seleccione un auto de la lista primero.",
                    "Agencia Mendoza", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Extraer el objeto Auto completo de la fila seleccionada
            Auto autoSeleccionado = (Auto)dvgAutos.CurrentRow.DataBoundItem;

            // 3. CANDADO DE SEGURIDAD: Validar de forma estricta que esté Disponible
            if (autoSeleccionado.Estado != EstadoAuto.Disponible)
            {
                MessageBox.Show("No se puede editar el precio. Solo se permiten modificaciones en autos con estado 'Disponible'.",
                    "Acción Denegada", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            // 4. Pedir el nuevo precio mediante un InputBox rápido
            string respuesta = Microsoft.VisualBasic.Interaction.InputBox(
                $"Ingrese el nuevo precio para el {autoSeleccionado.Marca} {autoSeleccionado.Modelo}:\n" +
                $"(Precio actual: {autoSeleccionado.Precio:C})",
                "Editar Precio",
                autoSeleccionado.Precio.ToString());

            // Si el usuario cancela o deja la caja vacía, nos salimos sin hacer nada
            if (string.IsNullOrWhiteSpace(respuesta)) return;

            // 5. Validar que lo que escribió el usuario sea un número decimal válido mayor a cero
            if (decimal.TryParse(respuesta, out decimal nuevoPrecio) && nuevoPrecio > 0)
            {
                try
                {
                    // 6. REUTILIZAMOS TU MÉTODO: Le cambiamos solo el precio al objeto que ya venía lleno
                    autoSeleccionado.Precio = nuevoPrecio;

                    // Mandamos a llamar a tu método Actualizar de AutoRepo
                    _autoRepo.Actualizar(autoSeleccionado);

                    MessageBox.Show("El precio se ha actualizado correctamente en el sistema.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 7. Refrescamos la interfaz para que se vea reflejado el cambio al instante
                    RefrescarTablaAutos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al actualizar el precio en la base de datos: {ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("El precio ingresado no es válido. Debe ser un número mayor a 0.",
                    "Precio Incorrecto", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMarcarVendido_Click(object sender, EventArgs e)
        {
            // 1. Validar que el usuario haya seleccionado una fila en el DataGridView
            if (dvgAutos.CurrentRow == null)
            {
                MessageBox.Show("Por favor, seleccione un auto de la lista primero.",
                    "Agencia Mendoza", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Extraer el objeto Auto de la fila seleccionada
            Auto autoSeleccionado = (Auto)dvgAutos.CurrentRow.DataBoundItem;

            // 3. VALIDACIÓN: Solo podemos vender autos que estén Disponibles
            if (autoSeleccionado.Estado != EstadoAuto.Disponible)
            {
                MessageBox.Show($"Este vehículo ya cuenta con el estado de '{autoSeleccionado.Estado}'. No se puede volver a vender.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 4. Confirmación de la venta (Buena práctica para evitar errores de dedo)
            DialogResult resultado = MessageBox.Show(
                $"¿Está seguro de marcar como VENDIDO el siguiente vehículo?\n\n" +
                $"Marca: {autoSeleccionado.Marca}\n" +
                $"Modelo: {autoSeleccionado.Modelo}\n" +
                $"Número de Serie: {autoSeleccionado.NumSerie}",
                "Confirmar Venta",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    // 5. Mandamos a llamar al método de tu repositorio AutoRepo
                    _autoRepo.CambiarEstado(autoSeleccionado.IdAuto, EstadoAuto.Vendido);

                    MessageBox.Show("¡El vehículo ha sido marcado como Vendido con éxito!",
                        "Agencia Mendoza", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 6. Refrescamos la tabla para que desaparezca de "Disponibles" o cambie en "Todos"
                    RefrescarTablaAutos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al cambiar el estado en la base de datos: {ex.Message}",
                        "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;

            // 2. Cerramos esta ventana. Al destruirse, el frmMenu vuelve a tomar el foco de inmediato
            this.Close();
        }
    }
}