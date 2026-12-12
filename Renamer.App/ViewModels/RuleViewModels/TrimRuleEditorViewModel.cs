using CommunityToolkit.Mvvm.ComponentModel;
using Renamer.App.Services.RuleDescriptions;
using Renamer.Domain.Rules;
using Renamer.Domain.Rules.TrimRule;

namespace Renamer.App.ViewModels.RuleViewModels;

public partial class TrimRuleEditorViewModel : RuleEditorViewModelBase, ISkipExtensionEditor
{
    private readonly TrimRuleOptions _options;

    public TrimRuleEditorViewModel(TrimRuleOptions options)
    {
        _options = options;

        TrimSpaces = options.TrimSpaces;
        RemoveEmojis = options.RemoveEmojis;
        ReplaceDiacritics = options.ReplaceDiacritics;
        SkipExtension = options.SkipExtension;

        Validate();
    }

    public override IRuleOptions Options => _options;

    public override string Description => TrimRuleDescription.Format(_options);

    [ObservableProperty]
    public partial bool TrimSpaces { get; set; }

    partial void OnTrimSpacesChanged(bool value) => _options.TrimSpaces = value;

    [ObservableProperty]
    public partial bool RemoveEmojis { get; set; }

    partial void OnRemoveEmojisChanged(bool value) => _options.RemoveEmojis = value;

    [ObservableProperty]
    public partial bool ReplaceDiacritics { get; set; }

    partial void OnReplaceDiacriticsChanged(bool value) => _options.ReplaceDiacritics = value;

    [ObservableProperty]
    public partial bool SkipExtension { get; set; }

    partial void OnSkipExtensionChanged(bool value) => _options.SkipExtension = value;
}
