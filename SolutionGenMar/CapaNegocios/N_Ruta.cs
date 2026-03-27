using CapaEntidades.Entities;
using System.Collections.Generic;

namespace CapaNegocios
{
    public class N_Ruta
    {
        private CapaDatos.Data.Ruta DataRuta = new CapaDatos.Data.Ruta();
        public List<Ruta> ListarRutas() 
        {
            return DataRuta.ListarRutas();
        }

        public bool GuardarRuta(CapaEntidades.Entities.Ruta ruta) 
        {
            var Resultado = false;
            if (ruta.IdRuta > 0)
            {
                Resultado = DataRuta.ActualizarRuta(ruta);
            }
            else 
            {
                Resultado = DataRuta.InsertarRuta(ruta);
            }
            return Resultado;
        }

        public bool EliminarRuta(int idRuta) 
        {
            return DataRuta.EliminarRuta(idRuta);
        }
    }
}
