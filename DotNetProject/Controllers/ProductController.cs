using BL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Models;

namespace DotNetProject.Controllers
{
    public class ProductController : Controller
    {
        IProduct clsProduct;
        ICategory clsCategory;
        public ProductController(IProduct product, ICategory clsCategory)
        {
            clsProduct = product;
            this.clsCategory = clsCategory;
        }
        public IActionResult Index()
        {
            var products = clsProduct.GetAll();
            return View(products);
        }
        public IActionResult Details(int id)
        {
            var customer = clsProduct.GetById(id);
            return View(customer);
        }
        public IActionResult Delete(int id)
        {
            var customer = clsProduct.Delete(id);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            var categories = clsCategory.GetAll();
            ViewBag.Categories = new SelectList(categories, "CategoryId", "Name");
            if (id == null)
            {
                return View(new Product());
            }
            else
            {
                var product = clsProduct.GetById(Convert.ToInt32(id));
                return View(product);
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(Product product,IFormFile Files)
        {
            
            product.ImagePath = await UploadImage(Files);
            
            if (!ModelState.IsValid)
            {
                return View("Edit", product);
            }
            clsProduct.Save(product);
            return RedirectToAction("Index");
        }
        public async Task<string> UploadImage(IFormFile Files)
        {
            if(Files.Length> 0)
            {
                string imageName=Guid.NewGuid().ToString()+".jpg";
                var filePath=Path.Combine(Directory.GetCurrentDirectory(),@"wwwroot/Images/Products", imageName);
                using(var stream=System.IO.File.Create(filePath))
                {
                    await Files.CopyToAsync(stream);
                    return imageName;
                }
            }
            return string.Empty;
        }
    }
}
