using System.ComponentModel.DataAnnotations;

namespace JABAGES.Web.Models
{
    public class EmpleadoViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Nombre Completo")]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [Range(1, 10000000)]
        public decimal Salario { get; set; }
    }
}
