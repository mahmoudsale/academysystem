using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Academy.Models.CustomValidationAttribute
{

    public class RequiredIfAttribute : ValidationAttribute
    {
        private readonly string dependentProperty;
        private readonly bool targetValue;

        public RequiredIfAttribute(string dependentProperty, bool targetValue)
        {
            this.dependentProperty = dependentProperty;
            this.targetValue = targetValue;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var dependentPropertyValue = validationContext.ObjectType.GetProperty(dependentProperty)?.GetValue(validationContext.ObjectInstance) as bool?;

            if (dependentPropertyValue.HasValue && dependentPropertyValue.Value == targetValue)
            {
                if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                {
                    return new ValidationResult(ErrorMessage);
                }
            }

            return ValidationResult.Success;
        }
    }

}
