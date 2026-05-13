using FluentValidation;

public class CreateExamResultDtoValidator : AbstractValidator<CreateExamResultDto>
{
    public CreateExamResultDtoValidator()
    {
        RuleFor(x => x.StudentName)
            .NotEmpty()
            .MinimumLength(3);

        RuleFor(x => x.Subject)
            .NotEmpty();

        RuleFor(x => x.Score)
            .InclusiveBetween(0, 100);
    }
}