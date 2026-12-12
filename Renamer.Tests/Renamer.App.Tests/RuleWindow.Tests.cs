using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Renamer.App.ViewModels.RuleViewModels;
using Renamer.App.Views;
using Renamer.App.Views.RuleEditors;
using Renamer.Application.DTOs;
using Renamer.Domain.Rules.RemoveRule;
using Renamer.Domain.Rules.RemoveRule.Modes;

namespace Renamer.Tests.Renamer.App.Tests;

[Collection(AvaloniaCollection.Name)]
public class RuleWindow_Tests
{
    private readonly HeadlessAvaloniaFixture _fixture;

    public RuleWindow_Tests(HeadlessAvaloniaFixture fixture)
    {
        _fixture = fixture;
    }

    private static RuleDto CreateRemoveRule()
    {
        return new RuleDto
        {
            Options = new RemoveRuleOptions
            {
                ModeFrom = RemoveModeFrom.Position,
                Position = 0,
                ModeTo = RemoveModeTo.Count,
                Count = 1
            },
            IsEnabled = true
        };
    }

    [Fact]
    public void TheApplyButton_IsBlocked_AndTheReasonIsShown()
    {
        _fixture.Run(() =>
        {
            var viewModel = new RuleWindowViewModel([]);

            // The rule without the text is not ready.
            viewModel.AddRule(RuleKinds.FindByTitle("Insert"));

            var window = new RuleWindow(viewModel);

            window.Show();

            Dispatcher.UIThread.RunJobs();

            var apply = window.FindControl<Button>("ApplyButton");
            var reason = window.FindControl<TextBlock>("ApplyBlockReasonText");

            Assert.NotNull(apply);
            Assert.NotNull(reason);

            Assert.False(apply!.IsEnabled);
            Assert.True(reason!.IsVisible);
            Assert.Contains("Apply is blocked", reason.Text);
            Assert.Contains("required", reason.Text);
        });
    }

    [Fact]
    public void TheApplyButton_IsEnabled_WhenEveryRuleIsReady()
    {
        _fixture.Run(() =>
        {
            var viewModel = new RuleWindowViewModel([CreateRemoveRule()], 0);

            var window = new RuleWindow(viewModel);

            window.Show();

            Dispatcher.UIThread.RunJobs();

            var apply = window.FindControl<Button>("ApplyButton");
            var reason = window.FindControl<TextBlock>("ApplyBlockReasonText");

            Assert.NotNull(apply);
            Assert.NotNull(reason);

            Assert.True(apply!.IsEnabled);
            Assert.False(reason!.IsVisible);
            Assert.Equal(string.Empty, reason.Text);
        });
    }

    [Fact]
    public void ThePanelOfTheSelectedRule_IsShown()
    {
        _fixture.Run(() =>
        {
            var viewModel = new RuleWindowViewModel([CreateRemoveRule()], 0);

            var window = new RuleWindow(viewModel);

            window.Show();

            Dispatcher.UIThread.RunJobs();

            var panels = window.GetVisualDescendants()
                .OfType<RemoveRuleEditorView>()
                .ToList();

            Assert.Single(panels);
        });
    }

    [Fact]
    public void ThePanelOfTheKindOfTheSelectedRule_IsShown()
    {
        _fixture.Run(() =>
        {
            var viewModel = new RuleWindowViewModel([]);

            viewModel.AddRule(RuleKinds.FindByTitle("Insert"));

            var window = new RuleWindow(viewModel);

            window.Show();

            Dispatcher.UIThread.RunJobs();

            Assert.Single(window.GetVisualDescendants().OfType<InsertRuleEditorView>());
            Assert.Empty(window.GetVisualDescendants().OfType<RemoveRuleEditorView>());
        });
    }

    [Fact]
    public void TheListOfTheAvailableRules_OffersEveryKind()
    {
        _fixture.Run(() =>
        {
            var viewModel = new RuleWindowViewModel([]);

            var window = new RuleWindow(viewModel);

            window.Show();

            Dispatcher.UIThread.RunJobs();

            var list = window.GetVisualDescendants()
                .OfType<ListBox>()
                .FirstOrDefault();

            Assert.NotNull(list);
            Assert.Equal(5, list!.ItemsSource?.Cast<object>().Count());
        });
    }

    [Fact]
    public void TheListIsOnTheLeft_AndTheSettingsAreOnTheRight()
    {
        _fixture.Run(() =>
        {
            var viewModel = new RuleWindowViewModel([CreateRemoveRule()], 0);

            var window = new RuleWindow(viewModel);

            window.Show();

            Dispatcher.UIThread.RunJobs();

            var list = window.GetVisualDescendants()
                .OfType<ListBox>()
                .First();

            var panel = window.GetVisualDescendants()
                .OfType<RemoveRuleEditorView>()
                .First();

            Assert.True(list.Bounds.Width > 0);
            Assert.True(panel.Bounds.Width > 0);

            // The right edge of the list is on the left of the settings.
            var rightEdge = list.TranslatePoint(
                new Point(list.Bounds.Width, 0),
                panel);

            Assert.NotNull(rightEdge);
            Assert.True(rightEdge!.Value.X <= 0);
        });
    }

    [Fact]
    public void TheSharedPanelOfTheExtension_IsBoundToTheSettingsOfTheRule()
    {
        _fixture.Run(() =>
        {
            var viewModel = new RuleWindowViewModel([CreateRemoveRule()], 0);

            var window = new RuleWindow(viewModel);

            window.Show();

            Dispatcher.UIThread.RunJobs();

            var panel = window.GetVisualDescendants()
                .OfType<SkipExtensionView>()
                .FirstOrDefault();

            Assert.NotNull(panel);

            var checkBox = panel!
                .GetVisualDescendants()
                .OfType<CheckBox>()
                .FirstOrDefault();

            Assert.NotNull(checkBox);

            var editor = (RemoveRuleEditorViewModel)viewModel.Editor!;

            editor.SkipExtension = true;

            Dispatcher.UIThread.RunJobs();

            Assert.True(checkBox!.IsChecked);

            // The panel works in both directions: the click of the user changes the rule.
            checkBox.IsChecked = false;

            Dispatcher.UIThread.RunJobs();

            Assert.False(editor.SkipExtension);
        });
    }
}
