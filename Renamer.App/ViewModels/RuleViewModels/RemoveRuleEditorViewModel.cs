using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using Renamer.App.Services.RuleDescriptions;
using Renamer.App.Validation;
using Renamer.Domain.Rules;
using Renamer.Domain.Rules.RemoveRule;
using Renamer.Domain.Rules.RemoveRule.Modes;

namespace Renamer.App.ViewModels.RuleViewModels;

public partial class RemoveRuleEditorViewModel : RuleEditorViewModelBase, ISkipExtensionEditor
{
    private readonly RemoveRuleOptions _options;

    public RemoveRuleEditorViewModel(RemoveRuleOptions options)
    {
        _options = options;

        ModeFrom = options.ModeFrom;
        Position = options.Position is null ? null : options.Position + 1;
        Separator = options.Separator;
        ModeTo = options.ModeTo;
        Count = options.Count;
        SeparatorTo = options.SeparatorTo;
        SkipExtension = options.SkipExtension;
        ReverseCounter = options.ReverseCounter;
        DontRemoveSeparators = options.DontRemoveSeparators;

        Validate();
    }

    public override IRuleOptions Options => _options;

    public override string Description => RemoveRuleDescription.Format(_options);

    [ObservableProperty]
    public partial RemoveModeFrom ModeFrom { get; set; }

    partial void OnModeFromChanged(RemoveModeFrom value)
    {
        _options.ModeFrom = value;

        OnPropertyChanged(nameof(FromPosition));
        OnPropertyChanged(nameof(FromSeparator));

        ValidateProperty(Position, nameof(Position));
        ValidateProperty(Separator, nameof(Separator));
    }

    /// <summary>
    /// The position is shown from one, the rule counts the characters from zero.
    /// </summary>
    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Display(Name = "Start position")]
    [RequiredWhen(nameof(ModeFrom), RemoveModeFrom.Position)]
    [Range(1, 999)]
    public partial int? Position { get; set; }

    partial void OnPositionChanged(int? value)
        => _options.Position = value is null ? null : value - 1;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Display(Name = "Start separator")]
    [RequiredWhen(nameof(ModeFrom), RemoveModeFrom.Separator)]
    public partial string? Separator { get; set; }

    partial void OnSeparatorChanged(string? value) => _options.Separator = value;

    [ObservableProperty]
    public partial RemoveModeTo ModeTo { get; set; }

    partial void OnModeToChanged(RemoveModeTo value)
    {
        _options.ModeTo = value;

        OnPropertyChanged(nameof(ToCount));
        OnPropertyChanged(nameof(ToSeparator));
        OnPropertyChanged(nameof(ToTheEnd));

        ValidateProperty(Count, nameof(Count));
        ValidateProperty(SeparatorTo, nameof(SeparatorTo));
    }

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Display(Name = "Count")]
    [RequiredWhen(nameof(ModeTo), RemoveModeTo.Count)]
    [Range(1, 999)]
    public partial int? Count { get; set; }

    partial void OnCountChanged(int? value) => _options.Count = value;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Display(Name = "End separator")]
    [RequiredWhen(nameof(ModeTo), RemoveModeTo.Separator)]
    public partial string? SeparatorTo { get; set; }

    partial void OnSeparatorToChanged(string? value) => _options.SeparatorTo = value;

    [ObservableProperty]
    public partial bool SkipExtension { get; set; }

    partial void OnSkipExtensionChanged(bool value) => _options.SkipExtension = value;

    [ObservableProperty]
    public partial bool ReverseCounter { get; set; }

    partial void OnReverseCounterChanged(bool value) => _options.ReverseCounter = value;

    [ObservableProperty]
    public partial bool DontRemoveSeparators { get; set; }

    partial void OnDontRemoveSeparatorsChanged(bool value) => _options.DontRemoveSeparators = value;

    public bool FromPosition
    {
        get => ModeFrom == RemoveModeFrom.Position;
        set
        {
            if (value)
                ModeFrom = RemoveModeFrom.Position;
        }
    }

    public bool FromSeparator
    {
        get => ModeFrom == RemoveModeFrom.Separator;
        set
        {
            if (value)
                ModeFrom = RemoveModeFrom.Separator;
        }
    }

    public bool ToSeparator
    {
        get => ModeTo == RemoveModeTo.Separator;
        set
        {
            if (value)
                ModeTo = RemoveModeTo.Separator;
        }
    }

    public bool ToCount
    {
        get => ModeTo == RemoveModeTo.Count;
        set
        {
            if (value)
                ModeTo = RemoveModeTo.Count;
        }
    }

    public bool ToTheEnd
    {
        get => ModeTo == RemoveModeTo.ToTheEnd;
        set
        {
            if (value)
                ModeTo = RemoveModeTo.ToTheEnd;
        }
    }
}
