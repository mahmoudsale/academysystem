using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Academy.Models.CustomValidationAttribute
{
    public class RequiredAchivedPercentageIfAttribute : ValidationAttribute
    {
        private string DependentProperty { get; set; }
        private object TargetValue { get; set; }

        public RequiredAchivedPercentageIfAttribute(string dependentProperty, object targetValue)
        {
            DependentProperty = dependentProperty;
            TargetValue = targetValue;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            object instance = validationContext.ObjectInstance;
            var dependentValue = instance.GetType().GetProperty(DependentProperty).GetValue(instance, null);

            //if (dependentValue == null || (dependentValue.Equals(TargetValue) && (value == null || string.IsNullOrWhiteSpace(value.ToString()))))
            //{
            //    return new ValidationResult(ErrorMessage);
            //}

            if (dependentValue != null &&  !string.IsNullOrEmpty(dependentValue.ToString()) && value == null)
            {
                return new ValidationResult(ErrorMessage);
            }
            //if (dependentValue != null && !string.IsNullOrEmpty(dependentValue.ToString()) && !string.IsNullOrEmpty(value.ToString()) == null)
            //{
            //    return new ValidationResult(ErrorMessage);
            //}

            return ValidationResult.Success;
        }
    }
}
