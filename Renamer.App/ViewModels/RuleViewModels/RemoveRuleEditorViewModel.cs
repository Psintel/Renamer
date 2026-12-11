using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using Renamer.App.Validation;
using Renamer.Application.DTOs;
using Renamer.Domain.Rules.RemoveRule;
using Renamer.Domain.Rules.RemoveRule.Modes;

namespace Renamer.App.ViewModels.RuleViewModels;

public partial class RemoveRuleEditorViewModel : ObservableValidator
{
    public RemoveRuleEditorViewModel()
    {
        ErrorsChanged += (_, _) => RefreshApplyBlockReason();

        ValidateAllProperties();

        RefreshApplyBlockReason();
    }

    private string _applyBlockReason = string.Empty;

    /// <summary>
    /// The reason why the Apply button is blocked. It is empty when the rule is ready.
    /// </summary>
    public string ApplyBlockReason
    {
        get => _applyBlockReason;
        private set => SetProperty(ref _applyBlockReason, value);
    }

    private void RefreshApplyBlockReason()
    {
        var reasons = GetErrors()
            .Select(x => x.ErrorMessage)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct()
            .ToList();

        ApplyBlockReason = reasons.Count == 0
            ? string.Empty
            : "Apply is blocked: " + string.Join(" ", reasons);
    }

    [ObservableProperty]
    public partial RemoveModeFrom ModeFrom { get; set; }

    partial void OnModeFromChanged(RemoveModeFrom value)
    {
        OnPropertyChanged(nameof(FromPosition));
        OnPropertyChanged(nameof(FromSeparator));
        
        ValidateProperty(Position, nameof(Position));
        ValidateProperty(Separator, nameof(Separator));
    }

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [DisplayName("Start position")]
    [RequiredWhen(nameof(ModeFrom), RemoveModeFrom.Position)]
    [Range(1, 999)]
    public partial int? Position { get; set; }

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [DisplayName("Start separator")]
    [RequiredWhen(nameof(ModeFrom), RemoveModeFrom.Separator)]
    public partial string? Separator { get; set; }

    [ObservableProperty]
    public partial RemoveModeTo ModeTo { get; set; }

    partial void OnModeToChanged(RemoveModeTo value)
    {
        OnPropertyChanged(nameof(ToCount));
        OnPropertyChanged(nameof(ToSeparator));
        OnPropertyChanged(nameof(ToTheEnd));

        ValidateProperty(Count, nameof(Count));
        ValidateProperty(SeparatorTo, nameof(SeparatorTo));
    }

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [DisplayName("Count")]
    [RequiredWhen(nameof(ModeTo), RemoveModeTo.Count)]
    [Range(1, 999)]
    public partial int? Count { get; set; }

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [DisplayName("End separator")]
    [RequiredWhen(nameof(ModeTo), RemoveModeTo.Separator)]
    public partial string? SeparatorTo { get; set; }

    public bool ToTheEnd
    {
        get => ModeTo == RemoveModeTo.ToTheEnd;
        set
        {
            if (value)
                ModeTo = RemoveModeTo.ToTheEnd;
        }
    }

    [ObservableProperty]
    public partial bool SkipExtension { get; set; }

    [ObservableProperty]
    public partial bool ReverseCounter { get; set; }

    [ObservableProperty]
    public partial bool DontRemoveSeparators { get; set; }

    public RemoveRuleEditorViewModel(RemoveRuleOptions options) : this()
    {
        ModeFrom = options.ModeFrom;
        Position = options.Position + 1;
        Separator = options.Separator;
        SkipExtension = options.SkipExtension;
        ReverseCounter = options.ReverseCounter;
        DontRemoveSeparators = options.DontRemoveSeparators;
        ModeTo = options.ModeTo;
        Count = options.Count;
        SeparatorTo = options.SeparatorTo;
    }

    public RuleDto CreateRuleDto()
    {
        return new RuleDto()
        {
            Options = new RemoveRuleOptions()
            {
                ModeFrom = ModeFrom,
                Position = Position - 1,
                Separator = Separator,
                SkipExtension = SkipExtension,
                ReverseCounter = ReverseCounter,
                Count = Count,
                SeparatorTo = SeparatorTo,
                DontRemoveSeparators = DontRemoveSeparators,
                ModeTo = ModeTo
            }
        };
    }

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
}
