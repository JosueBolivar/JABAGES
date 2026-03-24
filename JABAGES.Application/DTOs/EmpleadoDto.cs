using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JABAGES.Application.DTOs
{
    public class EmpleadoDto
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public decimal Salario { get; set; }
    }
}
