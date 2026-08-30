using FluentValidation;
using HospitalManagementSystem.DTOS.Request;
using HospitalManagementSystem.Enums;

namespace HospitalManagementSystem.Validators
{
    public class PatientRequestDTOValidator
        : AbstractValidator<PatientRequestDTO>
    {
        public PatientRequestDTOValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Name is required.")

                .MinimumLength(6)
                .WithMessage("Name must be at least 6 characters.")

                .MaximumLength(100)
                .WithMessage("Name cannot exceed 100 characters.")

                .Must(name =>
                    name == StringHelper.RemoveCharacters(name))
                .WithMessage("Name cannot contain special characters.");

            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Email is required.")

                .EmailAddress()
                .WithMessage("Invalid email format.")

                .MaximumLength(255)
                .WithMessage("Email cannot exceed 255 characters.");

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("Password is required.")

                .MinimumLength(8)
                .WithMessage("Password must be at least 8 characters.")

                .MaximumLength(100)
                .WithMessage("Password cannot exceed 100 characters.");

            RuleFor(x => x.DateOfBirth)
                .LessThan(DateTime.Now)
                .WithMessage("Date of birth must be in the past.");

            RuleFor(x => x.Gender)
                .IsInEnum()
                .WithMessage("Invalid gender value.");

            RuleFor(x => x.Phone)
                .Matches(@"^01(0|1|2|5)\d{8}$")
                .When(x => !string.IsNullOrWhiteSpace(x.Phone))
                .WithMessage(
                    "Phone number isn't a valid Egyptian mobile number.");

            RuleFor(x => x.Address)
                .MaximumLength(300)
                .When(x => !string.IsNullOrWhiteSpace(x.Address))
                .WithMessage(
                    "Address cannot exceed 300 characters.");
        }
    }
}