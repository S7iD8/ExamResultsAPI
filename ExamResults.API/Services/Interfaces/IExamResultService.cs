public interface IExamResultService
{
    Task CreateAsync(CreateExamResultDto dto);

    Task<List<ExamResult>> GetAllAsync();

    Task<ExamResult?> GetByIdAsync(Guid id);
}