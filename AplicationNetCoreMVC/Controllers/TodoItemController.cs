using AplicationNetCoreMVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace AplicationNetCoreMVC.Controllers
{
    public class TodoItemController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly JsonSerializerOptions _jsonOptions;

        public TodoItemController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<IActionResult> Listar()
        {

            var client = _httpClientFactory.CreateClient("MiApiClient");
            var response = client.GetAsync("api/TodoItems").Result;

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var todoItem = JsonSerializer.Deserialize<List<TodoItemModel>>(content, _jsonOptions);
                return View(todoItem);
            }

            return View(new List<TodoItemModel>());
        }

        public IActionResult Guardar()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Guardar(TodoItemModel todoItem)
        {
            var client = _httpClientFactory.CreateClient("MiApiClient");
            var jsonContent = new StringContent(
                JsonSerializer.Serialize(todoItem),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync("api/TodoItems", jsonContent);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Listar");
            }

            return View();
        }

        public async Task<IActionResult> Editar(long id)
        {

            var client = _httpClientFactory.CreateClient("MiApiClient");
            var response = client.GetAsync($"api/TodoItems/{id}").Result;

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var todoItem = JsonSerializer.Deserialize<TodoItemModel>(content, _jsonOptions);
                return View(todoItem);
            }

            return View(new TodoItemModel());

        }

        [HttpPost]
        public async Task<IActionResult> Editar(TodoItemModel todoItemModel)
        {

            var client = _httpClientFactory.CreateClient("MiApiClient");
            var jsonContent = new StringContent(
                JsonSerializer.Serialize(todoItemModel),
                Encoding.UTF8,
                "application/json");

            var response = await client.PutAsync($"api/TodoItems/{todoItemModel.Id}", jsonContent);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Listar");
            }

            return View();
        }

        public async Task<IActionResult> Eliminar(long id)
        {
            var client = _httpClientFactory.CreateClient("MiApiClient");
            var response = client.GetAsync($"api/TodoItems/{id}").Result;

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var todoItem = JsonSerializer.Deserialize<TodoItemModel>(content, _jsonOptions);
                return View(todoItem);
            }

            return View(new TodoItemModel());
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(TodoItemModel todoItemModel)
        {
            var client = _httpClientFactory.CreateClient("MiApiClient");
            var response = await client.DeleteAsync($"api/TodoItems/{todoItemModel.Id}");
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Listar");
            }
            return View();
        }
    }
}
