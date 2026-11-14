namespace Renamer.Domain.Models;

public record RuleFailure(string RuleName, RuleError Error);