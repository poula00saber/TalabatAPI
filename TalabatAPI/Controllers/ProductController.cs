using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Talabat.Core.Models;
using Talabat.Core.Repositories;

namespace TalabatAPI.Controllers
{

    public class ProductController : BaseApiController
    {
        private readonly  IGenericRepository<Product> _productRepository;

        public ProductController(IGenericRepository<Product> productRepository)
        {
            _productRepository = productRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {

            var products = await _productRepository.GetAllAsync();
            if (products is not null)
            {

                return Ok(products);
            }
            return NotFound();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id) {

            var product = await _productRepository.GetByIdAsync(id);
            if (product is not null)
            {
                return Ok(product);
            }
            return NotFound();

        }

    }
}
