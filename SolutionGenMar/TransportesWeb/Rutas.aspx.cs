using CapaEntidades.Entities;
using CapaNegocios;
using System;
using System.Collections.Generic;
using System.Linq;

namespace TransportesWeb
{
    public partial class Rutas : System.Web.UI.Page
    {
        private N_Ruta nRuta = new N_Ruta();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarRutas();
            }
        }

        private void CargarRutas()
        {
            try
            {
                bool? aTiempo = null;
                if (ddlFiltro.SelectedValue == "1") aTiempo = true;
                else if (ddlFiltro.SelectedValue == "2") aTiempo = false;

                List<Ruta> listadoRutas = nRuta.ListarRutas();

                if (aTiempo.HasValue)
                {
                    listadoRutas = listadoRutas.Where(r => r.ATiempo == aTiempo.Value).ToList();
                }

                gvRutas.DataSource = listadoRutas;
                gvRutas.DataBind();

                if (listadoRutas == null || listadoRutas.Count == 0)
                {
                    MostrarMensaje("No se encontraron rutas con el filtro seleccionado", "info");
                }
                else
                {
                    pnlMensaje.Visible = false;
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error al cargar rutas: " + ex.Message, "error");
            }
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            CargarRutas();
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            ddlFiltro.SelectedIndex = 0;
            CargarRutas();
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
                Ruta objRuta = new Ruta
                {
                    IdRuta = int.Parse(hdfIdRuta.Value),
                    IdChofer = int.Parse(txtIdChofer.Text),
                    IdCamion = int.Parse(txtIdCamion.Text),
                    Origen = txtOrigen.Text.Trim(),
                    Destino = txtDestino.Text.Trim(),
                    FechaSalida = DateTime.Parse(txtFechaSalida.Text),
                    ATiempo = chkATiempo.Checked,
                    FechaRegistro = DateTime.Now
                };

                if (!string.IsNullOrEmpty(txtFechaLlegada.Text))
                {
                    objRuta.FechaLlegada = DateTime.Parse(txtFechaLlegada.Text);
                }

                bool resultado = nRuta.GuardarRuta(objRuta);

                if (resultado)
                {
                    MostrarMensaje("Ruta guardada exitosamente.", "info");
                    CambiarVista(false);
                    CargarRutas();
                }
                else
                {
                    MostrarMensaje("No se pudo guardar la ruta.", "error");
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error al guardar: " + ex.Message, "error");
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            CambiarVista(false);
        }

        protected void gvRutas_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            try
            {
                int idRuta = Convert.ToInt32(e.CommandArgument);

                if (e.CommandName == "Editar")
                {
                    List<Ruta> listaRutas = nRuta.ListarRutas();
                    Ruta objRuta = listaRutas.FirstOrDefault(r => r.IdRuta == idRuta);

                    if (objRuta != null)
                    {
                        hdfIdRuta.Value = objRuta.IdRuta.ToString();
                        txtIdChofer.Text = objRuta.IdChofer.ToString();
                        txtIdCamion.Text = objRuta.IdCamion.ToString();
                        txtOrigen.Text = objRuta.Origen;
                        txtDestino.Text = objRuta.Destino;
                        txtFechaSalida.Text = objRuta.FechaSalida.ToString("yyyy-MM-ddTHH:mm");

                        if (objRuta.FechaLlegada != DateTime.MinValue)
                        {
                            txtFechaLlegada.Text = objRuta.FechaLlegada.ToString("yyyy-MM-ddTHH:mm");
                        }
                        else
                        {
                            txtFechaLlegada.Text = string.Empty;
                        }

                        chkATiempo.Checked = objRuta.ATiempo;

                        CambiarVista(true);
                    }
                }
                else if (e.CommandName == "Eliminar")
                {
                    bool resultado = nRuta.EliminarRuta(idRuta);
                    if (resultado)
                    {
                        MostrarMensaje("Ruta eliminada correctamente.", "info");
                        CargarRutas();
                    }
                    else
                    {
                        MostrarMensaje("No se pudo eliminar la ruta.", "error");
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
            hdfIdRuta.Value = "0";
            txtIdChofer.Text = string.Empty;
            txtIdCamion.Text = string.Empty;
            txtOrigen.Text = string.Empty;
            txtDestino.Text = string.Empty;
            txtFechaSalida.Text = string.Empty;
            txtFechaLlegada.Text = string.Empty;
            chkATiempo.Checked = true;
        }

        private void CambiarVista(bool mostrarFormulario)
        {
            pnlListado.Visible = !mostrarFormulario;
            pnlFormulario.Visible = mostrarFormulario;
            pnlMensaje.Visible = false;
        }
    }
}