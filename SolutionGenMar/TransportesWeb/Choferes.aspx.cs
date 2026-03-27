using CapaEntidades.Entities;
using CapaNegocios;
using System;
using System.Collections.Generic;
using System.Linq;

namespace TransportesWeb
{
    public partial class Choferes : System.Web.UI.Page
    {
        private N_Chofer nChofer = new N_Chofer();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarChoferes();
            }
        }

        private void CargarChoferes()
        {
            try
            {
                bool? disponibilidad = null;
                if (ddlFiltroChoferes.SelectedValue == "1") disponibilidad = true;
                else if (ddlFiltroChoferes.SelectedValue == "2") disponibilidad = false;

                List<Chofer> listadoChoferes = nChofer.ListarChoferes(disponibilidad);

                gvChoferes.DataSource = listadoChoferes;
                gvChoferes.DataBind();

                if (listadoChoferes == null || listadoChoferes.Count == 0)
                {
                    MostrarMensaje("No se encontraron choferes con el filtro seleccionado", "info");
                }
                else
                {
                    pnlMensaje.Visible = false;
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error al cargar choferes: " + ex.Message, "error");
            }
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            CargarChoferes();
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            ddlFiltroChoferes.SelectedIndex = 0;
            CargarChoferes();
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            CambiarVista(true);
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Chofer objChofer = new Chofer
                {
                    IdChofer = int.Parse(hdfIdChofer.Value),
                    Nombre = txtNombre.Text.Trim(),
                    ApPaterno = txtApPaterno.Text.Trim(),
                    ApMaterno = txtApMaterno.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    FechaNacimiento = DateTime.Parse(txtFechaNacimiento.Text),
                    Licencia = txtLicencia.Text.Trim(),
                    Disponibilidad = chkDisponibilidad.Checked,
                    FechaRegistro = DateTime.Now
                };

                bool resultado = nChofer.GuardarChofer(objChofer);

                if (resultado)
                {
                    MostrarMensaje("Chofer guardado exitosamente.", "info");
                    CambiarVista(false);
                    CargarChoferes();
                }
                else
                {
                    MostrarMensaje("No se pudo guardar el chofer.", "error");
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje(ex.Message, "error");
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            CambiarVista(false);
        }

        protected void gvChoferes_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            try
            {
                int idChofer = Convert.ToInt32(e.CommandArgument);

                if (e.CommandName == "Editar")
                {
                    List<Chofer> listaChoferes = nChofer.ListarChoferes();
                    Chofer objChofer = listaChoferes.FirstOrDefault(c => c.IdChofer == idChofer);

                    if (objChofer != null)
                    {
                        hdfIdChofer.Value = objChofer.IdChofer.ToString();
                        txtNombre.Text = objChofer.Nombre;
                        txtApPaterno.Text = objChofer.ApPaterno;
                        txtApMaterno.Text = objChofer.ApMaterno;
                        txtTelefono.Text = objChofer.Telefono;
                        txtFechaNacimiento.Text = objChofer.FechaNacimiento.ToString("yyyy-MM-dd");
                        txtLicencia.Text = objChofer.Licencia;
                        chkDisponibilidad.Checked = objChofer.Disponibilidad;

                        CambiarVista(true);
                    }
                }
                else if (e.CommandName == "Eliminar")
                {
                    bool resultado = nChofer.EliminarChofer(idChofer);
                    if (resultado)
                    {
                        MostrarMensaje("Chofer eliminado correctamente.", "info");
                        CargarChoferes();
                    }
                    else
                    {
                        MostrarMensaje("No se pudo eliminar el chofer.", "error");
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error al procesar la acción: " + ex.Message, "error");
            }
        }

        private void MostrarMensaje(string mensaje, string tipo)
        {
            pnlMensaje.Visible = true;
            lblMensaje.Text = mensaje;
            pnlMensaje.CssClass = "info-mensaje " + tipo;
        }

        private void LimpiarFormulario()
        {
            hdfIdChofer.Value = "0";
            txtNombre.Text = string.Empty;
            txtApPaterno.Text = string.Empty;
            txtApMaterno.Text = string.Empty;
            txtTelefono.Text = string.Empty;
            txtFechaNacimiento.Text = string.Empty;
            txtLicencia.Text = string.Empty;
            chkDisponibilidad.Checked = true;
        }

        private void CambiarVista(bool mostrarFormulario)
        {
            pnlListado.Visible = !mostrarFormulario;
            pnlFormulario.Visible = mostrarFormulario;
            pnlMensaje.Visible = false;
        }
    }
}