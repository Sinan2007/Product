using Microsoft.AspNetCore.Mvc;
using ProductData;
using ProductData.Entities;

namespace ProductWebApp.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProductContext context;

        public ProductController(ProductContext _context)
        {
            context = _context;
        }
        public IActionResult Index()
        {
            var product = context.Products.ToList(); 
            return View(product);
        }
        [HttpGet]
        public IActionResult Create(int id)
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            if (ModelState.IsValid)
            {
                context.Products.Add(product);
                context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(product);
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var movie = context.Products.FirstOrDefault(m => m.Id == id);
            if (movie == null)
            {
                return NotFound();
            }
            context.Products.Remove(movie);
            context.SaveChanges();
            return RedirectToAction("Index");
        }
        
        [HttpGet]
        public IActionResult EditPrice(int id)
        {
            var product = context.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();

            return View(product); 
        }
        
        [HttpPost]
        public IActionResult EditPrice(int id, Product updatedProduct)
        {
            if (!ModelState.IsValid)
                return View(updatedProduct);

            var product = context.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();

            product.Price = updatedProduct.Price;
            context.SaveChanges();

            return RedirectToAction("Index");
        }

    }
}
