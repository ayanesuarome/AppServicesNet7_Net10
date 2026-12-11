using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Packt.Shared;

namespace Northwind.OData.Service.Controllers
{
    public class ProductsController : ODataController
    {
        protected readonly NorthwindContext _db;

        public ProductsController(NorthwindContext db)
        {
            _db = db;
        }

        [EnableQuery]
        public IActionResult Get(string version = "1")
        {
            Console.WriteLine($"*** ProductsController version {version}.");
            return Ok(_db.Products);
        }

        [EnableQuery]
        public IActionResult Get(int key, string version = "1")
        {
            Console.WriteLine($"*** ProductsController version {version}.");

            Product? product = _db.Products
                .Where(product => product.ProductId == key)
                .FirstOrDefault();

            if (product is null)
            {
                return NotFound($"Product with id {key} not found.");
            }

            if (version == "2")
            {
                product.ProductName += " version 2.0";
            }

            return Ok(product);
        }

        public IActionResult Post([FromBody] Product product)
        {
            _db.Products.Add(product);
            _db.SaveChanges();
            return Created(product);
        }

        public IActionResult Delete([FromRoute] int key)
        {
            Product? product = _db.Products
                .Where(product => product.ProductId == key)
                .FirstOrDefault();

            if (product is null)
            {
                return NotFound($"Product with id {key} not found.");
            }

            _db.Products.Remove(product);
            _db.SaveChanges();

            return NoContent();
        }
    }
}
