using Terminal.Gui;
using Renamer.Application.DTOs;
using Renamer.Application.Models;
using Renamer.Application.Services;
using Renamer.Domain.Rules;
using Renamer.Domain.Rules.CaseRule;
using Renamer.Domain.Rules.DateRule;
using Renamer.Domain.Rules.ExcludeRule;
using Renamer.Domain.Rules.InsertRule;
using Renamer.Domain.Rules.RemoveRule;
using Renamer.Domain.Rules.ReplaceRule;
using Renamer.Domain.Rules.TrimRule;
using Renamer.Infrastructure.FileSystem;

namespace Renamer.Tui;

internal static class Program
{
    private static void Main()
    {
        Terminal.Gui.Application.Init();
        try { new RenamerScreen().Run(); }
        finally { Terminal.Gui.Application.Shutdown(); }
    }
}

internal sealed class RenamerScreen
{
    private readonly PhysicalFileSystem fileSystem = new();
    private readonly List<string> paths = new();
    private readonly List<RuleDto> rules = new();
    private readonly ListView filesView = new();
    private readonly ListView rulesView = new();
    private readonly Label status = new();
    private readonly RenameService service;
    private PreviewResult? preview;

    public RenamerScreen()
    {
        service = new RenameService(fileSystem, new RuleFactory(), new FileMapper(),
            new RenameBatchExecutor(fileSystem), new RenamePlanner(PathComparison.Comparer));
    }

    public void Run()
    {
        var window = new Window("Renamer TUI — Tab: navigation, arrows: select") { Width = Dim.Fill(), Height = Dim.Fill() };
        var addFiles = new Button(0, 0, "Add path");
        var removeFile = new Button(16, 0, "Remove file");
        var addRule = new Button(0, 2, "Add rule");
        var editRule = new Button(16, 2, "Edit");
        var deleteRule = new Button(27, 2, "Delete");
        var up = new Button(40, 2, "Up");
        var down = new Button(50, 2, "Down");
        var toggle = new Button(62, 2, "On/Off");
        var rename = new Button(0, 4, "Rename");
        var quit = new Button(16, 4, "Quit");
        status.X = 30; status.Y = 4; status.Width = Dim.Fill(); status.Height = 1;
        var ruleLabel = new Label(0, 6, "Rules (top to bottom):");
        rulesView.X = 0; rulesView.Y = 7; rulesView.Width = Dim.Fill(); rulesView.Height = 5;
        var filesLabel = new Label(0, 12, "Preview: original → new name [status]");
        filesView.X = 0; filesView.Y = 13; filesView.Width = Dim.Fill(); filesView.Height = Dim.Fill();
        window.Add(addFiles, removeFile, addRule, editRule, deleteRule, up, down, toggle, rename, quit,
            status, ruleLabel, rulesView, filesLabel, filesView);
        addFiles.Clicked += AddPath;
        removeFile.Clicked += () => { if (Selected(filesView, paths.Count) is int i) { paths.RemoveAt(i); Refresh(); } };
        addRule.Clicked += AddRule;
        editRule.Clicked += EditRule;
        deleteRule.Clicked += () => { if (Selected(rulesView, rules.Count) is int i) { rules.RemoveAt(i); Refresh(); } };
        up.Clicked += () => MoveRule(-1);
        down.Clicked += () => MoveRule(1);
        toggle.Clicked += () => { if (Selected(rulesView, rules.Count) is int i) { rules[i].IsEnabled = !rules[i].IsEnabled; Refresh(); } };
        rename.Clicked += Rename;
        quit.Clicked += () => Terminal.Gui.Application.RequestStop();
        Terminal.Gui.Application.Top.Add(window);
        Refresh();
        Terminal.Gui.Application.Run();
    }

    private static int? Selected(ListView view, int count) => view.SelectedItem >= 0 && view.SelectedItem < count ? view.SelectedItem : null;

    private void AddPath()
    {
        var input = Prompt("Add file or directory", "Path (directories are recursive):", "");
        if (input is null) return;
        try
        {
            var path = Path.GetFullPath(input);
            if (!File.Exists(path) && !Directory.Exists(path)) { Error("Path does not exist."); return; }
            var found = new Renamer.Application.Services.FileEnumerator(fileSystem).Enumerate(new[] { path });
            foreach (var file in found.Select(Path.GetFullPath))
                if (!paths.Contains(file, PathComparison.Comparer)) paths.Add(file);
            if (found.Count == 0) Error("No files found. Inaccessible directories may have been skipped.");
            Refresh();
        }
        catch (Exception ex) { Error(ex.Message); }
    }

    private void AddRule()
    {
        var kinds = new IRuleOptions[] { new ReplaceRuleOptions(), new RemoveRuleOptions(), new InsertRuleOptions(),
            new CaseRuleOptions(), new TrimRuleOptions(), new ExcludeRuleOptions(), new DateRuleOptions() };
        var choice = Choose("Choose rule", kinds.Select(x => x.Title).ToArray());
        if (choice is null) return;
        var options = kinds[choice.Value];
        if (EditOptions(options)) { rules.Add(new RuleDto { Options = options, IsEnabled = true }); Refresh(); }
    }

    private void EditRule()
    {
        if (Selected(rulesView, rules.Count) is not int i) return;
        var copy = rules[i].Options.Copy();
        if (EditOptions(copy)) { rules[i].Options = copy; Refresh(); }
    }

