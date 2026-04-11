using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class MinimumAgeAttribute : ValidationAttribute, IClientModelValidator
    {
        public int Age { get; }

        public MinimumAgeAttribute(int age)
        {
            Age = age;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
                return new ValidationResult("Date of birth is required");

            DateTime dob = (DateTime)value;
            

            int age = DateTime.Today.Year - dob.Year;
            if (dob > DateTime.Today.AddYears(-age))
                age--;

            if (age < Age)
                return new ValidationResult($"Minimum age should be {Age}");

            return ValidationResult.Success;
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            MergeAttribute(context.Attributes, "data-val", "true");
            MergeAttribute(context.Attributes, "data-val-minage", $"Minimum age should be {Age}");
            MergeAttribute(context.Attributes, "data-val-minage-age", Age.ToString());
        }

        private bool MergeAttribute(IDictionary<string, string> attributes, string key, string value)
        {
            if (attributes.ContainsKey(key))
            {
                return false; // already exists → don't override
            }

            attributes.Add(key, value);
            return true;
        }


       // public void AddValidation(ClientModelValidationContext context) { context.Attributes.Add("data-val", "true"); context.Attributes.Add("data-val-minage", $"Minimum age should be {Age}"); context.Attributes.Add("data-val-minage-age", Age.ToString()); }

    }
}
