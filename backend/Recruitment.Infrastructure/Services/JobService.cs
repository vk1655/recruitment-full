using Microsoft.EntityFrameworkCore;
using Recruitment.Core.Entities;
using Recruitment.Infrastructure.Data;

namespace Recruitment.Infrastructure.Services;

public interface IJobService
{
    Task<Job> CreateJobAsync(int userId, string title, string jobSpec);
    Task<List<Job>> GetJobsByUserIdAsync(int userId);
    Task<Job?> GetJobByIdAsync(int jobId, int userId);
    Task<bool> DeleteJobAsync(int jobId, int userId);
    Task<JobCredential> GenerateCredentialAsync(int jobId, int userId);
    Task<List<JobCredential>> GetCredentialsByJobIdAsync(int jobId, int userId);
}

public class JobService : IJobService
{
    private readonly ApplicationDbContext _context;

    public JobService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Job> CreateJobAsync(int userId, string title, string jobSpec)
    {
        var job = new Job
        {
            Title = title,
            JobSpec = jobSpec,
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Jobs.Add(job);
        await _context.SaveChangesAsync();

        return job;
    }

    public async Task<List<Job>> GetJobsByUserIdAsync(int userId)
    {
        return await _context.Jobs
            .Where(j => j.UserId == userId)
            .OrderByDescending(j => j.CreatedAt)
            .ToListAsync();
    }

    public async Task<Job?> GetJobByIdAsync(int jobId, int userId)
    {
        return await _context.Jobs
            .Include(j => j.JobCredentials)
            .FirstOrDefaultAsync(j => j.Id == jobId && j.UserId == userId);
    }

    public async Task<bool> DeleteJobAsync(int jobId, int userId)
    {
        var job = await _context.Jobs
            .FirstOrDefaultAsync(j => j.Id == jobId && j.UserId == userId);

        if (job == null)
        {
            return false;
        }

        _context.Jobs.Remove(job);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<JobCredential> GenerateCredentialAsync(int jobId, int userId)
    {
        // Verify job belongs to user
        var job = await _context.Jobs
            .FirstOrDefaultAsync(j => j.Id == jobId && j.UserId == userId);

        if (job == null)
        {
            throw new UnauthorizedAccessException("Job not found or access denied");
        }

        // Generate unique username and password
        var username = $"candidate_{jobId}_{Guid.NewGuid().ToString("N")[..8]}";
        var password = GenerateRandomPassword();

        var credential = new JobCredential
        {
            JobId = jobId,
            Username = username,
            Password = password,
            IsUsed = false,
            CreatedAt = DateTime.UtcNow
        };

        _context.JobCredentials.Add(credential);
        await _context.SaveChangesAsync();

        return credential;
    }

    public async Task<List<JobCredential>> GetCredentialsByJobIdAsync(int jobId, int userId)
    {
        // Verify job belongs to user
        var job = await _context.Jobs
            .FirstOrDefaultAsync(j => j.Id == jobId && j.UserId == userId);

        if (job == null)
        {
            throw new UnauthorizedAccessException("Job not found or access denied");
        }

        return await _context.JobCredentials
            .Where(jc => jc.JobId == jobId)
            .OrderByDescending(jc => jc.CreatedAt)
            .ToListAsync();
    }

    private string GenerateRandomPassword()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        var random = new Random();
        return new string(Enumerable.Repeat(chars, 12)
            .Select(s => s[random.Next(s.Length)]).ToArray());
    }
}

