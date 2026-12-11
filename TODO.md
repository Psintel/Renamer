## Conflicts (was parked, now blocking)
- [ ] External conflicts in preview: check NewPath against the real file system
      via IFileSystem (destination exists, is not a source of any operation,
      is not the file's own unchanged name). Today preview shows Success and
      the failure appears only at execute as "File exists".
- [ ] Execute failure attribution: "File exists" from CanExecuteBatch is
      attributed to every OriginalPath of the batch — narrow it to the
      actually blocked operation(s).
- [ ] Conflict UI (#13): IsConflict is computed but never shown — row
      highlight or dedicated status; distinguish internal vs external.
- [ ] Internal conflict attribution: FindConflicts marks every member of a
      name group, including files that are not moving — decide who is guilty.

## Files pipeline
- [ ] Excluded files (checkbox off): reset NewPath to OriginalPath and show
      an explicit status (RowStatus.NotIncluded) — decision was made, not done.
- [ ] Delete files by row selection: SelectionMode=Multiple + SelectedItems,
      DeleteSelected switches off checkboxes; checkboxes become pipeline-only.
- [ ] Error column alignment: column binds ErrorMessage, sort key is
      ErrorDescription, comparison uses ErrorMessage — align all three.

## Tests
- [ ] RemoveRule: Count greater than name length → Failed
      "End index is outside the valid range" (fix the Q2 contract).

## Preview performance
- [ ] Preview is synchronous and runs on every checkbox tick / file add —
      debounce or throttle once disk checks land in preview (pairs with
      the threading item).
