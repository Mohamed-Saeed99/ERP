using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaERP.Domain.Contracts.InventoryModule.InventoryCount;
using mogaERP.Domain.Interfaces.InventoryModule;

namespace mogaERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockCountController : BaseApiController
    {
        private readonly IInventoryCountService _service;

        public StockCountController(IInventoryCountService service)
        {
            _service = service;
        }

        [HttpGet("stock-sheet")]
        public async Task<IActionResult> GetStockSheet([FromQuery] int storeId, CancellationToken cancellationToken)
        {
            var result = await _service.GetStockSheetAsync(storeId, cancellationToken);

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStockCounts(CancellationToken cancellationToken)
        {
            var result = await _service.GetAllStockCountsAsync(cancellationToken);

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _service.GetStockCountByIdAsync(id, cancellationToken);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }


        [HttpPost("execute")]
        public async Task<IActionResult> ExecuteStockCountAsync(InventoryStockCountRequest request, CancellationToken cancellationToken)
        {
            var result = await _service.ExecuteStockCountAsync(request, cancellationToken);

            return Ok(result);
        }
    }
}

