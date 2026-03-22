using EjemploOnlineMVC.Models;
using EjemploOnlineMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace EjemploOnlineMVC.Controllers
{
    public class DogsController : Controller
    {
        private readonly DogService _dogService;

        public DogsController(DogService dogService)
        {
            _dogService = dogService;
        }

        // LISTA CON PAGINACIÓN
        public async Task<IActionResult> Index(int page = 1)
        {
            int pageSize = 10;

            var breeds = await _dogService.GetBreedsAsync();

            var totalItems = breeds.Count;

            var paginated = breeds
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            return View(paginated);
        }

        // DETALLE
        public async Task<IActionResult> Details(string id)
        {
            var breeds = await _dogService.GetBreedsAsync();

            var breed = breeds.FirstOrDefault(x => x.Id == id);

            if (breed == null)
                return NotFound();

            return View(breed);
        }
    }
}