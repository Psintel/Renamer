using Renamer.Domain.Models;

namespace Renamer.Domain.Rules;

public abstract class RenameRuleBase : IRenameRule
{
    public abstract string Name { get; }

    public bool IsEnabled { get; set; } = true;

    public RenameResult Apply(RenamingFile file)
    {
        if (!IsEnabled)
            return RenameResult.Skipped(file);

        var newFile = ApplyInternal(file);

        return RenameResult.Success(file, newFile, Name);
    }

    protected abstract RenamingFile ApplyInternal(RenamingFile file);
}