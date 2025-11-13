using E_Commerce.Web.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        [HttpGet("{id}")]
        public ActionResult<Product> GetById(int id) { 
            return new Product { Id = id  , Name = ""};
        
        }

        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetAll() {
            return new List<Product>();
        
        }
        [HttpPut]
        public ActionResult<Product> Update(Product item)
        {
            return item;
        }
        [HttpPost]
        public ActionResult<Product> Add(Product item)
        {
            return item;
        }
        [HttpDelete]
        public ActionResult<Product> Delete(Product item)
        {
            return item; 
        }
    }
}
