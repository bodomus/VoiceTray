# Review VOI-9

## Ticket

https://bodomus.youtrack.cloud/issue/VOI-9

## Completed Work

- Created branch `Codex/VOI-9` from `master`.
- Added local ticket markdown: `Tickets/VOI-9-VoiceTray-Fix-tray-Open-crash-and-settings-normalization-file-lock.md`.
- Fixed settings normalization during load so `settings.json` is read fully before a normalized version is persisted.
- Changed settings save to write through a temporary file and then replace the target file, reducing partial-write risk.
- Routed tray menu and double-click events through the WPF dispatcher before invoking UI handlers.
- Added dispatcher guards around main window and settings window opening paths.
- Added regression coverage for loading, normalizing, and persisting legacy settings without keeping the read file locked.
- Fixed `WindowsTextPasteService` P/Invoke declarations to bind wrapper method names to the real `user32.dll` entry points:
  `GetForegroundWindow`, `IsWindow`, and `SetForegroundWindow`.
- Added regression coverage that verifies the `DllImport` entry point names for the Windows paste platform.

## Verification

- `dotnet test VoiceTray.sln`
- Result: passed, 29 tests.

## Follow-up Diagnosis

The remaining crash shown in the screenshot was caused by `DllImport` looking for a method named
`NativeGetForegroundWindow` in `user32.dll`. The method name was only intended as a C# wrapper name;
the real Windows API export is `GetForegroundWindow`.

## Notes

- The available YouTrack toolset did not expose an attachment operation, so the ticket markdown was saved locally and the completion details were posted as a YouTrack comment.
