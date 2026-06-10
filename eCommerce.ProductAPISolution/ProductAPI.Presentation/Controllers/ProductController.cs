using eCommerce.SharedLibruary.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductAPI.Application.DTOs;
using ProductAPI.Application.DTOs.Conversions;
using ProductAPI.Application.Interfaces;

namespace ProductAPI.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController(IProduct productInterface):ControllerBase
    {
        [HttpGet]
        public  async Task<ActionResult<IEnumerable<ProductDTO>>> GetProducts()
        {
            // Get all products from repo
            var products = await productInterface.GetAllAsync();
            if(!products.Any()) 
                return NotFound("No products detected in the database");
            // Convert data from entity to DTO and return
            var (_, list) = ProductConversions.FromEntity(null!, products);
            return list!.Any() ? Ok(list) : NotFound("No product found");
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductDTO>> GetProduct(int id)
        {
            // Get product by id
            var product = await productInterface.FindByIdAsync(id);
            if (product == null)
                return NotFound("Product is not found");
            var (_product, _) = ProductConversions.FromEntity(product, null!);
            return _product is not null ? Ok(_product) : NotFound("Product is null");
        }

        [HttpPost]
        public async Task<ActionResult<Response>> CreateProduct(ProductDTO product)
        {
            // check model state is all data anotation are passed
            if(!ModelState.IsValid)
                return BadRequest(ModelState);
            var response = await productInterface.CreateAsync(ProductConversions.ToEntity(product));
            return response.Flag is true ? Ok(response) : BadRequest(response);
        }

        [HttpPut]
        public async Task<ActionResult<Response>> UpdateProduct(ProductDTO product)
        {
            // check model state is all data anotation are passed
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var response = await productInterface.UpdateAsync(ProductConversions.ToEntity(product));
            return response.Flag is true ? Ok(response) : BadRequest(response);
        }

        [HttpDelete]
        public async Task<ActionResult<Response>> DeleteProduct(ProductDTO product)
        {
            var response = await productInterface.DeleteAsync(ProductConversions.ToEntity(product));
            return response.Flag is true ? Ok(response) : BadRequest(response);
        }
    }
}
