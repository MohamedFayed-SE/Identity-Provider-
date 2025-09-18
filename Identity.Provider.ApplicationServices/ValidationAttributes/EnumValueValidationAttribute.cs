using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.ApplicationServices.ValidationAttributes
{
    public class EnumValueValidationAttribute : ValidationAttribute
    {
        private readonly Type _enumType;

        public EnumValueValidationAttribute(Type enumType)
        {
            if (!enumType.IsEnum)
            {
                throw new ArgumentException("The provided type must be an enum.");
            }
            _enumType = enumType;
        }

        public override bool IsValid(object value)
        {
            if (value == null) return true;

            // Check if the value is a valid enum value
            return Enum.IsDefined(_enumType, value);
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} is not a valid value for {_enumType.Name}.";
        }
    }
}
