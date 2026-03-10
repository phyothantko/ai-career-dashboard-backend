using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/resume")]
[Authorize]
public class ResumeController : ControllerBase
{
    private readonly IResumeService _resumeService;

    public ResumeController(IResumeService resumeService)
    {
        _resumeService = resumeService;
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Resume([FromForm] ResumeFileDto resumeFile)
    {
        if (!ModelState.IsValid)
            return BadRequest("File not uploaded");

        var result = await _resumeService.AnalyzeAsync(resumeFile.File);
        if (result == null) return BadRequest("OpenAPI cannot respond.");

        return Ok(result);
    }
}