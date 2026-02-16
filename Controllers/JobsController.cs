using jobs_marketplace_api.Application.Abstractions;
using jobs_marketplace_api.Contracts.Jobs;
using jobs_marketplace_api.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace jobs_marketplace_api.Controllers;

[ApiController]
[Route("api/jobs")]
public sealed class JobsController(IJobService jobService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateJobRequest request)
    {
        var result = await jobService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await jobService.GetByIdAsync(id);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        [FromQuery] int? customerId = null,
        [FromQuery] JobStatus? status = null)
    {
        var result = await jobService.ListAsync(page, pageSize, customerId, status);
        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateJobRequest request)
    {
        var result = await jobService.UpdateAsync(id, request);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await jobService.DeleteAsync(id);
        return NoContent();
    }
}
