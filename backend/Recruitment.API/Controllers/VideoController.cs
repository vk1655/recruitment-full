using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Recruitment.Infrastructure.Data;

namespace Recruitment.API.Controllers;

[ApiController]
[Route("api/interviews/{sessionId}/[controller]")]
public class VideoController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly IConfiguration _configuration;

    public VideoController(ApplicationDbContext context, IWebHostEnvironment environment, IConfiguration configuration)
    {
        _context = context;
        _environment = environment;
        _configuration = configuration;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> UploadVideo(int sessionId, IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new { message = "No file uploaded" });
        }

        // Verify session exists
        var session = await _context.InterviewSessions.FindAsync(sessionId);
        if (session == null)
        {
            return NotFound(new { message = "Session not found" });
        }

        // Create videos directory if it doesn't exist
        var videoPath = _configuration["VideoStorage:Path"] ?? "wwwroot/videos";
        var fullPath = Path.Combine(_environment.ContentRootPath, videoPath);
        Directory.CreateDirectory(fullPath);

        // Generate unique filename
        var fileName = $"session_{sessionId}_{DateTime.UtcNow:yyyyMMddHHmmss}_{Guid.NewGuid()}.webm";
        var filePath = Path.Combine(fullPath, fileName);

        // Save file
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        // Get file duration (simplified - in production, use a library like MediaInfo)
        var duration = 0; // Placeholder - would need to extract from video file

        // Save or update video recording
        var existingRecording = await _context.VideoRecordings.FirstOrDefaultAsync(v => v.SessionId == sessionId);
        if (existingRecording != null)
        {
            // Delete old file
            if (System.IO.File.Exists(existingRecording.FilePath))
            {
                System.IO.File.Delete(existingRecording.FilePath);
            }
            existingRecording.FilePath = filePath;
            existingRecording.Duration = duration;
        }
        else
        {
            var recording = new Recruitment.Core.Entities.VideoRecording
            {
                SessionId = sessionId,
                FilePath = filePath,
                Duration = duration,
                CreatedAt = DateTime.UtcNow
            };
            _context.VideoRecordings.Add(recording);
        }

        await _context.SaveChangesAsync();

        return Ok(new { message = "Video uploaded successfully", filePath });
    }

    [HttpGet]
    public async Task<IActionResult> GetVideo(int sessionId)
    {
        var recording = await _context.VideoRecordings
            .FirstOrDefaultAsync(v => v.SessionId == sessionId);

        if (recording == null || !System.IO.File.Exists(recording.FilePath))
        {
            return NotFound(new { message = "Video not found" });
        }

        var fileBytes = await System.IO.File.ReadAllBytesAsync(recording.FilePath);
        return File(fileBytes, "video/webm", $"session_{sessionId}.webm");
    }
}

