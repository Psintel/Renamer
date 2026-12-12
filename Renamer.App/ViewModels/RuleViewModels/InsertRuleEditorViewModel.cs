using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using Renamer.App.Services.RuleDescriptions;
using Renamer.App.Validation;
using Renamer.Domain.Rules;
using Renamer.Domain.Rules.InsertRule;
using Renamer.Domain.Rules.InsertRule.Modes;

namespace Renamer.App.ViewModels.RuleViewModels;

public partial class InsertRuleEditorViewModel : RuleEditorViewModelBase, ISkipExtensionEditor
{
    private readonly InsertRuleOptions _options;

    public InsertRuleEditorViewModel(InsertRuleOptions options)
    {
        _options = options;

        Mode = options.Mode;
        Direction = options.Direction;
        Position = options.Position;
        Separator = options.Separator;
        Text = options.Text;
        UseRandomText = options.UseRandomText;
        RandomLength = options.RandomLength;
        RandomLetters = options.RandomLetters;
        RandomDigits = options.RandomDigits;
        RandomCustom = options.RandomCustom;
        SkipExtension = options.SkipExtension;

        Validate();
    }

    public override IRuleOptions Options => _options;

    public override string Description => InsertRuleDescription.Format(_options);

    [ObservableProperty]
    public partial InsertMode Mode { get; set; }

    partial void OnModeChanged(InsertMode value)
    {
        _options.Mode = value;

        OnPropertyChanged(nameof(AtPosition));
        OnPropertyChanged(nameof(AfterSeparator));
        OnPropertyChanged(nameof(BeforeSeparator));

        ValidateProperty(Position, nameof(Position));
        ValidateProperty(Separator, nameof(Separator));
    }

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Display(Name = "Position")]
    [RequiredWhen(nameof(Mode), InsertMode.Position)]
    [Range(1, 999)]
    public partial int? Position { get; set; }

    partial void OnPositionChanged(int? value) => _options.Position = value;

    [ObservableProperty]
    public partial PositionDirection Direction { get; set; }

    partial void OnDirectionChanged(PositionDirection value)
    {
        _options.Direction = value;

        OnPropertyChanged(nameof(FromStart));
        OnPropertyChanged(nameof(FromEnd));
    }

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Display(Name = "Separator")]
    [RequiredWhen(nameof(Mode), InsertMode.After, InsertMode.Before)]
    public partial string? Separator { get; set; }

    partial void OnSeparatorChanged(string? value) => _options.Separator = value;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Display(Name = "Text to insert")]
    [RequiredWhen(nameof(UseRandomText), false)]
    public partial string Text { get; set; } = string.Empty;

    partial void OnTextChanged(string value) => _options.Text = value;

    [ObservableProperty]
    public partial bool UseRandomText { get; set; }

    partial void OnUseRandomTextChanged(bool value)
    {
        _options.UseRandomText = value;

        ValidateProperty(Text, nameof(Text));
        ValidateProperty(RandomLength, nameof(RandomLength));
    }

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Display(Name = "Length")]
    [RequiredWhen(nameof(UseRandomText), true)]
    [Range(1, 999)]
    public partial int? RandomLength { get; set; }

    partial void OnRandomLengthChanged(int? value) => _options.RandomLength = value;

    [ObservableProperty]
    public partial bool RandomLetters { get; set; } = true;

    partial void OnRandomLettersChanged(bool value) => _options.RandomLetters = value;

    [ObservableProperty]
    public partial bool RandomDigits { get; set; } = true;

    partial void OnRandomDigitsChanged(bool value) => _options.RandomDigits = value;

    [ObservableProperty]
    public partial string? RandomCustom { get; set; }

    partial void OnRandomCustomChanged(string? value) => _options.RandomCustom = value;

    [ObservableProperty]
    public partial bool SkipExtension { get; set; }

    partial void OnSkipExtensionChanged(bool value) => _options.SkipExtension = value;

    public bool AtPosition
    {
        get => Mode == InsertMode.Position;
        set
        {
            if (value)
                Mode = InsertMode.Position;
        }
    }

    public bool AfterSeparator
    {
        get => Mode == InsertMode.After;
        set
        {
            if (value)
                Mode = InsertMode.After;
        }
    }

    public bool BeforeSeparator
    {
        get => Mode == InsertMode.Before;
        set
        {
            if (value)
                Mode = InsertMode.Before;
        }
    }

    public bool FromStart
    {
        get => Direction == PositionDirection.FromStart;
        set
        {
            if (value)
                Direction = PositionDirection.FromStart;
        }
    }

    public bool FromEnd
    {
        get => Direction == PositionDirection.FromEnd;
        set
        {
            if (value)
                Direction = PositionDirection.FromEnd;
        }
    }
}
