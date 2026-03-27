using System;
using System.Collections.Generic;
using CapaEntidades.Entities;

namespace CapaNegocios
{
    public class N_Chofer
    {
        private CapaDatos.Data.Chofer DataChofer = new CapaDatos.Data.Chofer();

        public List<Chofer> ListarChoferes(bool? disponibilidad = null)
        {
            return DataChofer.ListarChoferes(disponibilidad);
        }

        public bool GuardarChofer(Chofer chofer)
        {
            if (chofer.IdChofer == 0)
            {
                if (DataChofer.ExisteLicencia(chofer.Licencia))
                    throw new Exception("La licencia ya se encuentra registrada en el sistema.");

                return DataChofer.InsertarChofer(chofer);
            }
            else
            {
                return DataChofer.ActualizarChofer(chofer);
            }
        }

        public bool EliminarChofer(int idChofer)
        {
            return DataChofer.EliminarChofer(idChofer);
        }
    }
}