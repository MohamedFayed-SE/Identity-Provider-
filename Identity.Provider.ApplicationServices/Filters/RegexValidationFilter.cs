using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Identity.Provider.ApplicationServices.Filters
{
    public class RegexValidationFilter : IActionFilter
    {
        private readonly string _pattern;
        private readonly HashSet<string> _excludedProperties;

        public RegexValidationFilter(string pattern, IEnumerable<string> excludedProperties)
        {
            _pattern = pattern;
            _excludedProperties = new HashSet<string>(excludedProperties);
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var validationErrors = new List<string>();

            // Loop through all the action arguments (model data)
            foreach (var arg in context.ActionArguments.Values)
            {
                if (arg == null) continue;

                // Get all properties of the model
                var properties = arg.GetType().GetProperties();

                foreach (var property in properties)
                {
                    // Skip validation if the property is in the excluded list
                    if (_excludedProperties.Contains(property.Name))
                    {
                        continue;
                    }

                    // If the property is of type string, validate it
                    if (property.PropertyType == typeof(string))
                    {
                        var value = property.GetValue(arg)?.ToString();
                        if (value != null && !Regex.IsMatch(value, _pattern))
                        {
                            // Collect the error for this property
                            validationErrors.Add($"{property.Name} contains invalid characters. Only alphanumeric characters and underscores are allowed.");
                        }
                    }

                    // If the property is a List<string>, validate each item in the list
                    if (property.PropertyType == typeof(System.Collections.Generic.List<string>))
                    {
                        var list = property.GetValue(arg) as System.Collections.Generic.List<string>;
                        if (list != null)
                        {
                            foreach (var item in list)
                            {
                                if (!Regex.IsMatch(item, _pattern))
                                {
                                    // Collect the error for this list item
                                    validationErrors.Add($"One or more items in the list '{property.Name}' contain invalid characters. Only alphanumeric characters and underscores are allowed.");
                                    break;
                                }
                            }
                        }
                    }
                }
            }

            // If there are any validation errors, return them in the response
            if (validationErrors.Any())
            {
                context.Result = new BadRequestObjectResult(new { Errors = validationErrors });
            }
        }

        public void OnActionExecuted(ActionExecutedContext context) { }

    }
}
