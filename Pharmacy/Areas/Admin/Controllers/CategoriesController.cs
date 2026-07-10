using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nest;
using Pharmacy.Models;
using Pharmacy.Repository.Interfaces;

namespace Pharmacy.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class CategoriesController : Controller
    {
        private readonly Repository.Interfaces.IRepository<Categories> _categoryRepository;
        public CategoriesController(Repository.Interfaces.IRepository<Categories> categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        // GET: Admin/Categories
        public IActionResult Index()
        {
            var categories = _categoryRepository.GetAll();
            return View(categories);
        }
        public IActionResult Details(int id)
        {
            var category = _categoryRepository.GetById(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Categories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Categories category)
        {
            if (!ModelState.IsValid)
                return View(category);

            _categoryRepository.Add(category);
            _categoryRepository.Save();

            return RedirectToAction(nameof(Index));
        }
        // ------------------
        [HttpGet]
        // GET: Admin/Categories/Edit/5
        public IActionResult Edit(int id)
        {
            var category = _categoryRepository.GetById(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }
        // POST: Admin/Categories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Categories category)
        {
            if (id != category.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(category);
            }

            _categoryRepository.Update(category);
            _categoryRepository.Save();

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var category = _categoryRepository.GetById(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, Categories category)
        {
            if (id != category.Id)
            {
                return NotFound();
            }

           _categoryRepository.DeleteById(category);
            _categoryRepository.Save();
            return RedirectToAction(nameof(Index));
        }
    }
}
