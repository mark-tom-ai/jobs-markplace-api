using jobs_marketplace_api.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace jobs_marketplace_api.Controllers;

[ApiController]
[Route("api/contractors")]
public sealed class ContractorsController(IContractorService contractorService) : ControllerBase
{
    [HttpGet("all")]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 25)
    {
        var result = await contractorService.GetAllAsync(page, pageSize);
        return Ok(result);
    }

    [HttpGet("{term}")]
    public async Task<IActionResult> SearchByRoute(string term, [FromQuery] int page = 1, [FromQuery] int pageSize = 25)
    {
        var result = await contractorService.SearchAsync(term, page, pageSize);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> SearchByQuery([FromQuery] string? query, [FromQuery] int page = 1, [FromQuery] int pageSize = 25)
    {
        var term = query ?? string.Empty;
        var result = await contractorService.SearchAsync(term, page, pageSize);
        return Ok(result);
    }
}
