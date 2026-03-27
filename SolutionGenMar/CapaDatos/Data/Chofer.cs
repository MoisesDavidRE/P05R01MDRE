using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace CapaDatos.Data
{
    public class Chofer
    {
        public List<CapaEntidades.Entities.Chofer> ListarChoferes(bool? disponibilidad = null)
        {
            List<CapaEntidades.Entities.Chofer> Choferes = new List<CapaEntidades.Entities.Chofer>();
            using (SqlConnection Connection = Conection.ObtenerConexion())
            {
                SqlCommand Command = new SqlCommand("ListarChoferSP", Connection);
                Command.CommandType = CommandType.StoredProcedure;

                //if (disponibilidad.HasValue)
                //    Command.Parameters.AddWithValue("@Disponibilidad", disponibilidad.Value);
                //else
                //    Command.Parameters.AddWithValue("@Disponibilidad", DBNull.Value);

                SqlDataReader DataReader = Command.ExecuteReader();
                while (DataReader.Read())
                {
                    Choferes.Add(new CapaEntidades.Entities.Chofer
                    {
                        IdChofer = Convert.ToInt32(DataReader["IdChofer"]),
                        Nombre = DataReader["Nombre"].ToString(),
                        ApPaterno= DataReader["ApPaterno"].ToString(),
                        ApMaterno = DataReader["ApMaterno"].ToString(),
                        Telefono = DataReader["Telefono"].ToString(),
                        FechaNacimiento = Convert.ToDateTime(DataReader["FechaNacimiento"]),
                        Licencia = DataReader["Licencia"].ToString(),
                        UrlFoto = DataReader["UrlFoto"].ToString(),
                        Disponibilidad = Convert.ToBoolean(DataReader["Disponibilidad"]),
                        FechaRegistro = Convert.ToDateTime(DataReader["FechaRegistro"])
                    });
                }
            }
            return Choferes;
        }

        public bool InsertarChofer(CapaEntidades.Entities.Chofer chofer)
        {
            using (SqlConnection Connection = Conection.ObtenerConexion())
            {
                SqlCommand Command = new SqlCommand("InsertarChoferSP", Connection);

                Command.CommandType = CommandType.StoredProcedure;

                Command.Parameters.AddWithValue("@Nombre", chofer.Nombre);
                Command.Parameters.AddWithValue("@ApPaterno", chofer.ApPaterno);
                Command.Parameters.AddWithValue("@ApMaterno", chofer.ApMaterno);
                Command.Parameters.AddWithValue("@Telefono", chofer.Telefono);
                Command.Parameters.AddWithValue("@FechaNacimiento", chofer.FechaNacimiento);
                Command.Parameters.AddWithValue("@Licencia", chofer.Licencia);
                Command.Parameters.AddWithValue("@UrlFoto", string.IsNullOrEmpty(chofer.UrlFoto) ? (object)DBNull.Value : chofer.UrlFoto);
                Command.Parameters.AddWithValue("@Disponibilidad", chofer.Disponibilidad);
                Command.Parameters.AddWithValue("@FechaRegistro", chofer.FechaRegistro);

                return Command.ExecuteNonQuery() > 0;
            }
        }

        public bool ActualizarChofer(CapaEntidades.Entities.Chofer chofer)
        {
            using (SqlConnection Connection = Conection.ObtenerConexion())
            {
                SqlCommand Command = new SqlCommand("ActualizarChoferesSP", Connection);

                Command.CommandType = CommandType.StoredProcedure;

                Command.Parameters.AddWithValue("@IdChofer", chofer.IdChofer);
                Command.Parameters.AddWithValue("@Nombre", chofer.Nombre);
                Command.Parameters.AddWithValue("@ApPaterno", chofer.ApPaterno);
                Command.Parameters.AddWithValue("@ApMaterno", chofer.ApMaterno);
                Command.Parameters.AddWithValue("@Telefono", chofer.Telefono);
                Command.Parameters.AddWithValue("@FechaNacimiento", chofer.FechaNacimiento);
                Command.Parameters.AddWithValue("@Licencia", chofer.Licencia);
                Command.Parameters.AddWithValue("@UrlFoto", string.IsNullOrEmpty(chofer.UrlFoto) ? (object)DBNull.Value : chofer.UrlFoto);
                Command.Parameters.AddWithValue("@Disponibilidad", chofer.Disponibilidad);
                Command.Parameters.AddWithValue("@FechaRegistro", chofer.FechaRegistro);

                return Command.ExecuteNonQuery() > 0;
            }
        }

        public bool EliminarChofer(int choferId)
        {
            using (SqlConnection Connection = Conection.ObtenerConexion())
            {
                SqlCommand Command = new SqlCommand("EliminarChoferesSP", Connection);

                Command.CommandType = CommandType.StoredProcedure;

                Command.Parameters.AddWithValue("@IdChofer", choferId);
                return Command.ExecuteNonQuery() > 0;
            }
        }

        public bool ExisteLicencia(string licencia)
        {
            using (SqlConnection Connection = Conection.ObtenerConexion())
            {
                SqlCommand Command = new SqlCommand("Existe_Licencia", Connection);

                Command.CommandType = CommandType.StoredProcedure;

                Command.Parameters.AddWithValue("@Licencia", licencia);

                int Resultado = Convert.ToInt32(Command.ExecuteScalar());
                return Resultado > 0;
            }
        }
    }
}
