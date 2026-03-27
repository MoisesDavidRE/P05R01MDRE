using System;

namespace CapaEntidades.Entities
{
    public class Camion
    {
        public int IdCamion { get; set; }
        public string Matricula { get; set; }
        public string TipoCamion { get; set; }
        public int Modelo { get; set; }
        public string Marca { get; set; }
        public int Capacidad { get; set; }
        public double Kilometraje { get; set; }
        public bool Disponibilidad{ get; set; }
        public string UrlFoto { get; set; }
        public DateTime? FechaRegistro { get; set; }
    }
}