using FluentValidation;

namespace Task_and_Team_Management_System.Validators
{
    public class AddTeamMemberRequestValidator : AbstractValidator<AddTeamMemberRequest>
    {
        public AddTeamMemberRequestValidator()
        {
            RuleFor(x => x.TeamId)
                .GreaterThan(0).WithMessage("Team ID must be greater than 0");

            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("User ID must be greater than 0");
        }
    }

    public class AddTeamMemberRequest
    {
        public int TeamId { get; set; }
        public int UserId { get; set; }
    }
}
