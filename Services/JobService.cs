using Microsoft.Extensions.Logging.Abstractions;

public class JobService : IJobService
{
    private readonly IJobRepository _repository;
    public JobService(IJobRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<JobApplicationDto>> GetAllAsync()
    {

        var jobs = await _repository.GetAllAsync();
        return jobs.Select(j => new JobApplicationDto
        {
            Id = j.Id,
            Company = j.Company,
            Position = j.Position,
            Status = j.Status,
            AppliedDate = j.AppliedDate
        }).ToList();
    }

    public async Task<JobApplicationDto?> GetByIdAsync(Guid jobId)
    {
        var job = await _repository.GetByIdAsync(jobId);
        if (job == null) return null;

        return new JobApplicationDto
        {
            Id = job.Id,
            Company = job.Company,
            Position = job.Position,
            Status = job.Status,
            AppliedDate = job.AppliedDate
        };
    }

    public async Task<JobApplicationDto> CreateAsync(CreateJobApplicationDto jobDto)
    {
        JobApplication jobApplication = new JobApplication()
        {
            Id = Guid.NewGuid(),
            Company = jobDto.Company,
            Position = jobDto.Position,
            Status = jobDto.Status,
            AppliedDate = DateTime.UtcNow
        };
        await _repository.CreateAsync(jobApplication);
        return new JobApplicationDto
        {
            Id = jobApplication.Id,
            Company = jobApplication.Company,
            Position = jobApplication.Position,
            Status = jobApplication.Status,
            AppliedDate = jobApplication.AppliedDate
        };
    }

    public async Task<JobApplicationDto?> UpdateAsync(UpdateJobApplicationDto jobDto, Guid id)
    {
        var job = await _repository.GetByIdAsync(id);
        if (job == null) return null;

        job.Company = jobDto.Company;
        job.Position = jobDto.Position;
        job.Status = jobDto.Status;

        await _repository.UpdateAsync(job);

        return new JobApplicationDto
        {
            Id = job.Id,
            Company = job.Company,
            Position = job.Position,
            Status = job.Status,
            AppliedDate = job.AppliedDate
        };
    }

}