using CRM.BL.IService;
using CRM.Domain.Entity.Enums;
using CRM.Model.Lead;
using Microsoft.AspNetCore.Mvc;

namespace CRM.Net.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeadsController : ControllerBase
    {
        private readonly ILeadService _leadService;

        public LeadsController(ILeadService leadService)
        {
            _leadService = leadService;
        }

        [HttpGet("get/lead-count")]
        public async Task<IActionResult> GetLeadCountStatus([FromQuery] SourceType sourceType, CancellationToken cancellationToken = default)
        {
            var result = await _leadService.GetLeadCountByStatusAsync(sourceType, cancellationToken);
            return new JsonResult(result);
        }

        [HttpPost("create-lead")]
        public async Task<IActionResult> CreateLead([FromQuery] CreateLeadRequestDto request, CancellationToken cancellationToken = default)
        {
            var result = await _leadService.CreateNewLeadAsync(request, cancellationToken);
            return new JsonResult(result);
        }

        [HttpPut("{id}/update")]
        public async Task<IActionResult> UpdateLeadStatus(int id, [FromBody] UpdateLeadStatusRequestDto request, CancellationToken cancellationToken = default)
        {
            var result = await _leadService.UpdateLeadStatusAsync(id, request.NewStatus, cancellationToken);
            return new JsonResult(result);
        }

        [HttpGet("report")]
        public async Task<IActionResult> GetStatusReport(CancellationToken cancellationToken = default)
        {
            var result = await _leadService.GetLeadStatusReportAsync(cancellationToken);
            return new JsonResult(result);
        }
    }
}
