public class ExamResultService : IExamResultService
{
    private readonly IExamResultRepository _repository;

    public ExamResultService(IExamResultRepository repository)
    {
        _repository = repository;
    }

    public async Task CreateAsync(CreateExamResultDto dto)
    {
        var examResult = new ExamResult
        {
            Id = Guid.NewGuid(),
            StudentName = dto.StudentName,
            Subject = dto.Subject,
            Score = dto.Score,
            ExamDate = DateTime.UtcNow
        };

        await _repository.AddAsync(examResult);

        await _repository.SaveChangesAsync();
    }

    public async Task<List<ExamResult>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<ExamResult?> GetByIdAsync(Guid id)
    {
        return await _repository.GetByIdAsync(id);
    }
}
