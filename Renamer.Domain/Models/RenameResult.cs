using Renamer.Domain.Enums;

namespace Renamer.Domain.Models;

public class RenameResult
{
    public RenamingFile Original { get; }
    public RenamingFile Final { get; }

    public bool IsFailed { get; }

    public IReadOnlyList<string> Errors { get; }

    public RenameResult(
        RenamingFile original,
        RenamingFile final,
        bool isFailed,
        IEnumerable<string>? errors = null)
    {
        Original = original;
        Final = final;
        IsFailed = isFailed;
        Errors = errors?.ToList() ?? new List<string>();
    }
}