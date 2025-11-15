using Microsoft.AspNetCore.Mvc;
using ProductSupplier.Application.Dtos.Requests;
using ProductSupplier.Application.Services;

namespace ProductSupplier.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductsService productsService;

        public ProductsController(IProductsService productsService)
        {
            this.productsService = productsService;
        }

        /// <summary>
        /// Gets product by id.
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
        {
            var product = await productsService.GetByIdAsync(id, cancellationToken);

            return Ok(product);
        }

        /// <summary>
        /// Gets class by ids.
        /// </summary>
        [HttpGet("GetByIds")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByIds([FromQuery] GetProductsByIdsRequestDto dto, CancellationToken cancellationToken)
        {
            var products = await productsService.GetByIdsAsync(dto, cancellationToken);

            return Ok(products);
        }
    }
}