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

## Preview performance
- [x] Preview is synchronous and runs on every checkbox tick / file add —
      debounce or throttle once disk checks land in preview (pairs with
      the threading item).
      Done: the preview is scheduled (`IPreviewScheduler`), a burst of changes
      costs one preview instead of one preview per change. The preview itself
      still runs on the UI thread — see the threading item.
