using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using Renamer.Application.DTOs;
using Renamer.Domain.Rules.RemoveRule;
using Renamer.Domain.Rules.RemoveRule.Modes;

namespace Renamer.App.ViewModels.RuleViewModels;

public partial class RemoveRuleEditorViewModel : ObservableValidator
{
    public RemoveRuleEditorViewModel()
    {
        ValidateAllProperties();
        ErrorsChanged += (_, e) => OnPropertyChanged(nameof(HasErrors));
    } 
    private RemoveModeFrom _modeFrom;
    public RemoveModeFrom ModeFrom
    {
        get => _modeFrom;
        set
        {
            if (!SetProperty(ref _modeFrom, value))
                return;

            OnPropertyChanged(nameof(FromPosition));
            OnPropertyChanged(nameof(FromSeparator));
        }
    }
    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required]
    [Range(1,999)]
    public partial int? Position { get; set; }
    public string? Separator { get; set; }

    private RemoveModeTo _modeTo;
    public RemoveModeTo ModeTo
    {
        get => _modeTo;
        set
        {
            if (!SetProperty(ref _modeTo, value))
                return;

            OnPropertyChanged(nameof(ToCount));
            OnPropertyChanged(nameof(ToSeparator));
            OnPropertyChanged(nameof(ToTheEnd));
        }
    }
    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required]
    [Range(1,999)]
    public partial int? Count { get; set; }
    public string? SeparatorTo { get; set; }
    public bool ToTheEnd
    {
        get => ModeTo == RemoveModeTo.ToTheEnd;
        set
        {
            if (value)
                ModeTo = RemoveModeTo.ToTheEnd;
        }
    }

    public bool SkipExtension { get; set; }
    public bool ReverseCounter { get; set; }
    public bool DontRemoveSeparators { get; set; }

    public RemoveRuleEditorViewModel(RemoveRuleOptions options) : this()
    {
        ModeFrom = options.ModeFrom;
        Position = options.Position + 1;
        Separator = options.Separator;
        ToTheEnd = options.ToTheEnd;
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
                ToTheEnd = ToTheEnd,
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