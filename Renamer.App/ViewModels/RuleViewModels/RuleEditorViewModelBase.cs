using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using Renamer.Domain.Rules;

namespace Renamer.App.ViewModels.RuleViewModels;

/// <summary>
/// The common part of the editors of the rules: the validation of the settings and the
/// reason why the Apply button is blocked. The editors of the rules share this base,
/// so a new kind of the rule does not repeat the validation.
/// </summary>
public abstract class RuleEditorViewModelBase : ObservableValidator, IRuleEditorViewModel
{
    protected RuleEditorViewModelBase()
    {
        ErrorsChanged += (_, _) => RefreshApplyBlockReason();

        // The description of the rule is built from its settings: every change of the
        // settings changes the description.
        PropertyChanged += (_, e) =>
        {
            if (e.PropertyName != nameof(Description))
                OnPropertyChanged(nameof(Description));
        };
    }

    public abstract IRuleOptions Options { get; }

    public abstract string Description { get; }

    private string _applyBlockReason = string.Empty;

    /// <summary>
    /// The reason why the Apply button is blocked. It is empty when the rule is ready.
    /// </summary>
    public string ApplyBlockReason
    {
        get => _applyBlockReason;
        private set => SetProperty(ref _applyBlockReason, value);
    }

    /// <summary>
    /// Validates the settings of the rule and rebuilds the reason of the blocked Apply.
    /// </summary>
    protected void Validate()
    {
        ValidateAllProperties();

        RefreshApplyBlockReason();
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
}
