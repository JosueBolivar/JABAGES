using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JABAGES.Application.DTOs;

namespace JABAGES.Application.Services
{
    public interface IEmpleadoService
    {
        Task<List<EmpleadoDto>> ObtenerTodosAsync();
        Task<EmpleadoDto?> ObtenerPorIdAsync(int id);
        Task<int> CrearAsync(CrearEmpleadoDto dto);
        Task<bool> ActualizarSalarioAsync(int id, decimal nuevoSalario);
        Task<bool> ActualizarAsync(EditarEmpleadoDto dto);
        Task<bool> EliminarAsync(int id);
    }
}
