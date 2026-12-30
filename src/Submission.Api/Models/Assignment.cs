namespace Submission.Api.Models;

public class Assignment
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? DueDate { get; set; }

    public ICollection<global::Submission.Api.Models.Submission> Submissions { get; set; }
    = new List<global::Submission.Api.Models.Submission>();
}