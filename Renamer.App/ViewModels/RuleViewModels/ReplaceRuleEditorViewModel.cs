using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using Renamer.App.Services.RuleDescriptions;
using Renamer.Domain.Rules;
using Renamer.Domain.Rules.ReplaceRule;
using Renamer.Domain.Rules.ReplaceRule.Modes;

namespace Renamer.App.ViewModels.RuleViewModels;

public partial class ReplaceRuleEditorViewModel : RuleEditorViewModelBase, ISkipExtensionEditor
{
    private readonly ReplaceRuleOptions _options;

    public ReplaceRuleEditorViewModel(ReplaceRuleOptions options)
    {
        _options = options;

        Find = options.Find;
        Replace = options.Replace;
        Occurrence = options.Occurrence;
        MatchCase = options.MatchCase;
        WholeWord = options.WholeWord;
        SkipExtension = options.SkipExtension;

        Validate();
    }

    public override IRuleOptions Options => _options;

    public override string Description => ReplaceRuleDescription.Format(_options);

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Display(Name = "Text to search for")]
    [Required(ErrorMessage = "{0} is required.")]
    public partial string? Find { get; set; }

    partial void OnFindChanged(string? value) => _options.Find = value;

    [ObservableProperty]
    public partial string Replace { get; set; } = string.Empty;

    partial void OnReplaceChanged(string value) => _options.Replace = value;

    [ObservableProperty]
    public partial ReplaceOccurrence Occurrence { get; set; }

    partial void OnOccurrenceChanged(ReplaceOccurrence value)
    {
        _options.Occurrence = value;

        OnPropertyChanged(nameof(ReplaceAll));
        OnPropertyChanged(nameof(ReplaceFirst));
        OnPropertyChanged(nameof(ReplaceLast));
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

    public bool ReplaceAll
    {
        get => Occurrence == ReplaceOccurrence.All;
        set
        {
            if (value)
                Occurrence = ReplaceOccurrence.All;
        }
    }

    public bool ReplaceFirst
    {
        get => Occurrence == ReplaceOccurrence.First;
        set
        {
            if (value)
                Occurrence = ReplaceOccurrence.First;
        }
    }

    public bool ReplaceLast
    {
        get => Occurrence == ReplaceOccurrence.Last;
        set
        {
            if (value)
                Occurrence = ReplaceOccurrence.Last;
        }
    }
}
