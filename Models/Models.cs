using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EliteApp.API.Models;

public enum UserRole
{
    Admin,
    Vendor,
    Customer
}

public class User
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = UserRole.Customer.ToString();

    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Phone { get; set; }
    
    // Vendor specific
    public bool IsApproved { get; set; } = false;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Job
{
    [Key]
    public Guid Id { get; set; }

    public Guid CustomerId { get; set; }
    
    [ForeignKey("CustomerId")]
    public User? Customer { get; set; }

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    public string Address { get; set; } = string.Empty;

    public string Status { get; set; } = "Submitted"; // Submitted, Quoted, Scheduled, Completed
    public string Urgency { get; set; } = "No rush";
    
    public string? OtherDetails { get; set; }
    
    // Simple way to store photos as comma separated strings for now
    public string? Photos { get; set; } 

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
