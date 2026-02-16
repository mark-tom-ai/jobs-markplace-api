using jobs_marketplace_api.Application.Abstractions;
using jobs_marketplace_api.Contracts.Offers;
using Microsoft.AspNetCore.Mvc;

namespace jobs_marketplace_api.Controllers;

[ApiController]
[Route("api")]
public sealed class JobOffersController(IJobOfferService jobOfferService) : ControllerBase
{
    [HttpPost("jobs/{jobId:guid}/offers")]
    public async Task<IActionResult> Create(Guid jobId, [FromBody] CreateJobOfferRequest request)
    {
        var result = await jobOfferService.CreateAsync(jobId, request);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet("jobs/{jobId:guid}/offers")]
    public async Task<IActionResult> ListByJobId(Guid jobId, [FromQuery] int page = 1, [FromQuery] int pageSize = 25)
    {
        var result = await jobOfferService.ListByJobIdAsync(jobId, page, pageSize);
        return Ok(result);
    }

    [HttpGet("offers/{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await jobOfferService.GetByIdAsync(id);
        return Ok(result);
    }

    [HttpPut("offers/{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateJobOfferRequest request)
    {
        var result = await jobOfferService.UpdateAsync(id, request);
        return Ok(result);
    }

    [HttpDelete("offers/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await jobOfferService.DeleteAsync(id);
        return NoContent();
    }

    [HttpPost("jobs/{jobId:guid}/offers/{offerId:guid}/accept")]
    public async Task<IActionResult> Accept(Guid jobId, Guid offerId)
    {
        var result = await jobOfferService.AcceptAsync(jobId, offerId);
        return Ok(result);
    }
}
