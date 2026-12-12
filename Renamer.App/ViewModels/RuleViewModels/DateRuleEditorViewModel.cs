using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using Renamer.App.Services.RuleDescriptions;
using Renamer.Domain.Rules;
using Renamer.Domain.Rules.DateRule;
using Renamer.Domain.Rules.DateRule.Modes;

namespace Renamer.App.ViewModels.RuleViewModels;

public partial class DateRuleEditorViewModel : RuleEditorViewModelBase, ISkipExtensionEditor
{
    private readonly DateRuleOptions _options;

    public DateRuleEditorViewModel(DateRuleOptions options)
    {
        _options = options;

        FindPattern = options.FindPattern;
        ReplacePattern = options.ReplacePattern;
        Occurrence = options.Occurrence;
        WholeWord = options.WholeWord;
        SkipExtension = options.SkipExtension;

        Validate();
    }

    public override IRuleOptions Options => _options;

    public override string Description => DateRuleDescription.Format(_options);

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Display(Name = "Find pattern")]
    [Required(ErrorMessage = "{0} is required.")]
    public partial string FindPattern { get; set; } = string.Empty;

    partial void OnFindPatternChanged(string value) => _options.FindPattern = value;

    [ObservableProperty]
    public partial string ReplacePattern { get; set; } = string.Empty;

    partial void OnReplacePatternChanged(string value) => _options.ReplacePattern = value;

    [ObservableProperty]
    public partial DateOccurrence Occurrence { get; set; }

    partial void OnOccurrenceChanged(DateOccurrence value)
    {
        _options.Occurrence = value;

        OnPropertyChanged(nameof(IsFirst));
        OnPropertyChanged(nameof(IsLast));
        OnPropertyChanged(nameof(IsAll));
    }

    [ObservableProperty]
    public partial bool WholeWord { get; set; }

    partial void OnWholeWordChanged(bool value) => _options.WholeWord = value;

    [ObservableProperty]
    public partial bool SkipExtension { get; set; }

    partial void OnSkipExtensionChanged(bool value) => _options.SkipExtension = value;

    public bool IsFirst
    {
        get => Occurrence == DateOccurrence.First;
        set { if (value) Occurrence = DateOccurrence.First; }
    }

    public bool IsLast
    {
        get => Occurrence == DateOccurrence.Last;
        set { if (value) Occurrence = DateOccurrence.Last; }
    }

    public bool IsAll
    {
        get => Occurrence == DateOccurrence.All;
        set { if (value) Occurrence = DateOccurrence.All; }
    }
}
