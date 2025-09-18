using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.ApplicationServices.ValidationAttributes
{
    public class ExclusiveFlagsValidationAttribute: ValidationAttribute
    {
        private readonly string _otherPropertyName;

        public ExclusiveFlagsValidationAttribute(string otherPropertyName)
        {
            _otherPropertyName = otherPropertyName;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var currentValue = value as bool? ?? false;

            var otherProperty = validationContext.ObjectType.GetProperty(_otherPropertyName);
            if (otherProperty == null)
            {
                return new ValidationResult($"Property '{_otherPropertyName}' not found.");
            }

            var otherValue = otherProperty.GetValue(validationContext.ObjectInstance) as bool? ?? false;

            if (currentValue && otherValue)
            {
                return new ValidationResult($"{validationContext.DisplayName} and {_otherPropertyName} cannot both be true.");
            }

            return ValidationResult.Success;
        }
    }
}
