using HRSystem.Domain.Enums;

namespace HRSystem.Domain.Entities;

public class Employee
{
    public required Guid Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public string? PhoneNumber { get; set; }
    public required DateOnly DateOfBirth { get; set; }
    public required DateOnly DateOfJoining { get; set; }
    public required string Department { get; set; }
    public required string JobTitle { get; set; }
    public required EmploymentType EmploymentType { get; set; }
    public bool IsActive { get; set; } = true;
    public string? ProfilePictureUrl { get; set; }
    public required string PasswordHash { get; set; }
    public required string Role { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
