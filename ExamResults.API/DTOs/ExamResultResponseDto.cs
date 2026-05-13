public class ExamResultResponseDto
{
    public Guid Id { get; set; }

    public string StudentName { get; set; } = null!;

    public string Subject { get; set; } = null!;

    public int Score { get; set; }

    public DateTime ExamDate { get; set; }
}
