using EFCoreEmptyControllers.Models;
using EFCoreEmptyControllers.Repository;
using Microsoft.AspNetCore.Mvc;

namespace EFCoreEmptyControllers.Controllers
{
    public class AuthorController : Controller
    {
        private readonly AuthorRepository _repo;

        public AuthorController(AuthorRepository repo)
        {
            _repo = repo;
        }
            
        public async Task<IActionResult> Index()
        {
            
                IEnumerable<Author> authr = await _repo.GetAll();
                return View(authr);
            }

        public async Task<IActionResult> Details(int id)
        {
            Author lsathurs = await _repo.GetById(id);
            return View(lsathurs);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)

        {
            Author lsathurs = await _repo.GetById(id);
            return View(lsathurs);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Author authr)
        {
            await _repo.Edit(id, authr);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Author newauth)
        {
            await _repo.Create(newauth);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            Author auth = await _repo.GetById(id);
            return View(auth);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(Author auth)
        {
            await _repo.Delete(auth);
            return RedirectToAction("Index");
        }
    }
}