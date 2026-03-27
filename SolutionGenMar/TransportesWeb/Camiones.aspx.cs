using CapaEntidades.Entities;
using CapaNegocios;
using System;
using System.Collections.Generic;
using System.Linq;

namespace TransportesWeb
{
    public partial class Camiones : System.Web.UI.Page
    {
        private N_Camion N_Camion = new N_Camion();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarCamiones();
            }
        }

        private void CargarCamiones()
        {
            try
            {
                bool? disponibilidad = null;
                if (ddlFiltro.SelectedValue == "1") disponibilidad = true;
                else if (ddlFiltro.SelectedValue == "2") disponibilidad = false;

                List<Camion> listadoCamiones = N_Camion.ListarCamiones();

                if (disponibilidad.HasValue)
                {
                    listadoCamiones = listadoCamiones.Where(c => c.Disponibilidad == disponibilidad.Value).ToList();
                }

                gvCamiones.DataSource = listadoCamiones;
                gvCamiones.DataBind();

                if (listadoCamiones == null || listadoCamiones.Count == 0)
                {
                    MostrarMensaje("No se encontraron camiones con el filtro seleccionado", "info");
                }
                else
                {
                    pnlMensaje.Visible = false;
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error al cargar camiones: " + ex.Message, "error");
            }
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            CargarCamiones();
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            ddlFiltro.SelectedIndex = 0;
            CargarCamiones();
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
                Camion objCamion = new Camion
                {
                    IdCamion = int.Parse(hdfIdCamion.Value),
                    Matricula = txtMatricula.Text.Trim(),
                    TipoCamion = txtTipo.Text.Trim(),
                    Marca = txtMarca.Text.Trim(),
                    Modelo = int.Parse(txtModelo.Text.Trim()),
                    Capacidad = int.Parse(txtCapacidad.Text),
                    Kilometraje = double.Parse(txtKilometraje.Text),
                    Disponibilidad = chkDisponibilidad.Checked
                };

                bool resultado = N_Camion.GuardarCamion(objCamion);

                if (resultado)
                {
                    MostrarMensaje("Camión guardado exitosamente.", "info ");
                    CambiarVista(false);
                    CargarCamiones();
                }
                else
                {
                    MostrarMensaje("No se pudo guardar el camión.", "error ");
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error al guardar: " + ex.Message, "error ");
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            CambiarVista(false);
        }

        protected void gvCamiones_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            try
            {
                int idCamion = Convert.ToInt32(e.CommandArgument);

                if (e.CommandName == "Editar")
                {
                    Camion objCamion = N_Camion.ObtenerCamionPorID(idCamion);
                    if (objCamion != null)
                    {
                        hdfIdCamion.Value = objCamion.IdCamion.ToString();
                        txtMatricula.Text = objCamion.Matricula;
                        txtTipo.Text = objCamion.TipoCamion;
                        txtMarca.Text = objCamion.Marca;
                        txtModelo.Text = objCamion.Modelo.ToString();
                        txtCapacidad.Text = objCamion.Capacidad.ToString();
                        txtKilometraje.Text = objCamion.Kilometraje.ToString();
                        chkDisponibilidad.Checked = objCamion.Disponibilidad;
                        

                        CambiarVista(true);
                    }
                }
                else if (e.CommandName == "Eliminar")
                {
                    bool resultado = N_Camion.EliminarCamion(idCamion);
                    if (resultado)
                    {
                        MostrarMensaje("Camión eliminado correctamente.", "info ");
                        CargarCamiones();
                    }
                    else
                    {
                        MostrarMensaje("No se pudo eliminar el camión.", "error ");
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error al procesar la acción: " + ex.Message, "error ");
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
            hdfIdCamion.Value = "0";
            txtMatricula.Text = string.Empty;
            txtTipo.Text = string.Empty;
            txtMarca.Text = string.Empty;
            txtModelo.Text = string.Empty;
            txtCapacidad.Text = string.Empty;
            txtKilometraje.Text = string.Empty;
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