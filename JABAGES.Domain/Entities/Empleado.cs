using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JABAGES.Domain.Entities
{
    public class Empleado
    {
        public int Id { get; private set; }

        public string Nombre { get; set; }

        public decimal Salario { get; set; }

        // Constructor principal
        public Empleado(string nombre, decimal salario)
        {
            Nombre = nombre;
            Salario = salario;
        }

        // Método de dominio (regla de negocio)
        public void ActualizarSalario(decimal nuevoSalario)
        {
            if (nuevoSalario <= 0)
                throw new ArgumentException("El salario debe ser mayor a cero.");

            Salario = nuevoSalario;
        }

        // Método de dominio (regla de negocio)
        public void Actualizar(int perfil)
        {
            if (perfil < 0)
                throw new ArgumentException("El perfil no es válido.");

            //Agregar lógica para actualizar el perfil del empleado según el valor de
            //Perfil = perfil;
        }

        // Constructor vacío requerido por EF
        protected Empleado() { }
    }
}
