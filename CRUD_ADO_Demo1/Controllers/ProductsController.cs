using CRUD_ADO_Demo1.Models;
using Microsoft.AspNetCore.Mvc;

namespace CRUD_ADO_Demo1.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ProductsRepository repo;
        public ProductsController(ProductsRepository productsRepository)
        {
            repo = productsRepository;
        }
        public IActionResult Index()
        {
            IEnumerable<Products> products = repo.GetAll();
            return View(products);
        }
        public IActionResult Details(int id)
        {
            var prod = repo.GetById(id);
            if (prod == null) return NotFound();
            return View(prod);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Products products)
        {
            if(ModelState.IsValid)
            {
                repo.Create(products);
                return RedirectToAction("Index");
            }
            return View(products);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var prod = repo.GetById(id); 
            if (prod == null) return NotFound();
            return View(prod);  
        }
        [HttpPost]
        public IActionResult Edit(Products products)
        {
            if(ModelState.IsValid)
            {
                repo.Update(products);
                return RedirectToAction("Index");
            }
            return View(products);
        }
        public IActionResult Delete(int id)
        {
            var prod = repo.GetById(id);
            if (prod == null) return NotFound();
            return View(prod);
        }
        [HttpPost, ActionName("DeleteConfirmed")]
        public IActionResult DeleteCondirmed(int id)
        {
            repo.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
