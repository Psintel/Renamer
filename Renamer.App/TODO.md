# TODO

## First thing to do

- [ ] Run `dotnet build` and `dotnet test` — the branch `arena/1808224e-renamer` (PR #1) was
      prepared in an environment without the .NET SDK, so nothing in it was ever compiled.
- [ ] Check that the generated `[ObservableProperty]` properties and the
      `OnModeFromChanged` / `OnModeToChanged` hooks of `RemoveRuleEditorViewModel` behave as
      intended, and that the validation of the editor matches `RemoveRule.ValidateOptions`.

## Error notifications (planned)

- [ ] Rule editor: show the validation errors of `INotifyDataErrorInfo` (`HasErrors`,
      `GetErrors`) next to the inputs — `DataValidationErrors.IsDataValid="True"` on the controls.
      The rules are already in place, only the display is missing.
- [ ] Main window: show the domain errors of the preview (`RuleError`, `RuleErrorCode`) and not
      only the message in the "Error" column.
- [ ] `RelayCommandAsync.Execute` swallows every exception (`catch (Exception ex) { }`) — replace
      it with the notification system, otherwise a failed file dialog is invisible.

## File list (TableView)

- [ ] The file table is a `TableView` now. Its `ItemsPanel` is the default `StackPanel`, so the
      rows are not virtualized like they were in the `DataGrid` — add a `VirtualizingStackPanel`
      when the lists get long.
- [ ] The header of a sortable column is a `Button` that is placed in `TableViewColumn.Header`.
      It must not be a `HeaderTemplate`: the `ContentPresenter` of the header sets the
      `DataContext` of the template to the text of the header, and every binding of the template
      stops working (the title stays empty, the arrow never appears and the command of the
      button gets no parameter).
- [ ] The sorting of the table is implemented in `FileListViewModel` (`SortState`,
      `SortByCommand`, `ApplySort`), `TableView` has no sorting of its own.

## Renaming

- [ ] The "Apply" button of the main window only previews; `IRenameService.Execute` is not
      reachable from the UI. Add the real rename command with progress and a result.
- [ ] `RenameBatchExecutor.CanExecuteBatch` checks only the destination of the first operation of
      a batch, the rest of the chain is discovered as a failure in the middle of the rename.
- [ ] `RenameService.Execute` throws an `IOException` on collisions — decide what the UI does with it.
- [ ] `FileListViewModel.AddFile` calls `Path.GetFullPath` without handling an invalid path.

## Rules

- [ ] `RuleDescriptionFormatter` prints "position " when the position is null — the description
      has to follow the mode, like the editor does now.
- [ ] The remove rule knows two start modes and three end modes; every combination has to be
      checked against a real file name before the rule is offered.

## Code

- [ ] Tests for the App layer: there are none yet, and that is exactly why the notification loop
      between `PreviewFiles` and `FileListViewModel.Update` survived.
- [ ] File management: folders, recursive adding, drag and drop.
- [ ] Clear tests: the test names and the structure of the existing suites.
- [ ] Naming convention.
- [ ] Threading: the preview and the rename run on the UI thread, a long rename freezes the window.

## Rules of the house

- [ ] No error is reported twice: the notification system is the single place where a failure
      becomes visible to the user.
