using EliteApp.API.Data;
using EliteApp.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EliteApp.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class JobsController : ControllerBase
{
    private readonly AppDbContext _context;

    public JobsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetJobs()
    {
        var userRole = User.FindFirstValue("role");
        var userIdString = User.FindFirstValue("id");

        if (!Guid.TryParse(userIdString, out var userId))
        {
            return Unauthorized();
        }

        IQueryable<Job> query = _context.Jobs.Include(j => j.Customer);

        if (userRole == "Customer")
        {
            query = query.Where(j => j.CustomerId == userId);
        }
        else if (userRole == "Vendor")
        {
            // Vendors see jobs assigned to them OR all available submitted jobs (simplified for demo)
            // For now, let's say Vendors can see ALL jobs to pick from? 
            // Or only jobs they are involved in? 
            // Based on frontend "Active Orders", let's show all for now to populate the list
            // In a real app, this would be filtered by location/skill/assignment
        }
        // Admin sees all

        var jobs = await query.OrderByDescending(j => j.CreatedAt).ToListAsync();
        return Ok(jobs);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetJob(Guid id)
    {
        var job = await _context.Jobs.Include(j => j.Customer).FirstOrDefaultAsync(j => j.Id == id);

        if (job == null)
        {
            return NotFound();
        }

        return Ok(job);
    }

    [HttpPost]
    public async Task<IActionResult> CreateJob([FromBody] CreateJobRequest request)
    {
        var userIdString = User.FindFirstValue("id");
        if (!Guid.TryParse(userIdString, out var userId))
        {
            return Unauthorized();
        }

        var job = new Job
        {
            Id = Guid.NewGuid(),
            CustomerId = userId,
            Description = request.Description,
            Address = request.Address,
            Urgency = request.Urgency,
            OtherDetails = request.OtherDetails,
            Status = "Submitted",
            CreatedAt = DateTime.UtcNow
        };

        _context.Jobs.Add(job);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetJob), new { id = job.Id }, job);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateJob(Guid id, [FromBody] UpdateJobRequest request)
    {
        var job = await _context.Jobs.FindAsync(id);
        if (job == null)
        {
            return NotFound();
        }

        if (request.Status != null) job.Status = request.Status;
        if (request.Description != null) job.Description = request.Description;
        // Add other fields as needed

        await _context.SaveChangesAsync();
        return Ok(job);
    }
}

public class CreateJobRequest
{
    public string Description { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Urgency { get; set; } = "No rush";
    public string? OtherDetails { get; set; }
}

public class UpdateJobRequest
{
    public string? Status { get; set; }
    public string? Description { get; set; }
}
