using System;
using System.Threading;
using Avalonia.Controls;
using Avalonia.Threading;
using Renamer.App.ViewModels.RuleViewModels;
using Renamer.App.Views;
using Renamer.Domain.Rules.RemoveRule.Modes;

namespace Renamer.Tests.Renamer.App.Tests;

public class RuleWindow_Tests : IClassFixture<HeadlessAvaloniaFixture>
{
    private readonly HeadlessAvaloniaFixture _fixture;

    public RuleWindow_Tests(HeadlessAvaloniaFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public void TheApplyButton_IsBlocked_AndTheReasonIsShown()
    {
        Run(() =>
        {
            var window = new RuleWindow(new RemoveRuleEditorViewModel());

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
    public void TheApplyButton_IsEnabled_WhenTheRuleIsReady()
    {
        Run(() =>
        {
            var editor = new RemoveRuleEditorViewModel
            {
                ModeFrom = RemoveModeFrom.Position,
                ModeTo = RemoveModeTo.Count,
                Position = 1,
                Count = 2
            };

            var window = new RuleWindow(editor);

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
    public void TheReason_ChangesWithTheInput()
    {
        Run(() =>
        {
            var editor = new RemoveRuleEditorViewModel
            {
                ModeFrom = RemoveModeFrom.Position,
                ModeTo = RemoveModeTo.Count,
                Position = 1,
                Count = 2
            };

            var window = new RuleWindow(editor);

            window.Show();

            Dispatcher.UIThread.RunJobs();

            var reason = window.FindControl<TextBlock>("ApplyBlockReasonText")!;

            Assert.Equal(string.Empty, reason.Text);

            editor.Position = null;

            Dispatcher.UIThread.RunJobs();

            Assert.Contains("Start position", reason.Text);
        });
    }

    private void Run(Action action)
    {
        _fixture.Session
            .Dispatch(action, CancellationToken.None)
            .GetAwaiter()
            .GetResult();
    }
}
