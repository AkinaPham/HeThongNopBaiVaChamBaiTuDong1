namespace Submission.Api.Models;

public class Student
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string StudentCode { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<global::Submission.Api.Models.Submission> Submissions { get; set; }
    = new List<global::Submission.Api.Models.Submission>();
}