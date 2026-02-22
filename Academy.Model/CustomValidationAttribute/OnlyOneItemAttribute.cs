using Academy.Model.Resources;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace Academy.Models.CustomValidationAttribute
{
    public class OnlyOneItemAttribute : ValidationAttribute
    {

        //protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        //{

        //    var list = value as ICollection;
        //    if (list == null || list.Count > 1)
        //    {
        //        return new ValidationResult("It is mandatory and must contain exactly one item.");
        //    }
        //    return ValidationResult.Success;
        //}
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var list = value as IEnumerable;
            if (list == null)
            {
                return new ValidationResult("Invalid list.");
            }

            int selectedCount = 0;

            foreach (var item in list)
            {
                var isSelectedProp = item.GetType().GetProperty("IsSelected");
                if (isSelectedProp == null)
                {
                    return new ValidationResult("Item does not contain 'IsSelected' property.");
                }

                var isSelected = isSelectedProp.GetValue(item) as bool?;
                if (isSelected == true)
                {
                    selectedCount++;
                }

                if (selectedCount > 1)
                {
                    return new ValidationResult("Only one item can be selected.");
                }
            }

            if (selectedCount == 0)
            {
                return new ValidationResult("Exactly one item must be selected.");
            }

            return ValidationResult.Success;
        }


    }
}
