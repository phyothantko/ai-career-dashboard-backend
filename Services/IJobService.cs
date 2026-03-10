public interface IJobService
{
    Task<List<JobApplicationDto>> GetAllAsync();
    Task<JobApplicationDto?> GetByIdAsync(Guid id);
    Task<JobApplicationDto> CreateAsync(CreateJobApplicationDto jobApplication);
    Task<JobApplicationDto?> UpdateAsync(UpdateJobApplicationDto jobApplication, Guid id);
}