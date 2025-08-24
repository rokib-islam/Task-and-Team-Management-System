using FluentValidation;

namespace Task_and_Team_Management_System.Validators
{
    public class CreateTeamRequestValidator : AbstractValidator<CreateTeamRequest>
    {
        public CreateTeamRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Team name is required")
                .MinimumLength(2).WithMessage("Team name must be at least 2 characters long")
                .MaximumLength(100).WithMessage("Team name cannot exceed 100 characters")
                .Matches(@"^[a-zA-Z0-9\s\-_]+$").WithMessage("Team name can only contain letters, numbers, spaces, hyphens, and underscores");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Team description is required")
                .MinimumLength(10).WithMessage("Team description must be at least 10 characters long")
                .MaximumLength(500).WithMessage("Team description cannot exceed 500 characters");
        }
    }

    public class CreateTeamRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
