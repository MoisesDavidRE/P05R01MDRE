using System;
using System.Collections.Generic;
using CapaEntidades.Entities;

namespace CapaNegocios
{
    public class N_Camion
    {
        private CapaDatos.Data.Camion dataCamion = new CapaDatos.Data.Camion();

        public List<Camion> ListarCamiones()
        {
            return dataCamion.ListarCamiones();
        }

        public bool GuardarCamion(Camion camion)
        {
            if (camion.IdCamion == 0)
            {
                if (dataCamion.ExisteMatricula(camion.Matricula))
                    throw new Exception("La matrícula ya se encuentra registrada en el sistema.");

                return dataCamion.InsertarCamion(camion);
            }
            else
            {
                return dataCamion.ActualizarCamion(camion);
            }
        }   

        public bool EliminarCamion(int idCamion)
        {
            return dataCamion.EliminarCamion(idCamion);
        }

        public Camion ObtenerCamionPorID(int idCamion)
        {
            return dataCamion.ObtenerCamionPorID(idCamion);
        }
    }
}