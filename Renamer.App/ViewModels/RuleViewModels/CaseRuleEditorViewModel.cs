using CommunityToolkit.Mvvm.ComponentModel;
using Renamer.App.Services.RuleDescriptions;
using Renamer.Domain.Rules;
using Renamer.Domain.Rules.CaseRule;
using Renamer.Domain.Rules.CaseRule.Modes;

namespace Renamer.App.ViewModels.RuleViewModels;

public partial class CaseRuleEditorViewModel : RuleEditorViewModelBase, ISkipExtensionEditor
{
    private readonly CaseRuleOptions _options;

    public CaseRuleEditorViewModel(CaseRuleOptions options)
    {
        _options = options;

        Mode = options.Mode;
        SkipExtension = options.SkipExtension;

        Validate();
    }

    public override IRuleOptions Options => _options;

    public override string Description => CaseRuleDescription.Format(_options);

    [ObservableProperty]
    public partial CaseMode Mode { get; set; }

    partial void OnModeChanged(CaseMode value)
    {
        _options.Mode = value;

        OnPropertyChanged(nameof(IsExtensionMode));
        OnPropertyChanged(nameof(IsTitleCase));
        OnPropertyChanged(nameof(IsLowerCase));
        OnPropertyChanged(nameof(IsUpperCase));
        OnPropertyChanged(nameof(IsInvertCase));
        OnPropertyChanged(nameof(IsFirstCapital));
        OnPropertyChanged(nameof(IsExtensionUpper));
        OnPropertyChanged(nameof(IsExtensionLower));
    }

    [ObservableProperty]
    public partial bool SkipExtension { get; set; }

    partial void OnSkipExtensionChanged(bool value) => _options.SkipExtension = value;

    public bool IsExtensionMode =>
        Mode == CaseMode.ExtensionUpper || Mode == CaseMode.ExtensionLower;

    public bool IsTitleCase
    {
        get => Mode == CaseMode.TitleCase;
        set { if (value) Mode = CaseMode.TitleCase; }
    }

    public bool IsLowerCase
    {
        get => Mode == CaseMode.LowerCase;
        set { if (value) Mode = CaseMode.LowerCase; }
    }

    public bool IsUpperCase
    {
        get => Mode == CaseMode.UpperCase;
        set { if (value) Mode = CaseMode.UpperCase; }
    }

    public bool IsInvertCase
    {
        get => Mode == CaseMode.InvertCase;
        set { if (value) Mode = CaseMode.InvertCase; }
    }

    public bool IsFirstCapital
    {
        get => Mode == CaseMode.FirstCapital;
        set { if (value) Mode = CaseMode.FirstCapital; }
    }

    public bool IsExtensionUpper
    {
        get => Mode == CaseMode.ExtensionUpper;
        set { if (value) Mode = CaseMode.ExtensionUpper; }
    }

    public bool IsExtensionLower
    {
        get => Mode == CaseMode.ExtensionLower;
        set { if (value) Mode = CaseMode.ExtensionLower; }
    }
}
