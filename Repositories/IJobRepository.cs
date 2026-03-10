public interface IJobRepository
{
    Task<List<JobApplication>> GetAllAsync();
    Task<JobApplication?> GetByIdAsync(Guid id);
    Task<JobApplication> CreateAsync(JobApplication jobApplication);
    Task<JobApplication> UpdateAsync(JobApplication jobApplication);

}