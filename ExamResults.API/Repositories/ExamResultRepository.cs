

using Microsoft.EntityFrameworkCore;

public class ExamResultRepository : IExamResultRepository
{
    private readonly AppDbContext _context;

    public ExamResultRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(ExamResult examResult)
    {
        await _context.ExamResults.AddAsync(examResult);
    }

    public async Task<List<ExamResult>> GetAllAsync()
    {
        return await _context.ExamResults.ToListAsync();
    }

    public async Task<ExamResult?> GetByIdAsync(Guid id)
    {
        return await _context.ExamResults.FindAsync(id);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}