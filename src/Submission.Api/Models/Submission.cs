
namespace Submission.Api.Models;

public class Submission
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid StudentId { get; set; }

    public Guid AssignmentId { get; set; }

    public string Content { get; set; } = string.Empty;

    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

    public SubmissionStatus Status { get; set; } = SubmissionStatus.Submitted;

    public decimal? Score { get; set; }

    public string? Feedback { get; set; }

    public DateTime? GradedAt { get; set; }

    public string CorrelationId { get; set; } = Guid.NewGuid().ToString();

    public Student? Student { get; set; }

    public Assignment? Assignment { get; set; }
}
