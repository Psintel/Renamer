using Renamer.Domain.Enums;

namespace Renamer.Application.Models;

public sealed record FileExecutionResult(
    string OriginalPath,
    string CurrentPath,
    ExecutionStatus Status,
    string? ErrorMessage = null);