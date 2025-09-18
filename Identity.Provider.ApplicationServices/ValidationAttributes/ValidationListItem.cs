using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.ApplicationServices.ValidationAttributes
{
    public class ValidListItemsAttribute : ValidationAttribute
    {
        private readonly string _pattern;

        public ValidListItemsAttribute(string pattern)
        {
            _pattern = pattern;
        }

        public override bool IsValid(object value)
        {
            if (value is IEnumerable<string> list)
            {
                return list.All(item => System.Text.RegularExpressions.Regex.IsMatch(item, _pattern));
            }

            return false;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} contains invalid items. Only alphanumeric characters and underscores are allowed.";
        }
    }
}
