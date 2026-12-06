using System.ComponentModel.DataAnnotations;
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
        ValidateAllProperties();
    }

    [ObservableProperty]
    public partial RemoveModeFrom ModeFrom { get; set; }

    partial void OnModeFromChanged(RemoveModeFrom value)
    {
        OnPropertyChanged(nameof(FromPosition));
        OnPropertyChanged(nameof(FromSeparator));

        // The mode decides which of the inputs is required, so the inputs that
        // changed their meaning have to be validated again.
        ValidateProperty(Position, nameof(Position));
        ValidateProperty(Separator, nameof(Separator));
    }

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [RequiredWhen(nameof(ModeFrom), RemoveModeFrom.Position)]
    [Range(1, 999)]
    public partial int? Position { get; set; }

    [ObservableProperty]
    [NotifyDataErrorInfo]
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
    [RequiredWhen(nameof(ModeTo), RemoveModeTo.Count)]
    [Range(1, 999)]
    public partial int? Count { get; set; }

    [ObservableProperty]
    [NotifyDataErrorInfo]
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
