using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mogaERP.Domain.Contracts.SettingsModule;
using mogaERP.Domain.Interfaces.SettingsModule;

namespace mogaERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SettingsController : BaseApiController
    {
        private readonly ISettingsService _service;

        public SettingsController(ISettingsService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get(CancellationToken cancellationToken)
            => Ok(await _service.GetAsync(cancellationToken));

        [HttpPost]
        public async Task<IActionResult> Save(
            [FromBody] SystemConfigurationDTO request,
            CancellationToken cancellationToken)
            => Ok(await _service.SaveAsync(request, cancellationToken));
    }
}
