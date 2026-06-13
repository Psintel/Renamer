namespace Renamer.Application.DTOs;

public class RuleDto
{
    public string Type { get; set; } = string.Empty;

    public Dictionary<string, string> Parameters { get; set; }
        = new();
}