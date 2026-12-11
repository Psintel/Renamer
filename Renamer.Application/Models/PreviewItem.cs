using Renamer.Application.Enums;
using Renamer.Domain.Enums;
using Renamer.Domain.Models;

namespace Renamer.Application.Models;

public record PreviewItem(
    string OriginalPath,
    string NewPath,
    RenameStatus Status,
    string? RuleName,
    RuleError? RuleError,
    ConflictKind Conflict
);
