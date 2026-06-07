using Renamer.Domain.Models;

namespace Renamer.Domain.Rules;

public interface IRenameRule
{
    string Name { get; }
    RenameResult Apply(RenamingFile file);
}
