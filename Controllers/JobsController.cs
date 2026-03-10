using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/jobs")]
[Authorize]
public class JobsController : ControllerBase
{
    private readonly IJobService _jobService;

    public JobsController(IJobService jobService)
    {
        _jobService = jobService;
    }


    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var jobs = await _jobService.GetAllAsync();
        return Ok(jobs);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateJobApplicationDto jobDto)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid job details");

        var job = await _jobService.CreateAsync(jobDto);
        if (job == null) return BadRequest("Fail to create job application");

        return Ok(job);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateJobApplicationDto jobDto)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid job details");

        var job = await _jobService.UpdateAsync(jobDto, id);
        if (job == null) return NotFound();

        return Ok(job);
    }

}