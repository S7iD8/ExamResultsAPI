using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ExamResultsController : ControllerBase
{
    private readonly IExamResultService _service;

    public ExamResultsController(IExamResultService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateExamResultDto dto)
    {
        await _service.CreateAsync(dto);

        return Ok("Exam result created");
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var results = await _service.GetAllAsync();

        return Ok(results);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _service.GetByIdAsync(id);

        if (result is null)
            return NotFound();

        return Ok(result);
    }
}