using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace WebApplication2.Models
{
    public class EmailExistsAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var email = value as string;

            if (string.IsNullOrEmpty(email))
            {
                return new ValidationResult("email is required");
            }


            if(email == "divyesh@weltec.in")
            {
                return new ValidationResult("email already exist");
            }


            return ValidationResult.Success;

        }
    }
  }
