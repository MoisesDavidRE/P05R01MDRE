using CapaEntidades.Entities;
using CapaNegocios;
using System;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class FrmCamiones : Form
    {
        private N_Camion NegocioCamion = new N_Camion();
        private int IdCamionActual = 0;
        private bool EsNuevo = false;

        public FrmCamiones()
        {
            InitializeComponent();
        }
        private void FrmCamiones_Load(object sender, EventArgs e)
        {
            HabilitarControles(false);
            CargarGrid();
        }
        private void CargarGrid()
        {
            try
            {
                dgvCamiones.DataSource = NegocioCamion.ListarCamiones();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message);
            }
        }
        private void HabilitarControles(bool valor)
        {
            txtMatricula.Enabled = valor;
            cmbTipoCamion.Enabled = valor;
            numModelo.Enabled = valor;
            txtMarca.Enabled = valor;
            numCapacidad.Enabled = valor;
            numKilometraje.Enabled = valor;
            txtUrlFoto.Enabled = valor;
            chkDisponible.Enabled = valor;

            btnGuardar.Enabled = valor;
            btnCancelar.Enabled = valor;

            btnNuevo.Enabled = !valor;
            btnModificar.Enabled = !valor;
            btnEliminar.Enabled = !valor;
            dgvCamiones.Enabled = !valor;
        }
        private void LimpiarControles()
        {
            IdCamionActual = 0;
            txtMatricula.Clear();
            cmbTipoCamion.SelectedIndex = -1;
            numModelo.Value = DateTime.Now.Year;
            txtMarca.Clear();
            numCapacidad.Value = 0;
            numKilometraje.Value = 0;
            txtUrlFoto.Clear();
            chkDisponible.Checked = false;
        }
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarControles();
            HabilitarControles(false);
        }
        private void dgvCamiones_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCamiones.Rows[e.RowIndex];
                IdCamionActual = Convert.ToInt32(row.Cells["IdCamion"].Value);
                txtMatricula.Text = row.Cells["Matricula"].Value?.ToString();
                cmbTipoCamion.Text = row.Cells["TipoCamion"].Value?.ToString();
                numModelo.Value = Convert.ToDecimal(row.Cells["Modelo"].Value);
                txtMarca.Text = row.Cells["Marca"].Value?.ToString();
                numCapacidad.Value = Convert.ToDecimal(row.Cells["Capacidad"].Value);
                numKilometraje.Value = Convert.ToDecimal(row.Cells["Kilometraje"].Value);
                chkDisponible.Checked = Convert.ToBoolean(row.Cells["Disponibilidad"].Value);
                txtUrlFoto.Text = row.Cells["UrlFoto"].Value?.ToString();
            }
        }
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string filtro = cmbFiltrar.Text;
                dgvCamiones.DataSource = NegocioCamion.ListarCamiones();
                
           CargarGrid();
        }
        private void btnNuevo_Click_1(object sender, EventArgs e)
        {
            EsNuevo = true;
            LimpiarControles();
            HabilitarControles(true);
            txtMatricula.Focus();
        }
        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMatricula.Text))
                {
                    MessageBox.Show("La matrícula es obligatoria.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Camion nuevoCamion = new Camion
                {
                    IdCamion = IdCamionActual,
                    Matricula = txtMatricula.Text.Trim(),
                    TipoCamion = cmbTipoCamion.Text,
                    Modelo = Convert.ToInt32(numModelo.Value),
                    Marca = txtMarca.Text.Trim(),
                    Capacidad = Convert.ToInt32(numCapacidad.Value),
                    Kilometraje = Convert.ToDouble(numKilometraje.Value),
                    Disponibilidad = chkDisponible.Checked,
                    UrlFoto = txtUrlFoto.Text.Trim(),
                    FechaRegistro = DateTime.Now
                };

                bool resultado = NegocioCamion.GuardarCamion(nuevoCamion);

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
        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            if (IdCamionActual > 0)
            {
                DialogResult dialogo = MessageBox.Show("¿Está seguro de eliminar este registro?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogo == DialogResult.Yes)
                {
                    try
                    {
                        NegocioCamion.EliminarCamion(IdCamionActual);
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
        private void btnModificar_Click_1(object sender, EventArgs e)
        {
            if (IdCamionActual > 0)
            {
                EsNuevo = false;
                HabilitarControles(true);
                txtMatricula.Enabled = false;
            }
            else
            {
                MessageBox.Show("Seleccione un registro del listado haciendo doble clic.");
            }
        }
    }
}