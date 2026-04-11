using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace WebApplication2.Models
{
    public class StudentInfo
    {
        public int Id { get; set; }

        // 👤 First Name (only letters)
        [Required(ErrorMessage = "First name is required")]
        [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "First name should contain only letters")]
        public string FirstName { get; set; }

        // 👤 Last Name (only letters)
        [Required(ErrorMessage = "Last name is required")]
        [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "Last name should contain only letters")]
        public string LastName { get; set; }

        // 📧 Email
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [Remote(action: "IsEmailAvailable", controller: "StudentInfo")]
        public string Email { get; set; }

        // 📱 Phone
        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        public string PhoneNumber { get; set; }

        // 🔐 Password (Strong Validation)
        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [RegularExpression(
            @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,26}$",
            ErrorMessage = "Password must be 8-26 characters and include uppercase, lowercase, number, and special character"
        )]
        public string Password { get; set; }

        // 🔐 Confirm Password
        [Required(ErrorMessage = "Confirm password is required")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; }

        // 🎂 Age
        [Range(18, 60, ErrorMessage = "Age must be between 18 and 60")]
        public int Age { get; set; }

        // 📅 Date of Birth
        [Required(ErrorMessage = "Date of birth is required")]
        [DataType(DataType.Date)]
        [MinimumAge(18)]
        public DateTime DateOfBirth { get; set; }

        // 🌐 Website
        [Url(ErrorMessage = "Invalid URL")]
        public string Website { get; set; }

        // 💳 Credit Card (Demo purpose)
        [CreditCard(ErrorMessage = "Invalid credit card number")]
        public string CreditCardNumber { get; set; }

        // 🆔 Custom Code (ABC123 format)
        [RegularExpression(@"^[A-Z]{3}[0-9]{3}$", ErrorMessage = "Code must be in format ABC123")]
        public string StudentCode { get; set; }

        // ✅ Terms Acceptance
        [Range(typeof(bool), "true", "true", ErrorMessage = "You must accept terms")]
        public bool AcceptTerms { get; set; }

        // ⚧ Gender
        [Required(ErrorMessage = "Gender is required")]
        public Gender Gender { get; set; }


      

    }

    public enum Gender
    {
        Male,
        Female
       
    }
}
