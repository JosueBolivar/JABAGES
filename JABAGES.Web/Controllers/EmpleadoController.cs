using JABAGES.Web.Helpers;
using JABAGES.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace JABAGES.Web.Controllers
{
    public class EmpleadoController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public EmpleadoController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // LISTAR
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("ApiClient");            
            var empleados = await client.GetFromJsonAsync<List<EmpleadoViewModel>>("empleado/obtenertodos");

            return View(empleados);
        }

        // CREATE GET
        public IActionResult Create()
        {
            return View();
        }

        // CREATE POST
        [HttpPost]
        public async Task<IActionResult> Create(EmpleadoViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = _httpClientFactory.CreateClient("ApiClient");
            await client.PostAsJsonAsync("empleado/crear", model);

            ToastHelper.Success(this, "Empleado creado correctamente");
            return RedirectToAction(nameof(Index));
        }

        // EDIT GET
        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");            
            var empleado = await client.GetFromJsonAsync<EmpleadoViewModel>($"empleado/obtenerporid/{id}");
            return View(empleado);
        }

        // EDIT POST
        [HttpPost]
        public async Task<IActionResult> Edit(int id, EmpleadoViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = _httpClientFactory.CreateClient("ApiClient");
            //await client.PutAsJsonAsync($"empleado/{id}?salario={model.Salario}", 10000);
            await client.PutAsJsonAsync($"empleado/editar/{id}", model);

            ToastHelper.Success(this, "Empleado actualizado correctamente");
            return RedirectToAction(nameof(Index));
        }

        // DELETE GET
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var empleado = await client.GetFromJsonAsync<EmpleadoViewModel>($"empleado/{id}");
            return View(empleado);
        }

        // DELETE POST
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            await client.DeleteAsync($"empleado/{id}");

            ToastHelper.Success(this, "Empleado eliminado correctamente");
            return RedirectToAction(nameof(Index));
        }
    }
}
