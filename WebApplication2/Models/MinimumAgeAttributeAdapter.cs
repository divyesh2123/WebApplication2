using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.Extensions.Localization;

namespace WebApplication2.Models
{
    public class MinimumAgeAttributeAdapter : AttributeAdapterBase<MinimumAgeAttribute>
    {
        public MinimumAgeAttributeAdapter(MinimumAgeAttribute attribute, IStringLocalizer stringLocalizer)
        : base(attribute, stringLocalizer)
        {
        }

        public override void AddValidation(ClientModelValidationContext context)
        {
            MergeAttribute(context.Attributes, "data-val", "true");
            MergeAttribute(context.Attributes, "data-val-minage", GetErrorMessage(context));
            MergeAttribute(context.Attributes, "data-val-minage-age", Attribute.Age.ToString());
        }

        public override string GetErrorMessage(ModelValidationContextBase validationContext)
        {
            return $"Minimum age should be {Attribute.Age}";
        }
    }
}
