using System.Text.Json;

namespace Renamer.Application.DTOs;

public class RuleDto
{
    public string Type { get; set; } = string.Empty;

    public JsonElement Options { get; set; }

    public bool IsEnabled { get; set; } = true;
}