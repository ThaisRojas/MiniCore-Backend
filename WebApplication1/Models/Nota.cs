using System;

namespace WebApplication1.Models
{
    public class Nota
    {
        public int NotaId { get; set; }
        public decimal NotaValor { get; set; }
        public DateTime Fecha { get; set; }
        public int Progreso { get; set; } 

        // Clave foránea y navegación
        public string IdBanner { get; set; }
        public Alumno? Alumno { get; set; }
    }
}