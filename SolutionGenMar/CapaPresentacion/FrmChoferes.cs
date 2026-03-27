using CapaEntidades.Entities;
using CapaNegocios;
using System;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class FrmChoferes : Form
    {
        private N_Chofer NegocioChofer = new N_Chofer();
        private bool EsNuevo = false;
        private int IdChoferActual = 0;

        public FrmChoferes()
        {
            InitializeComponent();
        }
        private void CargarGrid()
        {
            try
            {
                dgvChoferes.DataSource = NegocioChofer.ListarChoferes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message);
            }
        }
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            EsNuevo = true;
            LimpiarControles();
            HabilitarControles(true);
            txtNombre.Focus();
        }
        private void HabilitarControles(bool valor)
        {
            txtNombre.Enabled = valor;
            txtApPaterno.Enabled = valor;
            txtApMaterno.Enabled = valor;
            txtTelefono.Enabled = valor;
            dateFechaNacimiento.Enabled = valor;
            txtLicencia.Enabled = valor;
            txtUrlFoto.Enabled = valor;
            chkDisponible.Enabled = valor;

            btnGuardar.Enabled = valor;
            btnCancelar.Enabled = valor;

            btnNuevo.Enabled = !valor;
            btnModificar.Enabled = !valor;
            btnEliminar.Enabled = !valor;
            dgvChoferes.Enabled = !valor;
        }
        private void LimpiarControles()
        {
            IdChoferActual = 0;
            txtNombre.Clear();
            txtApPaterno.Clear();
            txtApMaterno.Clear();
            txtTelefono.Clear();
            txtLicencia.Clear();
            dateFechaNacimiento.Value = DateTime.Now;
            txtUrlFoto.Clear();
            chkDisponible.Checked = false;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarControles();
            HabilitarControles(false);
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string filtro = cmbFiltrar.Text;
            dgvChoferes.DataSource = NegocioChofer.ListarChoferes();

            CargarGrid();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("El nombre es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Chofer NuevoChofer = new Chofer
                {
                    IdChofer = IdChoferActual,
                    Nombre = txtNombre.Text.Trim(),
                    ApPaterno = txtApPaterno.Text.Trim(),
                    ApMaterno = txtApMaterno.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    FechaNacimiento = Convert.ToDateTime(dateFechaNacimiento.Value),
                    Licencia = txtLicencia.Text.Trim(),
                    Disponibilidad = chkDisponible.Checked,
                    UrlFoto = txtUrlFoto.Text.Trim(),
                    FechaRegistro = DateTime.Now
                };

                bool resultado = NegocioChofer.GuardarChofer(NuevoChofer);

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
            if (IdChoferActual > 0)
            {
                DialogResult dialogo = MessageBox.Show("¿Está seguro de eliminar este registro?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogo == DialogResult.Yes)
                {
                    try
                    {
                        NegocioChofer.EliminarChofer(IdChoferActual);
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
        private void FrmChoferes_Load(object sender, EventArgs e)
        {
            HabilitarControles(false);
            CargarGrid();
        }
        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (IdChoferActual > 0)
            {
                EsNuevo = false;
                HabilitarControles(true);
                txtNombre.Enabled = false;
            }
            else
            {
                MessageBox.Show("Seleccione un registro del listado haciendo doble clic.");
            }
        }
        private void dgvCamiones_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvChoferes.Rows[e.RowIndex];
                IdChoferActual = Convert.ToInt32(row.Cells["IdChofer"].Value);
                txtNombre.Text = row.Cells["Nombre"].Value?.ToString();
                txtApPaterno.Text = row.Cells["ApPaterno"].Value?.ToString();
                txtApMaterno.Text = row.Cells["ApMaterno"].Value?.ToString();
                txtTelefono.Text = row.Cells["Telefono"].Value?.ToString();
                dateFechaNacimiento.Value = Convert.ToDateTime(row.Cells["FechaNacimiento"].Value);
                txtLicencia.Text = row.Cells["Licencia"].Value?.ToString();
                chkDisponible.Checked = Convert.ToBoolean(row.Cells["Disponibilidad"].Value);
                txtUrlFoto.Text = row.Cells["UrlFoto"].Value?.ToString();
            }
        }
    }
}
