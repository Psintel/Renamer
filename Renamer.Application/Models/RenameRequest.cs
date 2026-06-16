using System.Collections.Generic;
using Renamer.Application.DTOs;

namespace Renamer.Application.Models;

public class RenameRequest
{
    public IReadOnlyCollection<string> FilePaths { get; init; } = new List<string>();
    public IReadOnlyCollection<RuleDto> Rules { get; init; } = new List<RuleDto>();
}