using CONCESIONARIA3.Entidades;
using CONCESIONARIA3.Repositorios;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CONCESIONARIA3._1.Formularios
{
    public partial class FrmCaja : Form
    {
        private readonly VentaRepo _ventaRepo = new VentaRepo();
        private readonly List<Adquisicion> _carrito = new List<Adquisicion>();

        // Variables globales para controlar los totales del cuadro rojo
        private decimal _subtotalAcumulado = 0;
        private decimal _descuentoAcumulado = 0;
        private decimal _totalGeneral = 0;

        public FrmCaja()
        {
            InitializeComponent();
        }

        // UNIFICADO: Método Load con inyección de renderizado forzado para Agencia Mendoza
        private void FrmCaja_Load(object sender, EventArgs e)
        {
            // 🛠️ SOLUCIÓN AGRESIVA: Si el diseñador se corrompió, esto dibuja los grids a la fuerza en pantalla

            // 1. Forzar propiedades físicas de dgvAutosDisponibles (Catálogo Superior)
            dgvAutosDisponibles.Location = new Point(35, 185); // Ajusta la posición si es necesario
            dgvAutosDisponibles.Size = new Size(580, 140);     // Tamaño estándar para la cuadrícula superior
            dgvAutosDisponibles.Visible = true;
            dgvAutosDisponibles.Enabled = true;
            dgvAutosDisponibles.BringToFront();                // Evita que quede oculto detrás de un panel o PictureBox

            // 2. Forzar propiedades físicas de dgvCarrito (Tabla Central)
            dgvCarrito.Location = new Point(35, 345);     // Posicionado justo debajo del catálogo
            dgvCarrito.Size = new Size(580, 120);         // Tamaño ideal para los renglones agregados
            dgvCarrito.Visible = true;
            dgvCarrito.Enabled = true;
            dgvCarrito.BringToFront();                    // Traer al frente absoluto

            // 3. Forzamos a ambos DataGridViews a generar sus columnas de forma dinámica
            dgvAutosDisponibles.AutoGenerateColumns = true;
            dgvCarrito.AutoGenerateColumns = true;

            // 4. Ajustes de diseño oscuro por código para que combinen con tu tema
            ConfigurarEstiloOscuroGrid(dgvAutosDisponibles);
            ConfigurarEstiloOscuroGrid(dgvCarrito);

            // 5. Cargamos el catálogo desde la base de datos de inmediato
            RefrescarAutosDisponibles();
        }

        // Método auxiliar para darles una apariencia profesional y oscura a tus tablas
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

        // 1. CONTROL DEL PRIMER DGV (Catálogo de disponibles arriba a la derecha)
        private void RefrescarAutosDisponibles()
        {
            try
            {
                DataTable dt = _ventaRepo.ObtenerAutosDisponibles();

                dgvAutosDisponibles.DataSource = null;
                dgvAutosDisponibles.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error crítico al cargar inventario: {ex.Message}", "Error de PostgreSQL");
            }
        }

        // EVENTO: Doble clic sobre el catálogo superior para capturar el vehículo
        private void dgvAutosDisponibles_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvAutosDisponibles.Rows[e.RowIndex];

                // Extraemos los datos basándonos en los alias exactos de tu consulta SQL
                txtIdVehiculo.Text = fila.Cells["ID"].Value.ToString();
                txtModeloAuto.Text = $"{fila.Cells["Marca"].Value} {fila.Cells["Modelo"].Value}";
                txtPrecioAuto.Text = fila.Cells["Precio"].Value.ToString();

                numCantidad.Value = 1;
                txtDescuentoItem.Text = "0.00";
                numCantidad.Focus();
            }
        }

        // BOTÓN: "Agregar al carrito" -> Hace el puente entre el DGV de arriba y el DGV del centro
        private void btnAgregarAlCarrito_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtIdVehiculo.Text.Trim(), out int idAuto) ||
                !decimal.TryParse(txtPrecioAuto.Text.Trim(), out decimal precio))
            {
                MessageBox.Show("Por favor, seleccione primero un vehículo dando doble clic en el catálogo superior.", "Agencia Mendoza", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int cantidad = (int)numCantidad.Value;
            decimal descuentoItem = string.IsNullOrWhiteSpace(txtDescuentoItem.Text) ? 0 : decimal.Parse(txtDescuentoItem.Text.Trim());

            decimal subtotalItem = precio * cantidad;
            decimal totalParcial = subtotalItem - descuentoItem;

            if (totalParcial <= 0)
            {
                MessageBox.Show("El precio neto del vehículo no puede ser menor o igual a cero.", "Validación");
                return;
            }

            // Construimos la entidad del detalle
            Adquisicion item = new Adquisicion
            {
                IdVehiculo = idAuto,
                Cantidad = cantidad,
                Descuento = descuentoItem,
                TotalParcial = totalParcial,
                DescripcionAuto = txtModeloAuto.Text.Trim()
            };

            // Agregamos a la lista en memoria
            _carrito.Add(item);

            // Renderizamos la lista en el DGV central
            ActualizarMatrizCarrito();

            // Limpieza inmediata de los campos de edición
            txtIdVehiculo.Clear();
            txtPrecioAuto.Clear();
            txtModeloAuto.Clear();
            numCantidad.Value = 1;
            txtDescuentoItem.Clear();
        }

        // 2. CONTROL DEL SEGUNDO DGV (Carrito de compras en la franja gris del centro)
        private void ActualizarMatrizCarrito()
        {
            // Rompemos el enlace viejo para forzar el redibujado completo
            dgvCarrito.DataSource = null;
            dgvCarrito.DataSource = _carrito;

            // Ocultamos las columnas relacionales/autocalculadas que no se deben mostrar en la lista visual
            if (dgvCarrito.Columns["FolioVenta"] != null) dgvCarrito.Columns["FolioVenta"].Visible = false;
            if (dgvCarrito.Columns["Contador"] != null) dgvCarrito.Columns["Contador"].Visible = false;

            // Reiniciamos contadores globales para acumular el carrito de forma limpia
            _subtotalAcumulado = 0;
            _descuentoAcumulado = 0;
            _totalGeneral = 0;

            foreach (var item in _carrito)
            {
                _subtotalAcumulado += (item.TotalParcial + item.Descuento);
                _descuentoAcumulado += item.Descuento;
                _totalGeneral += item.TotalParcial;
            }

            // Pintamos los strings calculados dentro de tu cuadro rojo inferior izquierdo
            lblSubtotal.Text = $"Subtotal      {_subtotalAcumulado:C0}";
            lblDescuentos.Text = $"Descuentos   -{_descuentoAcumulado:C0}";
            lblTotal.Text = $"Total         {_totalGeneral:C0}";
        }

        // BOTÓN: "Generar Ticket"
        private void btnCobrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIdCliente.Text) || string.IsNullOrWhiteSpace(txtIdVendedor.Text))
            {
                MessageBox.Show("Los campos de Cliente y Vendedor son obligatorios.", "Caja Mendoza", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_carrito.Count == 0)
            {
                MessageBox.Show("El carrito de compras se encuentra vacío.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // CORRECCIÓN CLAVE: Rompemos la cadena "CLI00004 — García..." para mandar solo el ID de 8 caracteres
                string idClienteLimpio = txtIdCliente.Text.Contains("—") ? txtIdCliente.Text.Split('—')[0].Trim() : txtIdCliente.Text.Trim();
                string idVendedorLimpio = txtIdVendedor.Text.Contains("—") ? txtIdVendedor.Text.Split('—')[0].Trim() : txtIdVendedor.Text.Trim();

                Venta nuevaVenta = new Venta
                {
                    IdClienteVenta = idClienteLimpio,
                    IdVendedorVenta = idVendedorLimpio,
                    Detalles = _carrito
                };

                // Inserción relacional atómica
                _ventaRepo.GuardarVentaCompleta(nuevaVenta);

                // Mostramos el ticket matriz estructurado
                ImprimirTicketEstiloMatriz(nuevaVenta);

                MessageBox.Show($"¡Venta registrada exitosamente!\nFolio Generado por Postgres: {nuevaVenta.FolioVenta}", "Agencia Mendoza", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Reset completo del flujo de caja
                _carrito.Clear();
                dgvCarrito.DataSource = null;

                txtIdCliente.Clear();
                txtIdVendedor.Clear();

                // Reiniciamos el cuadro de totales a ceros
                lblSubtotal.Text = "Subtotal      $0";
                lblDescuentos.Text = "Descuentos   -$0";
                lblTotal.Text = "Total         $0";

                // Refrescamos el catálogo de arriba (el carro vendido ya no saldrá)
                RefrescarAutosDisponibles();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al procesar la venta relacional: {ex.Message}", "PostgreSQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void ImprimirTicketEstiloMatriz(Venta v)
        {
            string html = $@"<!DOCTYPE html>
<html lang=""es"">
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <title>Ticket - Agencia Mendoza</title>
    <style>
        * {{ margin: 0; padding: 0; box-sizing: border-box; }}
        body {{
            font-family: 'Segoe UI', Arial, sans-serif;
            background: #1a1a2e;
            display: flex;
            justify-content: center;
            align-items: center;
            min-height: 100vh;
            padding: 20px;
        }}
        .ticket {{
            background: #fff;
            max-width: 480px;
            width: 100%;
            border-radius: 16px;
            overflow: hidden;
            box-shadow: 0 20px 60px rgba(0,0,0,0.5);
        }}
        .header {{
            background: linear-gradient(135deg, #1a1a2e, #16213e);
            color: #fff;
            padding: 30px 30px 20px;
            text-align: center;
        }}
        .header h1 {{
            font-size: 26px;
            letter-spacing: 3px;
            text-transform: uppercase;
            font-weight: 700;
            margin-bottom: 4px;
        }}
        .header .sub {{
            font-size: 11px;
            opacity: 0.7;
            letter-spacing: 4px;
            text-transform: uppercase;
        }}
        .header .folio {{
            display: inline-block;
            margin-top: 12px;
            background: rgba(255,255,255,0.12);
            padding: 6px 20px;
            border-radius: 20px;
            font-size: 14px;
            font-weight: 600;
        }}
        .divider {{ height: 4px; background: linear-gradient(90deg, #c9a84c, #e8c75a, #c9a84c); }}
        .body {{ padding: 24px 30px; }}
        .info-row {{
            display: flex;
            justify-content: space-between;
            padding: 6px 0;
            border-bottom: 1px dashed #e0e0e0;
            font-size: 13px;
            color: #444;
        }}
        .info-row .label {{ color: #888; text-transform: uppercase; font-size: 11px; letter-spacing: 1px; }}
        .info-row .value {{ font-weight: 600; color: #1a1a2e; }}
        .table-title {{
            font-size: 12px;
            text-transform: uppercase;
            letter-spacing: 2px;
            color: #888;
            margin: 18px 0 8px;
        }}
        table {{ width: 100%; border-collapse: collapse; font-size: 13px; }}
        th {{
            text-align: left;
            padding: 8px 4px;
            border-bottom: 2px solid #1a1a2e;
            font-size: 11px;
            text-transform: uppercase;
            letter-spacing: 1px;
            color: #1a1a2e;
        }}
        td {{ padding: 10px 4px; border-bottom: 1px solid #eee; }}
        .item-desc {{ font-weight: 600; color: #222; }}
        .item-qty {{ text-align: center; color: #666; }}
        .item-price {{ text-align: right; font-weight: 600; }}
        .item-disc {{ text-align: right; font-size: 11px; color: #e74c3c; }}
        .totals {{ margin-top: 16px; padding-top: 12px; border-top: 2px solid #1a1a2e; }}
        .total-row {{
            display: flex;
            justify-content: space-between;
            padding: 4px 0;
            font-size: 13px;
        }}
        .total-row.total {{
            font-size: 18px;
            font-weight: 800;
            color: #1a1a2e;
            padding: 8px 0;
            margin-top: 4px;
            border-top: 2px solid #1a1a2e;
        }}
        .footer {{
            background: #f8f6f0;
            padding: 20px 30px;
            text-align: center;
            font-size: 13px;
            color: #888;
        }}
        .footer strong {{ color: #1a1a2e; }}
    </style>
</head>
<body>
    <div class=""ticket"">
        <div class=""header"">
            <h1>Agencia Mendoza</h1>
            <div class=""sub"">Excelencia Automotriz</div>
            <div class=""folio"">Ticket # {v.FolioVenta:D6}</div>
        </div>
        <div class=""divider""></div>
        <div class=""body"">
            <div class=""info-row"">
                <span class=""label"">Fecha</span>
                <span class=""value"">{DateTime.Now:dd/MM/yyyy}</span>
            </div>
            <div class=""info-row"">
                <span class=""label"">Hora</span>
                <span class=""value"">{DateTime.Now:HH:mm}</span>
            </div>
            <div class=""info-row"">
                <span class=""label"">Cliente</span>
                <span class=""value"">{v.IdClienteVenta}</span>
            </div>
            <div class=""info-row"">
                <span class=""label"">Vendedor</span>
                <span class=""value"">{v.IdVendedorVenta}</span>
            </div>
            <div class=""table-title"">Detalle de la venta</div>
            <table>
                <thead>
                    <tr><th>#</th><th>Descripción</th><th>Cant</th><th>Total</th></tr>
                </thead>
                <tbody>";

            int numRenglon = 1;
            foreach (var d in v.Detalles)
            {
                html += $@"
                    <tr>
                        <td>{numRenglon}</td>
                        <td><span class=""item-desc"">{d.DescripcionAuto}</span></td>
                        <td class=""item-qty"">{d.Cantidad}</td>
                        <td class=""item-price"">${d.TotalParcial:N2}</td>
                    </tr>";
                if (d.Descuento > 0)
                {
                    html += $@"
                    <tr>
                        <td></td>
                        <td colspan=""2"" class=""item-disc"">Descuento</td>
                        <td class=""item-disc"">-${d.Descuento:N2}</td>
                    </tr>";
                }
                numRenglon++;
            }

            html += $@"
                </tbody>
            </table>
            <div class=""totals"">
                <div class=""total-row"">
                    <span>Subtotal</span>
                    <span>${_subtotalAcumulado:N2}</span>
                </div>
                <div class=""total-row"">
                    <span>Descuentos</span>
                    <span>-${_descuentoAcumulado:N2}</span>
                </div>
                <div class=""total-row total"">
                    <span>Total Neto</span>
                    <span>${_totalGeneral:N2}</span>
                </div>
            </div>
        </div>
        <div class=""divider""></div>
        <div class=""footer"">
            ¡Gracias por su adquisición!<br>
            <strong>Agencia Mendoza</strong> — Calidad y Confianza
        </div>
    </div>
</body>
</html>";

            string tempPath = Path.Combine(Path.GetTempPath(), $"Ticket_{v.FolioVenta:D6}_{DateTime.Now:yyyyMMddHHmmss}.html");
            System.IO.File.WriteAllText(tempPath, html);
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = tempPath,
                UseShellExecute = true
            });
        }

        private void FrmCaja_Load_1(object sender, EventArgs e)
        {
            // =================================================================
            // 1. REGISTRO SEGURO EN EL FORMULARIO (Evitar controles huérfanos)
            // =================================================================
            Control[] controles = { dgvAutosDisponibles, dgvCarrito, txtIdVehiculo, txtModeloAuto,
                            txtPrecioAuto, numCantidad, txtDescuentoItem, btnAgregarAlCarrito,
                            btnCobrar, btnCancelar, lblSubtotal, lblDescuentos, lblTotal };

            foreach (var control in controles)
            {
                if (control != null && !this.Controls.Contains(control))
                {
                    this.Controls.Add(control);
                }
            }

            // =================================================================
            // 2. REDIMENSIONAMIENTO RESPONSIVO (PROPIEDAD ANCHOR)
            // =================================================================

            // El catálogo superior se estirará hacia la derecha adaptándose al ancho de la pantalla
            dgvAutosDisponibles.Location = new Point(25, 185);
            dgvAutosDisponibles.Size = new Size(this.ClientSize.Width - 50, 140); // Margen dinámico de 25px a los lados
            dgvAutosDisponibles.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // El carrito de seleccionados también se estira a la derecha
            dgvCarrito.Location = new Point(25, 350);
            dgvCarrito.Size = new Size(this.ClientSize.Width - 50, 140);
            dgvCarrito.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // Los botones se quedan fijos abajo a la izquierda, justo debajo del segundo Grid
            btnAgregarAlCarrito.Location = new Point(25, 510);
            btnAgregarAlCarrito.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            btnCobrar.Location = new Point(165, 510);
            btnCobrar.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            btnCancelar.Location = new Point(305, 510);
            btnCancelar.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // El bloque de totales (Subtotal, Descuentos, Total) se queda pegado ABAJO y a la DERECHA
            lblSubtotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblDescuentos.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            // =================================================================
            // 3. REUBICACIÓN DE CAJAS DE TEXTO (Ajustar los que salían abajo a la izquierda)
            // =================================================================
            // Los colocamos de manera ordenada en una fila justo arriba o abajo de los botones
            int yFilaEdicion = 600; // Ajusta este número si queda muy abajo o colisiona con el cuadro de totales

            txtIdVehiculo.Location = new Point(25, yFilaEdicion);
            txtModeloAuto.Location = new Point(135, yFilaEdicion);
            txtPrecioAuto.Location = new Point(295, yFilaEdicion);
            numCantidad.Location = new Point(415, yFilaEdicion);
            txtDescuentoItem.Location = new Point(485, yFilaEdicion);

            // Los anclamos para que mantengan su posición relativa abajo a la izquierda
            txtIdVehiculo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            txtModeloAuto.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            txtPrecioAuto.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            numCantidad.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            txtDescuentoItem.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // =================================================================
            // 4. FORZAR VISIBILIDAD, CAPAS Y ESTILOS
            // =================================================================
            foreach (var control in controles)
            {
                if (control != null)
                {
                    control.Visible = true;
                    control.Enabled = true;
                    control.BringToFront();
                }
            }

            dgvAutosDisponibles.AutoGenerateColumns = true;
            dgvCarrito.AutoGenerateColumns = true;
            ConfigurarEstiloOscuroGrid(dgvAutosDisponibles);
            ConfigurarEstiloOscuroGrid(dgvCarrito);

            // Carga de la base de datos
            RefrescarAutosDisponibles();

            // 1. Creamos una estructura de tabla con 1 fila y 3 columnas (una para cada botón o espacio)
            TableLayoutPanel panelBotones = new TableLayoutPanel();
            panelBotones.ColumnCount = 3;
            panelBotones.RowCount = 1;

            // 2. Definimos que cada columna ocupe un porcentaje idéntico (33.3% cada una)
            panelBotones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3f));
            panelBotones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3f));
            panelBotones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3f));

            // 3. Posición y comportamiento del contenedor en el formulario
            panelBotones.Location = new Point(35, 500); // Ponlo abajo del segundo dgv
            panelBotones.Size = new Size(580, 50);      // Ancho inicial
            panelBotones.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; // ¡Clave para maximizar!
            panelBotones.BackColor = Color.Transparent;

            // 4. Metemos el contenedor al formulario
            this.Controls.Add(panelBotones);

            // Configurar Botón Agregar
            btnAgregarAlCarrito.Dock = DockStyle.Fill;
            panelBotones.Controls.Add(btnAgregarAlCarrito, 0, 0); // Columna 0, Fila 0

            // Configurar Botón Cobrar
            btnCobrar.Dock = DockStyle.Fill;
            panelBotones.Controls.Add(btnCobrar, 1, 0); // Columna 1, Fila 0

            // Configurar Botón Cancelar
            btnCancelar.Dock = DockStyle.Fill;
            panelBotones.Controls.Add(btnCancelar, 2, 0); // Columna 2, Fila 0

            // Aseguramos que todo el bloque se dibuje al frente
            panelBotones.BringToFront();


        }
    }
}