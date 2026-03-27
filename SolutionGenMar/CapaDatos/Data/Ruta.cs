using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace CapaDatos.Data
{
    public class Ruta
    {
        public List<CapaEntidades.Entities.Ruta> ListarRutas()
        {
            List<CapaEntidades.Entities.Ruta> Rutas = new List<CapaEntidades.Entities.Ruta>();
            using (SqlConnection Connection = Conection.ObtenerConexion())
            {
                SqlCommand Command = new SqlCommand("ListarRutasSP", Connection);
                Command.CommandType = CommandType.StoredProcedure;

                SqlDataReader DataReader = Command.ExecuteReader();
                while (DataReader.Read())
                {
                    Rutas.Add(new CapaEntidades.Entities.Ruta
                    {
                        IdRuta = Convert.ToInt32(DataReader["IdRuta"]),
                        IdChofer = Convert.ToInt32(DataReader["IdChofer"]),
                        IdCamion = Convert.ToInt32(DataReader["IdCamion"]),
                        Origen = DataReader["Origen"].ToString(),
                        Destino = DataReader["Destino"].ToString(),
                        FechaSalida = Convert.ToDateTime(DataReader["FechaSalida"]),
                        FechaLlegada = Convert.ToDateTime(DataReader["FechaLlegada"]),
                        ATiempo = Convert.ToBoolean(DataReader["ATiempo"]),
                        Distancia = Convert.ToDouble(DataReader["Distancia"]),
                        FechaRegistro = Convert.ToDateTime(DataReader["FechaRegistro"])
                    });
                }
            }
            return Rutas;
        }

        public bool InsertarRuta(CapaEntidades.Entities.Ruta ruta)
        {
            using (SqlConnection Connection = Conection.ObtenerConexion())
            {
                SqlCommand Command = new SqlCommand("InsertarRutaSP", Connection);

                Command.CommandType = CommandType.StoredProcedure;

                Command.Parameters.AddWithValue("@IdChofer", ruta.IdChofer);
                Command.Parameters.AddWithValue("@IdCamion", ruta.IdCamion);
                Command.Parameters.AddWithValue("@Origen", ruta.Origen);
                Command.Parameters.AddWithValue("@Destino", ruta.Destino);
                Command.Parameters.AddWithValue("@FechaSalida", ruta.FechaSalida);
                Command.Parameters.AddWithValue("@FechaLlegada", ruta.FechaLlegada);
                Command.Parameters.AddWithValue("@ATiempo", ruta.ATiempo);
                Command.Parameters.AddWithValue("@Distancia", ruta.Distancia);
                Command.Parameters.AddWithValue("@FechaRegistro", ruta.FechaRegistro);

                return Command.ExecuteNonQuery() > 0;
            }
        }

        public bool ActualizarRuta(CapaEntidades.Entities.Ruta ruta)
        {
            using (SqlConnection Connection = Conection.ObtenerConexion())
            {
                SqlCommand Command = new SqlCommand("ActualizarRutaSP", Connection);

                Command.CommandType = CommandType.StoredProcedure;

                Command.Parameters.AddWithValue("@IdRuta", ruta.IdRuta);
                Command.Parameters.AddWithValue("@IdChofer", ruta.IdChofer);
                Command.Parameters.AddWithValue("@IdCamion", ruta.IdCamion);
                Command.Parameters.AddWithValue("@Origen", ruta.Origen);
                Command.Parameters.AddWithValue("@Destino", ruta.Destino);
                Command.Parameters.AddWithValue("@FechaSalida", ruta.FechaSalida);
                Command.Parameters.AddWithValue("@FechaLlegada", ruta.FechaLlegada);
                Command.Parameters.AddWithValue("@ATiempo", ruta.ATiempo);
                Command.Parameters.AddWithValue("@Distancia", ruta.Distancia);
                Command.Parameters.AddWithValue("@FechaRegistro", ruta.FechaRegistro);

                return Command.ExecuteNonQuery() > 0;
            }
        }

        public bool EliminarRuta(int rutaId)
        {
            using (SqlConnection Connection = Conection.ObtenerConexion())
            {
                SqlCommand Command = new SqlCommand("EliminarRutaSP", Connection);

                Command.CommandType = CommandType.StoredProcedure;

                Command.Parameters.AddWithValue("@IdRuta", rutaId);
                return Command.ExecuteNonQuery() > 0;
            }
        }
    }
}
