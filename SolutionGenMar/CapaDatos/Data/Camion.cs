using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace CapaDatos.Data
{
    public class Camion
    {
        public List<CapaEntidades.Entities.Camion> ListarCamiones() 
        {
            List <CapaEntidades.Entities.Camion> Camiones = new List<CapaEntidades.Entities.Camion>();
            using (SqlConnection Connection = Conection.ObtenerConexion())
            {
                SqlCommand Command = new SqlCommand("ListarCamionesSP", Connection);
                Command.CommandType = CommandType.StoredProcedure;

                //if (disponibilidad.HasValue)
                //    Command.Parameters.AddWithValue("@Disponibilidad", disponibilidad.Value);
                //else
                //    Command.Parameters.AddWithValue("@Disponibilidad", DBNull.Value);

                SqlDataReader DataReader = Command.ExecuteReader();
                while (DataReader.Read()) 
                {
                    Camiones.Add(new CapaEntidades.Entities.Camion
                    {
                        IdCamion = Convert.ToInt32(DataReader["IdCamion"]),
                        Matricula = DataReader["Matricula"].ToString(),
                        TipoCamion = DataReader["TipoCamion"].ToString(),
                        Modelo = Convert.ToInt32(DataReader["Modelo"]),
                        Marca = DataReader["Marca"].ToString(),
                        Capacidad = Convert.ToInt32(DataReader["Capacidad"]),
                        Kilometraje = Convert.ToDouble(DataReader["Kilometraje"]),
                        Disponibilidad = Convert.ToBoolean(DataReader["Disponibilidad"]),
                        UrlFoto = DataReader["UrlFoto"].ToString(),
                    });
                }
            }
            return Camiones;
        }

        public bool InsertarCamion(CapaEntidades.Entities.Camion camion) 
        {
            using (SqlConnection Connection = Conection.ObtenerConexion()) 
            {
                SqlCommand Command = new SqlCommand("InsertarCamionesSP", Connection);

                Command.CommandType = CommandType.StoredProcedure;

                Command.Parameters.AddWithValue("@Matricula", camion.Matricula);
                Command.Parameters.AddWithValue("@TipoCamion", camion.TipoCamion);
                Command.Parameters.AddWithValue("@Modelo", camion.Modelo);
                Command.Parameters.AddWithValue("@Marca", camion.Marca);
                Command.Parameters.AddWithValue("@Capacidad", camion.Capacidad);
                Command.Parameters.AddWithValue("@Kilometraje", camion.Kilometraje);
                Command.Parameters.AddWithValue("@Disponibilidad", camion.Disponibilidad);
                Command.Parameters.AddWithValue("@UrlFoto", string.IsNullOrEmpty(camion.UrlFoto) ? (object) DBNull.Value : camion.UrlFoto);
                //Command.Parameters.AddWithValue("@FechaRegistro", camion.FechaRegistro);

                return Command.ExecuteNonQuery() > 0;
            }
        }

        public bool ActualizarCamion (CapaEntidades.Entities.Camion camion)
        {
            using (SqlConnection Connection = Conection.ObtenerConexion())
            {
                SqlCommand Command = new SqlCommand("ActualizarCamionesSP", Connection);

                Command.CommandType = CommandType.StoredProcedure;

                Command.Parameters.AddWithValue("@IdCamion", camion.IdCamion);
                Command.Parameters.AddWithValue("@Matricula", camion.Matricula);
                Command.Parameters.AddWithValue("@TipoCamion", camion.TipoCamion);
                Command.Parameters.AddWithValue("@Modelo", camion.Modelo);
                Command.Parameters.AddWithValue("@Marca", camion.Marca);
                Command.Parameters.AddWithValue("@Capacidad", camion.Capacidad);
                Command.Parameters.AddWithValue("@Kilometraje", camion.Kilometraje);
                Command.Parameters.AddWithValue("@Disponibilidad", camion.Disponibilidad);
                Command.Parameters.AddWithValue("@UrlFoto", string.IsNullOrEmpty(camion.UrlFoto) ? (object)DBNull.Value : camion.UrlFoto);

                return Command.ExecuteNonQuery() > 0;
            }
        }

        public bool EliminarCamion(int camionId)
        {
            using (SqlConnection Connection = Conection.ObtenerConexion())
            {
                SqlCommand Command = new SqlCommand("EliminarCamionesSP", Connection);

                Command.CommandType = CommandType.StoredProcedure;

                Command.Parameters.AddWithValue("@IdCamion", camionId);
                return Command.ExecuteNonQuery() > 0;
            }
        }

        public bool ExisteMatricula(string matricula)
        {
            using (SqlConnection Connection = Conection.ObtenerConexion())
            {
                SqlCommand Command = new SqlCommand("Existe_Matricula", Connection);

                Command.CommandType = CommandType.StoredProcedure;

                Command.Parameters.AddWithValue("@Matricula", matricula);

                int Resultado = Convert.ToInt32(Command.ExecuteScalar());
                return Resultado > 0;
            }
        }

        public CapaEntidades.Entities.Camion ObtenerCamionPorID(int idCamion)
        {
            using (SqlConnection Connection = Conection.ObtenerConexion())
            {
                SqlCommand Command = new SqlCommand("Obtener_Camion_ID", Connection);

                Command.CommandType = CommandType.StoredProcedure;

                Command.Parameters.AddWithValue("@IdCamion", idCamion);

                SqlDataReader DataReader = Command.ExecuteReader();
                if (DataReader.Read()) 
                {
                    return new CapaEntidades.Entities.Camion
                    {
                        IdCamion = Convert.ToInt32(DataReader["IdCamion"]),
                        Matricula = DataReader["Matricula"].ToString(),
                        TipoCamion = DataReader["TipoCamion"].ToString(),
                        Modelo = Convert.ToInt32(DataReader["Modelo"]),
                        Marca = DataReader["Marca"].ToString(),
                        Capacidad = Convert.ToInt32(DataReader["Capacidad"]),
                        Kilometraje = Convert.ToDouble(DataReader["Kilometraje"]),
                        Disponibilidad = Convert.ToBoolean(DataReader["Disponibilidad"]),
                        UrlFoto = DataReader["UrlFoto"].ToString()
                    };
                }
                return null;
            }
        }
    }
}
