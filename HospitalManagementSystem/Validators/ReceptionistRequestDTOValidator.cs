using FluentValidation;
using HospitalManagementSystem.DTOS.Request;

namespace HospitalManagementSystem.Validators
{
    public class ReceptionistRequestDTOValidator:AbstractValidator<ReceptionistRequestDTO>
    {
        public ReceptionistRequestDTOValidator() 
        {

            RuleFor(x => x.Password).NotEmpty().WithMessage("Password is required.")
                .MinimumLength(6).WithMessage("Password must be at least 6 charaters");
            RuleFor(x => x.Email).NotEmpty().WithMessage("Email is required.")
                 .EmailAddress().WithMessage("Invalid email format.");

        }
    }
}
