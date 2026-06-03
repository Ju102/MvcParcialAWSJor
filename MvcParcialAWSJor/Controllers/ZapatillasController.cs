using Microsoft.AspNetCore.Mvc;
using MvcParcialAWSJor.Models;
using MvcParcialAWSJor.Repositories;
using MvcParcialAWSJor.Helpers;
using System.Threading.Tasks;

namespace MvcParcialAWSJor.Controllers
{
    public class ZapatillasController : Controller
    {
        private readonly RepositoryZapatillas repo;
        private readonly HelperS3 helperS3;

        public ZapatillasController(RepositoryZapatillas repo, HelperS3 helperS3)
        {
            this.repo = repo;
            this.helperS3 = helperS3;
        }

        public async Task<IActionResult> Index()
        {
            List<Zapatilla> zapatillas = await this.repo.GetZapatillasAsync();

            return View(zapatillas);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(string nombre, string descripcion, IFormFile imagen)
        {
            if (imagen == null || imagen.Length == 0)
            {
                return BadRequest("La imagen es requerida");
            }

            string imageUrl;
            using (var stream = imagen.OpenReadStream())
            {
                await helperS3.UploadImageAsync(stream, imagen.FileName);
            }

            Zapatilla zapatilla = new Zapatilla
            {
                Nombre = nombre,
                Descripcion = descripcion,
                Imagen = imagen.FileName
            };

            await this.repo.CreateZapatilla(zapatilla);

            return RedirectToAction("Index");
        }
    }
}
