using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JABAGES.Application.DTOs;
using JABAGES.Application.Interfaces;
using JABAGES.Domain.Entities;

namespace JABAGES.Application.Services
{
    public class EmpleadoService : IEmpleadoService
    {
        private readonly IEmpleadoRepository _repository;
        public EmpleadoService(IEmpleadoRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<EmpleadoDto>> ObtenerTodosAsync()
        {
            var empleados = await _repository.ObtenerTodosAsync();

            return empleados.Select(e => new EmpleadoDto
            {
                Id = e.Id,
                Nombre = e.Nombre,
                Salario = e.Salario
            }).ToList();
        }

        public async Task<EmpleadoDto?> ObtenerPorIdAsync(int id)
        {
            var empleado = await _repository.ObtenerPorIdAsync(id);

            if (empleado == null)
                return null;

            return new EmpleadoDto
            {
                Id = empleado.Id,
                Nombre = empleado.Nombre,
                Salario = empleado.Salario
            };
        }
        public async Task<int> CrearAsync(CrearEmpleadoDto dto)
        {
            var empleado = new Empleado(dto.Nombre, dto.Salario);

            await _repository.AgregarAsync(empleado);

            return empleado.Id;
        }

        public async Task<bool> ActualizarSalarioAsync(int id, decimal nuevoSalario)
        {
            var empleado = await _repository.ObtenerPorIdAsync(id);

            if (empleado == null)
                return false;

            empleado.ActualizarSalario(nuevoSalario);

            await _repository.ActualizarAsync(empleado);

            return true;
        }

        public async Task<bool> ActualizarAsync(EditarEmpleadoDto dto)
        {
            var empleado = await _repository.ObtenerPorIdAsync(dto.Id);

            if (empleado == null)
                return false;

            empleado.Actualizar(dto.PerfilId);

            empleado.Nombre = dto.Nombre;
            empleado.Salario = dto.Salario;

            await _repository.ActualizarAsync(empleado);

            return true;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var empleado = await _repository.ObtenerPorIdAsync(id);

            if (empleado == null)
                return false;

            await _repository.EliminarAsync(id);

            return true;
        }
    }
}
