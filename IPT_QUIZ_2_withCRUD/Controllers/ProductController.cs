using IPT_QUIZ_2_withCRUD.Models;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace IPT_QUIZ_2_withCRUD.Controllers
{
    public class ProductController : Controller
    {
        private readonly string _filePath;

        public ProductController(IWebHostEnvironment env)
        {
            _filePath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "products.xml");
        }

        // ─── READ ────────────────────────────────────────────────────────────
        public IActionResult Index()
        {
            var products = LoadProducts();
            return View(products);
        }

        // ─── CREATE ──────────────────────────────────────────────────────────
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            var xdoc = XDocument.Load(_filePath);

            // Auto-generate next ProductID
            var existing = xdoc.Descendants("Product")
                .Select(p => p.Element("ProductID")?.Value)
                .Where(id => id != null && id.StartsWith("P"))
                .Select(id => int.TryParse(id!.Substring(1), out int n) ? n : 0)
                .DefaultIfEmpty(0)
                .Max();

            product.ProductID = $"P{(existing + 1):D3}";

            xdoc.Root!.Add(new XElement("Product",
                new XElement("ProductID", product.ProductID),
                new XElement("ProductName", product.ProductName),
                new XElement("Category", product.Category),
                new XElement("Price", product.Price),
                new XElement("Quantity", product.Quantity)
            ));

            xdoc.Save(_filePath);
            TempData["Success"] = $"Product \"{product.ProductName}\" added successfully!";
            return RedirectToAction("Index");
        }

        // ─── EDIT ────────────────────────────────────────────────────────────
        public IActionResult Edit(string id)
        {
            var product = LoadProducts().FirstOrDefault(p => p.ProductID == id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            var xdoc = XDocument.Load(_filePath);
            var element = xdoc.Descendants("Product")
                .FirstOrDefault(p => p.Element("ProductID")?.Value == product.ProductID);

            if (element != null)
            {
                element.SetElementValue("ProductName", product.ProductName);
                element.SetElementValue("Category", product.Category);
                element.SetElementValue("Price", product.Price);
                element.SetElementValue("Quantity", product.Quantity);
                xdoc.Save(_filePath);
                TempData["Success"] = $"Product \"{product.ProductName}\" updated successfully!";
            }

            return RedirectToAction("Index");
        }

        // ─── DELETE ──────────────────────────────────────────────────────────
        public IActionResult Delete(string id)
        {
            var product = LoadProducts().FirstOrDefault(p => p.ProductID == id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(string id)
        {
            var xdoc = XDocument.Load(_filePath);
            var element = xdoc.Descendants("Product")
                .FirstOrDefault(p => p.Element("ProductID")?.Value == id);

            if (element != null)
            {
                var name = element.Element("ProductName")?.Value;
                element.Remove();
                xdoc.Save(_filePath);
                TempData["Success"] = $"Product \"{name}\" deleted successfully!";
            }

            return RedirectToAction("Index");
        }

        // ─── HELPER ──────────────────────────────────────────────────────────
        private List<Product> LoadProducts()
        {
            var xdoc = XDocument.Load(_filePath);
            return xdoc.Descendants("Product")
                .Select(p => new Product
                {
                    ProductID = p.Element("ProductID")?.Value,
                    ProductName = p.Element("ProductName")?.Value,
                    Category = p.Element("Category")?.Value,
                    Price = decimal.TryParse(p.Element("Price")?.Value, out var price) ? price : 0,
                    Quantity = int.TryParse(p.Element("Quantity")?.Value, out var qty) ? qty : 0
                })
                .ToList();
        }
    }
}