    private static bool EditOptions(IRuleOptions options)
    {
        var properties = options.GetType().GetProperties().Where(p => p.CanRead && p.CanWrite).ToArray();
        while (true)
        {
            var labels = properties.Select(p => $"{p.Name}: {p.GetValue(options) ?? "(empty)"}").Append("Save rule").ToArray();
            var selected = Choose($"Edit {options.Title} (Esc cancels)", labels);
            if (selected is null) return false;
            if (selected == properties.Length) return true;
            var p = properties[selected.Value];
            var type = Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType;
            if (type == typeof(bool)) { p.SetValue(options, !(bool)p.GetValue(options)!); continue; }
            if (type.IsEnum)
            {
                var names = Enum.GetNames(type);
                var value = Choose(p.Name, names);
                if (value is not null) p.SetValue(options, Enum.Parse(type, names[value.Value]));
                continue;
            }
            var text = Prompt(p.Name, type == typeof(int) ? "Integer (empty clears):" : "Value:", p.GetValue(options)?.ToString() ?? "");
            if (text is null) continue;
            if (type == typeof(int))
            {
                if (text.Length == 0 && Nullable.GetUnderlyingType(p.PropertyType) != null) p.SetValue(options, null);
                else if (int.TryParse(text, out var number)) p.SetValue(options, number);
                else Error("Enter a valid integer.");
            }
            else p.SetValue(options, text);
        }
    }

    private void MoveRule(int direction)
    {
        if (Selected(rulesView, rules.Count) is not int i || i + direction < 0 || i + direction >= rules.Count) return;
        (rules[i], rules[i + direction]) = (rules[i + direction], rules[i]);
        Refresh(); rulesView.SelectedItem = i + direction;
    }

    private RenameRequest Request() => new() { FilePaths = paths.ToArray(), Rules = rules.ToArray() };

    private void Refresh()
    {
        rulesView.SetSource(rules.Select(r => $"[{(r.IsEnabled ? "x" : " ")}] {r.Options.Title}: " +
            string.Join(", ", r.Options.GetType().GetProperties().Where(p => p.CanWrite).Select(p => $"{p.Name}={p.GetValue(r.Options)}"))).ToList());
        try
        {
            preview = service.Preview(Request());
            filesView.SetSource(preview.Items.Select(p => $"{p.OriginalPath} → {p.NewPath} [{p.Status}{(p.Conflict != Renamer.Application.Enums.ConflictKind.None ? ", " + p.Conflict : "")}{(p.RuleError != null ? ", " + p.RuleError.Message : "")}]").ToList());
            status.Text = $"{paths.Count} files; {(preview.HasErrors || preview.HasConflicts ? "resolve errors/conflicts" : "preview ready")}";
        }
        catch (Exception ex) { preview = null; filesView.SetSource(new List<string>()); status.Text = "Preview failed: " + ex.Message; }
    }

    private void Rename()
    {
        if (paths.Count == 0 || rules.All(r => !r.IsEnabled)) { Error("Add files and enable at least one rule."); return; }
        // Execute recalculates the pipeline; random names would differ from the preview.
        if (rules.Any(r => r.IsEnabled && r.Options is InsertRuleOptions { UseRandomText: true }))
        { Error("Random text cannot be safely previewed in the TUI. Disable it before renaming."); return; }
        Refresh();
        if (preview is null || preview.HasErrors || preview.HasConflicts) { Error("Resolve preview errors and conflicts first."); return; }
        if (MessageBox.Query("Confirm", $"Rename {paths.Count} files? Check the preview first.", 1, "Rename", "Cancel") != 0) return;
        try
        {
            var result = service.Execute(Request());
            paths.Clear(); paths.AddRange(result.Items.Select(x => x.CurrentPath).Distinct(PathComparison.Comparer));
            var failures = string.Join("\n", result.Items.Where(x => x.ErrorMessage != null).Select(x => $"{x.CurrentPath}: {x.ErrorMessage}"));
            MessageBox.Query("Result", $"Renamed: {result.RenamedCount}; skipped: {result.SkippedCount}; failed: {result.FailedCount}\n{failures}", "OK");
            Refresh();
        }
        catch (Exception ex) { Error(ex.Message); Refresh(); }
    }

    private static void Error(string message) => MessageBox.ErrorQuery("Renamer", message, "OK");

    private static string? Prompt(string title, string label, string initial)
    {
        string? result = null;
        var dialog = new Dialog(title, 70, 9);
        var field = new TextField(initial) { X = 1, Y = 2, Width = Dim.Fill(2) };
        var ok = new Button("OK"); var cancel = new Button("Cancel");
        dialog.Add(new Label(1, 0, label), field); dialog.AddButton(ok); dialog.AddButton(cancel);
        ok.Clicked += () => { result = field.Text.ToString(); Terminal.Gui.Application.RequestStop(); };
        cancel.Clicked += () => Terminal.Gui.Application.RequestStop();
        Terminal.Gui.Application.Run(dialog);
        return result;
    }

    private static int? Choose(string title, string[] items)
    {
        int? result = null;
        var dialog = new Dialog(title, 70, 18);
        var list = new ListView(items.ToList()) { X = 1, Y = 0, Width = Dim.Fill(2), Height = Dim.Fill(1) };
        var ok = new Button("Select"); var cancel = new Button("Cancel");
        dialog.Add(list); dialog.AddButton(ok); dialog.AddButton(cancel);
        ok.Clicked += () => { result = Selected(list, items.Length); Terminal.Gui.Application.RequestStop(); };
        cancel.Clicked += () => Terminal.Gui.Application.RequestStop();
        Terminal.Gui.Application.Run(dialog);
        return result;
    }
}
