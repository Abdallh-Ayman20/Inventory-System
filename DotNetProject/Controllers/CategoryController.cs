using BL;
using Microsoft.AspNetCore.Mvc;
using Models;

namespace DotNetProject.Controllers
{
    public class CategoryController : Controller
    {
        ICategory clsCategory;
        public CategoryController(ICategory categorey)
        {
            clsCategory = categorey;
        }
        public IActionResult Index()
        {
            var categories = clsCategory.GetAll();
            return View(categories);
        }
        public IActionResult Details(int id)
        {
            var category = clsCategory.GetById(id);
            return View(category);
        }
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return View(new Category());
            }
            else
            {
                var category = clsCategory.GetById(Convert.ToInt32(id));
                return View(category);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]//for client side validation
        public IActionResult Save(Category category)
        {
           
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("", "All fields Required");
                return View("Edit", category);
            }
            clsCategory.Save(category);
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            //to remove data from database
            clsCategory.Delete(id);
            return RedirectToAction("Index");
        }
        
    }
}
