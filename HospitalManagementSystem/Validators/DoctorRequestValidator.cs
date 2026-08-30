using FluentValidation;
using HospitalManagementSystem.DTOS.Request;

namespace HospitalManagementSystem.Validators
{
    public class DoctorRequestValidator:AbstractValidator<DoctorRequestDTO>
    {
        public DoctorRequestValidator() 
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Name is required.")
                .MinimumLength(6)
                .WithMessage("Name must be at least 6 characters.");

            RuleFor(x => x.Password)
               .NotEmpty()
               .WithMessage("Password is required.")
               .MinimumLength(8)
               .WithMessage("Password must be at least 8 characters.");

            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Email is required.")
                .EmailAddress()
                .WithMessage("The email isn't valid.");

        }
    }
}
