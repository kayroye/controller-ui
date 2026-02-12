## Plan: Build + MSIX + MVP Home Screen (WinUI 3)

You already have a WinUI 3 (Windows App SDK) app project plus an MSIX packaging project. The end-to-end path is: (1) make sure the plain app builds/runs, (2) fix the packaging project’s publish-profile reference so MSIX builds reliably, (3) upgrade the solution to .NET 10, then (4) implement a minimal “10‑foot home screen” MVP: full-screen shell + tile grid, controller input mapped to WinUI focus navigation, configurable app launching, and a simple local media player page. Finally, publish both unpackaged output and an installable MSIX.

**Steps**
1. Confirm prerequisites on the build machine (Windows 11 + VS 2022)
   1. Install Visual Studio 2022 (latest) with: **.NET desktop development**, **Windows application development / Windows App SDK**, and **MSIX/Windows Application Packaging Project** tooling.
   2. Install Windows SDK matching the repo’s packaging target (the packaging project uses `10.0.26100.0` in [controller-ui (Package)/controller-ui (Package).wapproj](controller-ui%20(Package)/controller-ui%20(Package).wapproj)).
   3. Install the .NET 10 SDK (since you chose “upgrade now”).

2. Baseline build/run the app project (before any upgrades)
   1. Build [controller-ui/controller-ui.csproj](controller-ui/controller-ui.csproj) (Debug x64) and run to confirm the template window launches (startup is [controller-ui/App.xaml.cs](controller-ui/App.xaml.cs)).
   2. If the WinAppSDK runtime prompts appear for unpackaged runs, decide whether MVP testing happens via MSIX install (simplest) vs unpackaged bootstrap/self-contained.

3. Fix MSIX packaging project’s publish-profile path (likely current blocker)
   - In [controller-ui (Package)/controller-ui (Package).wapproj](controller-ui%20(Package)/controller-ui%20(Package).wapproj), the `ProjectReference` uses `Properties\\PublishProfiles\\win-$(Platform).pubxml`, but the publish profiles currently live under the app project at [controller-ui/Properties/PublishProfiles](controller-ui/Properties/PublishProfiles).
   - Fix by updating the `PublishProfile` path to point at the app project (recommended), then build the packaging project once to confirm MSIX generation.

4. Upgrade to .NET 10 (app + packaging alignment)
   1. Change target framework in [controller-ui/controller-ui.csproj](controller-ui/controller-ui.csproj) from `net8.0-windows10.0.19041.0` to `net10.0-windows10.0.19041.0`.
   2. Update the packaging project’s `AssetTargetFallback` in [controller-ui (Package)/controller-ui (Package).wapproj](controller-ui%20(Package)/controller-ui%20(Package).wapproj) so it no longer hard-codes `net8.0-windows...`.
   3. Rebuild app + packaging to confirm the toolchain is clean before adding features.

5. MVP UI shell: full-screen “home screen” container + basic navigation host
   1. Update [controller-ui/MainWindow.xaml](controller-ui/MainWindow.xaml) to host a root navigation container (minimal: a `Frame` or a single “HomeView” user control) instead of an empty `Grid`.
   2. In [controller-ui/MainWindow.xaml.cs](controller-ui/MainWindow.xaml.cs), configure windowing for “10-foot”: borderless/maximized or true fullscreen using WinUI 3 windowing APIs (`Microsoft.UI.Windowing`), while keeping the existing `MicaBackdrop`.
   3. Establish a single place for focus styling (strong focus visuals) so controller navigation is obvious.

6. MVP home screen tiles (keyboard/focus-first, controller-ready)
   1. Implement a tile grid using a virtualizing control (MVP can start with `GridView`; upgrade to `ItemsRepeater` if you hit perf limits).
   2. Add a small view model + model for tiles (name, icon, launch target, optional “type” like App vs Media).
   3. Ensure spatial focus movement works predictably (WinUI XY focus settings on the tile container; explicit focus order only if needed).

7. MVP controller input (Windows.Gaming.Input) → semantic actions → focus/invoke/back
   1. Add an input service that polls `Windows.Gaming.Input.Gamepad` and translates state into semantic actions: Up/Down/Left/Right, Accept, Back.
   2. Implement repeat-rate/deadzone logic so holding a stick/D-pad feels “console-like.”
   3. Wire actions to WinUI focus navigation (`FocusManager.TryMoveFocus(...)`) and invocation (invoke the currently focused tile/button).
   4. Keep keyboard support working the same way (so debugging is easy).

8. MVP launcher: launch configured apps from tiles
   1. Define a simple config file (JSON) stored per-user (packaged: `ApplicationData.Current.LocalFolder`; unpackaged: local appdata).
   2. Implement a launch service that uses `Process.Start` (shell execute) for exe/shortcuts/URI protocols.
   3. Add minimal error handling: if launch fails, show a lightweight inline status area on the home screen (avoid adding extra pages/modals unless truly necessary).

9. MVP local media playback (MediaPlayerElement)
   1. Add a minimal “Player” view navigated from a media tile.
   2. Use `MediaPlayerElement` for playback and a basic back action (B button / Escape returns to home).
   3. For file selection in packaged WinUI 3, initialize file pickers with the window handle (WinRT interop requirement) and keep scope minimal (pick a file → play).

10. Packaging + publishing (Both outputs)
   1. Unpackaged publish: run the existing profiles in [controller-ui/Properties/PublishProfiles](controller-ui/Properties/PublishProfiles) (e.g., [controller-ui/Properties/PublishProfiles/win-x64.pubxml](controller-ui/Properties/PublishProfiles/win-x64.pubxml)) and verify the output runs on a clean machine scenario.
   2. MSIX: build/package via the packaging project and install the MSIX locally to validate controller input, launching, and media playback in the packaged context.
   3. Revisit manifest capabilities: [controller-ui (Package)/Package.appxmanifest](controller-ui%20(Package)/Package.appxmanifest) currently includes `systemAIModels`; if you don’t need it for MVP, remove it to reduce deployment/store friction.

**Verification**
- Build: `dotnet build` for [controller-ui/controller-ui.csproj](controller-ui/controller-ui.csproj) (x64 Debug + Release).
- Run: local run (unpackaged) and MSIX-installed run.
- Publish: `dotnet publish` using `win-x64`, `win-arm64` profiles; smoke-test launch on each.
- MVP checks (manual):
  - Fullscreen/borderless behavior works.
  - D-pad / stick moves focus across tiles with sensible repeat.
  - A invokes tile (launches app or opens player); B goes back.
  - Media tile plays a local file in Player view.

**Decisions**
- Build outputs: both unpackaged publish + MSIX.
- Tooling: assume VS 2022 + packaging tools for reliable `.wapproj` builds.
- Runtime: upgrade to .NET 10 now (so the MVP is built on the intended LTS baseline).
- Packaging fix: update the `.wapproj` `PublishProfile` reference to point at the app project’s publish profiles (instead of duplicating files).
