using System;
using System.Collections.Generic;
using System.Linq;

namespace MDIEstudiantes
{
    public class Estudiante
    {
        public string Carnet { get; set; }
        public string Nombre { get; set; }
        public List<Asignatura> Asignaturas { get; set; } = new List<Asignatura>();

        public double Promedio
        {
            get
            {
                if (Asignaturas.Count == 0) return 0.0;
                return Asignaturas.Average(a => a.Nota);
            }
        }

        public override string ToString()
        {
            return $"{Carnet} - {Nombre}";
        }
    }

    public class Asignatura
    {
        public string Nombre { get; set; }
        public double Nota { get; set; }
    }

    public static class DatosCompartidos
    {
        public static List<Estudiante> Estudiantes { get; } = new List<Estudiante>();

        public static void AddOrUpdate(Estudiante e)
        {
            var existente = Estudiantes.FirstOrDefault(x =>
                string.Equals(x.Carnet, e.Carnet, StringComparison.OrdinalIgnoreCase));

            if (existente != null)
            {
                existente.Nombre = e.Nombre;
                existente.Asignaturas = e.Asignaturas;
            }
            else
            {
                Estudiantes.Add(e);
            }
        }

        public static List<Estudiante> GetTopPromedios(int top = 5)
        {
            return Estudiantes
                .OrderByDescending(s => s.Promedio)
                .Take(top)
                .ToList();
        }
    }
}
