using CapaEntidades;
using CapaEntidades.Entities;
using CapaNegocios;
using System;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class FrmRutas : Form
    {
        private N_Ruta NegocioRuta = new N_Ruta();
        private int IdRutaActual = 0;
        private bool EsNuevo = false;

        public FrmRutas()
        {
            InitializeComponent();
        }

        private void FrmRutas_Load(object sender, EventArgs e)
        {
            HabilitarControles(false);
            CargarGrid();
        }

        private void CargarGrid()
        {
            try
            {
                dgvRutas.DataSource = NegocioRuta.ListarRutas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message);
            }
        }

        private void HabilitarControles(bool valor)
        {
            txtIdChofer.Enabled = valor;
            txtIdCamion_Ruta.Enabled = valor;
            txtDistancia.Enabled = valor;
            txtOrigen.Enabled = valor;
            txtDestino.Enabled = valor;
            dateFechaSalida.Enabled = valor;
            dateFechaLlegada.Enabled = valor;
            checkATiempo.Enabled = valor;

            btnGuardar.Enabled = valor;
            btnCancelar.Enabled = valor;

            btnNuevo.Enabled = !valor;
            btnModificar.Enabled = !valor;
            btnEliminar.Enabled = !valor;
            dgvRutas.Enabled = !valor;
        }

        private void LimpiarControles()
        {
            IdRutaActual = 0;
            txtIdChofer.Clear();
            txtIdCamion_Ruta.Clear();
            txtDistancia.Clear();
            txtOrigen.Clear();
            txtDestino.Clear();
            dateFechaSalida.Value = DateTime.Now;
            dateFechaLlegada.Value = DateTime.Now;
            checkATiempo.Checked = false;
        }
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarControles();
            HabilitarControles(false);
        }
        private void dgvRutas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvRutas.Rows[e.RowIndex];
                IdRutaActual = Convert.ToInt32(row.Cells["IdRuta"].Value);
                txtIdChofer.Text = row.Cells["IdChofer"].Value?.ToString();
                txtIdCamion_Ruta.Text = row.Cells["IdCamion"].Value?.ToString();
                txtDistancia.Text = row.Cells["Distancia"].Value?.ToString();
                txtOrigen.Text = row.Cells["Origen"].Value?.ToString();
                txtDestino.Text = row.Cells["Destino"].Value?.ToString();
                dateFechaSalida.Value = Convert.ToDateTime(row.Cells["FechaSalida"].Value);
                dateFechaLlegada.Value = Convert.ToDateTime(row.Cells["FechaLlegada"].Value);
                checkATiempo.Checked = Convert.ToBoolean(row.Cells["ATiempo"].Value);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarGrid();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            EsNuevo = true;
            LimpiarControles();
            HabilitarControles(true);
            txtOrigen.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtOrigen.Text) || string.IsNullOrWhiteSpace(txtDestino.Text))
                {
                    MessageBox.Show("El origen y el destino son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Ruta nuevaRuta = new Ruta
                {
                    IdRuta = IdRutaActual,
                    IdCamion = Convert.ToInt32(txtIdCamion_Ruta.Text),
                    IdChofer = Convert.ToInt32(txtIdChofer.Text),
                    Distancia = Convert.ToDouble(txtDistancia.Text),
                    Origen = txtOrigen.Text.Trim(),
                    Destino = txtDestino.Text.Trim(),
                    FechaSalida = dateFechaSalida.Value,
                    FechaLlegada = dateFechaLlegada.Value,
                    ATiempo = checkATiempo.Checked,
                    FechaRegistro = DateTime.UtcNow
                };

                bool resultado = NegocioRuta.GuardarRuta(nuevaRuta);

                if (resultado)
                {
                    MessageBox.Show("Operación realizada con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarControles();
                    HabilitarControles(false);
                    CargarGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Aviso del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (IdRutaActual > 0)
            {
                DialogResult dialogo = MessageBox.Show("¿Está seguro de eliminar este registro?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogo == DialogResult.Yes)
                {
                    try
                    {
                        NegocioRuta.EliminarRuta(IdRutaActual);
                        LimpiarControles();
                        CargarGrid();
                        MessageBox.Show("Registro eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al eliminar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione un registro del listado haciendo doble clic.");
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (IdRutaActual > 0)
            {
                EsNuevo = false;
                HabilitarControles(true);
            }
            else
            {
                MessageBox.Show("Seleccione un registro del listado haciendo doble clic.");
            }
        }
    }
}