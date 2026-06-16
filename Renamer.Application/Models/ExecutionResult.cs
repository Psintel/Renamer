namespace Renamer.Application.Models;

public class ExecutionResult
{
    public List<string> Renamed { get; }
    public List<string> Failed { get; }
    public ExecutionResult(List<string> renamed, List<string> failed)
    {
        Renamed = renamed;
        Failed = failed;
    }
}