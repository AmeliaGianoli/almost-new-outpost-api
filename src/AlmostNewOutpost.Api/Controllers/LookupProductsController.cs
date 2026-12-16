using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AlmostNewOutpost.Api.Controllers
{
    [ApiController]
    [Route("api/lookup/products")]
    public class LookupProductsController:ControllerBase
    {
        private readonly ILookupProductService _productService;

        public LookupProductsController(ILookupProductService productService)
        {
            _productService = productService;
        }


        [HttpGet("{id:int}")]

        public async Task<ActionResult<LookupProductDto>> LookupById(int id)
        {
            LookupProductDto? product = await _productService.LookupByIdAsync(id);
            if (product == null)
            {
                return Problem(title: "Product not found.", statusCode: StatusCodes.Status404NotFound);
            }

            return Ok(product);
        }
    }
}
