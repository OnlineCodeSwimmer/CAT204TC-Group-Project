# Menu And Presentation Features

All scripts and edits in this folder are maintained by `[Jinyang.Li]`.

- `HomeMenuController.cs`: new `HomeScene` title screen with Start, Settings and
  Quit actions. The project has no save system, so no Continue button is shown.
  `Home Canvas` is stored in the scene and
  disabled by default; first opening the scene in the editor generates its child
  UI once so it can then be repositioned directly in the Hierarchy. Save the
  scene after the first generation.
- `GameSettingsMenu.cs`: shared settings scroll, master-volume slider, ESC
  pause behavior, Main Menu and Quit actions. HomeScene also stores a disabled
  `Settings Canvas` for direct layout editing. The Home button remains visible
  on the title screen but is disabled and gray, matching the Continue style.
- `RoundDebuffIntro.cs`: pre-round curse card animation using the current
  `RoundEffectData`, dense bright gold radial particles and the supplied curse
  bell audio clip.
- `MenuAssetLibrary.cs`: runtime references to the prepared source artwork.
- `MenuUI.cs`: shared runtime UI construction and input/event-system setup.

The shop layout in `SampleScene` is intentionally not modified.
