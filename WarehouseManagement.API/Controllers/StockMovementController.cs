using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Warehouse.Entity.Models;
using Warehouse.Manager.ManagerInterfaces;
using WarehouseManagement.API.DTOs.StockMovement;

namespace WarehouseManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockMovementController : ControllerBase
    {
        private readonly IStockMovementManager _stockMovementManager;
        private readonly IMapper _mapper;
        public StockMovementController(IStockMovementManager stockMovementManager, IMapper mapper)
        {
            _stockMovementManager = stockMovementManager;
            _mapper = mapper;
        }

        [HttpPost("move")]
        public async Task<ActionResult<ResultStockMovementDto>> CreateStockMovementAsync([FromBody] CreateStockMovementDto createStockMovementDto)
        {
            if (createStockMovementDto == null)
            {
                return BadRequest("Stock movement data is required.");
            }

            var stockMovement = _mapper.Map<StockMovement>(createStockMovementDto);
            await _stockMovementManager.CreateStockMovementAsync(stockMovement);
            var mappedStockMovement = _mapper.Map<ResultStockMovementDto>(stockMovement);

            return CreatedAtRoute("GetStockMovementById"
                , new { id = stockMovement.Id, companyId = stockMovement.CompanyId }
                , mappedStockMovement);
        }

        [HttpGet("{id}", Name = "GetStockMovementById")]
        public async Task<ActionResult<ResultStockMovementDto>> GetStockMovementByIdAsync(Guid id, [FromQuery] Guid companyId)
        {
            var stockMovement = await _stockMovementManager.GetStockMovementByIdAsync(id, companyId);
            var resultStockMovement = _mapper.Map<ResultStockMovementDto>(stockMovement);

            return Ok(resultStockMovement);
        }

        [HttpGet("company/{companyId}")]
        public async Task<ActionResult<IEnumerable<ResultStockMovementDto>>> GetStockMovementsByCompanyIdAsync(Guid companyId)
        {
            if (companyId == Guid.Empty)
            {
                return BadRequest("Company ID is required.");
            }

            var stockMovements = await _stockMovementManager.GetStockMovementsByCompanyIdAsync(companyId);
            var resultStockMovements = _mapper.Map<IEnumerable<ResultStockMovementDto>>(stockMovements);
            return Ok(resultStockMovements);
        }

        [HttpPost("delete/movement")]
        public async Task<ActionResult<DeleteStockMovementDto>> DeleteStockMovementAsync([FromBody] DeleteStockMovementDto deleteStockMovementDto)
        {   
            if (deleteStockMovementDto == null)
            {
                return BadRequest("Stock movement data is required for deletion.");
            }
            
            if (deleteStockMovementDto.Id == Guid.Empty || deleteStockMovementDto.CompanyId == Guid.Empty)
            {
                return BadRequest("Id ve CompanyId cannot be empty");
            }

            var stockMovement = _mapper.Map<StockMovement>(deleteStockMovementDto);
            await _stockMovementManager.DeleteStockMovement(stockMovement);
            return NoContent();
        }
    }
}
