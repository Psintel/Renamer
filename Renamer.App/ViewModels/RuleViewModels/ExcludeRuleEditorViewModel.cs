using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using Renamer.App.Services.RuleDescriptions;
using Renamer.App.Validation;
using Renamer.Domain.Rules;
using Renamer.Domain.Rules.ExcludeRule;
using Renamer.Domain.Rules.ExcludeRule.Modes;

namespace Renamer.App.ViewModels.RuleViewModels;

public partial class ExcludeRuleEditorViewModel : RuleEditorViewModelBase, ISkipExtensionEditor
{
    private readonly ExcludeRuleOptions _options;

    public ExcludeRuleEditorViewModel(ExcludeRuleOptions options)
    {
        _options = options;

        Pattern = options.Pattern;
        Occurrence = options.Occurrence;
        MatchCase = options.MatchCase;
        WholeWord = options.WholeWord;
        SkipExtension = options.SkipExtension;

        Validate();
    }

    public override IRuleOptions Options => _options;

    public override string Description => ExcludeRuleDescription.Format(_options);

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Display(Name = "Pattern to exclude")]
    [Required(ErrorMessage = "{0} is required.")]
    public partial string? Pattern { get; set; }

    partial void OnPatternChanged(string? value) => _options.Pattern = value;

    [ObservableProperty]
    public partial ExcludeOccurrence Occurrence { get; set; }

    partial void OnOccurrenceChanged(ExcludeOccurrence value)
    {
        _options.Occurrence = value;

        OnPropertyChanged(nameof(ExcludeAll));
        OnPropertyChanged(nameof(ExcludeFirst));
        OnPropertyChanged(nameof(ExcludeLast));
    }

    [ObservableProperty]
    public partial bool MatchCase { get; set; } = true;

    partial void OnMatchCaseChanged(bool value) => _options.MatchCase = value;

    [ObservableProperty]
    public partial bool WholeWord { get; set; }

    partial void OnWholeWordChanged(bool value) => _options.WholeWord = value;

    [ObservableProperty]
    public partial bool SkipExtension { get; set; }

    partial void OnSkipExtensionChanged(bool value) => _options.SkipExtension = value;

    public bool ExcludeAll
    {
        get => Occurrence == ExcludeOccurrence.All;
        set { if (value) Occurrence = ExcludeOccurrence.All; }
    }

    public bool ExcludeFirst
    {
        get => Occurrence == ExcludeOccurrence.First;
        set { if (value) Occurrence = ExcludeOccurrence.First; }
    }

    public bool ExcludeLast
    {
        get => Occurrence == ExcludeOccurrence.Last;
        set { if (value) Occurrence = ExcludeOccurrence.Last; }
    }
}
