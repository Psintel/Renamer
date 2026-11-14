namespace Renamer.Domain.Enums;

public enum RenameStatus
{
    // Rule was successfully applied.
    // The resulting name may be unchanged.
    Success,

    // Rule is valid but is not applicable to this file.
    Skipped,

    // Rule could not be applied because of invalid
    // configuration or an invalid operation.
    Failed
}