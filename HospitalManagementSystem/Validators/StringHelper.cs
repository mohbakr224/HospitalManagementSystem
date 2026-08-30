using System.Text.RegularExpressions;

namespace HospitalManagementSystem.Validators
{
    public class StringHelper
    {
        public  static string RemoveCharacters(string input)
        {
            if(string.IsNullOrWhiteSpace(input)) return input;
            else
            {
                string text = Regex.Replace(input, @"[^a-zA-Z0-9\s]", "");
                return Regex.Replace(text.Trim(), @"\s+", " ");

            }
        }
        public static string CleanDescription(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return value;

            // Remove control characters
            value = Regex.Replace(value, @"[\x00-\x1F\x7F]", "");

            // Remove extra spaces
            return Regex.Replace(value.Trim(), @"\s+", " ");
        
        }
}
}
