# TODO

## First thing to do

- [x] Run `dotnet build` and `dotnet test` — the branch `arena/1808224e-renamer` (PR #1) was
      prepared in an environment without the .NET SDK, so nothing in it was ever compiled.
      Done: the CI workflow (`.github/workflows/build.yml`) restores, builds and tests the
      projects on every push and on every pull request, and its run is green.
- [ ] Check that the generated `[ObservableProperty]` properties and the
      `OnModeFromChanged` / `OnModeToChanged` hooks of `RemoveRuleEditorViewModel` behave as
      intended, and that the validation of the editor matches `RemoveRule.ValidateOptions`.

## Error notifications (planned)

- [x] Rule editor: show the validation errors of `INotifyDataErrorInfo` (`HasErrors`,
      `GetErrors`) next to the inputs — `DataValidationErrors.IsDataValid="True"` on the controls.
      The rules are already in place, only the display is missing.
      Done: the editor tells why the Apply button is blocked. The reason is a property of
      the editor (`ApplyBlockReason`), it is rebuilt every time the validation changes, and
      it is shown next to the Apply button. The fields are named for the user
      (`[Display(Name = ...)]`), so the message reads "Start position is required.".
      The note above was wrong about the way of the display: `DataValidationErrors.IsDataValid`
      does not exist in Avalonia 12 — the validation is enabled by the property itself
      (`TextBox.Text` and `NumericUpDown.Value` are registered with `enableDataValidation: true`),
      and the templates of the Fluent theme show the error of the field. The explanation of
      the blocked Apply is the part that was missing.
- [x] Main window: show the domain errors of the preview (`RuleError`, `RuleErrorCode`) and not
      only the message in the "Error" column.
      Done: the code of the rule error has its own column of the table (`RuleErrorCode` of the
      row), the message stays in the "Error" column alone. The code is cleared when the next
      preview has no error and after the execution.
- [x] `RelayCommandAsync.Execute` swallows every exception (`catch (Exception ex) { }`) — replace
      it with the notification system, otherwise a failed file dialog is invisible.
      Done: the exceptions go through `IErrorNotifier` into the single status bar of the main
      window (`MainWindowViewModel.LastError` / `LastErrorDetails`, shown once, in one place).
      The message is human-readable (`IUserError.UserMessage`), the technical details are shown
      separately below it, the command is unlocked in `finally`. The failure of the file dialog
      is wrapped into `FileDialogFailedException`, the failure of the preview is caught in
      `RunPreview`.

## File list (TableView)

- [x] The file table is a `TableView` now. Its `ItemsPanel` is the default `StackPanel`, so the
      rows are not virtualized like they were in the `DataGrid` — add a `VirtualizingStackPanel`
      when the lists get long.
      Done: the `ItemsPanel` of both tables is a `VirtualizingStackPanel` now. The note above
      was wrong about the default: `TableView` derives from `ListBox`, and `ListBox` overrides
      the default `ItemsPanel` of the `ItemsControl` (a `StackPanel`) with a
      `VirtualizingStackPanel` — see `ListBox.cs` of Avalonia 12.2.1. The panel is set
      explicitly anyway, so the table does not depend on the default of the base class.
- [ ] The header of a sortable column is a `Button` that is placed in `TableViewColumn.Header`.
      It must not be a `HeaderTemplate`: the `ContentPresenter` of the header sets the
      `DataContext` of the template to the text of the header, and every binding of the template
      stops working (the title stays empty, the arrow never appears and the command of the
      button gets no parameter).
- [ ] The sorting of the table is implemented in `FileListViewModel` (`SortState`,
      `SortByCommand`, `ApplySort`), `TableView` has no sorting of its own.
- [x] The table shows the whole path of the file in two columns ("Original path" and
      "New path"), but the rules change only the name — the folder is duplicated in both
      columns and takes the place of the name that is read.
      Done: the columns are "Name", "New name" and "Folder". `FileRowViewModel` shows the
      parts of the path (`OriginalName`, `NewName`, `Directory`), the whole path stays in
      the tooltip of the cell, the folder is cut to its last two parts
      (`DirectoryTailConverter`), and the sort keys follow the columns (`SortColumns.Name`,
      `NewName`, `Folder`) — the header of a column shows the key of the sort, so the title
      and the sort cannot drift apart.

## Renaming

- [x] The "Apply" button of the main window only previews; `IRenameService.Execute` is not
      reachable from the UI. Add the real rename command with progress and a result.
      Done: the "Rename" command (`ExecuteCommand`) recomputes the preview first, shows a dialog
      with the conflicting paths and stops when the preview has Internal/External conflicts,
      otherwise runs `IRenameService.Execute` on the same request the user sees. While it runs
      `IsBusy` blocks every other command, the status bar shows a busy line and afterwards the
      summary "Renamed / skipped / failed". The per-file errors stay in the rows of the table.
      Since then the dialog of the conflicts also offers "Rename the rest": on the confirmation
      the conflicted files are skipped and the rest is renamed (see the conflicts section of the
      root TODO). The cells of the row are highlighted for a conflict and for a failure.
- [x] `RenameBatchExecutor.CanExecuteBatch` checks only the destination of the first operation of
      a batch, the rest of the chain is discovered as a failure in the middle of the rename.
      Done: every operation of the batch is checked, the destination that the batch frees is
      not a conflict, and the blocked operation is reported as the failed one.
- [x] `RenameService.Execute` throws an `IOException` on collisions — decide what the UI does with it.
      Done: the UI refuses to start when the preview has conflicts, so the exception is only a
      safety net for a disk that changed between the preview and the execute — it reaches the
      user through the single notifier like any other failure.
- [x] `FileListViewModel.AddFile` calls `Path.GetFullPath` without handling an invalid path.
      Done: the invalid path is ignored instead of breaking the whole list. The rejected
      paths are not reported yet, the notification system will do it.

## Rules

- [x] `RuleDescriptionFormatter` prints "position " when the position is null — the description
      has to follow the mode, like the editor does now.
      Done: the description shows the value of the mode that is chosen, and a question mark
      when the value of the mode is not set yet ("From position ?, remove 2 chars").
- [ ] The remove rule knows two start modes and three end modes; every combination has to be
      checked against a real file name before the rule is offered.

## Code

- [ ] Tests for the App layer: they exist for the display of the errors and the conflicts
      (`FileRowViewModel.Tests`, `FileListViewModel.Tests`), for the description of a rule
      (`RuleDescriptionFormatter.Tests`) and for the schedule of the preview
      (`MainWindowViewModel.Tests`), but the coverage is thin — the notification loop between
      `PreviewFiles` and `FileListViewModel.Update` is still untested.
      The commands of the main window are covered now: a headless test looks at every public
      `ICommand` of `MainWindowViewModel` and checks that it is the command of a real button of
      the window (`MainWindow.Tests`), and two more tests click the real buttons
      (`ButtonAutomationPeer.Invoke` — the same path as a click of the mouse) and check the
      result of the command.
- [x] File management: folders, recursive adding, drag and drop.
      Done: the "Add Folder" button opens the folder picker (`IFileDialogService.OpenFolderAsync`),
      the folder is walked recursively by `FileEnumerator` (Application) through `IFileSystem`
      (`EnumerateFiles` / `EnumerateDirectories` are new members of the interface): the files
      come first, then the subfolders, an unreadable folder is skipped, a folder is not walked
      twice. The files dropped on the window (`DragDrop.AllowDrop`, the handlers of
      `DragDrop.DragOverEvent` and `DragDrop.DropEvent` of Avalonia 12: the data is
      `DataTransfer`, the files are `DataFormat.File`) go through the same path: the view model
      `AddDropped` passes the dropped paths to the same enumeration, so a dropped folder is
      added recursively too. The failure of the enumeration reaches the single notifier
      ("The files could not be read.").
- [x] Clear tests: the test names and the structure of the existing suites.
      Done: every suite is a `<Type>_Tests` class in a `<Type>.Tests.cs` file, in the folder
      of the layer (`Renamer.App.Tests`, `Renamer.Application.Tests`, `Renamer.Domain.Tests`).
- [ ] Naming convention.
- [ ] Threading: the preview and the rename run on the UI thread, a long rename freezes the window.

## Rules of the house

- [ ] No error is reported twice: the notification system is the single place where a failure
      becomes visible to the user.

## The look of the window

- [x] The theme of Avalonia is the default one, the window is big, the buttons
      are in one row far from the tables they belong to, and the light theme and
      the dark theme cannot be chosen.
      Done: the flat theme of Avalonia (`SimpleTheme`) and the styles of the
      application (`Styles/Flat.axaml`). The buttons of the rules are above the
      table of the rules, the buttons of the files are above the table of the
      files, the preview of the files is the same as it was, and the button in
      the corner switches the theme of the application.
