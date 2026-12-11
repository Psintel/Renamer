using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Renamer.App.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public sealed class RequiredWhenAttribute : ValidationAttribute
{
    private readonly string _propertyName;
    private readonly object?[] _values;

    public RequiredWhenAttribute(string propertyName, params object?[] values)
    {
        _propertyName = propertyName;
        _values = values;

        ErrorMessage = "{0} is required.";
    }

    protected override ValidationResult? IsValid(
        object? value,
        ValidationContext validationContext)
    {
        var instance = validationContext.ObjectInstance;

        if (instance is null)
            return ValidationResult.Success;

        var property = instance.GetType().GetProperty(_propertyName);

        if (property is null)
            return ValidationResult.Success;

        object? current = property.GetValue(instance);

        if (!_values.Any(x => Equals(x, current)))
            return ValidationResult.Success;

        var isEmpty = value switch
        {
            null => true,
            string text => string.IsNullOrWhiteSpace(text),
            _ => false
        };

        return isEmpty
            ? new ValidationResult(
                FormatErrorMessage(validationContext.DisplayName),
                [validationContext.MemberName!])
            : ValidationResult.Success;
    }
}
