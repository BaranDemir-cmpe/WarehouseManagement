using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Warehouse.Entity.Models;
using Warehouse.Manager.ManagerInterfaces;
using Warehouse.Manager.Query;
using WarehouseManagement.API.DTOs.Product;

namespace WarehouseManagement.API.Controllers
{
    [Route("api/products")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductManager _productManager;
        private readonly IMapper _mapper;

        public ProductController(IProductManager productManager, IMapper mapper)
        {
            _productManager = productManager;
            _mapper = mapper;
        }

        [HttpGet("company/{companyId}")]
        public async Task<ActionResult<IEnumerable<ResultProductDto>>> GetProductsByCompanyId(Guid companyId, [FromQuery] ProductQuery query)
        {
            if (companyId == Guid.Empty)
            {
                return BadRequest();
            }

            var products = await _productManager.GetProductsByCompanyIdAsync(companyId, query);
            var mappedProducts = _mapper.Map<IEnumerable<ResultProductDto>>(products);

            return Ok(mappedProducts);
        }

        [HttpGet("{productId}", Name = "GetProductById")]
        public async Task<ActionResult<ResultProductDto>> GetProductByIdAsync(Guid productId, [FromQuery] Guid companyId)
        {
            if (productId == Guid.Empty || companyId == Guid.Empty)
            {
                return BadRequest();
            }

            var product = await _productManager.GetProductByIdAsync(productId, companyId);
            var mappedProduct = _mapper.Map<ResultProductDto>(product);
            return Ok(mappedProduct);
        }

        [HttpPost("create")]
        public async Task<ActionResult<ResultProductDto>> CreateProductAsync([FromBody] CreateProductDto createProductDto)
        {
            if (createProductDto == null)
            {
                return BadRequest();
            }

            var product = _mapper.Map<Product>(createProductDto);
            await _productManager.CreateProductAsync(product);
            var mappedProduct = _mapper.Map<ResultProductDto>(product);
            return CreatedAtRoute("GetProductById",
                new { productId = product.Id, companyId = product.CompanyId }, mappedProduct);
        }

        [HttpPost("update")]
        public async Task<ActionResult<ResultProductDto>> UpdateProductsAsync([FromBody] UpdateProductDto updateProductDto)
        {
            if (updateProductDto == null)
            {
                return BadRequest();
            }

            if (updateProductDto.Id == Guid.Empty || updateProductDto.CompanyId == Guid.Empty)
            {
                return BadRequest();
            }

            var product = _mapper.Map<Product>(updateProductDto);
            await _productManager.UpdateProductAsync(product);
            return NoContent();
        }
    }
}
