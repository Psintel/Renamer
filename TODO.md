## Execute results
- [x] After the execution the list must work with the actual paths, not with
      the stale OriginalPath, and the next preview must not touch the paths
      that no longer exist. Done: `UpdateExecution` moves every processed row
      to `CurrentPath` (the renamed file, the file stranded on the temporary
      path of an interrupted cycle, the untouched file), so the list, the
      request of the next preview and the deduplication of the added files
      work with the real locations.
- [x] The execution statuses: a completed operation is not reported as
      cancelled, an operation that never started is not reported as failed.
      Done: `BuildExecutionResult` reports `Renamed` when the file reached its
      destination, `Failed` with the batch error when the operation of the
      file failed or the batch was blocked, `Skipped` when the file was never
      moved (its batch was aborted before its step), and `Failed` with an
      explicit message when the file was interrupted in the middle of a
      temporary-path chain and stays on the temporary path.
- [x] The error of one batch must not turn into a silent "all successful".
      Done: every failed batch contributes its failed operations into the
      result, the summary counts renamed / skipped / failed and the row of the
      failed file keeps the error message and its current location.

## Conflicts (was parked, now blocking)
- [x] External conflicts in preview: check NewPath against the real file system
      via IFileSystem (destination exists, is not a source of any operation,
      is not the file's own unchanged name). Done in `RenameService.Preview`:
      the name that another file of the list frees is not a conflict.
- [x] Execute failure attribution: "File exists" from CanExecuteBatch is
      attributed to every OriginalPath of the batch — narrow it to the
      actually blocked operation(s). Done: `BatchExecutionResult` carries the
      failed operations and the error belongs to the file of the failed
      operation only.
- [x] Conflict UI (#13): IsConflict is computed but never shown — row
      highlight or dedicated status; distinguish internal vs external.
      Done: `RowStatus.Conflict` and the "Error" column of the row.
- [x] Internal conflict attribution: FindConflicts marks every member of a
      name group, including files that are not moving — decide who is guilty.
      Done: only the files that are really renamed are guilty, a file that
      keeps its name is the victim of the conflict.
- [x] The conflict is visible only as the text of the "Error" column — the row
      itself does not stand out. Done: the cells of the row carry the classes
      bound to the status of the row (`IsConflicted`, `IsFailed`), a conflicted
      row is amber, a failed row is red. The headless window test checks that
      the row of the conflict carries the class and the row without the
      conflict does not.
- [x] The rename refuses to start when the preview has conflicts and offers no
      way to rename the rest of the files. Done: the dialog of the conflicts
      asks "Rename the rest" or "Cancel". On the confirmation the conflicted
      paths are excluded from the request of the execution, their rows keep the
      name with the status `Skipped` and the reason, and the summary reports
      them ("Conflicts skipped: N").

## Files pipeline
- [x] Excluded files (checkbox off): reset NewPath to OriginalPath and show
      an explicit status (RowStatus.NotIncluded) — decision was made, not done.
      Done: the excluded file keeps its name, has the status `NotIncluded` and no
      error and no conflict. The request of the rename carries only the checked
      files, so the excluded files take no part in the conflicts and in the
      planning of the rename. The preview is recalculated when a checkbox
      changes. The request is built in one place (`MainWindowViewModel.CreateRequest`),
      so the rename will work with the same files as the preview.
- [x] Delete files by row selection: SelectionMode=Multiple + SelectedItems,
      DeleteSelected switches off checkboxes; checkboxes become pipeline-only.
      Done: the table of the files selects multiple rows, the selection is bound
      to the view model, the deletion removes the selected rows and notifies the
      list once, so the preview is recalculated once. The checkboxes are only for
      the pipeline now.
- [x] Error column alignment: column binds ErrorMessage, sort key is
      ErrorDescription, comparison uses ErrorMessage — align all three.
      Done: the column, the sort key and the comparison use ErrorDescription.

## Tests
- [x] RemoveRule: Count greater than name length → Failed
      "End index is outside the valid range" (fix the Q2 contract).
      Done: the rule already failed that way, the contract is pinned by a test now
      (`Apply_CountIsGreaterThanTheName_ReturnsFailed`).
- [x] The window is not tested at all: the bindings of the XAML and the
      selection of the rows are not checked.
      Done: the window is opened in the headless Avalonia (`Avalonia.Headless`),
      the table of the files is checked for the multiple selection, the selection
      of the rows is checked to reach the view model, and the button of the
      removal is checked to remove the selected rows only.
- [x] The rule editor blocks the Apply button and does not say why.
      Done: the editor tells the reason (`ApplyBlockReason`), the reason is shown
      next to the Apply button, and the fields are named for the user
      ("Start position is required."). The window of the rule is opened in the
      headless Avalonia, so the blocked button and the shown reason are checked.
      The tests of the windows share one session of the headless Avalonia and run
      one after another: the state of Avalonia is global, two sessions that work at
      the same time corrupt it.
- [x] The headless Avalonia creates the application inside every dispatch, and the creation
      of the compositor can lose the race for the global dispatcher of Avalonia: the thread of
      the render loop of the previous application takes the dispatcher first, and the new
      compositor is built on the dispatcher of another thread ("The calling thread cannot
      access this object because a different thread owns it"). A test of the window fails at
      random.
      Done: the action of the test has not run yet when this happens, so the fixture repeats
      the dispatch (`HeadlessAvaloniaFixture.Run`). Every dispatch of the tests of the windows
      goes through the fixture now.

## The paths of the files
- [x] The duplicate of a path is looked for with the default comparer, so on
      Windows the same file can be in the list twice ("C:\a.txt" and "c:\a.txt").
      Done: the list compares the paths with `PathComparison.Comparer`, which ignores
      the case on Windows and does not on the other systems — the same rule as the
      conflicts use.
- [x] The table of the files shows the whole path in two columns ("Original path" and
      "New path"), but the rules change only the name: the folder is the same in both
      columns and takes the place of the name that is read.
      Done: the columns are "Name", "New name" and "Folder". The name is the part the
      rules change, the folder tells the files of different folders apart (the identity
      of a row and the conflicts are counted by the whole path), the whole path is in the
      tooltip of the cell. The folder is cut to its last two parts (`DirectoryTailConverter`):
      the head of the path is the same for every file of the list. The sorting follows the
      columns — by the name, by the new name and by the folder.
- [x] The size, the date of the change and the extension of the file are not columns.
      No rule reads them, the model does not have them (`IFileSystem` cannot even read
      the size), and they would take the width of the name — the only column that is
      really read. The extension is a part of the name (the rule works with the name
      with or without it). A filter by the extension, if it is ever needed, is a filter
      and not a column.

## Preview performance
- [x] Preview is synchronous and runs on every checkbox tick / file add —
      debounce or throttle once disk checks land in preview (pairs with
      the threading item).
      Done: the preview is scheduled (`IPreviewScheduler`), a burst of changes
      costs one preview instead of one preview per change. The preview itself
      still runs on the UI thread — see the threading item.

## The look of the window
- [x] The window is a form of panels and of buttons that do not look like one
      thing: the buttons are in two rows far from the tables they belong to,
      the window is big, the theme is the default one of the system.
      Done: the flat theme of Avalonia (`SimpleTheme`) and the styles of the
      application (`Renamer.App/Styles/Flat.axaml`): white paper, gray panels,
      square corners, a border of one pixel, no shadows, the system font of 13
      pixels, the controls of 28 pixels, the spacing of 4/8/12 pixels.
- [x] The buttons are not grouped: the rules and the files share one row, and
      the empty row above them is a hole in the window.
      Done: every group of buttons sits above its own table — the rules above
      the table of the rules, the files above the table of the files — and the
      empty row is gone. The main action (Rename) is the only blue thing, it
      stands apart on the right. The preview of the files is the same as it was.
- [x] There is no way to choose the light theme or the dark theme.
      Done: the button in the corner switches the theme of the application
      (`ToggleThemeCommand`), the colors of the application are in the theme
      dictionaries of `Flat.axaml`, so both themes are the same design.
- [x] The solution of the new format is missing: the CI addresses the projects
      one by one, because the old `*.sln` is ignored.
      Done: `Renamer.slnx` lists the five projects, and the CI restores and
      builds the solution.

## The rules of the rename
- [x] The window of one rule (it could only add a `Remove`) becomes the window of
      all the rules: the kinds of the rules the application knows on the left, the
      settings of the rule that is being changed on the right.
      Done: `RuleWindow` shows the catalog of the available kinds
      (`RuleWindowViewModel.AvailableKinds`) on the left and the panel of the
      settings of the current rule on the right. A rule is added to the rename
      with the button "Add" of the catalog, the same kind can be added more than
      once. The table of the added rules is back in the main window
      (`MainWindowViewModel.RuleList`): it shows every rule of the rename and
      moves it up and down. The main window opens the window of the rules with
      "Add Rule" and with "Edit Rule" and takes the rules back when the window is
      closed with Apply (the window works with its own copy of the settings, so
      Cancel changes nothing).
- [x] The kinds of the rules were known through `switch` by the type of the
      settings: the factory of the rules, the description of a rule, the row of the
      list and the window of the rule all grew with every new kind of the rule.
      Done: the settings of a rule know their rule (`IRuleOptions.CreateRule`), the
      kind of a rule is one object (`IRuleKind`) that knows the settings, the editor
      and the description of a rule, and the list of the kinds (`RuleKinds`) is the
      one place that knows every kind. The window of the rules knows only the
      contract of the editor (`IRuleEditorViewModel`) and chooses the panel of the
      settings by the kind of the selected rule.
- [x] The `Remove` moves into the window of the rules without a change of its
      behaviour.
      Done: the rule and its settings are the same, the panel of its settings is
      the same form as before. The position is still counted from zero by the rule
      and shown from one by the editor.
- [x] The `Insert`: what to insert, where to insert (a position that can be
      counted from the end, after a separator, before a separator), the separator
      is a string and not a single character, and the option to leave the
      extension alone.
      Done: `InsertRule` and `InsertRuleOptions`. The position is counted from the
      chosen edge of the name: the first position is the edge itself (from the
      start it is before the first character, from the end it is after the last
      character). The extension is a part of the name, unless the option says
      otherwise.
- [x] The `Replace`: what to search for and what to replace it with, the
      occurrence (all, the first, the last), the case of the letters, the whole
      word only, and the option to leave the extension alone.
      Done: `ReplaceRule` and `ReplaceRuleOptions`. The case is compared with
      `StringComparison.Ordinal` (or `OrdinalIgnoreCase`): the comparison of the
      letters is the same on every system, it does not depend on the language of
      the system.
- [ ] The rules of the next packages: the case (`Case`), the cleanup (the
      diacritics, the emojis, the extra spaces), the numbering and the date. They
      are not in this package: the kinds of the rules are ready for them, every
      new kind is one file with the rule, one file with the settings, one editor
      and one panel.
- [ ] The random string inside the `Insert` is not confirmed by the user: the
      placement of the random string is still open.
