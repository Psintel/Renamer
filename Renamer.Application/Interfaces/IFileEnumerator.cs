using System.Collections.Generic;

namespace Renamer.Application.Interfaces;

public interface IFileEnumerator
{
    IReadOnlyList<string> Enumerate(IEnumerable<string> paths);
}
