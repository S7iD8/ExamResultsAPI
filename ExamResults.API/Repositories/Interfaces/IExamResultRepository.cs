public interface IExamResultRepository
{
    Task AddAsync(ExamResult examResult);

    Task<List<ExamResult>> GetAllAsync();

    Task<ExamResult?> GetByIdAsync(Guid id);

    Task SaveChangesAsync();
}