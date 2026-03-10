public interface IResumeService
{
    Task<string> AnalyzeAsync(IFormFile file);
}