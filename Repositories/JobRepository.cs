using Microsoft.EntityFrameworkCore;

public class JobRepository : IJobRepository
{
    private readonly AppDbContext _context;

    public JobRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<JobApplication>> GetAllAsync()
    {
        return await _context.Jobs.ToListAsync();
    }

    public async Task<JobApplication?> GetByIdAsync(Guid id)
    {
        return await _context.Jobs.Where(j => j.Id == id).FirstOrDefaultAsync();
    }

    public async Task<JobApplication> CreateAsync(JobApplication jobApplication)
    {
        _context.Jobs.Add(jobApplication);
        await _context.SaveChangesAsync();
        return jobApplication;
    }

    public async Task<JobApplication> UpdateAsync(JobApplication jobApplication)
    {
        _context.Jobs.Update(jobApplication);
        await _context.SaveChangesAsync();
        return jobApplication;
    }







}