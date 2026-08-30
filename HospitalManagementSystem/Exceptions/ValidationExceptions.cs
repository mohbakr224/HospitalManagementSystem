namespace HospitalManagementSystem.Exceptions
{
    public class ValidationExceptions : Exception
    {
        public IDictionary<string, string[]> Errors { get; }

        public ValidationExceptions(
            IDictionary<string, string[]> errors)
            : base("One or more validation errors occurred.")
        {
            Errors = errors;
        }
    }
}