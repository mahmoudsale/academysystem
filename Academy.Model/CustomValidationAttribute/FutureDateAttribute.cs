using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace Academy.Models.CustomValidationAttribute
{
    //public class FutureDateAttribute : ValidationAttribute
    //{
    //    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    //    {
    //        if (value is DateTime selectedDate)
    //        {
    //            if (selectedDate.Date >= DateTime.Now.Date)
    //            {
    //                return ValidationResult.Success;
    //            }
    //        }  
    //        return new ValidationResult(string.Format(ModelResources.Datemustbegreaterthanorequesltoday));
    //    }
    //}

    public class FutureDateAttribute : ValidationAttribute, IClientModelValidator
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var idProperty = validationContext.ObjectType.GetProperty("Id");
            int id = idProperty != null ? (int)idProperty.GetValue(validationContext.ObjectInstance) : 0;

            // Only validate future date when Id == 0 (new record)
            if (id != 0)
                return ValidationResult.Success;

            if (value is DateTime selectedDate)
            {
                if (selectedDate.Date >= DateTime.Now.Date)
                    return ValidationResult.Success;
            }

            return new ValidationResult(ErrorMessage);
        }

        // Enables client-side validation
        public void AddValidation(ClientModelValidationContext context)
        {
            context.Attributes.Add("data-val", "true");
            context.Attributes.Add("data-val-futuredate", ErrorMessage);
        }

        private bool MergeAttribute(IDictionary<string, string> attributes, string key, string value)
        {
            if (attributes.ContainsKey(key)) return false;
            attributes.Add(key, value);
            return true;
        }
    }
}

