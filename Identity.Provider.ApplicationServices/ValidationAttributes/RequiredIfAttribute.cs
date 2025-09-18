using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace Identity.Provider.ApplicationServices.ValidationAttributes
{
    public class RequiredIfAttribute:ValidationAttribute
    {
        private readonly string _dependentProperty;
        private readonly object _targetValue;

        public RequiredIfAttribute(string dependentProperty, object targetValue)
        {
            _dependentProperty = dependentProperty;
            _targetValue = targetValue;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var dependentProperty = validationContext.ObjectType.GetProperty(_dependentProperty);
            object dependentValue;
            if (dependentProperty == null)
            {
                var objectInstance = validationContext.ObjectInstance;
                 dependentValue = GetDependentPropertyValue(objectInstance, _dependentProperty);

                if (dependentValue is null)
                 return new ValidationResult($"Unknown property: {_dependentProperty}");
                else
                {
                    if (!ValidateValue(dependentValue, value))
                        return new ValidationResult($"{validationContext.DisplayName} is required.");
                    else
                        return ValidationResult.Success;
                }

            }
            else
            {
                dependentValue = dependentProperty.GetValue(validationContext.ObjectInstance, null);

                if (!ValidateValue(dependentValue, value))
                    return new ValidationResult($"{validationContext.DisplayName} is required.");
            }

           
            // If the dependent property has the target value, then this field must be required
            //if (dependentValue != null && dependentValue.Equals(_targetValue))
            //{
            //    if (value == null || string.IsNullOrWhiteSpace(value.ToString()) || (value is int && int.Parse(value.ToString())<=0))
            //    {
            //        return new ValidationResult($"{validationContext.DisplayName} is required.");
            //    }
            //}

            return ValidationResult.Success;
        }
        private object GetDependentPropertyValue(object instance, string propertyPath)
        {
            var parts = propertyPath.Split('.');
            object currentInstance = instance;

            foreach (var part in parts)
            {
                if (currentInstance == null) return null;

                var property = currentInstance.GetType().GetProperty(part, BindingFlags.Public | BindingFlags.Instance);
                if (property == null) return null;

                currentInstance = property.GetValue(currentInstance, null);
            }

            return currentInstance;
        }

        private bool ValidateValue(object dependentValue,object value)
        {
            if (dependentValue != null && dependentValue.Equals(_targetValue))
            {
                if (value == null || string.IsNullOrWhiteSpace(value.ToString()) || (value is int && int.Parse(value.ToString()) <= 0))
                   return false;
                else
                    return true; 
                
            }
            return true;
        }
    }
}

