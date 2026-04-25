using Ecommercee.Data;
using Ecommercee.Models;
using Microsoft.AspNetCore.Mvc;

namespace Ecommercee.Controllers
{
    public class ProductController : Controller
    {

        private readonly AppDbContext _context;
        public ProductController(AppDbContext context)
        {
            _context = context;
        }
        // GET: ProductController
        public IActionResult Index()
        {
            var products = _context.Products.ToList();
            return View(products);
        }

        // GET: ProductController/Details/5


        public IActionResult Details()
        {
            return View();
        }
        [HttpGet("Product/Details/{Id}")]
        public IActionResult Details(int Id)
        {
            var product = _context.Products.FirstOrDefault(p => p.ProductId == Id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        [HttpGet]
        public IActionResult Delete()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Delete(int ProductId)
        {
            var product = _context.Products.FirstOrDefault(p => p.ProductId == ProductId);
            if (product == null)
            {
                return NotFound();
            }
            _context.Products.Remove(product);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Create()
        {
            return View();
        }
        // GET: ProductController/Create
        [HttpPost]
        public IActionResult Create(Product prod)
        {
            if (ModelState.IsValid)
            {
                var product = new Models.Product
                {
                    ProductName = prod.ProductName,
                    ProductPrice = prod.ProductPrice,
                    ProductDescription = prod.ProductDescription,
                    ProductQuantity = prod.ProductQuantity
                };
                _context.Products.Add(product);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(prod);
        }
     [HttpGet("Product/Edit/{Id}")]
        public IActionResult Edit(int Id)
        {
            var product = _context.Products.FirstOrDefault(p => p.ProductId == Id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        // GET: ProductController/Edit/5
        [HttpPost]
        public IActionResult Edit(int Id, Product prod)
        {
            if (ModelState.IsValid)
            {
                var product = _context.Products.FirstOrDefault(p => p.ProductId == Id);
                if (product == null)
                {
                    return NotFound();
                }
                product.ProductName = prod.ProductName;
                product.ProductPrice = prod.ProductPrice;
                product.ProductDescription = prod.ProductDescription;
                product.ProductQuantity = prod.ProductQuantity;
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View();
        }

    }
}
