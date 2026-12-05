using System;
using System.ComponentModel.DataAnnotations;

namespace Renamer.App.Validation;

/// <summary>
/// Marks a property as required only while another property of the same object
/// holds a given value. Used by the rule editor, where every input is only
/// meaningful for one of the modes and must not block the other ones.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public sealed class RequiredWhenAttribute : ValidationAttribute
{
    private readonly string _propertyName;
    private readonly object? _value;

    public RequiredWhenAttribute(string propertyName, object? value)
    {
        _propertyName = propertyName;
        _value = value;

        ErrorMessage = "The {0} field is required.";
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

        if (!Equals(property.GetValue(instance), _value))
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
                validationContext.MemberName)
            : ValidationResult.Success;
    }
}
