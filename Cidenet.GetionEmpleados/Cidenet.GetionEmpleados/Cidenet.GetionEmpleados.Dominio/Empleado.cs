using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cidenet.GetionEmpleados.Dominio
{
    public class Empleado
    {
        public int Id { get; set; }
        public string PrimerApellido { get; set; }
        public string SegundoApellido { get; set; }
        public string PrimerNombre { get; set; }
        public string OtrosNombres { get; set; }
        public Pais Pais { get; set; }
        public TipoIdentificacion TpIdentificacion { get; set; }
        public string NumeroIdentificacion { get; set; }
        public Area Area { get; set; }
        public string Correo { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime FechaRegistro { get; set; }
        public DateTime? FechaEdicion { get; set; }
        public string Estado { get; set; }
    }
}
