using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class CustomValidationAttributeAdapterProvider : IValidationAttributeAdapterProvider
    {
        private readonly ValidationAttributeAdapterProvider _baseProvider = new();

        public IAttributeAdapter GetAttributeAdapter(ValidationAttribute attribute, IStringLocalizer stringLocalizer)
        {
            if (attribute is MinimumAgeAttribute minAgeAttribute)
            {
                return new MinimumAgeAttributeAdapter(minAgeAttribute, stringLocalizer);
            }

            return null;
        }
    }
}
